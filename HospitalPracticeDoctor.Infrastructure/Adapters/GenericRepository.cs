using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.Ports;
using HospitalPracticeDoctor.Infrastructure.DataSource;

namespace HospitalPracticeDoctor.Infrastructure.Adapters
{
    public class GenericRepository<T>(DataContext context) : IGenericRepository<T> where T : DomainEntity
    {
        public IQueryable<T> Query() => context.Set<T>();

        public async Task AddAsync(T entity) => await context.Set<T>().AddAsync(entity);

        public void Delete(T Entity) => context.Set<T>().Remove(Entity);
    }
}
