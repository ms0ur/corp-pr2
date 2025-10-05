using System;

namespace pr2
{
    // задача 2 - счастливый билет, только числовые операции без строк и массивов
    class task2
    {
        // полностью числовая проверка без строк и массивов как требуется условием
        static bool IsSixDigit(int n)
        {
            return n >= 100000 && n <= 999999;
        }

        static int SumFirstThree(int n)
        {
            int d1 = (n / 100000) % 10;
            int d2 = (n / 10000) % 10;
            int d3 = (n / 1000) % 10;
            return d1 + d2 + d3;
        }

        static int SumLastThree(int n)
        {
            int d4 = (n / 100) % 10;
            int d5 = (n / 10) % 10;
            int d6 = n % 10;
            return d4 + d5 + d6;
        }

        public static void Run()
        {
            Console.Write("введите шестизначный номер билета: ");
            int ticket = int.Parse(Console.ReadLine());

            if (!IsSixDigit(ticket))
            {
                Console.WriteLine("ошибка: введите корректный шестизначный номер");
                return;
            }

            int sumFirst = SumFirstThree(ticket);
            int sumLast = SumLastThree(ticket);

            if (sumFirst == sumLast)
                Console.WriteLine("билет счастливый");
            else
                Console.WriteLine("билет обычный");
        }
    }
}