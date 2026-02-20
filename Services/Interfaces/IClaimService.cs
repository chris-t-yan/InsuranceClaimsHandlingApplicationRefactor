using DTOs;

namespace Services.Interfaces
{
    public interface IClaimService
    {
        Task<IEnumerable<ClaimDto>> GetAllClaimsAsync();

        Task<ClaimDto?> GetClaimByIdAsync(string id);

        Task<ClaimDto> CreateClaimAsync(CreateClaimDto claim);

        Task DeleteClaimAsync(string id);


    }
}
