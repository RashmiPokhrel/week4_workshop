// See https://aka.ms/new-console-template for more information
using System;
using task4;

class Program
{
    static void Main(string[] args)
    {
        // Object using default constructor
        player p1 = new player();
        Console.WriteLine("Player 1 Details:");
        Console.WriteLine("Name: " + p1.playerName);
        Console.WriteLine("Level: " + p1.level);
        Console.WriteLine("Health: " + p1.health);

        Console.WriteLine();

        // Object using parameterized constructor
        player p2 = new player("Nabin", 5, 100);
        Console.WriteLine("Player 2 Details:");
        Console.WriteLine("Name: " + p2.playerName);
        Console.WriteLine("Level: " + p2.level);
        Console.WriteLine("Health: " + p2.health);

        Console.ReadLine();
    }
}