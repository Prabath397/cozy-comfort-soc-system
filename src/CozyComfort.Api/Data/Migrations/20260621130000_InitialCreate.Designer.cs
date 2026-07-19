using System;
using CozyComfort.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CozyComfort.Api.Data.Migrations;

[DbContext(typeof(CozyComfortDbContext))]
[Migration("20260621130000_InitialCreate")]
partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        modelBuilder.Entity("CozyComfort.Api.Models.BlanketModel", b =>
        {
            b.Property<int>("Id").ValueGeneratedNever().HasColumnType("int");
            b.Property<string>("Description").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<string>("ImageUrl").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<int>("LeadTimeDays").HasColumnType("int");
            b.Property<string>("Material").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
            b.Property<string>("Name").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
            b.Property<decimal>("Price").HasColumnType("decimal(18,2)");
            b.Property<int>("ProductionCapacityPerDay").HasColumnType("int");
            b.Property<string>("Size").IsRequired().HasMaxLength(60).HasColumnType("nvarchar(60)");
            b.HasKey("Id");
            b.ToTable("BlanketModels");
            b.HasData(
                new { Id = 1, Description = "Soft everyday blanket for bedrooms and guest rooms.", ImageUrl = "https://images.unsplash.com/photo-1583847268964-b28dc8f51f92?auto=format&fit=crop&w=900&q=80", LeadTimeDays = 2, Material = "Cotton fleece", Name = "CloudWeave Classic", Price = 64.99m, ProductionCapacityPerDay = 80, Size = "Queen" },
                new { Id = 2, Description = "Premium warm blanket for cold weather and boutique stores.", ImageUrl = "https://images.unsplash.com/photo-1540574163026-643ea20ade25?auto=format&fit=crop&w=900&q=80", LeadTimeDays = 5, Material = "Merino wool", Name = "Alpine Wool Luxe", Price = 119.50m, ProductionCapacityPerDay = 35, Size = "King" },
                new { Id = 3, Description = "Lightweight breathable blanket for warm climates.", ImageUrl = "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=900&q=80", LeadTimeDays = 3, Material = "Bamboo blend", Name = "Bamboo Breeze", Price = 79.00m, ProductionCapacityPerDay = 60, Size = "Double" },
                new { Id = 4, Description = "Colorful child-friendly blanket with easy care fabric.", ImageUrl = "https://images.unsplash.com/photo-1616046229478-9901c5536a45?auto=format&fit=crop&w=900&q=80", LeadTimeDays = 2, Material = "Hypoallergenic microfiber", Name = "Kids Snuggle", Price = 39.95m, ProductionCapacityPerDay = 100, Size = "Single" },
                new { Id = 5, Description = "Durable bulk blanket designed for hotels and repeat washing.", ImageUrl = "https://images.unsplash.com/photo-1595526114035-0d45ed16cfbf?auto=format&fit=crop&w=900&q=80", LeadTimeDays = 4, Material = "Cotton-polyester blend", Name = "Hotel Comfort Pro", Price = 54.75m, ProductionCapacityPerDay = 120, Size = "Queen" },
                new { Id = 6, Description = "Compact throw blanket for travel, camping, and gift packs.", ImageUrl = "https://images.unsplash.com/photo-1519710164239-da123dc03ef4?auto=format&fit=crop&w=900&q=80", LeadTimeDays = 1, Material = "Thermal acrylic", Name = "Thermal Travel Throw", Price = 29.99m, ProductionCapacityPerDay = 150, Size = "Throw" });
        });

        modelBuilder.Entity("CozyComfort.Api.Models.CustomerOrder", b =>
        {
            b.Property<int>("Id").ValueGeneratedNever().HasColumnType("int");
            b.Property<int>("BlanketModelId").HasColumnType("int");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<string>("CustomerEmail").IsRequired().HasMaxLength(160).HasColumnType("nvarchar(160)");
            b.Property<string>("CustomerName").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
            b.Property<bool>("CustomerNotified").HasColumnType("bit");
            b.Property<string>("Message").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<int>("Quantity").HasColumnType("int");
            b.Property<string>("Status").IsRequired().HasMaxLength(80).HasColumnType("nvarchar(80)");
            b.Property<decimal>("TotalAmount").HasColumnType("decimal(18,2)");
            b.Property<DateTime>("UpdatedAt").HasColumnType("datetime2");
            b.HasKey("Id");
            b.HasIndex("BlanketModelId");
            b.ToTable("CustomerOrders");
        });

        modelBuilder.Entity("CozyComfort.Api.Models.InventoryItem", b =>
        {
            b.Property<int>("Id").ValueGeneratedNever().HasColumnType("int");
            b.Property<int>("BlanketModelId").HasColumnType("int");
            b.Property<string>("OwnerName").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
            b.Property<string>("OwnerType").IsRequired().HasMaxLength(60).HasColumnType("nvarchar(60)");
            b.Property<int>("Quantity").HasColumnType("int");
            b.HasKey("Id");
            b.HasIndex("BlanketModelId");
            b.ToTable("InventoryItems");
            b.HasData(
                new { Id = 1, BlanketModelId = 1, OwnerName = "Cozy Retail Store", OwnerType = "Seller", Quantity = 7 },
                new { Id = 2, BlanketModelId = 2, OwnerName = "Cozy Retail Store", OwnerType = "Seller", Quantity = 1 },
                new { Id = 3, BlanketModelId = 3, OwnerName = "Cozy Retail Store", OwnerType = "Seller", Quantity = 4 },
                new { Id = 4, BlanketModelId = 4, OwnerName = "Cozy Retail Store", OwnerType = "Seller", Quantity = 10 },
                new { Id = 5, BlanketModelId = 5, OwnerName = "Cozy Retail Store", OwnerType = "Seller", Quantity = 2 },
                new { Id = 6, BlanketModelId = 6, OwnerName = "Cozy Retail Store", OwnerType = "Seller", Quantity = 8 },
                new { Id = 7, BlanketModelId = 1, OwnerName = "Metro Blanket Distributors", OwnerType = "Distributor", Quantity = 50 },
                new { Id = 8, BlanketModelId = 2, OwnerName = "Metro Blanket Distributors", OwnerType = "Distributor", Quantity = 8 },
                new { Id = 9, BlanketModelId = 3, OwnerName = "Metro Blanket Distributors", OwnerType = "Distributor", Quantity = 20 },
                new { Id = 10, BlanketModelId = 4, OwnerName = "Metro Blanket Distributors", OwnerType = "Distributor", Quantity = 40 },
                new { Id = 11, BlanketModelId = 5, OwnerName = "Metro Blanket Distributors", OwnerType = "Distributor", Quantity = 5 },
                new { Id = 12, BlanketModelId = 6, OwnerName = "Metro Blanket Distributors", OwnerType = "Distributor", Quantity = 60 },
                new { Id = 13, BlanketModelId = 1, OwnerName = "Cozy Comfort Factory", OwnerType = "Manufacturer", Quantity = 300 },
                new { Id = 14, BlanketModelId = 2, OwnerName = "Cozy Comfort Factory", OwnerType = "Manufacturer", Quantity = 35 },
                new { Id = 15, BlanketModelId = 3, OwnerName = "Cozy Comfort Factory", OwnerType = "Manufacturer", Quantity = 220 },
                new { Id = 16, BlanketModelId = 4, OwnerName = "Cozy Comfort Factory", OwnerType = "Manufacturer", Quantity = 500 },
                new { Id = 17, BlanketModelId = 5, OwnerName = "Cozy Comfort Factory", OwnerType = "Manufacturer", Quantity = 180 },
                new { Id = 18, BlanketModelId = 6, OwnerName = "Cozy Comfort Factory", OwnerType = "Manufacturer", Quantity = 420 });
        });

        modelBuilder.Entity("CozyComfort.Api.Models.NotificationMessage", b =>
        {
            b.Property<int>("Id").ValueGeneratedNever().HasColumnType("int");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<bool>("IsRead").HasColumnType("bit");
            b.Property<string>("Message").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<string>("Role").IsRequired().HasMaxLength(60).HasColumnType("nvarchar(60)");
            b.Property<string>("Title").IsRequired().HasMaxLength(160).HasColumnType("nvarchar(160)");
            b.HasKey("Id");
            b.ToTable("NotificationMessages");
        });

        modelBuilder.Entity("CozyComfort.Api.Models.ServiceRequest", b =>
        {
            b.Property<int>("Id").ValueGeneratedNever().HasColumnType("int");
            b.Property<int>("BlanketModelId").HasColumnType("int");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<string>("Notes").IsRequired().HasMaxLength(800).HasColumnType("nvarchar(800)");
            b.Property<int?>("RelatedOrderId").HasColumnType("int");
            b.Property<int>("Quantity").HasColumnType("int");
            b.Property<string>("SourceRole").IsRequired().HasMaxLength(60).HasColumnType("nvarchar(60)");
            b.Property<string>("Status").IsRequired().HasMaxLength(80).HasColumnType("nvarchar(80)");
            b.Property<string>("TargetRole").IsRequired().HasMaxLength(60).HasColumnType("nvarchar(60)");
            b.Property<DateTime>("UpdatedAt").HasColumnType("datetime2");
            b.HasKey("Id");
            b.HasIndex("BlanketModelId");
            b.HasIndex("RelatedOrderId");
            b.ToTable("ServiceRequests");
        });

        modelBuilder.Entity("CozyComfort.Api.Models.CustomerOrder", b =>
        {
            b.HasOne("CozyComfort.Api.Models.BlanketModel", null)
                .WithMany()
                .HasForeignKey("BlanketModelId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity("CozyComfort.Api.Models.InventoryItem", b =>
        {
            b.HasOne("CozyComfort.Api.Models.BlanketModel", null)
                .WithMany()
                .HasForeignKey("BlanketModelId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity("CozyComfort.Api.Models.ServiceRequest", b =>
        {
            b.HasOne("CozyComfort.Api.Models.BlanketModel", null)
                .WithMany()
                .HasForeignKey("BlanketModelId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.HasOne("CozyComfort.Api.Models.CustomerOrder", null)
                .WithMany()
                .HasForeignKey("RelatedOrderId")
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
