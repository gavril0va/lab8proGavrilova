// class Program
// {
//     static void Main()
//     {
//         int i = 15;

//         while (i <= 20)
//         {
//             Console.WriteLine(i);
//             i++;
//         }
//     }
// }


// using System;

// class Program
// {
//     static void Main()
//     {
//         int i = 20;

//         while (i >= 10)
//         {
//             Console.WriteLine(i);
//             i--;
//         }

//         Console.WriteLine("Старт!");
//     }
// }


// class Program
// {
//     static void Main()
//     {
//         int i = 1;
//         int sum = 0;

//         while (i <= 20)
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