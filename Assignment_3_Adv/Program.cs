namespace Assignment_3_Adv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>()
        {
            new Book("C# Basics", "Mohamed", "12345", new DateTime(2025, 8, 1)),
            new Book("Advanced C#", "youssef", "67890", new DateTime(2023, 5, 1))
        };

            Console.WriteLine("=== Using User Defined Delegate ===");
            LibraryEngine.ProcessBooks_UserDefined(books, BookFunctions.GetTitle);

            Console.WriteLine("\n=== Using BCL Delegate ===");
            LibraryEngine.ProcessBooks_BCL(books, BookFunctions.GetTitle);

            Console.WriteLine("\n=== Using Anonymous Method ===");
            LibraryEngine.ProcessBooks_BCL(books, delegate (Book b) { return BookFunctions.GetISBN(b); });

            Console.WriteLine("\n=== Using Lambda Expression ===");
            LibraryEngine.ProcessBooks_BCL(books, (b) => BookFunctions.GetPublicationDate(b));
        }
    }
}
