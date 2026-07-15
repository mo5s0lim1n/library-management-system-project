using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.ConsoleUI
{
    public static class InputHelper
    {
        public static int ReadNumber()
        {
            int number;
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out number))
                    return number;
                else
                {
                    Console.WriteLine("Please enter a number");
                }
            }
        }
        public static int ReadPositiveNumber()
        {
            int number;
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out number) && (number > 0))
                    return number;
                else
                {
                    Console.WriteLine("Please enter a number");
                }
            }
        }
        public static int ReadRangedNumber(int from,int to) 
        {
            int number;
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out number) && (number >= from && number <= to) )
                    return number;
                else
                    Console.WriteLine("Please enter a valid operation number");
            }
        }
        public static int ReadValidBookYear()
        {
            int year;
            while (true)
            {
                Console.Write("Book year : ");
                if (int.TryParse(Console.ReadLine(), out year)
                && (year > 0 && year <= DateTime.Now.Year))
                    break;

                Console.WriteLine("Please enter a valid year.");
            }
            return year;
        }
        public static string ReadNotEmptyString(string entity, string fieldName)
        {
            string text;
            Console.Write($"{entity} {fieldName} : ");
            text = Console.ReadLine().Trim();
            while (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine($"{fieldName} cannot be empty.");
                Console.Write($"{entity} {fieldName} : ");
                text = Console.ReadLine().Trim();
            }
            return text;
        }

        public static void ReadBookInfo(out string title, out string author, out int publicationYear, out string genre)
        {
            Console.WriteLine("Book Info");
            title = InputHelper.ReadNotEmptyString("Book", "Title");
            author = InputHelper.ReadNotEmptyString("Book", "Author");

            publicationYear = InputHelper.ReadValidBookYear();
            genre = InputHelper.ReadNotEmptyString("Book", "Genre");
            Console.WriteLine("___________________________________________");
        }

    }
}
