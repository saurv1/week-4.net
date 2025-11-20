using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a day: ");
        string day = Console.ReadLine().Trim().ToLower();

        DayType type;

        if (day == "friday" || day == "saturday")
        {
            type = DayType.Weekend;
        }
        else
        {
            type = DayType.Weekday;
        } Console.WriteLine("It is: " + type);
        
        
        // Create first Book object
        Book b1 = new Book("Clean Code", "Robert Martin", 1200);

        // Create second object using 'with' expression
        Book b2 = b1 with { title = "Clean Coder", price = 999 };

        // Print the first object
        Console.WriteLine("\nFirst Book:");
        Console.WriteLine($"Title: {b1.title}, Author: {b1.author}, Price: {b1.price}");

        // Deconstruct second object
        var (t, a, p) = b2;

        Console.WriteLine("\nSecond Book (After Deconstruction):");
        Console.WriteLine($"Title: {t}, Author: {a}, Price: {p}");
    }
}

        