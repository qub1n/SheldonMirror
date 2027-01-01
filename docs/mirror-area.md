# Od 73 a 37 k dalšímu zrcadlu přes matici číslic

Navazující [horní mez a znaménko determinantu](determinant-bound.md) využívají součinovou podmínku v obou orientacích.

Pro dvojciferný zápis odvozujeme nutné dělitelnosti. Samy neurčují, pro které determinanty existuje řešení.

## 1. Kde přesně vstupuje index prvočísla

V [rovině číslic](mirror-transfer.md) leží $(a,c)$ na hyperbole $ac=n$. Přidáme druhý řádek, číslice pořadí $(d,e)$. Výchozí matice $S$ má determinant 1.

$$
S=\begin{pmatrix}7&3\\2&1\end{pmatrix},\qquad
S\binom{10}{1}=\binom{73}{21},\qquad
S\binom{1}{10}=\binom{37}{12}.
$$

Oba sloupcové výsledky musí ležet na **stejném diskrétním grafu** $\mathcal G=\{(P_j,j):j\ge1\}$, kde $P_j$ je $j$-té prvočíslo. Graf obsahuje pouze prvočíselné argumenty. Součin navíc předepisuje výšku prvního bodu. Samotné zachování celočíselnosti tyto tři podmínky nezaručí.

Zkusme $X=MS$ s celočíselnou maticí $M$. Každá celočíselná matice číslic $X$ má právě jedno takové vyjádření, neboť

$$
X=\begin{pmatrix}a&c\\d&e\end{pmatrix},\qquad
M=XS^{-1}=\begin{pmatrix}a-2c&7c-3a\\d-2e&7e-3d\end{pmatrix}.
$$

Násobení matice číslic se provádí **před** dosazením nového základu. Na plochu rovnoběžníku obou řádků působí faktor $|\det M|=|ae-cd|$. Jednotková plocha popisuje všechny vratné lineární přenosy celé celočíselné mřížky s celočíselnou inverzí. Jde o transformaci dvojice řádků. Obecné $M$ nemusí přenášet celou křivku $ac=21$ na jedinou jinou hyperbolu.

## 2. Analytická mez z obou pořadí

Pro součinové řešení platí $p=ab+c,\ q=cb+a,\ n=ac=db+e,\ m=eb+d$. Z $n<b$ by vyšlo $m=n$. Proto $d\ge1$. Obě prvočísla jsou větší než základ, a tak jsou $a,c$ nesoudělné s $b$. Proto $e\ne0$. Pro následující důkaz označme

$$
x=\min(p,q)=sb+l,\qquad y=\max(p,q)=lb+s,\qquad
u=\pi(x)=ib+j,\qquad w=\pi(y)=jb+i.
$$

Platí $1\le i<j<b$, $1\le s<l<b$. Definujme $H=l-s$, $R=j-i$, $k=l\cdot i-sj=Hi-Rs$, $\sigma=\operatorname{sgn}(p-q)$. Potom $ae-cd=\sigma k$. Nula je nemožná, neboť $yu-xw=(b^2-1)k$ a z $yu=xw$ by vyšlo $x\mid u$ při $0<u<x$. Znaménko $k$ nepředpokládáme.

Klíčová rovnost propojuje sklon sečny obou bodů na $\mathcal G$ a jejich plochu.

$$
\frac{y-x}{w-u}=\frac H R,\qquad
H=R\frac{x}{u}+k\frac{b+1}{u}.
$$

Druhá rovnost plyne z $Hu-Rx=k(b+1)$. Z lichosti prvočísel plyne $H\ge 2R$. Rovnost by vyžadovala prvočíselnost každého lichého čísla v $(x,y]$. Přitom $a,c\ge2$ (jinak $ac<b$) a obě číslice jsou nesoudělné s $b$. Proto $b\ge5$ a při rovnosti by interval obsahoval $R(b-1)\ge4$ po sobě jdoucí lichá čísla větší než tři, mezi nimiž je násobek tří. Dostáváme tedy bez omezení velikosti

$$
2R<H\le R\frac{x}{u}+\max(k,0),
$$

kde jsme použili $u\ge b+1$.

## 3. Součin zredukuje zbývající možnosti na dělitele

Vraťme se do orientace součinu a položme $h=a-c=\sigma H$, $r=d-e=\sigma R$, $K=ae-cd=\sigma k$. Z $ra=hd-K$ a $rc=hd-K-hr$ plyne

$$
0\equiv r^2(ac-e)\equiv K(K+hr)+r^3\pmod d.
$$

První kongruence je přesně důsledek součinu $ac-e=db$. Proto

$$
\boxed{d\mid C,\qquad C=k^2+\sigma R(kH+R^2).}
$$

Číslo $C$ nemůže být nulové. Jinak by $H=-\sigma k/R-R^2/k$ bylo celé. Kdyby prvočíslo mělo v $R$ větší exponent než v $|k|$, zůstalo by ve jmenovateli prvního zlomku, zatímco ve druhém by se vykrátilo. Proto $k=Rt$ s celým nenulovým $t$, a pak i $t\mid R$. Odtud $H\le|t|+R/|t|\le R+1\le2R$, spor.

Pro každý kladný dělitel $d$ stačí dopočítat

$$
e=d-\sigma R,\qquad i=\min(d,e),\qquad
s=(Hi-k)/R,\qquad l=s+H,\qquad b=(ac-e)/d.
$$

Pro $\sigma=1$ je $(a,c)=(l,s)$, jinak $(s,l)$. Požadujeme celé hodnoty, správné meze číslic a obě prvočíselná pořadí. Podmínka $s>i$ je nutná, protože $u\le(x+1)/2\le sb$ a $u=ib+j$ s $j>0$.
