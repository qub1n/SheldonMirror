// Standalone check of the final arithmetic, independent of the sieve and strip inversion.
static class LocalAudit
{
    static bool TrialPrime(long v)
    {
        if (v<2) return false;
        for (long j=2; j<=v/j; j++) if (v%j==0) return false;
        return true;
    }

    public static void Check(string path,int first,int end,int expected,string primecount)
    {
        using var file=File.OpenText(path);
        string? header=file.ReadLine();
        const string prefix="a,c,d,e,b,p,q,side,divisor,fermat2";
        bool withRank=header==prefix+",pi";
        if (!withRank && header!=prefix)
            throw new InvalidDataException("Unexpected header");
        var seen=new HashSet<(long,long,long,long)>();
        int outside=0, factors=0, fermat=0, ranks=0, ascending=0;
        while (file.ReadLine() is string line)
        {
            void CheckRow(bool ok)
            {
                if (!ok) throw new InvalidDataException(line);
            }
            var fields=line.Split(',');
            CheckRow(fields.Length==(withRank ? 11 : 10));
            string pi=withRank ? fields[10] : "";
            long a=long.Parse(fields[0]), c=long.Parse(fields[1]), d=long.Parse(fields[2]),
                 e=long.Parse(fields[3]), b=long.Parse(fields[4]);
            Z p=Z.Parse(fields[5]), q=Z.Parse(fields[6]), n=(Z)a*c;
            long t=Math.Min(a,c);
            CheckRow(t>=first && t<end && a!=c && n<=24_739_954_320_000_000 &&
                     TrialPrime(a) && TrialPrime(c) && seen.Add((a,c,d,e)));
            CheckRow(b>Math.Max(a,c) && (b&1)==0 && d>0 && d<b && e>0 && e<b && (e&1)==1);
            CheckRow(n/b==d && n%b==e && p/b==a && p%b==c && q/b==c && q%b==a);
            if (a<c) ascending++;
            CheckRow(fields[7] is "p" or "q");
            Z x=fields[7]=="p" ? p : q;
            if (x>Numbers.Max)
            {
                CheckRow(fields[8]=="" && fields[9]=="" && pi=="");
                outside++;
                continue;
            }
            CheckRow(p<=Numbers.Max && q<=Numbers.Max);
            if (pi!="")
            {
                CheckRow(fields[8]=="" && fields[9]=="");
                Z target=fields[7]=="p" ? n : (Z)e*b+d;
                Z count=Z.Parse(pi);
                CheckRow(count!=target);
                var info=new ProcessStartInfo(primecount) {
                    UseShellExecute=false, RedirectStandardOutput=true, CreateNoWindow=true,
                    ArgumentList={x.ToString(), "--deleglise-rivat", "--threads=6"}
                };
                using var process=Process.Start(info) ?? throw new Exception("primecount");
                var answer=process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                CheckRow(process.ExitCode==0 && Z.Parse(answer)==count);
                Console.WriteLine($"pi({x})={count} target={target} delta={count-target}");
                ranks++;
            }
            else if (fields[8]!="")
            {
                Z f=Z.Parse(fields[8]);
                CheckRow(fields[9]=="" && f>1 && f<x && x%f==0);
                factors++;
            }
            else
            {
                Z residue=Z.Parse(fields[9]);
                CheckRow(residue!=1 && Z.ModPow(2,x-1,x)==residue);
                fermat++;
            }
        }
        if (seen.Count!=expected || seen.Count==0) throw new InvalidDataException("Row count");
        Console.WriteLine($"verified={seen.Count} a<c={ascending} a>c={seen.Count-ascending} outside={outside} divisors={factors} Fermat={fermat} ranks={ranks}");
    }
}
