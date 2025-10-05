using System;

namespace pr2
{
    // задача 5 - кофейный аппарат с двумя напитками и итоговым отчетом
    class task5
    {
        // добавлен финальный отчет по количеству напитков и выручке
        private const int AMERICANO_WATER = 300; // мл воды для американо
        private const int LATTE_WATER = 30; // мл воды для латте
        private const int LATTE_MILK = 270; // мл молока для латте
        private const int AMERICANO_PRICE = 150; // цена американо
        private const int LATTE_PRICE = 170; // цена латте

        private static int water; // текущий запас воды
        private static int milk; // текущий запас молока
        private static int cupsAmericano;
        private static int cupsLatte;
        private static int revenue;

        static bool CanMakeAmericano() { return water >= AMERICANO_WATER; }
        static bool CanMakeLatte() { return water >= LATTE_WATER && milk >= LATTE_MILK; }
        static bool CanMakeAny() { return CanMakeAmericano() || CanMakeLatte(); }

        static void ShowRemainingResources()
        {
            Console.WriteLine($"осталось воды: {water} мл");
            Console.WriteLine($"осталось молока: {milk} мл");
        }

        static void MakeAmericano()
        {
            if (water >= AMERICANO_WATER)
            {
                water -= AMERICANO_WATER;
                revenue += AMERICANO_PRICE;
                cupsAmericano++;
                Console.WriteLine($"готовится американо. стоимость: {AMERICANO_PRICE} руб.");
                ShowRemainingResources();
            }
            else
            {
                Console.WriteLine("не хватает воды");
            }
        }

        static void MakeLatte()
        {
            if (water >= LATTE_WATER && milk >= LATTE_MILK)
            {
                water -= LATTE_WATER;
                milk -= LATTE_MILK;
                revenue += LATTE_PRICE;
                cupsLatte++;
                Console.WriteLine($"готовится латте. стоимость: {LATTE_PRICE} руб.");
                ShowRemainingResources();
            }
            else
            {
                if (water < LATTE_WATER) Console.WriteLine("не хватает воды");
                else Console.WriteLine("не хватает молока");
            }
        }

        static void PrintReport()
        {
            Console.WriteLine("ингредиенты подошли к концу или обслуживание завершено");
            Console.WriteLine($"остаток воды: {water} мл");
            Console.WriteLine($"остаток молока: {milk} мл");
            Console.WriteLine($"всего американо: {cupsAmericano}");
            Console.WriteLine($"всего латте: {cupsLatte}");
            Console.WriteLine($"итоговая выручка: {revenue} руб.");
        }

        public static void Run()
        {
            // запрашиваем начальный запас ингредиентов
            Console.Write("введите количество воды мл: ");
            water = int.Parse(Console.ReadLine());
            Console.Write("введите количество молока мл: ");
            milk = int.Parse(Console.ReadLine());

            // обслуживание пользователей до исчерпания ресурсов
            while (CanMakeAny())
            {
                Console.WriteLine("выберите напиток: 1 - американо, 2 - латте, 0 - завершить");
                int choice = int.Parse(Console.ReadLine());
                if (choice == 0) break;
                if (choice == 1) MakeAmericano();
                else if (choice == 2) MakeLatte();
                else Console.WriteLine("неверный выбор");
            }

            // отчет
            PrintReport();
        }
    }
}
