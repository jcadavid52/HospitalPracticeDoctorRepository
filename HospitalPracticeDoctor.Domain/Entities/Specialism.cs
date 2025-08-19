using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.ValueObjects.Specialism;

namespace HospitalPracticeDoctor.Domain.Entities
{
    public class Specialism:DomainEntity
    {
        public Name Name { get; init; } = default!;

        public ICollection<Doctor> Doctors { get; init; } = new List<Doctor>();
    }
}