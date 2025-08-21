using HospitalPracticeDoctor.Domain.Dtos;
using HospitalPracticeDoctor.Domain.Ports;
using MediatR;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.GetPaged
{
    public class GetPagedQueryHandler(IDoctorRepository doctorRepository) : IRequestHandler<GetPagedQuery, GetPagedResponse>
    {
        public async Task<GetPagedResponse> Handle(GetPagedQuery request, CancellationToken cancellationToken)
        {
            var listDoctors = await doctorRepository.GetPagedAsync(request.PageNumber,request.PageSize);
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

            return new GetPagedResponse(listDoctorDto, listDoctors.Count, request.PageSize);
        }
    }
}
