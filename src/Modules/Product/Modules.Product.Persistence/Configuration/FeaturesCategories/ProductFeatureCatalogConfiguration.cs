using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Product.Domain.Entities.Features;

namespace Modules.Product.Persistence.Configuration.FeaturesCategories;

public sealed class ProductFeatureCatalogConfiguration
    : IEntityTypeConfiguration<ProductFeatures>
{
    public void Configure(EntityTypeBuilder<ProductFeatures> builder)
    {
        builder.HasData(
            new ProductFeatures { Id = 9401, Title = "پردازنده", Status = true, Deleted = false },
            new ProductFeatures { Id = 9402, Title = "حافظه RAM", Status = true, Deleted = false },
            new ProductFeatures { Id = 9403, Title = "حافظه داخلی", Status = true, Deleted = false },
            new ProductFeatures { Id = 9404, Title = "سیستم‌عامل", Status = true, Deleted = false },
            new ProductFeatures { Id = 9405, Title = "اندازه نمایشگر", Status = true, Deleted = false },
            new ProductFeatures { Id = 9406, Title = "وضوح تصویر", Status = true, Deleted = false },
            new ProductFeatures { Id = 9407, Title = "نوع پنل", Status = true, Deleted = false },
            new ProductFeatures { Id = 9408, Title = "نوع اتصال", Status = true, Deleted = false },
            new ProductFeatures { Id = 9409, Title = "سایز", Status = true, Deleted = false },
            new ProductFeatures { Id = 9410, Title = "جنس", Status = true, Deleted = false },
            new ProductFeatures { Id = 9411, Title = "مناسب برای", Status = true, Deleted = false },
            new ProductFeatures { Id = 9412, Title = "توان مصرفی", Status = true, Deleted = false },
            new ProductFeatures { Id = 9413, Title = "ظرفیت", Status = true, Deleted = false },
            new ProductFeatures { Id = 9414, Title = "نوع پوست", Status = true, Deleted = false },
            new ProductFeatures { Id = 9415, Title = "رایحه", Status = true, Deleted = false });
    }
}
