"""Small independent exhaustive oracle, intentionally slow; no research filters.
All bases 2 <= b < p, both orientations, exact sieve ranks.
"""
import math,sys

def digits(n,b):
    out=[]
    while n:
        n,d=divmod(n,b)
        out.append(d)
    return out

def reverse(n,b):
    y=0
    while n:
        n,d=divmod(n,b)
        y=y*b+d
    return y

def solve(N):
    sieve=bytearray(b'\x01')*(N+1)
    sieve[:min(2,N+1)]=b'\x00'*min(2,N+1)
    for i in range(2,math.isqrt(N)+1):
        if sieve[i]:sieve[i*i:N+1:i]=b'\x00'*((N-i*i)//i+1)
    ranks=[0]*(N+1);rank=0
    for p in range(N+1):
        rank+=sieve[p];ranks[p]=rank
    out=[]
    for p in range(2,N+1):
        if not sieve[p]:continue
        n=ranks[p]
        for b in range(2,p):
            if math.prod(digits(p,b))!=n:continue
            q=reverse(p,b);m=reverse(n,b)
            if q>N or not sieve[q] or ranks[q]!=m or len({p,q,n,m})!=4:continue
            out.append((b,p,q,n,m))
    return sorted(out)
if __name__=='__main__':
    N=int(sys.argv[1]) if len(sys.argv)>1 else 5000
    print('N:',N,'solutions:',solve(N))
