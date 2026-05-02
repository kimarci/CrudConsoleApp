using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudConsoleApp
{
	/// <summary>
	/// Репозиторий для работы с пользователями через Entity Framework
	/// Выполняет CRUD-операции с использованием ORM
	/// </summary>
	public class EfUserRepository
	{
		private readonly AppDbContext _context;

		public EfUserRepository(AppDbContext context)
		{
			_context = context;
		}
		public void Create(string name, int age)
		{
			_context.Users.Add(new User { Name = name, Age = age });
			_context.SaveChanges();
			Console.WriteLine("User added via EF.");
		}
		public void ReadAll()
		{
			foreach (var u in _context.Users.ToList())
			{
				Console.WriteLine($"Id: {u.Id}, Name: {u.Name}, Age: {u.Age}");
			}
		}
		public void Update(int id, string newName, int newAge)
		{
			var user = _context.Users.Find(id);
			if (user != null)
			{
				user.Name = newName;
				user.Age = newAge;
				_context.SaveChanges();
				Console.WriteLine("User updated via EF.");
			}
			else
			{
				Console.WriteLine("User not found.");
			}
		}
		public void Delete(int id)
		{
			var user = _context.Users.Find(id);
			if (user != null)
			{
				_context.Users.Remove(user);
				_context.SaveChanges();
				Console.WriteLine("User deleted via EF.");
			}
			else
			{
				Console.WriteLine("User not found.");
			}
		}
	}
}