using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.QueriesAndComplaints
{
    public class QueriesAndComplaintFile
    {
        public int RequestID { get; set; }
        public string FileName { get; set; }
        public byte[] FileData { get; set; }
        public string FileMimeType { get; set; }
    }
}
