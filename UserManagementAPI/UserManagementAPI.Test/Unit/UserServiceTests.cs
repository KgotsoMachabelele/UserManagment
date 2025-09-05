using AutoMapper;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UserManagmentAPI.Application.DTOs.Users;
using UserManagmentAPI.Application.Services;
using UserManagmentAPI.Domain.Entities;
using UserManagmentAPI.Domain.Interface;
using Xunit;

namespace UserManagmentAPI.Test.Unit
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _mapperMock = new Mock<IMapper>();
            _userService = new UserService(_userRepositoryMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task GetAsync_ReturnsUserReadDto_WhenUserExists()
        {
            // Arrange
            var userId = 1;
            var user = new User { Id = userId, FirstName = "John", LastName = "Doe" };
            var userReadDto = new UserReadDto { Id = userId, FirstName = "John", LastName = "Doe" };

            _userRepositoryMock.Setup(repo => repo.GetUserWithGroupsAsync(userId))
                               .ReturnsAsync(user);
            _mapperMock.Setup(m => m.Map<UserReadDto>(user))
                       .Returns(userReadDto);

            // Act
            var result = await _userService.GetAsync(userId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userId, result.Id);
        }

        [Fact]
        public async Task GetAsync_ReturnsNull_WhenUserDoesNotExist()
        {
            // Arrange
            var userId = 1;
            _userRepositoryMock.Setup(repo => repo.GetUserWithGroupsAsync(userId))
                               .ReturnsAsync((User)null);

            // Act
            var result = await _userService.GetAsync(userId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsMappedUsers()
        {
            // Arrange
            var users = new List<User>
            {
                new User { Id = 1, FirstName = "John", LastName = "Doe" },
                new User { Id = 2, FirstName = "Jane", LastName = "Smith" }
            };
            var usersDto = new List<UserReadDto>
            {
                new UserReadDto { Id = 1, FirstName = "John", LastName = "Doe" },
                new UserReadDto { Id = 2, FirstName = "Jane", LastName = "Smith" }
            };

            _userRepositoryMock.Setup(repo => repo.GetAllUsersWithGroupsAsync())
                               .ReturnsAsync(users);
            _mapperMock.Setup(m => m.Map<IEnumerable<UserReadDto>>(users))
                       .Returns(usersDto);

            // Act
            var result = await _userService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task UpdateAsync_ReturnsUpdatedUser_WhenUserExists()
        {
            // Arrange
            var userId = 1;
            var user = new User
            {
                Id = userId,
                FirstName = "John",
                LastName = "Doe",
                UserGroups = new List<UserGroup>()
            };

            var updateDto = new UserUpdateDto
            {
                FirstName = "Updated",
                LastName = "User",
                GroupIds = new List<int> { 1, 2 }
            };

            var userReadDto = new UserReadDto
            {
                Id = userId,
                FirstName = "Updated",
                LastName = "User"
            };

            _userRepositoryMock.Setup(repo => repo.GetUserWithGroupsAsync(userId))
                               .ReturnsAsync(user);

            _mapperMock.Setup(m => m.Map(updateDto, user))
                       .Callback<UserUpdateDto, User>((dto, entity) =>
                       {
                           entity.FirstName = dto.FirstName;
                           entity.LastName = dto.LastName;
                       });

            _mapperMock.Setup(m => m.Map<UserReadDto>(user))
                       .Returns(userReadDto);

            _userRepositoryMock.Setup(repo => repo.SaveAsync())
                               .Returns(Task.CompletedTask);

            // Act
            var result = await _userService.UpdateAsync(userId, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated", result.FirstName);
            Assert.Equal(2, user.UserGroups.Count);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsNull_WhenUserDoesNotExist()
        {
            // Arrange
            var userId = 1;
            var updateDto = new UserUpdateDto { FirstName = "Test" };

            _userRepositoryMock.Setup(repo => repo.GetUserWithGroupsAsync(userId))
                               .ReturnsAsync((User)null);

            // Act
            var result = await _userService.UpdateAsync(userId, updateDto);

            // Assert
            Assert.Null(result);
        }
    }
}
