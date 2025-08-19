using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.ValueObjects.Specialism;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalPracticeDoctor.Infrastructure.DataSource
{
    public class SpecialismModelConfiguration : IEntityTypeConfiguration<Specialism>
    {
        public void Configure(EntityTypeBuilder<Specialism> builder)
        {
            builder.ToTable("Specialisms");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Name)
                .HasConversion(name => name.Value,
                    value => new Name(value))
                .IsRequired()
                .HasMaxLength((int)SpecialismPropertiesConfig.NameMaxLength);

            builder.HasMany(s => s.Doctors)
                .WithOne(p => p.Specialism)
                .HasForeignKey(p => p.SpecialismId);
        }
    }
}
