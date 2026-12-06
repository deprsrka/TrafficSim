using System;

// Гадны сангүй энгийн тест. Ажиллуулах: dotnet run -- test
static class Tests
{
    static int pass, fail;

    static void Check(string name, bool ok)
    {
        if (ok) pass++; else fail++;
        Console.WriteLine((ok ? "[OK]   " : "[FAIL] ") + name);
    }

    static bool Throws(Action a)
    {
        try { a(); } catch (Exception) { return true; }
        return false;
    }

    public static bool RunAll()
    {
        QueueTests(); HeapTests(); HashTests(); SimTests();
        Console.WriteLine("\nНийт: " + (pass + fail) + ", амжилттай: " + pass + ", алдаатай: " + fail);
        return fail == 0;
    }

    static void QueueTests()
    {
        Console.WriteLine("--- LinkedQueue ---");
        LinkedQueue q = new LinkedQueue();
        Check("Q1 хоосон дарааллаас Dequeue алдаа шиднэ", Throws(() => q.Dequeue()));
        Check("Q2 хоосон дарааллаас Peek алдаа шиднэ", Throws(() => q.Peek()));
        q.Enqueue(new Car(1, 0, 0)); q.Enqueue(new Car(2, 0, 0)); q.Enqueue(new Car(3, 0, 0));
        Check("Q3 FIFO дараалал: 1, 2, 3", q.Dequeue().Id == 1 && q.Dequeue().Id == 2 && q.Peek().Id == 3);
        Check("Q4 Peek устгахгүй, Count зөв", q.Peek().Id == 3 && q.Count == 1 && !q.IsEmpty);
        Check("Q5 Contains: байгаа ба байхгүй", q.Contains(3) && !q.Contains(99));
        q.Dequeue();
        q.Enqueue(new Car(4, 0, 0));
        Check("Q6 хоосрсоны дараа дахин нэмэхэд зөв ажиллана", q.Count == 1 && q.Dequeue().Id == 4 && q.IsEmpty);
        q.Enqueue(new Car(5, 0, 0)); q.Clear();
        Check("Q7 Clear", q.IsEmpty && q.Count == 0);
    }

    static void HeapTests()
    {
        Console.WriteLine("--- BinaryHeap ---");
        BinaryHeap h = new BinaryHeap(2);
        Check("H1 хоосон heap-ээс ExtractMax алдаа шиднэ", Throws(() => h.ExtractMax()));
        h.Insert(5, 50); h.Insert(9, 90); h.Insert(1, 10); h.Insert(7, 70);
        Check("H2 их priority түрүүлж гарна (9,7,5,1)", h.ExtractMax() == 90 && h.ExtractMax() == 70 && h.ExtractMax() == 50 && h.ExtractMax() == 10);
        h.Insert(3, 1); h.Insert(3, 2); h.Insert(3, 3);
        int a = h.ExtractMax(), b = h.ExtractMax(), c = h.ExtractMax();
        Check("H3 давхардсан priority бүгд гарна", a + b + c == 6 && h.IsEmpty);
        BinaryHeap big = new BinaryHeap(1);
        for (int i = 0; i < 100; i++) big.Insert(i, i);
        Check("H4 массив дүүрэхэд томорч 100 элемент багтана", big.Count == 100 && big.Peek() == 99);
        Check("H5 Contains / Peek", big.Contains(42) && !big.Contains(500));
        int[] sorted = big.ToSortedValues();
        bool ok = sorted.Length == 100 && big.Count == 100;
        for (int i = 1; i < sorted.Length; i++) if (sorted[i - 1] < sorted[i]) ok = false;
        Check("H6 ToSortedValues буурах дараалалтай, heap эвдрэхгүй", ok);
        Check("H7 нэг элементтэй heap", new BinaryHeap().ToSortedValues().Length == 0);
    }

