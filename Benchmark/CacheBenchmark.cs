using BenchmarkDotNet.Attributes;
using System.Text;
using LRUCache;

[MemoryDiagnoser]
public class CacheBenchmark
{
    private Cache _myCache;
    private Dictionary<string, byte[]> _stdDict;
    private byte[][] _keys;
    private byte[][] _values;
    private string[] _stringKeys;

    [Params(10000000)]
    public int Operations;

    [GlobalSetup]
    public void Setup()
    {
        _myCache = new Cache(Operations, Operations * 128);
        _stdDict = new Dictionary<string, byte[]>();
        
        _keys = new byte[Operations][];
        _values = new byte[Operations][];
        _stringKeys = new string[Operations];

        for (int i = 0; i < Operations; i++)
        {
            var keyStr = $"key_{i}";
            _keys[i] = Encoding.UTF8.GetBytes(keyStr);
            _values[i] = Encoding.UTF8.GetBytes($"value_data_{i}");
            _stringKeys[i] = keyStr;
        }
    }

    [Benchmark]
    public void OptimizedCache_Assign()
    {
        for (int i = 0; i < Operations; i++)
        {
            _myCache.Assign(_keys[i], _values[i]);
        }
    }

    [Benchmark]
    public void StandardDict_Add()
    {
        for (int i = 0; i < Operations; i++)
        {
            _stdDict[_stringKeys[i]] = _values[i];
        }
    }
}