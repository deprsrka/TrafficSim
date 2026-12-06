using System;

// Холбоост жагсаалтаар хэрэгжүүлсэн дараалал (FIFO). Чиглэл бүрт нэг дараалал.
class QNode
{
    public Car Data;
    public QNode Next;
}

class LinkedQueue
{
    QNode head, tail;
    int count;

    public int Count { get { return count; } }
    public bool IsEmpty { get { return count == 0; } }

    // O(1): төгсгөлд нэмнэ
    public void Enqueue(Car c)
    {
        QNode n = new QNode(); n.Data = c;
        if (tail == null) { head = n; tail = n; }
        else { tail.Next = n; tail = n; }
        count++;
    }

    // O(1): эхнээс гаргана. Хоосон бол алдаа шиднэ
    public Car Dequeue()
    {
        if (head == null) throw new InvalidOperationException("Дараалал хоосон");
        Car c = head.Data;
        head = head.Next;
        if (head == null) tail = null;   // хоосон болбол tail-г мөн цэвэрлэнэ
        count--;
        return c;
    }

    // O(1): эхний машиныг устгахгүй харна
    public Car Peek()
    {
        if (head == null) throw new InvalidOperationException("Дараалал хоосон");
        return head.Data;
    }

    // O(n): id-аар хайна
    public bool Contains(int id)
    {
        for (QNode n = head; n != null; n = n.Next)
            if (n.Data.Id == id) return true;
        return false;
    }

    // O(n): хүлээж буй бүх машины ирсэн алхмын нийлбэр (дундаж хүлээлт тооцоход)
    public long SumArrival()
    {
        long s = 0;
        for (QNode n = head; n != null; n = n.Next) s += n.Data.Arrival;
        return s;
    }

    public void Clear() { head = null; tail = null; count = 0; }
}
