using AuthService.Domain.Entities;
using AuthService.Domain.Enum;
using AuthService.DTOs;
using AuthService.Helpers;
using AuthService.Repositories;
using AuthService.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MockQueryable.Moq;
using Moq;
using Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ClinicManagement.Tests
{
    public class AuthServiceTests
    {
        private readonly Mock<IAuthRepository> _repoMock;
        private readonly Mock<IConfiguration> _configMock;
        private readonly Mock<JwtTokenGenerator> _jwtMock;
        private readonly Mock<RabbitMqPublisher> _producerMock;
        private readonly AuthService.Services.AuthService _sut;

        public AuthServiceTests()
        {
            _repoMock = new Mock<IAuthRepository>();
            _configMock = new Mock<IConfiguration>();
            
            // Setup JwtTokenGenerator mock
            _jwtMock = new Mock<JwtTokenGenerator>(_configMock.Object);

            // Setup RabbitMqPublisher mock
            var loggerMock = new Mock<ILogger<RabbitMqPublisher>>();
            _producerMock = new Mock<RabbitMqPublisher>(loggerMock.Object);

            // Setup RabbitMqPublisher to do nothing on BindQueueAsync (called in constructor)
            _producerMock.Setup(x => x.BindQueueAsync(It.IsAny<string>(), It.IsAny<string>()))
                         .Returns(Task.CompletedTask);
            _producerMock.Setup(x => x.PublishAsync(It.IsAny<object>(), It.IsAny<string>()))
                         .Returns(Task.CompletedTask);

            // Default JWT mock setup
            _jwtMock.Setup(x => x.GenerateAccessToken(It.IsAny<User>()))
                    .Returns("mock_access_token");
            _jwtMock.Setup(x => x.GenerateRefreshToken())
                    .Returns("mock_refresh_token");

            _sut = new AuthService.Services.AuthService(_repoMock.Object, _jwtMock.Object, _producerMock.Object);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnToken_WhenCredentialsAreValid()
        {
            // Arrange
            var email = "test@example.com";
            var password = "password123";
            var dto = new LoginDto { Username = email, Password = password };

            AuthService.Helpers.PasswordHelper.CreatePasswordHash(password, out string hash, out string salt);
            var user = new User(Guid.NewGuid(), "testuser", email, hash, salt, Role.Doctor);

            // Mock async queryable
            var users = new List<User> { user }.AsQueryable().BuildMock();
            _repoMock.Setup(x => x.GetUserByEmail(email)).Returns(users);

            // Act
            var result = await _sut.LoginAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("mock_access_token", result.AccessToken);
            Assert.Equal(email, result.Email);
            _producerMock.Verify(x => x.PublishAsync(It.IsAny<UserLoggedInEvent>(), "user.logged.in"), Times.Once);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnNull_WhenUserNotFound()
        {
            // Arrange
            var dto = new LoginDto { Username = "nonexistent@example.com", Password = "password" };
            var users = new List<User>().AsQueryable().BuildMock();
            _repoMock.Setup(x => x.GetUserByEmail(dto.Username)).Returns(users);

            // Act
            var result = await _sut.LoginAsync(dto);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnNull_WhenPasswordIsInvalid()
        {
            // Arrange
            var email = "test@example.com";
            var password = "password123";
            var dto = new LoginDto { Username = email, Password = "wrongpassword" };

            AuthService.Helpers.PasswordHelper.CreatePasswordHash(password, out string hash, out string salt);
            var user = new User(Guid.NewGuid(), "testuser", email, hash, salt, Role.Doctor);

            var users = new List<User> { user }.AsQueryable().BuildMock();
            _repoMock.Setup(x => x.GetUserByEmail(email)).Returns(users);

            // Act
            var result = await _sut.LoginAsync(dto);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task RegisterAsync_ShouldReturnTrue_WhenUserDoesNotExist()
        {
            // Arrange
            var dto = new RegisterDto { Email = "new@example.com", Username = "newuser", Password = "password" };
            var users = new List<User>().AsQueryable().BuildMock();
            
            _repoMock.Setup(x => x.GetUserByEmail(dto.Email)).Returns(users);
            _repoMock.Setup(x => x.CreateUserAsync(It.IsAny<User>())).ReturnsAsync(true);

            // Act
            var result = await _sut.RegisterAsync(dto);

            // Assert
            Assert.True(result);
            _repoMock.Verify(x => x.CreateUserAsync(It.IsAny<User>()), Times.Once);
            _producerMock.Verify(x => x.PublishAsync(It.IsAny<UserRegisteredEvent>(), "user.registered"), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_ShouldReturnFalse_WhenUserAlreadyExists()
        {
            // Arrange
            var dto = new RegisterDto { Email = "existing@example.com", Username = "existing", Password = "password" };
            var user = new User(Guid.NewGuid(), "existing", "existing@example.com", "hash", "salt", Role.Patient);
            
            var users = new List<User> { user }.AsQueryable().BuildMock();
            _repoMock.Setup(x => x.GetUserByEmail(dto.Email)).Returns(users);

            // Act
            var result = await _sut.RegisterAsync(dto);

            // Assert
            Assert.False(result);
            _repoMock.Verify(x => x.CreateUserAsync(It.IsAny<User>()), Times.Never);
            _producerMock.Verify(x => x.PublishAsync(It.IsAny<UserRegisteredEvent>(), It.IsAny<string>()), Times.Never);
        }
    }
}
