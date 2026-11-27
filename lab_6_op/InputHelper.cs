using System;
using System.Collections.Generic;
using System.Text;

namespace lab_6_op
{
    /// <summary>
    /// Класс содержащий методы для ввода пользователем данных.
    /// </summary>
    public static class InputHelper
    {
        /// <summary>
        /// Считывает с консоли вещественное число (double).
        /// </summary>
        /// <returns>Введённое вещественное число.</returns>
        public static double Vvod()
        {
            double a;
            while (!double.TryParse(Console.ReadLine(), out a)) { Console.Write("Вы ввели не число попробуте заного: "); }
            return a;
        }

        /// <summary>
        /// Считывает с консоли целое число (int).
        /// </summary>
        /// <returns>Введённое целое число.</returns>
        public static int VvodInt()
        {
            int a;
            while (!int.TryParse(Console.ReadLine(), out a)) { Console.Write("Вы ввели не целое число попробуте заного: "); }
            return a;
        }

        /// <summary>
        /// Запрашивает у пользователя шахматную координату (например, "e2") и преобразует её в индексы двумерного массива.
        /// </summary>
        /// <param name="rowind">Выходной параметр индекса строки (0-7).</param>
        /// <param name="colind">Выходной параметр индекса столбца (0-7).</param>
        public static void VvodPose(out int rowind, out int colind)//+
        {
            rowind = -1;
            colind = -1;
            bool isInputCorrect = false;
            while (!isInputCorrect)
            {
                string input = Console.ReadLine();
                if (input != null && input.Length == 2)
                {
                    NotationToNum(input, out rowind, out colind);
                    if (rowind != -1 && colind != -1)
                    {
                        isInputCorrect = true;
                    }
                }
                else
                {
                    Console.Write("Некорректный ввод. Повторите: ");
                }
            }
        }

        private static void NotationToNum(string step, out int rowind, out int colind)
        {
            rowind = -1;
            colind = -1;
            char first = step[0];
            int firstint = -1;
            switch (first)
            {
                case 'a':
                    {
                        firstint = 1;
                        break;
                    }
                case 'b':
                    {
                        firstint = 2;
                        break;
                    }
                case 'c':
                    {
                        firstint = 3;
                        break;
                    }
                case 'd':
                    {
                        firstint = 4;
                        break;
                    }
                case 'e':
                    {
                        firstint = 5;
                        break;
                    }
                case 'f':
                    {
                        firstint = 6;
                        break;
                    }
                case 'g':
                    {
                        firstint = 7;
                        break;
                    }
                case 'h':
                    {
                        firstint = 8;
                        break;
                    }
            }
            char second = step[1];
            int secondint = -1;
            switch (second)
            {
                case '1':
                    {
                        secondint = 1;
                        break;
                    }
                case '2':
                    {
                        secondint = 2;
                        break;
                    }
                case '3':
                    {
                        secondint = 3;
                        break;
                    }
                case '4':
                    {
                        secondint = 4;
                        break;
                    }
                case '5':
                    {
                        secondint = 5;
                        break;
                    }
                case '6':
                    {
                        secondint = 6;
                        break;
                    }
                case '7':
                    {
                        secondint = 7;
                        break;
                    }
                case '8':
                    {
                        secondint = 8;
                        break;
                    }
            }

            if (firstint >= 1 && firstint <= 8 && secondint >= 1 && secondint <= 8)
            {
                colind = firstint - 1;
                rowind = secondint - 1;
            }
            else Console.WriteLine("Не коректный ввод");
        }
    }
}
