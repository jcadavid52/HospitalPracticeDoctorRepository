using HospitalPracticeDoctor.Application.Services;
using HospitalPracticeDoctor.Domain.Dtos;
using HospitalPracticeDoctor.Domain.Exceptions;
using HospitalPracticeDoctor.Domain.Ports;
using MediatR;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.Update
{
    public class UpdateCommandHandler(
        IDoctorRepository doctorRepository,
        IUnitOfWork unitOfWork,
        DoctorService doctorService 
        ) : IRequestHandler<UpdateCommand,Guid>
    {
        public async Task<Guid> Handle(UpdateCommand request,
            CancellationToken cancellationToken)
        {
            var doctorUpdateDto = new DoctorUpdateDto(
                request.Id,
                request.Name,
                request.LastName,
                request.DocumentType,
                request.Document,
                request.Email,
                request.PhoneNumber,
                request.Address,
                request.BirthDate,
                request.SpecialismId
            );

            if(doctorUpdateDto.Document != null)
            {
               await doctorService.ValidateUpdateDocumentDuplicate(doctorUpdateDto.Document,doctorUpdateDto.Id);
            }

            if(doctorUpdateDto.Email != null)
            {
                await doctorService.ValidateUpdateEmailDuplicate(doctorUpdateDto.Email,doctorUpdateDto.Id);
            }

            var updateResult = await doctorRepository.UpdateAsync(doctorUpdateDto)
                ?? throw new NotFoundException("entidad no encontrada");

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return updateResult.Id;
        }
    }
}
