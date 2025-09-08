using CitizenPortal.Models.Common;
using static CitizenPortal.Models.Common.Common;

namespace CitizenPortal.Services
{
    public interface ILoginService
    {
        Task<List<SiteDetails>> GetSiteDetailsAsync(string userMunicipality);
        Task<string> GetUserMunicipalityAsync(string username);
    }
}
