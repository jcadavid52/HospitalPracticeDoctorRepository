using HospitalPracticeDoctor.Domain.Exceptions;
using HospitalPracticeDoctor.Domain.Ports;
using MediatR;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.Delete
{
    public class DeleteCommandHandler(
        IDoctorRepository doctorRepository,
        IUnitOfWork unitOfWork
        ) : IRequestHandler<DeleteCommand, Guid>
    {
        public async Task<Guid> Handle(DeleteCommand request, CancellationToken cancellationToken)
        {
            var doctor = await doctorRepository.GetByIdAsync(request.Id)
                ?? throw new NotFoundException("entidad no encontrada");

            doctorRepository.Delete(doctor);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return doctor.Id;
        }
    }
}
