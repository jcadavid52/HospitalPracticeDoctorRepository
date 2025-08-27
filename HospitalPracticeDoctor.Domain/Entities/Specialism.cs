using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.ValueObjects.Specialism;

namespace HospitalPracticeDoctor.Domain.Entities
{
    public class Specialism: DomainEntity
    {
        private Specialism() { }

        private Specialism(Name name)
        {
            Name = name;
        }

        public Name Name { get; private set; } = default!;

        public ICollection<Doctor> Doctors { get; private set; } = new List<Doctor>();

        public static Specialism Create(Name name) => new(name);
    }
}