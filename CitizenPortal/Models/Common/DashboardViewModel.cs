using CitizenPortal.Models.Statement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CitizenPortal.Models.Common
{
    public class DashboardViewModel
    {
        public List<LatestNews> LstLatestNews { get; set; }
        public List<AccountOutstandingAmounts> LstAccountOutstandingAmounts { get; set; }
        public AccountPaymentViewModels AccountPaymentViewModelsObj { get; set; }
    }
}
