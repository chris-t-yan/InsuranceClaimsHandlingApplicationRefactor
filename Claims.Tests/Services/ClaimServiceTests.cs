using DataAccess;
using Domain.Models;
using DTOs;
using Moq;
using Services.Implementations;
using Services.Interfaces;
using Xunit;

namespace Claims.Tests.Services
{
    public class ClaimServiceTests
    {
        private readonly Mock<IRepository<Claim>> _mockClaimRepository;
        private readonly Mock<IAuditService> _mockAuditService;
        private readonly IClaimService _claimService;

        public ClaimServiceTests()
        {
            _mockClaimRepository = new Mock<IRepository<Claim>>();
            _mockAuditService = new Mock<IAuditService>();
            _claimService = new ClaimService(_mockClaimRepository.Object, _mockAuditService.Object);
        }

        [Fact]
        public async Task GetAllClaimsAsync_ReturnsAllClaims()
        {
            // Arrange
            var claims = new List<Claim>
            {
                new Claim { Id = "1", Name = "Claim 1" },
                new Claim { Id = "2", Name = "Claim 2" }
            };
            _mockClaimRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(claims);

            // Act
            var result = await _claimService.GetAllClaimsAsync();

            // Assert
            var resultList = result.ToList();
            Assert.Equal(2, resultList.Count);
            Assert.Equal("1", resultList[0].Id);
            Assert.Equal("2", resultList[1].Id);
            _mockClaimRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetClaimByIdAsync_ReturnsClaim()
        {
            // Arrange
            var claim = new Claim { Id = "1", Name = "Test Claim" };
            _mockClaimRepository.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(claim);

            // Act
            var result = await _claimService.GetClaimByIdAsync("1");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("1", result.Id);
            Assert.Equal("Test Claim", result.Name);
            _mockClaimRepository.Verify(r => r.GetByIdAsync("1"), Times.Once);
        }

        [Fact]
        public async Task CreateClaimAsync_GeneratesId_AndCallsRepository()
        {
            // Arrange
            var claimDto = new CreateClaimDto { Name = "New Claim", CoverId = "cover1", DamageCost = 1000 };

            // Act
            var result = await _claimService.CreateClaimAsync(claimDto);

            // Assert
            Assert.NotNull(result.Id);
            Assert.NotEmpty(result.Id);
            Assert.Equal("New Claim", result.Name);
            _mockClaimRepository.Verify(r => r.AddAsync(It.Is<Claim>(c => c.Id != null)), Times.Once);
            _mockAuditService.Verify(a => a.AuditClaimAsync(It.IsAny<string>(), "POST"), Times.Once);
        }

        [Fact]
        public async Task CreateClaimAsync_ThrowsException_WhenClaimIsNull()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _claimService.CreateClaimAsync(null));
        }

        [Fact]
        public async Task DeleteClaimAsync_CallsRepositoryAndAudit()
        {
            // Arrange
            var claimId = "claim1";

            // Act
            await _claimService.DeleteClaimAsync(claimId);

            // Assert
            _mockClaimRepository.Verify(r => r.DeleteAsync(claimId), Times.Once);
            _mockAuditService.Verify(a => a.AuditClaimAsync(claimId, "DELETE"), Times.Once);
        }
    }
}
