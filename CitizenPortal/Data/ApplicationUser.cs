using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CitizenPortal.Data
{
    public class ApplicationUser : IdentityUser
    {
        public string Title { get; set; }
        public string Initials { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string IdentificationType { get; set; }
        public string ID_PassportNumber { get; set; }
        public string HomeNumber { get; set; }
        public string WorkNumber { get; set; }
        public string MobileNumber { get; set; }
        public string NonStandAddLine1 { get; set; }
        public string NonStandAddLine2 { get; set; }
        public string NonStandAddLine3 { get; set; }
        public string DeliverySuburb { get; set; }
        public string DeliveryTown { get; set; }
        public string DeliveryPostalCode { get; set; }
        public string PO_ADDNonStandAddLine1 { get; set; }
        public string PO_ADDNonStandAddLine2 { get; set; }
        public string PO_ADDNonStandAddLine3 { get; set; }
        public string PO_ADDDeliverySuburb { get; set; }
        public string PO_ADDDeliveryTown { get; set; }
        public string PO_ADDDeliveryPostalCode { get; set; }
        public string NormalizedPassword { get; set; }
        public string MunicipalityName { get; set; }
    }
}
