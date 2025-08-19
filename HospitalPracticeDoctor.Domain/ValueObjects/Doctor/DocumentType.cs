using HospitalPracticeDoctor.Domain.Exceptions;

namespace HospitalPracticeDoctor.Domain.ValueObjects.Doctor
{
    public sealed class DocumentType
    {
        public static readonly DocumentType Cedula = new("CC");
        public static readonly DocumentType TarjetaIdentidad = new("TI");
        public static readonly DocumentType Pasaporte = new("PA");
        public static readonly DocumentType Nit = new("NIT");

        public string Value { get; }

        private DocumentType(string value)
        {
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
                throw new PropertieRequiredException($"La propiedad '{nameof(DocumentType)}' es requerida");

            Value = value;
        }

        public override string ToString() => Value;

        public static DocumentType From(string value) =>
        value switch
        {
            "CC" => Cedula,
            "PA" => Pasaporte,
            "NIT" => Nit,
            "TI" => TarjetaIdentidad,
            _ => throw new ArgumentException($"Tipo de documento inválido: {value}")
        };
    }
}
