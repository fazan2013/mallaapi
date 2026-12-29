using System.Text.Json;
using Malla_api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Malla_api.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.Property(x => x.Phone).HasMaxLength(15);
        b.Property(x => x.Name).HasMaxLength(100);
        b.HasIndex(x => x.Phone).IsUnique();
    }
}

public class AdConfiguration : IEntityTypeConfiguration<Ad>
{
    public void Configure(EntityTypeBuilder<Ad> b)
    {
        b.Property(x => x.Title).HasMaxLength(150);
        b.Property(x => x.Description).HasMaxLength(5000);
        b.Property(x => x.Price).HasPrecision(14, 2);

        // Enums stored as readable text ("BrandNew", "Live", …) rather than numbers.
        b.Property(x => x.PriceUnit).HasConversion<string>().HasMaxLength(10);
        b.Property(x => x.Condition).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

        b.Property(x => x.Specs)
            .HasColumnType("json")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, (JsonSerializerOptions?)null) ?? new())
            .Metadata.SetValueComparer(new ValueComparer<Dictionary<string, string>>(
                (a, c) => a!.Count == c!.Count && !a.Except(c).Any(),
                v => v.Aggregate(0, (h, kv) => HashCode.Combine(h, kv.Key.GetHashCode(), kv.Value.GetHashCode())),
                v => new Dictionary<string, string>(v)));

        // FULLTEXT(Title, Description) is created with raw SQL in the InitialCreate migration:
        // MySql.EntityFrameworkCore 10.0.12 ignores IsFullText() and emits a normal (too long) index.
        b.HasIndex(x => new { x.Status, x.CreatedAt });
        b.HasIndex(x => x.CategoryId);
        b.HasIndex(x => x.CityId);
        b.HasIndex(x => x.Price);

        b.HasOne(x => x.User).WithMany(u => u.Ads).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Category).WithMany(c => c.Ads).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.SubCategory).WithMany().HasForeignKey(x => x.SubCategoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.City).WithMany().HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AdImageConfiguration : IEntityTypeConfiguration<AdImage>
{
    public void Configure(EntityTypeBuilder<AdImage> b)
    {
        b.Property(x => x.Url).HasMaxLength(500);
        b.HasOne(x => x.Ad).WithMany(a => a.Images).HasForeignKey(x => x.AdId).OnDelete(DeleteBehavior.Cascade);
    }
}
