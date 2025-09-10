using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Manager
{
    class Book : ILibraryFunction
    {
        public int ID { get; }
        public string Title { get; }
        public string Author { get; }
        public int Year { get; }
        public Genre Genre { get; }
        public bool IsAvailable = false;
        public Book(int id, string title, string author, int year, Genre genre)
        {
            ID = id;
            Title = title;
            Author = author;
            Year = year;
            Genre = genre;
        }
        public void PrintAll() => Console.WriteLine($"Title: {Title}\n Author: {Author}\n Year: {Year}\n ID: {ID}\n Available: {IsAvailable}");
    }
}
