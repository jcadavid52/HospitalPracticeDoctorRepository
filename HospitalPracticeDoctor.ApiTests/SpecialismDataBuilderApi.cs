using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.ValueObjects.Specialism;

namespace HospitalPracticeDoctor.ApiTests
{
    public class SpecialismDataBuilderApi
    {
        private string _name = "Cardiology";

        public SpecialismDataBuilderApi WithName(string name)
        {
            _name = name;
            return this;
        }

        public Specialism Build()
        {
            return new Specialism
            {
                Name = new Name(_name),
            };
        }
    }
}
