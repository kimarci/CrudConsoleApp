using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudConsoleApp
{
	/// <summary>
	/// Модель пользователя, представляющая запись в таблице Users
	/// </summary>
	public class User
    {
		[Key]
		public int Id { get; set; }
		[Required]
		[MaxLength(100)]
		public string Name { get; set; }
		public int Age { get; set; }
	}
}
