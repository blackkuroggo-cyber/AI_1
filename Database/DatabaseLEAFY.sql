/* ============================================================================
   PLANT SHOP — SQL SERVER DATABASE SCRIPT
   Nguồn: PlantShop_DB_Design.docx (đặc tả kiểu dữ liệu chi tiết)
        + ERD mermaid (quan hệ giữa các bảng)
   Phiên bản: 2.0 — 30 bảng / 7 nhóm
   Quy ước: tất cả PK là IDENTITY (trừ User.Id dùng ASP.NET Identity),
            mọi thời gian dùng DATETIME2(7) + GETUTCDATE(),
            tiền VND dùng DECIMAL(18,0) (không dùng FLOAT/MONEY)
   ============================================================================ */

-- IF DB_ID(N'PlantShopDB') IS NULL
-- BEGIN
--     CREATE DATABASE PlantShopDB;
-- END
-- GO
-- USE PlantShopDB;
-- GO
USE LEAFY;
GO
SET NOCOUNT ON;
GO

/* ============================================================================
   PHẦN A — CREATE TABLE (PK, cột, default, check, unique đơn cột)
   FK được thêm ở PHẦN B để tránh phụ thuộc thứ tự tạo bảng giữa các nhóm.
   ============================================================================ */

------------------------------------------------------------------------------
-- NHÓM 1: SẢN PHẨM & VARIANT
------------------------------------------------------------------------------

CREATE TABLE Category (
    CategoryId      INT             NOT NULL IDENTITY(1,1),
    Name            NVARCHAR(100)   NOT NULL,
    Description     NVARCHAR(500)   NULL,
    ImageUrl        NVARCHAR(500)   NULL,
    IsActive        BIT             NOT NULL CONSTRAINT DF_Category_IsActive DEFAULT (1),
    CreatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_Category_CreatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_Category PRIMARY KEY (CategoryId)
);
GO

CREATE TABLE Supplier (
    SupplierId      INT             NOT NULL IDENTITY(1,1),
    Name            NVARCHAR(200)   NOT NULL,
    ContactEmail    NVARCHAR(150)   NULL,
    PhoneNumber     VARCHAR(15)     NULL,
    Address         NVARCHAR(500)   NULL,
    IsActive        BIT             NOT NULL CONSTRAINT DF_Supplier_IsActive DEFAULT (1),
    CreatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_Supplier_CreatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_Supplier PRIMARY KEY (SupplierId)
);
GO

CREATE TABLE Tag (
    TagId           INT             NOT NULL IDENTITY(1,1),
    Name            NVARCHAR(50)    NOT NULL,
    Slug            NVARCHAR(60)    NOT NULL,
    Color           VARCHAR(7)      NULL,                 -- #RRGGBB
    CONSTRAINT PK_Tag PRIMARY KEY (TagId),
    CONSTRAINT UQ_Tag_Name UNIQUE (Name),
    CONSTRAINT UQ_Tag_Slug UNIQUE (Slug)
);
GO

CREATE TABLE VariantAttribute (
    AttributeId     INT             NOT NULL IDENTITY(1,1),
    Name            NVARCHAR(100)   NOT NULL,              -- e.g. size, color
    DisplayName     NVARCHAR(100)   NOT NULL,
    DisplayOrder    INT             NOT NULL CONSTRAINT DF_VariantAttribute_DisplayOrder DEFAULT (0),
    CONSTRAINT PK_VariantAttribute PRIMARY KEY (AttributeId),
    CONSTRAINT UQ_VariantAttribute_Name UNIQUE (Name)
);
GO

CREATE TABLE [User] (                                      -- ASP.NET Identity
    Id              NVARCHAR(450)   NOT NULL,
    FullName        NVARCHAR(200)   NOT NULL,
    Email           NVARCHAR(150)   NOT NULL,
    PhoneNumber     VARCHAR(15)     NULL,
    AvatarUrl       NVARCHAR(500)   NULL,
    Role            NVARCHAR(50)    NOT NULL,              -- Admin|Staff|Customer
    IsActive        BIT             NOT NULL CONSTRAINT DF_User_IsActive DEFAULT (1),
    CreatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_User_CreatedAt DEFAULT (GETUTCDATE()),
    UpdatedAt       DATETIME2(7)    NULL,
    CONSTRAINT PK_User PRIMARY KEY (Id),
    CONSTRAINT UQ_User_Email UNIQUE (Email),
    CONSTRAINT CK_User_Role CHECK (Role IN (N'Admin', N'Staff', N'Customer'))
);
GO

CREATE TABLE Depot (
    DepotId         INT             NOT NULL IDENTITY(1,1),
    Name            NVARCHAR(200)   NOT NULL,
    Address         NVARCHAR(500)   NULL,
    PhoneNumber     VARCHAR(15)     NULL,
    ManagerName     NVARCHAR(200)   NULL,
    IsActive        BIT             NOT NULL CONSTRAINT DF_Depot_IsActive DEFAULT (1),
    CreatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_Depot_CreatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_Depot PRIMARY KEY (DepotId)
);
GO

