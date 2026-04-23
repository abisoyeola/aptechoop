using System.Drawing;

public class Animal
{
    private String name;
    private Color color;
    private const int numOfLegs = 4;
    private float height;
    private float weight;

    public static int numberOfAnimals;

    // public static int numberofAnimals;

    public Animal(String animalName, Color color, int animalNumOfLegs, float animalHeight, float animalWeight)
    {
        name = animalName;
        this.color = color;
        // numOfLegs = animalNumOfLegs;
        height = animalHeight;
        weight = animalWeight;

        numberOfAnimals++;

        int a = 5;
        double b = Convert.ToDouble(a);





    }
    public Animal()
    {
        numberOfAnimals++;
    }
    public Animal(string name)
    {
        this.name = name;
        numberOfAnimals++;
    }

    public Animal(object carnivore)
    {
        // this.name = name;
        numberOfAnimals++;
    }
    public Animal(Color color)
    {
        this.color = color;
        numberOfAnimals++;
    }



    public String getName()
    {
        return name;
    }
    public void setName(String animalName)
    {
        name = animalName;
    }

    public void setColor(Color animalColor)
    {
        color = animalColor;
        int b = add2numbers();
        int c = multiply2numbers(3, 4);
    }

    public List<T> createList<T>(T item1, T item2)
    {

        List<T> list = new List<T>();
        list.Add(item1);
        list.Add(item2);
        return list;
    }




    public Color getColor()
    {
        return color;
    }





    private int add2numbers()
    {
        return 2 + 2;
    }

    private int multiply2numbers(int a, int b)
    {
        return a * b;
    }



    public class Herbivore : Animal
    {

        public void eatPlants()
        {
            Console.WriteLine("The herbivore is eating plants.");
        }
    }
}