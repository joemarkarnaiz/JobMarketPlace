using FluentValidation;
using JobMarketPlace.API.DTOs;

namespace JobMarketPlace.API.Validators
{
    public class CreateJobValidator : AbstractValidator<CreateJobDto>
    {
        public CreateJobValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty();

            RuleFor(x => x.Description)
                .NotEmpty()
                .MaximumLength(1000);

            RuleFor(x => x.Budget)
                .GreaterThan(0);

            RuleFor(x => x.StartDate)
                .NotEmpty();

            RuleFor(x => x.DueDate)
                .GreaterThan(x => x.StartDate);
        }
    }
}
