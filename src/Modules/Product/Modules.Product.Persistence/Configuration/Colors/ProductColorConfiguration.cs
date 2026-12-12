namespace Modules.Product.Persistence.Configuration.Colors;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Product.Domain.Entities.Colors;

public sealed class ProductColorConfiguration : IEntityTypeConfiguration<Color>
{
    public void Configure(EntityTypeBuilder<Color> builder)
    {
        builder.ToTable("ProductColors");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ColorName)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(x => x.ColorCode)
            .IsRequired()
            .HasMaxLength(250);

        //builder.Property(x => x.Price)
        //    .IsRequired();

        //builder.HasOne(x => x.Product)
        //    .WithMany(x => x.ProductColors)
        //    .HasForeignKey(x => x.ProductId)
        //    .OnDelete(DeleteBehavior.Cascade);

        //builder.HasIndex(x => new
        //{
        //    x.ProductId,
        //    x.ColorName
        //});

        //builder.HasIndex(x => new
        //{
        //    x.ProductId,
        //    x.ColorCode
        //});

        builder.HasData(
            new Color { Id = 9201, ColorName = "مشکی", ColorCode = "#000000", Status = true, Deleted = false },
            new Color { Id = 9202, ColorName = "سفید", ColorCode = "#FFFFFF", Status = true, Deleted = false },
            new Color { Id = 9203, ColorName = "خاکستری", ColorCode = "#808080", Status = true, Deleted = false },
            new Color { Id = 9204, ColorName = "نقره‌ای", ColorCode = "#C0C0C0", Status = true, Deleted = false },
            new Color { Id = 9205, ColorName = "قرمز", ColorCode = "#FF0000", Status = true, Deleted = false },
            new Color { Id = 9206, ColorName = "آبی", ColorCode = "#0000FF", Status = true, Deleted = false },
            new Color { Id = 9207, ColorName = "سبز", ColorCode = "#008000", Status = true, Deleted = false },
            new Color { Id = 9208, ColorName = "زرد", ColorCode = "#FFFF00", Status = true, Deleted = false },
            new Color { Id = 9209, ColorName = "نارنجی", ColorCode = "#FFA500", Status = true, Deleted = false },
            new Color { Id = 9210, ColorName = "صورتی", ColorCode = "#FFC0CB", Status = true, Deleted = false },
            new Color { Id = 9211, ColorName = "بنفش", ColorCode = "#800080", Status = true, Deleted = false },
            new Color { Id = 9212, ColorName = "قهوه‌ای", ColorCode = "#8B4513", Status = true, Deleted = false });
    }
}
