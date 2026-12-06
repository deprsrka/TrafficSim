using System;

// Массивт суурилсан хоёртын max-heap (priority queue). Priority их байх тусам түрүүлж гарна.
class BinaryHeap
{
    int[] pri;
    int[] val;
    int count;

    public BinaryHeap(int capacity = 4)
    {
        if (capacity < 1) capacity = 1;
        pri = new int[capacity]; val = new int[capacity];
    }

    public int Count { get { return count; } }
    public bool IsEmpty { get { return count == 0; } }

    // O(log n)
    public void Insert(int priority, int value)
    {
        if (count == pri.Length) Grow();     // дүүрсэн бол массивыг 2 дахин томруулна
        int i = count++;
        pri[i] = priority; val[i] = value;
        SiftUp(i);
    }

    // O(log n): хамгийн их priority-той утгыг гаргана
    public int ExtractMax(out int priority)
    {
        if (count == 0) throw new InvalidOperationException("Heap хоосон");
        int top = val[0]; priority = pri[0];
        count--;
        pri[0] = pri[count]; val[0] = val[count];
        if (count > 0) SiftDown(0);
        return top;
    }

    public int ExtractMax() { int p; return ExtractMax(out p); }

    // O(1)
    public int Peek()
    {
        if (count == 0) throw new InvalidOperationException("Heap хоосон");
        return val[0];
    }

    // O(n): утгаар хайна
    public bool Contains(int value)
    {
        for (int i = 0; i < count; i++) if (val[i] == value) return true;
        return false;
    }

    // O(n log n): heap-ийг эвдэлгүй, буурах дарааллаар эрэмбэлсэн утгуудыг буцаана
    public int[] ToSortedValues()
    {
        BinaryHeap copy = new BinaryHeap(count == 0 ? 1 : count);
        for (int i = 0; i < count; i++) copy.Insert(pri[i], val[i]);
        int[] res = new int[count];
        for (int i = 0; i < res.Length; i++) res[i] = copy.ExtractMax();
        return res;
    }

    void SiftUp(int i)
    {
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (pri[i] <= pri[parent]) break;
            Swap(i, parent); i = parent;
        }
    }

    void SiftDown(int i)
    {
        while (true)
        {
            int l = 2 * i + 1, r = l + 1, big = i;
            if (l < count && pri[l] > pri[big]) big = l;
            if (r < count && pri[r] > pri[big]) big = r;
            if (big == i) break;
            Swap(i, big); i = big;
        }
    }

    void Swap(int a, int b)
    {
        int t = pri[a]; pri[a] = pri[b]; pri[b] = t;
        t = val[a]; val[a] = val[b]; val[b] = t;
    }

    void Grow()
    {
        int[] np = new int[pri.Length * 2], nv = new int[val.Length * 2];
        for (int i = 0; i < count; i++) { np[i] = pri[i]; nv[i] = val[i]; }
        pri = np; val = nv;
    }
}
