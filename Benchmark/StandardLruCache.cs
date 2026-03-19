public class StandardLruCache<TKey, TValue> where TKey : notnull
{
    private readonly int _capacity;
    private readonly Dictionary<TKey, LinkedListNode<(TKey, TValue)>> _cache;
    private readonly LinkedList<(TKey, TValue)> _list;

    public StandardLruCache(int capacity)
    {
        _capacity = capacity;
        _cache = new Dictionary<TKey, LinkedListNode<(TKey, TValue)>>(capacity);
        _list = new LinkedList<(TKey, TValue)>();
    }

    public void Assign(TKey key, TValue value)
    {
        if (_cache.TryGetValue(key, out var node))
        {
            _list.Remove(node);
            _list.AddFirst(node);
            node.Value = (key, value);
        }
        else
        {
            if (_cache.Count >= _capacity)
            {
                var lru = _list.Last;
                _cache.Remove(lru.Value.Item1);
                _list.RemoveLast();
            }
            var newNode = new LinkedListNode<(TKey, TValue)>((key, value));
            _list.AddFirst(newNode);
            _cache.Add(key, newNode);
        }
    }
}