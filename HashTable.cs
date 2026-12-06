using System;

// Chaining аргатай hash table (int түлхүүр -> int утга). Дүүрэлт 0.75 давбал 2 дахин томорно.
class HNode
{
    public int Key, Value;
    public HNode Next;
}

class HashTable
{
    HNode[] buckets;
    int count;

    public HashTable(int capacity = 8)
    {
        if (capacity < 1) capacity = 1;
        buckets = new HNode[capacity];
    }

    public int Count { get { return count; } }

    static int Index(int key, int len) { return (key & 0x7fffffff) % len; }

    // O(1) дундаж: байвал дарж бичнэ (давхардсан түлхүүр)
    public void Put(int key, int value)
    {
        int i = Index(key, buckets.Length);
        for (HNode n = buckets[i]; n != null; n = n.Next)
            if (n.Key == key) { n.Value = value; return; }
        HNode nn = new HNode(); nn.Key = key; nn.Value = value; nn.Next = buckets[i];
        buckets[i] = nn; count++;
        if (count > buckets.Length * 3 / 4) Resize();
    }

    // O(1) дундаж
    public bool TryGet(int key, out int value)
    {
        for (HNode n = buckets[Index(key, buckets.Length)]; n != null; n = n.Next)
            if (n.Key == key) { value = n.Value; return true; }
        value = 0; return false;
    }

    public int Get(int key)
    {
        int v;
        if (!TryGet(key, out v)) throw new ArgumentException("Түлхүүр олдсонгүй: " + key);
        return v;
    }

    public int GetOrDefault(int key, int def) { int v; return TryGet(key, out v) ? v : def; }
    public bool ContainsKey(int key) { int v; return TryGet(key, out v); }

    // Тоолуур нэмэх: байхгүй бол delta-аар эхлүүлнэ
    public void Add(int key, int delta) { Put(key, GetOrDefault(key, 0) + delta); }

    // O(1) дундаж
    public bool Remove(int key)
    {
        int i = Index(key, buckets.Length);
        HNode prev = null;
        for (HNode n = buckets[i]; n != null; prev = n, n = n.Next)
            if (n.Key == key)
            {
                if (prev == null) buckets[i] = n.Next; else prev.Next = n.Next;
                count--; return true;
            }
        return false;
    }

    // O(n): бүх зангилааг шинэ хүснэгтэд дахин хуваарилна
    void Resize()
    {
        HNode[] nb = new HNode[buckets.Length * 2];
        for (int b = 0; b < buckets.Length; b++)
        {
            HNode n = buckets[b];
            while (n != null)
            {
                HNode next = n.Next;
                int i = Index(n.Key, nb.Length);
                n.Next = nb[i]; nb[i] = n;
                n = next;
            }
        }
        buckets = nb;
    }
}
