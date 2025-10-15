using System;
using System.Data.Entity;

namespace TicketSalesMangerment.Models
{
    public partial class TicketSalesContext : DbContext
    {
        public TicketSalesContext()
            : base("name=User1")
        {
        }

        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<KhuVuc> KhuVucs { get; set; }
        public virtual DbSet<ChiTietHoaDon> ChiTiets { get; set; }
        public virtual DbSet<HoaDon> HoaDons { get; set; }
        public virtual DbSet<KhachHang> KhachHangs { get; set; }

        // sau này có thể thêm các bảng khác, ví dụ:
        // public virtual DbSet<Ticket> Tickets { get; set; }
        // public virtual DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
