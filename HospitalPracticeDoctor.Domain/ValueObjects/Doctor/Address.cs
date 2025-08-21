using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.Exceptions;

namespace HospitalPracticeDoctor.Domain.ValueObjects.Doctor
{
    public sealed class Address
    {
        public string Value { get; } = default!;

        public Address(string value)
        {
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
                throw new PropertieRequiredException($"La propiedad '{nameof(Address)}' es requerida");

            if (value.Length > (int)DoctorPropertiesConfig.AddressMaxLength || value.Length < (int)DoctorPropertiesConfig.AddressMinLength)
                throw new PropertieLengthException($"La propiedad '{nameof(Address)}' debe tener entre {(int)DoctorPropertiesConfig.AddressMinLength} y {(int)DoctorPropertiesConfig.AddressMaxLength} caracteres");

            Value = value;
        }

        public override bool Equals(object obj) => obj is Address other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value;
    }
}
