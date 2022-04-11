using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CitizenPortal.Models.Statement
{
    public class AvailableStatementsViewModel
    {
        public string AccountNumber { get; set; }

        public List<AvailableAccountStatements> lstStatements { get; set; }

        public List<DetailedTransactions> lstDetailedTransactions { get; set; }

        public AccountPaymentViewModels AccountPaymentViewModelsObj { get; set; }

        public string LabelsBilling { get; set; }

        public string TotalBillAmount { get; set; }

        public string PaidAmount { get; set; }
    }
}
