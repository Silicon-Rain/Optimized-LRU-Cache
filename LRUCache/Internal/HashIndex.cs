namespace LRUCache.Internal;

internal readonly struct HashIndex
{
    private readonly CacheNode[] _nodes;
    private readonly int[] _buckets;

    public HashIndex(CacheNode[] nodes, int[] buckets)
    {
        _nodes = nodes;
        _buckets = buckets;
        Array.Fill(_buckets, -1);
    }

    public int FindNode(ReadOnlySpan<byte> key, byte[] buffer) 
    { 
        uint incomingHash = FastHash(key); 
        int bucketIndex = (int)(incomingHash % (uint)_buckets.Length);
        
        int currIndex = _buckets[bucketIndex];

        while (currIndex != -1) 
        {
            ref CacheNode node = ref _nodes[currIndex];

            if (node.FullHash == incomingHash && node.KeyLength == key.Length)
            {
                var storedKey = new ReadOnlySpan<byte>(buffer, node.KeyOffset, node.KeyLength);
                if (storedKey.SequenceEqual(key))
                {
                    return currIndex;
                }
            }

            currIndex = node.NextInChain;
        }
        
        return -1;
    }

    public void Link(int nodeIndex) 
    { 
        int bucketIndex = (int)(_nodes[nodeIndex].FullHash % (uint)_buckets.Length);        
        _nodes[nodeIndex].NextInChain = _buckets[bucketIndex];        
        _buckets[bucketIndex] = nodeIndex;
    }

    public void Unlink(int nodeIndex)
    {
        ref CacheNode nodeToUnlink = ref _nodes[nodeIndex];        
        int bucketIndex = (int)(nodeToUnlink.FullHash % (uint)_buckets.Length);
        
        int currIndex = _buckets[bucketIndex];

        if (currIndex == nodeIndex)
        {
            _buckets[bucketIndex] = nodeToUnlink.NextInChain;
        }
        else
        {
            int prevIndex = currIndex;
            while (prevIndex != -1 && _nodes[prevIndex].NextInChain != nodeIndex)
            {
                prevIndex = _nodes[prevIndex].NextInChain;
            }

            if (prevIndex != -1)
            {
                _nodes[prevIndex].NextInChain = nodeToUnlink.NextInChain;
            }
        }

        nodeToUnlink.NextInChain = -1;
    }

    public uint FastHash(ReadOnlySpan<byte> data)
    {
        uint hash = 2166136261;
        for (int i = 0; i < data.Length; i++)
        {
            hash = (hash ^ data[i]) * 16777619;
        }
        return hash;
    }
}