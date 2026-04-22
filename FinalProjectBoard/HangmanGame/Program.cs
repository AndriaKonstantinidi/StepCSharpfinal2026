namespace HangmanGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] words = { "apple", "house", "computer", "school", "planet", "water", "trees", "orange" };

            Random rand = new Random();
            string secretWord = words[rand.Next(words.Length)];

            char[] guessedWord = new string('_', secretWord.Length).ToCharArray();

            int wrongGuesses = 0;
            int maxWrongGuesses = 6;

            List<char> usedLetters = new List<char>();

            while (wrongGuesses < maxWrongGuesses && new string(guessedWord).Contains("_"))
            {
                Console.Clear();

                Console.WriteLine("Hangman Game");
                Console.WriteLine("Word: " + string.Join(" ", guessedWord));
                Console.WriteLine($"Wrong guesses left: {maxWrongGuesses - wrongGuesses}");

                Console.Write("Guess a letter: ");
                char guess = Char.ToLower(Console.ReadKey().KeyChar);
                Console.WriteLine();

                if (usedLetters.Contains(guess))
                {
                    Console.WriteLine("You already guessed that!");
                    Console.ReadKey();
                    continue;
                }

                usedLetters.Add(guess);

                bool found = false;

                for (int i = 0; i < secretWord.Length; i++)
                {
                    if (secretWord[i] == guess)
                    {
                        guessedWord[i] = guess;
                        found = true;
                    }
                }

                if (!found)
                {
                    wrongGuesses++;
                }
            }

            Console.Clear();

            if (!new string(guessedWord).Contains("_"))
            {
                Console.WriteLine("You won!");
            }
            else
            {
                Console.WriteLine("You lost!");
            }

            Console.WriteLine("The word was: " + secretWord);
        }
    }
}
