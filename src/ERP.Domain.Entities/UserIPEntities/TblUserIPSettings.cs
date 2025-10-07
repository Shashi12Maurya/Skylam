using System;

namespace ERP.Domain.Entities
{
    public partial class TblUserIPSettings
    {
        public int TblUserIPSettingsId { get; set; }
        public int UserId { get; set; }
        public int RequireIPValidation { get; set; }
        public int EntryBy { get; set; }
        public DateTime EntryDate { get; set; }
    }
}
