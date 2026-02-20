using Domain.Models;
using DTOs;

namespace Mappers
{
    public static class MappingExtensions
    {
        public static ClaimDto MapToDto(this Claim claim)
        {
            if (claim == null) return null;

            return new ClaimDto
            {
                Id = claim.Id,
                CoverId = claim.CoverId,
                Created = claim.Created,
                Name = claim.Name,
                Type = claim.Type,
                DamageCost = claim.DamageCost
            };
        }

        public static Claim MapToEntity(this CreateClaimDto dto)
        {
            if (dto == null) return null;

            return new Claim
            {
                CoverId = dto.CoverId,
                Created = dto.Created,
                Name = dto.Name,
                Type = dto.Type,
                DamageCost = dto.DamageCost
            };
        }

        public static CoverDto MapToDto(this Cover cover)
        {
            if (cover == null) return null;

            return new CoverDto
            {
                Id = cover.Id,
                StartDate = cover.StartDate,
                EndDate = cover.EndDate,
                Type = cover.Type,
                Premium = cover.Premium
            };
        }

        public static Cover MapToEntity(this CreateCoverDto dto)
        {
            if (dto == null) return null;

            return new Cover
            {
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Type = dto.Type
            };
        }

        public static IEnumerable<ClaimDto> MapToDto(this IEnumerable<Claim> claims)
        {
            return claims?.Select(c => c.MapToDto()) ?? Enumerable.Empty<ClaimDto>();
        }

        public static IEnumerable<CoverDto> MapToDto(this IEnumerable<Cover> covers)
        {
            return covers?.Select(c => c.MapToDto()) ?? Enumerable.Empty<CoverDto>();
        }
    }
}
