using LRUCache.Internal;

namespace LRUCache;

public class Cache
{
    private readonly CacheNode[] _nodes;
    private readonly byte[] _buffer;
    private readonly int[] _buckets;

    private readonly BufferAllocator _allocator;
    private readonly HashIndex _hashIndex;
    private readonly LruTracker _lruTracker;

    public Cache(int capacity, int bufferSize)
    {
        _nodes = new CacheNode[capacity + 1];
        _buffer = new byte[bufferSize];
        _buckets = new int[capacity * 2];

        _allocator = new BufferAllocator(_nodes, _buffer);
        _hashIndex = new HashIndex(_nodes, _buckets);
        _lruTracker = new LruTracker(_nodes, capacity);
    }

    public void Assign(ReadOnlySpan<byte> key, ReadOnlySpan<byte> value)
    {
        int nodeIdx = _hashIndex.FindNode(key, _buffer);

        if (nodeIdx != -1)
        {
            _allocator.Write(nodeIdx, key, value);
            _lruTracker.MoveToFront(nodeIdx);
            return;
        }

        if (!_lruTracker.TryPopFreeIndex(out nodeIdx))
        {
            nodeIdx = _lruTracker.GetLruIndex();
            _hashIndex.Unlink(nodeIdx);
        }

        _allocator.Write(nodeIdx, key, value);
        
        uint hash = _hashIndex.FastHash(key);
        _nodes[nodeIdx].FullHash = hash;
        
        _hashIndex.Link(nodeIdx);
        _lruTracker.MoveToFront(nodeIdx);   
    }

    public bool TryGet(ReadOnlySpan<byte> key, Span<byte> destination, out int bytesWritten)
    {
        int nodeIdx = _hashIndex.FindNode(key, _buffer);
        if (nodeIdx == -1)
        {
            bytesWritten = 0;
            return false;
        }

        _lruTracker.MoveToFront(nodeIdx);
        
        ref var node = ref _nodes[nodeIdx];
        var valueSpan = new ReadOnlySpan<byte>(_buffer, node.ValueOffset, node.ValueLength);
        
        valueSpan.CopyTo(destination);
        bytesWritten = node.ValueLength;
        return true;
    }

    public void Remove(ReadOnlySpan<byte> key)
    {
        int nodeIdx = _hashIndex.FindNode(key, _buffer);
        if (nodeIdx != -1)
        {
            _hashIndex.Unlink(nodeIdx);
            _lruTracker.RemoveFromListAndPool(nodeIdx);
        }
    }
}
