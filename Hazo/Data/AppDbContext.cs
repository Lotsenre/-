using Microsoft.EntityFrameworkCore;
using Hazo.Models;

namespace Hazo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<WarehouseStock> WarehouseStocks => Set<WarehouseStock>();
    public DbSet<Contractor> Contractors => Set<Contractor>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<ShipmentOrder> ShipmentOrders => Set<ShipmentOrder>();
    public DbSet<ShipmentOrderItem> ShipmentOrderItems => Set<ShipmentOrderItem>();
    public DbSet<DeliveryRoute> DeliveryRoutes => Set<DeliveryRoute>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // roles
        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("roles");
            e.Property(r => r.Id).HasColumnName("id");
            e.Property(r => r.Name).HasColumnName("name").HasMaxLength(50);
            e.Property(r => r.Description).HasColumnName("description").HasMaxLength(255);
            e.HasIndex(r => r.Name).IsUnique();
        });

        // users
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.Property(u => u.Id).HasColumnName("id");
            e.Property(u => u.Login).HasColumnName("login").HasMaxLength(100);
            e.Property(u => u.PasswordHash).HasColumnName("password_hash").HasMaxLength(255);
            e.Property(u => u.FullName).HasColumnName("full_name").HasMaxLength(200);
            e.Property(u => u.RoleId).HasColumnName("role_id");
            e.Property(u => u.IsActive).HasColumnName("is_active");
            e.Property(u => u.CreatedAt).HasColumnName("created_at");
            e.Property(u => u.UpdatedAt).HasColumnName("updated_at");
            e.HasIndex(u => u.Login).IsUnique();
            e.HasIndex(u => u.RoleId);
            e.HasOne(u => u.Role).WithMany(r => r.Users).HasForeignKey(u => u.RoleId).OnDelete(DeleteBehavior.Restrict);
        });

        // categories
        modelBuilder.Entity<Category>(e =>
        {
            e.ToTable("categories");
            e.Property(c => c.Id).HasColumnName("id");
            e.Property(c => c.Name).HasColumnName("name").HasMaxLength(100);
            e.Property(c => c.Description).HasColumnName("description").HasMaxLength(255);
            e.HasIndex(c => c.Name).IsUnique();
        });

        // products
        modelBuilder.Entity<Product>(e =>
        {
            e.ToTable("products");
            e.Property(p => p.Id).HasColumnName("id");
            e.Property(p => p.Name).HasColumnName("name").HasMaxLength(200);
            e.Property(p => p.Sku).HasColumnName("sku").HasMaxLength(50);
            e.Property(p => p.CategoryId).HasColumnName("category_id");
            e.Property(p => p.Unit).HasColumnName("unit").HasMaxLength(20);
            e.Property(p => p.WeightKg).HasColumnName("weight_kg").HasColumnType("decimal(10,2)");
            e.Property(p => p.Description).HasColumnName("description");
            e.Property(p => p.CreatedAt).HasColumnName("created_at");
            e.Property(p => p.UpdatedAt).HasColumnName("updated_at");
            e.HasIndex(p => p.Sku).IsUnique();
            e.HasIndex(p => p.CategoryId);
            e.HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        // warehouses
        modelBuilder.Entity<Warehouse>(e =>
        {
            e.ToTable("warehouses");
            e.Property(w => w.Id).HasColumnName("id");
            e.Property(w => w.Name).HasColumnName("name").HasMaxLength(100);
            e.Property(w => w.Address).HasColumnName("address").HasMaxLength(300);
            e.Property(w => w.Capacity).HasColumnName("capacity");
            e.Property(w => w.CreatedAt).HasColumnName("created_at");
        });

        // warehouse_stock
        modelBuilder.Entity<WarehouseStock>(e =>
        {
            e.ToTable("warehouse_stock");
            e.Property(ws => ws.Id).HasColumnName("id");
            e.Property(ws => ws.WarehouseId).HasColumnName("warehouse_id");
            e.Property(ws => ws.ProductId).HasColumnName("product_id");
            e.Property(ws => ws.Quantity).HasColumnName("quantity");
            e.Property(ws => ws.UpdatedAt).HasColumnName("updated_at");
            e.HasIndex(ws => new { ws.WarehouseId, ws.ProductId }).IsUnique();
            e.HasIndex(ws => ws.WarehouseId);
            e.HasIndex(ws => ws.ProductId);
            e.HasOne(ws => ws.Warehouse).WithMany(w => w.Stocks).HasForeignKey(ws => ws.WarehouseId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(ws => ws.Product).WithMany(p => p.Stocks).HasForeignKey(ws => ws.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        // contractors
        modelBuilder.Entity<Contractor>(e =>
        {
            e.ToTable("contractors");
            e.Property(c => c.Id).HasColumnName("id");
            e.Property(c => c.Name).HasColumnName("name").HasMaxLength(200);
            e.Property(c => c.ContactPerson).HasColumnName("contact_person").HasMaxLength(200);
            e.Property(c => c.Phone).HasColumnName("phone").HasMaxLength(20);
            e.Property(c => c.Email).HasColumnName("email").HasMaxLength(100);
            e.Property(c => c.Address).HasColumnName("address").HasMaxLength(300);
            e.Property(c => c.Inn).HasColumnName("inn").HasMaxLength(12);
            e.Property(c => c.CreatedAt).HasColumnName("created_at");
            e.Property(c => c.UpdatedAt).HasColumnName("updated_at");
            e.HasIndex(c => c.Inn).IsUnique();
        });

        // vehicles
        modelBuilder.Entity<Vehicle>(e =>
        {
            e.ToTable("vehicles");
            e.Property(v => v.Id).HasColumnName("id");
            e.Property(v => v.PlateNumber).HasColumnName("plate_number").HasMaxLength(20);
            e.Property(v => v.Model).HasColumnName("model").HasMaxLength(100);
            e.Property(v => v.CapacityKg).HasColumnName("capacity_kg").HasColumnType("decimal(10,2)");
            e.Property(v => v.IsAvailable).HasColumnName("is_available");
            e.Property(v => v.CreatedAt).HasColumnName("created_at");
            e.HasIndex(v => v.PlateNumber).IsUnique();
        });

        // shipment_orders
        modelBuilder.Entity<ShipmentOrder>(e =>
        {
            e.ToTable("shipment_orders");
            e.Property(o => o.Id).HasColumnName("id");
            e.Property(o => o.OrderNumber).HasColumnName("order_number").HasMaxLength(20);
            e.Property(o => o.ContractorId).HasColumnName("contractor_id");
            e.Property(o => o.WarehouseId).HasColumnName("warehouse_id");
            e.Property(o => o.Status).HasColumnName("status").HasMaxLength(20);
            e.Property(o => o.CreatedBy).HasColumnName("created_by");
            e.Property(o => o.TotalWeightKg).HasColumnName("total_weight_kg").HasColumnType("decimal(12,2)");
            e.Property(o => o.Notes).HasColumnName("notes");
            e.Property(o => o.CreatedAt).HasColumnName("created_at");
            e.Property(o => o.UpdatedAt).HasColumnName("updated_at");
            e.HasIndex(o => o.OrderNumber).IsUnique();
            e.HasIndex(o => o.Status);
            e.HasIndex(o => o.ContractorId);
            e.HasIndex(o => o.CreatedBy);
            e.HasOne(o => o.Contractor).WithMany(c => c.ShipmentOrders).HasForeignKey(o => o.ContractorId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.Warehouse).WithMany(w => w.ShipmentOrders).HasForeignKey(o => o.WarehouseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.Creator).WithMany(u => u.CreatedOrders).HasForeignKey(o => o.CreatedBy).OnDelete(DeleteBehavior.Restrict);
        });

        // shipment_order_items
        modelBuilder.Entity<ShipmentOrderItem>(e =>
        {
            e.ToTable("shipment_order_items");
            e.Property(i => i.Id).HasColumnName("id");
            e.Property(i => i.OrderId).HasColumnName("order_id");
            e.Property(i => i.ProductId).HasColumnName("product_id");
            e.Property(i => i.Quantity).HasColumnName("quantity");
            e.HasIndex(i => i.OrderId);
            e.HasOne(i => i.Order).WithMany(o => o.Items).HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(i => i.Product).WithMany(p => p.OrderItems).HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        // delivery_routes
        modelBuilder.Entity<DeliveryRoute>(e =>
        {
            e.ToTable("delivery_routes");
            e.Property(r => r.Id).HasColumnName("id");
            e.Property(r => r.OrderId).HasColumnName("order_id");
            e.Property(r => r.VehicleId).HasColumnName("vehicle_id");
            e.Property(r => r.DriverName).HasColumnName("driver_name").HasMaxLength(200);
            e.Property(r => r.DepartureDate).HasColumnName("departure_date");
            e.Property(r => r.ArrivalDate).HasColumnName("arrival_date");
            e.Property(r => r.DistanceKm).HasColumnName("distance_km").HasColumnType("decimal(10,2)");
            e.Property(r => r.Status).HasColumnName("status").HasMaxLength(20);
            e.Property(r => r.CreatedAt).HasColumnName("created_at");
            e.Property(r => r.UpdatedAt).HasColumnName("updated_at");
            e.HasIndex(r => r.OrderId);
            e.HasIndex(r => r.VehicleId);
            e.HasOne(r => r.Order).WithMany(o => o.Routes).HasForeignKey(r => r.OrderId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Vehicle).WithMany(v => v.Routes).HasForeignKey(r => r.VehicleId).OnDelete(DeleteBehavior.Restrict);
        });

        // notifications
        modelBuilder.Entity<Notification>(e =>
        {
            e.ToTable("notifications");
            e.Property(n => n.Id).HasColumnName("id");
            e.Property(n => n.UserId).HasColumnName("user_id");
            e.Property(n => n.Title).HasColumnName("title").HasMaxLength(200);
            e.Property(n => n.Message).HasColumnName("message");
            e.Property(n => n.Type).HasColumnName("type").HasMaxLength(30);
            e.Property(n => n.IsRead).HasColumnName("is_read");
            e.Property(n => n.CreatedAt).HasColumnName("created_at");
            e.HasIndex(n => n.UserId);
            e.HasOne(n => n.User).WithMany().HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // audit_log
        modelBuilder.Entity<AuditLog>(e =>
        {
            e.ToTable("audit_log");
            e.Property(a => a.Id).HasColumnName("id");
            e.Property(a => a.UserId).HasColumnName("user_id");
            e.Property(a => a.Action).HasColumnName("action").HasMaxLength(50);
            e.Property(a => a.TableName).HasColumnName("table_name").HasMaxLength(50);
            e.Property(a => a.RecordId).HasColumnName("record_id");
            e.Property(a => a.Details).HasColumnName("details");
            e.Property(a => a.CreatedAt).HasColumnName("created_at");
            e.HasIndex(a => a.UserId);
            e.HasIndex(a => a.TableName);
            e.HasOne(a => a.User).WithMany(u => u.AuditLogs).HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
