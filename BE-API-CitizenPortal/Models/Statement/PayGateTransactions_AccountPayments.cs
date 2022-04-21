using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Statement
{
    public partial class PayGateTransactions_AccountPayments
    {
        public int Id { get; set; }
        public int AccountPaymentId { get; set; }
        public int PayGateTransactionId { get; set; }
        public Nullable<System.Guid> PayGateRequestId { get; set; }
        public Nullable<int> TransactionStatus { get; set; }
        public string Checksum { get; set; }
        public Nullable<int> Reference { get; set; }
        public string AcquirerCode { get; set; }
        public string StatusName { get; set; }
        public string AuthCode { get; set; }
        public Nullable<int> TransactionStatusCode { get; set; }
        public string TransactionStatusDescription { get; set; }
        public Nullable<int> ResultCode { get; set; }
        public string ResultDescription { get; set; }
        public string Currency { get; set; }
        public Nullable<double> Amount { get; set; }
        public string RiskIndicator { get; set; }
        public string Method { get; set; }
        public string Detail { get; set; }
        public Nullable<System.DateTime> DateTime { get; set; }
        public string TransactionType { get; set; }
        public string TransactionEmailAddress { get; set; }

        public virtual AccountPayment AccountPayment { get; set; }
    }
}
