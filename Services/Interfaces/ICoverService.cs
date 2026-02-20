using Domain.Enums;
using DTOs;

namespace Services.Interfaces
{
    public interface ICoverService
    {
        Task<IEnumerable<CoverDto>> GetAllCoversAsync();

        Task<CoverDto?> GetCoverByIdAsync(string id);

        Task<CoverDto> CreateCoverAsync(CreateCoverDto cover);

        Task DeleteCoverAsync(string id);

        decimal ComputePremium(DateTime startDate, DateTime endDate, CoverType coverType);

    }
}
