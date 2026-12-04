using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Faq.Domain.Entities;

namespace Modules.Faq.Persistence.Configuration;

public sealed class FaqConfiguration : IEntityTypeConfiguration<FaqEntity>
{
    public void Configure(EntityTypeBuilder<FaqEntity> builder)
    {
        builder.ToTable("Faqs");
        builder.HasKey(faq => faq.Id);
        builder.Property(faq => faq.Question).IsRequired();
        builder.Property(faq => faq.Answer).IsRequired();
    }
}
