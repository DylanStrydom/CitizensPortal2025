using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Statement
{
    public class AvailableAccountStatements
    {
        public Int32 AccountStatementID { get; set; }
        public int BillingPeriodID { get; set; }
        public string FinancialYear { get; set; }
        public string StatementDate { get; set; }
        public string DueDate { get; set; }
        public string FilePath { get; set; }
        public string FileUrl { get; set; }
        public string Month { get; set; }
    }
}
