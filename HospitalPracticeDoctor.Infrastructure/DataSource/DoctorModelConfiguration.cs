using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.ValueObjects.Doctor;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalPracticeDoctor.Infrastructure.DataSource
{
    public class DoctorModelConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.ToTable("Doctors");

            builder.HasKey(d => d.Id);
            builder.Property(d => d.Name)
                .HasConversion(name => name.Value,
                    value => new Name(value))
                .IsRequired()
                .HasMaxLength((int)DoctorPropertiesConfig.NameMaxLength);

            builder.Property(d => d.LastName)
                .HasConversion(lastName => lastName.Value,
                    value => new LastName(value))
                .IsRequired()
                .HasMaxLength((int)DoctorPropertiesConfig.LastNameMaxLength);

            builder.Property(d => d.Document)
                .HasConversion(document => document.Value,
                    value => new Document(value))
                .IsRequired()
                .HasMaxLength((int)DoctorPropertiesConfig.DocumentMaxLength);

            builder.Property(d => d.DocumentType)
                .HasConversion(documentType => documentType.Value,
                   value => DocumentType.From(value))
                .IsRequired()
                .HasMaxLength(3);

            builder.Property(d => d.Email)
                .HasConversion(email => email.Value,
                    value => new Email(value))
                .IsRequired()
                .HasMaxLength((int)DoctorPropertiesConfig.EmailMaxLength);

            builder.Property(d => d.PhoneNumber)
                .HasConversion(phoneNumber => phoneNumber.Value,
                    value => new PhoneNumber(value))
                .IsRequired()
                .HasMaxLength((int)DoctorPropertiesConfig.PhoneNumberMaxLength);

            builder.Property(d => d.Address)
                .HasConversion(address => address.Value,
                    value => new Address(value))
                .IsRequired()
                .HasMaxLength((int)DoctorPropertiesConfig.AddressMaxLength);

            builder.Property(d => d.Age)
                .HasConversion(age => age.Value,
                    value => new Age(value))
                .IsRequired();

            builder.Property(d => d.Birthdate)
                .HasConversion(birthdate => birthdate.Value,
                    value => new BirthDate(value))
                .IsRequired();

            builder.Property(d => d.MedicalRecordNumber)
                .HasConversion(mrn => mrn.Value,
                    value => new MedicalRecordNumber(value))
                .IsRequired()
                .HasMaxLength((int)DoctorPropertiesConfig.RecordNumberMaxLength);

            builder.Property(d => d.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(d => d.Specialism)
                .WithMany(s => s.Doctors)
                .HasForeignKey(d => d.SpecialismId);
        }
    }
}
