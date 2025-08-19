using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.Exceptions;

namespace HospitalPracticeDoctor.Domain.ValueObjects.Doctor
{
    public sealed class Name
    {
        public string Value { get; } = default!;

        public Name(string value)
        {
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
                throw new PropertieRequiredException($"La propiedad '{nameof(Name)}' es requerida");

            if (value.Length > (int)DoctorPropertiesConfig.NameMaxLength || value.Length < (int)DoctorPropertiesConfig.NameMinLength)
                throw new PropertieLengthException($"La propiedad '{nameof(Name)}' debe tener entre {(int)DoctorPropertiesConfig.NameMinLength} y {(int)DoctorPropertiesConfig.NameMaxLength} caracteres");

            Value = value;
        }

        public override bool Equals(object obj) => obj is Name other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value;
    }
}
