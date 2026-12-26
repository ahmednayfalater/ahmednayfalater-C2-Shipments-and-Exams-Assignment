using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

// Task 19
BenchmarkRunner.Run<ListTextBenchmarks>();

// MemoryDiagnoser adds the allocated memory and the GC columns.
[MemoryDiagnoser]
public class ListTextBenchmarks
{
    private const string Line = "SH-1001 | Ahmed Mostafa | Berlin to Cairo | Delivered Late";

    [Params(10, 100, 1000)]
    public int Lines;

    [Benchmark(Baseline = true)]
    public string StringConcat()
    {
        string text = "";

        for (int i = 0; i < Lines; i++)
        {
            text += Line + Environment.NewLine;
        }

        return text;
    }

    [Benchmark]
    public string Builder()
    {
        StringBuilder text = new StringBuilder();

        for (int i = 0; i < Lines; i++)
        {
            text.AppendLine(Line);
        }

        return text.ToString();
    }

    [Benchmark]
    public string BuilderWithCapacity()
    {
        int capacity = Lines * (Line.Length + Environment.NewLine.Length);
        StringBuilder text = new StringBuilder(capacity);

        for (int i = 0; i < Lines; i++)
        {
            text.AppendLine(Line);
        }

        return text.ToString();
    }
}
