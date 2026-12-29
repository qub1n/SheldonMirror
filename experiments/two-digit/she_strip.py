"""Experimental (NOT certified) e-free affine-strip search for fixed (a,d).
Floors and lattice counting are exact Python ints; analytic enclosure uses floats.
"""
import math,time,random
from fractions import Fraction
from collections import Counter
import sympy as sp
from she_direct import branch, e_bounds, li, E, R, terr

def floor_sum(n,m,a,b):
    # signed coefficients, Euclidean recurrence, mathematical floor
    assert n>=0 and m>0
    ans=0
    while True:
        qa,a=divmod(a,m); qb,b=divmod(b,m)
        ans+=qa*n*(n-1)//2+qb*n
        y=a*n+b
        if y<m:return ans
        n,b=divmod(y,m)
        m,a=a,m

def form(s,t):
    m=math.lcm(s.denominator,t.denominator)
    return int(s*m),int(t*m),m

def affine_sum(line,l,r):
    a,b,m=line
    return floor_sum(r-l+1,m,a,b+a*l)

def count_strip(lo,hi,l,r):
    return affine_sum(hi,l,r)+affine_sum(tuple(-x if i<2 else x for i,x in enumerate(lo)),l,r)+r-l+1

def points(lo,hi,l,r,stat):
    # Both affine boundaries parallel, ordered everywhere.
    if l>r:return
    num=count_strip(lo,hi,l,r);stat['floor_count_calls']+=1
    assert num>=0
    if not num:return
    if l==r:
        a,b,m=lo; cl=-((-a*l-b)//m)
        a,b,m=hi; ch=(a*l+b)//m
        for c in range(cl,ch+1): yield l,c
        return
    mid=(l+r)//2
    yield from points(lo,hi,l,mid,stat)
    yield from points(lo,hi,mid+1,r,stat)

def strip(a,d,bl,bh,zlo,zhi,stat):
    # Conservative wedge for c over this b interval (float pad, not formal)
    cl=max(1.,bl*d/(a-zlo)-.0001)
    ch=bh*d/(a-zhi)+.0001
    bc=(bl+bh)//2;cc=round((cl+ch)/2)
    cl=min(cl,cc);ch=max(ch,cc)
    wb=max(bc-bl,bh-bc); wc=max(cc-cl,ch-cc)
    q0=bc*cc+a; l0=li(q0); L=math.log(q0)
    h0=(a*cc-d*bc)-(l0-d)/bc
    hb=-d-cc/(bc*L)+(l0-d)/bc**2
    hc=a-1/L
    ql=bl*cl+a;qh=bh*ch+a; ll=math.log(ql)
    # Hessian absolute bounds on the full real rectangle.
    mcc=bh/(ql*ll**2)
    mbc=ch/(ql*ll**2)
    mbb=2*ch/(bl**2*ll)+ch**2/(bl*ql*ll**2)+2*(li(qh)+d)/bl**3
    rem=.5*mbb*wb**2+mbc*wb*wc+.5*mcc*wc**2
    eps=math.sqrt(qh)/(bl*ll)*(1.95+3.9/ll+19.5/ll**2)
    # Floating-point padding experimental only.
    pad=1e-5+2e-14*(abs(h0)+abs(hb)*wb+hc*wc+abs(l0/bc)+1)
    if rem>max(eps,1e-9)*.35 and bl<bh:
        mid=(bl+bh)//2
        yield from strip(a,d,bl,mid,zlo,zhi,stat)
        yield from strip(a,d,mid+1,bh,zlo,zhi,stat)
        return
    # h0+hb*(b-bc)+hc*(c-cc) lies [-eps-rem-pad,rem+pad].
    slope=Fraction.from_float(-hb)/Fraction.from_float(hc)
    center=Fraction(cc)-Fraction.from_float(h0)/Fraction.from_float(hc)-slope*bc
    lo=form(slope,center-Fraction.from_float(eps+rem+pad)/Fraction.from_float(hc))
    hi=form(slope,center+Fraction.from_float(rem+pad)/Fraction.from_float(hc))
    stat['strips']+=1
    for b,c in points(lo,hi,bl,bh,stat):
        if cl<=c<=ch:
            yield b,c

def run(X,U,A):
    B0=math.sqrt(X); B1=math.sqrt(U*math.log(U))
    assert (A+1)*B1<X
    stats=Counter();strong=[];bounds=[]
    tic=time.monotonic()
    for a in range(2,A+1):
        p0=a*B0;p1=(a+1)*B1
        zpad=2*a/(X-a)+1e-12
        zlo=max(0.,li(U)/U-E(X)/X-zpad);zhi=min(1.,li(X)/X+zpad)
        dl=max(1,math.ceil((a-zhi)/(R(p1)+terr(p0)-1/a)-1e-10))
        dh=min(a-1,math.floor((a-zlo)/(R(p0)-1/a)+1e-10))
        for d in range(dl,dh+1):
            br=branch(a,d,X,U,B0,B1)
            if br is None:continue
            bl,bh,zlo,zhi=br
            lo,hi,g=e_bounds(a,d,br)
            stats['old_e_count']+=max(0,(hi-lo)//g+1)
            bl,bh=math.ceil(bl),math.floor(bh)
            if bl>bh:continue
            stats['branches']+=1
            stats['first_b_count']+=bh-bl+1
            for b,c in strip(a,d,bl,bh,zlo,zhi,stats):
                stats['lattice']+=1
                e=a*c-d*b
                if not(1<=e<b and d<b and a<b and 1<=c<b and c!=a):continue
                if math.gcd(a,b)>1 or math.gcd(c,b)>1 or math.gcd(a,c)>1:continue
                p=a*b+c;q=c*b+a;n=a*c;m=e*b+d
                if not X<=q<U:continue
                lp,lq=li(p),li(q)
                if not (lp-E(p)-max(1e-4,2e-13*lp)<=n<=lp+max(1e-4,2e-13*lp) and lq-E(q)-max(1e-4,2e-13*lq)<=m<=lq+max(1e-4,2e-13*lq)):continue
                stats['both_bounds']+=1;bounds.append((b,a,c,d,e,p,q,n,m))
                if sp.isprime(p) and sp.isprime(q):
                    strong.append((b,a,c,d,e,p,q,n,m))
    print('X,U,A',X,U,A,'seconds',round(time.monotonic()-tic,3),'stats',dict(stats),flush=True)
    print('prime_candidates',strong,flush=True)
    return stats,strong,bounds

def check_floor():
    rng=random.Random(137)
    for _ in range(10000):
        n=rng.randrange(50); m=rng.randrange(1,100);a=rng.randrange(-200,200);b=rng.randrange(-200,200)
        assert floor_sum(n,m,a,b)==sum((a*i+b)//m for i in range(n))
    for _ in range(1000):
        s=Fraction(rng.randrange(-20,21),rng.randrange(1,21));t=Fraction(rng.randrange(-20,21),rng.randrange(1,21))
        w=Fraction(rng.randrange(0,40),rng.randrange(1,21))
        lo=form(s,t);hi=form(s,t+w);l=rng.randrange(-10,11);r=l+rng.randrange(50)
        act=list(points(lo,hi,l,r,Counter()))
        exp=[(b,c) for b in range(l,r+1) for c in range(math.ceil(s*b+t),math.floor(s*b+t+w)+1)]
        assert act==exp
    print('floor sum / strip randomized reference tests passed',flush=True)
if __name__=='__main__':
    import sys
    check_floor()
    if len(sys.argv)>1:run(*map(int,sys.argv[1:4]))
