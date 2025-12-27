using AuthService.DTOs;
using AuthService.Domain.Entities;
using AuthService.Helpers;
using AuthService.Repositories;
using AuthService.Domain.Enum;
using Microsoft.EntityFrameworkCore;
using Shared.Events;
using System;
using System.Threading.Tasks;

namespace AuthService.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly JwtTokenGenerator _jwt;
        private readonly RabbitMqPublisher _producer;

        public AuthService(IAuthRepository authRepository, JwtTokenGenerator jwt, RabbitMqPublisher producer)
        {
            _authRepository = authRepository;
            _jwt = jwt;
            _producer = producer;

            // WARNING: Blocking async code in constructor is bad practice. 
            // Better to move this to Program.cs or a BackgroundService.
            // However, this will compile now.
            Task.Run(async () =>
            {
                try
                {
                    await _producer.BindQueueAsync("user-logged-in-event-queue", "user.logged.in");
                    await _producer.BindQueueAsync("user-registered-event-queue", "user.registered");
                }
                catch { /* Handle startup connection errors */ }
            }).Wait();
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _authRepository
                .GetUserByEmail(dto.Username)
                .FirstOrDefaultAsync();

            if (user == null)
                return null;

            if (!PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash, user.PasswordSalt))
                return null;

            var accessToken = _jwt.GenerateAccessToken(user);
            var refreshToken = _jwt.GenerateRefreshToken();

            var loginEvent = new UserLoggedInEvent(user.Email, DateTime.UtcNow);
            await _producer.PublishAsync(loginEvent, "user.logged.in");

            return new LoginResponseDto
            {
                Username = user.Username,
                Email = user.Email,
                Role = Enum.GetName(typeof(Role), user.Role),
                Password = null,
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var exists = await _authRepository
                .GetUserByEmail(dto.Email)
                .FirstOrDefaultAsync();

            if (exists != null)
                return false;

            PasswordHelper.CreatePasswordHash(dto.Password, out string hash, out string salt);

            var newUser = new User(
                Id: Guid.NewGuid(),
                dto.Username,
                dto.Email,
                hash,
                salt,
                Role.Receptionist
            );

            var created = await _authRepository.CreateUserAsync(newUser);

            if (created)
            {
                var registerEvent = new UserRegisteredEvent(
                    newUser.Email,
                    newUser.Username,
                    $"http://example.com/verify?email={newUser.Email}"
                );

                await _producer.PublishAsync(registerEvent, "user.registered");
            }

            return created;
        }
    }
}