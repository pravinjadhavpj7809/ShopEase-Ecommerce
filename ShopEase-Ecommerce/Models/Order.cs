using System;
using System.Collections.Generic;

namespace ShopEase_Ecommerce.Models
{
    public partial class Order
    {
        public int OId { get; set; }
        public int OUserId { get; set; }
        public int OProductId { get; set; }
        public DateTime OrderDate { get; set; }
        public int OTotalAmount { get; set; }
        public string OAddress { get; set; } = null!;
        public int? OFku { get; set; }
        public int? OFkp { get; set; }
        public string OProductName { get; set; } = null!;

        public virtual Product? OFkpNavigation { get; set; }
        public virtual User? OFkuNavigation { get; set; }
    }
}
