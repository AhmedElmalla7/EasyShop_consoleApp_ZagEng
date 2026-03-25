using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ShopEasy.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }

        public string Slug { get; set; }

        public string Description { get; set; }
        public string InternalNotes { get; set; }

        public int? ParentCategoryId { get; set; } // (self-ref)

        // navigation property
        public virtual Category ParentCategory { get; set; }
        public virtual List<Category> SubCategories { get; set; }
        public virtual List<Product> Products { get; set; } 

    }
}
