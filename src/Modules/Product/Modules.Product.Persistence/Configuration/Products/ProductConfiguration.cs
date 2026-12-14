using System;
using System.Collections.Generic;
using System.Text;

namespace Modules.Product.Persistence.Configuration.Products;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ProductConfiguration : IEntityTypeConfiguration<Modules.Product.Domain.Entities.Products.Product>
{
    public void Configure(EntityTypeBuilder<Modules.Product.Domain.Entities.Products.Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Code)
            .HasMaxLength(300);

        builder.Property(x => x.Price)
            .IsRequired();

        builder.Property(x => x.ShortDescription)
            .HasMaxLength(300);

        builder.Property(x => x.Description);

        builder.OwnsOne(x => x.Image, image =>
        {
            image.Property(file => file.Url)
                .HasColumnName("Image")
                .HasMaxLength(500);
            image.Property(file => file.FileId)
                .HasColumnName("FileId");

            image.HasData(
                new { ProductId = 9601L, Url = "https://placehold.co/600x600?text=iPhone+15", FileId = (long?)null },
                new { ProductId = 9602L, Url = "https://placehold.co/600x600?text=Galaxy+A55", FileId = (long?)null },
                new { ProductId = 9603L, Url = "https://placehold.co/600x600?text=ASUS+Vivobook+15", FileId = (long?)null },
                new { ProductId = 9604L, Url = "https://placehold.co/600x600?text=Sony+WH-1000XM5", FileId = (long?)null },
                new { ProductId = 9605L, Url = "https://placehold.co/600x600?text=Nike+T-Shirt", FileId = (long?)null },
                new { ProductId = 9606L, Url = "https://placehold.co/600x600?text=Philips+Kettle", FileId = (long?)null },
                new { ProductId = 9607L, Url = "https://placehold.co/600x600?text=Loreal+Moisturizer", FileId = (long?)null });
        });



        builder.Property(x => x.ViewCount)
            .HasDefaultValue(0);

    

        builder.HasMany(x => x.ProductSelectedCategories)
            .WithOne(x => x.Product)
            .HasForeignKey(x => x.ProductId);

        builder.HasMany(x => x.ProductSelectedColors)
            .WithOne(x => x.Product)
            .HasForeignKey(x => x.ProductId);

        builder.HasMany(x => x.ProductGalleries)
            .WithOne(x => x.Product)
            .HasForeignKey(x => x.ProductId);

        builder.HasMany(x => x.ProductFeatures)
            .WithOne(x => x.Product)
            .HasForeignKey(x => x.ProductId);

        builder.HasMany(x => x.ProductDiscounts)
            .WithOne(x => x.Product)
            .HasForeignKey(x => x.ProductId);

        builder.HasData(
            new Modules.Product.Domain.Entities.Products.Product
            {
                Id = 9601,
                Title = "گوشی موبایل اپل iPhone 15 ظرفیت 128 گیگابایت",
                Code = "DEMO-IPHONE15-128",
                Price = 45000000,
                ShortDescription = "گوشی اپل با حافظه 128 گیگابایت",
                Description = "محصول نمونه برای نمایش اطلاعات و ویژگی‌های گوشی موبایل.",
                ViewCount = 0,
                Status = true,
                Deleted = false
            },
            new Modules.Product.Domain.Entities.Products.Product
            {
                Id = 9602,
                Title = "گوشی موبایل سامسونگ Galaxy A55 ظرفیت 256 گیگابایت",
                Code = "DEMO-GALAXY-A55-256",
                Price = 28000000,
                ShortDescription = "گوشی سامسونگ با حافظه 256 گیگابایت",
                Description = "محصول نمونه برای نمایش اطلاعات و ویژگی‌های گوشی موبایل.",
                ViewCount = 0,
                Status = true,
                Deleted = false
            },
            new Modules.Product.Domain.Entities.Products.Product
            {
                Id = 9603,
                Title = "لپ‌تاپ ایسوس Vivobook 15",
                Code = "DEMO-ASUS-VIVOBOOK15",
                Price = 35000000,
                ShortDescription = "لپ‌تاپ ایسوس با نمایشگر 15.6 اینچی",
                Description = "محصول نمونه برای نمایش اطلاعات و ویژگی‌های لپ‌تاپ.",
                ViewCount = 0,
                Status = true,
                Deleted = false
            },
            new Modules.Product.Domain.Entities.Products.Product
            {
                Id = 9604,
                Title = "هدفون بی‌سیم سونی WH-1000XM5",
                Code = "DEMO-SONY-WH1000XM5",
                Price = 21000000,
                ShortDescription = "هدفون بی‌سیم سونی با اتصال بلوتوث",
                Description = "محصول نمونه برای نمایش اطلاعات و ویژگی‌های هدفون.",
                ViewCount = 0,
                Status = true,
                Deleted = false
            },
            new Modules.Product.Domain.Entities.Products.Product
            {
                Id = 9605,
                Title = "تیشرت نخی مردانه نایک",
                Code = "DEMO-NIKE-MENS-TEE",
                Price = 2500000,
                ShortDescription = "تیشرت نخی مردانه با سایز L",
                Description = "محصول نمونه برای نمایش اطلاعات و ویژگی‌های پوشاک.",
                ViewCount = 0,
                Status = true,
                Deleted = false
            },
            new Modules.Product.Domain.Entities.Products.Product
            {
                Id = 9606,
                Title = "کتری برقی فیلیپس",
                Code = "DEMO-PHILIPS-KETTLE",
                Price = 4000000,
                ShortDescription = "کتری برقی 1.5 لیتری",
                Description = "محصول نمونه برای نمایش اطلاعات و ویژگی‌های لوازم خانگی.",
                ViewCount = 0,
                Status = true,
                Deleted = false
            },
            new Modules.Product.Domain.Entities.Products.Product
            {
                Id = 9607,
                Title = "کرم مرطوب‌کننده لورآل",
                Code = "DEMO-LOREAL-MOISTURIZER",
                Price = 1200000,
                ShortDescription = "کرم مرطوب‌کننده مناسب پوست خشک",
                Description = "محصول نمونه برای نمایش اطلاعات و ویژگی‌های محصولات مراقبت پوست.",
                ViewCount = 0,
                Status = true,
                Deleted = false
            });
    }
}
