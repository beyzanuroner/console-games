using System;

namespace ConsoleGames.Games
{
    public class RockPaperScissors
    {
        public static void Play()
        {
            Console.Clear();
            Console.WriteLine("=== Rock Paper Scissors ===");
            Console.WriteLine("1 - Rock");
            Console.WriteLine("2 - Paper");
            Console.WriteLine("3 - Scissors");
            Console.WriteLine();

            Console.Write("Seçimin: ");
            if (!int.TryParse(Console.ReadLine(), out int input) ||
                input < 1 || input > 3)
            {
                Console.WriteLine("Geçersiz seçim.");
                Console.ReadKey();
                return;
            }

            var playerChoice = (RpsChoice)input;

            var random = new Random();
            var computerChoice = (RpsChoice)random.Next(1, 4);

            Console.WriteLine($"Sen: {playerChoice}");
            Console.WriteLine($"Bilgisayar: {computerChoice}");

            string result = GetResult(playerChoice, computerChoice);
            Console.WriteLine(result);

            Console.WriteLine("\nMenüye dönmek için bir tuşa bas...");
            Console.ReadKey();
        }

        static string GetResult(RpsChoice player, RpsChoice computer)
        {
            if (player == computer)
                return "Berabere!";

            if ((player == RpsChoice.Rock && computer == RpsChoice.Scissors) ||
                (player == RpsChoice.Paper && computer == RpsChoice.Rock) ||
                (player == RpsChoice.Scissors && computer == RpsChoice.Paper))
            {
                return "Kazandın!";
            }

            return "Kaybettin!";
        }
    }
}
