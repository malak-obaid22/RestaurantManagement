using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantManagement.Core.Entities;

namespace RestaurantManagement.DataAccess.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> b)
    {
        b.Property(c => c.Name).HasMaxLength(60).IsRequired();
        b.Property(c => c.Description).HasMaxLength(250);
        b.HasIndex(c => c.Name).IsUnique();
    }
}

public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> b)
    {
        b.Property(m => m.Name).HasMaxLength(100).IsRequired();
        b.Property(m => m.Description).HasMaxLength(500);
        b.Property(m => m.Price).HasPrecision(10, 2);
        b.HasIndex(m => new { m.CategoryId, m.Name }).IsUnique();
        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_MenuItems_Price", "[Price] > 0");
            t.HasCheckConstraint("CK_MenuItems_PreparationMinutes", "[PreparationMinutes] >= 0");
        });

        // One-to-many: Category -> MenuItems
        b.HasOne(m => m.Category)
            .WithMany(c => c.MenuItems)
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> b)
    {
        b.Property(s => s.Name).HasMaxLength(100).IsRequired();
        b.Property(s => s.ContactName).HasMaxLength(100);
        b.Property(s => s.Phone).HasMaxLength(20).IsRequired();
        b.Property(s => s.Email).HasMaxLength(150);
        b.Property(s => s.Address).HasMaxLength(250);
        b.HasIndex(s => s.Name).IsUnique();
    }
}

public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> b)
    {
        b.Property(i => i.Name).HasMaxLength(80).IsRequired();
        b.Property(i => i.Unit).HasMaxLength(20).IsRequired();
        b.Property(i => i.StockQuantity).HasPrecision(12, 3);
        b.Property(i => i.ReorderLevel).HasPrecision(12, 3);
        b.Property(i => i.CostPerUnit).HasPrecision(10, 2);
        b.HasIndex(i => i.Name).IsUnique();
        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Ingredients_Stock", "[StockQuantity] >= 0");
            t.HasCheckConstraint("CK_Ingredients_ReorderLevel", "[ReorderLevel] >= 0");
        });

        // One-to-many (optional): Supplier -> Ingredients
        b.HasOne(i => i.Supplier)
            .WithMany(s => s.Ingredients)
            .HasForeignKey(i => i.SupplierId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class MenuItemIngredientConfiguration : IEntityTypeConfiguration<MenuItemIngredient>
{
    public void Configure(EntityTypeBuilder<MenuItemIngredient> b)
    {
        // Many-to-many: MenuItem <-> Ingredient, composite primary key
        b.HasKey(x => new { x.MenuItemId, x.IngredientId });
        b.Property(x => x.QuantityRequired).HasPrecision(10, 3);
        b.ToTable(t => t.HasCheckConstraint("CK_MenuItemIngredients_Quantity", "[QuantityRequired] > 0"));

        b.HasOne(x => x.MenuItem)
            .WithMany(m => m.Ingredients)
            .HasForeignKey(x => x.MenuItemId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(x => x.Ingredient)
            .WithMany(i => i.MenuItems)
            .HasForeignKey(x => x.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
