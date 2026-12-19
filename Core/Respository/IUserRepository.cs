using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Respository
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

    }
}
