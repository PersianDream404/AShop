namespace Modules.Product.Persistence.Configuration.Categories;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Product.Domain.Entities.Categories;

public sealed class ProductCategoryConfiguration
    : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("ProductCategories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(x => x.UrlName)
            .IsRequired()
            .HasMaxLength(250);

        builder.OwnsOne(x => x.Image, image =>
        {
            image.Property(file => file.Url)
                .HasColumnName("Image")
                .HasMaxLength(250);
            image.Property(file => file.FileId)
                .HasColumnName("FileId");
        });

        builder.Property(x => x.Icon)
            .HasMaxLength(250);


        builder.HasIndex(x => x.UrlName)
            .IsUnique();

        builder.HasIndex(x => x.Title);

        builder.HasOne(x => x.Parent)
            .WithMany(x => x.Children)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.ProductSelectedCategories)
            .WithOne(x => x.ProductCategory)
            .HasForeignKey(x => x.ProductCategoryId);

        builder.HasData(
            new Category { Id = 9001, Title = "کالای دیجیتال", UrlName = "digital", Status = true, Deleted = false },
            new Category { Id = 9002, Title = "مد و پوشاک", UrlName = "fashion", Status = true, Deleted = false },
            new Category { Id = 9003, Title = "خانه و زندگی", UrlName = "home-lifestyle", Status = true, Deleted = false },
            new Category { Id = 9004, Title = "زیبایی و سلامت", UrlName = "beauty-health", Status = true, Deleted = false },

            new Category { Id = 9011, ParentId = 9001, Title = "موبایل", UrlName = "mobile", Status = true, Deleted = false },
            new Category { Id = 9012, ParentId = 9001, Title = "لپتاپ", UrlName = "laptop", Status = true, Deleted = false },
            new Category { Id = 9013, ParentId = 9001, Title = "هدفون و هندزفری", UrlName = "headphones", Status = true, Deleted = false },
            new Category { Id = 9014, ParentId = 9001, Title = "اسپیکر", UrlName = "speakers", Status = true, Deleted = false },
            new Category { Id = 9015, ParentId = 9001, Title = "ساعت هوشمند", UrlName = "smartwatches", Status = true, Deleted = false },

            new Category { Id = 9021, ParentId = 9002, Title = "پوشاک زنانه", UrlName = "women-clothing", Status = true, Deleted = false },
            new Category { Id = 9022, ParentId = 9002, Title = "پوشاک مردانه", UrlName = "men-clothing", Status = true, Deleted = false },
            new Category { Id = 9023, ParentId = 9002, Title = "کفش", UrlName = "shoes", Status = true, Deleted = false },
            new Category { Id = 9024, ParentId = 9002, Title = "کیف", UrlName = "bags", Status = true, Deleted = false },
            new Category { Id = 9025, ParentId = 9002, Title = "ساعت و اکسسوری", UrlName = "watches-accessories", Status = true, Deleted = false },

            new Category { Id = 9031, ParentId = 9003, Title = "لوازم خانه", UrlName = "home-appliances", Status = true, Deleted = false },
            new Category { Id = 9032, ParentId = 9003, Title = "آشپزخانه", UrlName = "kitchen", Status = true, Deleted = false },
            new Category { Id = 9033, ParentId = 9003, Title = "دکوراسیون", UrlName = "decoration", Status = true, Deleted = false },
            new Category { Id = 9034, ParentId = 9003, Title = "نظافت", UrlName = "cleaning", Status = true, Deleted = false },
            new Category { Id = 9035, ParentId = 9003, Title = "ابزار کاربردی", UrlName = "home-tools", Status = true, Deleted = false },

            new Category { Id = 9041, ParentId = 9004, Title = "مراقبت پوست", UrlName = "skincare", Status = true, Deleted = false },
            new Category { Id = 9042, ParentId = 9004, Title = "مراقبت مو", UrlName = "haircare", Status = true, Deleted = false },
            new Category { Id = 9043, ParentId = 9004, Title = "عطر و ادکلن", UrlName = "perfume", Status = true, Deleted = false },
            new Category { Id = 9044, ParentId = 9004, Title = "آرایشی", UrlName = "makeup", Status = true, Deleted = false },
            new Category { Id = 9045, ParentId = 9004, Title = "بهداشت شخصی", UrlName = "personal-care", Status = true, Deleted = false });
    }
}
