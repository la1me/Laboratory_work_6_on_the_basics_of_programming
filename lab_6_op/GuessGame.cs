using System;
using System.Collections.Generic;
using System.Text;

namespace lab_6_op
{
    /// <summary>
    /// Класс содержащий логику математической игры по угадыванию значения функции.
    /// </summary>
    public class GuessGame
    {
        /// <summary>
        /// Запускает игру: запрашивает входные параметры, проверяет ОДЗ и передаёт управление логике угадывания.
        /// </summary>
        public static void StartGame(double z1, double z2, double ans)
        {
            bool z2check = true;
            while (z2check)
            {
                if (Math.Cos(z2) < 0)
                {
                    MessageBox.Show("Не подходящие значение b, введите другое: ");
                    return;
                }
                else z2check = false;
            }
            logGame(z1, z2, ans);
        }
        private static double Funct(double z1, double z2)
        {
            const double p = Math.PI;
            double f = Math.Round(Math.Pow(Math.Sin((3 * p / 4) + (z1 / 3)), 2) + Math.Sqrt(Math.Cos(z2)), 2);
            f = Math.Round(f, 2);
            return f;
        }

        private static void logGame(double z1, double z2, double ans)
        {
            double f;
            f = Funct(z1, z2);
            int i = 0;
            while (i < 2 && ans != f)
            {
                i++;
                MessageBox.Show("Неверно!");
                bool right = false;
                while (!right)
                {
                    string input = Microsoft.VisualBasic.Interaction.InputBox("Введите новый предпологоемый ответ:");
                    if (!double.TryParse(input, out ans))
                    {
                        MessageBox.Show("Ошибка ввода.");
                    }
                    else
                    {
                        right = true;
                    }
                }
                    
            }
            if (ans == f)
            { MessageBox.Show("Uraaa!!\n"); i = 5; return; }
            else
            { MessageBox.Show($"Попытки кончились, верный ответ: {f}\n"); return; }
        }

    }
}
