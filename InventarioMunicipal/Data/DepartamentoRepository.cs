using InventarioMunicipal.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace InventarioMunicipal.Data
{
    public class DepartamentoRepository
    {
        public List<Departamento> GetAll()
        {
            var departamentos = new List<Departamento>();

            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            var command = new SqliteCommand("SELECT * FROM Departamentos", connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                departamentos.Add(new Departamento
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Encargado = reader.GetString(2),
                    Observaciones = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
                });
            }

            return departamentos;
        }

        public List<Departamento> Search(string searchTerm)
        {
            var departamentos = new List<Departamento>();

            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            var command = new SqliteCommand(
                "SELECT * FROM Departamentos WHERE " +
                "LOWER(Nombre) LIKE @search OR " +
                "LOWER(Encargado) LIKE @search", connection);

            command.Parameters.AddWithValue("@search", $"%{searchTerm.ToLower()}%");

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                departamentos.Add(new Departamento
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Encargado = reader.GetString(2),
                    Observaciones = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
                });
            }

            return departamentos;
        }

        public Departamento GetById(int id)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            var command = new SqliteCommand("SELECT * FROM Departamentos WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Departamento
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Encargado = reader.GetString(2),
                    Observaciones = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
                };
            }

            return null;
        }

        public int Add(Departamento departamento)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            var command = new SqliteCommand(
                "INSERT INTO Departamentos (Nombre, Encargado, Observaciones) " +
                "VALUES (@nombre, @encargado, @observaciones); " +
                "SELECT last_insert_rowid();",
                connection);

            command.Parameters.AddWithValue("@nombre", departamento.Nombre);
            command.Parameters.AddWithValue("@encargado", departamento.Encargado);
            command.Parameters.AddWithValue("@observaciones", departamento.Observaciones);
                    
            // Devuelve el ID recién insertado
            return Convert.ToInt32(command.ExecuteScalar());
        }
            
        public bool Update(Departamento departamento)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            var command = new SqliteCommand(
                "UPDATE Departamentos SET Nombre = @nombre, " +
                "Encargado = @encargado, Observaciones = @observaciones " +
                "WHERE Id = @id", connection);

            command.Parameters.AddWithValue("@nombre", departamento.Nombre);
            command.Parameters.AddWithValue("@encargado", departamento.Encargado);
            command.Parameters.AddWithValue("@observaciones", departamento.Observaciones);
            command.Parameters.AddWithValue("@id", departamento.Id);

            return command.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            var command = new SqliteCommand("DELETE FROM Departamentos WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id);

            return command.ExecuteNonQuery() > 0;
        }
    }
}