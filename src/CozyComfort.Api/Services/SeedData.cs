using CozyComfort.Api.Models;

namespace CozyComfort.Api.Services;

public static class SeedData
{
    public static AppData Create()
    {
        return new AppData
        {
            BlanketModels =
            [
                new() { Id = 1, Name = "CloudWeave Classic", Material = "Cotton fleece", Size = "Queen", Price = 64.99m, ProductionCapacityPerDay = 80, LeadTimeDays = 2, ImageUrl = "https://images.unsplash.com/photo-1583847268964-b28dc8f51f92?auto=format&fit=crop&w=900&q=80", Description = "Soft everyday blanket for bedrooms and guest rooms." },
                new() { Id = 2, Name = "Alpine Wool Luxe", Material = "Merino wool", Size = "King", Price = 119.50m, ProductionCapacityPerDay = 35, LeadTimeDays = 5, ImageUrl = "https://images.unsplash.com/photo-1540574163026-643ea20ade25?auto=format&fit=crop&w=900&q=80", Description = "Premium warm blanket for cold weather and boutique stores." },
                new() { Id = 3, Name = "Bamboo Breeze", Material = "Bamboo blend", Size = "Double", Price = 79.00m, ProductionCapacityPerDay = 60, LeadTimeDays = 3, ImageUrl = "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=900&q=80", Description = "Lightweight breathable blanket for warm climates." },
                new() { Id = 4, Name = "Kids Snuggle", Material = "Hypoallergenic microfiber", Size = "Single", Price = 39.95m, ProductionCapacityPerDay = 100, LeadTimeDays = 2, ImageUrl = "https://images.unsplash.com/photo-1616046229478-9901c5536a45?auto=format&fit=crop&w=900&q=80", Description = "Colorful child-friendly blanket with easy care fabric." },
                new() { Id = 5, Name = "Hotel Comfort Pro", Material = "Cotton-polyester blend", Size = "Queen", Price = 54.75m, ProductionCapacityPerDay = 120, LeadTimeDays = 4, ImageUrl = "https://images.unsplash.com/photo-1595526114035-0d45ed16cfbf?auto=format&fit=crop&w=900&q=80", Description = "Durable bulk blanket designed for hotels and repeat washing." },
                new() { Id = 6, Name = "Thermal Travel Throw", Material = "Thermal acrylic", Size = "Throw", Price = 29.99m, ProductionCapacityPerDay = 150, LeadTimeDays = 1, ImageUrl = "https://images.unsplash.com/photo-1519710164239-da123dc03ef4?auto=format&fit=crop&w=900&q=80", Description = "Compact throw blanket for travel, camping, and gift packs." }
            ],
            Inventory =
            [
                new() { Id = 1, OwnerType = "Seller", OwnerName = "Cozy Retail Store", BlanketModelId = 1, Quantity = 7 },
                new() { Id = 2, OwnerType = "Seller", OwnerName = "Cozy Retail Store", BlanketModelId = 2, Quantity = 1 },
                new() { Id = 3, OwnerType = "Seller", OwnerName = "Cozy Retail Store", BlanketModelId = 3, Quantity = 4 },
                new() { Id = 4, OwnerType = "Seller", OwnerName = "Cozy Retail Store", BlanketModelId = 4, Quantity = 10 },
                new() { Id = 5, OwnerType = "Seller", OwnerName = "Cozy Retail Store", BlanketModelId = 5, Quantity = 2 },
                new() { Id = 6, OwnerType = "Seller", OwnerName = "Cozy Retail Store", BlanketModelId = 6, Quantity = 8 },
                new() { Id = 7, OwnerType = "Distributor", OwnerName = "Metro Blanket Distributors", BlanketModelId = 1, Quantity = 50 },
                new() { Id = 8, OwnerType = "Distributor", OwnerName = "Metro Blanket Distributors", BlanketModelId = 2, Quantity = 8 },
                new() { Id = 9, OwnerType = "Distributor", OwnerName = "Metro Blanket Distributors", BlanketModelId = 3, Quantity = 20 },
                new() { Id = 10, OwnerType = "Distributor", OwnerName = "Metro Blanket Distributors", BlanketModelId = 4, Quantity = 40 },
                new() { Id = 11, OwnerType = "Distributor", OwnerName = "Metro Blanket Distributors", BlanketModelId = 5, Quantity = 5 },
                new() { Id = 12, OwnerType = "Distributor", OwnerName = "Metro Blanket Distributors", BlanketModelId = 6, Quantity = 60 },
                new() { Id = 13, OwnerType = "Manufacturer", OwnerName = "Cozy Comfort Factory", BlanketModelId = 1, Quantity = 300 },
                new() { Id = 14, OwnerType = "Manufacturer", OwnerName = "Cozy Comfort Factory", BlanketModelId = 2, Quantity = 35 },
                new() { Id = 15, OwnerType = "Manufacturer", OwnerName = "Cozy Comfort Factory", BlanketModelId = 3, Quantity = 220 },
                new() { Id = 16, OwnerType = "Manufacturer", OwnerName = "Cozy Comfort Factory", BlanketModelId = 4, Quantity = 500 },
                new() { Id = 17, OwnerType = "Manufacturer", OwnerName = "Cozy Comfort Factory", BlanketModelId = 5, Quantity = 180 },
                new() { Id = 18, OwnerType = "Manufacturer", OwnerName = "Cozy Comfort Factory", BlanketModelId = 6, Quantity = 420 }
            ]
        };
    }
}
