using DataAccess;
using Domain.Enums;
using Domain.Models;
using DTOs;
using Mappers;
using Services.Interfaces;

namespace Services.Implementations
{
    public class CoverService : ICoverService
    {
        private readonly IRepository<Cover> _coverRepository;
        private readonly IPremiumService _premiumService;
        private readonly IAuditService _auditService;

        public CoverService(
            IRepository<Cover> coverRepository,
            IPremiumService premiumService,
            IAuditService auditService)

        {
            _coverRepository = coverRepository ;
            _premiumService = premiumService;
            _auditService = auditService;

        }

        public async Task<IEnumerable<CoverDto>> GetAllCoversAsync()
        {
            var covers = await _coverRepository.GetAllAsync();
            return covers.MapToDto();
        }

        public async Task<CoverDto?> GetCoverByIdAsync(string id)
        {
            var cover = await _coverRepository.GetByIdAsync(id);
            return cover?.MapToDto();
        }

        public async Task<CoverDto> CreateCoverAsync(CreateCoverDto coverDto)
        {
            if (coverDto == null)
                throw new ArgumentNullException(nameof(coverDto));

            var cover = coverDto.MapToEntity();
            cover.Id = Guid.NewGuid().ToString();
            cover.Premium = _premiumService.ComputePremium(cover.StartDate, cover.EndDate, cover.Type);

            await _coverRepository.AddAsync(cover);

            await _auditService.AuditCoverAsync(cover.Id, "POST");

            return cover.MapToDto();
        }

        public async Task DeleteCoverAsync(string id)
        {
            await _auditService.AuditCoverAsync(id, "DELETE");

            await _coverRepository.DeleteAsync(id);
        }

        public decimal ComputePremium(DateTime startDate, DateTime endDate, CoverType coverType)
        {
            return _premiumService.ComputePremium(startDate, endDate, coverType);
        }
    }
}
