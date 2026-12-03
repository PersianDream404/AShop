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

        builder.Property(article => article.ImageUrl)
            .HasMaxLength(1000);

        builder.Property(article => article.AuthorName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(article => article.AuthorId)
            .IsRequired(false);
    }
}
