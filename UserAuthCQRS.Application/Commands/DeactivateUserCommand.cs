using MediatR;
using UserAuthCQRS.Application.Interfaces;
namespace UserAuthCQRS.Application.Commands
{
    public class DeactivateUserCommand : IRequest<string>
    {
        public int Id { get; set; }
    }
    public class DeactivateUserCommandHandler : IRequestHandler<DeactivateUserCommand, string>
    {
        private readonly IUserRepository _userRepository;
        public DeactivateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<string> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByIdAsync(request.Id);
            if (user == null)
            {
                return "User not found";
            }
            user.IsActive = false;
            await _userRepository.UpdateUserAsync(user);
            return "User deactivated successfully";
        }
    }
}