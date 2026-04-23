using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManagingproj
{
    internal class BookManaging
    {
        List<BookInfo> books = new List<BookInfo>();

        public void LoadBooks()
        {
            if (File.Exists("books.txt"))
            {
                string[] lines = File.ReadAllLines("books.txt");

                foreach (string line in lines)
                {
                    try
                    {
                        string[] parts = line.Split(',');
                        if (parts.Length == 3 && int.TryParse(parts[1], out int year))
                        {
                            books.Add(new BookInfo()
                            {
                                BookName = parts[0],
                                BookYear = year,
                                BookAuthor = parts[2]
                            });
                        }
                        else
                        {
                            Console.WriteLine($"Skipping invalid line: {line}");
                        }
                    }
                    catch
                    {
                        Console.WriteLine($"Error reading line: {line}");
                    }
                }
            }
            else
            {
                Console.WriteLine("books.txt not found. Starting with empty library.");
            }
        }

        public void SaveBooks()
        {
            List<string> lines = new List<string>();

            foreach (var item in books)
            {
                lines.Add($"{item.BookName},{item.BookYear},{item.BookAuthor}");
            }

            File.WriteAllLines("books.txt", lines);
        }

        public BookManaging()
        {
            LoadBooks();
        }


        public void SearchByName(string name)
        {
            var found = books.FindAll(x =>
                x.BookName.ToLower().Contains(name.ToLower()));

            if (found.Count == 0)
            {
                Console.WriteLine("No books found.");
                return;
            }

            foreach (var item in found)
            {
                Console.WriteLine(item);
            }
        }
        public void SearchByAuthor(string author)
        {
            var found = books.FindAll(x =>
                x.BookAuthor.ToLower().Contains(author.ToLower()));

            if (found.Count == 0)
            {
                Console.WriteLine("No books found.");
                return;
            }

            foreach (var item in found)
            {
                Console.WriteLine(item);
            }
        }

        public void SearchByYear(int year)
        {
            var found = books.FindAll(x => x.BookYear == year);

            if (found.Count == 0)
            {
                Console.WriteLine("No books found.");
                return;
            }

            foreach (var item in found)
            {
                Console.WriteLine(item);
            }
        }
        public void AddBook()
        {
            Console.Write("Enter book name: ");
            string name = Console.ReadLine();

            Console.Write("Enter book year: ");
            string yearInput = Console.ReadLine();

            if (!int.TryParse(yearInput, out int year))
            {
                Console.WriteLine("Invalid year. Book not added.");
                return;
            }

            Console.Write("Enter book author: ");
            string author = Console.ReadLine();

            books.Add(new BookInfo()
            {
                BookName = name,
                BookYear = year,
                BookAuthor = author
            });

            SaveBooks();

            Console.WriteLine("Book added successfully!");
        }

        public void ViewAllBooks()
        {
            foreach (var item in books)
            {
                Console.WriteLine(item);
            }
        }

        public void Menu()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n1. Search Book Name");
                Console.WriteLine("2. Search Book Year");
                Console.WriteLine("3. Search Book Author");
                Console.WriteLine("4. Add New Book");
                Console.WriteLine("5. View All Books");
                Console.WriteLine("6. Exit");

                Console.Write("Choose an option: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number (1-6).");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.Write("Search name: ");
                        string namefind = Console.ReadLine();
                        SearchByName(namefind);
                        break;

                    case 2:
                        Console.Write("Search Year: ");
                        string yearInput = Console.ReadLine();

                        if (!int.TryParse(yearInput, out int yearfind))
                        {
                            Console.WriteLine("Invalid year.");
                            break;
                        }

                        SearchByYear(yearfind);
                        break;

                    case 3:
                        Console.Write("Search Author: ");
                        string authorfind = Console.ReadLine();
                        SearchByAuthor(authorfind);
                        break;

                    case 4:
                        AddBook();
                        break;

                    case 5:
                        ViewAllBooks();
                        break;

                    case 6:
                        running = false;
                        Console.WriteLine("Exiting program...");
                        break;

                    default:
                        Console.WriteLine("Please choose a valid option (1-6).");
                        break;
                }
            }
        }
    }
}
