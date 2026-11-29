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
                        ShowContacts(names, phones);
                        break;
                    case "3":
                        FindContact(names, phones);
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
                static void ShowContacts(List<string> names, List<string> phones)
                {
                    Console.Clear();
                    if (names.Count == 0)
                    {
                        Console.WriteLine("Записная книжка пуста.");
                    }
                    else
                    {
                        Console.WriteLine("Список контактов:");
                        for (int i = 0; i < names.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {names[i]} - {phones[i]}");
                        }
                    }
                    Console.WriteLine("\nНажмите любую клавишу для возврата...");
                    Console.ReadKey();
                }
                static void FindContact(List<string> names, List<string> phones)
                {
                    Console.Clear();
                    Console.Write("Введите имя для поиска: ");
                    string searchName = Console.ReadLine()?.Trim().ToLower();

                    if (string.IsNullOrEmpty(searchName))
                    {
                        return;
                    }

                    bool found = false;
                    Console.WriteLine("\nРезультаты поиска:");

                    for (int i = 0; i < names.Count; i++)
                    {
                        if (names[i].ToLower().Contains(searchName))
                        {
                            Console.WriteLine($"{names[i]} - {phones[i]}");
                            found = true;
                        }
                    }

                    if (!found)
                    {
                        Console.WriteLine("Контакты не найдены.");
                    }
                    Console.WriteLine("\nНажмите любую клавишу для возврата...");
                    Console.ReadKey();
                }
            }
        }
    }
}