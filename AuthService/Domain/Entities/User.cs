using System;
using AuthService.Domain.Enum;

namespace AuthService.Domain.Entities
{
    public class User
    {
        public Guid Id { get;  set; }= Guid.NewGuid();
        public string Username { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public string PasswordSalt { get; private set; } = string.Empty;
        public Guid RoleId { get; private set; }
        public Role Role { get; private set; }

        protected User() { }

        public User( Guid Id,string username, string email, string passwordHash, string passwordSalt, Role role)
        {
            this.Id = Id;
            SetUsername(username);
            SetEmail(email);
            PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
            PasswordSalt = passwordSalt ?? throw new ArgumentNullException(nameof(passwordSalt));
            Role = role;
        }

        public void SetUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username cannot be empty.");
            }
            Username = username;
        }

        public void SetEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                throw new ArgumentException("Invalid email address.");
            }
            Email = email;
        }

        public void SetPasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new ArgumentException("Password hash cannot be empty.");
            }
            PasswordHash = passwordHash;
        }
    }
}
