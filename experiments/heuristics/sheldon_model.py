import numpy as np
from scipy.special import expi
from math import floor, log, exp, lgamma
# Smooth digit model (NOT certified probability).
# Sample all bases b and leading digits a with logarithmic importance sampling.
# Integrate the remaining digits exactly on a *continuous* digit-product surface.
def estimate(X, k, N=120000, seed=217):
    U=10*X
    lo=max(13, int(np.ceil(exp(log(X)/k))))
    hi=int(floor(exp(log(U*log(U))/k)))
    if hi<lo:return 0.,0.,0
    # Uniformly cover integer bases, use importance weights for log-uniform draws of b+fraction.
    rng=np.random.default_rng(seed+k+int(log(X))*1000)
    z=np.exp(rng.uniform(log(lo),log(hi+1),N))
    b=np.floor(z)
    # hard necessary condition from product bound: (b-1)^(k-1) > b^(k-1)/log(U)
    ok=(k-1)*(-np.log1p(-1/b)) < log(log(U))
    # log-uniform draw a from [1,b); floor, exact reciprocal mass weights
    a=np.floor(np.exp(rng.random(N)*np.log(b)))
    wb=1/np.log1p(1/b)*log((hi+1)/lo) # exact inverse mass of integer b
    wa=np.log(b)/np.log1p(1/a) # exact inverse mass of integer a
    p=a*np.power(b,k-1)
    ell=np.log(p)
    n=expi(ell)
    s=np.log(p/n)
    w=np.exp((k-2)*np.log(s)-lgamma(k-1))
    # conditional distribution on surface product = n.
    # Last nonleading digit: its proportion of log budget ~Beta(1,k-2)
    if k==2: v=np.ones(N)
    else:v=rng.beta(1,k-2,N)
    c=np.exp(-s*v)*b
    q=c*np.power(b,k-1) # leading approximation to reversed number
    m=expi(np.log(q))
    # valid non-zero digits: continuous c below b and at least 1,
    # n and m length constraints (one-way rank reversal allowed)
    rn=np.floor(np.log(n)/np.log(b)).astype(int)+1
    rm=np.floor(np.log(m)/np.log(b)).astype(int)+1
    big=np.maximum(p,q)
    eligible=ok & (big>=X)&(big<U)&(rn>=2)&(rm<=rn)&(rn<=k)&(rm>=1)&(c>=1)&(c<=b-1)
    # Count (b-1)^(k-1) digit rows per a times product density times reversal density times primalities.
    val=np.where(eligible, wb*wa*np.exp((k-1)*np.log(b-1))*w/p * np.exp(-rn*np.log(b))/(ell*np.log(q)), 0.)
    return np.mean(val),np.std(val,ddof=1)/np.sqrt(N),int(np.sum(eligible))
if __name__=="__main__":
    for power in [4,6,8,10,12,15,18,21,24,27]:
        X=10.**power
        r=[(k,*estimate(X,k)) for k in range(2,int(log(10*X)/log(13))+2)]
        print(power,"total",sum(t[1] for t in r),"se",np.hypot.reduce([t[2] for t in r]),"top",[(t[0],round(t[1],15),t[3]) for t in sorted(r,key=lambda t:t[1],reverse=True)[:6]], flush=True)
