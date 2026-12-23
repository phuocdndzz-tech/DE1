using System;
using System.Collections.Generic;
using System.Text;

namespace DE1
{
    public class GiaoDich
    {
        public int Id { get; set; }
        public int SoTien { get; set; }
        public string? NoiDung { get; set; }
        public string STK { get; set; } = string.Empty;

        public virtual TaiKhoan TaiKhoan { get; set; } = null!;
    }
}