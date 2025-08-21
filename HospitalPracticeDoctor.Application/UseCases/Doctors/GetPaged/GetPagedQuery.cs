using MediatR;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.GetPaged
{
    public record GetPagedQuery(int PageNumber = 1, int PageSize = 10) :IRequest<GetPagedResponse>;
}
