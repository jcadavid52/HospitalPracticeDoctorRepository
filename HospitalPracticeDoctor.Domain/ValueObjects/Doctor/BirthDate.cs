using HospitalPracticeDoctor.Domain.Exceptions;

namespace HospitalPracticeDoctor.Domain.ValueObjects.Doctor
{
    public sealed class BirthDate
    {
        public DateOnly Value { get; }

        public BirthDate(DateOnly value)
        {
            if (value == default)
                throw new PropertieRequiredException($"La propiedad '{nameof(BirthDate)}' es requerida");

            if (value > DateOnly.FromDateTime(DateTime.UtcNow))
                throw new BirthDateException("La fecha de nacimiento no puede ser futura.");

            Value = value;
        }

        public int GetAge()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            int age = today.Year - Value.Year;
            if (today < Value.AddYears(age))
                age--;

            return age;
        }

        public override string ToString() => Value.ToString("yyyy-MM-dd");
    }
}
