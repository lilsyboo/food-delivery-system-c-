using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _11a_15__22
{// Главна входна точка на приложението
    internal static class Program
    {
        /// <summary>
        /// Главната входна точка на приложението.
        /// Тук стартира цялото WinForms приложение.
        /// </summary>
        [STAThread] // Задава Single-Threaded Apartment модел — изискване за WinForms
        static void Main()
        {
            // Активираме визуалните стилове на Windows (модерен изглед на контролите)
            Application.EnableVisualStyles();

            // Задаваме съвместимост на текстовото рендиране
            Application.SetCompatibleTextRenderingDefault(false);

            // Зареждаме запазените данни (потребители, профили) от JSON файлове
            DataManager.LoadData();

            // Стартираме приложението с Login формата (Form4)
            Application.Run(new Form4());
        }
    }
}
