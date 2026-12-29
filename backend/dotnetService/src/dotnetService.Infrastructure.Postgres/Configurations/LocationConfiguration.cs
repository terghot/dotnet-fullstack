using System;
using System.ComponentModel.DataAnnotations;
using dotnetService.Domain.Departments;
using dotnetService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace dotnetService.Infrastructure.Postgres.Configurations;

public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("locations");

        builder.HasKey(l => l.Id);

        builder
              .HasMany(l => l.Locations)
              .WithOne()
              .HasForeignKey(dl => dl.LocationId);
        
        //builder.Department(нужен или нет хз)

        builder
               .Property(l => l.Name)
               .IsRequired()
               .HasMaxLength(LengthConstans.Length200)
               .HasColumnName("name");

        builder
               .Property(l => l.Address)
               .HasColumnName("address");

        builder
               .Property(l => l.CreateAt)
               .IsRequired()
               .HasColumnName("createAt");

        builder
               .Property(l => l.UpdateAt)
               .IsRequired()
               .HasColumnName("updateAt");

    }
}
