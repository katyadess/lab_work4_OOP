using System;
using System.Collections.Generic;

interface IParent
{
    string Info();           
    double Metod(double x);  
}

// Лінійна функція y = bx + c
class Child1 : IParent, IComparable<Child1>
{
    double b, c;
    public double X { get; private set; }
    public double Y { get; private set; }

    public Child1(double b, double c, double x)
    {
        this.b = b;
        this.c = c;
        this.X = x;
        this.Y = Metod(x);
    }

    public string Info()
    {
        return $"y = {b}x + {c}";
    }

    public double Metod(double x)
    {
        return b * x + c;
    }

    public int CompareTo(Child1 other)
    {
        return this.Y.CompareTo(other.Y);
    }
}

// Квадратична функція y = a*x*x + b*x + c
class Child2 : IParent, IComparable<Child2>
{
    double a, b, c;
    public double X { get; private set; }
    public double Y { get; private set; }

    public Child2(double a, double b, double c, double x)
    {
        this.a = a;
        this.b = b;
        this.c = c;
        this.X = x;
        this.Y = Metod(x);
    }

    public string Info()
    {
        return $"y = {a}x*x + {b}x + {c}";
    }

    public double Metod(double x)
    {
        return a * x * x + b * x + c;
    }

    public int CompareTo(Child2 other)
    {
        return this.Y.CompareTo(other.Y);
    }
}

class Program
{
    static void Main()
    {
        Random rnd = new Random();

        Console.WriteLine("=== Масив лінійних функцій ===");
        Child1[] linear = new Child1[5];
        for (int i = 0; i < linear.Length; i++)
        {
            double b = rnd.Next(-5, 6);
            double c = rnd.Next(-5, 6);
            double x = rnd.Next(-3, 4);
            linear[i] = new Child1(b, c, x);
        }

       
        Console.WriteLine("До сортування:");
        foreach (var f in linear)
            Console.WriteLine($"{f.Info()}    y({f.X}) = {f.Y}");

        Array.Sort(linear); 

        
        Console.WriteLine("\nПісля сортування:");
        foreach (var f in linear)
            Console.WriteLine($"{f.Info()}    y({f.X}) = {f.Y}");

        Console.WriteLine("\n=== Масив квадратичних функцій ===");
        Child2[] quadratic = new Child2[5];
        for (int i = 0; i < quadratic.Length; i++)
        {
            double a = rnd.Next(-3, 4);
            double b = rnd.Next(-5, 6);
            double c = rnd.Next(-5, 6);
            double x = rnd.Next(-3, 4);
            quadratic[i] = new Child2(a, b, c, x);
        }

        
        Console.WriteLine("До сортування:");
        foreach (var f in quadratic)
            Console.WriteLine($"{f.Info()}    y({f.X}) = {f.Y}");

        Array.Sort(quadratic);


        Console.WriteLine("\nПісля сортування:");
        foreach (var f in quadratic)
            Console.WriteLine($"{f.Info()}    y({f.X}) = {f.Y}");

        Console.ReadLine();
    }
}
