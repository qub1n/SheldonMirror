"""Exact digit-DP feasibility/count of x in [lo,hi], rev_b(x) in [mlo,mhi].
x has exactly r canonical digits; reversed integer may have leading zeros.
Counts in O(r * 3^4 * 9) digit-range transitions, independent of base size.
Optional fixed low digits of x refine a product congruence.
"""
from collections import defaultdict
import random

def digits(x,b,r):
    a=[0]*r
    for i in range(r-1,-1,-1):
        x,a[i]=divmod(x,b)
    assert x==0
    return a

def cmp(x,y):return (x>y)-(x<y)

def count_reverse_interval(b,r,lo,hi,mlo,mhi,suffix=()):
    assert b>=2 and r>=1
    assert len(suffix)<=r and all(0<=v<b for v in suffix)
    power=b**r
    lo=max(lo,b**(r-1));hi=min(hi,power-1)
    mlo=max(mlo,0);mhi=min(mhi,power-1)
    if lo>hi or mlo>mhi:return 0
    L,U=digits(lo,b,r),digits(hi,b,r)
    ML,MU=digits(mlo,b,r),digits(mhi,b,r)
    states={(0,0,0,0):1}
    for i in range(r):
        lower=1 if i==0 else 0
        upper=b-1
        if i>=r-len(suffix):
            v=suffix[i-(r-len(suffix))]
            lower=max(lower,v);upper=min(upper,v)
        if lower>upper:return 0
        targets=(L[i],U[i],ML[r-1-i],MU[r-1-i])
        # Each interval has the same four comparisons; use multiplicity.
        edges=sorted({lower,upper+1,*[z for t in targets for z in (t,t+1) if lower<z<upper+1]})
        new=defaultdict(int)
        for l,h in zip(edges,edges[1:]):
            cs=tuple(cmp(l,t) for t in targets)
            for s,n in states.items():
                ns=(s[0] or cs[0],s[1] or cs[1],cs[2] or s[2],cs[3] or s[3])
                # Forward decisions cannot be overturned by following digits.
                if ns[0]<0 or ns[1]>0:continue
                new[ns]+=n*(h-l)
        states=new
    return sum(n for s,n in states.items() if s[0]>=0 and s[1]<=0 and s[2]>=0 and s[3]<=0)

def rev(x,b):
    v=0
    while x:x,d=divmod(x,b);v=v*b+d
    return v

def tests():
    rng=random.Random(137)
    for _ in range(5000):
        b=rng.randrange(2,12);r=rng.randrange(1,5);maxn=b**r
        lo,hi=sorted([rng.randrange(maxn+10),rng.randrange(maxn+10)])
        ml,mh=sorted([rng.randrange(maxn+10),rng.randrange(maxn+10)])
        suf=tuple(rng.randrange(b) for _ in range(rng.randrange(r+1)))
        s=0
        for d in suf:s=s*b+d
        exp=sum(ml<=rev(n,b)<=mh and n%(b**len(suf))==s for n in range(max(lo,b**(r-1)),min(hi,maxn-1)+1))
        act=count_reverse_interval(b,r,lo,hi,ml,mh,suf)
        assert exp==act,(b,r,lo,hi,ml,mh,suf,exp,act)
    assert count_reverse_interval(10,3,120,120,21,21)==1
    assert count_reverse_interval(10**9,2,10**9,10**18-1,0,10**18-1)==10**18-10**9
    print('5000 randomized reference tests + leading-zero and 10^9-base tests passed')
if __name__=='__main__':tests()
