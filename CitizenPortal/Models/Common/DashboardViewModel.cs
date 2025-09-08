using CitizenPortal.Models.Statement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CitizenPortal.Models.Common
{
    public class DashboardViewModel
    {
        public List<AccountOutstandingAmounts> LstAccountOutstandingAmounts { get; set; } = new();
        public List<LatestNews> LstLatestNews { get; set; } = new();
        public List<LinkedAccounts> LstLinkedAccounts { get; set; } = new();
        public AccountPaymentViewModels AccountPaymentViewModelsObj { get; set; } = new();
    }
}
