using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Statement
{
    public class CaptureMeterReadingsViewModel
    {
        public string AccountNumber { get; set; }
        public string WaterReading { get; set; }
        public string ElectricityReading { get; set; }
        public string ReadingDate { get; set; }
    }
}
