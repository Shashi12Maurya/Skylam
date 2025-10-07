using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class TblPackDetails
    {
        public long PackMasterId { get; set; }
        public string PackName { get; set; }
        public int THID { get; set; }
        public int MFID { get; set; }
        public virtual ICollection<TblPackRM> TblPackRM { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }
        public int TissueOrBarrierId { get; set; }
        public long PRDPackFinishId { get; set; }

    }
}
