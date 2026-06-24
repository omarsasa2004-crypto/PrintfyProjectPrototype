using ElRehabPrinting.API.Models;
using Microsoft.EntityFrameworkCore;
namespace ElRehabPrinting.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
     : base(options)
        {
        }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Attendance> Attendances { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
        public virtual DbSet<AuditLog> AuditLogs { get; set; }
        public virtual DbSet<DesignFile> DesignFiles { get; set; }
        public virtual DbSet<InventoryItem> InventoryItems { get; set; }
        public virtual DbSet<OrderOption> OrderOptions { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<ProductionJob> ProductionJobs { get; set; }
        public virtual DbSet<ProductMaterialRequirement> ProductMaterialRequirements { get; set; }
        public virtual DbSet<ProductOption> ProductOptions { get; set; }
        public virtual DbSet<Purchase> Purchases { get; set; }

     
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            //User
            #region User-Employee One-to-One Relationship
            modelBuilder.Entity<User>().HasOne(u => u.Employee)
                .WithOne(e => e.User).HasForeignKey<Employee>(e => e.User_Id)
                .IsRequired().OnDelete(DeleteBehavior.Restrict);
            #endregion

            #region AuditLog-User one to many 
            modelBuilder.Entity<AuditLog>().HasOne(a => a.Actor)
                .WithMany(u => u.AuditLogs).HasForeignKey(a => a.Actor_User_Id)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            #endregion

            #region DesignFile-User one to many 
            modelBuilder.Entity<DesignFile>().HasOne(d => d.Uploaded_By)
                .WithMany(u => u.DesignFiles).HasForeignKey(d => d.User_Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            #endregion

            #region Order-User one to many (OrderPlaced,Approved By (Nullable))

            modelBuilder.Entity<Order>().HasOne(o => o.User)
                    .WithMany(u => u.OrdersPlaced).HasForeignKey(o => o.User_Id)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>().HasOne(o => o.Approver)
                .WithMany(u => u.ApprovedOrders).HasForeignKey(o => o.Approved_By)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            #endregion

            #region   Payment-User one to many
            modelBuilder.Entity<Payment>().HasOne(p => p.User)
                .WithMany(u => u.Payments).HasForeignKey(p => p.User_Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            #endregion

            #region Purchase-User one to many(Recorded Purchases)
            modelBuilder.Entity<Purchase>().HasOne(p => p.RecordedByUser).
                    WithMany(u => u.RecordedPurchases).HasForeignKey(p => p.Recorder_By)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

            #endregion

            #region ProductionJob-User one to many(AssignedJobs Nullable)
            modelBuilder.Entity<ProductionJob>().HasOne(p => p.AssignedWorker)
            .WithMany(u => u.AssignedJobs).HasForeignKey(p => p.Assigned_Worker_Id)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
            #endregion

            #region ProductionJob-User one to many(Created_By_Supervisor_Id)
            modelBuilder.Entity<ProductionJob>().HasOne(p => p.CreatedBySupervisor)
                .WithMany(u => u.SupervisedJobs).HasForeignKey(p => p.Created_By_Supervisor_Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            #endregion

            //Employee
            #region Attendance-Employee one to many
            modelBuilder.Entity<Attendance>().HasOne(a => a.Employee)
                .WithMany(e => e.Attendances).HasForeignKey(a => a.Employee_Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            #endregion

            //Product
            #region Product - Orders one to many
            modelBuilder.Entity<Order>().HasOne(o => o.Product).
            WithMany(p => p.Orders).HasForeignKey(o => o.Product_Id).
            IsRequired().
            OnDelete(DeleteBehavior.Restrict);

            #endregion
                    modelBuilder.Entity<ProductOption>()
            .HasOne(po => po.Product)
            .WithMany(p => p.Options)
            .HasForeignKey(po => po.Product_Id)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

            #region Product to ProductMaterialRequirement one to many
            modelBuilder.Entity<ProductMaterialRequirement>().HasOne(pmr => pmr.Product)
                .WithMany(p => p.MaterialRequirements).HasForeignKey(pmr => pmr.Product_Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            #endregion
            //Order
            #region Order - OrderOptions one to many
            modelBuilder.Entity<OrderOption>().HasOne(oo => oo.Order)
                .WithMany(o => o.OrderOptions).HasForeignKey(oo => oo.Order_Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            #endregion

            #region Order - DesignFiles one to one
            modelBuilder.Entity<DesignFile>().HasOne(d => d.Order)
              .WithOne(o => o.DesignFile).HasForeignKey<DesignFile>(d => d.Order_Id)
              .IsRequired()
              .OnDelete(DeleteBehavior.Cascade);
            #endregion

            #region Order- ProductionJob one to one
            modelBuilder.Entity<ProductionJob>().HasOne(pj => pj.Order)
                .WithOne(o => o.ProductionJob).HasForeignKey<ProductionJob>(pj => pj.Order_Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            #endregion

            #region Order-Payments one to one
            modelBuilder.Entity<Payment>().HasOne(p => p.Order)
                .WithOne(o => o.Payment).HasForeignKey<Payment>(p => p.Order_Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            #endregion

            //ProductOption
            #region  ProductOption - OrderOption many to one
            modelBuilder.Entity<OrderOption>().HasOne(o => o.ProductOption)
                .WithMany(po => po.OrderOptions).HasForeignKey(o => o.Option_Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            #endregion
                modelBuilder.Entity<ProductOption>()
        .HasQueryFilter(x => x.Is_Active);

            //InventoryItem

            #region ProductMaterialRequirement - InventoryItem one to many
            modelBuilder.Entity<ProductMaterialRequirement>().HasOne(pmr => pmr.InventoryItem)
                .WithMany(i => i.MaterialRequirements).HasForeignKey(pmr => pmr.Inventory_Item_Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            #endregion

            #region Purchase - InventoryItem one to many
            modelBuilder.Entity<Purchase>().HasOne(p => p.InventoryItem)
                .WithMany(i => i.Purchases).HasForeignKey(p => p.Inventory_Item_Id)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            #endregion

            // =====================================================================
            // JUNCTION TABLE UNIQUE INDEXES
            // =====================================================================

            #region OrderOption — unique composite index
            modelBuilder.Entity<OrderOption>()
                .HasIndex(oo => new { oo.Order_Id, oo.Option_Id })
                .IsUnique();
            #endregion

            #region ProductMaterialRequirement — unique composite index
            modelBuilder.Entity<ProductMaterialRequirement>()
                .HasIndex(pmr => new { pmr.Product_Id, pmr.Inventory_Item_Id })
                .IsUnique();
            #endregion

            // =====================================================================
            // DECIMAL PRECISION — must match your schema exactly
            // Without these EF generates spurious migrations every time
            // =====================================================================

            #region Decimal column types
            modelBuilder.Entity<Employee>().Property(u => u.Salary)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<Order>().Property(o => o.Total_Price)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<Payment>().Property(p => p.Amount)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<Product>().Property(p => p.Thumbnail_Price)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<ProductOption>().Property(po => po.Price_Modifier)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<OrderOption>().Property(oo => oo.Option_Modifier_Snapshot)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<InventoryItem>().Property(i => i.Quantity_In_Stock)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<InventoryItem>().Property(i => i.Reorder_Threshold)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<InventoryItem>().Property(i => i.Unit_Cost)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<ProductMaterialRequirement>().Property(pmr => pmr.Quantity_Per_Unit)
                .HasColumnType("decimal(12,4)");   // 4 decimal places per schema

            modelBuilder.Entity<Purchase>().Property(p => p.Quantity_Purchased)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<Purchase>().Property(p => p.Unit_Cost)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<Purchase>().Property(p => p.Total_Cost)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<Employee>().Property(e => e.Salary)
                .HasColumnType("decimal(12,2)");
            #endregion

            // =====================================================================
            // SOFT DELETE GLOBAL QUERY FILTERS
            // =====================================================================

            #region Global query filters
            modelBuilder.Entity<User>().HasQueryFilter(u => !u.Is_Deleted);
            modelBuilder.Entity<Product>().HasQueryFilter(p => p.Is_Active);
            modelBuilder.Entity<ProductOption>().HasQueryFilter(po => po.Is_Active);
            modelBuilder.Entity<Employee>().HasQueryFilter(e => e.Is_Active);
            #endregion


            base.OnModelCreating(modelBuilder);
        }
    }
}
