using Domain.Enums;
using DTOs;
using FluentValidation.TestHelper;
using RequestValidators;
using Xunit;

namespace Claims.Tests.Validators
{
    public class CoverValidatorTests
    {
        private readonly CoverValidator _validator;

        public CoverValidatorTests()
        {
            _validator = new CoverValidator();
        }

        [Fact]
        public async Task Validate_ValidCover_PassesValidation()
        {
            // Arrange
            var coverDto = new CreateCoverDto
            {
                StartDate = DateTime.Today.AddDays(1),
                EndDate = DateTime.Today.AddDays(31),
                Type = CoverType.Yacht
            };

            // Act
            var result = await _validator.TestValidateAsync(coverDto);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public async Task Validate_StartDateInPast_FailsValidation()
        {
            // Arrange
            var coverDto = new CreateCoverDto
            {
                StartDate = DateTime.Today.AddDays(-1),
                EndDate = DateTime.Today.AddDays(30),
                Type = CoverType.Yacht
            };

            // Act
            var result = await _validator.TestValidateAsync(coverDto);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.StartDate)
                .WithErrorMessage("Start date cannot be in the past");
        }

        [Fact]
        public async Task Validate_StartDateToday_PassesValidation()
        {
            // Arrange
            var coverDto = new CreateCoverDto
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(30),
                Type = CoverType.Yacht
            };

            // Act
            var result = await _validator.TestValidateAsync(coverDto);

            // Assert
            result.ShouldNotHaveValidationErrorFor(c => c.StartDate);
        }

        [Fact]
        public async Task Validate_EndDateBeforeStartDate_FailsValidation()
        {
            // Arrange
            var coverDto = new CreateCoverDto
            {
                StartDate = DateTime.Today.AddDays(10),
                EndDate = DateTime.Today.AddDays(5),
                Type = CoverType.Yacht
            };

            // Act
            var result = await _validator.TestValidateAsync(coverDto);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.EndDate)
                .WithErrorMessage("End date must be after start date");
        }

        [Fact]
        public async Task Validate_InsurancePeriodExceeds365Days_FailsValidation()
        {
            // Arrange
            var coverDto = new CreateCoverDto
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(366),
                Type = CoverType.Yacht
            };

            // Act
            var result = await _validator.TestValidateAsync(coverDto);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c)
                .WithErrorMessage("Insurance period cannot exceed 365 days (1 year)");
        }

        [Fact]
        public async Task Validate_InsurancePeriodExactly365Days_PassesValidation()
        {
            // Arrange
            var coverDto = new CreateCoverDto
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(365),
                Type = CoverType.Yacht
            };

            // Act
            var result = await _validator.TestValidateAsync(coverDto);

            // Assert
            result.ShouldNotHaveValidationErrorFor(c => c);
        }

        [Theory]
        [InlineData(CoverType.Yacht)]
        [InlineData(CoverType.PassengerShip)]
        [InlineData(CoverType.Tanker)]
        [InlineData(CoverType.ContainerShip)]
        [InlineData(CoverType.BulkCarrier)]
        public async Task Validate_ValidCoverType_PassesValidation(CoverType coverType)
        {
            // Arrange
            var coverDto = new CreateCoverDto
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(30),
                Type = coverType
            };

            // Act
            var result = await _validator.TestValidateAsync(coverDto);

            // Assert
            result.ShouldNotHaveValidationErrorFor(c => c.Type);
        }
    }
}
