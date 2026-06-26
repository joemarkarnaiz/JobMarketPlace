using FluentAssertions;
using JobMarketPlace.API.DTOs;
using JobMarketPlace.API.Validators;

namespace JobMarketPlace.Tests.Validators
{
    public class CreateJobValidatorTests
    {
        [Fact]
        public void Budget_ShouldBeGreaterThanZero()
        {
            var validator = new CreateJobValidator();

            var dto = new CreateJobDto
            {
                Budget = -1
            };

            var result = validator.Validate(dto);

            result.IsValid.Should().BeFalse();
        }
    }
}
