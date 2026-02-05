using System;
using System.Collections.Generic;


namespace ConsoleGames.Games
{
    public class QuizGame
    {
        public static void Play()
        {
            Console.Clear();
            Console.WriteLine("=== Quiz Game ===");
            
            //soru-cevap sözlüğü
            var questions = new Dictionary<string, string>
            {
                { "C# hangi programlama paradigmasını destekler?", "oop" },
                { "C# dilini geliştiren şirket hangisidir?", "microsoft" },
                { ".NET hangi tür bir platformdur?", "framework" },
                { "C#'ta sınıf tanımlamak için hangi anahtar kelime kullanılır?", "class" },
                { "Console uygulamalarında ekrana yazdırma metodu nedir?", "writeline" }
            };

            int score = 0;
            int totalQuestions = questions.Count;

            foreach (var item in questions)
            {
                Console.WriteLine(item.Key);
                Console.Write("Cevabınız: ");
                string answer = Console.ReadLine()?.Trim().ToLower();

                if (answer == item.Value)
                {
                    Console.WriteLine("Doğru!");
                    score++;
                }
                else
                {
                    Console.WriteLine($"Yanlış! Doğru cevap: {item.Value}");
                }
            }
             Console.WriteLine("=== Quiz Bitti ===");
            Console.WriteLine($"Skorun: {score} / {totalQuestions}");

            Console.WriteLine("\nMenüye dönmek için bir tuşa bas...");
            Console.ReadKey();
        }
    }
}