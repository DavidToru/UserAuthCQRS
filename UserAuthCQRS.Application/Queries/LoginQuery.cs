using MediatR;
using UserAuthCQRS.Application.Helpers;
using UserAuthCQRS.Application.Interfaces;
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
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        public LoginQueryHandler(IUserRepository userRepository, JwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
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
            var token = _jwtTokenGenerator.GenerateToken(user);
            return new
            {
                user.FirstName,
                user.LastName,
                user.Email,
                user.Role,
                Token = token
            };
        }
    }
}