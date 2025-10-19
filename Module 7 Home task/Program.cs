using System;
using System.Threading;


class DesertSurvival
{
    static int hydration = 50, hunger = 50, energy = 50;
    static bool shelter = false;
    static Random rnd = new Random();


// Мэйн
    static void Main()
    {
        Introduction();
        int day = 1;

        while (true)
        {
            Console.WriteLine($"\n🌅 День {day}");
            ShowStats();

            Console.WriteLine("1 - Поиск воды\n2 - Поиск еды\n3 - Поиск укрытия\n4 - Отдых");
            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": hydration = Math.Min(100, hydration + 30); energy -= 10; break;
                case "2": hunger = Math.Min(100, hunger + 25); energy -= 10; break;
                case "3": shelter = true; energy -= 15; break;
                case "4": energy = Math.Min(100, energy + 20); hydration -= 5; hunger -= 5; break;
                default: Console.WriteLine("Неверный выбор."); continue;
            }

            if (!CheckStatus()) break;

            if (rnd.NextDouble() < 0.2)
            {
                Console.WriteLine("⚠️ Песчаная буря! Энергия и вода уменьшаются!");
                energy -= 15; hydration -= 10;
                if (!CheckStatus()) break;
            }

            day++;
            Thread.Sleep(800);
        }

        Console.WriteLine($"Игра окончена. Вы прожили {day} дней.");
    }

    // Вспомогательные методы

    static void Introduction()
    {
        Console.WriteLine("Добро пожаловать в игру 'Выживание в пустыне'!");
        Console.WriteLine("Вы потерпели крушение и должны выжить, собирая ресурсы.\n");
    }

    static void ShowStats()
    {
        Console.WriteLine($"💧 Вода: {hydration} | 🍖 Еда: {hunger} | ⚡ Энергия: {energy}");
    }

    static bool CheckStatus()
    {
        if (hydration <= 0 || hunger <= 0 || energy <= 0)
        {
            Console.WriteLine("Вы не смогли выжить... 💀");
            return false;
        }
        return true;
    }
}



// Вывод: 

// Всё в одном классе, никаких лишних методов или структур.

// Игрок выбирает действие (1–4), и характеристики обновляются.

// Есть шанс песчаной бури (20%), которая снижает показатели.

// Когда один из параметров падает до 0 игра завершается.