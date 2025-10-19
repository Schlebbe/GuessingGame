using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessingGame
{
    public class WordGame
    {
        private List<string> wordList = new List<string>
        {
            "äpple", "banan", "katt", "hund", "programmering", "elefant", "robot", "skola"
        };

        private string correctWord;
        private string shuffledWord;
        private int maxAttempts = 3;

        // AI-inspired method to shuffle letters in a word
        public string ShuffleWord(string word)
        {
            // Shuffle inspired by ChatGPT suggestion
            return new string(word.ToCharArray().OrderBy(c => Guid.NewGuid()).ToArray());
        }

        public void Start()
        {
            Random random = new Random();
            correctWord = wordList[random.Next(wordList.Count)];
            shuffledWord = ShuffleWord(correctWord); // Added a shuffled word as a hint

            Console.WriteLine("Gissa ordet!");
            Console.WriteLine($"Här är de blandade bokstäverna: {shuffledWord}"); //Display the hinted shuffled word

            int attemptsLeft = maxAttempts;

            while (attemptsLeft > 0)
            {
                Console.Write("Din gissning: ");
                string guess = Console.ReadLine();

                if (guess.ToLower() == correctWord.ToLower())
                {
                    Console.WriteLine("Rätt! Du klarade det!");
                    return;
                }
                else
                {
                    attemptsLeft--;
                    Console.WriteLine($"Fel! Du har {attemptsLeft} försök kvar.");
                }
            }

            Console.WriteLine($"Tyvärr! Rätt svar var: {correctWord}");
        }
    }
}
