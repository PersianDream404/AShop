namespace Modules.Product.Persistence.Configuration.Products;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Product.Domain.Entities.Products;

public sealed class ProductGalleryConfiguration
    : IEntityTypeConfiguration<ProductGallery>
{
    public void Configure(EntityTypeBuilder<ProductGallery> builder)
    {
        builder.ToTable("ProductGalleries");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DisplayPriority)
            .IsRequired()
            .HasDefaultValue(0);

        builder.OwnsOne(x => x.Image, image =>
        {
            image.Property(file => file.Url)
                .HasColumnName("ImageName")
                .IsRequired()
                .HasMaxLength(500);
            image.Property(file => file.FileId)
                .HasColumnName("FileId");
        });
        builder.Navigation(x => x.Image).IsRequired();

        builder.HasIndex(x => new
        {
            x.ProductId,
            x.DisplayPriority
        });

        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductGalleries)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(
            new { Id = 10101L, ProductId = 9601L, DisplayPriority = 1, Status = true, Deleted = false },
            new { Id = 10102L, ProductId = 9601L, DisplayPriority = 2, Status = true, Deleted = false },
            new { Id = 10103L, ProductId = 9602L, DisplayPriority = 1, Status = true, Deleted = false },
            new { Id = 10104L, ProductId = 9602L, DisplayPriority = 2, Status = true, Deleted = false },
            new { Id = 10105L, ProductId = 9603L, DisplayPriority = 1, Status = true, Deleted = false },
            new { Id = 10106L, ProductId = 9603L, DisplayPriority = 2, Status = true, Deleted = false },
            new { Id = 10107L, ProductId = 9604L, DisplayPriority = 1, Status = true, Deleted = false },
            new { Id = 10108L, ProductId = 9604L, DisplayPriority = 2, Status = true, Deleted = false },
            new { Id = 10109L, ProductId = 9605L, DisplayPriority = 1, Status = true, Deleted = false },
            new { Id = 10110L, ProductId = 9605L, DisplayPriority = 2, Status = true, Deleted = false },
            new { Id = 10111L, ProductId = 9606L, DisplayPriority = 1, Status = true, Deleted = false },
            new { Id = 10112L, ProductId = 9606L, DisplayPriority = 2, Status = true, Deleted = false },
            new { Id = 10113L, ProductId = 9607L, DisplayPriority = 1, Status = true, Deleted = false },
            new { Id = 10114L, ProductId = 9607L, DisplayPriority = 2, Status = true, Deleted = false });

        builder.OwnsOne(x => x.Image, image =>
        {
            image.HasData(
                new { ProductGalleryId = 10101L, Url = "https://placehold.co/600x600?text=iPhone+15+Front", FileId = (long?)null },
                new { ProductGalleryId = 10102L, Url = "https://placehold.co/600x600?text=iPhone+15+Back", FileId = (long?)null },
                new { ProductGalleryId = 10103L, Url = "https://placehold.co/600x600?text=Galaxy+A55+Front", FileId = (long?)null },
                new { ProductGalleryId = 10104L, Url = "https://placehold.co/600x600?text=Galaxy+A55+Back", FileId = (long?)null },
                new { ProductGalleryId = 10105L, Url = "https://placehold.co/600x600?text=ASUS+Vivobook+15+Side", FileId = (long?)null },
                new { ProductGalleryId = 10106L, Url = "https://placehold.co/600x600?text=ASUS+Vivobook+15+Keyboard", FileId = (long?)null },
                new { ProductGalleryId = 10107L, Url = "https://placehold.co/600x600?text=Sony+WH-1000XM5+Side", FileId = (long?)null },
                new { ProductGalleryId = 10108L, Url = "https://placehold.co/600x600?text=Sony+WH-1000XM5+Case", FileId = (long?)null },
                new { ProductGalleryId = 10109L, Url = "https://placehold.co/600x600?text=Nike+T-Shirt+Front", FileId = (long?)null },
                new { ProductGalleryId = 10110L, Url = "https://placehold.co/600x600?text=Nike+T-Shirt+Back", FileId = (long?)null },
                new { ProductGalleryId = 10111L, Url = "https://placehold.co/600x600?text=Philips+Kettle+Side", FileId = (long?)null },
                new { ProductGalleryId = 10112L, Url = "https://placehold.co/600x600?text=Philips+Kettle+Details", FileId = (long?)null },
                new { ProductGalleryId = 10113L, Url = "https://placehold.co/600x600?text=Loreal+Moisturizer+Front", FileId = (long?)null },
                new { ProductGalleryId = 10114L, Url = "https://placehold.co/600x600?text=Loreal+Moisturizer+Details", FileId = (long?)null });
        });
    }
}
