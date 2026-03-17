using System;

namespace ConsoleApp46
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            Console.Write("Введите имя героя: ");
            string heroName = Console.ReadLine();
            Person hero = new Person(100, heroName);

            char[,] map = new char[25, 25];
            Map.Array(map);

            // Добавляем портал на карту
            map[12, 12] = '0';

            // Добавляем кузницу на карту если уровень мира > 1
            if (Map.levelWorld > 1)
            {
                map[8, 8] = (char)19;
            }

            while (hero.HP > 0)
            {
                Console.SetCursorPosition(0, 0);

                Map.GetMap(map);
                Person.GetCharacter(hero);

                ConsoleKey key = Console.ReadKey().Key;

                switch (key)
                {
                    case ConsoleKey.UpArrow:

                        if (Map.GetIvent(hero, map, -1, 0))
                        {
                            Map.UpArray(map);
                        }
                        break;

                    case ConsoleKey.DownArrow:

                        if (Map.GetIvent(hero, map, 1, 0))
                        {
                            Map.DownArray(map);
                        }
                        break;

                    case ConsoleKey.LeftArrow:

                        if (Map.GetIvent(hero, map, 0, -1))
                        {
                            Map.LeftArray(map);
                        }
                        break;

                    case ConsoleKey.RightArrow:

                        if (Map.GetIvent(hero, map, 0, 1))
                        {
                            Map.RightArray(map);
                        }
                        break;
                }

                // После перемещения проверяем и обновляем портал и кузницу
                int heroX = (map.GetLength(0) - 1) / 2;
                int heroY = (map.GetLength(1) - 1) / 2;

                // Если герой наступил на портал, создаем новый портал в другом месте
                if (map[heroX, heroY] == '0')
                {
                    map[heroX, heroY] = '.';

                    Random rnd = new Random();
                    int newPortalX, newPortalY;
                    do
                    {
                        newPortalX = rnd.Next(0, map.GetLength(0));
                        newPortalY = rnd.Next(0, map.GetLength(1));
                    } while (map[newPortalX, newPortalY] != '.');

                    map[newPortalX, newPortalY] = '0';
                }

                // Если герой наступил на кузницу, создаем новую кузницу в другом месте
                if (map[heroX, heroY] == (char)19)
                {
                    map[heroX, heroY] = '.';

                    if (Map.levelWorld > 1)
                    {
                        Random rnd = new Random();
                        int newForgeX, newForgeY;
                        do
                        {
                            newForgeX = rnd.Next(0, map.GetLength(0));
                            newForgeY = rnd.Next(0, map.GetLength(1));
                        } while (map[newForgeX, newForgeY] != '.');

                        map[newForgeX, newForgeY] = (char)19;
                    }
                }
            }

            Console.Clear();
            Console.WriteLine("Игра окончена! Ваш герой погиб.");
            Console.ReadKey();
        }
    }
}