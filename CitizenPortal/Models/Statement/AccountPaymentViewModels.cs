using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CitizenPortal.Models.Statement
{
    public class AccountPaymentViewModels
    {
        public string Reference { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public double Amount { get; set; }
        public double ConvenienceFee { get; set; }
        public string PaymentReference { get; set; } = string.Empty;
        public string PaymentUrl { get; set; } = string.Empty;
        public string CheckSum { get; set; } = string.Empty;
        public string PayRequestId { get; set; } = string.Empty;
    }
}
