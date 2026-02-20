using DataAccess;
using Domain.Models;
using DTOs;
using FluentValidation;

namespace RequestValidators
{
    public class ClaimValidator : AbstractValidator<CreateClaimDto>
    {
        private const int MaxDamageCost = 100000;

        public ClaimValidator(IRepository<Cover> coverRepository)
        {
            RuleFor(claim => claim.Name)
                .NotEmpty()
                .WithMessage("Claim name is required")
                .MaximumLength(100)
                .WithMessage("Claim name cannot exceed 100 characters");

            RuleFor(claim => claim.CoverId)
                .NotEmpty()
                .WithMessage("Cover ID is required");

            RuleFor(claim => claim.DamageCost)
                .GreaterThan(0)
                .WithMessage("Damage cost must be greater than 0")
                .LessThanOrEqualTo(MaxDamageCost)
                .WithMessage($"Damage cost cannot exceed {MaxDamageCost}");

            RuleFor(claim => claim.Created)
                .NotEmpty()
                .WithMessage("Created date is required")
                .MustAsync(async (claim, created, cancellation) =>
                {
                    var cover = await coverRepository.GetByIdAsync(claim.CoverId);
                    if (cover == null)
                        return false;

                    return created.Date >= cover.StartDate.Date && created.Date <= cover.EndDate.Date;
                })
                .WithMessage("Claim created date must be within the cover period");
        }
    }
}