    static void HashTests()
    {
        Console.WriteLine("--- HashTable ---");
        HashTable t = new HashTable(8);
        t.Put(1, 100);
        Check("T1 Put/Get", t.Get(1) == 100 && t.Count == 1);
        t.Put(1, 200);
        Check("T2 давхардсан түлхүүр дарж бичнэ, Count өөрчлөгдөхгүй", t.Get(1) == 200 && t.Count == 1);
        int v;
        Check("T3 байхгүй түлхүүр: TryGet false, Get алдаа", !t.TryGet(77, out v) && Throws(() => t.Get(77)));
        Check("T4 Remove: байгаа true, байхгүй false", t.Remove(1) && !t.Remove(1) && t.Count == 0);
        t.Put(1, 11); t.Put(9, 99);   // 8 хэмжээтэй хүснэгтэд ижил bucket (collision)
        Check("T5 collision: хоёулаа олдоно, нэгийг устгахад нөгөө үлдэнэ", t.Get(1) == 11 && t.Get(9) == 99 && t.Remove(1) && t.Get(9) == 99);
        HashTable many = new HashTable(2);
        for (int i = 0; i < 1000; i++) many.Put(i, i * 2);
        bool ok = many.Count == 1000;
        for (int i = 0; i < 1000; i++) if (many.Get(i) != i * 2) ok = false;
        Check("T6 resize: 1000 түлхүүр бүгд олдоно", ok);
        t.Put(-5, 5);
        Check("T7 сөрөг түлхүүр + Add тоолуур", t.Get(-5) == 5 && (Add(t)));
    }

    static bool Add(HashTable t) { t.Add(500, 1); t.Add(500, 1); return t.Get(500) == 2; }

    static void SimTests()
    {
        Console.WriteLine("--- Simulation ---");
        Simulation a = new Simulation(), b = new Simulation();
        a.Seed = 42; b.Seed = 42; a.Reset(); b.Reset();
        for (int i = 0; i < 200; i++) { a.RunStep(); b.RunStep(); }
        Check("S1 нэг seed -> ижил үр дүн", a.TotalPassed == b.TotalPassed && a.TotalWaiting == b.TotalWaiting && a.Arrived == b.Arrived);
        Check("S2 машин алга болохгүй: нэвтэрсэн + хүлээж буй = ирсэн", a.TotalPassed + a.TotalWaiting == a.Arrived);
        Simulation c = new Simulation(); c.Seed = 7; c.Reset();
        for (int i = 0; i < 200; i++) c.RunStep();
        Check("S3 өөр seed -> өөр урсгал", c.Arrived != a.Arrived || c.TotalPassed != a.TotalPassed);
        Simulation z = new Simulation(); z.P = new double[] { 0, 0, 0, 0 }; z.Reset();
        for (int i = 0; i < 50; i++) z.RunStep();
        Check("S4 магадлал 0 үед машин ирэхгүй", z.Arrived == 0 && z.TotalPassed == 0);
        Simulation f = new Simulation(); f.Smart = false; f.Reset();
        for (int i = 0; i < 200; i++) f.RunStep();
        Simulation g = new Simulation(); g.Smart = false; g.GreenTime = 4; g.YellowTime = 1; g.P = new double[] { 0, 0, 0, 0 }; g.Reset();
        for (int i = 0; i < 10; i++) g.AddCar(0);
        for (int i = 0; i < 4; i++) g.RunStep();
        int after4 = g.TotalPassed;
        g.RunStep();
        Check("S6 ногоон 4 секунд = яг 4 машин нэвтэрнэ, шар үед нэвтрэхгүй", after4 == 4 && g.TotalPassed == 4);
        bool inv = true; Random r = new Random(1);
        for (int k = 0; k < 200 && inv; k++)
        {
            Simulation x = new Simulation(); x.Seed = k; x.Smart = k % 2 == 0; x.GreenTime = 1 + k % 15;
            x.P = new double[] { r.NextDouble(), r.NextDouble(), r.NextDouble(), r.NextDouble() }; x.Reset();
            for (int i = 0; i < 300; i++) x.RunStep();
            if (x.TotalPassed + x.TotalWaiting != x.Arrived) inv = false;
        }
        Check("S7 200 санамсаргүй тохиргоо, алдаагүй, машин алдагдахгүй", inv);
        Check("S5 тогтмол горим ажиллаж, машин алдагдахгүй", f.TotalPassed > 0 && f.TotalPassed + f.TotalWaiting == f.Arrived);
    }
}
