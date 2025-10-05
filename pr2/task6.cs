using System;

namespace pr2
{
    // задача 6 - лабораторный опыт с антибиотиком
    class task6
    {
        // остановка цикла и при нуле бактерий как требует условие
        public static void Run()
        {
            // ввод начальных данных
            Console.Write("введите количество бактерий n: ");
            int N = int.Parse(Console.ReadLine());
            Console.Write("введите количество капель антибиотика x: ");
            int X = int.Parse(Console.ReadLine());

            int bacteria = N; // текущее количество бактерий
            int hours = 0; // счетчик часов
            int killPower = X * 10; // начальная мощность антибиотика

            Console.WriteLine("динамика изменения количества бактерий:");
            // цикл моделирования процесса
            while (killPower > 0 && bacteria > 0)
            {
                hours++;
                // бактерии удваиваются
                bacteria *= 2;
                // антибиотик убивает бактерии
                bacteria -= killPower;
                // мощность антибиотика уменьшается
                killPower -= X;
                // количество бактерий не может быть отрицательным
                if (bacteria < 0) bacteria = 0;
                Console.WriteLine($"час {hours}: бактерий = {bacteria}, мощность антибиотика = {killPower}");
            }
            Console.WriteLine($"процесс завершен через {hours} часов");
            Console.WriteLine($"конечное количество бактерий: {bacteria}");
        }
    }
}