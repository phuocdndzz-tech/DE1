using System;
using System.Collections.Generic;
using System.Text;

namespace DE1
{
    public class TaiKhoan
    {
        public string STK { get; set; } = string.Empty;
        public string TenNH { get; set; } = string.Empty;
        public decimal SoDuDauKy { get; set; }

        public virtual ICollection<GiaoDich> GiaoDiches { get; set; } = new List<GiaoDich>();
    }
}   