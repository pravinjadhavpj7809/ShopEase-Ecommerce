using System;
using System.Collections.Generic;

namespace ShopEase_Ecommerce.Models
{
    public partial class Product
    {
        public Product()
        {
            Carts = new HashSet<Cart>();
            Orders = new HashSet<Order>();
        }

        public int PId { get; set; }
        public string PName { get; set; } = null!;
        public string? PDescription { get; set; }
        public int PPrice { get; set; }
        public int Stock { get; set; }
        public int? CategoryId { get; set; }
        public int? ProFk { get; set; }
        public string? ProImage { get; set; }

        public virtual Category? ProFkNavigation { get; set; }
        public virtual ICollection<Cart> Carts { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
    }
}
