using System;
using System.Collections.Generic;

namespace PhoneBook
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string>();
            List<string> phones = new List<string>();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ЗАПИСНАЯ КНИЖКА ===");
                Console.WriteLine("1. Добавить контакт");
                Console.WriteLine("2. Показать все контакты");
                Console.WriteLine("3. Найти контакт по имени");
                Console.WriteLine("4. Удалить контакт");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddContact(names, phones);
                        break;
                    case "2":
                        break;
                    case "3":
                        break;
                    case "4":
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный ввод. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
                static void AddContact(List<string> names, List<string> phones)
        {
            Console.Clear();
            Console.Write("Введите имя: ");
            string name = Console.ReadLine()?.Trim();
            
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Имя не может быть пустым.");
                Console.ReadKey();
                return;
            }

            Console.Write("Введите телефон: ");
            string phone = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(phone))
            {
                Console.WriteLine("Телефон не может быть пустым.");
                Console.ReadKey();
                return;
            }

            names.Add(name);
            phones.Add(phone);
            Console.WriteLine($"Контакт '{name}' успешно добавлен.");
            Console.ReadKey();
        }
            }
        }
    }
}