namespace Modules.Product.Persistence.Configuration.FeaturesCategories;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Product.Domain.Entities.Features;

public sealed class FeaturesValuesConfiguration
    : IEntityTypeConfiguration<FeaturesValues>
{
    public void Configure(EntityTypeBuilder<FeaturesValues> builder)
    {
        builder.ToTable("FeaturesValues");

        builder.HasKey(x => x.Id);

        //builder.Property(x => x.FeatureTitle)
        //    .IsRequired()
        //    .HasMaxLength(300);

        builder.Property(x => x.FeatureValue)
            .HasMaxLength(300)
            .IsRequired();



        // Category relation (optional)
        builder.HasOne(x => x.ProductFeaturesCategory)
            .WithMany(x => x.FeaturesValues)
            .HasForeignKey(x => x.ProductFeaturesCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ProductFeatures)
            .WithMany(x => x.FeaturesValues)
            .HasForeignKey(x => x.ProductFeaturesId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.ProductFeaturesCategoryId);

        builder.HasData(
            new FeaturesValues { Id = 9501, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9401, FeatureValue = "Intel Core i5", Status = true, Deleted = false },
            new FeaturesValues { Id = 9502, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9401, FeatureValue = "Intel Core i7", Status = true, Deleted = false },
            new FeaturesValues { Id = 9503, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9401, FeatureValue = "AMD Ryzen 7", Status = true, Deleted = false },
            new FeaturesValues { Id = 9504, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9402, FeatureValue = "4 گیگابایت", Status = true, Deleted = false },
            new FeaturesValues { Id = 9505, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9402, FeatureValue = "8 گیگابایت", Status = true, Deleted = false },
            new FeaturesValues { Id = 9506, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9402, FeatureValue = "16 گیگابایت", Status = true, Deleted = false },
            new FeaturesValues { Id = 9507, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9402, FeatureValue = "32 گیگابایت", Status = true, Deleted = false },
            new FeaturesValues { Id = 9508, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9403, FeatureValue = "64 گیگابایت", Status = true, Deleted = false },
            new FeaturesValues { Id = 9509, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9403, FeatureValue = "128 گیگابایت", Status = true, Deleted = false },
            new FeaturesValues { Id = 9510, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9403, FeatureValue = "256 گیگابایت", Status = true, Deleted = false },
            new FeaturesValues { Id = 9511, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9403, FeatureValue = "512 گیگابایت", Status = true, Deleted = false },
            new FeaturesValues { Id = 9512, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9404, FeatureValue = "Android", Status = true, Deleted = false },
            new FeaturesValues { Id = 9513, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9404, FeatureValue = "iOS", Status = true, Deleted = false },
            new FeaturesValues { Id = 9514, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9404, FeatureValue = "Windows", Status = true, Deleted = false },
            new FeaturesValues { Id = 9515, ProductFeaturesCategoryId = 9301, ProductFeaturesId = 9404, FeatureValue = "macOS", Status = true, Deleted = false },
            new FeaturesValues { Id = 9516, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9405, FeatureValue = "6.1 اینچ", Status = true, Deleted = false },
            new FeaturesValues { Id = 9517, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9405, FeatureValue = "6.7 اینچ", Status = true, Deleted = false },
            new FeaturesValues { Id = 9518, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9405, FeatureValue = "13.3 اینچ", Status = true, Deleted = false },
            new FeaturesValues { Id = 9519, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9405, FeatureValue = "15.6 اینچ", Status = true, Deleted = false },
            new FeaturesValues { Id = 9520, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9406, FeatureValue = "HD", Status = true, Deleted = false },
            new FeaturesValues { Id = 9521, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9406, FeatureValue = "Full HD", Status = true, Deleted = false },
            new FeaturesValues { Id = 9522, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9406, FeatureValue = "QHD", Status = true, Deleted = false },
            new FeaturesValues { Id = 9523, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9406, FeatureValue = "4K", Status = true, Deleted = false },
            new FeaturesValues { Id = 9524, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9407, FeatureValue = "LCD", Status = true, Deleted = false },
            new FeaturesValues { Id = 9525, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9407, FeatureValue = "OLED", Status = true, Deleted = false },
            new FeaturesValues { Id = 9526, ProductFeaturesCategoryId = 9302, ProductFeaturesId = 9407, FeatureValue = "AMOLED", Status = true, Deleted = false },
            new FeaturesValues { Id = 9527, ProductFeaturesCategoryId = 9303, ProductFeaturesId = 9408, FeatureValue = "Wi-Fi", Status = true, Deleted = false },
            new FeaturesValues { Id = 9528, ProductFeaturesCategoryId = 9303, ProductFeaturesId = 9408, FeatureValue = "Bluetooth", Status = true, Deleted = false },
            new FeaturesValues { Id = 9529, ProductFeaturesCategoryId = 9303, ProductFeaturesId = 9408, FeatureValue = "5G", Status = true, Deleted = false },
            new FeaturesValues { Id = 9530, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9409, FeatureValue = "XS", Status = true, Deleted = false },
            new FeaturesValues { Id = 9531, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9409, FeatureValue = "S", Status = true, Deleted = false },
            new FeaturesValues { Id = 9532, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9409, FeatureValue = "M", Status = true, Deleted = false },
            new FeaturesValues { Id = 9533, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9409, FeatureValue = "L", Status = true, Deleted = false },
            new FeaturesValues { Id = 9534, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9409, FeatureValue = "XL", Status = true, Deleted = false },
            new FeaturesValues { Id = 9535, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9409, FeatureValue = "XXL", Status = true, Deleted = false },
            new FeaturesValues { Id = 9536, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9410, FeatureValue = "پنبه", Status = true, Deleted = false },
            new FeaturesValues { Id = 9537, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9410, FeatureValue = "پلی‌استر", Status = true, Deleted = false },
            new FeaturesValues { Id = 9538, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9410, FeatureValue = "چرم", Status = true, Deleted = false },
            new FeaturesValues { Id = 9539, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9411, FeatureValue = "زنانه", Status = true, Deleted = false },
            new FeaturesValues { Id = 9540, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9411, FeatureValue = "مردانه", Status = true, Deleted = false },
            new FeaturesValues { Id = 9541, ProductFeaturesCategoryId = 9304, ProductFeaturesId = 9411, FeatureValue = "یونیسکس", Status = true, Deleted = false },
            new FeaturesValues { Id = 9542, ProductFeaturesCategoryId = 9305, ProductFeaturesId = 9412, FeatureValue = "500 وات", Status = true, Deleted = false },
            new FeaturesValues { Id = 9543, ProductFeaturesCategoryId = 9305, ProductFeaturesId = 9412, FeatureValue = "1000 وات", Status = true, Deleted = false },
            new FeaturesValues { Id = 9544, ProductFeaturesCategoryId = 9305, ProductFeaturesId = 9412, FeatureValue = "1500 وات", Status = true, Deleted = false },
            new FeaturesValues { Id = 9545, ProductFeaturesCategoryId = 9305, ProductFeaturesId = 9412, FeatureValue = "2000 وات", Status = true, Deleted = false },
            new FeaturesValues { Id = 9546, ProductFeaturesCategoryId = 9305, ProductFeaturesId = 9413, FeatureValue = "1 لیتر", Status = true, Deleted = false },
            new FeaturesValues { Id = 9547, ProductFeaturesCategoryId = 9305, ProductFeaturesId = 9413, FeatureValue = "1.5 لیتر", Status = true, Deleted = false },
            new FeaturesValues { Id = 9548, ProductFeaturesCategoryId = 9305, ProductFeaturesId = 9413, FeatureValue = "2 لیتر", Status = true, Deleted = false },
            new FeaturesValues { Id = 9549, ProductFeaturesCategoryId = 9305, ProductFeaturesId = 9413, FeatureValue = "5 لیتر", Status = true, Deleted = false },
            new FeaturesValues { Id = 9550, ProductFeaturesCategoryId = 9306, ProductFeaturesId = 9414, FeatureValue = "معمولی", Status = true, Deleted = false },
            new FeaturesValues { Id = 9551, ProductFeaturesCategoryId = 9306, ProductFeaturesId = 9414, FeatureValue = "خشک", Status = true, Deleted = false },
            new FeaturesValues { Id = 9552, ProductFeaturesCategoryId = 9306, ProductFeaturesId = 9414, FeatureValue = "چرب", Status = true, Deleted = false },
            new FeaturesValues { Id = 9553, ProductFeaturesCategoryId = 9306, ProductFeaturesId = 9414, FeatureValue = "مختلط", Status = true, Deleted = false },
            new FeaturesValues { Id = 9554, ProductFeaturesCategoryId = 9306, ProductFeaturesId = 9415, FeatureValue = "گلی", Status = true, Deleted = false },
            new FeaturesValues { Id = 9555, ProductFeaturesCategoryId = 9306, ProductFeaturesId = 9415, FeatureValue = "چوبی", Status = true, Deleted = false },
            new FeaturesValues { Id = 9556, ProductFeaturesCategoryId = 9306, ProductFeaturesId = 9415, FeatureValue = "مرکباتی", Status = true, Deleted = false });
    }
}
