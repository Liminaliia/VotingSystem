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
                        Vote(manager);
                        break;
                    case "3":
                        ShowResults(manager);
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
            Console.WriteLine("\nСписок кандидатов");
            var candidates = manager.GetCandidates();
            foreach (var candidate in candidates)
            {
                Console.WriteLine(candidate);
            }
        }
        static void Vote(VotingManager manager)
        {
            Console.WriteLine("\nГолосование");
            var candidates = manager.GetCandidates();

            Console.WriteLine("Выберите номер кандидата:");
            foreach (var candidate in candidates)
            {
                Console.WriteLine($"  {candidate.Id}. {candidate.Name}");
            }

            Console.Write("Ваш выбор: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int candidateId))
            {
                bool success = manager.Vote(candidateId);
                if (success)
                {
                    var candidate = candidates.Find(c => c.Id == candidateId);
                    Console.WriteLine($"Голос засчитан за кандидата: {candidate!.Name}");
                }
                else
                {
                    Console.WriteLine("Кандидат с таким номером не найден.");
                }
            }
            else
            {
                Console.WriteLine("Неверный ввод. Введите число.");
            }
        }
        static void ShowResults(VotingManager manager)
        {
            Console.WriteLine("\nРезультаты голосования");
            var results = manager.GetResults();

            int totalVotes = 0;
            foreach (var candidate in results)
            {
                totalVotes += candidate.Votes;
            }

            foreach (var candidate in results)
            {
                double percent = totalVotes > 0
                    ? (double)candidate.Votes / totalVotes * 100
                    : 0;
                Console.WriteLine($"{candidate.Name}: {candidate.Votes} голосов ({percent:F1}%)");
            }

            Console.WriteLine($"\nВсего голосов: {totalVotes}");
        }
    }
}