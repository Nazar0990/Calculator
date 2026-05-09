using System;

public class Calculator
{
    public double Add(double a, double b)
    {
        return a + b;
    }

    public double Sub(double a, double b)
    {
        return a - b;
    }

    public double Mul(double a, double b)
    {
        return a * b;
    }

    public double Div(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Division by zero!");
        return a / b;
    }
}

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();

        while (true)
        {
            Console.WriteLine("Calculator: ");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Sub");
            Console.WriteLine("3. Mul");
            Console.WriteLine("4. Div");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            string choice = Console.ReadLine();

            if (choice == "0") break;

            Console.Write("Enter first number: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            double b = double.Parse(Console.ReadLine());

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.WriteLine($"Result: {calc.Add(a, b)}");
                        break;
                    case "2":
                        Console.WriteLine($"Result: {calc.Sub(a, b)}");
                        break;
                    case "3":
                        Console.WriteLine($"Result: {calc.Mul(a, b)}");
                        break;
                    case "4":
                        Console.WriteLine($"Result: {calc.Div(a, b)}");
                        break;
                    default:
                        Console.WriteLine("Wrong choice!");
                        break;
                }
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}