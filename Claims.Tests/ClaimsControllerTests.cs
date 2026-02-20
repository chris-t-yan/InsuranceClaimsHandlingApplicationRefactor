using DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Claims.Tests
{
    public class ClaimsControllerTests
    {
        [Fact]
        public async Task Get_Claims_ReturnsSuccessAndCorrectContentType()
        {
            // Arrange
            var application = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(_ =>
                {});

            var client = application.CreateClient();

            // Act
            var response = await client.GetAsync("/Claims");

            // Assert
            response.EnsureSuccessStatusCode();
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/json; charset=utf-8", response.Content.Headers.ContentType?.ToString());
            
            var claims = await response.Content.ReadFromJsonAsync<List<ClaimDto>>();
            Assert.NotNull(claims);

            Assert.IsAssignableFrom<IEnumerable<ClaimDto>>(claims);
        }
    }
}
