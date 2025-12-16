using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ЗАДАЧА 1 ===");
        Console.Write("Введите натуральное n: ");
        int n1 = int.Parse(Console.ReadLine());
        double sum1 = 0;
        for (int i = 1; i <= n1; i++)
        {
            double product = 1;
            for (int j = i; j <= 2 * i; j++)
            {
                product *= j;
            }
            sum1 += product;
        }
        Console.WriteLine("Результат: " + sum1);

        Console.WriteLine("\n=== ЗАДАЧА 2 ===");
        Console.Write("Введите n: ");
        int n2 = int.Parse(Console.ReadLine());
        long doubleFactorial = 1;
        if (n2 % 2 == 0)
        {
            for (int i = 2; i <= n2; i += 2)
            {
                doubleFactorial *= i;
            }
        }
        else
        {
            for (int i = 1; i <= n2; i += 2)
            {
                doubleFactorial *= i;
            }
        }
        Console.WriteLine("n!! = " + doubleFactorial);

        Console.WriteLine("\n=== ЗАДАЧА 3 ===");
        Console.Write("Введите начало отрезка a: ");
        int a3 = int.Parse(Console.ReadLine());
        Console.Write("Введите конец отрезка b: ");
        int b3 = int.Parse(Console.ReadLine());
        Console.Write("Числа Армстронга: ");
        for (int num = a3; num <= b3; num++)
        {
            int sum = 0;
            int temp = num;
            while (temp > 0)
            {
                int digit = temp % 10;
                sum += digit * digit * digit;
                temp /= 10;
            }
            if (sum == num)
            {
                Console.Write(num + " ");
            }
        }
        Console.WriteLine();

        Console.WriteLine("\n=== ЗАДАЧА 4 ===");
        Console.Write("Введите начало отрезка a: ");
        int a4 = int.Parse(Console.ReadLine());
        Console.Write("Введите конец отрезка b: ");
        int b4 = int.Parse(Console.ReadLine());
        Console.WriteLine("Дружественные числа:");
        for (int i = a4; i <= b4; i++)
        {
            int sum1_i = 0;
            for (int j = 1; j < i; j++)
            {
                if (i % j == 0) sum1_i += j;
            }
            if (sum1_i > i && sum1_i <= b4)
            {
                int sum2 = 0;
                for (int j = 1; j < sum1_i; j++)
                {
                    if (sum1_i % j == 0) sum2 += j;
                }
                if (sum2 == i)
                {
                    Console.WriteLine(i + " и " + sum1_i);
                }
            }
        }

        Console.WriteLine("\n=== ЗАДАЧА 5 ===");
        Console.Write("Введите x: ");
        double x5 = double.Parse(Console.ReadLine());
        Console.Write("Введите n: ");
        int n5 = int.Parse(Console.ReadLine());
        double result5 = 1;
        for (int i = 0; i < n5; i++)
        {
            result5 *= x5;
        }
        Console.WriteLine("x^n = " + result5);

        Console.WriteLine("\n=== ЗАДАЧА 6 ===");
        Console.WriteLine("Счастливые билеты:");
        for (int i = 0; i <= 999999; i++)
        {
            int num = i;
            int sumFirst = 0;
            int sumLast = 0;
            for (int j = 0; j < 3; j++)
            {
                sumLast += num % 10;
                num /= 10;
            }
            for (int j = 0; j < 3; j++)
            {
                sumFirst += num % 10;
                num /= 10;
            }
            if (sumFirst == sumLast)
            {
                Console.WriteLine(i.ToString("D6"));
            }
        }

        Console.WriteLine("\n=== ЗАДАЧА 7 ===");
        Console.Write("Введите n: ");
        int n7 = int.Parse(Console.ReadLine());
        int fib1 = 1, fib2 = 1, fibN = 1;
        if (n7 > 2)
        {
            for (int i = 3; i <= n7; i++)
            {
                fibN = fib1 + fib2;
                fib1 = fib2;
                fib2 = fibN;
            }
        }
        Console.WriteLine("n-е число Фибоначчи: " + fibN);

        Console.WriteLine("\n=== ЗАДАЧА 8 ===");
        Console.Write("Введите x: ");
        double x8 = double.Parse(Console.ReadLine());
        double result8 = 1;
        for (int i = 2; i <= 11; i++)
        {
            result8 = result8 * x8 + i;
        }
        Console.WriteLine("Результат: " + result8);
    }
}