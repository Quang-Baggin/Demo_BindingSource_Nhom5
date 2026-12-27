using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Demo_BindingSource_Nhom5
{
    public class NhanVien
    {
        public int Id { get; set; }
        public string TenNhanVien { get; set; }
        public string SDT { get; set; }
        public string ChucVu { get; set; }
        public string DiaChi { get; set; }
        [Column(TypeName = "decimal(18,0)")]
        public decimal LuongCoBan { get; set; }
      
    }
}
