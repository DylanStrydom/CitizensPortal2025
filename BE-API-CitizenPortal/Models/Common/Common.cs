using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Common
{
    public class Common
    {
        public class SiteDetails
        {
            public string KeyName { get; set; }
            public string KeyValue { get; set; }
        }

        public class Success
        {
            public string Stauts { get; set; }
        }

        public class RequestedId
        {
            public int ID { get; set; }
        }

        public class AccountLookupResponse
        {
            public string ReferenceNo { get; set; }
            public string extReferenceNo { get; set; }
            public string entity { get; set; }
            public string productName { get; set; }
            public string parameter1 { get; set; }
            public string parameter2 { get; set; }
            public double convenienceFee { get; set; }
            public string error { get; set; }
            public string receipt { get; set; }
            public DateTime dateTime { get; set; }
        }
    }
}
