using System;

namespace pr2
{
    class Program
    {
        // простое меню запуска нужной задачи
        static void Main()
        {
            Console.WriteLine("выберите задачу 1..7:");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1": task1.Run(); break;
                case "2": task2.Run(); break;
                case "3": task3.Run(); break;
                case "4": task4.Run(); break;
                case "5": task5.Run(); break;
                case "6": task6.Run(); break;
                case "7": task7.Run(); break;
                default:
                    Console.WriteLine("нужно ввести число от 1 до 7");
                    break;
            }
        }
    }
}
