using DataAccess;
using Domain.Models;
using DTOs;
using Mappers;
using Services.Interfaces;

namespace Services.Implementations
{
    public class ClaimService : IClaimService
    {
        private readonly IRepository<Claim> _claimRepository;
        private readonly IAuditService _auditService;

        public ClaimService(
            IRepository<Claim> claimRepository,
            IAuditService auditService)

        {
            _claimRepository = claimRepository;
            _auditService = auditService;

        }

        public async Task<IEnumerable<ClaimDto>> GetAllClaimsAsync()
        {
            var claims = await _claimRepository.GetAllAsync();
            return claims.MapToDto();
        }
        public async Task<ClaimDto?> GetClaimByIdAsync(string id)
        {
            var claim = await _claimRepository.GetByIdAsync(id);
            return claim?.MapToDto();
        }

        public async Task<ClaimDto> CreateClaimAsync(CreateClaimDto claimDto)
        {
            if (claimDto == null)
                throw new ArgumentNullException(nameof(claimDto));

            var claim = claimDto.MapToEntity();
            claim.Id = Guid.NewGuid().ToString();

            await _claimRepository.AddAsync(claim);

            await _auditService.AuditClaimAsync(claim.Id, "POST");

            return claim.MapToDto();
        }

        public async Task DeleteClaimAsync(string id)
        {
            await _auditService.AuditClaimAsync(id, "DELETE");

            await _claimRepository.DeleteAsync(id);
        }

    }
}
