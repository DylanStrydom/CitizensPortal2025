using CitizenPortal.Data;
using CitizenPortal.Models.Common;
using CitizenPortal.Models.Statement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CitizenPortal.Services
{
    public class DataSeeder
    {
        private readonly ApplicationDbContext _context;

        public DataSeeder(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedDataAsync()
        {
            // Seed Latest News
            if (!await _context.LatestNews.AnyAsync())
            {
                var news = new List<LatestNews>
                {
                    new LatestNews
                    {
                        NewsID = 1,
                        Description = "Municipal Services Update",
                        Message = "We are pleased to announce improved municipal services across all districts. New water treatment facilities have been completed and will provide better water quality to residents.",
                        ImagePath = "https://via.placeholder.com/80x80/007AFF/FFFFFF?text=MS",
                        IsLatest = true,
                        UploadDate = DateTime.Now.AddDays(-2).ToString("MMM dd, yyyy"),
                        UploadBy = "Admin"
                    },
                    new LatestNews
                    {
                        NewsID = 2,
                        Description = "Payment System Enhancement",
                        Message = "Our online payment system has been upgraded with enhanced security features and improved user experience. All payment methods are now available 24/7.",
                        ImagePath = "https://via.placeholder.com/80x80/34C759/FFFFFF?text=PS",
                        IsLatest = true,
                        UploadDate = DateTime.Now.AddDays(-5).ToString("MMM dd, yyyy"),
                        UploadBy = "Admin"
                    },
                    new LatestNews
                    {
                        NewsID = 3,
                        Description = "Community Development Initiative",
                        Message = "The municipality is launching a new community development program focused on sustainable infrastructure and green energy solutions.",
                        ImagePath = "https://via.placeholder.com/80x80/FF9500/FFFFFF?text=CD",
                        IsLatest = true,
                        UploadDate = DateTime.Now.AddDays(-7).ToString("MMM dd, yyyy"),
                        UploadBy = "Admin"
                    }
                };

                await _context.LatestNews.AddRangeAsync(news);
            }

            // Note: Linked Accounts will be created dynamically when users first access the dashboard
            // This ensures proper user ID linking

            // Note: Outstanding balances are generated dynamically per account

            await _context.SaveChangesAsync();
        }

        public async Task<List<LatestNews>> GetLatestNewsAsync()
        {
            return await _context.LatestNews
                .Where(n => n.IsLatest)
                .OrderByDescending(n => n.NewsID)
                .Take(5)
                .ToListAsync();
        }

        public async Task<List<LinkedAccounts>> GetLinkedAccountsAsync(string userId)
        {
            var existingAccounts = await _context.LinkedAccounts
                .Where(la => la.UserID == userId)
                .ToListAsync();

            // If no accounts exist for this user, create some mock accounts
            if (!existingAccounts.Any())
            {
                var mockAccounts = new List<LinkedAccounts>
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
                        Name = "Business Premises",
                        OldAccountCode = "OLD003"
                    }
                };

                await _context.LinkedAccounts.AddRangeAsync(mockAccounts);
                await _context.SaveChangesAsync();
                existingAccounts = mockAccounts;
            }

            return existingAccounts;
        }

        public async Task<decimal> GetOutstandingBalanceAsync(string accountNumber)
        {
            // For demo purposes, return a random balance between 100 and 3000
            var random = new Random(accountNumber.GetHashCode());
            return Math.Round((decimal)(random.Next(100, 3000) + random.NextDouble()), 2);
        }
    }
}
