using CitizenPortal.Models.Common;
using CitizenPortal.Models.Statement;

namespace CitizenPortal.Services
{
    public class DashboardService : IDashboardService
    {
        public async Task<List<LinkedAccounts>> GetLinkedAccountsAsync(string userId)
        {
            // Move mock data generation logic here
            await Task.CompletedTask; // Simulate async operation
            
            return new List<LinkedAccounts>
            {
                new LinkedAccounts
                {
                    ID = Guid.NewGuid().ToString(),
                    UserID = userId,
                    Username = "user@example.com",
                    AccountID = "ACC001",
                    AccountNumber = "123456789",
                    PropertyID = "PROP001",
                    Name = "Main Residence",
                    OldAccountCode = "OLD001"
                },
                new LinkedAccounts
                {
                    ID = Guid.NewGuid().ToString(),
                    UserID = userId,
                    Username = "user@example.com",
                    AccountID = "ACC002",
                    AccountNumber = "987654321",
                    PropertyID = "PROP002",
                    Name = "Investment Property",
                    OldAccountCode = "OLD002"
                },
                new LinkedAccounts
                {
                    ID = Guid.NewGuid().ToString(),
                    UserID = userId,
                    Username = "user@example.com",
                    AccountID = "ACC003",
                    AccountNumber = "456789123",
                    PropertyID = "PROP003",
                    Name = "Vacation Home",
                    OldAccountCode = "OLD003"
                }
            };
        }

        public async Task<decimal> GetOutstandingBalanceAsync(string accountNumber)
        {
            await Task.CompletedTask; // Simulate async operation
            
            // Generate a realistic balance based on account number
            var random = new Random(accountNumber.GetHashCode());
            return (decimal)Math.Round(random.Next(500, 5000) + random.NextDouble(), 2);
        }

        public async Task<List<LatestNews>> GetLatestNewsAsync()
        {
            await Task.CompletedTask; // Simulate async operation
            
            return new List<LatestNews>
            {
                new LatestNews
                {
                    NewsID = 1,
                    Description = "Municipal Services Update",
                    Message = "We are pleased to announce improved municipal services across all districts. New water treatment facilities have been completed and will provide better water quality to residents.",
                    ImagePath = "https://via.placeholder.com/300x200/007AFF/FFFFFF?text=Services+Update",
                    IsLatest = true,
                    UploadDate = DateTime.Now.AddDays(-2).ToString("MMM dd, yyyy"),
                    UploadBy = "Admin"
                },
                new LatestNews
                {
                    NewsID = 2,
                    Description = "Payment System Enhancement",
                    Message = "Our online payment system has been upgraded with enhanced security features and improved user experience. You can now make payments more securely and efficiently.",
                    ImagePath = "https://via.placeholder.com/300x200/34C759/FFFFFF?text=Payment+System",
                    IsLatest = true,
                    UploadDate = DateTime.Now.AddDays(-1).ToString("MMM dd, yyyy"),
                    UploadBy = "Admin"
                },
                new LatestNews
                {
                    NewsID = 3,
                    Description = "Community Development Project",
                    Message = "Construction has begun on the new community center in the downtown area. This facility will provide recreational spaces, meeting rooms, and community services for all residents.",
                    ImagePath = "https://via.placeholder.com/300x200/FF9500/FFFFFF?text=Community+Project",
                    IsLatest = true,
                    UploadDate = DateTime.Now.ToString("MMM dd, yyyy"),
                    UploadBy = "Admin"
                }
            };
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync(string userId)
        {
            var model = new DashboardViewModel();
            
            // Get linked accounts
            var linkedAccounts = await GetLinkedAccountsAsync(userId);
            model.LstLinkedAccounts = linkedAccounts;
            
            // Get outstanding amounts for each account
            model.LstAccountOutstandingAmounts = new List<AccountOutstandingAmounts>();
            foreach (var account in linkedAccounts)
            {
                var balance = await GetOutstandingBalanceAsync(account.AccountNumber);
                model.LstAccountOutstandingAmounts.Add(new AccountOutstandingAmounts
                {
                    AccountNumber = account.AccountNumber,
                    Balance = balance
                });
            }
            
            // Get latest news
            model.LstLatestNews = await GetLatestNewsAsync();
            
            return model;
        }
    }
}
