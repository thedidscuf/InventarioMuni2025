using System;
using System.Windows.Forms;
using InventarioMunicipal.Forms;
using InventarioMunicipal.Data;

namespace InventarioMunicipal
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Inicializar la base de datos y crear todas las tablas necesarias
            DatabaseConnection.InitializeDatabase();

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainFormProfesional());
        }
    }
}