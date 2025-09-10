using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Library_Manager
{
    static partial class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>();
            List<User> users = new List<User>();
            while (true)
            {
                ConsoleKey key1 = Console.ReadKey().Key;
                //Created new book
                if (key1 == ConsoleKey.N)
                {
                    int idbook;
                    LibraryUtils.IDgenerator(books, out idbook);
                    books.Add(BookCreated(idbook));
                }
                //Created new user
                if (key1 == ConsoleKey.M)
                {
                    int iduser;
                    LibraryUtils.IDgenerator(users, out iduser);
                    users.Add(UserCreated(iduser));
                }
                //Remove user or book
                if (key1 == ConsoleKey.Q)
                {
                    switch (Console.ReadKey().Key)
                    {
                        case ConsoleKey.NumPad1:
                            int i = int.Parse(Console.ReadLine());
                            RemoveAt<Book>(ref books, books[i]);
                            break;
                        case ConsoleKey.NumPad2:
                            int k = int.Parse(Console.ReadLine());
                            RemoveAt<User>(ref users, users[k]);
                            break;
                    }
                }
                //print all list for users or books
                if (key1 == ConsoleKey.P) 
                {
                    switch (Console.ReadKey().Key)
                    {
                        case ConsoleKey.NumPad1:
                            for (int i = 0; i < books.Count; i++)
                                Console.WriteLine($"Title: {books[i].Title}\tID: {books[i].ID}");
                            int num = int.Parse(Console.ReadLine());
                            if (num < books.Count && num >= 0)
                                books[num].PrintAll();
                            break;
                        case ConsoleKey.NumPad2:
                            for (int i = 0; i < users.Count; i++)
                                Console.WriteLine($"Title: {users[i].Name}\tID: {users[i].userID}");
                            int numUser = int.Parse(Console.ReadLine());
                            if (numUser < users.Count && numUser >= 0)
                                users[numUser].PrintAll();
                            break;
                    }
                }
                //Search book for id or title
                if (key1 == ConsoleKey.S)
                {
                    string titleSearch = Console.ReadLine();
                    int IdSearch;
                    if (int.TryParse(titleSearch, out IdSearch))
                        Search(books, IdSearch);
                    else
                        Search(books, titleSearch);
                }
            }
        }
    }
}