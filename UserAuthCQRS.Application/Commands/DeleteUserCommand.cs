using MediatR;
using UserAuthCQRS.Application.Interfaces;
namespace UserAuthCQRS.Application.Commands
{
    public class DeleteUserCommand : IRequest<string>
    {
        public int Id { get; set; }
    }
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, string>
    {
        private readonly IUserRepository _userRepository;
        public DeleteUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<string> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByIdAsync(request.Id);
            if (user == null)
            {
                return "User not found";
            }
            await _userRepository.DeleteUserAsync(user);
            return "User deleted successfully";
        }
    }
}