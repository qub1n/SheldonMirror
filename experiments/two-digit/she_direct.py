import math,time
import numpy as np
from scipy.special import expi
from scipy.optimize import brentq
from collections import Counter
import sympy as sp

def li(x):
    return float(expi(math.log(x)))
def E(x):
    l=math.log(x)
    return math.sqrt(x)/l*(1.95+3.9/l+19.5/l**2)
def R(x):
    return x/li(x)
def terr(x):
    l=math.log(x)
    return (1.95*l+3.9+19.5/l)/math.sqrt(x)

def branch(a,d,X,U,B0,B1):
    # All bounds are padded floating-point realizations of mathematical inequalities.
    # q=max(p,q) throughout this experiment, as (a+1)*B1 < X.
    assert (a+1)*B1<X and 1<=d<a
    bl,bh=B0,B1
    zl,zh=0.,1.
    for i in range(24):
        ql=max(X,bl*bl*d/(a-zl)+a)
        qh=min(U,bh*bh*d/(a-zh)+a)
        if ql>qh*(1+1e-12): return None
        ql=min(ql,qh)
        zpad=(a+d)/(ql-a)+1e-12
        zlo=max(zl,li(qh)/qh-E(ql)/ql-zpad)
        zhi=min(zh,li(ql)/ql+zpad)
        if zlo>zhi:return None
        plo=bl*(a+d/(a-zlo))
        phi=bh*(a+d/(a-zhi))
        tlo=a/d+1/a-zhi/d-terr(plo)-1e-10
        thi=a/d+1/a-zlo/d+1e-10
        if R(plo)>thi or R(phi)<tlo:return None
        if R(plo)<tlo:
            plo=brentq(lambda p:R(p)-tlo,plo,phi,xtol=1e-6,rtol=1e-13)
        if R(phi)>thi:
            phi=brentq(lambda p:R(p)-thi,plo,phi,xtol=1e-6,rtol=1e-13)
        nl=max(bl,plo/(a+d/(a-zhi))*(1-2e-12)-1e-5)
        nh=min(bh,phi/(a+d/(a-zlo))*(1+2e-12)+1e-5)
        if nl>nh:return None
        old=(bl,bh,zl,zh)
        bl,bh,zl,zh=nl,nh,zlo,zhi
        if abs(old[0]-bl)+abs(old[1]-bh)<1e-6:break
    return bl,bh,zl,zh

def e_bounds(a,d,br):
    bl,bh,zl,zh=br
    el=bl*d*zl/(a-zl)
    eh=bh*d*zh/(a-zh)
    g=math.gcd(a,d)
    return math.ceil((el-1e-6)/g)*g,math.floor((eh+1e-6)/g)*g,g

def second_interval(a,d,e,br,X):
    bl,bh,zl,zh=br
    # Integer bases must obey e<b; now H is increasing on its domain.
    bl=max(bl,e+1.)
    if bl>bh:return None
    q_min=(d*bl*bl+e*bl)/a+a
    L=math.log(q_min)
    assert L>2 and (1+L/math.sqrt(q_min))/(1-2/L) < 1.5*(1-a/q_min)
    # q may temporarily leave [X,U] when evaluating the endpoints for this e.
    # bound E(q)/b globally using q>=X and c/b <=d/(a-zh);
    # for actual solutions only, not for artificial evaluations.
    K=(1.95+3.9/math.log(X)+19.5/math.log(X)**2)/math.log(X)
    eps=K*math.sqrt(d/(a-zh)+a/bl**2)
    def H(b):
        q=(d*b*b+e*b)/a+a
        return (li(q)-d)/b-e
    pad=max(5e-8,2e-13*e)
    hl,hh=H(bl),H(bh)
    if hl>eps+pad or hh < -pad:return None
    if hl < -pad:
        bl=brentq(lambda x:H(x)+pad,bl,bh,xtol=1e-6,rtol=1e-13)
    if hh>eps+pad:
        bh=brentq(lambda x:H(x)-eps-pad,bl,bh,xtol=1e-6,rtol=1e-13)
    return bl-1e-4,bh+1e-4

