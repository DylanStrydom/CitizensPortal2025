using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Common
{
    public class LatestNews
    {
        public int NewsID { get; set; }
        public string Description { get; set; }
        public string Message { get; set; }
        public string ImagePath { get; set; }
        public bool IsLatest { get; set; }
        public string UploadDate { get; set; }
        public string UploadBy { get; set; }
    }
}
