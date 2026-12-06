using System;

// Алхмаар ажилладаг симуляц. 1 алхам = 1 секунд.
// Алхам бүр: (1) машин ирэх (2) гэрлийн хугацаа хасах (3) ногоон чиглэлээс нэвтрүүлэх (4) статистик шинэчлэх
class Simulation
{
    public static readonly string[] Names = { "Хойд", "Зүүн", "Урд", "Баруун" };

    // Тохиргоо
    public double[] P = { 0.3, 0.3, 0.3, 0.3 };   // чиглэл бүрийн ирэх магадлал
    public int Seed = 42;
    public int GreenTime = 10;                    // тогтмол горимын ногоон
    public int YellowTime = 3;
    public bool Smart = true;                     // Нэмэлт №1: ухаалаг гэрлэн дохио
    public int MinGreen = 5, MaxGreen = 20;

    public int Step { get; private set; }
    public int Arrived { get; private set; }

    Random rnd;
    LinkedQueue[] queues;     // Queue (холбоост жагсаалт): чиглэл бүрийн дараалал
    HashTable arrival;        // Hash Table: машины id -> ирсэн алхам (хүлээлтийг тооцно)
    HashTable waitSum;        // Hash Table: чиглэл -> нийт хүлээлтийн хугацаа
    HashTable passed;         // Hash Table: чиглэл -> нэвтэрсэн машины тоо
    int[] maxQueue;
    TrafficLight light;
    int nextId;

    public Simulation() { Reset(); }

    // Эхнээс нь дахин эхлүүлнэ (нэг seed -> ижил үр дүн)
    public void Reset()
    {
        rnd = new Random(Seed);
        queues = new LinkedQueue[4];
        for (int d = 0; d < 4; d++) queues[d] = new LinkedQueue();
        arrival = new HashTable(); waitSum = new HashTable(); passed = new HashTable();
        maxQueue = new int[4];
        Step = 0; Arrived = 0; nextId = 1;
        light = new TrafficLight();
        light.Dir = 3;            // 0-р чиглэлээс эхлэхийн тулд
        ChooseNext();
        light.Remaining++;        // эхний алхамын Tick нэг секунд идэх тул нөхнө: ногоон = яг тогтоосон хугацаа
    }

    public void AddCar(int d)
    {
        Car c = new Car(nextId++, Step, d);
        queues[d].Enqueue(c);
        arrival.Put(c.Id, c.Arrival);
        Arrived++;
        if (queues[d].Count > maxQueue[d]) maxQueue[d] = queues[d].Count;
    }

    public void RunStep()
    {
        Step++;
        // 1. Шинэ машин ирэх эсэх (seed-ээр давтагдана)
        for (int d = 0; d < 4; d++)
            if (rnd.NextDouble() < P[d]) AddCar(d);
        // 2. Гэрлийн хугацаа хасах
        if (light.Tick()) ChooseNext();
        // 3. Ногоон чиглэлээс 1 машин нэвтрүүлнэ
        if (light.State == LightState.Green && !queues[light.Dir].IsEmpty)
        {
            Car c = queues[light.Dir].Dequeue();
            int wait = Step - arrival.Get(c.Id);
            arrival.Remove(c.Id);
            waitSum.Add(light.Dir, wait);
            passed.Add(light.Dir, 1);
        }
    }

    // Дараагийн ногоон чиглэл ба хугацааг сонгоно
    void ChooseNext()
    {
        light.YellowTime = YellowTime;
        int cur = light.Dir;
        if (!Smart)
        {
            light.StartGreen((cur + 1) % 4, GreenTime);   // тогтмол: ээлжлэн
            return;
        }
        // Ухаалаг: priority = дарааллын урт*2 + эхний машины хүлээсэн хугацаа. Тэнцвэл дараагийн чиглэл түрүүлнэ.
        BinaryHeap heap = new BinaryHeap();
        for (int d = 0; d < 4; d++)
        {
            int len = queues[d].Count;
            int headWait = len > 0 ? Step - arrival.Get(queues[d].Peek().Id) : 0;
            int score = len * 2 + headWait;
            int dist = (d - cur + 3) % 4;                // cur+1 -> 0 ... cur -> 3
            heap.Insert(score * 4 + (3 - dist), d);
        }
        int best = heap.ExtractMax();
        int green = MinGreen + queues[best].Count;       // 1 машин/алхам тул дарааллын урттай тэнцүү
        if (green > MaxGreen) green = MaxGreen;
        light.StartGreen(best, green);
    }

    // ---- Статистик (Нэмэлт №9) ----
    public int Waiting(int d) { return queues[d].Count; }
    public int Passed(int d) { return passed.GetOrDefault(d, 0); }
    public int MaxQueue(int d) { return maxQueue[d]; }
    public int TotalWaiting { get { int s = 0; for (int d = 0; d < 4; d++) s += queues[d].Count; return s; } }
    public int TotalPassed { get { int s = 0; for (int d = 0; d < 4; d++) s += Passed(d); return s; } }

    // Нэвтэрсэн машинуудын дундаж хүлээлт
    public double AvgWait(int d)
    {
        int p = Passed(d);
        return p == 0 ? 0 : (double)waitSum.GetOrDefault(d, 0) / p;
    }

    // Бүх машины (нэвтэрсэн + хүлээж буй) дундаж хүлээлт — тохиргоо харьцуулахад
    public double AvgWaitAll()
    {
        if (Arrived == 0) return 0;
        long total = 0;
        for (int d = 0; d < 4; d++)
        {
            total += waitSum.GetOrDefault(d, 0);
            total += (long)queues[d].Count * Step - queues[d].SumArrival();
        }
        return (double)total / Arrived;
    }

    public int BusiestDirection()
    {
        int best = 0;
        for (int d = 1; d < 4; d++) if (maxQueue[d] > maxQueue[best]) best = d;
        return best;
    }

    // ---- Түгжрэлийн түвшин (Нэмэлт №4) ----
    public static string Congestion(int queueLen)
    {
        if (queueLen < 5) return "Бага";
        if (queueLen < 12) return "Дунд";
        return "Их";
    }

    public string StatusLine()
    {
        string st = light.State == LightState.Green ? "Ногоон" : (light.State == LightState.Yellow ? "Шар" : "Улаан");
        string q = "";
        for (int d = 0; d < 4; d++) q += Names[d] + "=" + queues[d].Count + " ";
        return "t=" + Step.ToString(System.Globalization.CultureInfo.InvariantCulture).PadLeft(4) + " | " + Names[light.Dir] + " " + st + " (" + light.Remaining + ") | дараалал: " + q + "| нэвтэрсэн: " + TotalPassed;
    }
}
