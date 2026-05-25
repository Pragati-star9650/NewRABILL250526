using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using RABillProject.Models;

namespace RABillProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<PropertyType> PropertyTypes { get; set; }
        public DbSet<WorkType> WorkTypes { get; set; }
        public DbSet<WorkStages> WorkStages { get; set; }
        public DbSet<Models.WorkOrder> WorkOrders { get; set; }
        public DbSet<WorkOrderItem> WorkOrderItems { get; set; }
        public DbSet<WorkOrderAbstractRow> WorkOrderAbstractRows { get; set; }
        public DbSet<WorkOrderGroup> WorkOrderGroups { get; set; }
        public DbSet<WorkOrderSection> WorkOrderSections { get; set; }
        public DbSet<WorkOrderLine> WorkOrderLines { get; set; }
        public DbSet<JobTask> JobTasks { get; set; }
        public DbSet<InspectionEntry> InspectionEntries { get; set; }

        public DbSet<PropertyWorkStatus> PropertyWorkStatus { get; set; }

        public DbSet<Tab> Tabs { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<Company> Companies { get; set; }

        public DbSet<UserProjectAccess> UserProjectAccess { get; set; }

        public DbSet<UserPermission> UserPermissions { get; set; }

        public DbSet<UserProjectPermission> UserProjectPermissions { get; set; }
        // 👇 ADD THIS PART
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<WorkOrderAbstractRow>()
                .Property(p => p.BreakupPercent)
                .HasPrecision(18, 4);

            modelBuilder.Entity<WorkOrderSection>()
                .Property(p => p.BreakupPercent)
                .HasPrecision(18, 4);
        }
    }
}