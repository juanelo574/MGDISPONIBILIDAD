using Disponibilidad.Models;
using FluentValidation;

namespace Disponibilidad.Validaciones
{
    public class ValidarTractor : AbstractValidator<Tractor>
    {
        public ValidarTractor()
        {
            RuleFor(t => t.Codigo)
                .GreaterThan(0)
                .WithMessage("El código del tractor debe ser un número positivo.")
                .NotEmpty();
            RuleFor(t => t.Marca)
                .NotEmpty()
                .WithMessage("La marca del tractor es obligatoria.")
                .MaximumLength(50)
                .WithMessage("Seleccione la marca del tractor.");
            RuleFor(t => t.Serie)
                .NotEmpty()
                .WithMessage("La serie del tractor es obligatoria.")
                .MaximumLength(50)
                .WithMessage("Seleccione la Serie del Tractor.");
            RuleFor(t => t.Foto)
                .MaximumLength(500)
                .NotEmpty()
                .WithMessage("La foto del tractor es obligatoria.")
                .When(t => !string.IsNullOrEmpty(t.Foto));
        }
    }
}
