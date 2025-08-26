using HospitalPracticeDoctor.Application.Services;
using HospitalPracticeDoctor.Domain.Dtos;
using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.Ports;
using HospitalPracticeDoctor.Domain.ValueObjects.Doctor;
using MediatR;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.Add
{
    public class AddCommandHandler(
        IDoctorRepository doctorRepository,
        DoctorService doctorService,
        IUnitOfWork unitOfWork,
        IAccountHttpService accountHttpService
        ) : IRequestHandler<AddCommand, AddResponse>
    {
        public async Task<AddResponse> Handle(AddCommand request, CancellationToken cancellationToken)
        {
            var doctor = Doctor.Create(
                new Name(request.Name),
                new LastName(request.LastName),
                new Document(request.Document),
                DocumentType.From(request.DocumentType),
                new Email(request.Email),
                new PhoneNumber(request.PhoneNumber),
                new Address(request.Address),
                new BirthDate(request.BirthDate),
                new MedicalRecordNumber(request.MedicalRecordNumber),
                request.SpecialismId
            );

            await doctorService.ValidateRegisterEmailDuplicate(request.Email);
            await doctorService.ValidateRegisterDocumentDuplicate(request.Document);

            await doctorRepository.AddAsync(doctor);

            await accountHttpService.CreateAccountAsync(
                new CreateAccountDto(
                     doctor.Name.Value + " " + doctor.LastName.Value,
                    doctor.Email.Value,
                    doctor.Document.Value,
                    doctor.DocumentType.Value,
                    "CambiarPassword123*",
                    "CambiarPassword123*"
                )
            );

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return new AddResponse(
                doctor.Id,
                doctor.Name.Value + " " + doctor.LastName.Value,
                doctor.Document.Value,
                doctor.DocumentType.Value,
                doctor.Email.Value,
                doctor.PhoneNumber.Value,
                doctor.Address.Value,
                doctor.Birthdate.Value,
                doctor.Age.Value,
                doctor.MedicalRecordNumber.Value,
                doctor.SpecialismId
            );
        }
    }
}
