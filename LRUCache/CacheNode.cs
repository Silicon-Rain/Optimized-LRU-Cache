namespace LRUCache;

public struct CacheNode
{
    public int KeyOffset;
    public int KeyLength;
    public int ValueOffset;
    public int ValueLength;

    public int PrevIndex;
    public int NextIndex;

    public int NextInChain; 
        
    public uint FullHash; 
}