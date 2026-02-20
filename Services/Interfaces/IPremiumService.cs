using Domain.Enums;

namespace Services.Interfaces
{
    public interface IPremiumService
    {
        decimal ComputePremium(DateTime startDate, DateTime endDate, CoverType coverType);

    }
}
