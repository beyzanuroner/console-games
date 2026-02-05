using System;

namespace ConsoleGames.Games
{
    public class NumberGuessGame
    {
        public static void Play()
        {
            Console.Clear();
            Console.WriteLine("=== Number Guessing Game ===");
            Console.WriteLine("1 ile 100 arasında bir sayı tuttum.");

            var random = new Random();
            int secretNumber = random.Next(1, 101);
            int attempts = 0;
            bool guessed = false;

            while (!guessed)
            {
                Console.Write("Tahminin: ");
                string input = Console.ReadLine();
                attempts++;

                if (!int.TryParse(input, out int guess))
                {
                    Console.WriteLine("Geçerli bir sayı gir.");
                    continue;
                }

                if (guess < secretNumber)
                {
                    Console.WriteLine("Daha büyük!");
                }
                else if (guess > secretNumber)
                {
                    Console.WriteLine("Daha küçük!");
                }
                else
                {
                    guessed = true;
                    Console.WriteLine($"Tebrikler! {attempts} denemede bildin.");
                }
            }

            Console.WriteLine("\nMenüye dönmek için bir tuşa bas...");
            Console.ReadKey();
        }
    }
}
