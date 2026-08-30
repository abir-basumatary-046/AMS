using Microsoft.EntityFrameworkCore;
using Backend.DataAccess.Entities;

namespace Backend.DataAccess.DbContext
{
    public class ApplicationDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<Asset> Assets { get; set; } = null!;
        public DbSet<AssetAssignment> AssetAssignments { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Employees
            modelBuilder.Entity<Employee>(b =>
            {
                b.ToTable("Employees");
                b.HasKey(e => e.EmployeeId);
                b.Property(e => e.EmployeeId).ValueGeneratedOnAdd();
                b.Property(e => e.EmployeeCode).IsRequired();
                b.HasIndex(e => e.EmployeeCode).IsUnique();
                b.Property(e => e.Email).IsRequired();
                b.HasIndex(e => e.Email).IsUnique();
                b.Property(e => e.Name).IsRequired();
            });

            // Assets
            modelBuilder.Entity<Asset>(b =>
            {
                b.ToTable("Assets");
                b.HasKey(a => a.AssetId);
                b.Property(a => a.AssetId).ValueGeneratedOnAdd();
                b.Property(a => a.AssetTag).IsRequired();
                b.HasIndex(a => a.AssetTag).IsUnique();
                b.Property(a => a.AssetName).IsRequired();
                b.Property(a => a.PurchaseCost).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
                b.HasCheckConstraint("CK_Assets_PurchaseCost_NonNegative", "[PurchaseCost] >= 0");
                b.HasIndex(a => a.AssetType);
                b.HasIndex(a => a.Status);
            });

            // AssetAssignments
            modelBuilder.Entity<AssetAssignment>(b =>
            {
                b.ToTable("AssetAssignments");
                b.HasKey(x => x.AssignmentId);
                b.Property(x => x.AssignmentId).ValueGeneratedOnAdd();

                b.HasOne(x => x.Asset)
                    .WithMany()
                    .HasForeignKey(x => x.AssetId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(x => x.Employee)
                    .WithMany()
                    .HasForeignKey(x => x.EmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasIndex(x => x.EmployeeId);
                b.HasIndex(x => x.AssignedDate);

                // Enforce single active assignment per asset (ReturnedDate IS NULL)
                b.HasIndex(x => x.AssetId)
                    .IsUnique()
                    .HasFilter("[ReturnedDate] IS NULL");
            });

            // Seed data: Employees
            modelBuilder.Entity<Employee>().HasData(
                new Employee { EmployeeId = 1, EmployeeCode = "E001", Name = "Alice Nguyen", Email = "alice@example.com", Department = "IT", JoiningDate = new System.DateTime(2020,1,15), IsActive = true },
                new Employee { EmployeeId = 2, EmployeeCode = "E002", Name = "Bob Singh", Email = "bob@example.com", Department = "HR", JoiningDate = new System.DateTime(2019,3,10), IsActive = true },
                new Employee { EmployeeId = 3, EmployeeCode = "E003", Name = "Carol Lee", Email = "carol@example.com", Department = "Finance", JoiningDate = new System.DateTime(2021,6,1), IsActive = true },
                new Employee { EmployeeId = 4, EmployeeCode = "E004", Name = "David Park", Email = "david@example.com", Department = "Operations", JoiningDate = new System.DateTime(2018,11,5), IsActive = true },
                new Employee { EmployeeId = 5, EmployeeCode = "E005", Name = "Eva Gomez", Email = "eva@example.com", Department = "IT", JoiningDate = new System.DateTime(2022,2,20), IsActive = true }
            );

            // Seed data: Assets
            modelBuilder.Entity<Asset>().HasData(
                new Asset { AssetId = 1, AssetTag = "AT-1001", AssetName = "Dell XPS 13", AssetType = "Laptop", PurchaseDate = new System.DateTime(2023,1,10), PurchaseCost = 1200m, Status = "Available", Condition = "Good" },
                new Asset { AssetId = 2, AssetTag = "AT-1002", AssetName = "HP Monitor 24", AssetType = "Monitor", PurchaseDate = new System.DateTime(2022,5,3), PurchaseCost = 200m, Status = "Available", Condition = "Good" },
                new Asset { AssetId = 3, AssetTag = "AT-1003", AssetName = "iPhone 13", AssetType = "Mobile", PurchaseDate = new System.DateTime(2022,9,12), PurchaseCost = 800m, Status = "Available", Condition = "Good" },
                new Asset { AssetId = 4, AssetTag = "AT-1004", AssetName = "iPad Air", AssetType = "Tablet", PurchaseDate = new System.DateTime(2021,7,20), PurchaseCost = 600m, Status = "UnderRepair", Condition = "Fair" },
                new Asset { AssetId = 5, AssetTag = "AT-1005", AssetName = "Lenovo ThinkPad", AssetType = "Laptop", PurchaseDate = new System.DateTime(2020,3,15), PurchaseCost = 900m, Status = "Assigned", Condition = "Good" },
                new Asset { AssetId = 6, AssetTag = "AT-1006", AssetName = "Samsung Galaxy S21", AssetType = "Mobile", PurchaseDate = new System.DateTime(2021,2,8), PurchaseCost = 700m, Status = "Available", Condition = "Good" },
                new Asset { AssetId = 7, AssetTag = "AT-1007", AssetName = "Dell UltraSharp", AssetType = "Monitor", PurchaseDate = new System.DateTime(2019,8,30), PurchaseCost = 300m, Status = "Retired", Condition = "Damaged" },
                new Asset { AssetId = 8, AssetTag = "AT-1008", AssetName = "Generic Keyboard", AssetType = "Other", PurchaseDate = new System.DateTime(2024,1,5), PurchaseCost = 25m, Status = "Available", Condition = "New" }
            );

            // Seed data: AssetAssignments (one active assignment for AssetId=5)
            modelBuilder.Entity<AssetAssignment>().HasData(
                new AssetAssignment { AssignmentId = 1, AssetId = 5, EmployeeId = 1, AssignedDate = new System.DateTime(2024,4,1), ReturnedDate = null, Notes = "Issued for project work" }
            );
        }
    }
}
