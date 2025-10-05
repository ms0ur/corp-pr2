using System;

namespace pr2
{
    // задача 4 - угадай число 0-63 за фиксированное число шагов
    class task4
    {
        // добавлен разбор ответа 1 или 0 включая короткие слова на русском и английском
        static bool ReadYesNo()
        {
            while (true)
            {
                string s = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (s == "1" || s == "y" || s == "yes" || s == "da" || s == "д" || s == "да") return true;
                if (s == "0" || s == "n" || s == "no"  || s == "net"|| s == "н" || s == "нет") return false;
                Console.Write("введите 1 - да или 0 - нет: ");
            }
        }

        public static void Run()
        {
            Console.WriteLine("загадайте число от 0 до 63");
            Console.WriteLine("отвечайте 1 - да или 0 - нет");

            // начальные границы поиска
            int lower = 0;
            int upper = 63;

            // массив битовых масок для проверки каждого бита
            int[] masks = { 32, 16, 8, 4, 2, 1 };
            int result = 0;

            foreach (int mask in masks)
            {
                Console.Write($"ваше число больше или равно {lower + mask}? (1 или 0): ");
                bool yes = ReadYesNo();
                if (yes)
                {
                    result |= mask; // устанавливаем соответствующий бит в 1
                    lower += mask;
                }
                else
                {
                    upper = lower + mask - 1;
                }
            }

            Console.WriteLine($"ваше число: {result}");
        }
    }
}