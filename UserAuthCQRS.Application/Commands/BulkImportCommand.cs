using MediatR;
using OfficeOpenXml;
using UserAuthCQRS.Application.Interfaces;
using UserAuthCQRS.Domain;
namespace UserAuthCQRS.Application.Commands
{
    public class BulkImportCommand : IRequest<object>
    {
        public byte[] FileContent { get; set; }
    }
    public class BulkImportCommandHandler : IRequestHandler<BulkImportCommand, object>
    {
        private readonly IUserRepository _userRepository;
        public BulkImportCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<object> Handle(BulkImportCommand request, CancellationToken cancellationToken)
        {
            ExcelPackage.License.SetNonCommercialPersonal("David");
            int imported = 0;
            int duplicates = 0;
            var errors = new List<string>();
            using var stream = new MemoryStream(request.FileContent);
            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets[0];
            int rowCount = worksheet.Dimension.Rows;
            for (int row = 2; row <= rowCount; row++)
            {
                var firstName = worksheet.Cells[row, 1].Value?.ToString();
                var lastName = worksheet.Cells[row, 2].Value?.ToString();
                var email = worksheet.Cells[row, 3].Value?.ToString();
                var password = worksheet.Cells[row, 4].Value?.ToString();
                var role = worksheet.Cells[row, 5].Value?.ToString() ?? "User";
                if (string.IsNullOrEmpty(email))
                    continue;
                bool emailExists = await _userRepository.EmailExistsAsync(email);
                if (emailExists)
                {
                    duplicates++;
                    errors.Add($"Duplicate email: {email}");
                    continue;
                }
                var user = new User
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    Password = BCrypt.Net.BCrypt.HashPassword(password),
                    Role = role,
                    IsActive = true
                };
                await _userRepository.AddUserAsync(user);
                imported++;
            }
            return new
            {
                Message = "Bulk import completed",
                ImportedCount = imported,
                DuplicatesCount = duplicates,
                Errors = errors
            };
        }
    }
}