CREATE TABLE Coupon (
    CouponId            INT             NOT NULL IDENTITY(1,1),
    Code                VARCHAR(50)     NOT NULL,
    Description         NVARCHAR(500)   NULL,
    DiscountType        NVARCHAR(20)    NOT NULL,          -- Percent|Amount
    DiscountValue       DECIMAL(18,0)   NOT NULL,
    MinOrderAmount       DECIMAL(18,0)   NOT NULL CONSTRAINT DF_Coupon_MinOrderAmount DEFAULT (0),
    MaxDiscountAmount    DECIMAL(18,0)   NULL,             -- trần giảm (cho Percent)
    MaxUsage            INT             NULL,              -- NULL = không giới hạn
    CurrentUsage        INT             NOT NULL CONSTRAINT DF_Coupon_CurrentUsage DEFAULT (0),
    MaxUsagePerUser      INT             NOT NULL CONSTRAINT DF_Coupon_MaxUsagePerUser DEFAULT (1),
    StartDate           DATETIME2(7)    NOT NULL,
    EndDate             DATETIME2(7)    NOT NULL,
    IsActive            BIT             NOT NULL CONSTRAINT DF_Coupon_IsActive DEFAULT (1),
    CreatedAt           DATETIME2(7)    NOT NULL CONSTRAINT DF_Coupon_CreatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_Coupon PRIMARY KEY (CouponId),
    CONSTRAINT UQ_Coupon_Code UNIQUE (Code),
    CONSTRAINT CK_Coupon_DiscountType CHECK (DiscountType IN (N'Percent', N'Amount')),
    CONSTRAINT CK_Coupon_DiscountValue CHECK (DiscountValue >= 0),
    CONSTRAINT CK_Coupon_Dates CHECK (EndDate > StartDate)
);
GO

CREATE TABLE Promotion (
    PromotionId         INT             NOT NULL IDENTITY(1,1),
    Name                NVARCHAR(200)   NOT NULL,
    Description         NVARCHAR(500)   NULL,
    DiscountType        NVARCHAR(20)    NOT NULL,          -- Percent|Amount
    DiscountValue       DECIMAL(18,0)   NOT NULL,
    MinOrderAmount       DECIMAL(18,0)   NOT NULL CONSTRAINT DF_Promotion_MinOrderAmount DEFAULT (0),
    MaxDiscountAmount    DECIMAL(18,0)   NULL,
    ApplyScope          NVARCHAR(20)    NOT NULL,          -- Product|Category|All
    Priority            INT             NOT NULL CONSTRAINT DF_Promotion_Priority DEFAULT (0),
    StartDate           DATETIME2(7)    NOT NULL,
    EndDate             DATETIME2(7)    NOT NULL,
    IsActive            BIT             NOT NULL CONSTRAINT DF_Promotion_IsActive DEFAULT (1),
    CreatedAt           DATETIME2(7)    NOT NULL CONSTRAINT DF_Promotion_CreatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_Promotion PRIMARY KEY (PromotionId),
    CONSTRAINT CK_Promotion_DiscountType CHECK (DiscountType IN (N'Percent', N'Amount')),
    CONSTRAINT CK_Promotion_ApplyScope CHECK (ApplyScope IN (N'Product', N'Category', N'All')),
    CONSTRAINT CK_Promotion_DiscountValue CHECK (DiscountValue >= 0),
    CONSTRAINT CK_Promotion_Dates CHECK (EndDate > StartDate)
);
GO

CREATE TABLE Product (
    ProductId       INT             NOT NULL IDENTITY(1,1),
    CategoryId      INT             NOT NULL,
    SupplierId      INT             NULL,
    Name            NVARCHAR(200)   NOT NULL,
    Description     NVARCHAR(MAX)   NULL,
    BasePrice       DECIMAL(18,0)   NOT NULL,              -- VND
    Slug            NVARCHAR(220)   NOT NULL,              -- SEO URL
    CareLevel       NVARCHAR(50)    NULL,                  -- Easy|Medium|Hard
    IsActive        BIT             NOT NULL CONSTRAINT DF_Product_IsActive DEFAULT (1),
    IsFeatured      BIT             NOT NULL CONSTRAINT DF_Product_IsFeatured DEFAULT (0),
    CreatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_Product_CreatedAt DEFAULT (GETUTCDATE()),
    UpdatedAt       DATETIME2(7)    NULL,
    CONSTRAINT PK_Product PRIMARY KEY (ProductId),
    CONSTRAINT UQ_Product_Slug UNIQUE (Slug),
    CONSTRAINT CK_Product_BasePrice CHECK (BasePrice >= 0),
    CONSTRAINT CK_Product_CareLevel CHECK (CareLevel IS NULL OR CareLevel IN (N'Easy', N'Medium', N'Hard'))
);
GO

CREATE TABLE VariantAttributeValue (
    ValueId         INT             NOT NULL IDENTITY(1,1),
    AttributeId     INT             NOT NULL,
    Value           NVARCHAR(100)   NOT NULL,
    DisplayValue    NVARCHAR(100)   NOT NULL,
    ColorHex        VARCHAR(7)      NULL,                  -- #RRGGBB
    DisplayOrder    INT             NOT NULL CONSTRAINT DF_VariantAttributeValue_DisplayOrder DEFAULT (0),
    CONSTRAINT PK_VariantAttributeValue PRIMARY KEY (ValueId)
);
GO

