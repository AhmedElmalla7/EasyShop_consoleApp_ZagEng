using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models
{
    public class ProductTag
    {
        public int ProductId { get; set; } // (FK)
        public int TagId { get; set; } // (FK)

        // navigation property
        public virtual Product Product { get; set; }
        public virtual Tag Tag { get; set; }
    }
}
