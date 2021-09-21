using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Statement
{
    public class AccountInquiryData
    {
        public int AccountID { get; set; }
        public int PeriodID { get; set; }
        public string ProcessingMonth { get; set; }
        public string FinancialYear { get; set; }
        public double CreditAmount { get; set; }
        public double Amount { get; set; }
        public double VatAmount { get; set; }
        public double InterestAmount { get; set; }
        public double TotalBillAmount { get; set; }
        public double PreviousUnBilledAmount { get; set; }
        public double PaidAmount { get; set; }
    }
}
