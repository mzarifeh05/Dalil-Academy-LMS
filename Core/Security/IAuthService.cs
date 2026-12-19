using System;
using System.Collections.Generic;
using System.Text;
using static Core.DTOs.Auth;

namespace Core.Security
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
    }
}
