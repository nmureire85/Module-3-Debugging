    namespace HangMan;

    class Program
    {
        static void Main(string[] args)
        {

            int guessesLeft = 10;
            
            List<string> words = new List<string>();
            words.Add("topboy");
            words.Add("zebra");
            words.Add("hangman");
            words.Add("lion");

            Random random = new Random();
            string randomWord = words[random.Next(words.Count)];
            char[] unknownWord = new char[randomWord.Length];
            for (int i = 0; i < unknownWord.Length; i++)
            {
                unknownWord[i] = '_';
               
            }
            
            while (guessesLeft > 0)
            {
                Console.Clear();

                Console.WriteLine("HANGMAN");
                Console.WriteLine();

                foreach (char c in unknownWord)
                {
                    Console.Write(c + " ");
                }

                Console.WriteLine();
                Console.WriteLine($"Guesses left: {guessesLeft}");
                Console.WriteLine("Enter a letter: ");

                char letter = Console.ReadKey().KeyChar;
                Console.WriteLine();
                for (int i = 0; i < randomWord.Length; i++)
                {
                    if (randomWord[i] == letter)
                    {
                        unknownWord[i] = letter;
                    }
                }
                
                // Check if the player has guessed the whole word
                if (!unknownWord.Contains('_'))
                {
                    Console.Clear();
                    Console.WriteLine("You win!");
                    break;
                }
                guessesLeft--;
            }
            
            if (unknownWord.Contains('_'))
            {
                Console.WriteLine($"Game Over! The word was {randomWord}");
            }
           
        }
    }