using Microsoft.EntityFrameworkCore;
using ShopEasy.Data;
using ShopEasy.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.UserStories
{
    public static class UserStory
    {
        public static void RegisterCustomer(AppDbContext context)
        {
            Console.WriteLine("\n--- Register New Customer ---");

            Console.Write("Enter Full Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine();

            Console.Write("Enter Address: ");
            string address = Console.ReadLine();

            Console.Write("Enter City: ");
            string city = Console.ReadLine();

            Console.Write("Enter PostalCode: ");
            string postalCode = Console.ReadLine();

            Console.Write("Enter NationalId: ");
            string nationalId = Console.ReadLine();

            var customer = new Customer
            {
                FullName = name,
                Email = email,
                PhoneNumber = phone,
                CustomerProfile = new CustomerProfile
                {
                    Address = address,
                    City = city,
                    PostalCode = postalCode,
                    NationalId = nationalId
                }
            };

            try
            {
                context.Customers.Add(customer);
                context.SaveChanges();

                Console.WriteLine($"\n[Success] Customer registered with ID: {customer.CustomerId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n[Error] Could not save to database: " + ex.Message);
            }
        }

        public static void ViewProfile(AppDbContext context)
        {
            Console.WriteLine("\n--- View Profile ---");

            Console.Write("Enter your ID : ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            var customers = context.Customers.Include(c => c.CustomerProfile).Include(c => c.Orders);
            var customer = customers.SingleOrDefault(c => c.CustomerId == id);
            Console.WriteLine("------------------------");
            if (customer == null)
            {
                Console.WriteLine($"customer with id ({id}) not found !!!");
            }
            else
            {
                Console.WriteLine(customer);
                foreach (var item in customer.Orders)
                {
                    Console.WriteLine(item);
                }
            }
        }

        public static void UpdateAddress(AppDbContext context)
        {
            Console.WriteLine("\n--- Update customer address ---");

            Console.Write("Enter your ID : ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            var customer = context.Customers.Find(id);

            if (customer == null)
            {
                Console.WriteLine($"customer with ID ({id}) not found");
                return;
            }

            context.Entry(customer).Reference(c => c.CustomerProfile).Load();

            Console.WriteLine($"your address : {customer.CustomerProfile.Address}");
            Console.WriteLine("Enter your new Address: ");
            string newAddress = Console.ReadLine();


            if (customer.CustomerProfile != null)
            {
                customer.CustomerProfile.Address = newAddress;
            }
            else
            {
                var newProfile = new CustomerProfile
                {
                    Address = newAddress
                };
            }
            context.SaveChanges();
            Console.WriteLine("Address updated successfully!");
        }

        public static void BrowseAllActiveProducts(AppDbContext context)
        {
            Console.WriteLine("\n---  Browse all active products ---");

            var products = context.Products.Include(p => p.Category);

            var activeProducts = products.AsNoTracking().OrderBy(p => p.Price)
                                         .Select(p => new
                                         {
                                             Name = p.Name,
                                             Price = p.Price,
                                             CategoryName = p.Category.Name
                                         }).ToList();

            foreach (var item in activeProducts)
            {
                Console.WriteLine($"Name : {item.Name.ToString().PadRight(25, ' ')}  Price : {item.Price.ToString().PadRight(25, ' ')}  Category Name :{item.CategoryName.ToString().PadRight(25, ' ')}");
            }
        }

        public static void ProductSearch(AppDbContext context)
        {
            Console.WriteLine("\n---  Search for products by name ---");

            Console.Write("Enter the Product Name (or Category Name) : ");
            var name = Console.ReadLine()?.ToLower();

            var productSearch = context.Products.Where(p => p.Name.ToLower().Contains(name) || p.Category.Name.ToLower().Contains(name));

            if (productSearch.Any())
            {
                foreach (var item in productSearch)
                {
                    Console.WriteLine(item);
                }
            }
            else
            {
                Console.WriteLine($"No products found for keyword({name})");
            }
        }

        public static void ProductDetails(AppDbContext context)
        {
            Console.WriteLine("\n---  View product details with tags and reviews ---");

            Console.Write("Enter the product ID : ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            var product = context.Products.AsSplitQuery().Include(p => p.ProductTags).ThenInclude(pt => pt.Tag)
                                          .Include(p => p.Reviews)
                                          .SingleOrDefault(p => p.ProductId == id);

            if (product == null)
            {
                Console.WriteLine($"product with ID ({id}) not found!!!");
                return;
            }
            Console.WriteLine(product);  // product toString

            var tags = product.ProductTags.Select(pt => pt.Tag.Name);
            Console.WriteLine($"Tags : " + (tags.Any() ? string.Join(',', tags) : "No tags")); // view tags

            var avgRatting = product.Reviews.Average(r => r.Rating);
            var reviewCount = product.Reviews.Count();
            Console.WriteLine($"Total Reviews Count : {reviewCount}"); // average rating
            Console.WriteLine($"Average Rating : " + (reviewCount == 0 ? "No reviews" : avgRatting)); // average rating
        }

        public static void GetTop5RatedProducts(AppDbContext context)
        {
            Console.WriteLine("\n---  Get top 5 highest-rated products ---");

            var top5Products = context.Reviews.GroupBy(r => r.ProductId).Select(g => new
            {
                ProductId = g.Key,
                AvgRating = g.Average(r => r.Rating),
                ProductName = g.First().Product.Name
            }).OrderByDescending(x => x.AvgRating).Take(5);

            if (!top5Products.Any())
            {
                Console.WriteLine("No reviews found !!!!");
                return;
            }

            foreach (var p in top5Products)
            {
                Console.WriteLine($"Product Name : " + p.ProductName.PadRight(20) + "Average Rating : " + p.AvgRating + " / 5");
            }
        }

        public static void DeactivateAllOutOfStockProducts(AppDbContext context)
        {
            Console.WriteLine("\n--- Deactivate all Out-of-Stock Products ---");

            var query = context.Products
                .Where(p => p.StockQuantity == 0 && p.IsActive == true)
                .ExecuteUpdateAsync(x => x.SetProperty(p => p.IsActive, false));

            var inactiveCount = context.Products.CountAsync(p => p.IsActive == false);

            Console.WriteLine("[Success] products have been deactivated");

        }

        public static void PlaceOrder(AppDbContext context)
        {
            Console.WriteLine("\n--- Place New Order ---");

            Console.Write("Enter Customer ID : ");
            if (!int.TryParse(Console.ReadLine(), out int customerId)) return;

            Console.Write("Enter Product ID : ");
            if (!int.TryParse(Console.ReadLine(), out int productId)) return;

            Console.Write("Enter Quantity : ");
            if (!int.TryParse(Console.ReadLine(), out int quantity)) return;

            var product = context.Products.Find(productId);

            using var transaction = context.Database.BeginTransaction();
            try
            {

                if (product == null || product.StockQuantity < quantity)
                {
                    Console.WriteLine("Product not found or insufficient stock.");
                    return;
                }

                var order = new Order
                {
                    CustomerId = customerId,
                    Status = OrderStatus.Pending,
                    TotalAmount = (double)(product.Price * quantity)
                };
                context.Orders.Add(order);
                context.SaveChanges();

                var orderItem = new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = product.Price
                };
                context.OrderItems.Add(orderItem);

                product.StockQuantity -= quantity;

                var payment = new Payment
                {
                    OrderId = order.OrderId,
                    Amount = order.TotalAmount,
                    Status = PaymentStatus.Pending,
                    Method = "CreditCard"
                };
                context.Payments.Add(payment);

                context.SaveChanges();

                transaction.Commit();
                Console.WriteLine($"[Success] Order #{order.OrderId} placed successfully!");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine("[Error] Transaction failed: " + ex.Message);
            }
        }

        public static void ViewOrderHistory(AppDbContext context)
        {
            Console.WriteLine("\n--- Customer Order History ---");

            Console.Write("Enter Customer ID: ");
            if (!int.TryParse(Console.ReadLine(), out int customerId)) return;

            var orders = context.Orders.Where(o => o.CustomerId == customerId)
                                       .AsSplitQuery().Include(o => o.OrderItems).Include(o => o.Payment)
                                       .OrderByDescending(o => o.PlacedAt).ToList();

            if (!orders.Any())
            {
                Console.WriteLine("No orders found for this customer.");
                return;
            }

            Console.WriteLine("\n>>> All Orders <<<");

            foreach (var o in orders)
            {
                Console.WriteLine(
                    "Order ID : " + o.OrderId.ToString().PadRight(10) +
                    "Date : " + o.PlacedAt.ToShortDateString().PadRight(20) +
                    "Status : " + o.Status.ToString().PadRight(15) +
                    "Total : " + o.TotalAmount.ToString() + " EGP"
                );
            }

            var mostRecentOrder = orders.FirstOrDefault();

            if (mostRecentOrder != null)
            {
                Console.WriteLine("\n>>> Most Recent Order Details <<<");
                Console.WriteLine($"ID : {mostRecentOrder.OrderId} | Status: {mostRecentOrder.Status}");
                Console.WriteLine($"Payment Status : {mostRecentOrder.Status}");
                Console.WriteLine($"Items Count : {mostRecentOrder.OrderItems.Count}");
            }
        }

        public static void CancelOrder(AppDbContext context)
        {
            Console.WriteLine("\n--- Cancel Pending Order ---");

            Console.Write("Enter Order ID to cancel: ");
            if (!int.TryParse(Console.ReadLine(), out int orderId)) return;

            var order = context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.Payment)
                .AsSplitQuery()
                .SingleOrDefault(o => o.OrderId == orderId);

            if (order == null)
            {
                Console.WriteLine($"[Error] Order #{orderId} not found.");
                return;
            }

            if (order.Status != OrderStatus.Pending)
            {
                Console.WriteLine($"[Error] Only 'Pending' orders can be cancelled. Current status : {order.Status}");
                return;
            }

            using var transaction = context.Database.BeginTransaction();
            try
            {
                order.Status = OrderStatus.Cancelled;
                context.Orders.Update(order);

                foreach (var item in order.OrderItems)
                {
                    var product = context.Products.Find(item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity += item.Quantity;
                    }
                }

                if (order.Payment != null)
                {
                    order.Payment.Status = PaymentStatus.Refunded;
                }

                context.SaveChanges();

                transaction.Commit();
                Console.WriteLine($"[Success] Order #{orderId} has been cancelled and stock restored.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine("[Error] Cancellation failed: " + ex.Message);
            }
        }

        public static void MonthlyRevenueReport(AppDbContext context)
        {
            Console.WriteLine("\n--- Monthly Revenue Report ---");

            var deliveredOrdersPerYear = context.Orders.Where(o => o.Status == OrderStatus.Delivered).GroupBy(o => o.PlacedAt.Month)
                                                       .OrderBy(g => g.Key)
                                                       .Select(g => new
                                                       {
                                                           Month = g.Key,
                                                           TotalAmount = g.Sum(o => o.TotalAmount)
                                                       })
                                                       .ToList();

            foreach (var item in deliveredOrdersPerYear)
            {
                Console.WriteLine($"Month : {item.Month.ToString().PadRight(5)} ->  Total Amount : {item.TotalAmount}");
            }

        }

        public static void View1PpendingOrders(AppDbContext context)
        {
            Console.WriteLine("\n--- View pending orders ---");

            var pendingOrders1 = context.Orders.FromSqlRaw("SELECT * FROM shop.Orders WHERE Status = 'Pending'").ToList(); //  SQL command 
            var pendingOrders2 = context.Orders.FromSqlRaw("EXEC GetPendingOrders").ToList(); // stored procedure

            foreach (var order in pendingOrders2)
            {
                Console.WriteLine(order);
                Console.WriteLine("--------------------------");
            }
        }

        public static void ApplyDiscountCode(AppDbContext context)
        {
            Console.WriteLine("\n---  Apply a discount code ---");

            Console.Write("Enter the order ID : ");
            if (!int.TryParse(Console.ReadLine(), out int orderId)) return;

            Console.Write("Enter the discount code : ");
            var code = Console.ReadLine();

            var order = context.Orders.Find(orderId);

            if (order == null) return;

            var discountFound = context.Discounts.SingleOrDefault(d => d.Code == code);

            if (discountFound == null)
            {
                Console.WriteLine("Discount code not found!!");
                return;
            }

            if (!discountFound.IsActive || discountFound.ExpiresAt < DateOnly.FromDateTime(DateTime.UtcNow))
            {
                Console.WriteLine("This code has expired (or inActive)");
                return;
            }


            if (discountFound.CurrentUses >= discountFound.MaxUses)
            {
                Console.WriteLine("Usage limit reached");
                return;
            }

            order.TotalAmount *= (100 - discountFound.Percentage) / 100;

            discountFound.CurrentUses++;

            context.SaveChanges();

        }

        public static void DeleteExpiredDiscounts(AppDbContext context)
        {
            Console.WriteLine("\n---  Bulk delete expired discounts ---");

            var deletedRows = context.Discounts.Where(d => d.ExpiresAt < DateOnly.FromDateTime(DateTime.UtcNow) || !d.IsActive)
                                                          .ExecuteDelete();

            Console.WriteLine($"Total expired codes deleted : {deletedRows}");
        }

        public static void LazyLoadingProve(AppDbContext context)
        {
            Console.WriteLine("\n---  Lazy-load product reviews on demand ---");

            var product = context.Products.FirstOrDefault();
            Console.WriteLine($"Step 1: Product '{product.Name}' loaded");

            Console.WriteLine("--- Notice: No SQL for Reviews yet ---");

            var reviewsCount = product.Reviews.Count();
            Console.WriteLine($"Step 2: Reviews Count : {reviewsCount}");
        }

        public static void LoadCustomerData(AppDbContext context)
        {
            Console.WriteLine("\n---  Load customer data using split queries  ---");

            var customer = context.Customers.Include(c => c.Orders).ThenInclude(o => o.OrderItems)
                                            .Include(c => c.Reviews).AsSplitQuery().TagWith("Testing_Split_Query").FirstOrDefault();

            Console.WriteLine(customer.FullName);
            Console.WriteLine(" Orders :");
            foreach (var order in customer.Orders)
            {
                Console.WriteLine(order);
            }
            Console.WriteLine(" Orders :");
            foreach (var review in customer.Reviews)
            {
                Console.WriteLine(review);
            }
        }

        public static void FindCustomersWithNoOrders(AppDbContext context)
        {
            Console.WriteLine("\n---  Find customers with no orders  ---");

            var customerWithNoOrders = context.Customers.Where(c => !c.Orders.Any());

            if (customerWithNoOrders.Any())
            {
                Console.WriteLine($"Count : {customerWithNoOrders.Count()}");

                foreach (var custoemr in customerWithNoOrders)
                {
                    Console.WriteLine($"Full Name : {custoemr.FullName.PadRight(15)}  Email : {custoemr.Email}");
                }
            }
            else
            {
                Console.WriteLine("not found");
            }

        }

        public static void TotalQuantitySoldProducts(AppDbContext context)
        {
            Console.WriteLine("\n---  Products ranked by total quantity sold  ---");

            var topSoldProducts = context.Products.Join(context.OrderItems,
                                                        p => p.ProductId,
                                                        oi => oi.ProductId,
                                                        (product, item) => new { product.Name, product.ProductId, item.Quantity })
                                                  .GroupBy(g => g.ProductId)
                                                  .Select(g => new
                                                  {
                                                      ProductName = g.FirstOrDefault().Name,
                                                      TotalSold = g.Sum(x => x.Quantity)
                                                  }).OrderByDescending(p => p.TotalSold).ToList();
            foreach (var p in topSoldProducts)
            {
                Console.WriteLine($"Product Name : {p.ProductName.PadRight(25)} | Total Quantity Sold: {p.TotalSold}");
            }
        }
    }
}
