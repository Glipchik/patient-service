using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatientService.DataAccess.Entities;

namespace PatientService.DataAccess.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.HasKey(p => p.Id);
        builder.OwnsOne(p => p.Name, name =>
        {
            name.Property(n => n.FirstName)
                .IsRequired()
                .HasMaxLength(50);
            name.Property(n => n.Family)
                .IsRequired()
                .HasMaxLength(100);
        });
        builder.Property(p => p.Gender).IsRequired();
        builder.Property(p => p.BirthDate).IsRequired();
        builder.Property(p => p.IsActive).IsRequired();
    }
}
