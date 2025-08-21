using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace HospitalPracticeDoctor.Domain.ValueObjects.Doctor
{
    public sealed class PhoneNumber
    {
        public string Value { get; } = default!;

        public PhoneNumber(string value)
        {
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
                throw new PropertieRequiredException($"La propiedad '{nameof(PhoneNumber)}' es requerida");

            if (value.Length > (int)DoctorPropertiesConfig.PhoneNumberMaxLength || value.Length < (int)DoctorPropertiesConfig.PhoneNumberMinLength)
                throw new PropertieLengthException($"La propiedad '{nameof(PhoneNumber)}' debe tener entre {(int)DoctorPropertiesConfig.PhoneNumberMinLength} y {(int)DoctorPropertiesConfig.PhoneNumberMaxLength} caracteres");

            if (!IsValidPhoneNumber(value))
                throw new RegularExpressionsException("teléfono inválido");

            Value = value;
        }

        private static bool IsValidPhoneNumber(string phoneNumber) => Regex.IsMatch(phoneNumber, DoctorRegularExpressions.PhoneNumber);

        public override bool Equals(object obj) => obj is PhoneNumber other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value;
    }
}