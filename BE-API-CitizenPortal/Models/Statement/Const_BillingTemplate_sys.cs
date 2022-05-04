using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Statement
{
    public partial class Const_BillingTemplate_sys
    {
        public int BillingTemplate_ID { get; set; }
        public string BillingTemplate { get; set; }
        public bool Enabled { get; set; }
        public System.DateTime DateCaptured { get; set; }
        public int CapturerID { get; set; }
        public Nullable<System.DateTime> DateModified { get; set; }
        public Nullable<int> ModifierID { get; set; }
        public string UsedBy { get; set; }
        public string ReportFileName { get; set; }
    }
}
