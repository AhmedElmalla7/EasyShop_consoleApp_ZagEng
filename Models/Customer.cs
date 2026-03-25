using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ShopEasy.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        public string PhoneNumber { get; set; }
        public DateOnly createdAt { get; set; }

        // navigation property
        public virtual CustomerProfile CustomerProfile { get; set; }
        public virtual List<Order> Orders { get; set; }

        public virtual List<Review> Reviews { get; set; }

        public override string ToString()
        {
            return $"Customer Id : {CustomerId}\n" +
                   $"Customer Full Name : {FullName}\n" +
                   $"Customer Email : {Email}\n" +
                   $"Customer Phone Number : {PhoneNumber}\n" +
                   $"Customer Address : {CustomerProfile.Address}\n" +
                   $"Customer City : {CustomerProfile.City}\n" +
                   $"Customer National ID : {CustomerProfile.NationalId}\n";
        }

    }
}
