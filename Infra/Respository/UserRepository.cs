using Core.Entities;
using Core.Respository;
using Infra.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Respository
{
    public class UserRepository(AppDbContext db) : IUserRepository
    {
        public Task<User?> GetByEmailAsync(string email)
        {
            return db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
