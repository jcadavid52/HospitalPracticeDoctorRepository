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

            builder.OwnsOne(d => d.Name, name =>
            {
                name.Property(n => n.Value)
                    .HasColumnName("Name")
                    .IsRequired()
                    .HasMaxLength((int)DoctorPropertiesConfig.NameMaxLength);
            });

            builder.OwnsOne(d => d.LastName, lastName =>
            {
                lastName.Property(l => l.Value)
                    .HasColumnName("LastName")
                    .IsRequired()
                    .HasMaxLength((int)DoctorPropertiesConfig.LastNameMaxLength);
            });

            builder.OwnsOne(d => d.Document, document =>
            {
                document.Property(doc => doc.Value)
                    .HasColumnName("Document")
                    .IsRequired()
                    .HasMaxLength((int)DoctorPropertiesConfig.DocumentMaxLength);
            });

            builder.OwnsOne(d => d.DocumentType, documentType =>
            {
                documentType.Property(dt => dt.Value)
                    .HasColumnName("DocumentType")
                    .IsRequired()
                    .HasMaxLength(3);
            });

            builder.OwnsOne(d => d.Email, email =>
            {
                email.Property(e => e.Value)
                    .HasColumnName("Email")
                    .IsRequired()
                    .HasMaxLength((int)DoctorPropertiesConfig.EmailMaxLength);
            });

            builder.OwnsOne(d => d.PhoneNumber, phone =>
            {
                phone.Property(p => p.Value)
                    .HasColumnName("PhoneNumber")
                    .IsRequired()
                    .HasMaxLength((int)DoctorPropertiesConfig.PhoneNumberMaxLength);
            });

            builder.OwnsOne(d => d.Address, address =>
            {
                address.Property(a => a.Value)
                    .HasColumnName("Address")
                    .IsRequired()
                    .HasMaxLength((int)DoctorPropertiesConfig.AddressMaxLength);
            });

            builder.OwnsOne(d => d.Age, age =>
            {
                age.Property(a => a.Value)
                    .HasColumnName("Age")
                    .IsRequired();
            });

            builder.OwnsOne(d => d.Birthdate, birthdate =>
            {
                birthdate.Property(b => b.Value)
                    .HasColumnName("Birthdate")
                    .IsRequired();
            });

            builder.OwnsOne(d => d.MedicalRecordNumber, mrn =>
            {
                mrn.Property(m => m.Value)
                    .HasColumnName("MedicalRecordNumber")
                    .IsRequired()
                    .HasMaxLength((int)DoctorPropertiesConfig.RecordNumberMaxLength);
            });

            builder.Property(d => d.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(d => d.Specialism)
                .WithMany(s => s.Doctors)
                .HasForeignKey(d => d.SpecialismId);
        }

    }
}