CREATE TABLE UserAddress (                                  -- bảng mới
    AddressId       INT             NOT NULL IDENTITY(1,1),
    UserId          NVARCHAR(450)   NOT NULL,
    ReceiverName    NVARCHAR(200)   NOT NULL,
    PhoneNumber     VARCHAR(15)     NOT NULL,
    Province        NVARCHAR(100)   NOT NULL,
    District        NVARCHAR(100)   NOT NULL,
    Ward            NVARCHAR(100)   NOT NULL,
    Street          NVARCHAR(300)   NULL,
    IsDefault       BIT             NOT NULL CONSTRAINT DF_UserAddress_IsDefault DEFAULT (0),
    IsDeleted       BIT             NOT NULL CONSTRAINT DF_UserAddress_IsDeleted DEFAULT (0),   -- soft delete
    CreatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_UserAddress_CreatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_UserAddress PRIMARY KEY (AddressId)
);
GO

CREATE TABLE Cart (
    CartId          INT             NOT NULL IDENTITY(1,1),
    UserId          NVARCHAR(450)   NOT NULL,
    CreatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_Cart_CreatedAt DEFAULT (GETUTCDATE()),
    UpdatedAt       DATETIME2(7)    NULL,
    CONSTRAINT PK_Cart PRIMARY KEY (CartId),
    CONSTRAINT UQ_Cart_UserId UNIQUE (UserId)                -- 1-1 với User
);
GO

CREATE TABLE PlantDetail (                                   -- gộp Biology + Dimension + Origin
    PlantDetailId       INT             NOT NULL IDENTITY(1,1),
    ProductId           INT             NOT NULL,
    -- Sinh học
    LightRequirement    NVARCHAR(100)   NULL,                -- Low|Medium|High|Direct
    WaterFrequency      NVARCHAR(100)   NULL,                -- Daily|Weekly|...
    SoilType            NVARCHAR(100)   NULL,
    HumidityLevel       NVARCHAR(50)    NULL,                -- Low|Medium|High
    Temperature         NVARCHAR(50)    NULL,                -- e.g. 15-30°C
    FertilizerType      NVARCHAR(100)   NULL,
    FertilizerFreq      NVARCHAR(100)   NULL,
    IsToxic             BIT             NOT NULL CONSTRAINT DF_PlantDetail_IsToxic DEFAULT (0),
    IsPetFriendly       BIT             NOT NULL CONSTRAINT DF_PlantDetail_IsPetFriendly DEFAULT (1),
    -- Nguồn gốc
    NativeName          NVARCHAR(200)   NULL,
    ScientificName       NVARCHAR(200)   NULL,
    Family              NVARCHAR(100)   NULL,
    Origin              NVARCHAR(100)   NULL,
    GrowingSeason        NVARCHAR(100)   NULL,
    FloweringSeason       NVARCHAR(100)   NULL,
    Lifespan            NVARCHAR(50)    NULL,
    GrowthRate           NVARCHAR(50)    NULL,               -- Slow|Medium|Fast
    -- Kích thước
    HeightMin           DECIMAL(5,1)    NULL,                -- cm
    HeightMax           DECIMAL(5,1)    NULL,                -- cm
    PotDiameter          DECIMAL(5,1)    NULL,                -- cm
    WeightKg            DECIMAL(5,2)    NULL,                -- kg
    PotMaterial          NVARCHAR(100)   NULL,                -- Ceramic|Plastic|...
    PotColor            NVARCHAR(50)    NULL,
    CONSTRAINT PK_PlantDetail PRIMARY KEY (PlantDetailId),
    CONSTRAINT UQ_PlantDetail_ProductId UNIQUE (ProductId),  -- 1-1 với Product
    CONSTRAINT CK_PlantDetail_GrowthRate CHECK (GrowthRate IS NULL OR GrowthRate IN (N'Slow', N'Medium', N'Fast')),
    CONSTRAINT CK_PlantDetail_Heights CHECK (HeightMin IS NULL OR HeightMax IS NULL OR HeightMax >= HeightMin)
);
GO

CREATE TABLE ProductTag (
    Id              INT             NOT NULL IDENTITY(1,1),
    ProductId       INT             NOT NULL,
    TagId           INT             NOT NULL,
    CONSTRAINT PK_ProductTag PRIMARY KEY (Id),
    CONSTRAINT UQ_ProductTag_Product_Tag UNIQUE (ProductId, TagId)
);
GO

CREATE TABLE ProductVariant (
    VariantId       INT             NOT NULL IDENTITY(1,1),
    ProductId       INT             NOT NULL,
    SKU             VARCHAR(50)     NOT NULL,
    Price           DECIMAL(18,0)   NOT NULL,               -- VND
    DiscountPrice    DECIMAL(18,0)   NULL,                   -- NULL = không giảm
    ImageUrl        NVARCHAR(500)   NULL,
    IsActive        BIT             NOT NULL CONSTRAINT DF_ProductVariant_IsActive DEFAULT (1),
    CreatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_ProductVariant_CreatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_ProductVariant PRIMARY KEY (VariantId),
    CONSTRAINT UQ_ProductVariant_SKU UNIQUE (SKU),
    CONSTRAINT CK_ProductVariant_Price CHECK (Price >= 0),
    CONSTRAINT CK_ProductVariant_DiscountPrice CHECK (DiscountPrice IS NULL OR (DiscountPrice >= 0 AND DiscountPrice <= Price))
);
GO

