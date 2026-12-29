using System;
using dotnetService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace dotnetService.Infrastructure.Postgres.Configurations;

public class PositionConfiguration : IEntityTypeConfiguration<Position>
{
    

    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.ToTable("positions");

        builder.HasMany(p => p.Positions)
               .WithOne()
               .HasForeignKey(dp => dp.PositionId);

        builder.HasKey(p => p.Id);

        builder
               .HasOne<Department>()
               .WithMany()
               .HasForeignKey(p => p.DepartmentId);

        builder
               .Property(p => p.Name)
               .IsRequired()
               .HasColumnName("name");

        builder
               .Property(p => p.CreateAt)
               .IsRequired()
               .HasColumnName("createAt");

        builder
              .Property(p => p.UpdateAt)
              .IsRequired()
              .HasColumnName("updateAt");
    }
}
