using SampleApi.Application.DTOs;
using SampleApi.Application.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace SampleApi.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<ServiceResult<AuthTokensDto>> LoginAsync(LoginRequestDto dto);
        Task<ServiceResult<AuthTokensDto>> RefreshAsync(RefreshTokenRequestDto dto);
        Task<ServiceResult<bool>> LogoutAsync(string refreshToken);
        Task<ServiceResult<ActionTokenIssuedDto>> IssueActionTokenAsync(int userId, IssueActionTokenRequestDto dto);
        Task<ServiceResult<bool>> ConsumeActionTokenAsync(int userId, ConsumeActionTokenRequestDto dto);
    }
}
