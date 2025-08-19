using HospitalPracticeDoctor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalPracticeDoctor.Infrastructure.DataSource
{
    public class DataContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Doctor> Doctors { get; set; } = default!;
        public DbSet<Specialism> Specialisms { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(DataContext).Assembly);
        }
    }
}
