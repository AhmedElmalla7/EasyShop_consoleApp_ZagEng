using ShopEasy.Data;
using System;
using System.Collections.Generic;
using System.Text;
using ShopEasy.UserStories;

namespace ShopEasy.Menu
{
    public static class CustomerInfo
    {
        public static void CustomerMenu(AppDbContext context)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== Customer ===");
                Console.WriteLine("1 . Register");
                Console.WriteLine("2 . View Profile");
                Console.WriteLine("3 . Update Address");
                Console.WriteLine("4 . Browse Products");
                Console.WriteLine("5 . Search Products");
                Console.WriteLine("6 . Product Details");
                Console.WriteLine("7 . Place Order");
                Console.WriteLine("8 . Order History");
                Console.WriteLine("9 . Cancel Order");
                Console.WriteLine("10. Apply Discount");
                Console.WriteLine("0 . Back");

                Console.WriteLine("-------------------------------");
                Console.Write("Enter your choice : ");
                if (!int.TryParse(Console.ReadLine(), out int choice)) return;

                switch (choice)
                {
                    case 1 : UserStory.RegisterCustomer(context);        break;
                    case 2 : UserStory.ViewProfile(context);             break;
                    case 3 : UserStory.UpdateAddress(context);           break;
                    case 4 : UserStory.BrowseAllActiveProducts(context); break;
                    case 5 : UserStory.ProductSearch(context);           break;
                    case 6 : UserStory.ProductDetails(context);          break;
                    case 7 : UserStory.PlaceOrder(context);              break;
                    case 8 : UserStory.ViewOrderHistory(context);        break;
                    case 9 : UserStory.CancelOrder(context);             break;
                    case 10: UserStory.ApplyDiscountCode(context);       break;
                    case 0 : back = true;                                break;
                    default: Console.WriteLine("Invalid choice !!");     break;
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
    

                 