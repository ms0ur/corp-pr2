using System;

namespace pr2
{
    // задача 7 - колонизация марса, поиск максимальной толщины защиты
    class task7
    {
        // вынесена проверка размещения в отдельные функции
        static int CalculateMaxProtection(int n, int a, int b, int h, int w)
        {
            // проверяем возможность размещения без защиты
            if (!CanPlaceModules(n, a, b, h, w, 0))
                return -1; // размещение невозможно

            // бинарный поиск максимальной толщины
            int left = 0;
            int right = Math.Min(h, w) / 2;
            int result = 0;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                if (CanPlaceModules(n, a, b, h, w, mid))
                {
                    result = mid;
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return result;
        }

        static bool CanPlaceModules(int n, int a, int b, int h, int w, int d)
        {
            // размеры модуля с защитой
            int aWithD = a + 2 * d;
            int bWithD = b + 2 * d;
            // проверяем оба варианта ориентации
            return (h >= aWithD && w >= bWithD && CanFit(n, aWithD, bWithD, h, w)) ||
                   (h >= bWithD && w >= aWithD && CanFit(n, bWithD, aWithD, h, w));
        }

        static bool CanFit(int n, int a, int b, int h, int w)
        {
            // максимальное количество модулей по высоте и ширине
            int maxHeight = h / a;
            int maxWidth = w / b;
            return maxHeight * maxWidth >= n;
        }

        public static void Run()
        {
            // ввод данных
            Console.Write("введите количество модулей n: ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("введите размеры модуля a b: ");
            string[] input = Console.ReadLine().Split();
            int a = int.Parse(input[0]);
            int b = int.Parse(input[1]);
            Console.Write("введите размеры поля h w: ");
            input = Console.ReadLine().Split();
            int h = int.Parse(input[0]);
            int w = int.Parse(input[1]);

            // вычисление максимальной толщины защиты
            int maxD = CalculateMaxProtection(n, a, b, h, w);
            Console.WriteLine($"максимальная толщина защиты: {maxD}");
        }
    }
}
