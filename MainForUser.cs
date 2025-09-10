using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Manager
{
    partial class Program
    {
        static User UserCreated(int Id)
        {
            string name = Console.ReadLine();
            return new User(Id, name);
        }
        static void RemoveAt<T>(ref List<T> values, T objectInLibraryBD) => values.Remove(objectInLibraryBD);
    }
}
