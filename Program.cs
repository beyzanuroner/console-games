using System;
using ConsoleGames.Games;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            ShowMenu();

            Console.Write("Seçimin: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    NumberGuessGame.Play();
                    break;

                case "2":
                    Console.WriteLine("Rock Paper Scissors yakında...");
                    Console.ReadKey();
                    break;

                case "3":
                    Console.WriteLine("Quiz Game yakında...");
                    Console.ReadKey();
                    break;

                case "4":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Geçersiz seçim.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("=== CONSOLE GAMES ===");
        Console.WriteLine("1 - Number Guessing Game");
        Console.WriteLine("2 - Rock Paper Scissors");
        Console.WriteLine("3 - Quiz Game");
        Console.WriteLine("4 - Çıkış");
        Console.WriteLine();
    }
}
