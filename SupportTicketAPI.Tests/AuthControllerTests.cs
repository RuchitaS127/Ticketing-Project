using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;
using SupportTicketAPI;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace SupportTicketAPI.Tests
{
    public class AuthControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public AuthControllerTests(WebApplicationFactory<Program> factory)
        {
            // Arrange: create a test client that hits our API
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task RegisterUser_ShouldReturnSuccess()
        {
            // Arrange
            var newUser = new
            {
                Username = "testuser",
                Password = "Test@123",
                Role = "Customer"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/register", newUser);

            // Assert
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            Assert.Contains("registered", result.ToLower());
        }

        [Fact]
        public async Task LoginUser_ShouldReturnJwtToken()
        {
            // Arrange
            var login = new
            {
                Username = "testuser",
                Password = "Test@123"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/login", login);

            // Assert
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            Assert.Contains("token", result.ToLower());
        }
    }
}