CREATE TABLE PromotionProduct (
    Id              INT             NOT NULL IDENTITY(1,1),
    PromotionId     INT             NOT NULL,
    ProductId       INT             NOT NULL,
    CONSTRAINT PK_PromotionProduct PRIMARY KEY (Id),
    CONSTRAINT UQ_PromotionProduct UNIQUE (PromotionId, ProductId)
);
GO

CREATE TABLE PromotionCategory (
    Id              INT             NOT NULL IDENTITY(1,1),
    PromotionId     INT             NOT NULL,
    CategoryId      INT             NOT NULL,
    CONSTRAINT PK_PromotionCategory PRIMARY KEY (Id),
    CONSTRAINT UQ_PromotionCategory UNIQUE (PromotionId, CategoryId)
);
GO

CREATE TABLE ProductVariantValue (
    VariantValueId  INT             NOT NULL IDENTITY(1,1),
    VariantId       INT             NOT NULL,
    AttributeId     INT             NOT NULL,
    ValueId         INT             NOT NULL,
    CONSTRAINT PK_ProductVariantValue PRIMARY KEY (VariantValueId),
    CONSTRAINT UQ_ProductVariantValue UNIQUE (VariantId, AttributeId)
);
GO

CREATE TABLE ProductImage (
    ProductImageId  INT             NOT NULL IDENTITY(1,1),
    ProductId       INT             NOT NULL,
    VariantId       INT             NULL,                   -- NULL = ảnh chung
    ImageUrl        NVARCHAR(500)   NOT NULL,
    IsMain          BIT             NOT NULL CONSTRAINT DF_ProductImage_IsMain DEFAULT (0),
    DisplayOrder    INT             NOT NULL CONSTRAINT DF_ProductImage_DisplayOrder DEFAULT (0),
    CONSTRAINT PK_ProductImage PRIMARY KEY (ProductImageId)
);
GO

CREATE TABLE DepotStock (
    DepotStockId    INT             NOT NULL IDENTITY(1,1),
    DepotId         INT             NOT NULL,
    VariantId       INT             NOT NULL,
    StockQuantity    INT             NOT NULL CONSTRAINT DF_DepotStock_StockQuantity DEFAULT (0),
    ReservedQty      INT             NOT NULL CONSTRAINT DF_DepotStock_ReservedQty DEFAULT (0),     -- đang xử lý
    AvailableQty     AS (StockQuantity - ReservedQty) PERSISTED,                                    -- computed column
    MinStockAlert    INT             NOT NULL CONSTRAINT DF_DepotStock_MinStockAlert DEFAULT (5),
    UpdatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_DepotStock_UpdatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_DepotStock PRIMARY KEY (DepotStockId),
    CONSTRAINT UQ_DepotStock_Depot_Variant UNIQUE (DepotId, VariantId),
    CONSTRAINT CK_DepotStock_StockQuantity CHECK (StockQuantity >= 0),
    CONSTRAINT CK_DepotStock_ReservedQty CHECK (ReservedQty >= 0 AND ReservedQty <= StockQuantity)
);
GO

------------------------------------------------------------------------------
-- NHÓM 2: NGƯỜI DÙNG & GIỎ HÀNG (tiếp)
------------------------------------------------------------------------------

CREATE TABLE CartItem (
    CartItemId      INT             NOT NULL IDENTITY(1,1),
    CartId          INT             NOT NULL,
    VariantId       INT             NOT NULL,
    Quantity        INT             NOT NULL,
    CreatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_CartItem_CreatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_CartItem PRIMARY KEY (CartItemId),
    CONSTRAINT UQ_CartItem_Cart_Variant UNIQUE (CartId, VariantId),
    CONSTRAINT CK_CartItem_Quantity CHECK (Quantity > 0)
);
GO

------------------------------------------------------------------------------
-- NHÓM 3: ĐƠN HÀNG & THANH TOÁN
------------------------------------------------------------------------------

