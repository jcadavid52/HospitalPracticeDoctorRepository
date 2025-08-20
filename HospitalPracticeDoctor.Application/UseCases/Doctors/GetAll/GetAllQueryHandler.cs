using HospitalPracticeDoctor.Domain.Dtos;
using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.Ports;
using MediatR;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.GetAll
{
    public class GetAllQueryHandler(IDoctorRepository doctorRepository) : IRequestHandler<GetAllQuery, GetAllResponse>
    {
        public async Task<GetAllResponse> Handle(GetAllQuery request, CancellationToken cancellationToken)
        {
            var listDoctors = await doctorRepository.GetAllAsync();

            var listDoctorDto = listDoctors.Select(doctor => new DoctorDto(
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
                 doctor.SpecialismId,
                 doctor.Specialism.Name.Value)
                
            )).ToList();

            return new GetAllResponse(listDoctorDto);
        }
    }
}
