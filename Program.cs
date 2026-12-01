class Program
{
    static void Main()
    {
        int i = 15;

        while (i <= 20)
        {
            Console.WriteLine(i);
            i++;
        }
    }
}


using System;

class Program
{
    static void Main()
    {
        int i = 20;

        while (i >= 10)
        {
            Console.WriteLine(i);
            i--;
        }

        Console.WriteLine("Старт!");
    }
}


class Program
{
    static void Main()
    {
        int i = 1;
        int sum = 0;

        while (i <= 20)
        {
            sum += i;
            i++;
        }

        Console.WriteLine($"Сумма: {sum}");
    }
}
using System;

class Program
{
    static void Main()
    {
        int i = 1;
        int count = 0;

        while (i <= 30)
        {
            if (i % 2 == 0)
            {
                count++;
            }

            i++;
        }

        Console.WriteLine($"Количество чисел: {count}");
    }
}

using System;

class Program
{
    static void Main()
    {
        int sum = 0;
        int count = 0;

        Console.Write("Введите число (0 — завершить): ");
        int number = int.Parse(Console.ReadLine() ?? "");

        while (number != 0)
        {
            sum += number;
            count++;

            Console.Write("Введите следующее число (0 — завершить): ");
            number = int.Parse(Console.ReadLine() ?? "");
        }

        Console.WriteLine($"Сумма введённых чисел: {sum}");
        Console.WriteLine($"Количество чисел: {count}");
    }
}
using System;

class Program
{
    static void Main()
    {
        int positiveSum = 0;
        int positiveCount = 0;

        Console.Write("Введите число (0 — завершить): ");
        int number = int.Parse(Console.ReadLine() ?? "");

        while (number != 0)
        {
            if (number > 0)
            {
                positiveSum += number;
                positiveCount++;
            }

            Console.Write("Введите следующее число (0 — завершить): ");
            number = int.Parse(Console.ReadLine() ?? "");
        }

        Console.WriteLine($"Сумма положительных чисел: {positiveSum}");
        Console.WriteLine($"Количество положительных чисел: {positiveCount}");
    }
}
// using System;

// class Program
// {
//     static void Main()
//     {
//         int i = 1;
//         int sum = 0;

//         while (i <= 5)
//         {
//             sum += i;
//             i++;
//         }

//         Console.WriteLine($"Сумма: {sum}");
//     }
// }
using System;

class Program
{
    static void Main()
    {
        int i = 1;
        int sum = 0;

        while (i <= 30)
        {
            sum += i;
            i++;
        }

        Console.WriteLine($"Сумма: {sum}");
    }
}

using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите фамилию и имя: ");
        string fullName = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(fullName))
        {
            Console.WriteLine("ФИО не введено.");
            return;
        }

        int total = 0;
        int i = 0;

        while (i < fullName.Length)
        {
            total += (int)fullName[i];
            i++;
        }

        int variant = total % 8 + 1;

        Console.WriteLine($"Ваш вариант: №{variant}");
    }
}

using System;

class Program
{
    static void Main()
    {
        int sum = 0;

        Console.Write("Введите число (0 — завершить): ");
        int number = int.Parse(Console.ReadLine() ?? "");

        while (number != 0)
        {
            if (number % 3 == 0)
            {
                sum += number;
            }

            Console.Write("Введите следующее число (0 — завершить): ");
            number = int.Parse(Console.ReadLine() ?? "");
        }

        Console.WriteLine($"Сумма чисел, кратных трём: {sum}");
    }
}