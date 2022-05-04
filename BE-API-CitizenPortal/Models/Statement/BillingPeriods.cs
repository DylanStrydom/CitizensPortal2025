using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Statement
{
    public class BillingPeriods
    {
        public int PeriodID { get; set; }
        public int PeriodInFinancialYear { get; set; }
        public string FinancialYear { get; set; }
        public string ProcessingMonth { get; set; }
    }
}
