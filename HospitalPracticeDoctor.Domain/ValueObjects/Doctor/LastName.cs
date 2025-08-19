using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.Exceptions;

namespace HospitalPracticeDoctor.Domain.ValueObjects.Doctor
{
    public sealed class LastName
    {
        public string Value { get; } = default!;

        public LastName(string value)
        {
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
                throw new PropertieRequiredException($"La propiedad '{nameof(LastName)}' es requerida");

            if (value.Length > (int)DoctorPropertiesConfig.LastNameMaxLength || value.Length < (int)DoctorPropertiesConfig.LastNameMinLength)
                throw new PropertieLengthException($"La propiedad '{nameof(LastName)}' debe tener entre {(int)DoctorPropertiesConfig.LastNameMinLength} y {(int)DoctorPropertiesConfig.LastNameMaxLength} caracteres");

            Value = value;
        }

        public override bool Equals(object obj) => obj is LastName other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value;
    }
}
