using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.QueriesAndComplaints
{
    public class LogRequestViewModel
    {
        public string CustomerType { get; set; }
        public string AccountNumber { get; set; }
        public string CommunicationPreference { get; set; }
        public string SelectedCommunicationPreference { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public string TypeOfRequest { get; set; }
        public string Description { get; set; }
        public string Name_Surname { get; set; }
        public string ID_PassportNumber { get; set; }
    }
}
