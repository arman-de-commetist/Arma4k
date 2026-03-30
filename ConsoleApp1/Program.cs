using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using System;

class Program
        {
            static void Main()
            {
                Console.Write("Введите число от 1 до 100: ");
                int number = int.Parse(Console.ReadLine());

                if (number < 1 || number > 100)
                {
                    Console.WriteLine("Ошибка: число должно быть в диапазоне от 1 до 100.");
                }
                else if (number % 3 == 0 && number % 5 == 0)
                {
                    Console.WriteLine("Fizz Buzz");
                }
                else if (number % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (number % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(number);
                }
            }
        }
    }
}
   

//using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите число: ");
        double number = double.Parse(Console.ReadLine());

        Console.Write("Введите процент: ");
        double percent = double.Parse(Console.ReadLine());

        double result = number * percent / 100.0;

        Console.WriteLine($"{percent}% от {number} = {result}");
    }
}

//using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите первую цифру: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Введите вторую цифру: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Введите третью цифру: ");
        int c = int.Parse(Console.ReadLine());

        Console.Write("Введите четвертую цифру: ");
        int d = int.Parse(Console.ReadLine());

        if (a < 0 || a > 9 || b < 0 || b > 9 || c < 0 || c > 9 || d < 0 || d > 9)
        {
            Console.WriteLine("Ошибка: нужно вводить только цифры от 0 до 9.");
        }
        else
        {
            int number = a * 1000 + b * 100 + c * 10 + d;
            Console.WriteLine($"Сформированное число: {number}");
        }
    }
}

//using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите шестизначное число: ");
        string number = Console.ReadLine();

        if (number.Length != 6 || !int.TryParse(number, out _))
        {
            Console.WriteLine("Ошибка: нужно ввести шестизначное число.");
            return;
        }

        Console.Write("Введите первый разряд (от 1 до 6): ");
        int pos1 = int.Parse(Console.ReadLine());

        Console.Write("Введите второй разряд (от 1 до 6): ");
        int pos2 = int.Parse(Console.ReadLine());

        if (pos1 < 1 || pos1 > 6 || pos2 < 1 || pos2 > 6)
        {
            Console.WriteLine("Ошибка: разряды должны быть от 1 до 6.");
            return;
        }

        char[] digits = number.ToCharArray();

        char temp = digits[pos1 - 1];
        digits[pos1 - 1] = digits[pos2 - 1];
        digits[pos2 - 1] = temp;

        Console.WriteLine("Результат: " + new string(digits));
    }
}
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.Write("Введите дату в формате dd.MM.yyyy: ");
        string input = Console.ReadLine();

        if (!DateTime.TryParseExact(input, "dd.MM.yyyy", null, DateTimeStyles.None, out DateTime date))
        {
            Console.WriteLine("Ошибка: неверный формат даты.");
            return;
        }

        string season;
        int month = date.Month;

        if (month == 12 || month == 1 || month == 2)
            season = "Winter";
        else if (month >= 3 && month <= 5)
            season = "Spring";
        else if (month >= 6 && month <= 8)
            season = "Summer";
        else
            season = "Autumn";

        string dayOfWeek = date.DayOfWeek switch
        {
            DayOfWeek.Monday => "Monday",
            DayOfWeek.Tuesday => "Tuesday",
            DayOfWeek.Wednesday => "Wednesday",
            DayOfWeek.Thursday => "Thursday",
            DayOfWeek.Friday => "Friday",
            DayOfWeek.Saturday => "Saturday",
            DayOfWeek.Sunday => "Sunday",
            _ => ""
        };

        Console.WriteLine($"{season} {dayOfWeek}");
    }
}

//using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите температуру: ");
        double temp = double.Parse(Console.ReadLine());

        Console.WriteLine("Выберите направление перевода:");
        Console.WriteLine("1 - из Фаренгейта в Цельсий");
        Console.WriteLine("2 - из Цельсия в Фаренгейт");

        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
        {
            double celsius = (temp - 32) * 5 / 9;
            Console.WriteLine($"Температура в Цельсиях: {celsius:F2}");
        }
        else if (choice == 2)
        {
            double fahrenheit = temp * 9 / 5 + 32;
            Console.WriteLine($"Температура в Фаренгейтах: {fahrenheit:F2}");
        }
        else
        {
            Console.WriteLine("Ошибка: неверный выбор.");
        }
    }
}

//using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите первое число: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Введите второе число: ");
        int b = int.Parse(Console.ReadLine());

        int start = Math.Min(a, b);
        int end = Math.Max(a, b);

        Console.WriteLine("Четные числа в диапазоне:");

        for (int i = start; i <= end; i++)
        {
            if (i % 2 == 0)
            {
                Console.Write(i + " ");
            }
        }
    }
}

