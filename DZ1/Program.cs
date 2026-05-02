using System.Diagnostics;

namespace DZ1
{
    class Program
    {
        static void Main()
        {

            Console.WriteLine("Пошук користувачив");

            var db = new Database();

            Console.WriteLine("1 - Завантажити з файла");
            Console.WriteLine("2 - Тестові данні");
            Console.Write("Виберіть: ");

            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Шлях до файла: ");
                string? filePath = Console.ReadLine();

                if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                {
                    db.ImportFromFile(filePath);
                    Console.WriteLine("Данні завантажені з файла");
                }
                else
                {
                    Console.WriteLine("Файл не знайдений");
                    Console.WriteLine(filePath);
                }
            }
            else
            {
                db.FillTestData();
                Console.WriteLine("Завантажені тестові данні");
            }

            var users = db.GetAllUsers();
            Console.WriteLine($"\nВсього користувачів: {users.Count}");

            while (true)
            {
                Console.Write("\nВведіте ключове слово (або 'exit'): ");
                string? keyword = Console.ReadLine();

                if (string.IsNullOrEmpty(keyword) || keyword.ToLower() == "exit")
                    break;

                var sw1 = Stopwatch.StartNew();
                var linqResults = users
                    .Where(u => u.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                                u.Username.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                sw1.Stop();

                var sw2 = Stopwatch.StartNew();
                var plinqResults = users
                    .AsParallel()
                    .Where(u => u.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                                u.Username.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                sw2.Stop();

                Console.WriteLine($"\nРезультати пошуку '{keyword}':");
                Console.WriteLine($"LINQ:  {linqResults.Count} записів, {sw1.ElapsedMilliseconds} мс");
                Console.WriteLine($"PLINQ: {plinqResults.Count} записів, {sw2.ElapsedMilliseconds} мс");

                double speedup = sw2.ElapsedMilliseconds > 0
                    ? (double)sw1.ElapsedMilliseconds / sw2.ElapsedMilliseconds
                    : 0;

                if (speedup > 1)
                    Console.WriteLine($"PLINQ швдше в {speedup:F1} раз(а)");
                else if (speedup > 0)
                    Console.WriteLine("LINQ швидше або одинаково");

                foreach (var user in linqResults)
                    Console.WriteLine($"  • {user.FullName} - {user.Username}");
            }

            Console.WriteLine("\nПрограмма завершена");
        }
    }
}