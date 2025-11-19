// See https://aka.ms/new-console-template for more information
using System;
using Task_3;

class Program
{
    static void Main(string[] args)
    {
        // Create object of ParameterDemo
        ParameterDemo demo = new ParameterDemo();

        // 1. Calling Increase(ref int)
        int value = 5;
        demo.Increase(ref value);
        Console.WriteLine("Value after Increase: " + value);

        // 2. Calling GetFullName(out string)
        demo.GetFullName(out string fullName);
        Console.WriteLine("Full Name: " + fullName);

        // 3. Calling SumAll(params int[])
        int sum = demo.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of all numbers: " + sum);

        Console.ReadLine();
    }
}