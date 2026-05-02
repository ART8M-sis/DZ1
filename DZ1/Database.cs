using System;
using System.Collections.Generic;
using System.Text;

namespace DZ1
{
    public class Database
    {
        private List<User> _users = new();

        public void ImportFromFile(string filePath)
        {
            _users = File.ReadAllLines(filePath)
                .Where(line => line.Contains(" - "))
                .Select(line => line.Split(new[] { " - " }, StringSplitOptions.None))
                .Where(parts => parts.Length == 2)
                .Select(parts => new User
                {
                    FullName = parts[0].Trim(),
                    Username = parts[1].Trim()
                })
                .ToList();
        }

        public void FillTestData()
        {
            _users = new List<User>
            {
                new() { FullName = "Іваненко Іван", Username = "ivanenko" },
                new() { FullName = "Петренко Петро", Username = "petrenko" },
                new() { FullName = "Сидоренко Сидір", Username = "sidorenko" },
                new() { FullName = "Коваленко Олена", Username = "kovalenko_o" },
                new() { FullName = "Мельник Андрій", Username = "melnyk_a" },
                new() { FullName = "Шевченко Тарас", Username = "shevchenko" },
                new() { FullName = "Франко Іван", Username = "franko" },
                new() { FullName = "Українка Леся", Username = "ukrainka" },
                new() { FullName = "Костенко Ліна", Username = "kostenko_l" },
                new() { FullName = "Стус Василь", Username = "stus" }
            };
        }

        public List<User> GetAllUsers()
        {
            return _users;
        }
    }
}