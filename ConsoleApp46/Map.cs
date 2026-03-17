using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp46
{
    internal class Map
    {
        static public int levelWorld = 1;
        static Random rnd = new Random();

        static public void GetMap(char[,] mas)
        {
            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    if (mas[i, j] == '0')
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write(mas[i, j] + " "); /* портал*/
                        Console.ResetColor();
                    }
                    else if (mas[i, j] == (char)1)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.Write(mas[i, j] + " "); /*враг*/
                        Console.ResetColor();
                    }
                    else if (mas[i, j] == (char)3)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(mas[i, j] + " "); /* лечение*/
                        Console.ResetColor();
                    }
                    else if (mas[i, j] == (char)19)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write(mas[i, j] + " "); /*кузница*/
                        Console.ResetColor();
                    }
                    else if (mas[i, j] == (char)5) // дерево
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.Write(mas[i, j] + " ");
                        Console.ResetColor();
                    }
                    else if (mas[i, j] == (char)2) /*герой*/
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write(mas[i, j] + " ");
                        Console.ResetColor();
                    }
                    else if (mas[i, j] == (char)35) // кусты
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.Write(mas[i, j] + " ");
                        Console.ResetColor();
                    }
                    else if (mas[i, j] == '.') // поляна
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(". ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write(mas[i, j] + " ");
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        static public void Array(char[,] mas)
        {
            Random rnd = new Random();

            // Сначала заполняем всё полянами
            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    mas[i, j] = '.';
                }
            }

            // Создаем проход к центру карты
            int centerX = mas.GetLength(0) / 2;
            int centerY = mas.GetLength(1) / 2;

            // Очищаем центр и вокруг него
            for (int i = centerX - 3; i <= centerX + 3; i++)
            {
                for (int j = centerY - 3; j <= centerY + 3; j++)
                {
                    if (i >= 0 && i < mas.GetLength(0) && j >= 0 && j < mas.GetLength(1))
                    {
                        mas[i, j] = '.';
                    }
                }
            }

            // Добавляем деревья
            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    if (Math.Abs(i - centerX) < 4 && Math.Abs(j - centerY) < 4)
                        continue;

                    int count = rnd.Next(100);
                    if (count < 15)
                    {
                        mas[i, j] = (char)5;
                    }
                }
            }

            // Добавляем кусты
            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    if (Math.Abs(i - centerX) < 3 && Math.Abs(j - centerY) < 3)
                        continue;

                    int count = rnd.Next(100);
                    if (count < 25 && mas[i, j] == '.')
                    {
                        mas[i, j] = (char)35;
                    }
                }
            }

            // Добавляем врагов
            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    int count = rnd.Next(100);

                    if (count < 5 && mas[i, j] != (char)5)
                    {
                        mas[i, j] = (char)1;
                    }
                }
            }

            // Добавляем сердца
            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    int count = rnd.Next(100);
                    if (count >= 97 && mas[i, j] == '.')
                    {
                        mas[i, j] = (char)3;
                    }
                }
            }

            // Добавляем портал
            PlacePortal(mas);

            // Добавляем кузницу
            if (levelWorld > 1)
            {
                PlaceForge(mas);
            }

            // Устанавливаем игрока в центр
            mas[centerX, centerY] = (char)2;
        }

        static void PlacePortal(char[,] mas)
        {
            for (int attempts = 0; attempts < 50; attempts++)
            {
                int x = rnd.Next(5, mas.GetLength(0) - 5);
                int y = rnd.Next(5, mas.GetLength(1) - 5);

                if (mas[x, y] != (char)5 && mas[x, y] != (char)2)
                {
                    mas[x, y] = '0';
                    return;
                }
            }

            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    if (mas[i, j] == '.')
                    {
                        mas[i, j] = '0';
                        return;
                    }
                }
            }
        }

        static void PlaceForge(char[,] mas)
        {
            for (int attempts = 0; attempts < 30; attempts++)
            {
                int x = rnd.Next(3, mas.GetLength(0) - 3);
                int y = rnd.Next(3, mas.GetLength(1) - 3);

                if ((mas[x, y] == '.' || mas[x, y] == (char)35) && mas[x, y] != (char)2)
                {
                    mas[x, y] = (char)19;
                    return;
                }
            }
        }

        static public void UpArray(char[,] mas)
        {
            char[] temp = new char[mas.GetLength(0)];

            for (int i = (mas.GetLength(0) - 1); i >= 0; i--)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    if (i == (mas.GetLength(0) - 1))
                    {
                        temp[j] = mas[i, j];
                    }
                    else if (i == 0)
                    {
                        mas[i, j] = temp[j];
                    }
                    if (i != 0)
                    {
                        mas[i, j] = mas[i - 1, j];
                    }
                }
            }

            mas[(mas.GetLength(0) - 1) / 2, (mas.GetLength(1) - 1) / 2] = (char)2;
            GetMap(mas);
            Win(mas);
        }

        static public void DownArray(char[,] mas)
        {
            char[] temp = new char[mas.GetLength(0)];

            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    if (i == 0)
                    {
                        temp[j] = mas[i, j];
                    }
                    else if (i == (mas.GetLength(0) - 1))
                    {
                        mas[i, j] = temp[j];
                    }
                    if (i != (mas.GetLength(0) - 1))
                    {
                        mas[i, j] = mas[i + 1, j];
                    }
                }
            }

            mas[(mas.GetLength(0) - 1) / 2, (mas.GetLength(1) - 1) / 2] = (char)2;
            GetMap(mas);
            Win(mas);
        }

        static public void LeftArray(char[,] mas)
        {
            char[] temp = new char[mas.GetLength(1)];

            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = (mas.GetLength(1) - 1); j >= 0; j--)
                {
                    if (j == (mas.GetLength(1) - 1))
                    {
                        temp[i] = mas[i, j];
                    }
                    else if (j == 0)
                    {
                        mas[i, j] = temp[i];
                    }
                    if (j != 0)
                    {
                        mas[i, j] = mas[i, j - 1];
                    }
                }
            }

            mas[(mas.GetLength(0) - 1) / 2, (mas.GetLength(1) - 1) / 2] = (char)2;
            GetMap(mas);
            Win(mas);
        }

        static public void RightArray(char[,] mas)
        {
            char[] temp = new char[mas.GetLength(1)];

            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    if (j == 0)
                    {
                        temp[i] = mas[i, j];
                    }
                    else if (j == (mas.GetLength(1) - 1))
                    {
                        mas[i, j] = temp[i];
                    }
                    if (j != (mas.GetLength(1) - 1))
                    {
                        mas[i, j] = mas[i, j + 1];
                    }
                }
            }

            mas[(mas.GetLength(0) - 1) / 2, (mas.GetLength(1) - 1) / 2] = (char)2;
            GetMap(mas);
            Win(mas);
        }

        static bool Win(char[,] mas)
        {
            bool hasEnemies = false;

            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    if (mas[i, j] == (char)1)
                        hasEnemies = true;
                }
            }

            if (!hasEnemies)
            {
                return true;
            }

            return false;
        }

        static void Batle(Person Hero, char[,] mas)
        {
            Person Enemy = new Person(Map.levelWorld * 10);

            while (Enemy.HP > 0 && Hero.HP > 0)
            {
                int Shot = rnd.Next(10);
                Enemy.HP -= Shot + Hero.Strenght;

                if (Enemy.HP <= 0) break;

                Shot = rnd.Next(10);
                Hero.HP -= Shot + levelWorld * 5;
            }

            if (Enemy.HP <= 0)
            {
                Hero.coin += rnd.Next(100);
            }
        }

        static void Heart(Person Hero, char[,] mas)
        {
            Hero.MaxHP += 10;
            Hero.HP = Hero.MaxHP;
        }

        static void Portal(Person Hero, char[,] mas)
        {
            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    if (mas[i, j] == (char)3)
                    {
                        Hero.coin += 100;
                    }
                }
            }
            Hero.HP = Hero.MaxHP;
            levelWorld++;
            Array(mas);
        }

        static void Forge(Person Hero)
        {
            Console.WriteLine("Выберите действие");
            Console.WriteLine("1. Улучшить силу на 2");
            Console.WriteLine("Для выхода нажмите Enter");
            Console.WriteLine($"Оставшиеся деньги {Hero.coin}");

            ConsoleKey key;
            while ((key = Console.ReadKey().Key) != ConsoleKey.Enter)
            {
                switch (key)
                {
                    case ConsoleKey.NumPad1:
                        if (Hero.coin > 250)
                        {
                            Hero.Strenght += 2;
                            Hero.coin -= 250;
                            Console.WriteLine($"Сила увеличена на 2, Текущая сила = {Hero.Strenght}");
                            Console.WriteLine($"Оставшиеся деньги {Hero.coin}");
                        }
                        else
                        {
                            Console.WriteLine("Недостаточно деняк");
                        }
                        break;
                }
            }
        }

        static public bool GetIvent(Person Hero, char[,] mas, int A = 0, int B = 0)
        {
            int newX = ((mas.GetLength(0) - 1) / 2) + A;
            int newY = ((mas.GetLength(1) - 1) / 2) + B;

            if (newX < 0 || newX >= mas.GetLength(0) || newY < 0 || newY >= mas.GetLength(1))
                return false;

            char key = mas[newX, newY];

            switch (key)
            {
                case (char)1:
                    Batle(Hero, mas);
                    break;
                case (char)3:
                    Heart(Hero, mas);
                    break;
                case '0':
                    Portal(Hero, mas);
                    break;
                case (char)19:
                    Forge(Hero);
                    break;
                case (char)5:
                    Console.Beep(200, 100);
                    return false;
                case (char)35:
                    if (rnd.Next(100) < 15)
                    {
                        Batle(Hero, mas);
                    }
                    break;
                default:
                    break;
            }
            return true;
        }
    }
}