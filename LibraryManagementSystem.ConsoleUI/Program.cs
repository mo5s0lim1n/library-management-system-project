using LibraryManagementSystem.Application;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Domain.Models;
using LibraryManagementSystem.Infrastructure;

namespace LibraryManagementSystem.ConsoleUI
{
    public class Program
    {
        enum enMainOperations
        {
            BookManagement =1
        }
        enum enBookManagementOperations
        {
            AddBook=1,
            UpdateBook,
            DeleteBook,
            FindBook,
            PrintAllBooks
        }
        #region Book Management 
        private static void BookManagement(BookService bookService)
        {
            Menu.PrintBookManagementMenu();
            Console.Write("Enter the operation number : ");
            enBookManagementOperations operationNumber = (enBookManagementOperations)InputHelper.ReadRangedNumber(1, 5);
            Console.Clear();
            switch (operationNumber)
            {
                case (enBookManagementOperations.AddBook):
                    AddBook(bookService);
                    break;
                case (enBookManagementOperations.UpdateBook):
                    UpdateBook(bookService);
                    break;
                case (enBookManagementOperations.DeleteBook):
                    DeleteBook(bookService);
                    break;
                case (enBookManagementOperations.FindBook):
                    FindBook(bookService);
                    break;
                case (enBookManagementOperations.PrintAllBooks):
                    PrintAllBooks(bookService);
                    break;
            }
        }
        private static void AddBook(BookService bookService)
        {
            PrintHeader("Add book");
            string title, author, genre;
            int publicationYear;
            InputHelper.ReadBookInfo(out title, out author,out publicationYear, out genre);
            try
            {
                bookService.Add(title, author, publicationYear, genre);
                PrintSuccess("Book Added Success");
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.Message);
                Pause();
            }

        }
        private static void UpdateBook(BookService bookService)
        {
            PrintHeader("update book");
            int bookId;
            string title, author, genre;
            int publicationYear;
            Console.WriteLine("Enter Book Id to updated ");
            bookId = InputHelper.ReadPositiveNumber();
            InputHelper.ReadBookInfo(out title,out author,out publicationYear,out genre);
            try
            {
                bookService.Update(bookId,title, author, publicationYear, genre);
                PrintSuccess("Book Updated Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Pause();
            }
        }
        private static void DeleteBook(BookService bookService)
        {
            PrintHeader("Delete book");
            int bookId;
            Console.WriteLine("Enter Book Id to Delete ");
            bookId = InputHelper.ReadPositiveNumber();
            try
            {
                if (bookService.Delete(bookId))
                    PrintSuccess("Book Delete Success");
                else
                {
                    Console.WriteLine("Can not Delete book");
                    Pause();
                }
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.Message);
                Pause();
            }
        }
        private static void FindBook(BookService bookService)
        {
            PrintHeader("Find book");
            Console.WriteLine("Enter Book Id to Search ");
            int bookId = InputHelper.ReadPositiveNumber();
            try
            {
                Book? book = bookService.Search(bookId);
                if(book != null)
                {
                    Console.WriteLine("___________________________________________");
                    Console.WriteLine(book.GetInfo());
                    Console.WriteLine("___________________________________________");
                    Pause();
                }
                else
                {
                    Console.WriteLine("Book Not Found");
                    Pause() ;
                }
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.Message);
                Pause();
            }
        }
        private static void PrintAllBooks(BookService bookService)
        {
            PrintHeader("all books");
            var books = bookService.GetAll();
            if (!books.Any())
                Console.WriteLine("No Books");
            else
            {
                foreach (var book in books)
                {
                    Console.WriteLine("___________________________________________");
                    Console.WriteLine(book.GetInfo());
                    Console.WriteLine("___________________________________________");
                }
            }
            Pause();
        }
        #endregion
          



        public static void Start(BookService bookService)
        {
            while (true)
            {
                Menu.PrintMainMenu();
                Console.Write("Enter the operation number : ");
                enMainOperations operation = (enMainOperations)InputHelper.ReadRangedNumber(1, 1);
                Console.Clear();
                switch (operation)
                {
                    case (enMainOperations.BookManagement):
                        BookManagement(bookService);
                        break;
                }
                Console.Clear();
            }
        }

        static void Main(string[] args)
        {
            BookService bookService = new BookService(new ListBookRepository());
            Start(bookService);
        }

        static public void PrintHeader(string header)
        {
            Console.WriteLine("___________________________________________");
            Console.WriteLine($"\t\t{header.ToUpper()}\t\t");
            Console.WriteLine("___________________________________________");

        }
        static public void PrintSuccess(string message)
        {
            Console.WriteLine($"\t\t{message.ToUpper()}\t\t");
            Console.WriteLine("___________________________________________");
            Pause();
        }
        static public void Pause()
        {
            Console.WriteLine();
            Console.Write("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
