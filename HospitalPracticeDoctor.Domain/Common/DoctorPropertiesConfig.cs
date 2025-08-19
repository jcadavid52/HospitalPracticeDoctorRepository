namespace HospitalPracticeDoctor.Domain.Common
{
    public enum DoctorPropertiesConfig
    {
        NameMaxLength = 50,
        NameMinLength = 2,
        LastNameMaxLength = 50,
        LastNameMinLength = 2,
        DocumentMaxLength = 15,
        DocumentMinLength = 4,
        RecordNumberMinLength = 4,
        RecordNumberMaxLength = 15,
        EmailMaxLength = 50,
        EmailMinLength = 5,
        PhoneNumberMaxLength = 10,
        PhoneNumberMinLength = 7,
        AddressMaxLength = 80,
        AddressMinLength = 4,
        AgeMaximum = 110,
        AgeMinimum = 1,
    }
}