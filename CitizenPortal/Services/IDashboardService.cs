using CitizenPortal.Models.Common;
using CitizenPortal.Models.Statement;

namespace CitizenPortal.Services
{
    public interface IDashboardService
    {
        Task<List<LinkedAccounts>> GetLinkedAccountsAsync(string userId);
        Task<decimal> GetOutstandingBalanceAsync(string accountNumber);
        Task<List<LatestNews>> GetLatestNewsAsync();
        Task<DashboardViewModel> GetDashboardDataAsync(string userId);
    }
}
