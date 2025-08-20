namespace HospitalPracticeDoctor.Domain.Exceptions
{
    public sealed class ConcurrencyException(string message, Exception innerException) : Exception(message, innerException)
    {
    }
}
