using HospitalPracticeDoctor.Domain.Exceptions;
using HospitalPracticeDoctor.Domain.Ports;

namespace HospitalPracticeDoctor.Application.Services
{
    [ApplicationService]
    public class DoctorService(IDoctorRepository doctorRepository)
    {
        public async Task ValidateRegisterDocumentDuplicate(string document)
        {
            var documentResult = await doctorRepository.GetDocumentAsync(document);

            if (documentResult != null)
            {
                throw new DuplicateRegisterException($"Document {document} already exists in the system.");
            }
        }

        public async Task ValidateRegisterEmailDuplicate(string email)
        {
            var emailResult = await doctorRepository.GetEmailAsync(email);
            if (emailResult != null)
            {
                throw new DuplicateRegisterException($"Email {email} already exists in the system.");
            }
        }
        public async Task ValidateUpdateDocumentDuplicate(string document,Guid id)
        {
            var documentResult = await doctorRepository.GetDocumentAsync(document);
            
            if (documentResult != null)
            {
                var doctor = await doctorRepository.GetByIdAsync(id);

                if(doctor != null && doctor.Document.Value != documentResult)
                {
                    throw new DuplicateRegisterException($"Document {document} already exists in the system.");
                }
            }
        }

        public async Task ValidateUpdateEmailDuplicate(string email, Guid id)
        {
            var emailResult = await doctorRepository.GetEmailAsync(email);

            if (emailResult != null)
            {
                var doctor = await doctorRepository.GetByIdAsync(id);

                if(doctor != null && doctor.Email.Value != emailResult)
                {
                    throw new DuplicateRegisterException($"Email {email} already exists in the system.");
                }
            }
        }
    }
}