CREATE TABLE [Order] (
    OrderId             INT             NOT NULL IDENTITY(1,1),
    UserId              NVARCHAR(450)   NOT NULL,
    AddressId           INT             NULL,
    CouponId            INT             NULL,
    PromotionId         INT             NULL,
    OrderCode           VARCHAR(20)     NOT NULL,            -- VD: ORD-20240001
    TotalAmount         DECIMAL(18,0)   NOT NULL,            -- tổng trước giảm (VND)
    DiscountAmount       DECIMAL(18,0)   NOT NULL CONSTRAINT DF_Order_DiscountAmount DEFAULT (0),
    ShippingFee          DECIMAL(18,0)   NOT NULL CONSTRAINT DF_Order_ShippingFee DEFAULT (0),
    FinalAmount          AS (TotalAmount - DiscountAmount + ShippingFee) PERSISTED,                 -- computed column
    ShippingAddress       NVARCHAR(500)   NOT NULL,           -- snapshot địa chỉ lúc đặt
    PhoneNumber         VARCHAR(15)     NOT NULL,
    ReceiverName         NVARCHAR(200)   NOT NULL,
    Status              NVARCHAR(50)    NOT NULL,            -- Pending|Confirmed|Shipping|Delivered|Cancelled
    PaymentMethod        NVARCHAR(50)    NOT NULL,            -- COD|VNPay|MoMo|ZaloPay
    PaymentStatus        NVARCHAR(50)    NOT NULL,            -- Unpaid|Paid|Refunded
    ShippingProvider      NVARCHAR(100)   NULL,                -- GHN|GHTK|VNPost
    ShippingCode         VARCHAR(50)     NULL,                -- mã vận đơn
    Note                NVARCHAR(500)   NULL,
    OrderDate            DATETIME2(7)    NOT NULL CONSTRAINT DF_Order_OrderDate DEFAULT (GETUTCDATE()),
    CreatedAt            DATETIME2(7)    NOT NULL CONSTRAINT DF_Order_CreatedAt DEFAULT (GETUTCDATE()),
    UpdatedAt            DATETIME2(7)    NULL,
    CONSTRAINT PK_Order PRIMARY KEY (OrderId),
    CONSTRAINT UQ_Order_OrderCode UNIQUE (OrderCode),
    CONSTRAINT CK_Order_TotalAmount CHECK (TotalAmount >= 0),
    CONSTRAINT CK_Order_DiscountAmount CHECK (DiscountAmount >= 0),
    CONSTRAINT CK_Order_ShippingFee CHECK (ShippingFee >= 0),
    CONSTRAINT CK_Order_Status CHECK (Status IN (N'Pending', N'Confirmed', N'Shipping', N'Delivered', N'Cancelled')),
    CONSTRAINT CK_Order_PaymentMethod CHECK (PaymentMethod IN (N'COD', N'VNPay', N'MoMo', N'ZaloPay')),
    CONSTRAINT CK_Order_PaymentStatus CHECK (PaymentStatus IN (N'Unpaid', N'Paid', N'Refunded'))
);
GO

CREATE TABLE OrderDetail (
    OrderDetailId   INT             NOT NULL IDENTITY(1,1),
    OrderId         INT             NOT NULL,
    VariantId       INT             NOT NULL,
    Quantity        INT             NOT NULL,
    UnitPrice       DECIMAL(18,0)   NOT NULL,                -- snapshot giá lúc mua
    DiscountPrice    DECIMAL(18,0)   NULL,                    -- snapshot giá giảm
    SubTotal        AS (Quantity * ISNULL(DiscountPrice, UnitPrice)) PERSISTED,                     -- computed column
    CONSTRAINT PK_OrderDetail PRIMARY KEY (OrderDetailId),
    CONSTRAINT CK_OrderDetail_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_OrderDetail_UnitPrice CHECK (UnitPrice >= 0),
    CONSTRAINT CK_OrderDetail_DiscountPrice CHECK (DiscountPrice IS NULL OR DiscountPrice >= 0)
);
GO

CREATE TABLE OrderStatusHistory (                            -- bảng mới
    Id              INT             NOT NULL IDENTITY(1,1),
    OrderId         INT             NOT NULL,
    Status          NVARCHAR(50)    NOT NULL,
    Note            NVARCHAR(500)   NULL,
    ChangedBy       NVARCHAR(450)   NOT NULL,
    ChangedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_OrderStatusHistory_ChangedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_OrderStatusHistory PRIMARY KEY (Id)
);
GO

CREATE TABLE Payment (                                       -- bảng mới
    PaymentId           INT             NOT NULL IDENTITY(1,1),
    OrderId             INT             NOT NULL,
    Method              NVARCHAR(50)    NOT NULL,            -- COD|VNPay|MoMo|ZaloPay
    Status              NVARCHAR(50)    NOT NULL,            -- Pending|Success|Failed|Refunded
    Amount              DECIMAL(18,0)   NOT NULL,            -- VND
    TransactionId        NVARCHAR(100)   NULL,                -- mã GD từ cổng thanh toán
    GatewayResponse       NVARCHAR(MAX)   NULL,                -- JSON raw response
    PaidAt              DATETIME2(7)    NULL,
    CreatedAt           DATETIME2(7)    NOT NULL CONSTRAINT DF_Payment_CreatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_Payment PRIMARY KEY (PaymentId),
    CONSTRAINT CK_Payment_Method CHECK (Method IN (N'COD', N'VNPay', N'MoMo', N'ZaloPay')),
    CONSTRAINT CK_Payment_Status CHECK (Status IN (N'Pending', N'Success', N'Failed', N'Refunded')),
    CONSTRAINT CK_Payment_Amount CHECK (Amount >= 0)
);
GO

CREATE TABLE Review (
    ReviewId        INT             NOT NULL IDENTITY(1,1),
    ProductId       INT             NOT NULL,
    VariantId       INT             NULL,
    UserId          NVARCHAR(450)   NOT NULL,
    OrderDetailId    INT             NOT NULL,                -- chống review ảo
    Rating          DECIMAL(3,1)    NOT NULL,
    Comment         NVARCHAR(1000)  NULL,
    ImageUrl        NVARCHAR(500)   NULL,
    IsApproved      BIT             NOT NULL CONSTRAINT DF_Review_IsApproved DEFAULT (0),
    CreatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_Review_CreatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_Review PRIMARY KEY (ReviewId),
    CONSTRAINT UQ_Review_OrderDetailId UNIQUE (OrderDetailId), -- 1 review / 1 lần mua
    CONSTRAINT CK_Review_Rating CHECK (Rating >= 1.0 AND Rating <= 5.0)
);
GO

