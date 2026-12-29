using System;
using dotnetService.Domain.Departments;
using dotnetService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace dotnetService.Infrastructure.Postgres.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    

    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("departments");

        builder.HasMany(d => d.Positions)
               .WithOne()
               .HasForeignKey(dp => dp.DepartmentId);

        builder
              .HasKey(d => d.Id);

        builder
              .Property(d => d.Name)
              .IsRequired()
              .HasMaxLength(LengthConstans.Length200)
              .HasColumnName("name");

        builder
              .HasIndex(d => d.Slug)
              .IsUnique()
              .HasDatabaseName("ux_department_slug");

        builder
              .Property(d => d.Path)
              .HasColumnName("path");

        builder
              .HasOne<Department>()
              .WithMany()
              .HasForeignKey(d => d.ParentId)
              .HasConstraintName("fk_department_parent_id");

        builder
               .Property(d => d.CreateAt)
               .IsRequired()
               .HasColumnName("createAt");

        builder
               .Property(d => d.UpdateAt)
               .IsRequired()
               .HasColumnName("updateAt");

            builder
                   .HasMany(d => d.Locations)
                   .WithOne()
                  .HasForeignKey(dl => dl.DepartmentId);

    }
}
