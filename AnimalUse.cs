using System.Drawing;

public class AnimalUse
{

    public int Add(int a, int b)
    {
        return a + b;
    }

    public int Add(byte a, byte b)
    {
        return a + b;
    }

    public double Add(double a, double b)
    {
        return a + b;
    }









    public static void Main(String[] args)
    {
        Animal dog = new Animal("Dog", Color.Black, 4, 0.5f, 20.0f);

        dog.createList<int>(4, 5);
        dog.createList<string>("Hello", "World");
        dog.createList<double>(3.14, 2.71);
        dog.createList<bool>(true, false);

        Animal lion = new Animal.Herbivore();

        Animal cat = new Cat();


        Cat cat2 = (Cat)cat;



        Cat c1 = (Cat)cat;

        c1.displayInfo();


        Animal.Herbivore deer = new Animal.Herbivore();


        var leopard = new { Name = "Leopard", Color = Color.Brown, NumberOfLegs = 4, Height = 0.9f, Weight = 50.0f };



        // Animal tiger = new Animal(leopard.Name, leopard.Color, leopard.NumberOfLegs, leopard.Height, leopard.Weight);



        deer.setColor(Color.Green);
        deer.eatPlants();




        System.Console.WriteLine("Number of Animals: " + Animal.numberOfAnimals);

        Animal pony = new Animal("Pony", Color.Brown, 4, 0.8f, 30.0f);
        System.Console.WriteLine("Number of Animals: " + Animal.numberOfAnimals);

        System.Console.WriteLine("Number of Animals: " + Animal.numberOfAnimals);
        Animal tiger = new Animal("Tiger");
        System.Console.WriteLine("Number of Animals: " + Animal.numberOfAnimals);
        System.Console.WriteLine("Number of Animals: " + Animal.numberOfAnimals);
    }
}