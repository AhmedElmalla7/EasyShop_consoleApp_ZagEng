using Microsoft.Identity.Client.Extensibility;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models
{
    public class Discount
    {
        public int DiscountId { get; set; }
        public string Code { get; set; }
        public double Percentage { get; set; }
        public DateOnly ExpiresAt { get; set; }
        public bool IsActive { get; set; }
        public int MaxUses { get; set; }
        public int CurrentUses { get; set; }
    }
}
