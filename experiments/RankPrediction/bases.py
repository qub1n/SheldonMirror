"""Descriptive comparisons, not rejection filters. Run from repository root."""
import csv
from collections import Counter
import math
import numpy as np

def load(path):
    with open(path, encoding="utf-8-sig") as src:
        return [tuple(map(int, row[:5])) for row in list(csv.reader(src))[1:]]

rows = load("data/mirror-k2-400m.csv")
reference = load("data/mirrors-100m.csv")
assert len(rows)==len(set(rows))
for b,p,q,n,m in rows:
    assert 2<=b<=40000 and q<=400000000 and len({p,q,n,m})==4
assert {r for r in rows if r[2]<=10**8} == {r for r in reference if r[2]<r[0]**2}

# pi(b^2-1), exact by a segmented sieve for 2 <= b <= 20000.
small=np.ones(40001,dtype=bool)
small[:2]=False
for i in range(2,201):
    if small[i]: small[i*i::i]=False
primes=np.flatnonzero(small)
counts=np.zeros(40001,dtype=np.int64)
b=2
total=0
for start in range(0,400000000,4000000):
    stop=start+4000000
    segment=np.ones(stop-start,dtype=bool)
    if start==0: segment[:2]=False
    for p in primes:
        p=int(p)
        if p*p>=stop: break
        lo=max(p*p,((start+p-1)//p)*p)
        segment[lo-start::p]=False
    cursor=0
    for _,p,q,n,m in rows:
        for x,index in ((p,n),(q,m)):
            if start<=x<stop:
                assert segment[x-start] and total+int(segment[:x-start+1].sum())==index
    while b<=20000 and b*b<=stop:
        nxt=b*b-start
        total+=int(segment[cursor:nxt].sum())
        counts[b]=total
        cursor=nxt
        b+=1
    total+=int(segment[cursor:].sum())
counts[20001:]=total
assert counts[10000]==5761455
bases=np.arange(2,40001)
def opportunities(ranks):
    e=ranks//bases
    return np.maximum(e-1,0)*np.maximum(e-2,0)//2+np.minimum(ranks%bases,np.maximum(0,e-1))

def report(title,previous,upper):
    hits=[r for r in rows if previous<r[2]<=upper]
    observed=Counter(r[0] for r in hits)
    number=np.array([observed[b] for b in bases])
    trials=opportunities(np.minimum(counts[2:],counts[math.isqrt(upper)]))
    trials-=opportunities(np.minimum(counts[2:],counts[math.isqrt(previous)]))
    assert np.all(number<=trials)
    print(title,len(hits),"unique bases",len(observed),"rank pairs",trials.sum())
    print("group | hits | trials | per billion | expected by trials | expected weighted | expected local")
    weight=trials/(bases.astype(float)**2)
    model=weight.copy()
    for r in primes[primes<=31]:
        model[(bases*bases-1)%r==0]*=r/(r-1)
    def group(name,mask):
        n=number[mask].sum()
        t=trials[mask].sum()
        if t:
            print(name,n,t,round(n*1e9/t,2),*(round(len(hits)*v[mask].sum()/v.sum(),2) for v in (trials,weight,model)))
    for k in [2,3,5,7]:
        group(f"divisible by {k}", bases%k==0)
        group(f"±1 modulo {k}", (bases*bases-1)%k==0)
    group("prime",small[bases])
    group("odd composite", (~small[bases])&(bases%2==1))
    group("coprime 30",np.gcd(bases,30)==1)
    group("multiples 6",bases%6==0)
    for lo,hi in [(2,999),(1000,4999),(5000,9999),(10000,14999),(15000,19999),(20000,29999),(30000,40000)]:
        group((lo,hi),(bases>=lo)&(bases<=hi))
    failures=[]
    wrong_d=0
    for b,p,q,n,m in hits:
        a,c=divmod(p,b)
        d,e=divmod(n,b)
        assert q==c*b+a and m==e*b+d and 0<d<e<b and p<q and q<b*b
        guess=c/(a/d+math.log(c/a))
        wrong_d+=int(abs(a/(c/e-math.log(c/a))-d)>=.5)
        if abs(guess-e)>=.5: failures.append((b,p,q,n,m,guess,e))
    print("wrong d",wrong_d,"wrong e",len(failures),failures[:4])
    print("product",[(b,p,q) for b,p,q,n,m in hits if (p//b)*(p%b) in (n,m)])
    print("repeats",[(b,f) for b,f in observed.items() if f>1])
report("original",0,10**8)
report("additional",10**8,4*10**8)
report("all",0,4*10**8)
