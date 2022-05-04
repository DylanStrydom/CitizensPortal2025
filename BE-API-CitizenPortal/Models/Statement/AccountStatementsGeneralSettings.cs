using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Statement
{
    public class AccountStatementsGeneralSettings
    {
        public int AccountStatement { get; set; }
        public int DetailedAccountStatement { get; set; }
        public int BulkGenerationStatement { get; set; }
        public bool IsPrintMailerPage { get; set; }
        public string FileLocation { get; set; }
        public string FileNamePreFix { get; set; }
        public int? MaximumDetailTransactionCount { get; set; }
        public int? NumberOfStatementsPerFile { get; set; }
        public int NumberOfStatementsPagePerFile { get; set; }
    }
}
