# Experimenty s pořadími v číslicových blocích

[Odvození podmínek](../../docs/prime-rank-transfer.md) pracuje s přesnými pořadími na začátcích bloků a s přírůstky uvnitř nich. [Program](Program.cs) ověřuje dílčí podmínky na vybraných dvojicích. Pokusy nemění pokrytí hlavního hledání.

[ResidueBand](ResidueBand.cs) porovnává přípustné intervaly s třídami zbytků modulo mocniny dvou. Kontrolu lze spustit z kořene repozitáře.

~~~powershell
dotnet run -c Release --project experiments/PrimeRankTransfer -- --residue-band
~~~
