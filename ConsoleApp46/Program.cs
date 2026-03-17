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

            while (hero.HP > 0)
            {
                Console.SetCursorPosition(0, 0);

                Map.GetMap(dungeon);
                Person.GetCharacter(hero);

                if (hero.HP <= 0)
                {
                    break;
                }

                ConsoleKey key = Console.ReadKey().Key;

                bool canMove = true;
                int heroX = (dungeon.GetLength(0) - 1) / 2;
                int heroY = (dungeon.GetLength(1) - 1) / 2;

                // Сохраняем текущую позицию героя
                int oldX = heroX;
                int oldY = heroY;

                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        canMove = Map.GetIvent(hero, dungeon, -1, 0);
                        if (canMove)
                        {
                            // Очищаем старую позицию героя (ставим поляну)
                            dungeon[oldX, oldY] = '.';
                            Map.UpArray(dungeon);
                        }
                        break;

                    case ConsoleKey.DownArrow:
                        canMove = Map.GetIvent(hero, dungeon, 1, 0);
                        if (canMove)
                        {
                            dungeon[oldX, oldY] = '.';
                            Map.DownArray(dungeon);
                        }
                        break;

                    case ConsoleKey.LeftArrow:
                        canMove = Map.GetIvent(hero, dungeon, 0, -1);
                        if (canMove)
                        {
                            dungeon[oldX, oldY] = '.';
                            Map.LeftArray(dungeon);
                        }
                        break;

                    case ConsoleKey.RightArrow:
                        canMove = Map.GetIvent(hero, dungeon, 0, 1);
                        if (canMove)
                        {
                            dungeon[oldX, oldY] = '.';
                            Map.RightArray(dungeon);
                        }
                        break;

                    case ConsoleKey.Escape:
                        Console.Clear();
                        Console.WriteLine("Выход из игры...");
                        return;
                }

                if (hero.HP <= 0)
                {
                    break;
                }

                System.Threading.Thread.Sleep(50);
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("ИГРА ОКОНЧЕНА!");
            Console.ResetColor();
            Console.WriteLine($"Достигнут уровень: {Map.levelWorld}");
            Console.WriteLine($"Собрано монет: {hero.coin}");
            Console.WriteLine($"Сила героя: {hero.Strenght}");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}