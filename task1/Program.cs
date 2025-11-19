// See https://aka.ms/new-console-template for more information
using System;
using Workshop_4;

class Program
{
    static void Main(string[] args)
    {
        // Creating two Student objects
        Student s1 = new Student();
        Student s2 = new Student();

        // Assigning values to instance fields of s1
        s1.name = "Esaaa";
        s1.age = 20;
        s1.address = "Dharan";

        // Assigning values to instance fields of s2
        s2.name = "Risha";
        s2.age = 22;
        s2.address = "Itahari";

        // Display values of s1
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);

        // Display values of s2
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);

        // Print static field
        Console.WriteLine("\nCollege Name: " + Student.collegeName);
    }
}