using System;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudConsoleApp
{
	/// <summary>
	/// Репозиторий для работы с пользователями через ADO.NET
	/// Выполняет CRUD-операции с использованием прямых SQL-запросов
	/// </summary>
	public class AdoNetUserRepository
    {
		private readonly string _connectionString;

		public AdoNetUserRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public void Create(string name, int age)
		{
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			string sql = "INSERT INTO Users (Name, Age) VALUES (@name, @age)";
			using var cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@name", name);
			cmd.Parameters.AddWithValue("@age", age);
			cmd.ExecuteNonQuery();
			Console.WriteLine("Пользователь добавлен.");
		}

		public void ReadAll()
		{
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			string sql = "SELECT Id, Name, Age FROM Users";
			using var cmd = new SqlCommand(sql, conn);
			using var reader = cmd.ExecuteReader();
			while (reader.Read())
			{
				Console.WriteLine($"Id: {reader["Id"]}, Name: {reader["Name"]}, Age: {reader["Age"]}");
			}
		}

		public void Update(int id, string newName, int newAge)
		{
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			string sql = "UPDATE Users SET Name = @name, Age = @age WHERE Id = @id";
			using var cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@name", newName);
			cmd.Parameters.AddWithValue("@age", newAge);
			cmd.Parameters.AddWithValue("@id", id);
			int rows = cmd.ExecuteNonQuery();
			Console.WriteLine(rows > 0 ? "Пользователь обновлен." : "Пользователь не найден.");
		}

		public void Delete(int id)
		{
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			string sql = "DELETE FROM Users WHERE Id = @id";
			using var cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@id", id);
			int rows = cmd.ExecuteNonQuery();
			Console.WriteLine(rows > 0 ? "Пользователь удален." : "Потльзователь не найден.");
		}
	}
}
