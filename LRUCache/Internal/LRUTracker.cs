namespace LRUCache.Internal;

internal readonly struct LruTracker
{
    private readonly CacheNode[] _nodes;
    private readonly Stack<int> _freeIndexes;

    public LruTracker(CacheNode[] nodes, int capacity)
    {
        _nodes = nodes;
        _freeIndexes = new Stack<int>(capacity);
        
        _nodes[0].PrevIndex = 0;
        _nodes[0].NextIndex = 0;
        for (int i = capacity; i >= 1; i--) _freeIndexes.Push(i);
    }

    public bool TryPopFreeIndex(out int index)
    {
        if (_freeIndexes.Count > 0)
        {
            index = _freeIndexes.Pop();
            return true;
        }

        index = -1;
        return false;
    }

    public void MoveToFront(int index) 
    { 
        int prev = _nodes[index].PrevIndex;
        int next = _nodes[index].NextIndex;

        if (prev != 0 || next != 0) 
        {
            _nodes[prev].NextIndex = next;
            _nodes[next].PrevIndex = prev;
        }

        int currentMru = _nodes[0].NextIndex;

        _nodes[index].PrevIndex = 0;
        _nodes[index].NextIndex = currentMru;

        _nodes[0].NextIndex = index;
        _nodes[currentMru].PrevIndex = index;
    }

    public void RemoveFromListAndPool(int nodeIndex)
    {
        int prev = _nodes[nodeIndex].PrevIndex;
        int next = _nodes[nodeIndex].NextIndex;

        _nodes[prev].NextIndex = next;
        _nodes[next].PrevIndex = prev;

        _nodes[nodeIndex].PrevIndex = 0;
        _nodes[nodeIndex].NextIndex = 0;

        PushFreeIndex(nodeIndex);
    }
    
    public int GetLruIndex() => _nodes[0].PrevIndex;
    public void PushFreeIndex(int index) => _freeIndexes.Push(index);
}