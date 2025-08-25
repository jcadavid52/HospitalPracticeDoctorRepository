using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.ValueObjects.Specialism;

namespace HospitalPracticeDoctor.DomainTests
{
    public class SpecialismDataBuilder
    {
        private Guid _id = Guid.NewGuid();
        private string _name = "Cardiology";

        public SpecialismDataBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public Specialism Build()
        {
           return Specialism.Create(new Name(_name));
        }
    }
}
