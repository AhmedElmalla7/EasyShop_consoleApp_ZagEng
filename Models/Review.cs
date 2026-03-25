using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ShopEasy.Models
{
    public class Review
    {
        public int ReviewId { get; set; }
        public int ProductId { get; set; } // (FK)
        public int CustomerId { get; set; } // (FK)
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateOnly CreatedAt { get; set; }

        // navigation property
        public virtual Customer Customer { get; set; }
        public virtual Product Product { get; set; }

    }
}
