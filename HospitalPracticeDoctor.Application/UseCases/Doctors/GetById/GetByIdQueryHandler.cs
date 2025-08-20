using HospitalPracticeDoctor.Domain.Dtos;
using HospitalPracticeDoctor.Domain.Exceptions;
using HospitalPracticeDoctor.Domain.Ports;
using MediatR;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.GetById
{
    public class GetByIdQueryHandler : IRequestHandler<GetByIdQuery, GetByIdResponse>
    {
        private readonly IDoctorRepository _doctorRepository;
        public GetByIdQueryHandler(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }
        public async Task<GetByIdResponse> Handle(GetByIdQuery request, CancellationToken cancellationToken)
        {
            var doctor = await _doctorRepository.GetByIdAsync(request.Id);

            if (doctor == null)
            {
                throw new NotFoundException($"Doctor with ID {request.Id} not found.");
            }

            return new GetByIdResponse(new DoctorDto(
                  doctor.Id,
                    doctor.Name.Value,
                    doctor.LastName.Value,
                    doctor.Document.Value,
                    doctor.DocumentType.Value,
                    doctor.Email.Value,
                    doctor.PhoneNumber.Value,
                    doctor.Address.Value,
                    doctor.Birthdate.Value,
                    doctor.Age.Value,
                    doctor.MedicalRecordNumber.Value,
                    new SpecialismDto(
                        doctor.Specialism.Id,
                        doctor.Specialism.Name.Value
                    )
                ));
        }
    }
}