def run(X,U,A,exact=False):
    B0=math.sqrt(X)
    B1=math.sqrt(U*math.log(U))
    assert (A+1)*B1 < X
    assert U <= 10**19 and X>=10**6
    stats=Counter()
    hits=[]
    strong=[]
    widths=[]
    tic=time.monotonic()
    for a in range(2,A+1):
        p0=a*B0
        p1=(a+1)*B1
        zpad=(2*a)/(X-a)+1e-12
        zlo=max(0., li(U)/U-E(X)/X-zpad)
        zhi=min(1., li(X)/X+zpad)
        tlo=R(p0)
        thi=R(p1)+terr(p0)
        dl=max(1,math.ceil((a-zhi)/(thi-1/a)-1e-10))
        dh=min(a-1,math.floor((a-zlo)/(tlo-1/a)+1e-10))
        stats['ad_total']+=a-1
        for d in range(dl,dh+1):
            stats['ad_tested']+=1
            br=branch(a,d,X,U,B0,B1)
            if br is None:continue
            stats['ad_branches']+=1
            bl,bh,zl,zh=br
            Bcnt=max(0,math.floor(bh)-math.ceil(bl)+1)
            stats['base_interval_counts']+=Bcnt
            lo,hi,g=e_bounds(a,d,br)
            ecnt=max(0,(hi-lo)//g+1)
            widths.append((a,d,bl,bh,lo,hi,g,Bcnt,ecnt))
            stats['e_values']+=ecnt
            mclass=a//g
            inv=pow(d//g,-1,mclass) if mclass>1 else 0
            for e in range(lo,hi+1,g):
                z=second_interval(a,d,e,br,X)
                if z is None:continue
                l,h=z
                stats['e_nonempty']+=1
                stats['sum_second_width']+=h-l
                stats['lattice_uniform_expected']+=(h-l)/mclass
                residue=(-(e//g)*inv)%mclass
                first=math.ceil(l)
                first+=(residue-first)%mclass
                for b in range(first,math.floor(h)+1,mclass):
                    stats['lattice']+=1
                    if not(1<=e<b and d<b and a<b):continue
                    c=(d*b+e)//a
                    if not(1<=c<b and c!=a):continue
                    if math.gcd(a,b)>1 or math.gcd(c,b)>1 or math.gcd(a,c)>1:continue
                    p=a*b+c
                    q=c*b+a
                    n=a*c
                    m=e*b+d
                    if not X<=q<U:continue
                    stats['coprime']+=1
                    # exact theorem bounds valid in this experiment, padded numerically
                    lp,lq=li(p),li(q)
                    ep,eq=E(p),E(q)
                    padp=max(1e-4,2e-13*lp)
                    padq=max(1e-4,2e-13*lq)
                    if not (lp-ep-padp<=n<=lp+padp and lq-eq-padq<=m<=lq+padq):continue
                    stats['both_bounds']+=1
                    if not (sp.isprime(p) and sp.isprime(q)):continue
                    stats['both_prime']+=1
                    strong.append((b,a,c,d,e,p,q,n,m))
    dt=time.monotonic()-tic
    print('X,U,A',X,U,A,'seconds',dt,'stats',dict(stats),flush=True)
    print('branches top',sorted(widths,key=lambda t:t[-1],reverse=True)[:5],flush=True)
    print('prime_candidates',strong[:100],len(strong),flush=True)
    if exact:
        for i,(b,a,c,d,e,p,q,n,m) in enumerate(strong):
            pn=int(sp.primepi(p))
            if pn==n:
                stats['p_exact']+=1
                qm=int(sp.primepi(q))
                if qm==m:hits.append((b,a,c,d,e,p,q,n,m))
            if (i+1)%10==0:print('verified',i+1,'of',len(strong),flush=True)
        print('exact',dict(stats),'hits',hits,'seconds',time.monotonic()-tic,flush=True)
    return stats,strong,widths

if __name__=='__main__':
    import sys
    X,U,A=map(int,sys.argv[1:4])
    run(X,U,A,exact='--exact' in sys.argv)
