using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Manager
{
    static class Extention
    {
        public static void FindByAuthor(this List<Book> books, string Author)
        {
            for (int i = 0; i < books.Count; i++)
                if (books[i].Author == Author)
                    Console.WriteLine(books[i].Title);
        }
    }
}