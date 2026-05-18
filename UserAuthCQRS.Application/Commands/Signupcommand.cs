using MediatR;
using UserAuthCQRS.Application.Interfaces;
using UserAuthCQRS.Domain;
namespace UserAuthCQRS.Application.Commands
{
    public class Signupcommand : IRequest<string>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } = "User";
    }
    public class SignupCommandHandler : IRequestHandler<Signupcommand, string>
    {
        private readonly IUserRepository _userRepository;
        public SignupCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<string> Handle(Signupcommand request, CancellationToken cancellationToken)
        {
            bool emailExists = await _userRepository.EmailExistsAsync(request.Email);
            if (emailExists)
            {
                return "Email already exists";
            }
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Password = hashedPassword,
                Role = request.Role
            };
            await _userRepository.AddUserAsync(user);
            return "Signup successful";
        }
    }
}
