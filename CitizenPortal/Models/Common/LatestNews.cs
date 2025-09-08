using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CitizenPortal.Models.Common
{
    public class LatestNews
    {
        [Key]
        public int NewsID { get; set; }
        public string Description { get; set; }
        public string Message { get; set; }
        public string ImagePath { get; set; }
        public bool IsLatest { get; set; }
        public string UploadDate { get; set; }
        public string UploadBy { get; set; }
    }
}
