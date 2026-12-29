# Completely independent coarse enumeration of all allowed integer b,a and
# *all* c whose first pi interval could match, for a small-scale comparison.
import math, numpy as np
from scipy.special import expi
from collections import Counter
import sympy as sp
from she_direct import run

def brute(X,U,A):
    B0=math.ceil(math.sqrt(X))
    B1=math.floor(math.sqrt(U*math.log(U)))
    ct=Counter(); strong=[]
    b=np.arange(B0,B1+1,dtype=np.int64)
    for a in range(2,A+1):
        # E(p) <= sqrt((a+1)b) * K(ab); lower and upper c endpoints via monotone H(c).
        l=np.log(a*b)
        Emax=np.sqrt((a+1)*b)/l*(1.95+3.9/l+19.5/l**2)+1e-4
        # lower integer c with H(c)=li(ab+c)-ac <= Emax
        lo=np.ones_like(b); hi=b.copy()
        while np.any(lo<hi):
            mid=(lo+hi)//2
            over=expi(np.log(a*b+mid))-a*mid > Emax
            lo=np.where(over,mid+1,lo)
            hi=np.where(over,hi,mid)
        cl=lo
        # first c with H(c)<-1e-4, exclude it
        lo=cl.copy();hi=b.copy()
        while np.any(lo<hi):
            mid=(lo+hi)//2
            pos=expi(np.log(a*b+mid))-a*mid >= -1e-4
            lo=np.where(pos,mid+1,lo)
            hi=np.where(pos,hi,mid)
        ch=lo-1
        # enumerate all c in interval, from c_min to c_max
        for off in range(int(np.max(ch-cl))+1):
            c=cl+off
            n=a*c; d=n//b; e=n%b
            q=c*b+a
            # restrict q and coprimality before evaluating primes
            use=(c<=ch)&(c<b)&(d>=1)&(e>=1)&(c!=a)&(q>=X)&(q<U)&(np.gcd(a,b)==1)&(np.gcd(c,b)==1)&(np.gcd(a,c)==1)
            if not np.any(use):continue
            bu,cu,nu,du,eu,qu=[v[use] for v in (b,c,n,d,e,q)]
            pu=a*bu+cu;mu=eu*bu+du
            lp=expi(np.log(pu));lq=expi(np.log(qu))
            ep=np.sqrt(pu)/np.log(pu)*(1.95+3.9/np.log(pu)+19.5/np.log(pu)**2)
            eq=np.sqrt(qu)/np.log(qu)*(1.95+3.9/np.log(qu)+19.5/np.log(qu)**2)
            mask=(lp-ep-1e-4<=nu)&(nu<=lp+1e-4)&(lq-eq-1e-4<=mu)&(mu<=lq+1e-4)
            ct['both_bounds']+=int(mask.sum())
            for bt,cc,dd,ee,pp,qq,nn,mm in zip(*[v[mask] for v in (bu,cu,du,eu,pu,qu,nu,mu)]):
                if sp.isprime(int(pp)) and sp.isprime(int(qq)):
                    strong.append(tuple(map(int,(bt,a,cc,dd,ee,pp,qq,nn,mm))))
    return ct, strong
if __name__=='__main__':
    X,U,A=10**6,10**8,18
    ct,s=brute(X,U,A)
    print("brute",ct,s,flush=True)
    t,r,_=run(X,U,A,exact=True)
    print("identical bounds survivors",ct['both_bounds']==t['both_bounds'])
    print("identical prime pairs",set(s)==set(r))
    assert ct['both_bounds']==t['both_bounds'] and set(s)==set(r)
