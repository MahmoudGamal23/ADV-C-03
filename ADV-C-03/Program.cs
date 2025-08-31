//namespace ADV_C_03
//{
//    using System;
//    using System.Collections.Generic;

//    namespace LibrarySystem
//    {
//        // ================== Book ==================
//        public class Book
//        {
//            public string Title { get; set; }
//            public string Author { get; set; }
//            public string ISBN { get; set; }
//            public DateTime PublicationDate { get; set; }

//            public Book(string title, string author, string isbn, DateTime publicationDate)
//            {
//                Title = title;
//                Author = author;
//                ISBN = isbn;
//                PublicationDate = publicationDate;
//            }

//            public override string ToString()
//                => $"Title: {Title}, Author: {Author}, ISBN: {ISBN}, Date: {PublicationDate:yyyy-MM-dd}";
//        }

//        // ================== BookFunctions ==================
//        public static class BookFunctions
//        {
         
//            public delegate string BookDelegate(Book b);

//            public static string GetTitle(Book b) => b.Title;
//            public static string GetAuthor(Book b) => b.Author;
//            public static string GetISBN(Book b) => b.ISBN;
//            public static string GetPublicationDate(Book b) => b.PublicationDate.ToShortDateString();
//        }

//        // ================== LibraryEngine ==================
//        public static class LibraryEngine
//        {
            
//            public static void ProcessBooks(List<Book> books, BookFunctions.BookDelegate fPtr)
//            {
//                Console.WriteLine("=== Using User Defined Delegate ===");
//                foreach (var b in books) Console.WriteLine(fPtr(b));
//                Console.WriteLine();
//            }

         
//            public static void ProcessBooks(List<Book> books, Func<Book, string> fPtr)
//            {
//                Console.WriteLine("=== Using BCL Func Delegate ===");
//                foreach (var b in books) Console.WriteLine(fPtr(b));
//                Console.WriteLine();
//            }
//        }

//        // ================== Program ==================
//        public class Program
//        {
//            public static void Main()
//            {
//                var books = new List<Book>
//            {
//                new Book("Clean Code", "Robert C. Martin", "978-0132350884", new DateTime(2008, 8, 1)),
//                new Book("The Pragmatic Programmer", "Andrew Hunt", "978-0201616224", new DateTime(1999, 10, 30)),
//                new Book("Design Patterns", "Erich Gamma", "978-0201633610", new DateTime(1994, 10, 31))
//            };

              
//                LibraryEngine.ProcessBooks(books,
//                    new BookFunctions.BookDelegate(BookFunctions.GetTitle));

              
//                LibraryEngine.ProcessBooks(books,
//                    (Func<Book, string>)BookFunctions.GetAuthor);

           
//                BookFunctions.BookDelegate anon = delegate (Book b) { return b.ISBN; };
//                LibraryEngine.ProcessBooks(books, anon);

                
//                Func<Book, string> lambda = b => b.PublicationDate.ToShortDateString();
//                LibraryEngine.ProcessBooks(books, lambda);
//            }
//        }
//    }
//}
