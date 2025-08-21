using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.Exceptions;

namespace HospitalPracticeDoctor.Domain.ValueObjects.Doctor
{
    public sealed class Age
    {
        public int Value { get; }

        public Age(int value)
        {
            if (value > (int)DoctorPropertiesConfig.AgeMaximum || value < (int)DoctorPropertiesConfig.AgeMinimum)
                throw new PropertieLengthException($"La propiedad '{nameof(Age)}' debe tener entre {(int)DoctorPropertiesConfig.AgeMinimum} y {(int)DoctorPropertiesConfig.AgeMaximum}");

            Value = value;
        }

        public override bool Equals(object obj) => obj is Age other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value.ToString();
    }
}
