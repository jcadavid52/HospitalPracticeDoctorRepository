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
            var doctor = new Doctor
            {
                Name = new Name(request.Name),
                LastName = new LastName(request.LastName),
                Email = new Email(request.Email),
                PhoneNumber = new PhoneNumber(request.PhoneNumber),
                Document = new Document(request.Document),
                DocumentType = DocumentType.From(request.DocumentType),
                Address = new Address(request.Address),
                Birthdate = new BirthDate(request.BirthDate),
                Age = new Age(new BirthDate(request.BirthDate).GetAge()),
                MedicalRecordNumber = new MedicalRecordNumber(request.MedicalRecordNumber),
                SpecialismId = request.SpecialismId
            };

            await doctorService.ValidateEmailDuplicate(request.Email);
            await doctorService.ValidateDocumentDuplicate(request.Document);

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
