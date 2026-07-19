using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CozyComfort.Api.Data.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "BlanketModels",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Material = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Size = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                ProductionCapacityPerDay = table.Column<int>(type: "int", nullable: false),
                LeadTimeDays = table.Column<int>(type: "int", nullable: false),
                ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BlanketModels", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "NotificationMessages",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                Role = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                Title = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                IsRead = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NotificationMessages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CustomerOrders",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                CustomerName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                CustomerEmail = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                BlanketModelId = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Status = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                CustomerNotified = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomerOrders", x => x.Id);
                table.ForeignKey(
                    name: "FK_CustomerOrders_BlanketModels_BlanketModelId",
                    column: x => x.BlanketModelId,
                    principalTable: "BlanketModels",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "InventoryItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                OwnerType = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                OwnerName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                BlanketModelId = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_InventoryItems_BlanketModels_BlanketModelId",
                    column: x => x.BlanketModelId,
                    principalTable: "BlanketModels",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ServiceRequests",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                SourceRole = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                TargetRole = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                BlanketModelId = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                RelatedOrderId = table.Column<int>(type: "int", nullable: true),
                Status = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Notes = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceRequests", x => x.Id);
                table.ForeignKey(
                    name: "FK_ServiceRequests_BlanketModels_BlanketModelId",
                    column: x => x.BlanketModelId,
                    principalTable: "BlanketModels",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ServiceRequests_CustomerOrders_RelatedOrderId",
                    column: x => x.RelatedOrderId,
                    principalTable: "CustomerOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "BlanketModels",
            columns: new[] { "Id", "Description", "ImageUrl", "LeadTimeDays", "Material", "Name", "Price", "ProductionCapacityPerDay", "Size" },
            values: new object[,]
            {
                { 1, "Soft everyday blanket for bedrooms and guest rooms.", "https://images.unsplash.com/photo-1583847268964-b28dc8f51f92?auto=format&fit=crop&w=900&q=80", 2, "Cotton fleece", "CloudWeave Classic", 64.99m, 80, "Queen" },
                { 2, "Premium warm blanket for cold weather and boutique stores.", "https://images.unsplash.com/photo-1540574163026-643ea20ade25?auto=format&fit=crop&w=900&q=80", 5, "Merino wool", "Alpine Wool Luxe", 119.50m, 35, "King" },
                { 3, "Lightweight breathable blanket for warm climates.", "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=900&q=80", 3, "Bamboo blend", "Bamboo Breeze", 79.00m, 60, "Double" },
                { 4, "Colorful child-friendly blanket with easy care fabric.", "https://images.unsplash.com/photo-1616046229478-9901c5536a45?auto=format&fit=crop&w=900&q=80", 2, "Hypoallergenic microfiber", "Kids Snuggle", 39.95m, 100, "Single" },
                { 5, "Durable bulk blanket designed for hotels and repeat washing.", "https://images.unsplash.com/photo-1595526114035-0d45ed16cfbf?auto=format&fit=crop&w=900&q=80", 4, "Cotton-polyester blend", "Hotel Comfort Pro", 54.75m, 120, "Queen" },
                { 6, "Compact throw blanket for travel, camping, and gift packs.", "https://images.unsplash.com/photo-1519710164239-da123dc03ef4?auto=format&fit=crop&w=900&q=80", 1, "Thermal acrylic", "Thermal Travel Throw", 29.99m, 150, "Throw" }
            });

        migrationBuilder.InsertData(
            table: "InventoryItems",
            columns: new[] { "Id", "BlanketModelId", "OwnerName", "OwnerType", "Quantity" },
            values: new object[,]
            {
                { 1, 1, "Cozy Retail Store", "Seller", 7 },
                { 2, 2, "Cozy Retail Store", "Seller", 1 },
                { 3, 3, "Cozy Retail Store", "Seller", 4 },
                { 4, 4, "Cozy Retail Store", "Seller", 10 },
                { 5, 5, "Cozy Retail Store", "Seller", 2 },
                { 6, 6, "Cozy Retail Store", "Seller", 8 },
                { 7, 1, "Metro Blanket Distributors", "Distributor", 50 },
                { 8, 2, "Metro Blanket Distributors", "Distributor", 8 },
                { 9, 3, "Metro Blanket Distributors", "Distributor", 20 },
                { 10, 4, "Metro Blanket Distributors", "Distributor", 40 },
                { 11, 5, "Metro Blanket Distributors", "Distributor", 5 },
                { 12, 6, "Metro Blanket Distributors", "Distributor", 60 },
                { 13, 1, "Cozy Comfort Factory", "Manufacturer", 300 },
                { 14, 2, "Cozy Comfort Factory", "Manufacturer", 35 },
                { 15, 3, "Cozy Comfort Factory", "Manufacturer", 220 },
                { 16, 4, "Cozy Comfort Factory", "Manufacturer", 500 },
                { 17, 5, "Cozy Comfort Factory", "Manufacturer", 180 },
                { 18, 6, "Cozy Comfort Factory", "Manufacturer", 420 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_CustomerOrders_BlanketModelId",
            table: "CustomerOrders",
            column: "BlanketModelId");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryItems_BlanketModelId",
            table: "InventoryItems",
            column: "BlanketModelId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequests_BlanketModelId",
            table: "ServiceRequests",
            column: "BlanketModelId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequests_RelatedOrderId",
            table: "ServiceRequests",
            column: "RelatedOrderId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "InventoryItems");
        migrationBuilder.DropTable(name: "NotificationMessages");
        migrationBuilder.DropTable(name: "ServiceRequests");
        migrationBuilder.DropTable(name: "CustomerOrders");
        migrationBuilder.DropTable(name: "BlanketModels");
    }
}
