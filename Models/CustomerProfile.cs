using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;
using System.Text;

namespace ShopEasy.Models
{
    public class CustomerProfile
    {
        public int CustomerProfileId { get; set; }
        public int CustomerId { get; set; } // (FK)
        public  string Address { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string NationalId { get; set; }

        // navigation property
        public virtual Customer Customer { get; set; }

    }
    
}
