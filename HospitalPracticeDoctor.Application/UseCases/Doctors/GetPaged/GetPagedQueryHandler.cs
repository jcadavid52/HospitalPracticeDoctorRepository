using HospitalPracticeDoctor.Domain.Ports;
using MediatR;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.GetPaged
{
    public class GetPagedQueryHandler(IDoctorRepository doctorRepository) : IRequestHandler<GetPagedQuery, GetPagedResponse>
    {
        public async Task<GetPagedResponse> Handle(GetPagedQuery request, CancellationToken cancellationToken)
        {
            var listDoctors = await doctorRepository.GetPagedAsync(request.PageNumber,request.PageSize);

            return new GetPagedResponse(listDoctors, listDoctors.Count, request.PageSize);
        }
    }
}
