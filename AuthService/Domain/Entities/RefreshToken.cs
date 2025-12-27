using System;
namespace AuthService.Domain.Entities
{ 
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public string Token { get; protected set; } = "";
        public DateTime ExpiresAt { get; protected set; }
        public Guid UserId { get;  set; }
        public User User { get; protected set; }
        private  RefreshToken() { }
        public RefreshToken(Guid id, string token, DateTime expiresAt, Guid userId, User user)
        {
            Id = id;
            Token = setToken(token);
            ExpiresAt = expiresAt;
            UserId = userId;
            User = user;
        }
        public string setToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentException("Token cannot be empty.");
            }
            return token;
        }
    }
}
