using HospitalPracticeDoctor.Domain.Entities;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.GetPaged
{
    public record GetPagedResponse(List<Doctor> Items,int TotalCount,int PageSize);
}
