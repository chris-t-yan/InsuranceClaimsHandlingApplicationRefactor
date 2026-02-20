using DataAccess;
using Domain.Models;
using DTOs;
using FluentValidation.TestHelper;
using Moq;
using RequestValidators;
using Xunit;

namespace Claims.Tests.Validators
{
    public class ClaimValidatorTests
    {
        private readonly Mock<IRepository<Cover>> _mockCoverRepository;
        private readonly ClaimValidator _validator;

        public ClaimValidatorTests()
        {
            _mockCoverRepository = new Mock<IRepository<Cover>>();
            _validator = new ClaimValidator(_mockCoverRepository.Object);
        }

        [Fact]
        public async Task Validate_ValidClaim_PassesValidation()
        {
            // Arrange
            var cover = new Cover
            {
                Id = "cover1",
                StartDate = DateTime.Today.AddDays(-10),
                EndDate = DateTime.Today.AddDays(10)
            };
            _mockCoverRepository.Setup(r => r.GetByIdAsync("cover1")).ReturnsAsync(cover);

            var claimDto = new CreateClaimDto
            {
                Name = "Valid Claim",
                CoverId = "cover1",
                DamageCost = 50000m,
                Created = DateTime.Today
            };

            // Act
            var result = await _validator.TestValidateAsync(claimDto);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public async Task Validate_EmptyName_FailsValidation()
        {
            // Arrange
            var claimDto = new CreateClaimDto
            {
                Name = "",
                CoverId = "cover1",
                DamageCost = 50000m,
                Created = DateTime.Today
            };

            // Act
            var result = await _validator.TestValidateAsync(claimDto);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.Name);
        }

        [Fact]
        public async Task Validate_EmptyCoverId_FailsValidation()
        {
            // Arrange
            var claimDto = new CreateClaimDto
            {
                Name = "Test Claim",
                CoverId = "",
                DamageCost = 50000m,
                Created = DateTime.Today
            };

            // Act
            var result = await _validator.TestValidateAsync(claimDto);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.CoverId);
        }

        [Fact]
        public async Task Validate_DamageCostExceeds100000_FailsValidation()
        {
            // Arrange
            var claimDto = new CreateClaimDto
            {
                Name = "Test Claim",
                CoverId = "cover1",
                DamageCost = 150000m,
                Created = DateTime.Today
            };

            // Act
            var result = await _validator.TestValidateAsync(claimDto);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.DamageCost)
                .WithErrorMessage("Damage cost cannot exceed 100000");
        }

        [Fact]
        public async Task Validate_DamageCostZero_FailsValidation()
        {
            // Arrange
            var claimDto = new CreateClaimDto
            {
                Name = "Test Claim",
                CoverId = "cover1",
                DamageCost = 0m,
                Created = DateTime.Today
            };

            // Act
            var result = await _validator.TestValidateAsync(claimDto);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.DamageCost)
                .WithErrorMessage("Damage cost must be greater than 0");
        }

        [Fact]
        public async Task Validate_DamageCostNegative_FailsValidation()
        {
            // Arrange
            var claimDto = new CreateClaimDto
            {
                Name = "Test Claim",
                CoverId = "cover1",
                DamageCost = -1000m,
                Created = DateTime.Today
            };

            // Act
            var result = await _validator.TestValidateAsync(claimDto);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.DamageCost);
        }

        [Fact]
        public async Task Validate_CreatedDateBeforeCoverStartDate_FailsValidation()
        {
            // Arrange
            var cover = new Cover
            {
                Id = "cover1",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(30)
            };
            _mockCoverRepository.Setup(r => r.GetByIdAsync("cover1")).ReturnsAsync(cover);

            var claimDto = new CreateClaimDto
            {
                Name = "Test Claim",
                CoverId = "cover1",
                DamageCost = 50000m,
                Created = DateTime.Today.AddDays(-1)
            };

            // Act
            var result = await _validator.TestValidateAsync(claimDto);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.Created)
                .WithErrorMessage("Claim created date must be within the cover period");
        }

        [Fact]
        public async Task Validate_CreatedDateAfterCoverEndDate_FailsValidation()
        {
            // Arrange
            var cover = new Cover
            {
                Id = "cover1",
                StartDate = DateTime.Today.AddDays(-30),
                EndDate = DateTime.Today.AddDays(-1)
            };
            _mockCoverRepository.Setup(r => r.GetByIdAsync("cover1")).ReturnsAsync(cover);

            var claimDto = new CreateClaimDto
            {
                Name = "Test Claim",
                CoverId = "cover1",
                DamageCost = 50000m,
                Created = DateTime.Today
            };

            // Act
            var result = await _validator.TestValidateAsync(claimDto);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.Created)
                .WithErrorMessage("Claim created date must be within the cover period");
        }
    }
}
