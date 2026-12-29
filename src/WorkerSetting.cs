using System.Text;

// Only this small preferences file is writable by the installing user.
public static class WorkerSetting
{
    public static readonly string FileName = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        "SheldonMirror", "threads.txt");

    public static int Read(int fallback, string? file = null)
    {
        try
        {
            using var stream = File.Open(file ?? FileName, FileMode.Open, FileAccess.Read, FileShare.Read);
            Span<byte> bytes = stackalloc byte[16];
            if (stream.Length is > 0 and <= 16)
            {
                stream.ReadExactly(bytes[..(int)stream.Length]);
                if (int.TryParse(Encoding.ASCII.GetString(bytes[..(int)stream.Length]), out int n) && n > 0)
                    return Math.Min(n, Environment.ProcessorCount);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        return Math.Clamp(fallback, 1, Environment.ProcessorCount);
    }

    public static void Write(int n, string? file = null)
    {
        if (n < 1 || n > Environment.ProcessorCount) throw new ArgumentOutOfRangeException(nameof(n));
        using var stream = File.Open(file ?? FileName, FileMode.Open, FileAccess.Write, FileShare.None);
        stream.Write(Encoding.ASCII.GetBytes(n.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        stream.SetLength(stream.Position);
        stream.Flush(true);
    }
}
