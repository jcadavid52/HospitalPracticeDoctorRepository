namespace HospitalPracticeDoctor.Domain.Common
{
    public static class DoctorRegularExpressions
    {
        public const string RecordNumber = @"^\d{4,15}$";
        public const string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        public const string PhoneNumber = @"^\d{7,10}$";
        public const string Document = @"^\d{4,15}$";
    }
}