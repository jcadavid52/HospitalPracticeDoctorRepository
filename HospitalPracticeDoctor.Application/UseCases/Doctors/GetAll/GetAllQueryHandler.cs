using HospitalPracticeDoctor.Domain.Entities;
using HospitalPracticeDoctor.Domain.Ports;
using HospitalPracticeDoctor.Domain.ValueObjects.Doctor;
using MediatR;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.GetAll
{
    public class GetAllQueryHandler(IDoctorRepository doctorRepository) : IRequestHandler<GetAllQuery, GetAllResponse>
    {
        public async Task<GetAllResponse> Handle(GetAllQuery request, CancellationToken cancellationToken)
        {
            var listDoctors = await doctorRepository.GetAllAsync();

            return new GetAllResponse(listDoctors);
        }
    }
}
