using System;
using System.Collections.Generic;
using System.Text;

namespace SampleApi.Application.DTOs
{
    public record LoginRequestDto(string Username, string Password);

    public record RefreshTokenRequestDto(string RefreshToken);

    public record AuthTokensDto(
        string AccessToken,
        DateTimeOffset AccessTokenExpiresAt,
        string RefreshToken,
        DateTimeOffset RefreshTokenExpiresAt
    );

    public record IssueActionTokenRequestDto(string Purpose, int ExpiresInMinutes = 10);

    public record ActionTokenIssuedDto(string ActionToken, string Purpose, DateTimeOffset ExpiresAt);

    public record ConsumeActionTokenRequestDto(string ActionToken, string Purpose);
    public sealed record ForgotPasswordRequestDto(string Username);
}
