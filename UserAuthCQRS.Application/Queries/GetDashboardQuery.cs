using MediatR;
using UserAuthCQRS.Application.Interfaces;
namespace UserAuthCQRS.Application.Queries
{
    public class GetDashboardQuery : IRequest<object>
    {
    }
    public class GetDashboardQueryHandler : IRequestHandler<GetDashboardQuery, object>
    {
        private readonly IUserRepository _userRepository;
        public GetDashboardQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<object> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetAllUsersAsync();
            var now = DateTime.UtcNow;
            var totalUsers = users.Count;
            var activeUsers = users.Count(u => u.IsActive);
            var inactiveUsers = users.Count(u => !u.IsActive);
            // Scoped monthly — this month vs last month
            var thisMonthUsers = users.Count(u =>
                u.createdAT.Month == now.Month &&
                u.createdAT.Year == now.Year);
            var lastMonthUsers = users.Count(u =>
                u.createdAT.Month == now.AddMonths(-1).Month &&
                u.createdAT.Year == now.AddMonths(-1).Year);
            // Calculate percentage change — returns 0 instead of null
            double percentageChange = 0;
            if (lastMonthUsers > 0)
            {
                percentageChange = ((double)(thisMonthUsers - lastMonthUsers) / lastMonthUsers) * 100;
            }
            else if (thisMonthUsers > 0)
            {
                percentageChange = 100;
            }
            // it  Rounds it up to 2 decimal places
            percentageChange = Math.Round(percentageChange, 2);
            // Monthly trends
            var monthlyTrends = users
                .GroupBy(u => new { u.createdAT.Year, u.createdAT.Month })
                .OrderBy(g => g.Key.Year)
                .ThenBy(g => g.Key.Month)
                .Select(g => new
                {
                    Month = $"{System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(g.Key.Month)} {g.Key.Year}",
                    UsersAdded = g.Count(),
                    MonthlyPercentageChange = g.Key.Month == now.Month && g.Key.Year == now.Year
                        ? percentageChange
                        : Math.Round(0.00, 2)
                })
                .ToList();
            return new
            {
                TotalUsers = totalUsers,
                ActiveUsers = activeUsers,
                InactiveUsers = inactiveUsers,
                ThisMonthUsers = thisMonthUsers,
                LastMonthUsers = lastMonthUsers,
                PercentageChange = percentageChange,
                MonthlyTrends = monthlyTrends
            };
        }
    }
}