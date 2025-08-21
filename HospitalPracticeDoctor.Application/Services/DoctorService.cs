using HospitalPracticeDoctor.Domain.Exceptions;
using HospitalPracticeDoctor.Domain.Ports;

namespace HospitalPracticeDoctor.Application.Services
{
    [ApplicationService]
    public class DoctorService(IDoctorRepository doctorRepository)
    {
        public async Task ValidateDocumentDuplicate(string document)
        {
            var documentResult = await doctorRepository.GetDocumentAsync(document);

            if (documentResult != null)
            {
                throw new DuplicateRegisterException($"Document {document} already exists in the system.");
            }
        }

        public async Task ValidateEmailDuplicate(string email)
        {
            var emailResult = await doctorRepository.GetEmailAsync(email);
            if (emailResult != null)
            {
                throw new DuplicateRegisterException($"Email {email} already exists in the system.");
            }
        }
    }
}
