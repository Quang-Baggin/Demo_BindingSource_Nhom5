using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Demo_BindingSource_Nhom5
{
    public class QLNVDbContext : DbContext
    {
        public DbSet<NhanVien> NhanViens { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Sửa lại Server cho đúng máy của bạn trước khi chạy thử
            optionsBuilder.UseSqlServer(
            "Server=.;" +
            "Database=QLNV;" +
            "Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}
