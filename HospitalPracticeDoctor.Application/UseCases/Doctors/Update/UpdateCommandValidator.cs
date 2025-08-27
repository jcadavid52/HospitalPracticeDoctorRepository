using FluentValidation;

namespace HospitalPracticeDoctor.Application.UseCases.Doctors.Update
{
    public class UpdateCommandValidator:AbstractValidator<UpdateCommand>
    {
        public UpdateCommandValidator()
        {
            RuleFor(x => x.Name)
               .NotEmpty()
               .When(x => x.Name != null)
               .WithMessage("Este campo no puede estar vacío");
            RuleFor(x => x.LastName)
               .NotEmpty()
               .When(x => x.LastName != null)
               .WithMessage("Este campo no puede estar vacío");
            RuleFor(x => x.DocumentType)
               .NotEmpty()
               .When(x => x.DocumentType != null)
               .WithMessage("Este campo no puede estar vacío");
            RuleFor(x => x.Document)
                .NotEmpty()
                .When(x => x.Document != null)
                .WithMessage("Este campo no puede estar vacío");
            RuleFor(x => x.Email)
                .NotEmpty()
                .When(x => x.Email != null)
                .WithMessage("Este campo no puede estar vacío");
            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .When(x => x.PhoneNumber != null)
                .WithMessage("Este campo no puede estar vacío");
            RuleFor(x => x.Address)
                .NotEmpty()
                .When(x => x.Address != null)
                .WithMessage("Este campo no puede estar vacío");
            RuleFor(x => x.BirthDate)
                .NotEmpty()
                .When(x => x.BirthDate != null)
                .WithMessage("Este campo no puede estar vacío");
        }
    }
}
