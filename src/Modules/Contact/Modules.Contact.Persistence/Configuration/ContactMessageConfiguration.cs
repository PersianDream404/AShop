using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Modules.Contact.Domain.Entities;

namespace Modules.Contact.Persistence.Configuration;

public sealed class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessageEntity>
{
    public void Configure(EntityTypeBuilder<ContactMessageEntity> builder)
    {
        builder.ToTable("ContactMessages");
        builder.HasKey(message => message.Id);

        builder.Property(message => message.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(message => message.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(message => message.Message)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(message => message.Subject)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(message => message.CreatedAt)
            .IsRequired();

        builder.HasIndex(message => message.CreatedAt);
    }
}
