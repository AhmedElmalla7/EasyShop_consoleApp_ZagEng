using ShopEasy.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Menu
{
    public static class MainMenu
    {
        public static void Menu(AppDbContext context)
        {
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== ShopEasy System ===");
                Console.WriteLine("1. Customer");
                Console.WriteLine("2. Manager Login");
                Console.WriteLine("0. Exit");

                Console.WriteLine("-------------------------------");
                Console.Write("Enter your choice : ");
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input! Press any key...");
                    Console.ReadKey();
                    continue;
                }

                switch (choice)
                {
                    case 1 : CustomerInfo.CustomerMenu(context);      break;
                    case 2 : ManagerInfo.ManagerLogin(context);       break;
                    case 0 : exit = true;                             break;   
                    default: Console.WriteLine("Invalid choice !!");  break;
                }
                if (!exit)
                {
                    Console.WriteLine("\nPress any key to return to the menu...");
                    Console.ReadKey();
                }
            }
        }
    }
}
