using HospitalPracticeDoctor.Domain.Common;

namespace HospitalPracticeDoctor.Domain.Entities
{
    public class Specialism:DomainEntity
    {
        public string Name { get; init; } = default!;
    }
}