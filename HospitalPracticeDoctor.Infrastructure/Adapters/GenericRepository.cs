using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.Ports;
using HospitalPracticeDoctor.Infrastructure.DataSource;

namespace HospitalPracticeDoctor.Infrastructure.Adapters
{
    public class GenericRepository<T>(DataContext context) : IGenericRepository<T> where T : DomainEntity
    {
        public IQueryable<T> Query() => context.Set<T>();
    }
}
