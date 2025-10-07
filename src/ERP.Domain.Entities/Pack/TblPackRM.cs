using System;

namespace ERP.Domain.Entities
{
    public partial class TblPackRM
    {
        public long PackChildId {  get; set; }
        public long PackMasterId { get; set; }
        public long RitemId { get; set; }
        public double RawMaterialQty { get; set; }
      
        public virtual TblPackDetails TblPackDetails { get; set; }
		public string Remarks { get; set; }
		public long SNo { get; set; }

	}
}
