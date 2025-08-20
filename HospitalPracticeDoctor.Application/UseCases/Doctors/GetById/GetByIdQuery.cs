using MediatR;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.GetById
{
    public record GetByIdQuery(Guid Id):IRequest<GetByIdResponse>;
}
