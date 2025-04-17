using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.QueriesAndComplaints
{
    public class UserQueriesAndComplaints : LogRequestViewModel
    {
        public int RequestID { get; set; }
        public bool FollowUpRequest { get; set; }
        public string ProgressStatus { get; set; }
        public string RequestedBy { get; set; }
        public string RequestedDate { get; set; }
        public string LastModifiedBy { get; set; }
        public string LastModifiedDate { get; set; }
        public string DepartmentName { get; set; }
        public string Resolution { get; set; }
    }
}
