using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Statement
{
    public partial class AccountPayment
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public AccountPayment()
        {
            this.PayGateTransactions_AccountPayments = new HashSet<PayGateTransactions_AccountPayments>();
        }

        public int Id { get; set; }
        public string ReferenceNumber { get; set; }
        public string AccountNumber { get; set; }
        public string VATNumber { get; set; }
        public string Municipality { get; set; }
        public string Emailaddress { get; set; }
        public Nullable<double> TenderedAmount { get; set; }
        public Nullable<System.DateTime> Date { get; set; }
        public bool IsPushedToSwitch { get; set; }
        public Nullable<System.DateTime> DatePushed { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PayGateTransactions_AccountPayments> PayGateTransactions_AccountPayments { get; set; }
    }
}
