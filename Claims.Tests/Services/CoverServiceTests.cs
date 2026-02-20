using DataAccess;
using Domain.Enums;
using Domain.Models;
using DTOs;
using Moq;
using Services.Implementations;
using Services.Interfaces;
using Xunit;

namespace Claims.Tests.Services
{
    public class CoverServiceTests
    {
        private readonly Mock<IRepository<Cover>> _mockCoverRepository;
        private readonly Mock<IAuditService> _mockAuditService;
        private readonly Mock<IPremiumService> _mockPremiumService;
        private readonly ICoverService _coverService;

        public CoverServiceTests()
        {
            _mockCoverRepository = new Mock<IRepository<Cover>>();
            _mockAuditService = new Mock<IAuditService>();
            _mockPremiumService = new Mock<IPremiumService>();
            _coverService = new CoverService(_mockCoverRepository.Object, _mockPremiumService.Object, _mockAuditService.Object);
        }

        [Fact]
        public async Task GetAllCoversAsync_ReturnsAllCovers()
        {
            // Arrange
            var covers = new List<Cover>
            {
                new Cover { Id = "1", Type = CoverType.Yacht },
                new Cover { Id = "2", Type = CoverType.Tanker }
            };
            _mockCoverRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(covers);

            // Act
            var result = await _coverService.GetAllCoversAsync();

            // Assert
            var resultList = result.ToList();
            Assert.Equal(2, resultList.Count);
            Assert.Equal("1", resultList[0].Id);
            Assert.Equal("2", resultList[1].Id);
            _mockCoverRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetCoverByIdAsync_ReturnsCover()
        {
            // Arrange
            var cover = new Cover { Id = "1", Type = CoverType.Yacht };
            _mockCoverRepository.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(cover);

            // Act
            var result = await _coverService.GetCoverByIdAsync("1");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("1", result.Id);
            Assert.Equal(CoverType.Yacht, result.Type);
            _mockCoverRepository.Verify(r => r.GetByIdAsync("1"), Times.Once);
        }

        [Fact]
        public async Task CreateCoverAsync_GeneratesId_CalculatesPremium_AndCallsRepository()
        {
            // Arrange
            var coverDto = new CreateCoverDto
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(30),
                Type = CoverType.Yacht
            };
            var expectedPremium = 41250m;
            _mockPremiumService.Setup(p => p.ComputePremium(coverDto.StartDate, coverDto.EndDate, coverDto.Type))
                .Returns(expectedPremium);

            // Act
            var result = await _coverService.CreateCoverAsync(coverDto);

            // Assert
            Assert.NotNull(result.Id);
            Assert.NotEmpty(result.Id);
            Assert.Equal(expectedPremium, result.Premium);
            _mockCoverRepository.Verify(r => r.AddAsync(It.Is<Cover>(c => c.Id != null && c.Premium == expectedPremium)), Times.Once);
            _mockAuditService.Verify(a => a.AuditCoverAsync(It.IsAny<string>(), "POST"), Times.Once);
        }

        [Fact]
        public async Task CreateCoverAsync_ThrowsException_WhenCoverIsNull()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _coverService.CreateCoverAsync(null));
        }

        [Fact]
        public async Task DeleteCoverAsync_CallsRepositoryAndAudit()
        {
            // Arrange
            var coverId = "cover1";

            // Act
            await _coverService.DeleteCoverAsync(coverId);

            // Assert
            _mockCoverRepository.Verify(r => r.DeleteAsync(coverId), Times.Once);
            _mockAuditService.Verify(a => a.AuditCoverAsync(coverId, "DELETE"), Times.Once);
        }

        [Fact]
        public void ComputePremium_CallsPremiumService()
        {
            // Arrange
            var startDate = DateTime.Today;
            var endDate = DateTime.Today.AddDays(30);
            var coverType = CoverType.Yacht;
            var expectedPremium = 41250m;
            _mockPremiumService.Setup(p => p.ComputePremium(startDate, endDate, coverType))
                .Returns(expectedPremium);

            // Act
            var result = _coverService.ComputePremium(startDate, endDate, coverType);

            // Assert
            Assert.Equal(expectedPremium, result);
            _mockPremiumService.Verify(p => p.ComputePremium(startDate, endDate, coverType), Times.Once);
        }
    }
}
