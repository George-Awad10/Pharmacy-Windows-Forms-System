-- =============================================
-- PharmacyPOS — Database Setup Script
-- شغّل هذا الملف في SSMS أولاً قبل تشغيل البرنامج
-- =============================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'PharmacyPOS')
BEGIN
    CREATE DATABASE PharmacyPOS;
    PRINT 'Database PharmacyPOS created.';
END
GO

USE PharmacyPOS;
GO

-- =============================================
-- جدول المستخدمين
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'Users') AND type = N'U')
BEGIN
    CREATE TABLE Users (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Username    NVARCHAR(50)  NOT NULL,
        Password    NVARCHAR(255) NOT NULL,
        FullName    NVARCHAR(100) NOT NULL,
        Role        NVARCHAR(20)  NOT NULL,
        IsActive    BIT           NOT NULL DEFAULT 1,
        CreatedAt   DATETIME      NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_Users_Username UNIQUE (Username)
    );
    PRINT 'Table Users created.';
END
GO

-- =============================================
-- جدول الأدوية
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'Medicines') AND type = N'U')
BEGIN
    CREATE TABLE Medicines (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        Barcode         NVARCHAR(50)   NOT NULL,
        MedicineName    NVARCHAR(200)  NOT NULL,
        PublicPrice     DECIMAL(10,2)  NOT NULL DEFAULT 0,
        PharmacistPrice DECIMAL(10,2)  NOT NULL DEFAULT 0,
        PurchasePrice   DECIMAL(10,2)  NOT NULL DEFAULT 0,
        CompanyName     NVARCHAR(150)  NULL,
        Notes           NVARCHAR(500)  NULL,
        IsActive        BIT            NOT NULL DEFAULT 1,
        CreatedAt       DATETIME       NOT NULL DEFAULT GETDATE(),
        UpdatedAt       DATETIME       NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_Medicines_Barcode UNIQUE (Barcode)
    );
    CREATE INDEX IX_Medicines_Barcode ON Medicines(Barcode);
    CREATE INDEX IX_Medicines_Name    ON Medicines(MedicineName);
    PRINT 'Table Medicines created.';
END
GO

-- =============================================
-- جدول الفواتير
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'Sales') AND type = N'U')
BEGIN
    CREATE TABLE Sales (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        InvoiceNumber   NVARCHAR(20)  NOT NULL,
        SaleDate        DATETIME      NOT NULL DEFAULT GETDATE(),
        TotalAmount     DECIMAL(10,2) NOT NULL DEFAULT 0,
        DiscountAmount  DECIMAL(10,2) NOT NULL DEFAULT 0,
        FinalAmount     DECIMAL(10,2) NOT NULL DEFAULT 0,
        UserId          INT           NOT NULL,
        Notes           NVARCHAR(500) NULL,
        CONSTRAINT UQ_Sales_InvoiceNumber UNIQUE (InvoiceNumber),
        CONSTRAINT FK_Sales_Users FOREIGN KEY (UserId) REFERENCES Users(Id)
    );
    CREATE INDEX IX_Sales_Date    ON Sales(SaleDate);
    CREATE INDEX IX_Sales_Invoice ON Sales(InvoiceNumber);
    PRINT 'Table Sales created.';
END
GO

-- إضافة أعمدة الخصم لو الجدول موجود بدونها (للمشاريع القديمة)
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'Sales') AND type = N'U')
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Sales') AND name = N'DiscountAmount')
    BEGIN
        ALTER TABLE Sales ADD DiscountAmount DECIMAL(10,2) NOT NULL DEFAULT 0;
        PRINT 'Column DiscountAmount added to Sales.';
    END
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Sales') AND name = N'FinalAmount')
    BEGIN
        ALTER TABLE Sales ADD FinalAmount DECIMAL(10,2) NOT NULL DEFAULT 0;
        -- تحديث الصفوف القديمة بـ dynamic SQL عشان SQL Server يعمل parse بعد الـ ALTER
        EXEC('UPDATE Sales SET FinalAmount = TotalAmount WHERE FinalAmount = 0 AND TotalAmount > 0');
        PRINT 'Column FinalAmount added to Sales.';
    END
