using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CitizenPortal.Models.Statement
{
    public class AccountPaymentViewModels
    {
        public string Reference { get; set; }
        public string EmailAddress { get; set; }
        public double Amount { get; set; }
        public double ConvenienceFee { get; set; }
    }
}
