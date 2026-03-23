﻿using System.Collections.Generic;

namespace Todo_console_app
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> tasks = new List<string>();

            Console.WriteLine("Выйти из программы — 0");
            Console.WriteLine("Добавить слово в список — 1");
            Console.WriteLine("Удалить слово из списка — 2");
            Console.WriteLine("Показать список — 3");
            Console.WriteLine("Сохранить список в файл — 4");
            
            Start_programm(tasks);

            while (true)    
            {
                string? option = Console.ReadLine();

                switch (option)
                {
                    case "0":
                        return;
                    case "1":
                        Add_tasks(tasks);
                        break;
                    case "2":
                        Remove_tasks(tasks);
                        break;
                    case "3":
                        View_tasks(tasks);
                        break;
                    case "4":
                        Save_programm(tasks);
                        break;
                    default:
                        Console.WriteLine("Введите 0, 1, 2 или 3");
                        break;
                }
            }
        }

        static void Add_tasks(List<string> tasks)
        {
            Console.WriteLine("Напишите слово которое хотите добавить");
            string tasks_add_item = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(tasks_add_item))
            {
                Console.WriteLine("Пустое значение не добавлено");
                return;
            }

            tasks.Add(tasks_add_item);
            Console.WriteLine("Слово добавлено");
        }

        static void Remove_tasks(List<string> tasks)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("Список пуст, удалять нечего");
                return;
            }

            Console.WriteLine("Напишите номер слова которое хотели бы удалить из списка");
            string? tasks_remove_item = Console.ReadLine();

            if (int.TryParse(tasks_remove_item, out int index))
            {
                if (index < 1 || index > tasks.Count)
                {
                    Console.WriteLine("Вы ввели число за пределами возможных вариантов");
                }
                else
                {
                    tasks.RemoveAt(index - 1);
                    Console.WriteLine($"Слово под номером {index} удалено");
                }
            }
            else
            {
                Console.WriteLine("Введите число!");
            }
        }

        static void View_tasks(List<string> tasks)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("Нет задач в списке");
                return;
            }

            for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tasks[i]}");
            }
        }

        static void Start_programm(List<string> tasks)
        {
            //string read_all_lines = File.ReadAllText("File_with_tasks.txt");
            //Console.WriteLine(read_all_lines);
            string[] read_all_lines = File.ReadAllLines("File_with_tasks.txt");
            for (int i = 0; i < read_all_lines.Length; i++)
            {
                tasks.Add(read_all_lines[i]);
            }
        }

        static void Save_programm(List<string> tasks)
        {
            File.WriteAllLines("File_with_tasks.txt", tasks);
        }
    }
}