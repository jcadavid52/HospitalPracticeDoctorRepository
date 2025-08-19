using MediatR;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.GetAll
{
    public record GetAllQuery(): IRequest<GetAllResponse>;
}
    