using System;
using System.Collections.Generic;
using System.Text;
using global::UserAuthCQRS.Application.Interfaces;
using global::UserAuthCQRS.Domain;
using Microsoft.EntityFrameworkCore;


namespace UserAuthCQRS.Infrastructure
{
   
        public class UserRepository: IUserRepository
        {
            private readonly AppDbContext _context;
            public UserRepository(AppDbContext context)
            {
                _context = context;
            }
            public async Task<bool> EmailExistsAsync(string email)
            {
                return await _context.Users.AnyAsync(u => u.Email == email);
            }
            public async Task AddUserAsync(User user)
            {
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
            }
            public async Task<User> GetUserByEmailAsync(string email)
            {
                return await _context.Users.FirstOrDefaultAsync (u => u.Email == email);
            }
        }
    }

