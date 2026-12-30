using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

internal static class ProductBenchmark
{
    internal static void Run(string? path)
    {
        var boxes=path != null ? JsonSerializer.Deserialize<List<Box>>(File.ReadAllText(path),
            new JsonSerializerOptions{NumberHandling=JsonNumberHandling.AllowReadingFromString})! :
            new long[]{1_000_003,1_848_901,2_800_211,9_350_001}.Select(b =>
                new Box(1_000_000_000_000,9_999_999_999_999,
                    [new(b,b),new(2,3162277),new(2,3162277),new(1,3162276)],2)).ToList();
        HashSet<Candidate> controls=[];
        foreach(var line in File.ReadLines("data/direct-two-digit-candidates.csv").Skip(1))
        {
            var f=line.Split(',').Skip(1).Select(long.Parse).ToArray();
            long b=f[0],a=f[1],c=f[2],d=f[3];
            controls.Add(new(b,f[5],f[6],f[7],f[8]));
            boxes.Add(new(17,Numbers.Max,[new(b,b),new(a-1,a+1),new(c-2,c+2),new(d,d)],2));
        }
        HashSet<Candidate>? reference=null;
        var times=new[]{new List<double>(),new List<double>()};
        foreach(bool direct in new[]{false,true,false,true,true,false,true,false,false,true})
        {
            var timer=Stopwatch.StartNew();
            List<Candidate> hits=[];
            var solver=new Search(hits.Add,productBands:direct);
            var stack=new List<Box>();
            foreach(var initial in boxes)
            {
                stack.Add(initial with {Axes=initial.Axes.ToArray()});
                while(stack.Count>0)
                {
                    var box=stack[^1];
                    stack.RemoveAt(stack.Count-1);
                    solver.Step(box,stack);
                }
            }
            timer.Stop();
            reference??=hits.ToHashSet();
            if(controls.Count!=21 || !controls.IsSubsetOf(reference) || !reference.SetEquals(hits)
                || hits.Count!=reference.Count) throw new Exception("inconsistent product leaves");
            times[direct?1:0].Add(timer.Elapsed.TotalMilliseconds);
            Console.WriteLine($"input={boxes.Count} direct={direct} ms={timer.Elapsed.TotalMilliseconds:F2} hits={hits.Count} boxes={solver.Stats["boxes"]} bands={solver.Stats.GetValueOrDefault("product band")} pairs={solver.Stats.GetValueOrDefault("product pairs")}");
        }
        double Median(int i) => times[i].Skip(1).Order().Skip(1).Take(2).Average();
        Console.WriteLine($"Warm median original={Median(0):F2} direct={Median(1):F2} ratio={Median(0)/Median(1):F3}");
    }
}
