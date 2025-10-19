using System;
class TryCatchProgram
{
    static void Main(string[] args)
    {
        Console.WriteLine("Input the first number");
        string input1 = Console.ReadLine();
        Console.WriteLine("Input the second number");
        string input2 = Console.ReadLine();
        Console.WriteLine("Input the third number");
        string input3 = Console.ReadLine();

        try
        {
            int num1 = Convert.ToInt32(input1);
            int num2 = Convert.ToInt32(input2);
            int num3 = Convert.ToInt32(input3);

            int result = Divide(num1, num2, num3);
            Console.WriteLine($"{num1}, {num2}, {num3}, all divided results in {result}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine("One of your inputs are not an integer");
            Console.WriteLine($"Specific error is {ex.Message}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("You can not divide by zero.");
            Console.WriteLine($"Specific error is {ex.Message}");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine("One of the value's numbers are larger than the integer limit.");
            Console.WriteLine($"Specific error is {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"A non specified exception has occured, view detailed error. {ex.Message}");
        }

        Console.WriteLine("Enter anykey to end the program..");
        Console.ReadKey();
    }
    static int Divide(int a, int b, int c)
    {
        return a / b / c;
    }
}
