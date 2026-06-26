using FluentValidation;
using JobMarketPlace.API.DTOs;

namespace JobMarketPlace.API.Validators
{
    public class UpdateJobValidator : AbstractValidator<UpdateJobDto>
    {
        public UpdateJobValidator()
        {
            RuleFor(x => x.Description)
                .NotEmpty();

            RuleFor(x => x.Budget)
                .GreaterThan(0);

            RuleFor(x => x.DueDate)
                .GreaterThan(x => x.StartDate);
        }
    }
}
