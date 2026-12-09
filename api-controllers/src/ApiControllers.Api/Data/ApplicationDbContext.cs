using ApiControllers.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ApiControllers.Api.Data;

public sealed class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<IdentityUser, IdentityRole, string>(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Customer>(entity =>
        {
            entity.Property(customer => customer.Name).HasMaxLength(120).IsRequired();
            entity.Property(customer => customer.Email).HasMaxLength(254).IsRequired();
            entity.Property(customer => customer.OwnerUserId).HasMaxLength(450).IsRequired();
            entity.HasIndex(customer => customer.OwnerUserId).IsUnique();
            entity.HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(customer => customer.OwnerUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
