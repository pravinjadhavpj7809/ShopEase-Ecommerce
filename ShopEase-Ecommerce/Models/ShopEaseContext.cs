using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace ShopEase_Ecommerce.Models
{
    public partial class ShopEaseContext : DbContext
    {
        public ShopEaseContext()
        {
        }

        public ShopEaseContext(DbContextOptions<ShopEaseContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Cart> Carts { get; set; } = null!;
        public virtual DbSet<Category> Categories { get; set; } = null!;
        public virtual DbSet<Order> Orders { get; set; } = null!;
        public virtual DbSet<Product> Products { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("server=LAPTOP-EC9MVAUQ\\SQLEXPRESS;database=ShopEase; trusted_connection=true;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.HasKey(e => e.CId)
                    .HasName("PK__Cart__A9FAE80AFDD69F93");

                entity.ToTable("Cart");

                entity.Property(e => e.CId).HasColumnName("C_id");

                entity.Property(e => e.CDate)
                    .HasColumnType("date")
                    .HasColumnName("C_Date");

                entity.Property(e => e.CProId).HasColumnName("C_ProId");

                entity.Property(e => e.CProImage).HasColumnName("C_ProImage");

                entity.Property(e => e.CProductName)
                    .HasMaxLength(20)
                    .HasColumnName("C_productName");

                entity.Property(e => e.CUserId).HasColumnName("C_UserId");

                entity.Property(e => e.CartProFk).HasColumnName("Cart_Pro_FK");

                entity.Property(e => e.CartUsrFk).HasColumnName("Cart_Usr_FK");

                entity.Property(e => e.Price).HasColumnName("price");

                entity.HasOne(d => d.CartProFkNavigation)
                    .WithMany(p => p.Carts)
                    .HasForeignKey(d => d.CartProFk)
                    .HasConstraintName("FK__Cart__Cart_Pro_F__5441852A");

                entity.HasOne(d => d.CartUsrFkNavigation)
                    .WithMany(p => p.Carts)
                    .HasForeignKey(d => d.CartUsrFk)
                    .HasConstraintName("FK__Cart__Cart_Usr_F__534D60F1");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.CId)
                    .HasName("PK__Category__A9FAE80AD735A2C5");

                entity.ToTable("Category");

                entity.HasIndex(e => e.CName, "UQ__Category__3006C736F87998DB")
                    .IsUnique();

                entity.Property(e => e.CId).HasColumnName("C_id");

                entity.Property(e => e.CName)
                    .HasMaxLength(30)
                    .HasColumnName("C_Name");
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.OId)
                    .HasName("PK__Orders__5AA8081065A7187C");

                entity.Property(e => e.OId).HasColumnName("O_id");

                entity.Property(e => e.OAddress)
                    .HasMaxLength(30)
                    .HasColumnName("O_address");

                entity.Property(e => e.OFkp).HasColumnName("O_FKP");

                entity.Property(e => e.OFku).HasColumnName("O_FKU");

                entity.Property(e => e.OProductId).HasColumnName("O_productId");

                entity.Property(e => e.OProductName)
                    .HasMaxLength(20)
                    .HasColumnName("O_productName");

                entity.Property(e => e.OTotalAmount).HasColumnName("O_TotalAmount");

                entity.Property(e => e.OUserId).HasColumnName("O_UserId");

                entity.Property(e => e.OrderDate).HasColumnType("datetime");

                entity.HasOne(d => d.OFkpNavigation)
                    .WithMany(p => p.Orders)
                    .HasForeignKey(d => d.OFkp)
                    .HasConstraintName("FK__Orders__O_FKP__5DCAEF64");

                entity.HasOne(d => d.OFkuNavigation)
                    .WithMany(p => p.Orders)
                    .HasForeignKey(d => d.OFku)
                    .HasConstraintName("FK__Orders__O_FKU__5CD6CB2B");
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.PId)
                    .HasName("PK__Product__A3410E4F866013A2");

                entity.ToTable("Product");

                entity.Property(e => e.PId).HasColumnName("P_id");

                entity.Property(e => e.PDescription)
                    .HasMaxLength(20)
                    .HasColumnName("P_Description");

                entity.Property(e => e.PName)
                    .HasMaxLength(20)
                    .HasColumnName("P_Name");

                entity.Property(e => e.PPrice).HasColumnName("P_Price");

                entity.Property(e => e.ProFk).HasColumnName("Pro_FK");

                entity.HasOne(d => d.ProFkNavigation)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.ProFk)
                    .HasConstraintName("FK__Product__Pro_FK__5070F446");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UId)
                    .HasName("PK__Users__5A396513B5464320");

                entity.HasIndex(e => e.UEmail, "UQ__Users__C46756DAE73CC520")
                    .IsUnique();

                entity.Property(e => e.UId).HasColumnName("U_id");

                entity.Property(e => e.Gender).HasMaxLength(10);

                entity.Property(e => e.UConfirmPassword)
                    .HasMaxLength(20)
                    .HasColumnName("U_ConfirmPassword");

                entity.Property(e => e.UEmail)
                    .HasMaxLength(50)
                    .HasColumnName("U_EMail");

                entity.Property(e => e.UFirstName)
                    .HasMaxLength(50)
                    .HasColumnName("U_FirstName");

                entity.Property(e => e.ULastName)
                    .HasMaxLength(100)
                    .HasColumnName("U_LastName");

                entity.Property(e => e.UPassword)
                    .HasMaxLength(20)
                    .HasColumnName("U_Password");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
