using HospitalPracticeDoctor.Domain.Common;
using HospitalPracticeDoctor.Domain.Exceptions;
using System.Reflection.Metadata;
using System.Text.RegularExpressions;

namespace HospitalPracticeDoctor.Domain.ValueObjects.Doctor
{
    public class MedicalRecordNumber
    {
        public string Value { get; } = default!;

        public MedicalRecordNumber(string value)
        {
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
                throw new PropertieRequiredException($"La propiedad '{nameof(MedicalRecordNumber)}' es requerida");

            if(value.Length > (int)DoctorPropertiesConfig.RecordNumberMaxLength || value.Length < (int)DoctorPropertiesConfig.RecordNumberMinLength)
                throw new PropertieLengthException($"La propiedad '{nameof(MedicalRecordNumber)}' debe tener entre {(int)DoctorPropertiesConfig.RecordNumberMinLength} y {(int)DoctorPropertiesConfig.RecordNumberMaxLength} caracteres");

            if (!IsValidRecordNumber(value))
                throw new RegularExpressionsException("número de registro inválido");

            Value = value;
        }

        private static bool IsValidRecordNumber(string recordNumber) => Regex.IsMatch(recordNumber, DoctorRegularExpressions.RecordNumber);

        public override bool Equals(object obj) => obj is MedicalRecordNumber other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value;
    }
}