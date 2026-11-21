using HardwareToolsStore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HardwareToolsStore.API.Data;

public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Category>().HasIndex(c => c.Name).IsUnique();

        b.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
        b.Entity<Product>()
            .HasOne(p => p.Category).WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<Customer>().HasIndex(c => c.Email).IsUnique();
        b.Entity<Customer>().Property(c => c.FullName).HasMaxLength(100);
        b.Entity<Customer>().Property(c => c.Email).HasMaxLength(200);
        b.Entity<Customer>().Property(c => c.Address).HasMaxLength(300);

        // "Order" is a reserved SQL word, so use a plural table name
        b.Entity<Order>().ToTable("Orders");
        b.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);
        b.Entity<Order>()
            .HasOne(o => o.Customer).WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);
        b.Entity<OrderItem>()
            .HasOne(i => i.Order).WithMany(o => o.Items)
            .HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<OrderItem>()
            .HasOne(i => i.Product).WithMany(p => p.OrderItems)
            .HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<Customer>().Property(c => c.PasswordHash).HasMaxLength(200);

        // Seed data
        b.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Hand Tools" },
            new Category { Id = 2, Name = "Power Tools" },
            new Category { Id = 3, Name = "Safety Gear" },
            new Category { Id = 4, Name = "Measuring & Layout" });

        b.Entity<Product>().HasData(
            P(1, "Claw Hammer", "16 oz forged steel claw hammer with anti-vibration grip", 14.90m, 50, 1, "claw-hammer"),
            P(2, "Screwdriver Set", "12-piece set: slotted, Phillips and Torx with magnetic tips", 19.99m, 40, 1, "screwdriver-set"),
            P(3, "Cordless Drill", "18V brushless drill/driver with 2 batteries and charger", 89.00m, 15, 2, "cordless-drill"),
            P(4, "Circular Saw", "1400W circular saw, 190 mm blade, 0-45° bevel", 109.50m, 8, 2, "circular-saw"),
            P(5, "Safety Glasses", "Anti-scratch, anti-fog polycarbonate safety glasses", 6.50m, 100, 3, "safety-glasses"),
            P(6, "Work Gloves", "Reinforced leather work gloves, size L", 12.00m, 60, 3, "work-gloves"),
            P(7, "Adjustable Wrench", "250 mm chrome-vanadium adjustable wrench, 30 mm jaw", 16.50m, 35, 1, "adjustable-wrench"),
            P(8, "Combination Pliers", "200 mm combination pliers with insulated handles", 11.90m, 45, 1, "combination-pliers"),
            P(9, "Hand Saw", "500 mm universal hand saw with hardened teeth", 18.00m, 25, 1, "hand-saw"),
            P(10, "Utility Knife", "Retractable utility knife with 10 spare blades", 7.90m, 80, 1, "utility-knife"),
            P(11, "Hex Key Set", "9-piece metric ball-end hex key set (1.5-10 mm)", 9.50m, 55, 1, "hex-key-set"),
            P(12, "Socket Set", "40-piece 1/4\" and 1/2\" socket set with ratchets in a case", 49.90m, 18, 1, "socket-set"),
            P(13, "Angle Grinder", "850W 125 mm angle grinder with side handle and guard", 59.90m, 14, 2, "angle-grinder"),
            P(14, "Jigsaw", "650W variable-speed jigsaw with pendulum action", 69.00m, 12, 2, "jigsaw"),
            P(15, "Orbital Sander", "300W random orbital sander, 125 mm pad, dust bag", 54.50m, 16, 2, "orbital-sander"),
            P(16, "Impact Driver", "18V impact driver, 180 Nm, 1/4\" hex chuck", 99.00m, 9, 2, "impact-driver"),
            P(17, "Heat Gun", "2000W heat gun with 2 temperature settings and nozzles", 34.90m, 20, 2, "heat-gun"),
            P(18, "Hard Hat", "EN 397 safety helmet with adjustable ratchet headband", 15.90m, 40, 3, "hard-hat"),
            P(19, "Ear Defenders", "Foldable ear defenders, SNR 30 dB", 13.50m, 50, 3, "ear-defenders"),
            P(20, "FFP2 Dust Masks", "Pack of 10 FFP2 masks with exhalation valve", 14.00m, 70, 3, "dust-mask"),
            P(21, "Hi-Vis Vest", "High-visibility safety vest with reflective strips", 5.90m, 90, 3, "hi-vis-vest"),
            P(22, "Tape Measure", "5 m steel tape measure with belt clip and lock", 8.75m, 60, 4, "tape-measure"),
            P(23, "Spirit Level", "600 mm aluminium spirit level with 3 vials", 17.90m, 30, 4, "spirit-level"),
            P(24, "Laser Distance Meter", "40 m laser distance meter with area/volume modes", 44.90m, 15, 4, "laser-distance-meter"),
            P(25, "Carpenter's Square", "300 mm stainless steel try square", 10.50m, 35, 4, "carpenters-square"));
    }

    private static Product P(int id, string name, string description, decimal price, int stock, int categoryId, string image) =>
        new()
        {
            Id = id, Name = name, Description = description, Price = price,
            StockQuantity = stock, CategoryId = categoryId, ImageUrl = $"/images/products/{image}.svg"
        };
}
