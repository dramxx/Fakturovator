using Microsoft.EntityFrameworkCore;
using Fakturovator.API.Models;

namespace Fakturovator.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Company>(entity =>
            {
                entity.ToTable("companies");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.BusinessName).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasIndex(e => new { e.UserId, e.BusinessName });
            });

            modelBuilder.Entity<Client>(entity =>
            {
                entity.ToTable("clients");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.BusinessName).IsRequired();
                entity.Property(e => e.DefaultCurrency).HasDefaultValue("EUR");
                entity.Property(e => e.TotalDiscountPercent).HasPrecision(5, 2);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasIndex(e => new { e.UserId, e.BusinessName });
            });

            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.ToTable("invoices");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.UserId, e.InvoiceNumber }).IsUnique();
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.SupplierCompanyId);
                entity.HasIndex(e => e.CustomerClientId);
                entity.HasIndex(e => new { e.UserId, e.DateOfIssue });
                entity.HasOne(e => e.SupplierCompany)
                    .WithMany()
                    .HasForeignKey(e => e.SupplierCompanyId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.CustomerClient)
                    .WithMany()
                    .HasForeignKey(e => e.CustomerClientId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<InvoiceItem>(entity =>
            {
                entity.ToTable("invoice_items");
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Invoice)
                    .WithMany(i => i.Items)
                    .HasForeignKey(e => e.InvoiceId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Email).IsRequired();
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });
        }
    }
}
