using System;

namespace ConsoleApp46
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            Console.Write("Введите никнейм: ");
            string heroName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(heroName)) heroName = " ";

            Person hero = new Person(100, heroName);

            char[,] dungeon = new char[25, 25];
            Map.Array(dungeon);

            dungeon[10, 15] = '0'; 

            if (Map.levelWorld > 1)
            {
                dungeon[18, 5] = (char)19; // расположение кузницы
            }

            while (hero.HP > 0)
            {
                Console.SetCursorPosition(0, 0);

                Map.GetMap(dungeon);
                Person.GetCharacter(hero);

                ConsoleKey key = Console.ReadKey().Key;

                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        if (Map.GetIvent(hero, dungeon, -1, 0))
                        {
                            Map.UpArray(dungeon);
                        }
                        break;

                    case ConsoleKey.DownArrow:
                        if (Map.GetIvent(hero, dungeon, 1, 0))
                        {
                            Map.DownArray(dungeon);
                        }
                        break;

                    case ConsoleKey.LeftArrow:
                        if (Map.GetIvent(hero, dungeon, 0, -1))
                        {
                            Map.LeftArray(dungeon);
                        }
                        break;

                    case ConsoleKey.RightArrow:
                        if (Map.GetIvent(hero, dungeon, 0, 1))
                        {
                            Map.RightArray(dungeon);
                        }
                        break;

                    case ConsoleKey.Escape:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.ResetColor();
                        hero.HP = 0;
                        break;
                }

                int seekerX = (dungeon.GetLength(0) - 1) / 2;
                int seekerY = (dungeon.GetLength(1) - 1) / 2;

                // перемещение портала
                if (dungeon[seekerX, seekerY] == '0')
                {
                    dungeon[seekerX, seekerY] = '.';

                    Random rnd = new Random();
                    int newGateX, newGateY;
                    do
                    {
                        newGateX = rnd.Next(3, dungeon.GetLength(0) - 3);
                        newGateY = rnd.Next(3, dungeon.GetLength(1) - 3);
                    } while (dungeon[newGateX, newGateY] != '.');

                    dungeon[newGateX, newGateY] = '0';

                    Console.Beep(500, 100);
                }

                // расположение лечения
                if (dungeon[seekerX, seekerY] == (char)19)
                {
                    dungeon[seekerX, seekerY] = '.';

                    if (Map.levelWorld > 1)
                    {
                        Random rnd = new Random();
                        int newWorkshopX, newWorkshopY;
                        do
                        {
                            newWorkshopX = rnd.Next(4, dungeon.GetLength(0) - 4);
                            newWorkshopY = rnd.Next(4, dungeon.GetLength(1) - 4);
                        } while (dungeon[newWorkshopX, newWorkshopY] != '.');

                        dungeon[newWorkshopX, newWorkshopY] = (char)19;

                        Console.Beep(300, 100);
                    }
                }

                if (Map.levelWorld > 2 && new Random().Next(100) < 5)
                {
                    int hiddenX = new Random().Next(5, 20);
                    int hiddenY = new Random().Next(5, 20);
                    if (dungeon[hiddenX, hiddenY] == '.')
                    {
                        dungeon[hiddenX, hiddenY] = (char)3; // Сердце
                    }
                }
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;

            Console.ResetColor();
            Console.WriteLine($" {hero.NamePerson} ");
            Console.WriteLine($"Достигнут уровень: {Map.levelWorld}");
            Console.WriteLine($"Собрано монет: {hero.coin}");
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}