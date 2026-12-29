using Malla_api.Data.Seed;
using Malla_api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Malla_api.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> b)
    {
        b.Property(x => x.Slug).HasMaxLength(50);
        b.Property(x => x.Name).HasMaxLength(100);
        b.Property(x => x.NameSi).HasMaxLength(100);
        b.Property(x => x.NameTa).HasMaxLength(100);
        b.HasIndex(x => x.Slug).IsUnique();

        b.HasData(ReferenceData.Categories);
    }
}

public class SubCategoryConfiguration : IEntityTypeConfiguration<SubCategory>
{
    public void Configure(EntityTypeBuilder<SubCategory> b)
    {
        b.Property(x => x.Slug).HasMaxLength(50);
        b.Property(x => x.Name).HasMaxLength(100);
        b.HasIndex(x => new { x.CategoryId, x.Slug }).IsUnique();

        b.HasOne(x => x.Category).WithMany(c => c.SubCategories)
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);

        b.HasData(ReferenceData.SubCategories);
    }
}

public class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> b)
    {
        b.Property(x => x.Name).HasMaxLength(50);
        b.Property(x => x.Province).HasMaxLength(50);
        b.HasIndex(x => x.Name).IsUnique();

        b.HasData(ReferenceData.Districts);
    }
}

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> b)
    {
        b.Property(x => x.Name).HasMaxLength(80);
        b.HasIndex(x => new { x.DistrictId, x.Name }).IsUnique();

        b.HasOne(x => x.District).WithMany(d => d.Cities)
            .HasForeignKey(x => x.DistrictId).OnDelete(DeleteBehavior.Restrict);

        b.HasData(ReferenceData.Cities);
    }
}
