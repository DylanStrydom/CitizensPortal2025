using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CitizenPortal.Models.Statement
{
    public class AddAccountViewModel
    {
        public string AccountNumberIndividual { get; set; }
        public string IDPassportNumberIndividual { get; set; }
        public string AccountNumberCompany { get; set; }
        public string CompanyRegistrationNumber { get; set; }

        public List<AvailableStatements> lstAvailableStatements { get; set; }
    }
}
