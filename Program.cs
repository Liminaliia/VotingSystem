using System;
using VotingSystem.Core;
using VotingSystem.Models;

namespace VotingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            var manager = new VotingManager();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\nСистема голосования");
                Console.WriteLine("1. Просмотр кандидатов");
                Console.WriteLine("2. Голосование");
                Console.WriteLine("3. Подсчёт результатов");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        ViewCandidates(manager);
                        break;
                    case "2":
                        Console.WriteLine("Функция ещё не реализована");
                        break;
                    case "3":
                        Console.WriteLine("Функция ещё не реализована");
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный пункт меню. Попробуйте снова.");
                        break;
                }
            }
        }

        static void ViewCandidates(VotingManager manager)
        {
            Console.WriteLine("\n--- Список кандидатов ---");
            var candidates = manager.GetCandidates();
            foreach (var candidate in candidates)
            {
                Console.WriteLine(candidate);
            }
        }
    }
}