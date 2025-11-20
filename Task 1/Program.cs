class Program
{
    static void Main(string[] args)
    {
        // Create first object
        Student s1 = new Student();
        s1.name = "Saurav";
        s1.age = 22;
        s1.address = "Itahari";

        // Create second object
        Student s2 = new Student();
        s2.name = "Saurav.b";
        s2.age = 14;
        s2.address = "Kathmandu";

        // Display values of object 1
        Console.WriteLine("Student 1 Details:");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);
        Console.WriteLine();

        // Display values of object 2
        Console.WriteLine("Student 2 Details:");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);
        Console.WriteLine();

        // Display static field
        Console.WriteLine("School Name: " + Student.schoolName);
    }
}
