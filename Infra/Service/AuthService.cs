using Core.DTOs;
using Core.Respository;
using Core.Security;
using System;
using System.Collections.Generic;
using System.Text;
using static Core.DTOs.Auth;

namespace Infra.Service
{
    public class AuthService(IUserRepository users,
        IPasswordHasher hasher,
        ITokenService tokens) : IAuthService
    {
        public async Task<Auth.LoginResponseDto> LoginAsync(Auth.LoginRequestDto dto)
        {
            var user = await users.GetByEmailAsync(dto.Email);
            if (user is null || !hasher.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("User does not exist or wrong password!");
            var (token, expiresAt) = tokens.CreateToken(user);
            return new LoginResponseDto(token, expiresAt);
        }
    }
}
