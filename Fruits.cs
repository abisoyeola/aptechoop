using System;

public class Fruits
{
    public string Name { get; set; }
    public string Color { get; set; }
    public double Price { get; set; }

    public Fruits()
    {
    }

    public Fruits(string name, string color, double price)
    {
        Name = name;
        Color = color;
        Price = price;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Fruit: {Name}, Color: {Color}, Price: ${Price}");
    }
}