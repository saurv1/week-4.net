class Program
{
    static void Main(string[] args)
    {
        // Create object of Calculator class
        Calculator calc = new Calculator();

        // Call the void method
        calc.PrintWelcome();

        // Call Add method
        int sum = calc.Add(10, 20);

        // Call Multiply method (with both parameters)
        int product1 = calc.Multiply(5, 3);

        // Call Multiply with only one parameter (uses default value 1)
        int product2 = calc.Multiply(7);

        // Print results
        Console.WriteLine("Addition Result: " + sum);
        Console.WriteLine("Multiplication Result (5 * 3): " + product1);
        Console.WriteLine("Multiplication Result (7 * default 1): " + product2);
    }
}