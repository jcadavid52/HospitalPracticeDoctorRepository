using MediatR;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.Delete
{
    public record DeleteCommand():IRequest<Guid>
    {
        public Guid Id { get; init; }
    }
}
