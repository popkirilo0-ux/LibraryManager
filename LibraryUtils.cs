using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Manager
{
    static class LibraryUtils
    {
        public static void IDgenerator<T>(List<T> objectLibrary, out int ID)
        {
            int defaultID = 1000000;
            if (objectLibrary is List<Book> books)
            {
                for (int i = 0; i < books.Count; i++)
                {
                    if (defaultID + i == books[i].ID)
                        continue;
                    else
                    {
                        ID = defaultID + i;
                        return;
                    }
                }
                ID = defaultID + books.Count;
                return;
            }
            if (objectLibrary is List<User> users)
            {
                defaultID *= 2;
                for (int i = 0; i < users.Count; i++)
                {
                    if (defaultID + i == users[i].userID)
                        continue;
                    else
                    {
                        ID = defaultID + i;
                        return;
                    }
                }
                ID = defaultID + users.Count;
            }
            ID = 0;
            throw new ArgumentException("Обьект не может быть внесен в базу данных библиотеки!");
        }
    }
}