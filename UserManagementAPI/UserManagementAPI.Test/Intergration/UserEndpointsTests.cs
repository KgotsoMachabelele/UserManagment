using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using UserManagmentAPI.Application.DTOs.Users;
using Xunit;

namespace UserManagementAPI.Test.Integration
{
    public class UsersEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public UsersEndpointsTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAll_ReturnsOkAndListOfUsers()
        {
            // Act
            var response = await _client.GetAsync("/api/Users");

            // Assert
            response.EnsureSuccessStatusCode();
            var users = await response.Content.ReadFromJsonAsync<IEnumerable<UserReadDto>>();
            Assert.NotNull(users);
        }

        [Fact]
        public async Task Get_WithValidId_ReturnsOkAndUser()
        {
            // Arrange
            var newUser = new UserCreateDto
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@test.com",
                GroupIds = null
            };
            var createdResponse = await _client.PostAsJsonAsync("/api/Users", newUser);
            var createdUser = await createdResponse.Content.ReadFromJsonAsync<UserReadDto>();

            // Act
            var response = await _client.GetAsync($"/api/Users/{createdUser.Id}");

            // Assert
            response.EnsureSuccessStatusCode();
            var user = await response.Content.ReadFromJsonAsync<UserReadDto>();
            Assert.Equal("John", user.FirstName);
        }

        [Fact]
        public async Task Create_ReturnsCreatedUser()
        {
            // Arrange
            var newUser = new UserCreateDto
            {
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@test.com",
                GroupIds = null
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/Users", newUser);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var createdUser = await response.Content.ReadFromJsonAsync<UserReadDto>();
            Assert.Equal("Jane", createdUser.FirstName);
        }

        [Fact]
        public async Task Update_WithValidId_ReturnsUpdatedUser()
        {
            // Arrange
            var newUser = new UserCreateDto
            {
                FirstName = "Alice",
                LastName = "Brown",
                Email = "alice.brown@test.com",
                GroupIds = null
            };
            var createdResponse = await _client.PostAsJsonAsync("/api/Users", newUser);
            var createdUser = await createdResponse.Content.ReadFromJsonAsync<UserReadDto>();

            var updateDto = new UserUpdateDto
            {
                FirstName = "AliceUpdated",
                LastName = "BrownUpdated",
                Email = "alice.updated@test.com",
                GroupIds = null
            };

            // Act
            var response = await _client.PutAsJsonAsync($"/api/Users/{createdUser.Id}", updateDto);

            // Assert
            response.EnsureSuccessStatusCode();
            var updatedUser = await response.Content.ReadFromJsonAsync<UserReadDto>();
            Assert.Equal("AliceUpdated", updatedUser.FirstName);
        }

        [Fact]
        public async Task Delete_WithValidId_ReturnsNoContent()
        {
            // Arrange
            var newUser = new UserCreateDto
            {
                FirstName = "Bob",
                LastName = "White",
                Email = "bob.white@test.com",
                GroupIds = null
            };
            var createdResponse = await _client.PostAsJsonAsync("/api/Users", newUser);
            var createdUser = await createdResponse.Content.ReadFromJsonAsync<UserReadDto>();

            // Act
            var response = await _client.DeleteAsync($"/api/Users/{createdUser.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}
