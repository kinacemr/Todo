using BusinessLayer.DTOs.Create;
using FluentValidation;

namespace BusinessLayer.Validators;
public class TodoCreateValidator : AbstractValidator<DTOCreateRequest>
{
    public TodoCreateValidator()
    {
        RuleFor(t => t.Title).NotEmpty()
            .MaximumLength(255).WithMessage("Title can't be longer than 255 characters.");

        RuleFor(t=>t.Description).NotEmpty()
                .MaximumLength(1000).WithMessage("Title can't be longer than 1000 characters.");

        RuleFor(t => t.Due_date).GreaterThanOrEqualTo(t=> t.Created_date)
                .WithMessage("Due Date can't be earlier than Created Date.");
    }
}
