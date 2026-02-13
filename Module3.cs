using System;

class Program
{
    static void Main()
    {
        Octopus myOcto = new Octopus("Hank", 3);

        myOcto.Introduce();

        Console.WriteLine("Number of legs: " + Octopus.Legs);
    }
}

class Octopus
{
    public string Name;
    public int Age;

    public static readonly int Legs = 8;

    public Octopus(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public void Introduce()
    {
        Console.WriteLine("Hello, my name is " + Name);
        Console.WriteLine("I am " + Age + " years old.");
    }
}
