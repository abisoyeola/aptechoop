public class UseGoatnCat
{
    public static void Main(string[] args)
    {
        Cat cat = new Cat();
        Goat goat = new Goat();
        Fruits apple = new Fruits("Apple", "Red", 0.5);

        Console.WriteLine("Cat:");
        cat.MakeSound();
        cat.Move();
        cat.Eat();

        Console.WriteLine("\nGoat:");
        goat.MakeSound();
        goat.Move();
        goat.Eat();
    }
}