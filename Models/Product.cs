using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string SKU { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
        public string DisplayName { get; private set; }  // computed column

        public int CategoryId { get; set; } // (FK)

        // navigation property
        public virtual Category Category { get; set; }
        public virtual List<OrderItem> OrderItems { get; set; }
        public virtual List<ProductTag> ProductTags { get; set; }
        public virtual ProductImage ProductImage { get; set; }
        public virtual List<Review> Reviews { get; set; }


        public override string ToString()
        {
            return $"Product Name : {Name.PadRight(15,' ')}" + $"  Price : {Price.ToString().PadRight(15, ' ')}";
        }

    }
}
