using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ViewGatePassList
    {
        public long GatePassMasterID { get; set; }
        public long GatePassChildID { get; set; }
        public string GatePassNo { get; set; }
        public int GatePassSerial { get; set; }
        public string SupplierName { get; set; }
        public string SupplierCode { get; set; }
        public long SupplierId { get; set; }
        public string VehicleNo { get; set; }
        public DateTime GatePassDate { get; set; }
        public DateTime GatePassTime { get; set; }
        public string Name { get; set; }
        public string CheckedBy { get; set; }
        public int GatePassTypeId { get; set; }
        public string GatePassTypeName { get; set; } 
        public string CName { get; set; }
        public string AddressOffice { get; set; }
        public string Description { get; set; }
        public string Remark { get; set; }
        public int MQty { get; set; }
        public string ToName { get; set; }
        public int IsManualEntry { get; set; }
        public string AddressWork { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public long RItem_ID { get; set; }
        public string RawMaterialName { get; set; }

    }
}
