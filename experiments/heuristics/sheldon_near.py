import numpy as np
from scipy.special import expi
from math import log,lgamma
def test(b,k,N=3_000_000,eps=.10):
  rng=np.random.default_rng(20261229+b+k)
  totals=np.zeros(6)
  for start in range(0,N,150_000):
    D=rng.integers(1,b,size=(k,min(150_000,N-start)),dtype=np.int64)
    p=np.zeros(D.shape[1],dtype=np.int64)
    q=p.copy()
    for i in range(k):
      p=p*b+D[i]
      q=q*b+D[-i-1]
    n=np.prod(D,axis=0,dtype=np.int64)
    lp=expi(np.log(p))
    lq=expi(np.log(q))
    # For exact integer windows, simple relative ±eps.
    prodnear=(np.abs(n-lp)<eps*lp)&(p!=q)&(n>=b)
    sr=np.log(p/lp)
    expectedp=2*eps*lp/p*np.exp((k-2)*np.log(sr)-lgamma(k-1))
    nn=n[prodnear]
    probq=lq[prodnear]
    mm=np.zeros(nn.shape,np.int64)
    nnc=nn.copy()
    r=np.zeros(nn.shape,np.int64)
    while np.any(nnc):
      nz=nnc>0
      mm[nz]=mm[nz]*b+nnc[nz]%b
      nnc[nz]//=b
      r[nz]+=1
    br=np.power(float(b),r)
    lower=np.maximum(1,probq*(1-eps))
    upper=np.minimum(br-1,probq*(1+eps))
    expectedq=np.maximum(upper-lower,0)/br
    nearq=(np.abs(mm-probq)<eps*probq)
    totals += [len(p),float(np.sum(expectedp)),np.count_nonzero(prodnear),np.sum(expectedq),np.count_nonzero(nearq),np.sum(nearq & ((p[prodnear]%2)!=0) & ((q[prodnear]%2)!=0))]
  return totals
if __name__=="__main__":
 for X in (10**12,10**15):
  for k in range(2,9):
    b=int((10*X)**(1/k))
    if b<2:continue
    print(X,k,b,*test(b,k,N=3_000_000 if k>=3 else 12_000_000),flush=True)
