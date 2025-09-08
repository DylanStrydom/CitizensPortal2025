using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CitizenPortal.Models.Statement
{
    public class LinkedAccounts
    {
        [Key]
        public string ID { get; set; }
        public string UserID { get; set; }
        public string Username { get; set; }
        public string AccountID { get; set; }
        public string AccountNumber { get; set; }
        public string PropertyID { get; set; }
        public string Name { get; set; }
        public string OldAccountCode { get; set; }
    }
}
