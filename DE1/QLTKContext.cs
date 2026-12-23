using Microsoft.EntityFrameworkCore;

namespace DE1
{
    public class QLTKContext : DbContext
    {
        public QLTKContext() { }

        public QLTKContext(DbContextOptions<QLTKContext> options) : base(options) { }

        public DbSet<TaiKhoan> TaiKhoans => Set<TaiKhoan>();
        public DbSet<GiaoDich> GiaoDiches => Set<GiaoDich>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=.\\SQLEXPRESS;Database=TestQLTK;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaiKhoan>(entity =>
            {
                entity.ToTable("TaiKhoan");
                entity.HasKey(e => e.STK);
                entity.Property(e => e.STK).HasMaxLength(10).IsUnicode(true);
                entity.Property(e => e.TenNH).HasMaxLength(150).IsRequired();
                entity.Property(e => e.SoDuDauKy).HasColumnType("decimal(18,0)").IsRequired();

                entity.HasData(
                    new TaiKhoan { STK = "1111111746", TenNH = "VCB - Ngân hàng TMCP Ngoại thương Việt Nam", SoDuDauKy = 200 },
                    new TaiKhoan { STK = "1111111812", TenNH = "VietinBank-Ngân hàng TMCP Công Thương Việt Nam", SoDuDauKy = 100 }
                );
            });

            modelBuilder.Entity<GiaoDich>(entity =>
            {
                entity.ToTable("GiaoDich");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.SoTien).IsRequired();
                entity.Property(e => e.NoiDung).HasMaxLength(255).IsRequired(false);
                entity.Property(e => e.STK).HasMaxLength(10).IsRequired();

                entity.HasOne(e => e.TaiKhoan)
                      .WithMany(t => t.GiaoDiches)
                      .HasForeignKey(e => e.STK)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasData(
                    new GiaoDich { Id = 1, SoTien = 100, NoiDung = "Ủng hộ miền trung", STK = "1111111746" },
                    new GiaoDich { Id = 2, SoTien = -50, NoiDung = "Rút chi tiền đợt 1", STK = "1111111746" },
                    new GiaoDich { Id = 3, SoTien = 120, NoiDung = "ủng hộ miền trung", STK = "1111111746" },
                    new GiaoDich { Id = 4, SoTien = 80, NoiDung = "ủng hộ miền trung 812", STK = "1111111812" },
                    new GiaoDich { Id = 5, SoTien = 180, NoiDung = "ủng hộ miền trung tk812", STK = "1111111812" }
                );
            });
        }
    }
}