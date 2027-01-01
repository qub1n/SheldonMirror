if (args is ["--circle"])
{
    Circle.Check();
    return;
}

if (args is ["--congruence"])
{
    Congruence.Check();
    return;
}

if (args is ["--audit-mirrors",var oldFile,var newFile])
{
    MirrorAudit.Run(oldFile,newFile);
    return;
}

if (args is ["--slots", var csv])
{
    PrimeSlots.Run(csv);
    return;
}

if (args is ["--cofactor",var pc,var first,var last])
{
    Cofactor.Run(pc,int.Parse(first),int.Parse(last));
    return;
}

if (args is ["--fractions",var path])
{
    Fractions.Run(path);
    return;
}

Console.Error.WriteLine("Choose --circle, --congruence, --audit-mirrors old new, --slots csv, --cofactor primecount first last or --fractions csv.");
if (args.Length != 0) Environment.ExitCode = 2;
