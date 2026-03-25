using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; } // (FK)
        public string Method { get; set; }
        public PaymentStatus Status { get; set; }
        public DateOnly? PaidAt { get; set; }
        public double Amount { get; set; }

        // navigation property
        public virtual Order Order { get; set; }
    }
    public enum PaymentStatus
    {
        Pending,
        Paid,
        Refunded
    }
}
