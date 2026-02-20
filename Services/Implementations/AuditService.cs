using DataAccess;
using Services.Interfaces;

namespace Services.Implementations
{
    public class AuditService : IAuditService
    {
        private readonly IAuditRepository _auditRepository;

        public AuditService(
            IAuditRepository auditRepository)
        {
            _auditRepository = auditRepository;
        }

        public Task AuditClaimAsync(string claimId, string httpRequestType)
        {
            return _auditRepository.AuditClaim(claimId, httpRequestType);
        }

        public Task AuditCoverAsync(string coverId, string httpRequestType)
        {
            return _auditRepository.AuditCover(coverId, httpRequestType);
        }
    }
}
