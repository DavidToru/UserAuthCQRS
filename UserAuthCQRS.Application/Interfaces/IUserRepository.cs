using System;
using System.Collections.Generic;
using System.Text;
using UserAuthCQRS.Domain;

namespace UserAuthCQRS.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> EmailExistsAsync(string email);
        Task AddUserAsync(User user);
        Task<User> GetUserByEmailAsync(string email);
    }
}
