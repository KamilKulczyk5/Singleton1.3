using System;


class Program
{
    static void Main(string[] args)
    {
        IBuilder builder = new PizzaBuilder();
        Director director = new Director();

        Pizza pizza1 = director.ConstructPizza(builder);
        Console.WriteLine(pizza1);

        Console.WriteLine("\n---\n");

        IBuilder builder2 = new PizzaBuilder();
        Pizza pizza2 = director.ConstructMargherita(builder2);
        Console.WriteLine(pizza2);

        Console.ReadLine();
    }
}
