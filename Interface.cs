using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Manager
{
    interface ILibraryFunction
    {
        void PrintAll();
    }
    interface IBorrowable
    {
        void Borrov(Book book);
        void Return(Book book);
    }
}
