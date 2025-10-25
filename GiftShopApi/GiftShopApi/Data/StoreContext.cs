using GiftShopApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace GiftShopApi.Data
{
    public class StoreContext : DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options) : base(options)
        {
        }

        // Svaki DbSet<T> predstavlja jednu tabelu u bazi podataka
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Entities.Product>()
                .Property(p => p.Cena).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Entities.OrderItem>()
                .Property(oi => oi.CenaPoKomadu).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Entities.Order>()
                .Property(o => o.UkupnaCena).HasColumnType("decimal(18,2)");

            // indeksi
            modelBuilder.Entity<Entities.Product>().HasIndex(p => p.Naziv);
            modelBuilder.Entity<Entities.Order>().HasIndex(o => new { o.KorisnikId, o.DatumKreiranja });

            // relacije i cascade gde ima smisla
            modelBuilder.Entity<Entities.CartItem>()
                .HasOne(ci => ci.Korpa)
                .WithMany(c => c.StavkeKorpe)
                .HasForeignKey(ci => ci.KorpaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Entities.OrderItem>()
                .HasOne(oi => oi.Proizvod)
                .WithMany() // read-only sa strane proizvoda
                .HasForeignKey(oi => oi.ProizvodId)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}