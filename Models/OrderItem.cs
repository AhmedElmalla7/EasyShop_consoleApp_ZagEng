using System;

using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace ShopEasy.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; } // (FK)
        public int ProductId { get; set; } // (FK)
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // navigation property
        public virtual Order Order { get; set; }
        public virtual Product Product { get; set; }
    }
}
