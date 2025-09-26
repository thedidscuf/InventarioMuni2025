using InventarioMunicipal.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace InventarioMunicipal.Data
{
    public class InventarioDepartamentoRepository
    {
        public List<InventarioDepartamento> GetByDepartamento(int departamentoId)
        {
            var inventarios = new List<InventarioDepartamento>();
            
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            
            var command = new SqliteCommand(
                "SELECT id, ProductoId, DepartamentoId, CantidadAsignada, " +
                "(SELECT Nombre FROM Productos WHERE Id = ProductoId) as ProductoNombre, " +
                "(SELECT Nombre FROM Departamentos WHERE Id = DepartamentoId) as DepartamentoNombre " +
                "FROM InventarioDepartamento WHERE DepartamentoId = @departamentoId", connection);
            
            command.Parameters.AddWithValue("@departamentoId", departamentoId);
            
            using var reader = command.ExecuteReader();
            
            while (reader.Read())
            {
                inventarios.Add(new InventarioDepartamento
                {
                    Id = reader.GetInt32(0),
                    ProductoId = reader.GetInt32(1),
                    DepartamentoId = reader.GetInt32(2),
                    CantidadAsignada = reader.GetDecimal(3),
                    ProductoNombre = reader.GetString(4),
                    DepartamentoNombre = reader.GetString(5)
                });
            }
            
            return inventarios;
        }

        public List<InventarioDepartamento> GetAllWithDetails()
        {
            var inventarios = new List<InventarioDepartamento>();
            
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            
            var command = new SqliteCommand(
                "SELECT id, ProductoId, DepartamentoId, CantidadAsignada, " +
                "(SELECT Nombre FROM Productos WHERE Id = ProductoId) as ProductoNombre, " +
                "(SELECT Nombre FROM Departamentos WHERE Id = DepartamentoId) as DepartamentoNombre " +
                "FROM InventarioDepartamento", connection);
            
            using var reader = command.ExecuteReader();
            
            while (reader.Read())
            {
                inventarios.Add(new InventarioDepartamento
                {
                    Id = reader.GetInt32(0),
                    ProductoId = reader.GetInt32(1),
                    DepartamentoId = reader.GetInt32(2),
                    CantidadAsignada = reader.GetDecimal(3),
                    ProductoNombre = reader.GetString(4),
                    DepartamentoNombre = reader.GetString(5)
                });
            }
            
            return inventarios;
        }

        public bool AsignarProducto(int productoId, int departamentoId, decimal cantidad)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            
            using var transaction = connection.BeginTransaction();
            
            try
            {
                // Verificar si ya existe una asignación
                var selectCommand = new SqliteCommand(
                    "SELECT Id, CantidadAsignada FROM InventarioDepartamento " +
                    "WHERE ProductoId = @productoId AND DepartamentoId = @departamentoId", 
                    connection, transaction);
                
                selectCommand.Parameters.AddWithValue("@productoId", productoId);
                selectCommand.Parameters.AddWithValue("@departamentoId", departamentoId);
                
                using var reader = selectCommand.ExecuteReader();
                
                if (reader.Read())
                {
                    // Actualizar cantidad existente
                    var id = reader.GetInt32(0);
                    var cantidadActual = reader.GetDecimal(1);
                    
                    reader.Close();
                    
                    var updateCommand = new SqliteCommand(
                        "UPDATE InventarioDepartamento SET CantidadAsignada = @nuevaCantidad WHERE Id = @id",
                        connection, transaction);
                    
                    updateCommand.Parameters.AddWithValue("@nuevaCantidad", cantidadActual + cantidad);
                    updateCommand.Parameters.AddWithValue("@id", id);
                    updateCommand.ExecuteNonQuery();
                }
                else
                {
                    reader.Close();
                    
                    // Insertar nueva asignación
                    var insertCommand = new SqliteCommand(
                        "INSERT INTO InventarioDepartamento (ProductoId, DepartamentoId, CantidadAsignada) " +
                        "VALUES (@productoId, @departamentoId, @cantidad)",
                        connection, transaction);
                    
                    insertCommand.Parameters.AddWithValue("@productoId", productoId);
                    insertCommand.Parameters.AddWithValue("@departamentoId", departamentoId);
                    insertCommand.Parameters.AddWithValue("@cantidad", cantidad);
                    insertCommand.ExecuteNonQuery();
                }
                
                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        public bool DescontarProducto(int productoId, int departamentoId, decimal cantidad)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();
            
            var command = new SqliteCommand(
                "UPDATE InventarioDepartamento SET CantidadAsignada = CantidadAsignada - @cantidad " +
                "WHERE ProductoId = @productoId AND DepartamentoId = @departamentoId " +
                "AND CantidadAsignada >= @cantidad", connection);
            
            command.Parameters.AddWithValue("@cantidad", cantidad);
            command.Parameters.AddWithValue("@productoId", productoId);
            command.Parameters.AddWithValue("@departamentoId", departamentoId);
            
            return command.ExecuteNonQuery() > 0;
        }
    }
}