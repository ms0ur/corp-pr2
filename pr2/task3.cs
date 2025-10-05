using System;

namespace pr2
{
    // задача 3 - сокращение дроби m/n
    class task3
    {
        // добавлена нормализация знака чтобы знаменатель был неотрицательным
        static void Normalize(ref int m, ref int n)
        {
            if (n < 0)
            {
                m = -m;
                n = -n;
            }
        }

        // метод для нахождения нод (алгоритм евклида)
        static int FindGCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return Math.Abs(a);
        }

        public static void Run()
        {
            // ввод чисел
            Console.Write("введите числитель m: ");
            int m = int.Parse(Console.ReadLine());
            Console.Write("введите знаменатель n: ");
            int n = int.Parse(Console.ReadLine());

            if (n == 0)
            {
                Console.WriteLine("знаменатель не должен быть равен 0");
                return;
            }

            Normalize(ref m, ref n);
            // находим нод
            int gcd = FindGCD(m, n);
            // сокращаем дробь
            int numerator = m / gcd;
            int denominator = n / gcd;
            // выводим результат
            Console.WriteLine($"несократимая дробь: {numerator}/{denominator}");
        }
    }
}