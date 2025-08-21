using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.Exceptions;
using HospitalPracticeDoctor.Domain.ValueObjects.Doctor;

namespace HospitalPracticeDoctor.Domain.ValueObjects.Specialism
{
    public class Name
    {
        public string Value { get; } = default!;

        public Name(string value)
        {
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
                throw new PropertieRequiredException($"La propiedad '{nameof(Name)}' es requerida");

            if (value.Length > (int)SpecialismPropertiesConfig.NameMaxLength || value.Length < (int)SpecialismPropertiesConfig.NameMinLength)
                throw new PropertieLengthException($"La propiedad '{nameof(Name)}' debe tener entre {(int)SpecialismPropertiesConfig.NameMinLength} y {(int)SpecialismPropertiesConfig.NameMaxLength} caracteres");

            Value = value;
        }

        public override bool Equals(object obj) => obj is MedicalRecordNumber other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value;
    }
}