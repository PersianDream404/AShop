using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Modules.Article.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedArticles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Article",
                table: "Articles",
                columns: new[] { "Id", "AuthorId", "AuthorName", "Content", "CreatedAt", "Deleted", "IsPublish", "PublishedAt", "ShortDescription", "Slug", "Status", "Title" },
                values: new object[,]
                {
                    { 3101L, null, "تیم تحریریه AShop", "انتخاب گوشی موبایل زمانی ساده‌تر می‌شود که ابتدا نیاز روزمره و بودجه خود را مشخص کنید. برای استفاده معمولی، عمر باتری، کیفیت نمایشگر و پشتیبانی نرم‌افزاری اهمیت زیادی دارند. اگر عکاسی می‌کنید، کیفیت دوربین در نور کم و لرزش‌گیر را بررسی کنید. حافظه داخلی را متناسب با تعداد برنامه‌ها و فایل‌ها انتخاب کنید و پیش از خرید، سازگاری شبکه و مدت گارانتی را هم بسنجید.", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, true, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "برای انتخاب گوشی مناسب، از نوع استفاده و بودجه شروع کنید و سپس نمایشگر، دوربین، باتری و حافظه را مقایسه کنید.", "mobile-phone-buying-guide", true, "راهنمای خرید گوشی موبایل؛ چه مشخصاتی مهم‌تر است؟" },
                    { 3102L, null, "تیم تحریریه AShop", "روشنایی نمایشگر را متناسب با محیط تنظیم کنید و دسترسی برنامه‌های غیرضروری به موقعیت مکانی را محدود کنید. قابلیت ذخیره انرژی در زمان‌هایی که شارژر در دسترس نیست مفید است. از شارژر استاندارد و کابل سالم استفاده کنید و گوشی را برای مدت طولانی در محیط بسیار گرم رها نکنید. سلامت باتری را نیز از بخش تنظیمات دستگاه بررسی کنید.", new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), false, true, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "با چند تنظیم ساده و عادت درست در شارژ، می‌توانید مصرف روزانه باتری گوشی را بهتر مدیریت کنید.", "how-to-improve-phone-battery-life", true, "چطور عمر باتری گوشی را بیشتر کنیم؟" },
                    { 3103L, null, "تیم تحریریه AShop", "برای کارهای درسی، وب‌گردی و نرم‌افزارهای اداری، یک لپ‌تاپ سبک با حافظه SSD و شارژدهی مناسب انتخاب خوبی است. اجرای نرم‌افزارهای مهندسی، طراحی یا تدوین به پردازنده قوی‌تر، حافظه RAM بیشتر و گاهی کارت گرافیک مجزا نیاز دارد. اندازه نمایشگر و وزن دستگاه را با توجه به رفت‌وآمد روزانه بسنجید و تعداد درگاه‌های موردنیاز خود را پیش از خرید بررسی کنید.", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Utc), false, true, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Utc), "پردازنده، حافظه، وزن و شارژدهی را بر اساس رشته تحصیلی و نرم‌افزارهایی که استفاده می‌کنید انتخاب کنید.", "laptop-buying-guide-for-students", true, "راهنمای انتخاب لپ‌تاپ برای دانشجو و کار روزمره" },
                    { 3104L, null, "تیم تحریریه AShop", "برای انتخاب سایز لباس، متر را بدون کشیدن بیش از حد دور بدن قرار دهید و اندازه‌ها را یادداشت کنید. دور سینه، دور کمر و دور باسن از اندازه‌های اصلی هستند. سپس آن‌ها را با جدول سایزبندی همان برند مقایسه کنید؛ سایزها ممکن است بین تولیدکنندگان متفاوت باشند. برای لباس‌های آزاد یا جذب، فرم موردنظر و توضیحات محصول را نیز در نظر بگیرید.", new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Utc), false, true, new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Utc), "با اندازه‌گیری دور سینه، کمر و باسن و بررسی جدول هر برند، احتمال انتخاب سایز نامناسب را کاهش دهید.", "how-to-choose-clothing-size", true, "راهنمای انتخاب سایز لباس؛ اندازه‌گیری دقیق در خانه" },
                    { 3105L, null, "تیم تحریریه AShop", "پیش از خرید لوازم برقی کوچک آشپزخانه، مشخص کنید دستگاه را چند بار و برای چه تعداد نفر استفاده می‌کنید. ظرفیت و توان مصرفی باید با نیاز شما متناسب باشد. قطعات قابل شست‌وشو، ایمنی، ابعاد دستگاه و در دسترس بودن خدمات پس از فروش را بررسی کنید. خواندن دفترچه راهنما و رعایت دستورالعمل تمیزکاری به حفظ کارایی دستگاه کمک می‌کند.", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), false, true, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "ظرفیت، توان مصرفی، سهولت شست‌وشو و خدمات پس از فروش را پیش از خرید لوازم آشپزخانه مقایسه کنید.", "small-kitchen-appliances-buying-guide", true, "راهنمای خرید لوازم برقی کوچک آشپزخانه" }
                });

            migrationBuilder.InsertData(
                schema: "Article",
                table: "ArticleCategories",
                columns: new[] { "ArticleId", "CategoryId" },
                values: new object[,]
                {
                    { 3101L, 9001L },
                    { 3101L, 9011L },
                    { 3102L, 9001L },
                    { 3102L, 9011L },
                    { 3103L, 9001L },
                    { 3103L, 9012L },
                    { 3104L, 9002L },
                    { 3104L, 9022L },
                    { 3105L, 9003L },
                    { 3105L, 9032L }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Article",
                table: "ArticleCategories",
                keyColumns: new[] { "ArticleId", "CategoryId" },
                keyValues: new object[] { 3101L, 9001L });

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "ArticleCategories",
                keyColumns: new[] { "ArticleId", "CategoryId" },
                keyValues: new object[] { 3101L, 9011L });

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "ArticleCategories",
                keyColumns: new[] { "ArticleId", "CategoryId" },
                keyValues: new object[] { 3102L, 9001L });

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "ArticleCategories",
                keyColumns: new[] { "ArticleId", "CategoryId" },
                keyValues: new object[] { 3102L, 9011L });

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "ArticleCategories",
                keyColumns: new[] { "ArticleId", "CategoryId" },
                keyValues: new object[] { 3103L, 9001L });

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "ArticleCategories",
                keyColumns: new[] { "ArticleId", "CategoryId" },
                keyValues: new object[] { 3103L, 9012L });

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "ArticleCategories",
                keyColumns: new[] { "ArticleId", "CategoryId" },
                keyValues: new object[] { 3104L, 9002L });

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "ArticleCategories",
                keyColumns: new[] { "ArticleId", "CategoryId" },
                keyValues: new object[] { 3104L, 9022L });

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "ArticleCategories",
                keyColumns: new[] { "ArticleId", "CategoryId" },
                keyValues: new object[] { 3105L, 9003L });

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "ArticleCategories",
                keyColumns: new[] { "ArticleId", "CategoryId" },
                keyValues: new object[] { 3105L, 9032L });

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "Articles",
                keyColumn: "Id",
                keyValue: 3101L);

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "Articles",
                keyColumn: "Id",
                keyValue: 3102L);

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "Articles",
                keyColumn: "Id",
                keyValue: 3103L);

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "Articles",
                keyColumn: "Id",
                keyValue: 3104L);

            migrationBuilder.DeleteData(
                schema: "Article",
                table: "Articles",
                keyColumn: "Id",
                keyValue: 3105L);
        }
    }
}
