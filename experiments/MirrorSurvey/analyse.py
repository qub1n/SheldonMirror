"""Run from the repository root with a MirrorSurvey CSV. Only this analysis needs NumPy."""
import csv
import math
import statistics
import sys
from collections import Counter
import numpy as np

source = sys.argv[1]
with open(source, encoding="utf-8-sig") as file:
    rows = [tuple(int(r[key]) for key in ("base","p","q","n","m","k","r","product"))
            for r in csv.DictReader(file)]
limit = max(r[2] for r in rows)
sieve = np.ones(limit+1,dtype=bool)
sieve[:2] = False
for prime in range(2,math.isqrt(limit)+1):
    if sieve[prime]:
        sieve[prime*prime::prime] = False
primes = np.flatnonzero(sieve)
def rank(x):
    return int(primes.searchsorted(x, side="right"))
def digits(x,b):
    out=[]
    while x:
        x,d=divmod(x,b)
        out.append(d)
    return out
def reverse(x,b):
    return sum(d*b**i for i,d in enumerate(reversed(digits(x,b))))
found=set()
for b,p,q,n,m,k,r,t in rows:
    assert p<q and sieve[p] and sieve[q] and rank(p)==n and rank(q)==m
    assert reverse(p,b)==q and reverse(m,b)==n and math.prod(digits(p,b))==t
    assert len(digits(q,b))==k and len(digits(m,b))==r and len({p,q,n,m})==4
    found.add((b,p,q,n,m))
assert len(found)==len(rows)
with open("data/mirror-reference-1e8.csv",encoding="utf-8-sig") as file:
    ref={tuple(map(int,r[:5])) for r in list(csv.reader(file))[1:]}
assert ref <= found

# Controls use the nearest pair of reversed primes with the same base
# and first digit a, and the same digit length of both ranks. Only c varies.
def control(b,p,q):
    a,c=divmod(p,b)
    for step in range(1,b):
        for v in (c-step,c+step):
            if not a<v<b: continue
            u,w=a*b+v,v*b+a
            if w>limit or not (sieve[u] and sieve[w]): continue
            n,m=rank(u),rank(w)
            if n<b or reverse(m,b)==n: continue
            return b,u,w,n,m
def errors(b,p,q,n,m):
    a,c=divmod(p,b)
    d,e=n//b,m//b
    log=math.log(q/p)
    return abs((c/e-a/d)/log-1), abs((q/m-p/n)/log-1)
def predict(b,p,q,n,m):
    a,c=divmod(p,b)
    return round(c/(a/(n//b)+math.log(q/p))) == m//b
def digit_error(b,p,q,n,m):
    a,c=divmod(p,b)
    return abs(c/(a/(n//b)+math.log(c/a))-m//b)
def summary(label,group):
    print(label,len(group),"lengths",Counter((k,r) for *_,k,r,t in group))
    print("relative to ranks",Counter("below" if t<n else "above" if t>m else "match" if t in (m,n)
           else "between" for *_,n,m,k,r,t in group))
    print("positive determinant",sum(q*n>p*m for b,p,q,n,m,*_ in group))
    pairs=[(b,p,q,n,m) for b,p,q,n,m,k,r,t in group if k==2 and n>=b]
    if not pairs: return
    print("K2",len(pairs),"det>0",sum(q*n>p*m for b,p,q,n,m in pairs))
    matches=[(row,control(*row[:3])) for row in pairs]
    matches=[(a,b) for a,b in matches if b]
    for name,sample in [("all",pairs),("paired",[a for a,b in matches]),("control",[b for a,b in matches])]:
        if not sample: continue
        x,y=zip(*(errors(*r) for r in sample))
        deviations = [digit_error(*r) for r in sample]
        print(name,len(sample),"median relative errors, digits and full",statistics.median(x),statistics.median(y),
              "within 1%, 2%, 5%",[sum(v<cut for v in x) for cut in (.01,.02,.05)],
              "correct e",sum(predict(*r) for r in sample), "digits only",
              sum(v<0.5 for v in deviations), "max",max(deviations),"median",statistics.median(deviations))
    print("wins",sum(errors(*a)[0]<errors(*b)[0] for a,b in matches),"/",len(matches))
    print("near product",sorted((min(abs(t/n-1),abs(t/m-1)),b,p,q,n,m,t)
                                 for b,p,q,n,m,k,r,t in group if t not in (n,m))[:4])
summary("full",rows)
summary("discovery",[x for x in rows if x[2]<=10**7])
summary("holdout",[x for x in rows if x[2]>10**7])
print("repeated bases",[item for item in Counter(x[0] for x in rows).items() if item[1]>1])
print("zeros",sum(r[-1]==0 for r in rows),"trailing rank zero",sum(r[4]%r[0]==0 for r in rows))
print("exceptions",[(b,p,q,n,m) for b,p,q,n,m,*_ in rows if q*n<=p*m])
print("product matches", [x for x in rows if x[-1] in x[3:5]])
print("eligible product near misses",sorted((min(abs(t/n-1),abs(t/m-1)),b,p,q,n,m,t)
      for b,p,q,n,m,k,r,t in rows if t not in (n,m) and m%b)[:3])

# Small independent brute force, trying every base through q and both
# rank reversals. Neither the two-digit formula nor a rank prefix filter is used.
brute=set()
for m,q in enumerate(primes[:rank(10000)],1):
    q=int(q)
    for b in range(2,q):
        p=reverse(q,b)
        if 2<=p<q and sieve[p]:
            n=rank(p)
            if reverse(n,b)==m or reverse(m,b)==n:
                brute.add((b,p,q,n,m))
assert brute=={r for r in found if r[2]<=10000}
