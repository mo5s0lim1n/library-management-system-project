using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.ConsoleUI
{
    public static class Menu
    {
        public static void PrintMainMenu()
        {
            Console.WriteLine("------------------------------------");
            Console.WriteLine("[1] Books Management");
            Console.WriteLine("------------------------------------");
        }

        public static void PrintBookManagementMenu() 
        {
            Console.WriteLine("------------------------------------");
            Console.WriteLine("\t~Books Management~");
            Console.WriteLine("------------------------------------");
            Console.WriteLine("[1] Add Book");
            Console.WriteLine("[2] Update Book");
            Console.WriteLine("[3] Delete Book");
            Console.WriteLine("[4] Find Book");
            Console.WriteLine("[5] Print All Books");
            Console.WriteLine("------------------------------------");
        }

    }
}
