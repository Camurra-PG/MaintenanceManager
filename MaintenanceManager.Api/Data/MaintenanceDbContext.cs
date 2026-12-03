using System.Data.Common;
using MaintenanceManager.Core;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceManager.Api.Data;

public class MaintenanceDbContext : DbContext
{
    public MaintenanceDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Machine> Machines => Set<Machine>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Machine>(entity =>
        {
            entity.Property(m => m.Name).HasMaxLength(100);
            entity.Property(m => m.Location).HasMaxLength(100);
        });
        modelBuilder.Entity<WorkOrder>(entity =>
            {
                entity.Property(w => w.Title).HasMaxLength(200);
                entity.Property(w => w.Status).HasConversion<string>();
                entity.Property(w => w.Priority).HasConversion<string>();
                entity.HasOne<Machine>().WithMany().HasForeignKey(w => w.MachineId);

            }
        );
    }

}