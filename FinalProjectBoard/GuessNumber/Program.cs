namespace GuessNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();
            int number = rand.Next(1, 101);
            int guess = 0;
            int attempts = 0;

            Console.WriteLine("Guess the number (1-100):");

            while (guess != number)
            {
                Console.Write("Enter your guess: ");
                guess = int.Parse(Console.ReadLine());
                attempts++;

                if (guess < number)
                {
                    Console.WriteLine("Too low!");
                }
                else if (guess > number)
                {
                    Console.WriteLine("Too high!");
                }
            }

            Console.WriteLine($"Correct! You guessed it in {attempts} attempts.");
        }
    }
}
