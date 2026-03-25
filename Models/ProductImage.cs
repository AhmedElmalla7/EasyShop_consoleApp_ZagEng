using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models
{
    public class ProductImage
    {
        public int ProductImageId { get; set; }
        public int ProductId { get; set; } // (FK)
        public string Url { get; set; }
        public string AltText { get; set; }
        public bool IsPrimary { get; set; }

        // navigation property
        public virtual Product Product { get; set; }
    }
}
