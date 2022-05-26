using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CitizenPortal.Models.QueriesAndComplaints
{
    public class QueriesDashboardViewModel
    {
        public List<UserQueriesAndComplaints> lstQueries { get; set; }
        public string ReferenceNumber { get; set; }
        public string DepartmentID { get; set; }
        public string Status { get; set; }
        public string Reason { get; set; }
    }
}
