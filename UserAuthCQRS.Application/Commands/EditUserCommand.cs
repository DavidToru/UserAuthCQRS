using MediatR;
using UserAuthCQRS.Application.Interfaces;
using UserAuthCQRS.Domain;
namespace UserAuthCQRS.Application.Commands
{
    public class EditUserCommand : IRequest<object>
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
    public class EditUserCommandHandler : IRequestHandler<EditUserCommand, object>
    {
        private readonly IUserRepository _userRepository;
        public EditUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<object> Handle(EditUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByIdAsync(request.Id);
            if (user == null)
            {
                return null;
            }
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            await _userRepository.UpdateUserAsync(user);
            return new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                user.Role,
                user.IsActive
            };
        }
    }
}