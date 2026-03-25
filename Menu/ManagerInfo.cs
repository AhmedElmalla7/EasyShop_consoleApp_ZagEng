using ShopEasy.Data;
using System;
using System.Collections.Generic;
using System.Text;
using ShopEasy.UserStories;
namespace ShopEasy.Menu
{
    public static class ManagerInfo
    {
        public static void ManagerLogin(AppDbContext context)
        {
            Console.Write("Enter Admin Email : ");
            var email = Console.ReadLine();

            if (email != "admin@shop.com")
            {
                Console.WriteLine("Access Denied!");
                Console.ReadKey();
                return;
            }

            ManagerMenu(context);
        }

        private static void ManagerMenu(AppDbContext context)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== Manager Dashboard ===");
                Console.WriteLine("1. Top 5 Rated Products");
                Console.WriteLine("2. Deactivate Out of Stock");
                Console.WriteLine("3. Monthly Revenue");
                Console.WriteLine("4. Pending Orders");
                Console.WriteLine("5. Delete Expired Discounts");
                Console.WriteLine("6. Customers With No Orders");
                Console.WriteLine("7. Product Sales Ranking");
                Console.WriteLine("0. Back");

                Console.WriteLine("-------------------------------");
                Console.Write("Enter your choice : ");
                if (!int.TryParse(Console.ReadLine(), out int choice)) return;

                switch (choice)
                {
                    case 1 : UserStory.GetTop5RatedProducts(context);            break;
                    case 2 : UserStory.DeactivateAllOutOfStockProducts(context); break;
                    case 3 : UserStory.MonthlyRevenueReport(context);            break;
                    case 4 : UserStory.View1PpendingOrders(context);             break;
                    case 5 : UserStory.DeleteExpiredDiscounts(context);          break;
                    case 6 : UserStory.FindCustomersWithNoOrders(context);       break;
                    case 7 : UserStory.TotalQuantitySoldProducts(context);       break;
                    case 0 : back = true;                                         break;
                    default: Console.WriteLine("Invalid choice !!");             break;
                }
                if (!back)
                {
                    Console.WriteLine("\nPress any key to return to the menu...");
                    Console.ReadKey();
                }
            }
        }
    }
}
