enum LightState { Green, Yellow, Red }

// Нэг удаад нэг чиглэл ногоон болдог гэрлэн дохио: Ногоон -> Шар -> Улаан
class TrafficLight
{
    public int Dir;                 // одоо идэвхтэй чиглэл
    public LightState State = LightState.Red;
    public int Remaining;           // төлөв дуустал үлдсэн алхам
    public int YellowTime = 3;

    public void StartGreen(int dir, int greenTime)
    {
        Dir = dir; State = LightState.Green; Remaining = greenTime < 1 ? 1 : greenTime;
    }

    // Алхам бүрт 1-ээр хасна. Шар дуусаж улаан болбол true (дараагийн чиглэл сонгох цаг)
    public bool Tick()
    {
        Remaining--;
        if (Remaining > 0) return false;
        if (State == LightState.Green) { State = LightState.Yellow; Remaining = YellowTime < 1 ? 1 : YellowTime; return false; }
        State = LightState.Red; return true;
    }
}
