using BACKEND.DTO;
using FluentValidation;

namespace BACKEND.Validators
{
    public class OrderUpdateValidator: AbstractValidator<OrderUpdateDTO>
    {
        public OrderUpdateValidator() {
            RuleFor(x => x.FlavorId).NotEmpty().WithMessage("El id es obligatorio");
            RuleFor(x => x.CustomerName).NotEmpty().WithMessage("El nombre es obligatorio");
            RuleFor(x => x.CustomerName).Length(2, 20).WithMessage("El minimo tiene que ser de 2 a 20");
        }

    }
}
