using DTOs;
using FluentValidation;

namespace RequestValidators
{
    public class CoverValidator : AbstractValidator<CreateCoverDto>
    {
        private const int MaxInsuranceDays = 365;

        public CoverValidator()
        {
            RuleFor(cover => cover.StartDate)
                .NotEmpty()
                .WithMessage("Start date is required")
                .GreaterThanOrEqualTo(DateTime.Today)
                .WithMessage("Start date cannot be in the past");

            RuleFor(cover => cover.EndDate)
                .NotEmpty()
                .WithMessage("End date is required")
                .GreaterThan(cover => cover.StartDate)
                .WithMessage("End date must be after start date");

            RuleFor(cover => cover)
                .Must(cover =>
                {
                    var insuranceDays = (cover.EndDate - cover.StartDate).TotalDays;
                    return insuranceDays <= MaxInsuranceDays;
                })
                .WithMessage($"Insurance period cannot exceed {MaxInsuranceDays} days (1 year)");
        }
    }
}