using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3_Adv
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public DateTime PublicationDate { get; set; }

        public Book(string title, string author, string isbn, DateTime date)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
            PublicationDate = date;
        }

        public override string ToString()
        {
            return $"{Title} by {Author}";
        }
    }

    public static class BookFunctions
    {
        public static string GetTitle(Book b)
        {
            return $"Title: {b.Title}";
        }

        public static string GetISBN(Book b)
        {
            return $"ISBN: {b.ISBN}";
        }

        public static string GetPublicationDate(Book b)
        {
            return $"Publication Date: {b.PublicationDate.ToShortDateString()}";
        }
    }

    public static class LibraryEngine
    {
        public delegate string BookDelegate(Book b);

        public static void ProcessBooks_BCL(List<Book> books, Func<Book, string> fPtr)
        {
            foreach (var book in books)
            {
                Console.WriteLine(fPtr(book));
            }
        }

        public static void ProcessBooks_UserDefined(List<Book> books, BookDelegate fPtr)
        {
            foreach (var book in books)
            {
                Console.WriteLine(fPtr(book));
            }
        }
    }
}
