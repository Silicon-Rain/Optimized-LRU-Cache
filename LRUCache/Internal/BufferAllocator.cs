namespace LRUCache.Internal;

internal struct BufferAllocator
{
    private readonly CacheNode[] _nodes;
    private readonly byte[] _buffer;
    
    private int _tailOffset; 

    public BufferAllocator(CacheNode[] nodes, byte[] buffer)
    {
        _nodes = nodes;
        _buffer = buffer;
        _tailOffset = 0;
    }

    public void Write(int nodeIdx, ReadOnlySpan<byte> key, ReadOnlySpan<byte> value)
    {
        if (_tailOffset + key.Length + value.Length > _buffer.Length)
        {
            Compact();
            
            if (_tailOffset + key.Length + value.Length > _buffer.Length)
            {
                throw new OutOfMemoryException("Item exceeds total buffer capacity.");
            }
        }
        
        ref CacheNode node = ref _nodes[nodeIdx];
        
        node.KeyOffset = _tailOffset;
        node.KeyLength = key.Length;
        key.CopyTo(new Span<byte>(_buffer, _tailOffset, key.Length));
        _tailOffset += key.Length;

        node.ValueOffset = _tailOffset;
        node.ValueLength = value.Length;
        value.CopyTo(new Span<byte>(_buffer, _tailOffset, value.Length));
        _tailOffset += value.Length;
    }

    private void Compact()
    {
        int writePtr = 0;
        int current = _nodes[0].NextIndex;

        while (current != 0)
        {
            int oldKeyOffset = _nodes[current].KeyOffset;
            int keyLen = _nodes[current].KeyLength;
            int oldValueOffset = _nodes[current].ValueOffset;
            int valLen = _nodes[current].ValueLength;

            if (oldKeyOffset != writePtr)
            {
                var data = new Span<byte>(_buffer, oldKeyOffset, keyLen);
                data.CopyTo(new Span<byte>(_buffer, writePtr, keyLen));
                _nodes[current].KeyOffset = writePtr;
            }
            writePtr += keyLen;

            if (oldValueOffset != writePtr)
            {
                var data = new Span<byte>(_buffer, oldValueOffset, valLen);
                data.CopyTo(new Span<byte>(_buffer, writePtr, valLen));
                _nodes[current].ValueOffset = writePtr;
            }
            writePtr += valLen;

            current = _nodes[current].NextIndex;
        }

        _tailOffset = writePtr;
    }
}