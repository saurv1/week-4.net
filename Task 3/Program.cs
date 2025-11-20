class Program
{
    static void Main(string[] args)
    {
        ParameterDemo demo = new ParameterDemo();

        // --- Using ref ---
        int value = 20;
        demo.Increase(ref value);
        Console.WriteLine("Value after Increase: " + value);

        // --- Using out ---
        string fullName;
        demo.GetFullName(out fullName);
        Console.WriteLine("Full Name: " + fullName);

        // --- Using params ---
        int total = demo.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of all numbers: " + total);
    }
}