CREATE TABLE CouponUsage (                                   -- bảng mới
    Id              INT             NOT NULL IDENTITY(1,1),
    CouponId        INT             NOT NULL,
    UserId          NVARCHAR(450)   NOT NULL,
    OrderId         INT             NOT NULL,
    UsedAt          DATETIME2(7)    NOT NULL CONSTRAINT DF_CouponUsage_UsedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_CouponUsage PRIMARY KEY (Id),
    CONSTRAINT UQ_CouponUsage_Order UNIQUE (CouponId, OrderId)
);
GO

------------------------------------------------------------------------------
-- NHÓM 4: KHO HÀNG (tiếp)
------------------------------------------------------------------------------

CREATE TABLE StockLog (
    StockLogId      INT             NOT NULL IDENTITY(1,1),
    VariantId       INT             NOT NULL,
    SupplierId      INT             NULL,
    DepotId         INT             NOT NULL,
    OrderId         INT             NULL,
    CreatedBy       NVARCHAR(450)   NULL,
    Type            NVARCHAR(50)    NOT NULL,                -- Import|Export|Adjust
    Quantity        INT             NOT NULL,
    QuantityBefore   INT             NOT NULL,
    QuantityAfter    INT             NOT NULL,
    Note            NVARCHAR(500)   NULL,
    CreatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_StockLog_CreatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_StockLog PRIMARY KEY (StockLogId),
    CONSTRAINT CK_StockLog_Type CHECK (Type IN (N'Import', N'Export', N'Adjust'))
);
GO

------------------------------------------------------------------------------
-- NHÓM 6: HỆ THỐNG
------------------------------------------------------------------------------

CREATE TABLE ActivityLog (
    ActivityLogId   BIGINT          NOT NULL IDENTITY(1,1),
    AdminId         NVARCHAR(450)   NOT NULL,
    Action          NVARCHAR(100)   NOT NULL,                -- Create|Update|Delete|...
    EntityName      NVARCHAR(100)   NULL,                    -- tên bảng/entity
    EntityId        INT             NULL,
    OldValue        NVARCHAR(MAX)   NULL,                    -- JSON
    NewValue        NVARCHAR(MAX)   NULL,                    -- JSON
    IpAddress       VARCHAR(45)     NULL,                    -- IPv4 & IPv6
    UserAgent       NVARCHAR(500)   NULL,
    CreatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_ActivityLog_CreatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_ActivityLog PRIMARY KEY (ActivityLogId)
);
GO

CREATE TABLE Notification (
    NotificationId  INT             NOT NULL IDENTITY(1,1),
    UserId          NVARCHAR(450)   NULL,                    -- NULL = broadcast
    Title           NVARCHAR(200)   NOT NULL,
    Message         NVARCHAR(1000)  NOT NULL,
    Type            NVARCHAR(50)    NOT NULL,                -- Order|Stock|System|Promotion
    EntityName      NVARCHAR(100)   NULL,
    EntityId        INT             NULL,
    IsRead          BIT             NOT NULL CONSTRAINT DF_Notification_IsRead DEFAULT (0),
    CreatedAt       DATETIME2(7)    NOT NULL CONSTRAINT DF_Notification_CreatedAt DEFAULT (GETUTCDATE()),
    CONSTRAINT PK_Notification PRIMARY KEY (NotificationId),
    CONSTRAINT CK_Notification_Type CHECK (Type IN (N'Order', N'Stock', N'System', N'Promotion'))
);
GO

/* ============================================================================
   PHẦN B — FOREIGN KEY (thêm sau khi đã tạo toàn bộ 30 bảng)
   ============================================================================ */

