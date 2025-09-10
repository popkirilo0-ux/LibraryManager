using System;
using System.Collections.Generic;

namespace Library_Manager
{
    class User : ILibraryFunction, IBorrowable
    {
        public int userID { get; }
        public string Name { get; }
        public List<Book> BorrovedBooks = new List<Book>();
        public User(int id, string name)
        {
            userID = id;
            Name = name;
        }
        public void PrintAll()
        {
            int quantity = 0;
            Console.WriteLine($"Title: {Name}\n ID: {userID}\nQuantiity Borroved Books: {QuantiityBorrovedBooks(ref quantity)}\n");
        }
        public void Borrov(Book book)
        {
            if (book.IsAvailable)
            {
                Console.WriteLine("Книга уже получена, ждите ее наличия!");
                return;
            }
            book.IsAvailable = true;
            BorrovedBooks.Add(book);
        }
        public void Return(Book book)
        {
            book.IsAvailable = false;
            BorrovedBooks.Remove(book);
        }
        public int QuantiityBorrovedBooks(ref int i)
        {
            if (i >= BorrovedBooks.Count)
                return i;
            Console.WriteLine(BorrovedBooks[i].Title);
            i++;
            return QuantiityBorrovedBooks(ref i);
        }
    }
}
