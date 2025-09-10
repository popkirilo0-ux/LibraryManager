using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Library_Manager
{
    partial class Program
    {
        static Book BookCreated(int ID)
        {
            string title = Console.ReadLine();
            string author = Console.ReadLine();
            int year = int.Parse(Console.ReadLine());
            Genre genre = Genre.None;
            ConsoleKey key = Console.ReadKey().Key;
            if (key == ConsoleKey.NumPad1)
                genre = Genre.Fiction;
            if (key == ConsoleKey.NumPad2)
                genre = Genre.History;
            if (key == ConsoleKey.NumPad3)
                genre = Genre.Science;
            return new Book(ID, title, author, year, genre);
        }
        static void Search(List<Book> books, int? ID)
        {
            if (ID < 1000000)
                ID += 1000000;
            for (int i = 0; i < books.Count; i++)
                if (books[i].ID == ID)
                {
                    books[i].PrintAll();
                    return;
                }
            Console.WriteLine("Такой книги нет!");
        }
        static void Search(List<Book> books, string Title)
        {
            for (int i = 0; i < books.Count; i++)
                if (books[i].Title == Title)
                {
                    books[i].PrintAll();
                    return;
                }
            Console.WriteLine("Такой книги нет!");
        }
    }
}