-- NHÓM 1: SẢN PHẨM & VARIANT
ALTER TABLE Product            ADD CONSTRAINT FK_Product_Category             FOREIGN KEY (CategoryId)   REFERENCES Category(CategoryId);
ALTER TABLE Product            ADD CONSTRAINT FK_Product_Supplier             FOREIGN KEY (SupplierId)   REFERENCES Supplier(SupplierId);
ALTER TABLE PlantDetail         ADD CONSTRAINT FK_PlantDetail_Product           FOREIGN KEY (ProductId)    REFERENCES Product(ProductId)              ON DELETE CASCADE;
ALTER TABLE ProductTag          ADD CONSTRAINT FK_ProductTag_Product            FOREIGN KEY (ProductId)    REFERENCES Product(ProductId)              ON DELETE CASCADE;
ALTER TABLE ProductTag          ADD CONSTRAINT FK_ProductTag_Tag                FOREIGN KEY (TagId)        REFERENCES Tag(TagId)                      ON DELETE CASCADE;
ALTER TABLE VariantAttributeValue ADD CONSTRAINT FK_VariantAttributeValue_Attribute FOREIGN KEY (AttributeId) REFERENCES VariantAttribute(AttributeId) ON DELETE CASCADE;
ALTER TABLE ProductVariant       ADD CONSTRAINT FK_ProductVariant_Product        FOREIGN KEY (ProductId)    REFERENCES Product(ProductId)              ON DELETE CASCADE;
ALTER TABLE ProductVariantValue  ADD CONSTRAINT FK_ProductVariantValue_Variant    FOREIGN KEY (VariantId)    REFERENCES ProductVariant(VariantId)        ON DELETE CASCADE;
ALTER TABLE ProductVariantValue  ADD CONSTRAINT FK_ProductVariantValue_Attribute  FOREIGN KEY (AttributeId) REFERENCES VariantAttribute(AttributeId);
ALTER TABLE ProductVariantValue  ADD CONSTRAINT FK_ProductVariantValue_Value      FOREIGN KEY (ValueId)      REFERENCES VariantAttributeValue(ValueId);
ALTER TABLE ProductImage        ADD CONSTRAINT FK_ProductImage_Product          FOREIGN KEY (ProductId)    REFERENCES Product(ProductId)              ON DELETE CASCADE;
ALTER TABLE ProductImage        ADD CONSTRAINT FK_ProductImage_Variant          FOREIGN KEY (VariantId)    REFERENCES ProductVariant(VariantId);

-- NHÓM 2: NGƯỜI DÙNG & GIỎ HÀNG
ALTER TABLE UserAddress         ADD CONSTRAINT FK_UserAddress_User              FOREIGN KEY (UserId)       REFERENCES [User](Id)                      ON DELETE CASCADE;
ALTER TABLE Cart               ADD CONSTRAINT FK_Cart_User                     FOREIGN KEY (UserId)       REFERENCES [User](Id)                      ON DELETE CASCADE;
ALTER TABLE CartItem            ADD CONSTRAINT FK_CartItem_Cart                 FOREIGN KEY (CartId)       REFERENCES Cart(CartId)                    ON DELETE CASCADE;
ALTER TABLE CartItem            ADD CONSTRAINT FK_CartItem_Variant              FOREIGN KEY (VariantId)    REFERENCES ProductVariant(VariantId);
ALTER TABLE Review             ADD CONSTRAINT FK_Review_Product                FOREIGN KEY (ProductId)    REFERENCES Product(ProductId);
ALTER TABLE Review             ADD CONSTRAINT FK_Review_Variant                FOREIGN KEY (VariantId)    REFERENCES ProductVariant(VariantId);
ALTER TABLE Review             ADD CONSTRAINT FK_Review_User                   FOREIGN KEY (UserId)       REFERENCES [User](Id);
ALTER TABLE Review             ADD CONSTRAINT FK_Review_OrderDetail            FOREIGN KEY (OrderDetailId) REFERENCES OrderDetail(OrderDetailId);

-- NHÓM 3: ĐƠN HÀNG & THANH TOÁN
ALTER TABLE [Order]             ADD CONSTRAINT FK_Order_User                    FOREIGN KEY (UserId)       REFERENCES [User](Id);
ALTER TABLE [Order]             ADD CONSTRAINT FK_Order_UserAddress             FOREIGN KEY (AddressId)    REFERENCES UserAddress(AddressId);
ALTER TABLE [Order]             ADD CONSTRAINT FK_Order_Coupon                  FOREIGN KEY (CouponId)     REFERENCES Coupon(CouponId);
ALTER TABLE [Order]             ADD CONSTRAINT FK_Order_Promotion               FOREIGN KEY (PromotionId)  REFERENCES Promotion(PromotionId);
ALTER TABLE OrderDetail          ADD CONSTRAINT FK_OrderDetail_Order             FOREIGN KEY (OrderId)      REFERENCES [Order](OrderId)                ON DELETE CASCADE;
ALTER TABLE OrderDetail          ADD CONSTRAINT FK_OrderDetail_Variant           FOREIGN KEY (VariantId)    REFERENCES ProductVariant(VariantId);
ALTER TABLE OrderStatusHistory   ADD CONSTRAINT FK_OrderStatusHistory_Order       FOREIGN KEY (OrderId)      REFERENCES [Order](OrderId)                ON DELETE CASCADE;
ALTER TABLE OrderStatusHistory   ADD CONSTRAINT FK_OrderStatusHistory_User        FOREIGN KEY (ChangedBy)    REFERENCES [User](Id);
ALTER TABLE Payment             ADD CONSTRAINT FK_Payment_Order                 FOREIGN KEY (OrderId)      REFERENCES [Order](OrderId)                ON DELETE CASCADE;
ALTER TABLE CouponUsage         ADD CONSTRAINT FK_CouponUsage_Coupon            FOREIGN KEY (CouponId)     REFERENCES Coupon(CouponId);
ALTER TABLE CouponUsage         ADD CONSTRAINT FK_CouponUsage_User              FOREIGN KEY (UserId)       REFERENCES [User](Id);
ALTER TABLE CouponUsage         ADD CONSTRAINT FK_CouponUsage_Order             FOREIGN KEY (OrderId)      REFERENCES [Order](OrderId);

