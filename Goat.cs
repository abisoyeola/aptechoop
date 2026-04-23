public class Goat : Animals
{
    public override void MakeSound()
    {
        Console.WriteLine("The goat is making a sound.");
    }

    public override void Move()
    {
        Console.WriteLine("The goat is walking., the goat is running, the goat is jumping.");
    }

    public override void Eat()
    {
        Console.WriteLine("The goat is eating., the goat is drinking milk.");
    }
}