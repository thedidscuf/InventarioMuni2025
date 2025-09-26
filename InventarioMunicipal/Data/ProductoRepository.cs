using InventarioMunicipal.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace InventarioMunicipal.Data
{
    public class ProductoRepository
    {
        public List<Producto> GetAll()
        {
            var productos = new List<Producto>();
            
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            
            var command = new SqliteCommand("SELECT * FROM Productos", connection);
            using var reader = command.ExecuteReader();
            
            while (reader.Read())
            {
                productos.Add(new Producto
                {
                    Id = reader.GetInt32(0),
                    CodigoInterno = reader.GetString(1),
                    Nombre = reader.GetString(2),
                    Categoria = reader.GetString(3),
                    CantidadDisponible = reader.GetDecimal(4),
                    UnidadMedida = reader.GetString(5),
                    PrecioUnitario = reader.GetDecimal(6),
                    FechaIngreso = DateTime.Parse(reader.GetString(7)),
                    Observaciones = reader.IsDBNull(8) ? string.Empty : reader.GetString(8)
                });
            }
            
            return productos;
        }

        public List<Producto> Search(string searchTerm)
        {
            var productos = new List<Producto>();
            
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            
            var command = new SqliteCommand(
                "SELECT * FROM Productos WHERE " +
                "LOWER(Nombre) LIKE @search OR " +
                "LOWER(CodigoInterno) LIKE @search OR " +
                "LOWER(Categoria) LIKE @search", connection);
            
            command.Parameters.AddWithValue("@search", $"%{searchTerm.ToLower()}%");
            
            using var reader = command.ExecuteReader();
            
            while (reader.Read())
            {
                productos.Add(new Producto
                {
                    Id = reader.GetInt32(0),
                    CodigoInterno = reader.GetString(1),
                    Nombre = reader.GetString(2),
                    Categoria = reader.GetString(3),
                    CantidadDisponible = reader.GetDecimal(4),
                    UnidadMedida = reader.GetString(5),
                    PrecioUnitario = reader.GetDecimal(6),
                    FechaIngreso = DateTime.Parse(reader.GetString(7)),
                    Observaciones = reader.IsDBNull(8) ? string.Empty : reader.GetString(8)
                });
            }
            
            return productos;
        }

        public Producto GetById(int id)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            
            var command = new SqliteCommand("SELECT * FROM Productos WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id);
            
            using var reader = command.ExecuteReader();
            
            if (reader.Read())
            {
                return new Producto
                {
                    Id = reader.GetInt32(0),
                    CodigoInterno = reader.GetString(1),
                    Nombre = reader.GetString(2),
                    Categoria = reader.GetString(3),
                    CantidadDisponible = reader.GetDecimal(4),
                    UnidadMedida = reader.GetString(5),
                    PrecioUnitario = reader.GetDecimal(6),
                    FechaIngreso = DateTime.Parse(reader.GetString(7)),
                    Observaciones = reader.IsDBNull(8) ? string.Empty : reader.GetString(8)
                };
            }
            
            return null;
        }

        public int Add(Producto producto)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            var command = new SqliteCommand(
                "INSERT INTO Productos (CodigoInterno, Nombre, Categoria, CantidadDisponible, " +
                "UnidadMedida, PrecioUnitario, FechaIngreso, Observaciones) " +
                "VALUES (@codigo, @nombre, @categoria, @cantidad, @unidad, @precio, @fecha, @observaciones); " +
                "SELECT last_insert_rowid();",
                connection);

            command.Parameters.AddWithValue("@codigo", producto.CodigoInterno);
            command.Parameters.AddWithValue("@nombre", producto.Nombre);
            command.Parameters.AddWithValue("@categoria", producto.Categoria);
            command.Parameters.AddWithValue("@cantidad", producto.CantidadDisponible);
            command.Parameters.AddWithValue("@unidad", producto.UnidadMedida);
            command.Parameters.AddWithValue("@precio", producto.PrecioUnitario);
            command.Parameters.AddWithValue("@fecha", producto.FechaIngreso.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@observaciones", producto.Observaciones);

            // Ejecutar el comando y obtener el ID insertado
            var result = command.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        public bool Update(Producto producto)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            
            var command = new SqliteCommand(
                "UPDATE Productos SET CodigoInterno = @codigo, Nombre = @nombre, " +
                "Categoria = @categoria, CantidadDisponible = @cantidad, " +
                "UnidadMedida = @unidad, PrecioUnitario = @precio, " +
                "FechaIngreso = @fecha, Observaciones = @observaciones " +
                "WHERE Id = @id", connection);
            
            command.Parameters.AddWithValue("@codigo", producto.CodigoInterno);
            command.Parameters.AddWithValue("@nombre", producto.Nombre);
            command.Parameters.AddWithValue("@categoria", producto.Categoria);
            command.Parameters.AddWithValue("@cantidad", producto.CantidadDisponible);
            command.Parameters.AddWithValue("@unidad", producto.UnidadMedida);
            command.Parameters.AddWithValue("@precio", producto.PrecioUnitario);
            command.Parameters.AddWithValue("@fecha", producto.FechaIngreso.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@observaciones", producto.Observaciones);
            command.Parameters.AddWithValue("@id", producto.Id);
            
            return command.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            
            var command = new SqliteCommand("DELETE FROM Productos WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id);
            
            return command.ExecuteNonQuery() > 0;
        }

        public bool UpdateCantidad(int productoId, decimal nuevaCantidad)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            
            var command = new SqliteCommand(
                "UPDATE Productos SET CantidadDisponible = @cantidad WHERE Id = @id", 
                connection);
            
            command.Parameters.AddWithValue("@cantidad", nuevaCantidad);
            command.Parameters.AddWithValue("@id", productoId);
            
            return command.ExecuteNonQuery() > 0;
        }
    }
}