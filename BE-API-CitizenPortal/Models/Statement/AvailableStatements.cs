using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Statement
{
    public class AvailableStatements
    {
        public string AccountID { get; set; }
        public string AccountNumber { get; set; }
        public string PropertyID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string LocationAddress { get; set; }
        public string SGNumber { get; set; }
        public string AccountStatus { get; set; }
        public double OutstandingAmount { get; set; }
        public string OldAccountCode { get; set; }
        public string AddName { get; set; }
        public string ContactDetails { get; set; }
        public string AccountType { get; set; }
        public bool IsLinked { get; set; }
    }
}
