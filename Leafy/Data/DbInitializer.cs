using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Leafy.Models;

namespace Leafy.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Sử dụng Migrate() để tự động áp dụng các Migration tạo bảng (như InitialCreate) 
            // thay vì EnsureCreated() chỉ tạo DB trống nếu file chưa tồn tại.
            context.Database.Migrate();

            // ===== 1. Seed Roles =====
            string[] roles = { "Admin", "Staff", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // ===== 2. Seed Admin User =====
            ApplicationUser? adminUser = await userManager.FindByEmailAsync("admin@leafy.vn");
            if (adminUser == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin@leafy.vn",
                    Email = "admin@leafy.vn",
                    FullName = "Quản Trị Viên Leafy",
                    PhoneNumber = "0901234567",
                    EmailConfirmed = true,
                    Role = "Admin",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
                adminUser = admin;
            }

            // ===== 3. Seed Test Users =====
            ApplicationUser? customer1 = await userManager.FindByEmailAsync("user1@leafy.vn");
            if (customer1 == null)
            {
                var user = new ApplicationUser
                {
                    UserName = "user1@leafy.vn",
                    Email = "user1@leafy.vn",
                    FullName = "Nguyễn Văn An",
                    PhoneNumber = "0912345678",
                    EmailConfirmed = true,
                    Role = "Customer",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(user, "User@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Customer");
                }
                customer1 = user;
            }

            ApplicationUser? customer2 = await userManager.FindByEmailAsync("user2@leafy.vn");
            if (customer2 == null)
            {
                var user = new ApplicationUser
                {
                    UserName = "user2@leafy.vn",
                    Email = "user2@leafy.vn",
                    FullName = "Trần Thị Bích",
                    PhoneNumber = "0923456789",
                    EmailConfirmed = true,
                    Role = "Customer",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(user, "User@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Customer");
                }
                customer2 = user;
            }

            // ===== 4. Seed User Address =====
            if (!context.UserAddresses.Any() && customer1 != null && customer2 != null)
            {
                var addresses = new List<UserAddress>
                {
                    new UserAddress
                    {
                        UserId = customer1.Id,
                        ReceiverName = "Nguyễn Văn An",
                        PhoneNumber = "0912345678",
                        Province = "TP. Hồ Chí Minh",
                        District = "Quận 3",
                        Ward = "Phường Võ Thị Sáu",
                        Street = "456 Lê Lợi",
                        IsDefault = true
                    },
                    new UserAddress
                    {
                        UserId = customer2.Id,
                        ReceiverName = "Trần Thị Bích",
                        PhoneNumber = "0923456789",
                        Province = "TP. Hồ Chí Minh",
                        District = "Quận 5",
                        Ward = "Phường 2",
                        Street = "789 Trần Hưng Đạo",
                        IsDefault = true
                    }
                };
                context.UserAddresses.AddRange(addresses);
                await context.SaveChangesAsync();
            }

            // ===== 5. Seed Tags =====
            if (!context.Tags.Any())
            {
                var tags = new List<Tag>
                {
                    new Tag { Name = "Phong thủy", Slug = "phong-thuy", Color = "#FF5733" },
                    new Tag { Name = "Lọc không khí", Slug = "loc-khong-khi", Color = "#28A745" },
                    new Tag { Name = "Dễ chăm sóc", Slug = "de-cham-soc", Color = "#007BFF" },
                    new Tag { Name = "Quà tặng", Slug = "qua-tang", Color = "#E83E8C" }
                };
                context.Tags.AddRange(tags);
                await context.SaveChangesAsync();
            }

            // ===== 6. Seed Variant Attributes & Values =====
            if (!context.VariantAttributes.Any())
            {
                var sizeAttr = new VariantAttribute { Name = "size", DisplayName = "Kích thước", DisplayOrder = 1 };
                var colorAttr = new VariantAttribute { Name = "color", DisplayName = "Màu sắc chậu", DisplayOrder = 2 };

                context.VariantAttributes.AddRange(sizeAttr, colorAttr);
                await context.SaveChangesAsync();

                var sizeValues = new List<VariantAttributeValue>
                {
                    new VariantAttributeValue { AttributeId = sizeAttr.AttributeId, Value = "S", DisplayValue = "Nhỏ (S)", DisplayOrder = 1 },
                    new VariantAttributeValue { AttributeId = sizeAttr.AttributeId, Value = "M", DisplayValue = "Vừa (M)", DisplayOrder = 2 },
                    new VariantAttributeValue { AttributeId = sizeAttr.AttributeId, Value = "L", DisplayValue = "Lớn (L)", DisplayOrder = 3 }
                };

                var colorValues = new List<VariantAttributeValue>
                {
                    new VariantAttributeValue { AttributeId = colorAttr.AttributeId, Value = "white", DisplayValue = "Chậu Trắng", ColorHex = "#FFFFFF", DisplayOrder = 1 },
                    new VariantAttributeValue { AttributeId = colorAttr.AttributeId, Value = "terracotta", DisplayValue = "Chậu Đất Nung", ColorHex = "#D27D2D", DisplayOrder = 2 },
                    new VariantAttributeValue { AttributeId = colorAttr.AttributeId, Value = "black", DisplayValue = "Chậu Đen", ColorHex = "#000000", DisplayOrder = 3 }
                };

                context.VariantAttributeValues.AddRange(sizeValues);
                context.VariantAttributeValues.AddRange(colorValues);
                await context.SaveChangesAsync();
            }

            // ===== 7. Seed Suppliers =====
            if (!context.Suppliers.Any())
            {
                var suppliers = new List<Supplier>
                {
                    new Supplier { Name = "Vườn Xanh Sài Gòn", ContactEmail = "vuonxanh@gmail.com", PhoneNumber = "0281234567", Address = "Quận 12, TP.HCM", IsActive = true },
                    new Supplier { Name = "Cây Cảnh Đà Lạt", ContactEmail = "caycanhdl@gmail.com", PhoneNumber = "0632345678", Address = "TP. Đà Lạt, Lâm Đồng", IsActive = true }
                };
                context.Suppliers.AddRange(suppliers);
                await context.SaveChangesAsync();
            }

            // ===== 8. Seed Categories =====
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Cây để bàn", Description = "Các loại cây nhỏ phù hợp đặt trên bàn làm việc", ImageUrl = "/images/categories/cay-de-ban.jpg", IsActive = true },
                    new Category { Name = "Cây treo", Description = "Cây treo trang trí ban công, cửa sổ", ImageUrl = "/images/categories/cay-treo.jpg", IsActive = true },
                    new Category { Name = "Sen đá & Xương rồng", Description = "Bộ sưu tập sen đá, xương rồng mini", ImageUrl = "/images/categories/sen-da.jpg", IsActive = true },
                    new Category { Name = "Cây phong thủy", Description = "Cây cảnh mang ý nghĩa tài lộc, may mắn", ImageUrl = "/images/categories/cay-phong-thuy.jpg", IsActive = true }
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            // ===== 9. Seed Depots =====
            if (!context.Depots.Any())
            {
                var depots = new List<Depot>
                {
                    new Depot { Name = "Kho Trung Tâm Quận 1", Address = "123 Lê Lợi, Quận 1, TP.HCM", PhoneNumber = "0289999888", ManagerName = "Trần Thanh Sơn", IsActive = true },
                    new Depot { Name = "Kho Phụ Thủ Đức", Address = "45 Đường số 9, Thủ Đức, TP.HCM", PhoneNumber = "0289999777", ManagerName = "Lê Hồng Hải", IsActive = true }
                };
                context.Depots.AddRange(depots);
                await context.SaveChangesAsync();
            }

            // ===== 10. Seed Products & PlantDetails & ProductVariants & Stocks =====
            if (!context.Products.Any())
            {
                var categoryList = context.Categories.ToList();
                var supplierList = context.Suppliers.ToList();
                var tagList = context.Tags.ToList();
                var sizeAttrVal = context.VariantAttributeValues.Where(v => v.VariantAttribute!.Name == "size").ToList();
                var colorAttrVal = context.VariantAttributeValues.Where(v => v.VariantAttribute!.Name == "color").ToList();
                var depotList = context.Depots.ToList();

                // Product 1: Kim Tiền
                var p1 = new Product
                {
                    CategoryId = categoryList[0].CategoryId,
                    SupplierId = supplierList[0].SupplierId,
                    Name = "Cây Kim Tiền",
                    Description = "Cây kim tiền để bàn, mang ý nghĩa tài lộc. Cây dễ chăm sóc, phù hợp với không gian văn phòng.",
                    BasePrice = 120000,
                    Slug = "cay-kim-tien",
                    CareLevel = "Easy",
                    IsActive = true,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow
                };
                context.Products.Add(p1);
                await context.SaveChangesAsync();

                // PlantDetail 1
                var pd1 = new PlantDetail
                {
                    ProductId = p1.ProductId,
                    LightRequirement = "Medium",
                    WaterFrequency = "Weekly",
                    SoilType = "Đất thoát nước tốt",
                    HumidityLevel = "Medium",
                    Temperature = "18-28°C",
                    IsToxic = true,
                    IsPetFriendly = false,
                    NativeName = "Cây Kim Phát Tài",
                    ScientificName = "Zamioculcas zamiifolia",
                    Family = "Araceae",
                    Origin = "Đông Phi",
                    HeightMin = 20,
                    HeightMax = 45,
                    PotDiameter = 15,
                    WeightKg = 1.2m,
                    PotMaterial = "Ceramic",
                    PotColor = "Trắng"
                };
                context.PlantDetails.Add(pd1);

                // ProductTag 1
                context.ProductTags.Add(new ProductTag { ProductId = p1.ProductId, TagId = tagList[0].TagId });
                context.ProductTags.Add(new ProductTag { ProductId = p1.ProductId, TagId = tagList[1].TagId });

                // ProductVariants for Kim Tiền
                // Variant 1: Size S, Chậu Trắng
                var v1 = new ProductVariant
                {
                    ProductId = p1.ProductId,
                    SKU = "KIMTIEN-S-WHT",
                    Price = 100000,
                    DiscountPrice = 90000,
                    ImageUrl = "/images/products/kim-tien-s-wht.jpg",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                // Variant 2: Size M, Chậu Đất Nung
                var v2 = new ProductVariant
                {
                    ProductId = p1.ProductId,
                    SKU = "KIMTIEN-M-TER",
                    Price = 150000,
                    ImageUrl = "/images/products/kim-tien-m-ter.jpg",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                context.ProductVariants.AddRange(v1, v2);
                await context.SaveChangesAsync();

                // Variant values mapping
                context.ProductVariantValues.Add(new ProductVariantValue { VariantId = v1.VariantId, AttributeId = sizeAttrVal[0].AttributeId, ValueId = sizeAttrVal[0].ValueId }); // S
                context.ProductVariantValues.Add(new ProductVariantValue { VariantId = v1.VariantId, AttributeId = colorAttrVal[0].AttributeId, ValueId = colorAttrVal[0].ValueId }); // white

                context.ProductVariantValues.Add(new ProductVariantValue { VariantId = v2.VariantId, AttributeId = sizeAttrVal[1].AttributeId, ValueId = sizeAttrVal[1].ValueId }); // M
                context.ProductVariantValues.Add(new ProductVariantValue { VariantId = v2.VariantId, AttributeId = colorAttrVal[1].AttributeId, ValueId = colorAttrVal[1].ValueId }); // terracotta

                // Product Images
                context.ProductImages.Add(new ProductImage { ProductId = p1.ProductId, VariantId = v1.VariantId, ImageUrl = "/images/products/kim-tien-s-wht.jpg", IsMain = true, DisplayOrder = 1 });
                context.ProductImages.Add(new ProductImage { ProductId = p1.ProductId, VariantId = v2.VariantId, ImageUrl = "/images/products/kim-tien-m-ter.jpg", IsMain = true, DisplayOrder = 1 });

                // Stocks in Depots
                context.DepotStocks.Add(new DepotStock { DepotId = depotList[0].DepotId, VariantId = v1.VariantId, StockQuantity = 30, ReservedQty = 2, MinStockAlert = 5 });
                context.DepotStocks.Add(new DepotStock { DepotId = depotList[1].DepotId, VariantId = v1.VariantId, StockQuantity = 20, ReservedQty = 0, MinStockAlert = 5 });
                context.DepotStocks.Add(new DepotStock { DepotId = depotList[0].DepotId, VariantId = v2.VariantId, StockQuantity = 15, ReservedQty = 1, MinStockAlert = 3 });

                // Product 2: Lưỡi Hổ
                var p2 = new Product
                {
                    CategoryId = categoryList[0].CategoryId,
                    SupplierId = supplierList[1].SupplierId,
                    Name = "Cây Lưỡi Hổ",
                    Description = "Cây lưỡi hổ mini thanh lọc không khí, dễ sống, ít cần tưới nước.",
                    BasePrice = 85000,
                    Slug = "cay-luoi-ho",
                    CareLevel = "Easy",
                    IsActive = true,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow
                };
                context.Products.Add(p2);
                await context.SaveChangesAsync();

                var pd2 = new PlantDetail
                {
                    ProductId = p2.ProductId,
                    LightRequirement = "Low",
                    WaterFrequency = "Bi-weekly",
                    SoilType = "Cát sỏi thoát nước tốt",
                    HumidityLevel = "Low",
                    Temperature = "15-32°C",
                    IsToxic = true,
                    IsPetFriendly = false,
                    NativeName = "Hổ vĩ",
                    ScientificName = "Sansevieria trifasciata",
                    Family = "Asparagaceae",
                    Origin = "Tây Phi",
                    HeightMin = 15,
                    HeightMax = 30,
                    PotDiameter = 12,
                    WeightKg = 0.8m,
                    PotMaterial = "Plastic",
                    PotColor = "Đen"
                };
                context.PlantDetails.Add(pd2);

                context.ProductTags.Add(new ProductTag { ProductId = p2.ProductId, TagId = tagList[1].TagId });
                context.ProductTags.Add(new ProductTag { ProductId = p2.ProductId, TagId = tagList[2].TagId });

                var v3 = new ProductVariant
                {
                    ProductId = p2.ProductId,
                    SKU = "LUOIHO-S-BLK",
                    Price = 80000,
                    ImageUrl = "/images/products/luoi-ho-s-blk.jpg",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                context.ProductVariants.Add(v3);
                await context.SaveChangesAsync();

                context.ProductVariantValues.Add(new ProductVariantValue { VariantId = v3.VariantId, AttributeId = sizeAttrVal[0].AttributeId, ValueId = sizeAttrVal[0].ValueId }); // S
                context.ProductVariantValues.Add(new ProductVariantValue { VariantId = v3.VariantId, AttributeId = colorAttrVal[2].AttributeId, ValueId = colorAttrVal[2].ValueId }); // black

                context.ProductImages.Add(new ProductImage { ProductId = p2.ProductId, VariantId = v3.VariantId, ImageUrl = "/images/products/luoi-ho-s-blk.jpg", IsMain = true });
                context.DepotStocks.Add(new DepotStock { DepotId = depotList[0].DepotId, VariantId = v3.VariantId, StockQuantity = 50, ReservedQty = 0 });

                await context.SaveChangesAsync();
            }

            // ===== 11. Seed Coupons =====
            if (!context.Coupons.Any())
            {
                var coupons = new List<Coupon>
                {
                    new Coupon
                    {
                        Code = "WELCOME10",
                        Description = "Giảm 10% cho khách hàng mới",
                        DiscountType = "Percent",
                        DiscountValue = 10,
                        MinOrderAmount = 100000,
                        MaxDiscountAmount = 50000,
                        MaxUsage = 100,
                        CurrentUsage = 0,
                        StartDate = DateTime.UtcNow,
                        EndDate = DateTime.UtcNow.AddMonths(3),
                        IsActive = true
                    },
                    new Coupon
                    {
                        Code = "FREESHIP",
                        Description = "Miễn phí vận chuyển 30k",
                        DiscountType = "Amount",
                        DiscountValue = 30000,
                        MinOrderAmount = 150000,
                        MaxUsage = 500,
                        CurrentUsage = 0,
                        StartDate = DateTime.UtcNow,
                        EndDate = DateTime.UtcNow.AddMonths(6),
                        IsActive = true
                    }
                };
                context.Coupons.AddRange(coupons);
                await context.SaveChangesAsync();
            }

            // ===== 12. Seed Order, OrderDetail, StatusHistory & Payment =====
            if (!context.Orders.Any() && customer1 != null)
            {
                var variant = context.ProductVariants.First();
                var address = context.UserAddresses.First(a => a.UserId == customer1.Id);

                // Create Order
                var order = new Order
                {
                    UserId = customer1.Id,
                    AddressId = address.AddressId,
                    OrderCode = "ORD-20260001",
                    TotalAmount = 200000, // 2 items of variant (priced at 100k)
                    DiscountAmount = 0,
                    ShippingFee = 30000,
                    // FinalAmount is computed dynamically: TotalAmount - DiscountAmount + ShippingFee
                    ShippingAddress = $"{address.Street}, {address.Ward}, {address.District}, {address.Province}",
                    PhoneNumber = address.PhoneNumber,
                    ReceiverName = address.ReceiverName,
                    Status = "Delivered",
                    PaymentMethod = "COD",
                    PaymentStatus = "Paid",
                    ShippingProvider = "GHTK",
                    ShippingCode = "GHTK-999888111",
                    Note = "Giao giờ hành chính",
                    OrderDate = DateTime.UtcNow.AddDays(-5),
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                };
                context.Orders.Add(order);
                await context.SaveChangesAsync();

                // Create OrderDetail
                var detail = new OrderDetail
                {
                    OrderId = order.OrderId,
                    VariantId = variant.VariantId,
                    Quantity = 2,
                    UnitPrice = 100000,
                    DiscountPrice = null
                };
                context.OrderDetails.Add(detail);
                await context.SaveChangesAsync();

                // Create OrderStatusHistory
                var history1 = new OrderStatusHistory
                {
                    OrderId = order.OrderId,
                    Status = "Pending",
                    Note = "Đơn hàng được khởi tạo",
                    ChangedBy = adminUser != null ? adminUser.Id : customer1.Id,
                    ChangedAt = DateTime.UtcNow.AddDays(-5)
                };
                var history2 = new OrderStatusHistory
                {
                    OrderId = order.OrderId,
                    Status = "Delivered",
                    Note = "Đã giao hàng và thanh toán thành công",
                    ChangedBy = adminUser != null ? adminUser.Id : customer1.Id,
                    ChangedAt = DateTime.UtcNow.AddDays(-4)
                };
                context.OrderStatusHistories.AddRange(history1, history2);

                // Create Payment
                var payment = new Payment
                {
                    OrderId = order.OrderId,
                    Method = "COD",
                    Status = "Success",
                    Amount = 230000,
                    TransactionId = "TXN-COD-001",
                    PaidAt = DateTime.UtcNow.AddDays(-4),
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                };
                context.Payments.Add(payment);

                // Create Review
                var review = new Review
                {
                    ProductId = variant.ProductId,
                    VariantId = variant.VariantId,
                    UserId = customer1.Id,
                    OrderDetailId = detail.OrderDetailId,
                    Rating = 5.0m,
                    Comment = "Cây rất đẹp, đóng gói cẩn thận!",
                    ImageUrl = null,
                    IsApproved = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-3)
                };
                context.Reviews.Add(review);

                await context.SaveChangesAsync();
            }
        }
    }
}
