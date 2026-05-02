using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using CrudConsoleApp;

namespace CrudConsoleApp;
/// <summary>
/// Главный класс программы - консольная утилита для CRUD-операций с БД
/// Поддерживает два режима работы: ADO.NET и Entity Framework
/// </summary>
class Program
{
	/// <summary>
	/// Точка входа в программу
	/// </summary>
	/// <param name="args">Аргументы командной строки</param>
	static void Main(string[] args)
	{
		try
		{
			var config = new ConfigurationBuilder()
				.SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
				.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
				.Build();

			string connectionString = config.GetConnectionString("DefaultConnection");
			Console.WriteLine("Выберите режим: 1 - ADO.NET, 2 - Entity Framework");
			string mode = Console.ReadLine();
			if (mode == "1")
			{
				Console.WriteLine("Запущен режим ADO.NET");
				var adoRepo = new AdoNetUserRepository(connectionString);
				RunMenu(adoRepo.Create, adoRepo.ReadAll, adoRepo.Update, adoRepo.Delete);
			}
			else if (mode == "2")
			{
				Console.WriteLine("Запущен режим Entity Framework");
				var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
				optionsBuilder.UseSqlServer(connectionString);

				using var efContext = new AppDbContext(optionsBuilder.Options);

				efContext.Database.EnsureCreated();

				var efRepo = new EfUserRepository(efContext);

				RunMenu(efRepo.Create, efRepo.ReadAll, efRepo.Update, efRepo.Delete);
			}
			else
			{
				Console.WriteLine("Неверный выбор. Введите 1 или 2.");
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine($"ОШИБКА: {ex.Message}");
			Console.WriteLine($"Подробности: {ex.StackTrace}");
		}

		Console.WriteLine("Нажмите любую клавишу для выхода...");
		Console.ReadKey();
	}
	/// <summary>
	/// Отображает интерактивное меню для выполнения CRUD-операций
	/// </summary>
	/// <param name="create">Делегат метода создания пользователя</param>
	/// <param name="readAll">Делегат метода чтения всех пользователей</param>
	/// <param name="update">Делегат метода обновления пользователя</param>
	/// <param name="delete">Делегат метода удаления пользователя</param>
	static void RunMenu(Action<string, int> create, Action readAll, Action<int, string, int> update, Action<int> delete)
	{
		while (true)
		{
			Console.WriteLine("\n--- МЕНЮ CRUD ---");
			Console.WriteLine("1. Создать пользователя");
			Console.WriteLine("2. Показать всех пользователей");
			Console.WriteLine("3. Обновить пользователя");
			Console.WriteLine("4. Удалить пользователя");
			Console.WriteLine("5. Выйти");
			Console.Write("Выберите действие: ");
			string choice = Console.ReadLine();

			try
			{
				switch (choice)
				{
					case "1":
						Console.Write("Имя: ");
						string name = Console.ReadLine();
						Console.Write("Возраст: ");
						int age = int.Parse(Console.ReadLine());
						create(name, age);
						break;
					case "2":
						readAll();
						break;
					case "3":
						Console.Write("ID пользователя: ");
						int idUpd = int.Parse(Console.ReadLine());
						Console.Write("Новое имя: ");
						string newName = Console.ReadLine();
						Console.Write("Новый возраст: ");
						int newAge = int.Parse(Console.ReadLine());
						update(idUpd, newName, newAge);
						break;
					case "4":
						Console.Write("ID пользователя: ");
						int idDel = int.Parse(Console.ReadLine());
						delete(idDel);
						break;
					case "5":
						return;
					default:
						Console.WriteLine("Неверный ввод");
						break;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Ошибка при выполнении операции: {ex.Message}");
			}
		}
	}
}


