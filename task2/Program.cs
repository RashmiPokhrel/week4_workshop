// See https://aka.ms/new-console-template for more information
using System;
using task2;


class Program
{
    static void Main(string[] args)
    {
        // Creating object of Calculator
        Calculator calc = new Calculator();

        // Calling PrintWelcome()
        calc.PrintWelcome();

        // Calling Add()
        int sum = calc.Add(10, 20);
        Console.WriteLine("Addition: " + sum);

        // Calling Multiply() with two arguments
        int mul1 = calc.Multiply(6, 2);
        Console.WriteLine("Multiplication (6 * 2): " + mul1);

        // Calling Multiply() with only one argument (uses default value 1)
        int mul2 = calc.Multiply(7);
        Console.WriteLine("Multiplication (7 * default 1): " + mul2);
    }
}
