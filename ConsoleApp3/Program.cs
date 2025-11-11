using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            Console.WriteLine("1. Парні числа від 1 до 20:");
            for (int i = 2; i <= 20; i += 2)
                Console.Write(i + " ");
            Console.WriteLine("\n");

            // 2
            int sum = 0;
            for (int i = 1; i <= 100; i++)
                sum += i;
            Console.WriteLine($"2. Сума всіх чисел від 1 до 100: {sum}\n");

            // 3
            Console.Write("3. Введіть число для таблиці множення: ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine($"Таблиця множення для {n}:");
            for (int i = 1; i <= 10; i++)
                Console.WriteLine($"{n} × {i} = {n * i}");
            Console.WriteLine();

            // 4
            Console.Write("4. Введіть число для обчислення факторіала: ");
            int factNum = int.Parse(Console.ReadLine());
            long fact = 1;
            for (int i = 2; i <= factNum; i++)
                fact *= i;
            Console.WriteLine($"Факторіал числа {factNum}: {fact}\n");

            // 5
            int primeSum = 0;
            for (int i = 2; i <= 50; i++)
                if (IsPrime(i))
                    primeSum += i;
            Console.WriteLine($"5. Сума всіх простих чисел від 1 до 50: {primeSum}\n");

            // 6
            Console.Write("6. Введіть число для переведення у двійкову систему: ");
            int dec = int.Parse(Console.ReadLine());
            string binary = Convert.ToString(dec, 2);
            Console.WriteLine($"Число {dec} у двійковій системі: {binary}\n");

            // 7
            Console.Write("7. Введіть граничне число для Фібоначчі: ");
            int limit = int.Parse(Console.ReadLine());
            int a = 0, b = 1, fibSum = 0, count = 0;
            while (a < limit)
            {
                fibSum += a;
                int temp = a;
                a = b;
                b = temp + b;
                count++;
            }
            Console.WriteLine($"Сума чисел Фібоначчі, менших за {limit}: {fibSum}");
            Console.WriteLine($"Кількість елементів: {count}\n");

            // 8
            Console.Write("8. Введіть перше число: ");
            int x = int.Parse(Console.ReadLine());
            Console.Write("Введіть друге число: ");
            int y = int.Parse(Console.ReadLine());

            int gcd = Gcd(x, y);
            Console.WriteLine($"НСД({x}, {y}) = {gcd}");
        }

        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i * i <= n; i++)
                if (n % i == 0)
                    return false;
            return true;
        }

        static int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
    }
}
