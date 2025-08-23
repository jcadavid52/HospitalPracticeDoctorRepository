using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeDoctor.Domain.Exceptions
{
    [ExcludeFromCodeCoverage]
    public sealed class ConcurrencyException(string message, Exception innerException) : Exception(message, innerException)
    {
    }
}
