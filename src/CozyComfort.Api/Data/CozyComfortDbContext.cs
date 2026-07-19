using CozyComfort.Api.Models;
using CozyComfort.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.Api.Data;

public sealed class CozyComfortDbContext(DbContextOptions<CozyComfortDbContext> options) : DbContext(options)
{
    public DbSet<BlanketModel> BlanketModels => Set<BlanketModel>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<CustomerOrder> CustomerOrders => Set<CustomerOrder>();
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
    public DbSet<NotificationMessage> NotificationMessages => Set<NotificationMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BlanketModel>(entity =>
        {
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Id).ValueGeneratedNever();
            entity.Property(product => product.Name).HasMaxLength(120).IsRequired();
            entity.Property(product => product.Material).HasMaxLength(120).IsRequired();
            entity.Property(product => product.Size).HasMaxLength(60).IsRequired();
            entity.Property(product => product.Price).HasColumnType("decimal(18,2)");
            entity.Property(product => product.ImageUrl).HasMaxLength(500).IsRequired();
            entity.Property(product => product.Description).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Id).ValueGeneratedNever();
            entity.Property(item => item.OwnerType).HasMaxLength(60).IsRequired();
            entity.Property(item => item.OwnerName).HasMaxLength(120).IsRequired();
            entity.HasOne<BlanketModel>()
                .WithMany()
                .HasForeignKey(item => item.BlanketModelId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CustomerOrder>(entity =>
        {
            entity.HasKey(order => order.Id);
            entity.Property(order => order.Id).ValueGeneratedNever();
            entity.Property(order => order.CustomerName).HasMaxLength(120).IsRequired();
            entity.Property(order => order.CustomerEmail).HasMaxLength(160).IsRequired();
            entity.Property(order => order.TotalAmount).HasColumnType("decimal(18,2)");
            entity.Property(order => order.Status).HasMaxLength(80).IsRequired();
            entity.Property(order => order.Message).HasMaxLength(500).IsRequired();
            entity.HasOne<BlanketModel>()
                .WithMany()
                .HasForeignKey(order => order.BlanketModelId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ServiceRequest>(entity =>
        {
            entity.HasKey(request => request.Id);
            entity.Property(request => request.Id).ValueGeneratedNever();
            entity.Property(request => request.SourceRole).HasMaxLength(60).IsRequired();
            entity.Property(request => request.TargetRole).HasMaxLength(60).IsRequired();
            entity.Property(request => request.Status).HasMaxLength(80).IsRequired();
            entity.Property(request => request.Notes).HasMaxLength(800).IsRequired();
            entity.HasOne<BlanketModel>()
                .WithMany()
                .HasForeignKey(request => request.BlanketModelId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CustomerOrder>()
                .WithMany()
                .HasForeignKey(request => request.RelatedOrderId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<NotificationMessage>(entity =>
        {
            entity.HasKey(message => message.Id);
            entity.Property(message => message.Id).ValueGeneratedNever();
            entity.Property(message => message.Role).HasMaxLength(60).IsRequired();
            entity.Property(message => message.Title).HasMaxLength(160).IsRequired();
            entity.Property(message => message.Message).HasMaxLength(500).IsRequired();
        });

        Seed(modelBuilder);
    }

    private static void Seed(ModelBuilder modelBuilder)
    {
        var data = SeedData.Create();

        modelBuilder.Entity<BlanketModel>().HasData(data.BlanketModels);
        modelBuilder.Entity<InventoryItem>().HasData(data.Inventory);
    }
}
