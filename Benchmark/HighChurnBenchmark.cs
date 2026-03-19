using System.Text;
using BenchmarkDotNet.Attributes;
using LRUCache;

[MemoryDiagnoser]
[Orderer(BenchmarkDotNet.Order.SummaryOrderPolicy.FastestToSlowest)]
public class HighChurnBenchmark
{
    private Cache _optimized;
    private StandardLruCache<string, byte[]> _standard;
    
    private byte[][] _keys;
    private byte[][] _values;
    private string[] _stringKeys;

    private const int Capacity = 500; 
    private const int BufferSize = 32768;

    [Params(10000, 50000)]
    public int Iterations;

    [GlobalSetup]
    public void Setup()
    {
        _optimized = new Cache(Capacity, BufferSize);
        _standard = new StandardLruCache<string, byte[]>(Capacity);

        _keys = new byte[Capacity * 2][];
        _values = new byte[Capacity * 2][];
        _stringKeys = new string[Capacity * 2];

        for (int i = 0; i < Capacity * 2; i++)
        {
            _keys[i] = Encoding.UTF8.GetBytes($"k_{i}");
            _values[i] = new byte[64]; 
            new Random(i).NextBytes(_values[i]);
            _stringKeys[i] = $"k_{i}";
        }
    }

    [Benchmark]
    public void Optimized_HighChurn()
    {
        for (int i = 0; i < Iterations; i++)
        {
            int idx = i % (Capacity * 2);
            _optimized.Assign(_keys[idx], _values[idx]);
        }
    }

    [Benchmark]
    public void Standard_HighChurn()
    {
        for (int i = 0; i < Iterations; i++)
        {
            int idx = i % (Capacity * 2);
            _standard.Assign(_stringKeys[idx], _values[idx]);
        }
    }
}