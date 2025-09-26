using InventarioMunicipal.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace InventarioMunicipal.Data
{
    public class MovimientoRepository
    {
        public List<Movimiento> GetAll()
        {
            var movimientos = new List<Movimiento>();
            
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            
            var command = new SqliteCommand(
                "SELECT m.*, p.Nombre as ProductoNombre " +
                "FROM Movimientos m " +
                "LEFT JOIN Productos p ON m.ProductoId = p.Id " +
                "ORDER BY m.FechaMovimiento DESC", connection);
            
            using var reader = command.ExecuteReader();
            
            while (reader.Read())
            {
                movimientos.Add(new Movimiento
                {
                    Id = reader.GetInt32(0),
                    ProductoId = reader.GetInt32(1),
                    TipoMovimiento = reader.GetString(2),
                    Cantidad = reader.GetDecimal(3),
                    FechaMovimiento = DateTime.Parse(reader.GetString(4)),
                    Observaciones = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                    DepartamentoId = reader.IsDBNull(6) ? null : reader.GetInt32(6),
                    ProductoNombre = reader.GetString(7)
                });
            }
            
            return movimientos;
        }

        public List<Movimiento> GetByProducto(int productoId)
        {
            var movimientos = new List<Movimiento>();
            
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            
            var command = new SqliteCommand(
                "SELECT m.*, p.Nombre as ProductoNombre " +
                "FROM Movimientos m " +
                "LEFT JOIN Productos p ON m.ProductoId = p.Id " +
                "WHERE m.ProductoId = @productoId " +
                "ORDER BY m.FechaMovimiento DESC", connection);
            
            command.Parameters.AddWithValue("@productoId", productoId);
            
            using var reader = command.ExecuteReader();
            
            while (reader.Read())
            {
                movimientos.Add(new Movimiento
                {
                    Id = reader.GetInt32(0),
                    ProductoId = reader.GetInt32(1),
                    TipoMovimiento = reader.GetString(2),
                    Cantidad = reader.GetDecimal(3),
                    FechaMovimiento = DateTime.Parse(reader.GetString(4)),
                    Observaciones = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                    DepartamentoId = reader.IsDBNull(6) ? null : reader.GetInt32(6),
                    ProductoNombre = reader.GetString(7)
                });
            }
            
            return movimientos;
        }

        public int RegistrarMovimiento(int productoId, string tipoMovimiento, decimal cantidad,
            string? observaciones = null, int? departamentoId = null)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            var insertCommand = new SqliteCommand(
                "INSERT INTO Movimientos (ProductoId, TipoMovimiento, Cantidad, FechaMovimiento, Observaciones, DepartamentoId) " +
                "VALUES (@productoId, @tipoMovimiento, @cantidad, @fechaMovimiento, @observaciones, @departamentoId);",
                connection);

            insertCommand.Parameters.AddWithValue("@productoId", productoId);
            insertCommand.Parameters.AddWithValue("@tipoMovimiento", tipoMovimiento);
            insertCommand.Parameters.AddWithValue("@cantidad", cantidad);
            insertCommand.Parameters.AddWithValue("@fechaMovimiento", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            insertCommand.Parameters.AddWithValue("@observaciones", observaciones ?? string.Empty);
            insertCommand.Parameters.AddWithValue("@departamentoId", departamentoId.HasValue ? departamentoId.Value : (object)DBNull.Value);

            insertCommand.ExecuteNonQuery();

            var lastIdCommand = new SqliteCommand("SELECT last_insert_rowid();", connection);
            var result = lastIdCommand.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        public List<Movimiento> GetByDateRange(DateTime fechaInicio, DateTime fechaFin)
        {
            var movimientos = new List<Movimiento>();
            
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            
            var command = new SqliteCommand(
                "SELECT m.*, p.Nombre as ProductoNombre " +
                "FROM Movimientos m " +
                "LEFT JOIN Productos p ON m.ProductoId = p.Id " +
                "WHERE DATE(m.FechaMovimiento) BETWEEN @fechaInicio AND @fechaFin " +
                "ORDER BY m.FechaMovimiento DESC", connection);
            
            command.Parameters.AddWithValue("@fechaInicio", fechaInicio.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@fechaFin", fechaFin.ToString("yyyy-MM-dd"));
            
            using var reader = command.ExecuteReader();
            
            while (reader.Read())
            {
                movimientos.Add(new Movimiento
                {
                    Id = reader.GetInt32(0),
                    ProductoId = reader.GetInt32(1),
                    TipoMovimiento = reader.GetString(2),
                    Cantidad = reader.GetDecimal(3),
                    FechaMovimiento = DateTime.Parse(reader.GetString(4)),
                    Observaciones = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                    DepartamentoId = reader.IsDBNull(6) ? null : reader.GetInt32(6),
                    ProductoNombre = reader.GetString(7)
                });
            }
            
            return movimientos;
        }
    }
}