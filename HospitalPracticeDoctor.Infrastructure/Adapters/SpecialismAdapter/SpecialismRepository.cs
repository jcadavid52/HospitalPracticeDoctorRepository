using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.Ports;
using HospitalPracticeDoctor.Infrastructure.DataSource;

namespace HospitalPracticeDoctor.Infrastructure.Adapters.SpecialismAdapter
{
    [Repository]
    public class SpecialismRepository(DataContext context):GenericRepository<Specialism>(context),ISpecialismRepository
    {
    }
}
