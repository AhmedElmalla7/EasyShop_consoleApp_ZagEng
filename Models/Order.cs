using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ShopEasy.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; } // (FK)
        public OrderStatus Status { get; set; }
        public double TotalAmount { get; set; }
        public DateOnly PlacedAt { get; set; }
        public DateOnly? ShippedAt { get; set; }

        // navigation property
        public virtual Customer Customer { get; set; }
        public virtual List<OrderItem> OrderItems { get; set; }
        public virtual Payment Payment { get; set; }

        public override string ToString()
        {
            return $"Order Id : {OrderId}\n" +
                   $"Order Status : {Status}\n" +
                   $"Order Total Amount : {TotalAmount}\n" +
                   $"Order PlacedAt : {PlacedAt}\n" +
                   $"Order ShippedAt : {(ShippedAt is null ? "null" : ShippedAt)}\n";
        }
    }
    public enum OrderStatus
    {
        Pending,
        Shipped,
        Delivered,
        Refunded,
        Cancelled
    }
    
}
