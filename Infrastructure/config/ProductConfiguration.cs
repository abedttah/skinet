using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.config;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
builder.Property(x => x.price).HasColumnType("decimal(18,2)");
builder.Property(x => x.name).IsRequired().HasMaxLength(100);
    }
}
