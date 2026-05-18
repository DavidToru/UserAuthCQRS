using MediatR;
using UserAuthCQRS.Application.Interfaces;
namespace UserAuthCQRS.Application.Commands
{
    public class ActivateUserCommand : IRequest<string>
    {
        public int Id { get; set; }
    }
    public class ActivateUserCommandHandler : IRequestHandler<ActivateUserCommand, string>
    {
        private readonly IUserRepository _userRepository;
        public ActivateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<string> Handle(ActivateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByIdAsync(request.Id);
            if (user == null)
            {
                return "User not found";
            }
            user.IsActive = true;
            await _userRepository.UpdateUserAsync(user);
            return "User activated successfully";
        }
    }
}