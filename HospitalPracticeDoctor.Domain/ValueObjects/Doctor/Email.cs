using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace HospitalPracticeDoctor.Domain.ValueObjects.Doctor
{
    public sealed class Email
    {
        public string Value { get; } = default!;

        public Email(string value)
        {
            value = value.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(value))
                throw new PropertieRequiredException($"La propiedad 'Email' es requerida");

            if (value.Length > (int)DoctorPropertiesConfig.EmailMaxLength || value.Length < (int)DoctorPropertiesConfig.EmailMinLength)
                throw new PropertieLengthException($"La propiedad 'Email' debe tener entre {(int)DoctorPropertiesConfig.EmailMinLength} y {(int)DoctorPropertiesConfig.EmailMaxLength} caracteres");

            if (!IsValidEmail(value))
                throw new RegularExpressionsException("correo inválido");

            Value = value;
        }

        private static bool IsValidEmail(string email) => Regex.IsMatch(email, DoctorRegularExpressions.Email);

        public override bool Equals(object obj) => obj is Email other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value;
    }
}