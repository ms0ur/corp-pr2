using System;

namespace pr2
{
    // задача 1 - ряды: вычисление e^x по ряду маклорена и n-го члена
    class task1
    {
        // вынесена проверка точности в отдельную функцию для читаемости
        static bool IsValidEpsilon(double e)
        {
            return e > 0 && e < 0.01;
        }

        // функция для вычисления факториала
        static double Factorial(int n)
        {
            if (n == 0) return 1;
            double result = 1;
            for (int i = 1; i <= n; i++)
                result *= i;
            return result;
        }

        // функция для вычисления n-го члена ряда маклорена (пример для e^x)
        static double GetNthTerm(double x, int n)
        {
            return Math.Pow(x, n) / Factorial(n);
        }

        // функция для вычисления суммы ряда с заданной точностью
        static double CalculateSeries(double x, double epsilon)
        {
            double sum = 0;
            double term = 1; // первый член ряда
            int n = 0;
            while (Math.Abs(term) > epsilon)
            {
                sum += term;
                n++;
                term = Math.Pow(x, n) / Factorial(n); // вычисление следующего члена
            }
            return sum;
        }

        public static void Run()
        {
            Console.WriteLine("введите x:");
            double x = double.Parse(Console.ReadLine());

            // вычисление с заданной точностью
            Console.WriteLine("введите точность e < 0.01:");
            double epsilon = double.Parse(Console.ReadLine());
            if (!IsValidEpsilon(epsilon))
            {
                Console.WriteLine("точность должна быть меньше 0.01 и больше 0");
                return;
            }

            double result = CalculateSeries(x, epsilon);
            Console.WriteLine($"значение функции с точностью {epsilon}: {result}");

            // вычисление n-го члена
            Console.WriteLine("введите номер члена ряда n:");
            int n = int.Parse(Console.ReadLine());
            double nthTerm = GetNthTerm(x, n);
            Console.WriteLine($"значение {n}-го члена ряда: {nthTerm}");
        }
    }
}
