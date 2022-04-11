using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Statement
{
    public class DetailedTransactions
    {
        public int TransGroup { get; set; }
        public int TransType { get; set; }
        public int ServiceTypeId { get; set; }
        public string ServiceDescription { get; set; }
        public string FinancialYear { get; set; }
        public double July { get; set; }
        public double August { get; set; }
        public double September { get; set; }
        public double October { get; set; }
        public double November { get; set; }
        public double December { get; set; }
        public double January { get; set; }
        public double Febuary { get; set; }
        public double March { get; set; }
        public double April { get; set; }
        public double May { get; set; }
        public double June { get; set; }
    }
}
