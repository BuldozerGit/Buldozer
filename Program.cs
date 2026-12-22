using System;

using System.Collections.Generic;



namespace NotesApp

{

	internal class Program

	{

		static List<string> notes = new List<string>();



		static void Main(string[] args)

		{

			while (true)

			{

				Console.WriteLine("\n=== ЗАМЕТКИ ===");

				Console.WriteLine("1. Добавить заметку");

				Console.WriteLine("3. Удалить заметку");

				Console.WriteLine("0. Выход");

				Console.Write("Выберите действие: ");



				string? choice = Console.ReadLine();

		static void AddNote()

		{

			Console.Write("Введите текст заметки: ");

			string? text = Console.ReadLine();

			if (!string.IsNullOrWhiteSpace(text))

				{

				notes.Add(text);

				Console.WriteLine("Заметка добавлена.");

				}

			else

				{

				Console.WriteLine("Пустую заметку добавить нельзя.");

				}

		}

				static void DeleteNote()

				{

					ViewNotes();

					if (notes.Count == 0) return;



					Console.Write("Введите номер заметки для удаления: ");

					if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= notes.Count)

					{

						notes.RemoveAt(index - 1);

						Console.WriteLine("Заметка удалена.");

					}

					else

					{

						Console.WriteLine("Неверный номер.");

					}

				}



				switch (choice)

				{
					case "1":

						AddNote();

						break;


					case "3":

						DeleteNote();

						break;


					case "0":

						return;

					default:

						Console.WriteLine("Неизвестная команда.");

						break;

				}

			}

		}

	}

}