using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.Statement
{
    public class MeterReadingFile
    {
        public int ReadingID { get; set; }
        public string FileName { get; set; }
        public byte[] FileData { get; set; }
        public string FileMimeType { get; set; }
    }
}
