using System;
using System.Collections.Generic;
using System.Text;
using global::UserAuthCQRS.Application.Interfaces;
using MediatR;
using UserAuthCQRS.Domain;

namespace UserAuthCQRS.Application.Queries
{

    public class LoginQuery : IRequest<object>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class LoginQueryHandler : IRequestHandler<LoginQuery, object>
    {
        private readonly IUserRepository _userRepository;
        public LoginQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<object> Handle(LoginQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByEmailAsync(request.Email);
            if (user == null)
            {
                return "User not found";
            }
            bool passwordMatch = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
            if (!passwordMatch)
            {
                return "Wrong password";
            }
            return new
            {
                user.FirstName,
                user.LastName,
                user.Email
            };
        }
    }
}

