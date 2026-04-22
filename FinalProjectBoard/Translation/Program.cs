namespace Translation
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Dictionary<string, string> engToGeo = new Dictionary<string, string>();

            string[] lines = File.ReadAllLines("Dictionary.txt");

            foreach (string line in lines)
            {
                string[] parts = line.Split('=');

                if (parts.Length == 2)
                {
                    engToGeo[parts[0].ToLower()] = parts[1].ToLower();
                }
            }

            Console.WriteLine("Choose translation direction:");
            Console.WriteLine("1 - English to Georgian");
            Console.WriteLine("2 - Georgian to English");
            Console.Write("Enter choice: ");
            string choice = Console.ReadLine();

            Console.Write("Enter word: ");
            string word = Console.ReadLine().ToLower();

            if (choice == "1")
            {
                if (engToGeo.ContainsKey(word))
                {
                    Console.WriteLine("Translation: " + engToGeo[word]);
                }
                else
                {
                    Console.WriteLine("Word not found.");
                }
            }
            else if (choice == "2")
            {
                bool found = false;

                foreach (var pair in engToGeo)
                {
                    if (pair.Value == word)
                    {
                        Console.WriteLine("Translation: " + pair.Key);
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("Word not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }
    }
}
