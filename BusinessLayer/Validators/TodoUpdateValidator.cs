using BusinessLayer.DTOs.Update;
using FluentValidation;

namespace BusinessLayer.Validators;
public class TodoUpdateValidator: AbstractValidator<DTOUpdateRequest>
{
    public TodoUpdateValidator()
    {
        RuleFor(x => x.Title).NotEmpty()
            .MaximumLength(255).WithMessage("Title can't be longer than 255 characters.");

        RuleFor(x=>x.Description).NotEmpty()
            .MaximumLength(1000).WithMessage("Description can't be longer than 1000 characters.");

        RuleFor(x => x.Due_date).GreaterThanOrEqualTo(x => x.Created_date)
            .WithMessage("Due Date can't be earlier than Created Date.");
    }
}
