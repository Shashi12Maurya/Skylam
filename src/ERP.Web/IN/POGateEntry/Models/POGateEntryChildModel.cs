
using System;
namespace ERP.Web.Areas.POGateEntry.Models
{
    public partial class POGateEntryChildModel
    {
        public long POGateEntryChildId { get; set; }
        public long POGateEntryMasterId { get; set; }
        public long POID { get; set; }
        public string PONO { get; set; }
    }
}