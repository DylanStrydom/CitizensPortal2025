using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;

namespace CitizenPortal.Models.Statement
{
    public class PaymentViewModel
    {
        public NameValueCollection ValueCollection { get; set; }
        public string _Url { get; set; }
    }
}
