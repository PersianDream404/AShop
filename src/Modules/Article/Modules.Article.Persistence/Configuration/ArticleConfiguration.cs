using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Article.Domain.Entities;

namespace Modules.Article.Persistence.Configuration;

public sealed class ArticleConfiguration : IEntityTypeConfiguration<ArticleEntity>
{
    public void Configure(EntityTypeBuilder<ArticleEntity> builder)
    {
        builder.ToTable("Articles");
        builder.HasKey(article => article.Id);

        builder.Property(article => article.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(article => article.Slug)
            .IsRequired()
            .HasMaxLength(250);

        builder.HasIndex(article => article.Slug)
            .IsUnique();

        builder.HasMany(article => article.ArticleCategories)
            .WithOne()
            .HasForeignKey(category => category.ArticleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(article => article.ShortDescription)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(article => article.Content)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.OwnsOne(article => article.Image, image =>
        {
            image.Property(file => file.Url)
                .HasColumnName("ImageUrl")
                .HasMaxLength(1000);
            image.Property(file => file.FileId)
                .HasColumnName("FileId");
        });

        builder.Property(article => article.AuthorName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(article => article.AuthorId)
            .IsRequired(false);

        builder.HasData(
            new ArticleEntity
            {
                Id = 3101,
                Title = "راهنمای خرید گوشی موبایل؛ چه مشخصاتی مهم‌تر است؟",
                Slug = "mobile-phone-buying-guide",
                ShortDescription = "برای انتخاب گوشی مناسب، از نوع استفاده و بودجه شروع کنید و سپس نمایشگر، دوربین، باتری و حافظه را مقایسه کنید.",
                Content = "انتخاب گوشی موبایل زمانی ساده‌تر می‌شود که ابتدا نیاز روزمره و بودجه خود را مشخص کنید. برای استفاده معمولی، عمر باتری، کیفیت نمایشگر و پشتیبانی نرم‌افزاری اهمیت زیادی دارند. اگر عکاسی می‌کنید، کیفیت دوربین در نور کم و لرزش‌گیر را بررسی کنید. حافظه داخلی را متناسب با تعداد برنامه‌ها و فایل‌ها انتخاب کنید و پیش از خرید، سازگاری شبکه و مدت گارانتی را هم بسنجید.",
                CreatedAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc),
                PublishedAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc),
                IsPublish = true,
                AuthorName = "تیم تحریریه AShop",
                Status = true,
                Deleted = false
            },
            new ArticleEntity
            {
                Id = 3102,
                Title = "چطور عمر باتری گوشی را بیشتر کنیم؟",
                Slug = "how-to-improve-phone-battery-life",
                ShortDescription = "با چند تنظیم ساده و عادت درست در شارژ، می‌توانید مصرف روزانه باتری گوشی را بهتر مدیریت کنید.",
                Content = "روشنایی نمایشگر را متناسب با محیط تنظیم کنید و دسترسی برنامه‌های غیرضروری به موقعیت مکانی را محدود کنید. قابلیت ذخیره انرژی در زمان‌هایی که شارژر در دسترس نیست مفید است. از شارژر استاندارد و کابل سالم استفاده کنید و گوشی را برای مدت طولانی در محیط بسیار گرم رها نکنید. سلامت باتری را نیز از بخش تنظیمات دستگاه بررسی کنید.",
                CreatedAt = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                PublishedAt = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                IsPublish = true,
                AuthorName = "تیم تحریریه AShop",
                Status = true,
                Deleted = false
            },
            new ArticleEntity
            {
                Id = 3103,
                Title = "راهنمای انتخاب لپ‌تاپ برای دانشجو و کار روزمره",
                Slug = "laptop-buying-guide-for-students",
                ShortDescription = "پردازنده، حافظه، وزن و شارژدهی را بر اساس رشته تحصیلی و نرم‌افزارهایی که استفاده می‌کنید انتخاب کنید.",
                Content = "برای کارهای درسی، وب‌گردی و نرم‌افزارهای اداری، یک لپ‌تاپ سبک با حافظه SSD و شارژدهی مناسب انتخاب خوبی است. اجرای نرم‌افزارهای مهندسی، طراحی یا تدوین به پردازنده قوی‌تر، حافظه RAM بیشتر و گاهی کارت گرافیک مجزا نیاز دارد. اندازه نمایشگر و وزن دستگاه را با توجه به رفت‌وآمد روزانه بسنجید و تعداد درگاه‌های موردنیاز خود را پیش از خرید بررسی کنید.",
                CreatedAt = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc),
                PublishedAt = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc),
                IsPublish = true,
                AuthorName = "تیم تحریریه AShop",
                Status = true,
                Deleted = false
            },
            new ArticleEntity
            {
                Id = 3104,
                Title = "راهنمای انتخاب سایز لباس؛ اندازه‌گیری دقیق در خانه",
                Slug = "how-to-choose-clothing-size",
                ShortDescription = "با اندازه‌گیری دور سینه، کمر و باسن و بررسی جدول هر برند، احتمال انتخاب سایز نامناسب را کاهش دهید.",
                Content = "برای انتخاب سایز لباس، متر را بدون کشیدن بیش از حد دور بدن قرار دهید و اندازه‌ها را یادداشت کنید. دور سینه، دور کمر و دور باسن از اندازه‌های اصلی هستند. سپس آن‌ها را با جدول سایزبندی همان برند مقایسه کنید؛ سایزها ممکن است بین تولیدکنندگان متفاوت باشند. برای لباس‌های آزاد یا جذب، فرم موردنظر و توضیحات محصول را نیز در نظر بگیرید.",
                CreatedAt = new DateTime(2026, 12, 7, 0, 0, 0, DateTimeKind.Utc),
                PublishedAt = new DateTime(2026, 12, 7, 0, 0, 0, DateTimeKind.Utc),
                IsPublish = true,
                AuthorName = "تیم تحریریه AShop",
                Status = true,
                Deleted = false
            },
            new ArticleEntity
            {
                Id = 3105,
                Title = "راهنمای خرید لوازم برقی کوچک آشپزخانه",
                Slug = "small-kitchen-appliances-buying-guide",
                ShortDescription = "ظرفیت، توان مصرفی، سهولت شست‌وشو و خدمات پس از فروش را پیش از خرید لوازم آشپزخانه مقایسه کنید.",
                Content = "پیش از خرید لوازم برقی کوچک آشپزخانه، مشخص کنید دستگاه را چند بار و برای چه تعداد نفر استفاده می‌کنید. ظرفیت و توان مصرفی باید با نیاز شما متناسب باشد. قطعات قابل شست‌وشو، ایمنی، ابعاد دستگاه و در دسترس بودن خدمات پس از فروش را بررسی کنید. خواندن دفترچه راهنما و رعایت دستورالعمل تمیزکاری به حفظ کارایی دستگاه کمک می‌کند.",
                CreatedAt = new DateTime(2026, 12, 9, 0, 0, 0, DateTimeKind.Utc),
                PublishedAt = new DateTime(2026, 12, 9, 0, 0, 0, DateTimeKind.Utc),
                IsPublish = true,
                AuthorName = "تیم تحریریه AShop",
                Status = true,
                Deleted = false
            });
    }
}
