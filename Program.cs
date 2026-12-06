using System;
using System.Globalization;
using System.Threading;

class Program
{
    static Simulation sim = new Simulation();

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        // Командын мөрийн аргументтай ажиллуулж болно: test | auto 42 100
        if (args.Length > 0 && args[0] == "test") { bool ok = Tests.RunAll(); Pause(); Environment.Exit(ok ? 0 : 1); }
        if (args.Length > 0 && args[0] == "auto")
        {
            int seed = args.Length > 1 ? int.Parse(args[1], CultureInfo.InvariantCulture) : 42;
            int steps = args.Length > 2 ? int.Parse(args[2], CultureInfo.InvariantCulture) : 100;
            Demo(seed, steps);
            Pause();
            return;
        }
        Menu();
    }

    static void Demo(int seed, int steps)
    {
        sim.Seed = seed;
        sim.Reset();
        for (int i = 0; i < steps; i++) sim.RunStep();
        PrintReport();
    }

    static void Pause()
    {
        if (!Console.IsInputRedirected) { Console.WriteLine("\nГарахын тулд Enter дарна уу..."); Console.ReadLine(); }
    }

    static void Menu()
    {
        while (true)
        {
            Console.WriteLine("\n=== Замын хөдөлгөөн ба гэрлэн дохионы симуляц ===");
            Console.WriteLine("1. Алхмаар ажиллуулах (дурын товч дарж зогсооно)");
            Console.WriteLine("2. Гараар машин нэмэх");
            Console.WriteLine("3. Ирэх магадлал тохируулах");
            Console.WriteLine("4. Гэрлийн хугацаа / горим тохируулах");
            Console.WriteLine("5. Seed тохируулах");
            Console.WriteLine("6. Дахин эхлүүлэх (reset)");
            Console.WriteLine("7. Тайлан, түгжрэлийн түвшин");
            Console.WriteLine("8. Тохиргоо харьцуулах (хугацааны оновчлол)");
            Console.WriteLine("9. Тест ажиллуулах");
            Console.WriteLine("10. Demo: seed=42, 100 алхам, тайлан");
            Console.WriteLine("0. Гарах");
            Console.Write("Сонголт: ");
            string c = Console.ReadLine();
            if (c == null || c == "0") return;
            if (c == "1") Run();
            else if (c == "2") ManualAdd();
            else if (c == "3") SetProb();
            else if (c == "4") SetLight();
            else if (c == "5") { sim.Seed = ReadInt("Seed: ", 0, int.MaxValue); sim.Reset(); Console.WriteLine("Шинэ seed-ээр дахин эхэллээ."); }
            else if (c == "6") { sim.Reset(); Console.WriteLine("Дахин эхэллээ (seed=" + sim.Seed + ")."); }
            else if (c == "7") PrintReport();
            else if (c == "8") Compare();
            else if (c == "9") Tests.RunAll();
            else if (c == "10") Demo(42, 100);
        }
    }

    static void Run()
    {
        int n = ReadInt("Хэдэн алхам (1-1000): ", 1, 1000);
        int delay = ReadInt("Алхам бүрийн саатал мс (0-1000): ", 0, 1000);
        for (int i = 0; i < n; i++)
        {
            sim.RunStep();
            Console.WriteLine(sim.StatusLine());
            if (delay > 0) Thread.Sleep(delay);
            if (!Console.IsInputRedirected && Console.KeyAvailable) { Console.ReadKey(true); Console.WriteLine("Зогсоов."); break; }
        }
    }

    static void ManualAdd()
    {
        int d = ReadDir();
        int k = ReadInt("Хэдэн машин: ", 1, 100);
        for (int i = 0; i < k; i++) sim.AddCar(d);
        Console.WriteLine(k + " машин нэмлээ (" + Simulation.Names[d] + ").");
    }

    static void SetProb()
    {
        int d = ReadDir();
        Console.Write("Магадлал 0-1 (жишээ 0.3): ");
        double p;
        string s = (Console.ReadLine() ?? "").Replace(',', '.');
        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out p) && p >= 0 && p <= 1)
        { sim.P[d] = p; Console.WriteLine("Хадгаллаа."); }
        else Console.WriteLine("Буруу утга.");
    }

    static void SetLight()
    {
        Console.Write("Ухаалаг горим асаах уу? (y/n): ");
        sim.Smart = string.Equals((Console.ReadLine() ?? "").Trim(), "y", StringComparison.OrdinalIgnoreCase);
        sim.GreenTime = ReadInt("Тогтмол ногоон хугацаа (1-60): ", 1, 60);
        sim.YellowTime = ReadInt("Шар хугацаа (1-10): ", 1, 10);
        sim.MinGreen = ReadInt("Ухаалаг горимын min ногоон (1-30): ", 1, 30);
        sim.MaxGreen = ReadInt("Ухаалаг горимын max ногоон (min-60): ", sim.MinGreen, 60);
        sim.Reset();
        Console.WriteLine("Хадгаллаа, симуляц дахин эхэллээ.");
    }

    static void PrintReport()
    {
        Console.WriteLine("\n--- Тайлан (алхам " + sim.Step + ", seed " + sim.Seed + ") ---");
        Console.WriteLine("Чиглэл   | нэвтэрсэн | хүлээж буй | дундаж хүлээлт | max дараалал | түгжрэл");
        for (int d = 0; d < 4; d++)
            Console.WriteLine(Simulation.Names[d].PadRight(8) + " | " + sim.Passed(d).ToString(CultureInfo.InvariantCulture).PadLeft(9) + " | " + sim.Waiting(d).ToString(CultureInfo.InvariantCulture).PadLeft(10) + " | "
                + sim.AvgWait(d).ToString("F1", CultureInfo.InvariantCulture).PadLeft(14) + " | " + sim.MaxQueue(d).ToString(CultureInfo.InvariantCulture).PadLeft(12) + " | " + Simulation.Congestion(sim.Waiting(d)));
        Console.WriteLine("Нийт: нэвтэрсэн " + sim.TotalPassed + ", хүлээж буй " + sim.TotalWaiting + ", ирсэн " + sim.Arrived);
        Console.WriteLine("Хамгийн ачаалалтай чиглэл: " + Simulation.Names[sim.BusiestDirection()]);
    }

    // Нэмэлт №5: ижил seed, ижил урсгалаар өөр өөр тохиргоог харьцуулна
    static void Compare()
    {
        int steps = ReadInt("Хэдэн алхам (50-1000): ", 50, 1000);
        string[] names = { "Тогтмол 5с", "Тогтмол 10с", "Тогтмол 15с", "Тогтмол 20с", "Ухаалаг" };
        HashTable results = new HashTable();   // Hash Table: тохиргооны дугаар -> дундаж хүлээлт x100
        Console.WriteLine("Тохиргоо     | нэвтэрсэн | хүлээж буй | дундаж хүлээлт (бүх машин)");
        for (int k = 0; k < 5; k++)
        {
            Simulation s = new Simulation();
            s.Seed = sim.Seed; s.P = (double[])sim.P.Clone(); s.YellowTime = sim.YellowTime;
            s.MinGreen = sim.MinGreen; s.MaxGreen = sim.MaxGreen;
            s.Smart = k == 4; s.GreenTime = 5 * (k + 1);
            s.Reset();
            for (int i = 0; i < steps; i++) s.RunStep();
            results.Put(k, (int)Math.Round(s.AvgWaitAll() * 100));
            Console.WriteLine(names[k].PadRight(12) + " | " + s.TotalPassed.ToString(CultureInfo.InvariantCulture).PadLeft(9) + " | " + s.TotalWaiting.ToString(CultureInfo.InvariantCulture).PadLeft(10) + " | " + (results.Get(k) / 100.0).ToString("F1", CultureInfo.InvariantCulture));
        }
        int best = 0;
        for (int k = 1; k < 5; k++) if (results.Get(k) < results.Get(best)) best = k;
        Console.WriteLine("Хамгийн бага дундаж хүлээлттэй: " + names[best]);
    }

    static int ReadDir()
    {
        Console.WriteLine("0=Хойд 1=Зүүн 2=Урд 3=Баруун");
        return ReadInt("Чиглэл: ", 0, 3);
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = Console.ReadLine();
            if (s == null) return min;
            int v;
            if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v) && v >= min && v <= max) return v;
            Console.WriteLine("Буруу утга (" + min + " - " + max + ").");
        }
    }
}
