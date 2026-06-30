using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Leafy.Models;

namespace Leafy.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for all 29 custom tables
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<VariantAttribute> VariantAttributes { get; set; }
        public DbSet<VariantAttributeValue> VariantAttributeValues { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<PlantDetail> PlantDetails { get; set; }
        public DbSet<ProductTag> ProductTags { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<PromotionProduct> PromotionProducts { get; set; }
        public DbSet<PromotionCategory> PromotionCategories { get; set; }
        public DbSet<ProductVariantValue> ProductVariantValues { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Depot> Depots { get; set; }
        public DbSet<DepotStock> DepotStocks { get; set; }
        public DbSet<UserAddress> UserAddresses { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<CouponUsage> CouponUsages { get; set; }
        public DbSet<StockLog> StockLogs { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map Identity User to [User] table
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable("User");
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Role).HasMaxLength(50);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            // ===== Category =====
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Category");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            // ===== Supplier =====
            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.ToTable("Supplier");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            // ===== Tag =====
            modelBuilder.Entity<Tag>(entity =>
            {
                entity.ToTable("Tag");
                entity.HasIndex(e => e.Name).IsUnique();
                entity.HasIndex(e => e.Slug).IsUnique();
            });

            // ===== VariantAttribute =====
            modelBuilder.Entity<VariantAttribute>(entity =>
            {
                entity.ToTable("VariantAttribute");
                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.DisplayOrder).HasDefaultValue(0);
            });

            // ===== VariantAttributeValue =====
            modelBuilder.Entity<VariantAttributeValue>(entity =>
            {
                entity.ToTable("VariantAttributeValue");
                entity.Property(e => e.DisplayOrder).HasDefaultValue(0);

                entity.HasOne(e => e.VariantAttribute)
                    .WithMany(va => va.VariantAttributeValues)
                    .HasForeignKey(e => e.AttributeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Product =====
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Product");
                entity.HasIndex(e => e.Slug).IsUnique();
                entity.Property(e => e.BasePrice).HasColumnType("decimal(18,0)");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.IsFeatured).HasDefaultValue(false);

                // Indexes
                entity.HasIndex(e => e.CategoryId);
                entity.HasIndex(e => e.SupplierId);
                entity.HasIndex(e => new { e.IsActive, e.IsFeatured });

                entity.HasOne(e => e.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Supplier)
                    .WithMany(s => s.Products)
                    .HasForeignKey(e => e.SupplierId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ===== PlantDetail =====
            modelBuilder.Entity<PlantDetail>(entity =>
            {
                entity.ToTable("PlantDetail");
                entity.HasIndex(e => e.ProductId).IsUnique();

                entity.Property(e => e.HeightMin).HasColumnType("decimal(5,1)");
                entity.Property(e => e.HeightMax).HasColumnType("decimal(5,1)");
                entity.Property(e => e.PotDiameter).HasColumnType("decimal(5,1)");
                entity.Property(e => e.WeightKg).HasColumnType("decimal(5,2)");
                entity.Property(e => e.IsToxic).HasDefaultValue(false);
                entity.Property(e => e.IsPetFriendly).HasDefaultValue(true);

                entity.HasOne(e => e.Product)
                    .WithOne(p => p.PlantDetail)
                    .HasForeignKey<PlantDetail>(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== ProductTag =====
            modelBuilder.Entity<ProductTag>(entity =>
            {
                entity.ToTable("ProductTag");
                entity.HasIndex(e => new { e.ProductId, e.TagId }).IsUnique();

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.ProductTags)
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Tag)
                    .WithMany(t => t.ProductTags)
                    .HasForeignKey(e => e.TagId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== ProductVariant =====
            modelBuilder.Entity<ProductVariant>(entity =>
            {
                entity.ToTable("ProductVariant");
                entity.HasIndex(e => e.SKU).IsUnique();
                entity.Property(e => e.Price).HasColumnType("decimal(18,0)");
                entity.Property(e => e.DiscountPrice).HasColumnType("decimal(18,0)");
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.ProductVariants)
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== ProductVariantValue =====
            modelBuilder.Entity<ProductVariantValue>(entity =>
            {
                entity.ToTable("ProductVariantValue");
                entity.HasIndex(e => new { e.VariantId, e.AttributeId }).IsUnique();

                entity.HasOne(e => e.ProductVariant)
                    .WithMany(pv => pv.ProductVariantValues)
                    .HasForeignKey(e => e.VariantId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.VariantAttribute)
                    .WithMany(va => va.ProductVariantValues)
                    .HasForeignKey(e => e.AttributeId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.VariantAttributeValue)
                    .WithMany(vav => vav.ProductVariantValues)
                    .HasForeignKey(e => e.ValueId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== ProductImage =====
            modelBuilder.Entity<ProductImage>(entity =>
            {
                entity.ToTable("ProductImage");
                entity.Property(e => e.IsMain).HasDefaultValue(false);
                entity.Property(e => e.DisplayOrder).HasDefaultValue(0);

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.ProductImages)
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.ProductVariant)
                    .WithMany(pv => pv.ProductImages)
                    .HasForeignKey(e => e.VariantId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Depot =====
            modelBuilder.Entity<Depot>(entity =>
            {
                entity.ToTable("Depot");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            // ===== DepotStock =====
            modelBuilder.Entity<DepotStock>(entity =>
            {
                entity.ToTable("DepotStock");
                entity.HasIndex(e => new { e.DepotId, e.VariantId }).IsUnique();
                entity.Property(e => e.StockQuantity).HasDefaultValue(0);
                entity.Property(e => e.ReservedQty).HasDefaultValue(0);
                entity.Property(e => e.MinStockAlert).HasDefaultValue(5);

                // Persisted computed column AvailableQty = StockQuantity - ReservedQty
                entity.Property(e => e.AvailableQty)
                    .HasComputedColumnSql("[StockQuantity] - [ReservedQty]", stored: true);

                entity.HasIndex(e => e.VariantId);

                entity.HasOne(e => e.Depot)
                    .WithMany(d => d.DepotStocks)
                    .HasForeignKey(e => e.DepotId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ProductVariant)
                    .WithMany(pv => pv.DepotStocks)
                    .HasForeignKey(e => e.VariantId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== UserAddress =====
            modelBuilder.Entity<UserAddress>(entity =>
            {
                entity.ToTable("UserAddress");
                entity.Property(e => e.IsDefault).HasDefaultValue(false);
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);

                entity.HasIndex(e => e.UserId);

                entity.HasOne(e => e.User)
                    .WithMany(u => u.UserAddresses)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Cart =====
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.ToTable("Cart");
                entity.HasIndex(e => e.UserId).IsUnique();

                entity.HasOne(e => e.User)
                    .WithOne(u => u.Cart)
                    .HasForeignKey<Cart>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== CartItem =====
            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.ToTable("CartItem");
                entity.HasIndex(e => new { e.CartId, e.VariantId }).IsUnique();

                entity.HasIndex(e => e.VariantId);

                entity.HasOne(e => e.Cart)
                    .WithMany(c => c.CartItems)
                    .HasForeignKey(e => e.CartId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.ProductVariant)
                    .WithMany(pv => pv.CartItems)
                    .HasForeignKey(e => e.VariantId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Order =====
            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Order");
                entity.HasIndex(e => e.OrderCode).IsUnique();
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,0)");
                entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18,0)").HasDefaultValue(0);
                entity.Property(e => e.ShippingFee).HasColumnType("decimal(18,0)").HasDefaultValue(0);

                // Persisted computed column FinalAmount = TotalAmount - DiscountAmount + ShippingFee
                entity.Property(e => e.FinalAmount)
                    .HasColumnType("decimal(18,0)")
                    .HasComputedColumnSql("[TotalAmount] - [DiscountAmount] + [ShippingFee]", stored: true);

                entity.Property(e => e.Status).HasDefaultValue("Pending");
                entity.Property(e => e.PaymentMethod).HasDefaultValue("COD");
                entity.Property(e => e.PaymentStatus).HasDefaultValue("Unpaid");

                // Indexes
                entity.HasIndex(e => new { e.UserId, e.Status });
                entity.HasIndex(e => e.CreatedAt); // Descending index config via EF can be done but usually we do it on DB, standard index works.

                entity.HasOne(e => e.User)
                    .WithMany(u => u.Orders)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.UserAddress)
                    .WithMany(ua => ua.Orders)
                    .HasForeignKey(e => e.AddressId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Coupon)
                    .WithMany(c => c.Orders)
                    .HasForeignKey(e => e.CouponId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Promotion)
                    .WithMany(p => p.Orders)
                    .HasForeignKey(e => e.PromotionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== OrderDetail =====
            modelBuilder.Entity<OrderDetail>(entity =>
            {
                entity.ToTable("OrderDetail");
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,0)");
                entity.Property(e => e.DiscountPrice).HasColumnType("decimal(18,0)");

                // Persisted computed column SubTotal = Quantity * ISNULL(DiscountPrice, UnitPrice)
                entity.Property(e => e.SubTotal)
                    .HasColumnType("decimal(18,0)")
                    .HasComputedColumnSql("[Quantity] * isNull([DiscountPrice], [UnitPrice])", stored: true);

                entity.HasIndex(e => e.OrderId);
                entity.HasIndex(e => e.VariantId);

                entity.HasOne(e => e.Order)
                    .WithMany(o => o.OrderDetails)
                    .HasForeignKey(e => e.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.ProductVariant)
                    .WithMany(pv => pv.OrderDetails)
                    .HasForeignKey(e => e.VariantId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== OrderStatusHistory =====
            modelBuilder.Entity<OrderStatusHistory>(entity =>
            {
                entity.ToTable("OrderStatusHistory");

                entity.HasOne(e => e.Order)
                    .WithMany(o => o.OrderStatusHistories)
                    .HasForeignKey(e => e.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.User)
                    .WithMany(u => u.OrderStatusHistories)
                    .HasForeignKey(e => e.ChangedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Payment =====
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("Payment");
                entity.Property(e => e.Amount).HasColumnType("decimal(18,0)");

                entity.HasOne(e => e.Order)
                    .WithMany(o => o.Payments)
                    .HasForeignKey(e => e.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Review =====
            modelBuilder.Entity<Review>(entity =>
            {
                entity.ToTable("Review");
                entity.HasIndex(e => e.OrderDetailId).IsUnique();
                entity.Property(e => e.Rating).HasColumnType("decimal(3,1)");
                entity.Property(e => e.IsApproved).HasDefaultValue(false);

                // Indexes
                entity.HasIndex(e => new { e.ProductId, e.IsApproved });

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.Reviews)
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ProductVariant)
                    .WithMany(pv => pv.Reviews)
                    .HasForeignKey(e => e.VariantId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.User)
                    .WithMany(u => u.Reviews)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.OrderDetail)
                    .WithOne(od => od.Review)
                    .HasForeignKey<Review>(e => e.OrderDetailId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== CouponUsage =====
            modelBuilder.Entity<CouponUsage>(entity =>
            {
                entity.ToTable("CouponUsage");
                entity.HasIndex(e => new { e.CouponId, e.OrderId }).IsUnique();

                // Index
                entity.HasIndex(e => new { e.CouponId, e.UserId });

                entity.HasOne(e => e.Coupon)
                    .WithMany(c => c.CouponUsages)
                    .HasForeignKey(e => e.CouponId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.User)
                    .WithMany(u => u.CouponUsages)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Order)
                    .WithMany(o => o.CouponUsages)
                    .HasForeignKey(e => e.OrderId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== StockLog =====
            modelBuilder.Entity<StockLog>(entity =>
            {
                entity.ToTable("StockLog");

                entity.HasIndex(e => e.VariantId); // Index for VariantId & CreatedAt sorted order can be done manually in DB script, EF creates simple index.

                entity.HasOne(e => e.ProductVariant)
                    .WithMany(pv => pv.StockLogs)
                    .HasForeignKey(e => e.VariantId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Supplier)
                    .WithMany(s => s.StockLogs)
                    .HasForeignKey(e => e.SupplierId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Depot)
                    .WithMany(d => d.StockLogs)
                    .HasForeignKey(e => e.DepotId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Order)
                    .WithMany(o => o.StockLogs)
                    .HasForeignKey(e => e.OrderId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.User)
                    .WithMany(u => u.StockLogs)
                    .HasForeignKey(e => e.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== Promotion =====
            modelBuilder.Entity<Promotion>(entity =>
            {
                entity.ToTable("Promotion");
                entity.Property(e => e.DiscountValue).HasColumnType("decimal(18,0)");
                entity.Property(e => e.MinOrderAmount).HasColumnType("decimal(18,0)").HasDefaultValue(0);
                entity.Property(e => e.MaxDiscountAmount).HasColumnType("decimal(18,0)");
                entity.Property(e => e.Priority).HasDefaultValue(0);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            // ===== PromotionProduct =====
            modelBuilder.Entity<PromotionProduct>(entity =>
            {
                entity.ToTable("PromotionProduct");
                entity.HasIndex(e => new { e.PromotionId, e.ProductId }).IsUnique();

                entity.HasIndex(e => e.ProductId);

                entity.HasOne(e => e.Promotion)
                    .WithMany(p => p.PromotionProducts)
                    .HasForeignKey(e => e.PromotionId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.PromotionProducts)
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== PromotionCategory =====
            modelBuilder.Entity<PromotionCategory>(entity =>
            {
                entity.ToTable("PromotionCategory");
                entity.HasIndex(e => new { e.PromotionId, e.CategoryId }).IsUnique();

                entity.HasIndex(e => e.CategoryId);

                entity.HasOne(e => e.Promotion)
                    .WithMany(p => p.PromotionCategories)
                    .HasForeignKey(e => e.PromotionId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Category)
                    .WithMany(c => c.PromotionCategories)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Coupon =====
            modelBuilder.Entity<Coupon>(entity =>
            {
                entity.ToTable("Coupon");
                entity.HasIndex(e => e.Code).IsUnique();
                entity.Property(e => e.DiscountValue).HasColumnType("decimal(18,0)");
                entity.Property(e => e.MinOrderAmount).HasColumnType("decimal(18,0)").HasDefaultValue(0);
                entity.Property(e => e.MaxDiscountAmount).HasColumnType("decimal(18,0)");
                entity.Property(e => e.CurrentUsage).HasDefaultValue(0);
                entity.Property(e => e.MaxUsagePerUser).HasDefaultValue(1);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            // ===== ActivityLog =====
            modelBuilder.Entity<ActivityLog>(entity =>
            {
                entity.ToTable("ActivityLog");

                entity.HasIndex(e => e.AdminId); // sorted index via DB, simple index here.

                entity.HasOne(e => e.User)
                    .WithMany(u => u.ActivityLogs)
                    .HasForeignKey(e => e.AdminId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Notification =====
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.ToTable("Notification");
                entity.Property(e => e.IsRead).HasDefaultValue(false);

                entity.HasIndex(e => new { e.UserId, e.IsRead });

                entity.HasOne(e => e.User)
                    .WithMany(u => u.Notifications)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
