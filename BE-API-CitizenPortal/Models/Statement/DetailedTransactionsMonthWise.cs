using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Statement
{
    public class DetailedTransactionsMonthWise
    {
        public string Month { get; set; }
        public List<Service> Services { get; set; }
    }

    public class Service
    {
        public string Name { get; set; }
        public double Amount { get; set; }
    }
}
