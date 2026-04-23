using System.Drawing;

public class Horse
{
    Color color;
    String Hair;
    int Feet;
    bool Hooves;
    bool Tail;

    public void canRun()
    {
        Console.WriteLine("The horse is running");
    }

    void eat()
    {
        Console.WriteLine("The horse is eating");
    }

    void speak()
    {
        Console.WriteLine("The horse is neighing");
    }


}