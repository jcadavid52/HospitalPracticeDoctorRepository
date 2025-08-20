using HospitalPracticeDoctor.Domain.Dtos;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.GetPaged
{
    public record GetPagedResponse(List<DoctorDto> Items,int TotalCount,int PageSize);
}
