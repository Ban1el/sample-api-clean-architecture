using System;
using System.Collections.Generic;
using System.Text;

namespace SampleApi.Domain.Entities.Identity
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string TokenHash { get; set; } = string.Empty;
        public string JwtId { get; set; } = string.Empty;
        public DateTimeOffset ExpiresAt { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? RevokedAt { get; set; }
        public string? ReplacedByTokenHash { get; set; }

        public bool IsExpired(DateTimeOffset now) => now >= ExpiresAt;
        public bool IsRevoked => RevokedAt.HasValue;
        public bool IsActive(DateTimeOffset now) => !IsRevoked && !IsExpired(now);
    }
}