END
GO

-- =============================================
-- جدول تفاصيل الفاتورة
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'SaleItems') AND type = N'U')
BEGIN
    CREATE TABLE SaleItems (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        SaleId          INT           NOT NULL,
        MedicineId      INT           NOT NULL,
        MedicineName    NVARCHAR(200) NOT NULL,
        Barcode         NVARCHAR(50)  NOT NULL,
        Quantity        INT           NOT NULL DEFAULT 1,
        UnitPrice       DECIMAL(10,2) NOT NULL,
        TotalPrice      DECIMAL(10,2) NOT NULL,
        CONSTRAINT FK_SaleItems_Sales     FOREIGN KEY (SaleId)
            REFERENCES Sales(Id) ON DELETE CASCADE,
        CONSTRAINT FK_SaleItems_Medicines FOREIGN KEY (MedicineId)
            REFERENCES Medicines(Id)
    );
    PRINT 'Table SaleItems created.';
END
GO

-- =============================================
-- Admin افتراضي
-- الـ Password Hash يُولَّد تلقائياً عند أول تشغيل للبرنامج
-- Username: admin | Password: Admin@123
-- =============================================
IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = N'admin')
BEGIN
    -- نضع placeholder مؤقت — البرنامج سيستبدله بـ BCrypt hash صحيح عند أول تشغيل
    INSERT INTO Users (Username, Password, FullName, Role, IsActive)
    VALUES (
        N'admin',
        N'PENDING_HASH',
        N'مدير النظام', N'Admin', 1
    );
    PRINT 'Admin user created (hash will be set on first app run). Username: admin / Password: Admin@123';
END
GO

-- =============================================
-- بيانات تجريبية — أدوية نموذجية
-- =============================================
IF NOT EXISTS (SELECT 1 FROM Medicines)
BEGIN
    INSERT INTO Medicines (Barcode, MedicineName, PublicPrice, PharmacistPrice, PurchasePrice, CompanyName, IsActive, CreatedAt, UpdatedAt) VALUES
    (N'6223001120001', N'باندول اكسترا 500مج',        28.50, 25.00, 18.00, N'جلاكسو', 1, GETDATE(), GETDATE()),
    (N'6223001120002', N'بروفين 400مج',               35.00, 30.00, 22.00, N'ابوت',   1, GETDATE(), GETDATE()),
    (N'6223001120003', N'أوجمنتين 625مج',            120.00,105.00, 85.00, N'جلاكسو', 1, GETDATE(), GETDATE()),
    (N'6223001120004', N'زيثروماكس 500مج',           180.00,160.00,130.00, N'فايزر',  1, GETDATE(), GETDATE()),
    (N'6223001120005', N'فولتارين جل 100جم',          55.00, 48.00, 35.00, N'نوفارتس',1, GETDATE(), GETDATE()),
    (N'6223001120006', N'لاكتيكال كبسول',             45.00, 40.00, 28.00, N'ايبيكو', 1, GETDATE(), GETDATE()),
    (N'6223001120007', N'ديكلوفيناك 50مج',            18.00, 15.00, 10.00, N'نوفارتس',1, GETDATE(), GETDATE()),
    (N'6223001120008', N'سيتريزين 10مج',               22.00, 19.00, 13.00, N'يوسيبي', 1, GETDATE(), GETDATE()),
    (N'6223001120009', N'اوميبرازول 20مج',            30.00, 26.00, 18.00, N'ازتراكا',1, GETDATE(), GETDATE()),
    (N'6223001120010', N'ميتفورمين 500مج',            15.00, 12.00,  8.00, N'مركة',   1, GETDATE(), GETDATE());
    PRINT 'Sample medicines inserted.';
END
GO

PRINT '================================================';
PRINT 'Setup completed successfully!';
PRINT 'Username: admin | Password: Admin@123';
PRINT '================================================';
