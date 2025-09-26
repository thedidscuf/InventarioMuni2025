using Microsoft.Data.Sqlite;
using System.IO;

namespace InventarioMunicipal.Data
{
    public class DatabaseConnection
    {
        private static readonly string DatabasePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "InventarioMunicipal",
            "InventarioMunicipal.db"
        );

        public static string GetConnectionString()
        {
            var directory = Path.GetDirectoryName(DatabasePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory!);
            }

            // Microsoft.Data.Sqlite no soporta el parámetro 'Version' en la cadena de conexión.
            // Solo se debe usar 'Data Source'.
            return $"Data Source={DatabasePath};";
        }

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(GetConnectionString());
        }

        public static void InitializeDatabase()
        {
            using var connection = GetConnection();
            connection.Open();

            var commands = new[]
            {
                @"CREATE TABLE IF NOT EXISTS Productos (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CodigoInterno TEXT NOT NULL,
                    Nombre TEXT NOT NULL,
                    Categoria TEXT NOT NULL,
                    CantidadDisponible REAL NOT NULL DEFAULT 0,
                    UnidadMedida TEXT NOT NULL,
                    PrecioUnitario REAL NOT NULL DEFAULT 0,
                    FechaIngreso TEXT NOT NULL,
                    Observaciones TEXT
                )",

                @"CREATE TABLE IF NOT EXISTS Departamentos (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    Encargado TEXT NOT NULL,
                    Observaciones TEXT
                )",

                @"CREATE TABLE IF NOT EXISTS InventarioDepartamento (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductoId INTEGER NOT NULL,
                    DepartamentoId INTEGER NOT NULL,
                    CantidadAsignada REAL NOT NULL DEFAULT 0,
                    FOREIGN KEY (ProductoId) REFERENCES Productos(Id),
                    FOREIGN KEY (DepartamentoId) REFERENCES Departamentos(Id),
                    UNIQUE(ProductoId, DepartamentoId)
                )",

                @"CREATE TABLE IF NOT EXISTS Movimientos (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductoId INTEGER NOT NULL,
                    TipoMovimiento TEXT NOT NULL,
                    Cantidad REAL NOT NULL,
                    FechaMovimiento TEXT NOT NULL,
                    Observaciones TEXT,
                    DepartamentoId INTEGER,
                    FOREIGN KEY (ProductoId) REFERENCES Productos(Id),
                    FOREIGN KEY (DepartamentoId) REFERENCES Departamentos(Id)
                )"
            };

            foreach (var commandText in commands)
            {
                using var command = new SqliteCommand(commandText, connection);
                command.ExecuteNonQuery();
            }
        }
    }
}