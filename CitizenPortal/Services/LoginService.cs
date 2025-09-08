using CitizenPortal.Models.Common;
using static CitizenPortal.Models.Common.Common;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace CitizenPortal.Services
{
    public class LoginService : ILoginService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IMemoryCache _memoryCache;
        private readonly IConfiguration _configuration;
        private readonly ILogger<LoginService> _logger;

        public LoginService(
            IHttpClientFactory httpClientFactory,
            IMemoryCache memoryCache,
            IConfiguration configuration,
            ILogger<LoginService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _memoryCache = memoryCache;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<List<SiteDetails>> GetSiteDetailsAsync(string userMunicipality)
        {
            var cacheKey = $"SiteDetails_{userMunicipality}";
            
            // Try to get from cache first
            if (_memoryCache.TryGetValue(cacheKey, out List<SiteDetails>? cachedDetails) && cachedDetails != null)
            {
                return cachedDetails;
            }

            try
            {
                var apiUrl = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("Url").Value ?? string.Empty;
                var apiKey = _configuration.GetSection("BE-Api-CitizenPortal").GetSection("ApiKey").Value ?? string.Empty;

                if (string.IsNullOrEmpty(apiUrl))
                {
                    _logger.LogWarning("API URL not configured, returning empty site details");
                    return new List<SiteDetails>();
                }

                using var httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Add("ApiKey", apiKey);
                httpClient.DefaultRequestHeaders.Add("UserMunicipality", userMunicipality);

                var response = await httpClient.GetAsync($"{apiUrl}/Common/GetSiteDetails");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var siteDetails = JsonSerializer.Deserialize<List<SiteDetails>>(content) ?? new List<SiteDetails>();
                    
                    // Cache for 5 minutes
                    var cacheOptions = new MemoryCacheEntryOptions()
                        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));
                    _memoryCache.Set(cacheKey, siteDetails, cacheOptions);
                    
                    return siteDetails;
                }
                else
                {
                    _logger.LogError("Failed to get site details. Status: {StatusCode}", response.StatusCode);
                    return new List<SiteDetails>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting site details for municipality: {Municipality}", userMunicipality);
                return new List<SiteDetails>();
            }
        }

        public async Task<string> GetUserMunicipalityAsync(string username)
        {
            // This would typically come from the database or user service
            // For now, return a default value to avoid external API calls during login
            await Task.CompletedTask;
            return "Sebata Municipality";
        }
    }
}
