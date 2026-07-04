using System;
using System.Collections.Generic;

namespace ShopEase_Ecommerce.Models
{
    public partial class Cart
    {
        public int CId { get; set; }
        public DateTime CDate { get; set; }
        public int? CUserId { get; set; }
        public int? CProId { get; set; }
        public string? CProImage { get; set; }
        public int? CartUsrFk { get; set; }
        public int? CartProFk { get; set; }
        public string CProductName { get; set; } = null!;
        public int Price { get; set; }

        public virtual Product? CartProFkNavigation { get; set; }
        public virtual User? CartUsrFkNavigation { get; set; }
    }
}
