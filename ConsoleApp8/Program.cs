using System;

class Program
{
    static void Main()
    {
        byte order = 0;
        int choice;

        do
        {
            Console.Clear();
            ShowMenu();
            Console.Write("Выберите блюдо (0 - выход): ");
            choice = Convert.ToInt32(Console.ReadLine());

            if (choice >= 1 && choice <= 8)
            {

                order = (byte)(order | (1 << (choice - 1)));
                Console.WriteLine("Блюдо добавлено в заказ!");
            }

            Console.WriteLine("Текущий заказ:");
            ShowOrder(order);

            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();

        } while (choice != 0);

        Console.WriteLine("\nИтоговый заказ:");
        ShowOrder(order);
    }

    static void ShowMenu()
    {
        Console.WriteLine("МЕНЮ РЕСТОРАНА");
        Console.WriteLine("1 - Пицца");
        Console.WriteLine("2 - Бургер");
        Console.WriteLine("3 - Салат");
        Console.WriteLine("4 - Суп");
        Console.WriteLine("5 - Стейк");
        Console.WriteLine("6 - Суши");
        Console.WriteLine("7 - Десерт");
        Console.WriteLine("8 - Напиток");
        Console.WriteLine("0 - Завершить заказ\n");
    }

    static void ShowOrder(byte order)
    {
        if ((order & (1 << 0)) != 0) Console.WriteLine("Пицца");
        if ((order & (1 << 1)) != 0) Console.WriteLine("Бургер");
        if ((order & (1 << 2)) != 0) Console.WriteLine("Салат");
        if ((order & (1 << 3)) != 0) Console.WriteLine("Суп");
        if ((order & (1 << 4)) != 0) Console.WriteLine("Стейк");
        if ((order & (1 << 5)) != 0) Console.WriteLine("Суши");
        if ((order & (1 << 6)) != 0) Console.WriteLine("Десерт");
        if ((order & (1 << 7)) != 0) Console.WriteLine("Напиток");
    }
}
