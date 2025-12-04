using System;



struct Book

{

    public string Title;

    public int Year;

    public bool IsTaken;

}



class Library

{

    Book[] books = {

        new Book { Title = "1984", Year = 1949, IsTaken = false },

        new Book { Title = "Мастер и Маргарита", Year = 1967, IsTaken = false },

        new Book { Title = "Преступление и наказание", Year = 1866, IsTaken = false },

        new Book { Title = "Война и мир", Year = 1869, IsTaken = false },

        new Book { Title = "Анна Каренина", Year = 1877, IsTaken = false }

    };



    public void Run()

    {

        while (true)

        {

            Console.WriteLine("\nКоманды: take [название], return [название], list, exit");

            string[] input = Console.ReadLine().Split(' ', 2);

            string cmd = input[0].ToLower();



            if (cmd == "exit") break;



            for (int i = 0; i < books.Length; i++)

            {

                if (cmd == "list")

                    Console.WriteLine($"{books[i].Title} ({books[i].Year}) - {(books[i].IsTaken ? "Занята" : "Свободна")}");

                else if (input.Length == 2 && books[i].Title.Equals(input[1], StringComparison.OrdinalIgnoreCase))

                {

                    if (cmd == "take")

                    {

                        if (books[i].IsTaken) Console.WriteLine("Уже занята.");

                        else { books[i].IsTaken = true; Console.WriteLine("Взята."); }

                    }

                    else if (cmd == "return")

                    {

                        if (!books[i].IsTaken) Console.WriteLine("Уже свободна.");

                        else { books[i].IsTaken = false; Console.WriteLine("Возвращена."); }

                    }

                    continue;

                }

            }



            if (cmd != "list") Console.WriteLine("Книга не найдена.");

        }

    }

}



class Program

{

    static void Main() => new Library().Run();

}