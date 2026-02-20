using Domain.Enums;
using Services.Implementations;
using Services.Interfaces;
using Xunit;

namespace Claims.Tests.Services
{
    public class PremiumServiceTests
    {
        private readonly IPremiumService _premiumService;

        public PremiumServiceTests()
        {
            _premiumService = new PremiumService();
        }

        [Theory]
        [InlineData(CoverType.Yacht, 1.1)]
        [InlineData(CoverType.PassengerShip, 1.2)]
        [InlineData(CoverType.Tanker, 1.5)]
        [InlineData(CoverType.ContainerShip, 1.3)]
        [InlineData(CoverType.BulkCarrier, 1.3)]
        public void ComputePremium_FirstPeriod_CalculatesCorrectly(CoverType coverType, decimal multiplier)
        {
            // Arrange
            var startDate = DateTime.Today;
            var endDate = startDate.AddDays(30);
            var expectedPremium = 1250m * multiplier * 30;

            // Act
            var actualPremium = _premiumService.ComputePremium(startDate, endDate, coverType);

            // Assert
            Assert.Equal(expectedPremium, actualPremium);
        }

        [Fact]
        public void ComputePremium_Yacht_60Days_CalculatesCorrectly()
        {
            // Arrange
            var startDate = DateTime.Today;
            var endDate = startDate.AddDays(60);
            var coverType = CoverType.Yacht;

            // Expected calculation:
            // First 30 days: 1250 * 1.1 * 30 = 41,250
            // Next 30 days (31-60): 1250 * 1.1 * 0.95 * 30 = 39,187.50
            // Total: 80,437.50
            var expectedPremium = (1250m * 1.1m * 30) + (1250m * 1.1m * 0.95m * 30);

            // Act
            var actualPremium = _premiumService.ComputePremium(startDate, endDate, coverType);

            // Assert
            Assert.Equal(expectedPremium, actualPremium);
        }

        [Fact]
        public void ComputePremium_PassengerShip_60Days_CalculatesCorrectly()
        {
            // Arrange
            var startDate = DateTime.Today;
            var endDate = startDate.AddDays(60);
            var coverType = CoverType.PassengerShip;

            // Expected calculation:
            // First 30 days: 1250 * 1.2 * 30 = 45,000
            // Next 30 days (31-60): 1250 * 1.2 * 0.98 * 30 = 44,100
            // Total: 89,100
            var expectedPremium = (1250m * 1.2m * 30) + (1250m * 1.2m * 0.98m * 30);

            // Act
            var actualPremium = _premiumService.ComputePremium(startDate, endDate, coverType);

            // Assert
            Assert.Equal(expectedPremium, actualPremium);
        }

        [Fact]
        public void ComputePremium_Yacht_200Days_CalculatesCorrectly()
        {
            // Arrange
            var startDate = DateTime.Today;
            var endDate = startDate.AddDays(200);
            var coverType = CoverType.Yacht;

            // Expected calculation:
            // First 30 days: 1250 * 1.1 * 30 = 41,250
            // Next 150 days (31-180): 1250 * 1.1 * 0.95 * 150 = 195,937.50
            // Next 20 days (181-200): 1250 * 1.1 * 0.92 * 20 = 25,300
            // Total: 262,487.50
            var expectedPremium = (1250m * 1.1m * 30) + (1250m * 1.1m * 0.95m * 150) + (1250m * 1.1m * 0.92m * 20);

            // Act
            var actualPremium = _premiumService.ComputePremium(startDate, endDate, coverType);

            // Assert
            Assert.Equal(expectedPremium, actualPremium);
        }

        [Fact]
        public void ComputePremium_Tanker_365Days_CalculatesCorrectly()
        {
            // Arrange
            var startDate = DateTime.Today;
            var endDate = startDate.AddDays(365);
            var coverType = CoverType.Tanker;

            // Expected calculation:
            // First 30 days: 1250 * 1.5 * 30 = 56,250
            // Next 150 days (31-180): 1250 * 1.5 * 0.98 * 150 = 275,625
            // Next 185 days (181-365): 1250 * 1.5 * 0.97 * 185 = 335,906.25
            // Total: 667,781.25
            var expectedPremium = (1250m * 1.5m * 30) + (1250m * 1.5m * 0.98m * 150) + (1250m * 1.5m * 0.97m * 185);

            // Act
            var actualPremium = _premiumService.ComputePremium(startDate, endDate, coverType);

            // Assert
            Assert.Equal(expectedPremium, actualPremium);
        }

        [Fact]
        public void ComputePremium_SingleDay_CalculatesCorrectly()
        {
            // Arrange
            var startDate = DateTime.Today;
            var endDate = startDate.AddDays(1);
            var coverType = CoverType.Yacht;
            var expectedPremium = 1250m * 1.1m;

            // Act
            var actualPremium = _premiumService.ComputePremium(startDate, endDate, coverType);

            // Assert
            Assert.Equal(expectedPremium, actualPremium);
        }

        [Fact]
        public void ComputePremium_ExactlyMaxDays_CalculatesCorrectly()
        {
            // Arrange
            var startDate = DateTime.Today;
            var endDate = startDate.AddDays(365);
            var coverType = CoverType.Yacht;

            // Expected calculation:
            // First 30 days: 1250 * 1.1 * 30 = 41,250
            // Next 150 days (31-180): 1250 * 1.1 * 0.95 * 150 = 195,937.50
            // Next 185 days (181-365): 1250 * 1.1 * 0.92 * 185 = 233,525
            // Total: 470,712.50
            var expectedPremium = (1250m * 1.1m * 30) + (1250m * 1.1m * 0.95m * 150) + (1250m * 1.1m * 0.92m * 185);

            // Act
            var actualPremium = _premiumService.ComputePremium(startDate, endDate, coverType);

            // Assert
            Assert.Equal(expectedPremium, actualPremium);
        }
    }
}
