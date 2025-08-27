namespace HospitalPracticeDoctor.Domain.Ports
{
    public interface IGenericRepository<T> where T : class
    {
        IQueryable<T> Query();

        Task AddAsync(T entity);

        void Delete(T Entity);
    }
}