-- NHÓM 4: KHO HÀNG
ALTER TABLE DepotStock          ADD CONSTRAINT FK_DepotStock_Depot              FOREIGN KEY (DepotId)      REFERENCES Depot(DepotId);
ALTER TABLE DepotStock          ADD CONSTRAINT FK_DepotStock_Variant            FOREIGN KEY (VariantId)    REFERENCES ProductVariant(VariantId);
ALTER TABLE StockLog            ADD CONSTRAINT FK_StockLog_Variant              FOREIGN KEY (VariantId)    REFERENCES ProductVariant(VariantId);
ALTER TABLE StockLog            ADD CONSTRAINT FK_StockLog_Supplier             FOREIGN KEY (SupplierId)   REFERENCES Supplier(SupplierId);
ALTER TABLE StockLog            ADD CONSTRAINT FK_StockLog_Depot                FOREIGN KEY (DepotId)      REFERENCES Depot(DepotId);
ALTER TABLE StockLog            ADD CONSTRAINT FK_StockLog_Order                FOREIGN KEY (OrderId)      REFERENCES [Order](OrderId);
ALTER TABLE StockLog            ADD CONSTRAINT FK_StockLog_User                 FOREIGN KEY (CreatedBy)    REFERENCES [User](Id);

-- NHÓM 5: KHUYẾN MÃI
ALTER TABLE PromotionProduct     ADD CONSTRAINT FK_PromotionProduct_Promotion     FOREIGN KEY (PromotionId)  REFERENCES Promotion(PromotionId)          ON DELETE CASCADE;
ALTER TABLE PromotionProduct     ADD CONSTRAINT FK_PromotionProduct_Product       FOREIGN KEY (ProductId)    REFERENCES Product(ProductId)              ON DELETE CASCADE;
ALTER TABLE PromotionCategory    ADD CONSTRAINT FK_PromotionCategory_Promotion    FOREIGN KEY (PromotionId)  REFERENCES Promotion(PromotionId)          ON DELETE CASCADE;
ALTER TABLE PromotionCategory    ADD CONSTRAINT FK_PromotionCategory_Category     FOREIGN KEY (CategoryId)   REFERENCES Category(CategoryId)            ON DELETE CASCADE;

-- NHÓM 6: HỆ THỐNG
ALTER TABLE ActivityLog         ADD CONSTRAINT FK_ActivityLog_User               FOREIGN KEY (AdminId)      REFERENCES [User](Id);
ALTER TABLE Notification        ADD CONSTRAINT FK_Notification_User              FOREIGN KEY (UserId)       REFERENCES [User](Id);
GO

/* ============================================================================
   PHẦN C — INDEX (theo bảng "Gợi ý Index quan trọng" trong tài liệu thiết kế)
   ============================================================================ */

CREATE INDEX IX_Product_CategoryId            ON Product(CategoryId);
CREATE INDEX IX_Product_SupplierId            ON Product(SupplierId);
CREATE INDEX IX_Product_IsActive_IsFeatured    ON Product(IsActive, IsFeatured);

CREATE INDEX IX_DepotStock_VariantId          ON DepotStock(VariantId);
-- UQ_DepotStock_Depot_Variant đã được tạo tự động cùng UNIQUE constraint ở PHẦN A

CREATE INDEX IX_Order_UserId_Status           ON [Order](UserId, Status);
CREATE INDEX IX_Order_CreatedAt               ON [Order](CreatedAt DESC);
-- UQ_Order_OrderCode đã được tạo tự động cùng UNIQUE constraint ở PHẦN A

CREATE INDEX IX_Review_ProductId_IsApproved    ON Review(ProductId, IsApproved);

CREATE INDEX IX_StockLog_VariantId_CreatedAt   ON StockLog(VariantId, CreatedAt DESC);

CREATE INDEX IX_ActivityLog_AdminId_CreatedAt  ON ActivityLog(AdminId, CreatedAt DESC);

CREATE INDEX IX_CouponUsage_CouponId_UserId    ON CouponUsage(CouponId, UserId);

CREATE INDEX IX_UserAddress_UserId            ON UserAddress(UserId);

-- Index bổ sung cho các cột FK còn lại (khuyến nghị, giúp JOIN nhanh hơn)
CREATE INDEX IX_PromotionProduct_ProductId     ON PromotionProduct(ProductId);
CREATE INDEX IX_PromotionCategory_CategoryId   ON PromotionCategory(CategoryId);
CREATE INDEX IX_OrderDetail_OrderId           ON OrderDetail(OrderId);
CREATE INDEX IX_OrderDetail_VariantId          ON OrderDetail(VariantId);
CREATE INDEX IX_CartItem_VariantId             ON CartItem(VariantId);
CREATE INDEX IX_Notification_UserId_IsRead      ON Notification(UserId, IsRead);
GO

/* ============================================================================
   HOÀN TẤT — 30 bảng / 7 nhóm đã được tạo đầy đủ với:
     - PRIMARY KEY, FOREIGN KEY, UNIQUE, CHECK, DEFAULT
     - Computed column (PERSISTED): Order.FinalAmount, OrderDetail.SubTotal,
       DepotStock.AvailableQty
     - Index theo khuyến nghị của tài liệu thiết kế + index bổ sung cho FK
   ============================================================================ */