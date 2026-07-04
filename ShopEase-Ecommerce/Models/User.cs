using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ShopEase_Ecommerce.Models
{
    public partial class User
    {
        public User()
        {
            Carts = new HashSet<Cart>();
            Orders = new HashSet<Order>();
        }

        public int UId { get; set; }
        public string UFirstName { get; set; } = null!;
        public string ULastName { get; set; } = null!;
        public string UEmail { get; set; } = null!;
        public string UPassword { get; set; } = null!;
        public string? Gender { get; set; }

        [Compare(nameof(UPassword), ErrorMessage = "Password and Confirm Password do not match")]
        public string? UConfirmPassword { get; set; }

        public virtual ICollection<Cart> Carts { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
    }
}
