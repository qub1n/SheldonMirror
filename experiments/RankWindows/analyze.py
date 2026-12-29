import numpy as np
from scipy.special import expi
from scipy.stats import rankdata, norm, chi2_contingency
import subprocess
from pathlib import Path
import sys
root = Path(__file__).resolve().parents[2]
def band(x):
    t = np.log(x)
    return 1.95 * np.sqrt(x) * (1 + 2/t + 10/t**2) / t

def window(rows):
    b,p,q,n,m,u,v = rows.T
    return np.maximum(abs(n-expi(np.log(p)))/band(p), abs(m-expi(np.log(q)))/band(q))

def corr(x,y,b):
    # Correlation influence function, clustered by base.
    a = (x-x.mean())/x.std()
    d = (y-y.mean())/y.std()
    r = (a*d).mean()
    z = a*d - r*(a*a + d*d)/2
    g = np.bincount(np.unique(b,return_inverse=True)[1], weights=z)
    se = np.linalg.norm(g)/len(x)
    return f"{r:.5f} [{r-1.96*se:.5f},{r+1.96*se:.5f}] p={2*norm.sf(abs(r/se)):.4g}"

def report(rows, width):
    b,p,q,n,m,u,v = rows.T
    x,y = u-n, v-m
    a,d = x/band(p), y/band(q)
    print(width,len(b),len(set(b)),"signed",corr(a,d,b),"magnitudes",corr(abs(a),abs(d),b))
    print("r raw",np.corrcoef(x,y)[0,1],np.corrcoef(abs(x),abs(y))[0,1],"rho",np.corrcoef(rankdata(x),rankdata(y))[0,1],np.corrcoef(rankdata(abs(x)),rankdata(abs(y)))[0,1])
    print("like signs",sum(x*y>0),"zeros",sum(x==0),sum(y==0),sum((x==0)&(y==0)))
    prob = 1/(4*width**2*band(p)*band(q))
    print("model prob",prob.mean(),1/prob.mean(),"expected",prob.sum(), "near",sum(np.maximum(abs(a),abs(d))<=width/4))
    print("best", rows[np.argmin(abs(x)+abs(y))],min(abs(x)+abs(y)))

destination=root/'data/rank-windows.csv'
rows=np.loadtxt(sys.argv[1] if len(sys.argv)>1 else destination,dtype=np.int64,delimiter=',',skiprows=1)
assert len(np.unique(rows[:,:3],axis=0))==len(rows)
data=rows[window(rows)<=192]
if len(sys.argv)>1:
    with destination.open('w', newline='') as out:
        np.savetxt(out,data,fmt='%d',delimiter=',',header='base,p,q,n,m,pi_p,pi_q',comments='')
b,p,q,n,m,u,v=data.T
assert np.all((p//b==q%b)&(p%b==q//b)&(n==p//b*(p%b))&(m==n%b*b+n//b))
x,y=u-n,v-m
rng=np.random.default_rng(42)
if len(sys.argv)>2:
    # Independent backend, both counts and a unit jump at each prime.
    indices=np.union1d(np.random.default_rng(73).choice(len(data),64,replace=False),
                        np.flatnonzero((window(data)<3)|(x==0)|(y==0)|(abs(y)<5)))
    for i in indices:
        for value,rank in [(p[i],u[i]),(q[i],v[i])]:
            for delta in (0,-1):
                got=int(subprocess.check_output([sys.argv[2],str(value+delta),'-g','-t1']))
                assert got==rank+delta,(value,got,rank)
    print("Gourdon checked",len(indices))

pairs=np.stack([b,np.minimum(p,q),np.maximum(p,q)],axis=1)
unique=np.unique(pairs,axis=0,return_index=True)[1]
print("distinct unordered pairs within base",len(unique))
print("one orientation only",corr(abs(x[unique])/band(p[unique]),abs(y[unique])/band(q[unique]),b[unique]))
print("raw signed",corr(x,y,b),"raw absolute",corr(abs(x),abs(y),b))
for w in (192,96,48,24):
    report(data[window(data)<=w],w)
for lo,hi in [(16000,30000),(50000,90000),(170000,300000)]:
    sample=data[(b>=lo)&(b<hi)]
    report(sample,192)
print("exact X",data[x==0],"exact Y",data[y==0])
for w in (48,24,12,6,3,1):
    print("scaled residual window",w,sum((abs(x)<=w*band(p))&(abs(y)<=w*band(q))),sum(window(data)<=w))
for z in [50000,25000,10000,5000,2000,1000,0]:
    e=np.minimum(1,(2*z+1)/(384*band(p)))*np.minimum(1,(2*z+1)/(384*band(q)))
    print("absolute tolerance, observed, model",z,sum((abs(x)<=z)&(abs(y)<=z)),e.sum())

# One random orientation per base for a coarse test of nonlinear dependence.
sel=rng.permutation(len(data))
keep=sel[np.unique(b[sel],return_index=True)[1]]
for i,j in [(x/band(p),y/band(q)),(abs(x)/band(p),abs(y)/band(q))]:
    hist=np.histogram2d(rankdata(i[keep]),rankdata(j[keep]),bins=8)[0]
    print("8x8 chi-square",chi2_contingency(hist)[:3])
print("rows used in chi-square",len(keep))
