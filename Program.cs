using System;

class Program
{
    static void Main()
    {
        double A, B;

        Console.Write("Введите A: ");
        A = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите B: ");
        B = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Выберите операцию:");
        Console.WriteLine("+");
        Console.WriteLine("-");
        Console.WriteLine("*");
        Console.WriteLine("/");

        string op = Console.ReadLine();

        switch (op)
        {
            case "+":
                Console.WriteLine(A + B);
                break;

            case "-":
                Console.WriteLine(A - B);
                break;

            case "*":
                Console.WriteLine(A * B);
                break;

            case "/":
                if (B != 0)
                    Console.WriteLine(A / B);
                else
                    Console.WriteLine("На ноль делить нельзя");
                break;
        }

        Console.ReadKey();
    }
}