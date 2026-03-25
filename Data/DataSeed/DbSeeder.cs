using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ShopEasy.Data;
using ShopEasy.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        SeedTable<Category>(context, "JsonData/categories.json", context.Categories);
        SeedTable<Customer>(context, "JsonData/customers.json", context.Customers);
        SeedTable<Tag>(context, "JsonData/tags.json", context.Tags);
        SeedTable<Discount>(context, "JsonData/discounts.json", context.Discounts);
        SeedTable<Product>(context, "JsonData/products.json", context.Products);
        SeedTable<Review>(context, "JsonData/reviews.json", context.Reviews);
        SeedTable<Order>(context, "JsonData/orders.json", context.Orders);
        SeedTable<OrderItem>(context, "JsonData/orderItems.json", context.OrderItems);
        SeedTable<CustomerProfile>(context, "JsonData/CustomerProfiles.json", context.CustomerProfiles);
        SeedTable<Payment>(context, "JsonData/Payments.json", context.Payments);
        SeedTable<ProductTag>(context, "JsonData/ProductTags.json", context.ProductTags);
    }

    private static void SeedTable<T>(AppDbContext context, string filePath, DbSet<T> dbSet) where T : class
    {
        Console.WriteLine($"Seeding data from  {filePath} ---");
        if (!dbSet.Any())
        {
            var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filePath);
            if (File.Exists(fullPath))
            {
                var json = File.ReadAllText(fullPath);

                var settings = new JsonSerializerSettings();
                settings.Converters.Add(new Newtonsoft.Json.Converters.StringEnumConverter());

                var data = JsonConvert.DeserializeObject<List<T>>(json, settings);

                if (data != null && data.Any())
                {
                    var entityType = context.Model.FindEntityType(typeof(T));
                    var schema = entityType.GetSchema() ?? "shop";
                    var tableName = entityType.GetTableName();
                    var fullTableName = $"[{schema}].[{tableName}]";

                    var hasIdentity = entityType.FindPrimaryKey().Properties
                        .Any(p => p.ValueGenerated == Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.OnAdd);

                    context.Database.OpenConnection();
                    try
                    {
                        if (hasIdentity)
                        {
                            try { context.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT {fullTableName} ON"); }
                            catch { }
                        }

                        dbSet.AddRange(data);
                        context.SaveChanges();

                        if (hasIdentity)
                        {
                            try { context.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT {fullTableName} OFF"); }
                            catch { }
                        }
                        Console.WriteLine($" Successfully seeded {tableName}.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($" Error in {typeof(T).Name}: {ex.Message}");
                    }
                    finally
                    {
                        context.Database.CloseConnection();
                    }
                }
            }
        }
    }
}