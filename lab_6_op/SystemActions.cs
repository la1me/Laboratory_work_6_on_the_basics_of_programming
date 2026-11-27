using System;
using System.Collections.Generic;
using System.Text;

namespace lab_6_op
{
    /// <summary>
    /// Класс вывода информации об авторе и выхода.
    /// </summary>
    public class SystemActions
    {
        /// <summary>
        /// Отображает информацию о разработчике программы и ожидает подтверждения закрытия окна.
        /// </summary>
        /// <returns>True, если нужно вернуться в меню; False для завершения.</returns>
        public static bool Auth()
        {
            Console.WriteLine("Об авторе: Костюченко Леонид Александрович группа - 6104-090301D");
            bool inaut = true;
            while (inaut == true)
            {
                Console.Write("Закрыть? д/н: ");
                string ex = Console.ReadLine();
                switch (ex)
                {
                    case "д": return false;
                    case "н": Console.Write("\n"); inaut = false; return true;
                    default: Console.Write("Вы ввели не д или н.\n"); break;
                }
            }
            return true;
        }
        // Not used in lab 6 
        ///// <summary>
        ///// Запрашивает подтверждение пользователя на выход из приложения.
        ///// </summary>
        ///// <returns>False, если пользователь подтвердил выход, иначе True.</returns>
        //public static bool Exit()
        //{
        //    bool inexit = true;
        //    while (inexit == true)
        //    {
        //        Console.Write("Вы уверены? \nНажмите \"д\" чтобы выйти, \"н\" чтобы остаться.\n");
        //        string ex1 = Console.ReadLine();
        //        switch (ex1)
        //        {
        //            case "д": return false;
        //            case "н": Console.Write("\n"); return true;
        //            default: Console.Write("Вы ввели не д или н\n"); break;
        //        }
        //    }
        //    return true;
        //} 
    }
}
