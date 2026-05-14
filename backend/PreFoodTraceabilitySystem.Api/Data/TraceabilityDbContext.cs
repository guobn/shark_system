using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Models;

namespace PreFoodTraceabilitySystem.Api.Data;

public class TraceabilityDbContext(DbContextOptions<TraceabilityDbContext> options) : DbContext(options)
{
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<TraceEvent> TraceEvents => Set<TraceEvent>();
    public DbSet<RawMaterialBatch> RawMaterialBatches => Set<RawMaterialBatch>();
    public DbSet<RawMaterialExtraInfo> RawMaterialExtraInfos => Set<RawMaterialExtraInfo>();
    public DbSet<AuditRecord> AuditRecords => Set<AuditRecord>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<ShipmentRecord> ShipmentRecords => Set<ShipmentRecord>();
    public DbSet<ProducerRawMaterialStock> ProducerRawMaterialStocks => Set<ProducerRawMaterialStock>();
    public DbSet<ProductBatch> ProductBatches => Set<ProductBatch>();
    public DbSet<ProductProcessInfo> ProductProcessInfos => Set<ProductProcessInfo>();
    public DbSet<ProducerProductStock> ProducerProductStocks => Set<ProducerProductStock>();
    public DbSet<ProductSalesOrder> ProductSalesOrders => Set<ProductSalesOrder>();
    public DbSet<ProductShipmentRecord> ProductShipmentRecords => Set<ProductShipmentRecord>();
    public DbSet<SellerProductStock> SellerProductStocks => Set<SellerProductStock>();
    public DbSet<ConsumerOrder> ConsumerOrders => Set<ConsumerOrder>();
    public DbSet<ConsumerShipmentRecord> ConsumerShipmentRecords => Set<ConsumerShipmentRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Account).HasMaxLength(50).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
            entity.HasIndex(x => x.Account).IsUnique();

            entity.HasOne(x => x.Profile)
                .WithOne(x => x.UserAccount)
                .HasForeignKey<UserProfile>(x => x.UserAccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Gender).HasMaxLength(10);
            entity.Property(x => x.Email).HasMaxLength(100);
            entity.Property(x => x.PhoneNumber).HasMaxLength(30);
            entity.Property(x => x.Address).HasMaxLength(200);
            entity.Property(x => x.CompanyName).HasMaxLength(150);
            entity.Property(x => x.SocialCreditCode).HasMaxLength(50);
            entity.Property(x => x.ContactPerson).HasMaxLength(100);
            entity.Property(x => x.AvatarUrl).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<TraceEvent>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.BusinessType).HasMaxLength(50).IsRequired();
            entity.Property(x => x.BusinessId).HasMaxLength(100).IsRequired();
            entity.Property(x => x.EventType).HasMaxLength(50).IsRequired();
            entity.Property(x => x.EventName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.OperatorAccount).HasMaxLength(50);
            entity.Property(x => x.DataHash).HasMaxLength(128);
            entity.Property(x => x.TxHash).HasMaxLength(256);
            entity.Property(x => x.EventDataJson).HasColumnType("nvarchar(max)");

            entity.HasIndex(x => new { x.BusinessType, x.BusinessId, x.LastUpdateTime });
        });

        modelBuilder.Entity<RawMaterialBatch>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.SupplierAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.BatchNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Variety).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Category).HasMaxLength(100).IsRequired();
            entity.Property(x => x.ImageUrl).HasMaxLength(300);
            entity.Property(x => x.CurrentQuantity).HasColumnType("decimal(18,2)");
            entity.Property(x => x.InboundQuantity).HasColumnType("decimal(18,2)");
            entity.Property(x => x.OutboundQuantity).HasColumnType("decimal(18,2)");
            entity.Property(x => x.OriginPlace).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Specification).HasMaxLength(100).IsRequired();
            entity.Property(x => x.PesticideTestReport).HasMaxLength(500);
            entity.Property(x => x.StorageCondition).HasMaxLength(300);
            entity.Property(x => x.ShelfLife).HasMaxLength(100);
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.Property(x => x.DataHash).HasMaxLength(128);
            entity.Property(x => x.TxHash).HasMaxLength(256);

            entity.HasIndex(x => x.BatchNumber).IsUnique();
            entity.HasIndex(x => new { x.SupplierUserId, x.Status, x.InboundDate });

            entity.HasOne(x => x.ExtraInfo)
                .WithOne(x => x.RawMaterialBatch)
                .HasForeignKey<RawMaterialExtraInfo>(x => x.RawMaterialBatchId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RawMaterialExtraInfo>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PesticideTestReport).HasMaxLength(500);
            entity.Property(x => x.StorageCondition).HasMaxLength(300);
            entity.Property(x => x.ShelfLife).HasMaxLength(100);
            entity.Property(x => x.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<AuditRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.BusinessType).HasMaxLength(50).IsRequired();
            entity.Property(x => x.BusinessId).HasMaxLength(100).IsRequired();
            entity.Property(x => x.SubmittedByAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ReviewedByAccount).HasMaxLength(50);
            entity.Property(x => x.ReviewComment).HasMaxLength(500);
            entity.HasIndex(x => new { x.BusinessType, x.BusinessId, x.Status });
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OrderNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProducerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.SupplierAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.SupplierName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.RawMaterialBatchNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.RawMaterialName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.OrderQuantity).HasColumnType("decimal(18,2)");
            entity.Property(x => x.TransportRequirement).HasMaxLength(500);
            entity.HasIndex(x => x.OrderNumber).IsUnique();
            entity.HasIndex(x => new { x.ProducerUserId, x.Status, x.CreatedAt });
            entity.HasIndex(x => new { x.SupplierUserId, x.Status, x.CreatedAt });
        });

        modelBuilder.Entity<ShipmentRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OrderNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.LogisticsNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.VehicleInfo).HasMaxLength(100).IsRequired();
            entity.Property(x => x.DriverName).HasMaxLength(50);
            entity.Property(x => x.ContactPhone).HasMaxLength(20);
            entity.Property(x => x.FactoryInspectionReport).HasMaxLength(500);
            entity.Property(x => x.SupplierAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProducerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.RawMaterialBatchNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Quantity).HasColumnType("decimal(18,2)");
            entity.HasIndex(x => x.LogisticsNumber).IsUnique();
            entity.HasIndex(x => new { x.PurchaseOrderId, x.Status });
        });

        modelBuilder.Entity<ProducerRawMaterialStock>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ProducerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.BatchNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Variety).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Category).HasMaxLength(100).IsRequired();
            entity.Property(x => x.OriginPlace).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Specification).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Quantity).HasColumnType("decimal(18,2)");
            entity.Property(x => x.PesticideTestReport).HasMaxLength(500);
            entity.Property(x => x.StorageCondition).HasMaxLength(300);
            entity.Property(x => x.ShelfLife).HasMaxLength(100);
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.HasIndex(x => new { x.ProducerUserId, x.ReceivedAt });
            entity.HasIndex(x => x.PurchaseOrderId).IsUnique();
        });

        modelBuilder.Entity<ProductBatch>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ProducerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProductionBatchNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProductName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.ProductSpecification).HasMaxLength(100).IsRequired();
            entity.Property(x => x.SourceRawMaterialBatchNumber).HasMaxLength(300).IsRequired();
            entity.Property(x => x.ProductionQuantity).HasColumnType("decimal(18,2)");
            entity.Property(x => x.DataHash).HasMaxLength(128);
            entity.Property(x => x.TxHash).HasMaxLength(256);
            entity.HasIndex(x => x.ProductionBatchNumber).IsUnique();
            entity.HasIndex(x => new { x.ProducerUserId, x.Status, x.CreatedAt });

            entity.HasOne(x => x.ProcessInfo)
                .WithOne(x => x.ProductBatch)
                .HasForeignKey<ProductProcessInfo>(x => x.ProductBatchId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProductProcessInfo>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ProcessFlow).HasMaxLength(500).IsRequired();
            entity.Property(x => x.EquipmentInfo).HasMaxLength(300).IsRequired();
            entity.Property(x => x.ProductionEnvironment).HasMaxLength(300).IsRequired();
            entity.Property(x => x.ShelfLife).HasMaxLength(100).IsRequired();
            entity.Property(x => x.OperatorName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.QualityInspectionReport).HasMaxLength(500).IsRequired();
            entity.Property(x => x.ActualInboundQuantity).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<ProducerProductStock>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ProducerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProductionBatchNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProductName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.ProductSpecification).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Quantity).HasColumnType("decimal(18,2)");
            entity.Property(x => x.SourceRawMaterialBatchNumber).HasMaxLength(300).IsRequired();
            entity.Property(x => x.ProcessFlow).HasMaxLength(500);
            entity.Property(x => x.QualityInspectionReport).HasMaxLength(500);
            entity.HasIndex(x => new { x.ProducerUserId, x.InboundTime });
            entity.HasIndex(x => x.ProductBatchId).IsUnique();
        });

        modelBuilder.Entity<ProductSalesOrder>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OrderNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.SellerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProducerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProducerName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.ProductionBatchNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProductName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.OrderQuantity).HasColumnType("decimal(18,2)");
            entity.Property(x => x.TransportRequirement).HasMaxLength(500);
            entity.HasIndex(x => x.OrderNumber).IsUnique();
            entity.HasIndex(x => new { x.SellerUserId, x.Status, x.CreatedAt });
            entity.HasIndex(x => new { x.ProducerUserId, x.Status, x.CreatedAt });
        });

        modelBuilder.Entity<ProductShipmentRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OrderNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.LogisticsNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.VehicleInfo).HasMaxLength(100).IsRequired();
            entity.Property(x => x.DriverName).HasMaxLength(50);
            entity.Property(x => x.ContactPhone).HasMaxLength(20);
            entity.Property(x => x.FactoryInspectionReport).HasMaxLength(500);
            entity.Property(x => x.ProducerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.SellerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProductionBatchNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Quantity).HasColumnType("decimal(18,2)");
            entity.HasIndex(x => x.LogisticsNumber).IsUnique();
            entity.HasIndex(x => new { x.ProductSalesOrderId, x.Status });
        });

        modelBuilder.Entity<SellerProductStock>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.SellerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProductionBatchNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProductName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.ProductSpecification).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Quantity).HasColumnType("decimal(18,2)");
            entity.Property(x => x.SourceRawMaterialBatchNumber).HasMaxLength(300).IsRequired();
            entity.HasIndex(x => new { x.SellerUserId, x.ReceivedAt });
            entity.HasIndex(x => x.ProductSalesOrderId).IsUnique();
        });

        modelBuilder.Entity<ConsumerOrder>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OrderNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ConsumerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.SellerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProductionBatchNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProductName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Quantity).HasColumnType("decimal(18,2)");
            entity.HasIndex(x => x.OrderNumber).IsUnique();
            entity.HasIndex(x => new { x.ConsumerUserId, x.Status, x.CreatedAt });
            entity.HasIndex(x => new { x.SellerUserId, x.Status, x.CreatedAt });
        });

        modelBuilder.Entity<ConsumerShipmentRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OrderNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.LogisticsNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.VehicleInfo).HasMaxLength(100).IsRequired();
            entity.Property(x => x.DriverName).HasMaxLength(50);
            entity.Property(x => x.ContactPhone).HasMaxLength(20);
            entity.Property(x => x.FactoryInspectionReport).HasMaxLength(500);
            entity.Property(x => x.SellerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ConsumerAccount).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ProductionBatchNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Quantity).HasColumnType("decimal(18,2)");
            entity.HasIndex(x => x.LogisticsNumber).IsUnique();
            entity.HasIndex(x => new { x.ConsumerOrderId, x.Status });
        });
    }
}
