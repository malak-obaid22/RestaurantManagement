using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantManagement.Core.Entities;

namespace RestaurantManagement.DataAccess.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> b)
    {
        b.Property(r => r.Name).HasMaxLength(50).IsRequired();
        b.Property(r => r.Description).HasMaxLength(250);
        b.HasIndex(r => r.Name).IsUnique();
    }
}

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.Property(u => u.FullName).HasMaxLength(100).IsRequired();
        b.Property(u => u.Email).HasMaxLength(150).IsRequired();
        b.Property(u => u.PasswordHash).HasMaxLength(256).IsRequired();
        b.HasIndex(u => u.Email).IsUnique();

        // One-to-many: Role -> Users
        b.HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> b)
    {
        b.Property(t => t.TokenHash).HasMaxLength(128).IsRequired();
        b.HasIndex(t => t.TokenHash).IsUnique();

        // One-to-many: User -> RefreshTokens (tokens go away with the user)
        b.HasOne(t => t.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> b)
    {
        b.Property(e => e.Position).HasMaxLength(60).IsRequired();
        b.Property(e => e.Phone).HasMaxLength(20).IsRequired();
        b.Property(e => e.MonthlySalary).HasPrecision(12, 2);
        b.ToTable(t => t.HasCheckConstraint("CK_Employees_Salary", "[MonthlySalary] >= 0"));

        // One-to-one: User <-> Employee (unique FK)
        b.HasIndex(e => e.UserId).IsUnique();
        b.HasOne(e => e.User)
            .WithOne(u => u.Employee)
            .HasForeignKey<Employee>(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> b)
    {
        b.Property(c => c.FullName).HasMaxLength(100).IsRequired();
        b.Property(c => c.Phone).HasMaxLength(20).IsRequired();
        b.Property(c => c.Email).HasMaxLength(150);
        b.HasIndex(c => c.Phone).IsUnique();
        b.ToTable(t => t.HasCheckConstraint("CK_Customers_LoyaltyPoints", "[LoyaltyPoints] >= 0"));

        // Two payments for the same customer at the same moment must not overwrite each other's points.
        b.Property(c => c.LoyaltyPoints).IsConcurrencyToken();

        // Optional one-to-one: User <-> Customer (unique when set)
        b.HasIndex(c => c.UserId).IsUnique().HasFilter("[UserId] IS NOT NULL");
        b.HasOne(c => c.User)
            .WithOne(u => u.Customer)
            .HasForeignKey<Customer>(c => c.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
