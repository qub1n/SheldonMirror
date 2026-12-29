#include <bits/stdc++.h>
using namespace std;
using u64=uint64_t;
using i64=int64_t;
constexpr int LIMIT=5000000, PHIS=100, PHIN=100000;
vector<int> ps;
vector<uint32_t> cnt(LIMIT+1);
vector<uint32_t> small(PHIS*PHIN);
unordered_map<u64,u64> mem;
u64 isqrt(u64 a){
    u64 r=(u64)sqrtl(a);
    while((__uint128_t)(r+1)*(r+1)<=a)++r;
    while((__uint128_t)r*r>a)--r;
    return r;
}
u64 icbrt(u64 a){
    u64 r=(u64)cbrtl(a);
    while((__uint128_t)(r+1)*(r+1)*(r+1)<=a)++r;
    while((__uint128_t)r*r*r>a)--r;
    return r;
}
void init(){
    vector<bool> composite(LIMIT+1);
    for(int i=2;i<=LIMIT;++i){
        if(!composite[i]){
            ps.push_back(i);
            if((int64_t)i*i<=LIMIT) for(int j=i*i;j<=LIMIT;j+=i) composite[j]=true;
        }
        cnt[i]=ps.size();
    }
    for(int x=0;x<PHIN;++x)small[x]=x;
    for(int s=1;s<PHIS;++s)for(int x=0;x<PHIN;++x)
        small[s*PHIN+x]=small[(s-1)*PHIN+x]-small[(s-1)*PHIN+x/ps[s-1]];
}
u64 phi(u64 x,int a){
    if(a==0)return x;
    if(x==0)return 0;
    if(x<PHIN && a<PHIS)return small[a*PHIN+x];
    if((u64)ps[a-1]>=x)return 1;
    if(x<=LIMIT && (u64)ps[a-1]*ps[a-1]>=x)return cnt[x]-a+1;
    return phi(x,a-1)-phi(x/ps[a-1],a-1);
}
u64 pi(u64 x){
    if(x<=LIMIT)return cnt[x];
    if(isqrt(x)>LIMIT)throw runtime_error("x exceeds supported sieve range");
    auto it=mem.find(x);
    if(it!=mem.end())return it->second;
    u64 a=pi(isqrt(isqrt(x))), b=pi(isqrt(x)), c=pi(icbrt(x));
    i64 sum=phi(x,a)+(i64)(b+a-2)*(b-a+1)/2;
    for(u64 i=a;i<b;++i){
        u64 w=x/ps[i];
        sum-=pi(w);
        if(i<c){
            u64 lim=pi(isqrt(w));
            for(u64 j=i;j<lim;++j)sum-=(i64)pi(w/ps[j])-j;
        }
    }
    return mem[x]=sum;
}
int main(){
    init();
    u64 x;
    while(cin>>x)cout<<x<<" "<<pi(x)<<endl;
}
