using System;

class Program
{
    static void Main(string[] args)
    {
        // Task 3.1 - Method Overloading

        Console.WriteLine("===== METHOD OVERLOADING =====");

        Printer printer = new Printer();

        printer.Print("Hello World");

        printer.Print(100);

        printer.Print("Welcome to C#", 3);


        // Task 3.2 - Method Overriding

        Console.WriteLine();

        Console.WriteLine("===== METHOD OVERRIDING =====");

        NepaliTeacher nt = new NepaliTeacher();
        nt.Name = "Ram";

        EnglishTeacher et = new EnglishTeacher();
        et.Name = "Hari";

        Console.WriteLine("Teacher Name: " + nt.Name);
        nt.Teaching();
        nt.SalaryInfo();

        Console.WriteLine();

        Console.WriteLine("Teacher Name: " + et.Name);
        et.Teaching();
        et.SalaryInfo();
    }
}