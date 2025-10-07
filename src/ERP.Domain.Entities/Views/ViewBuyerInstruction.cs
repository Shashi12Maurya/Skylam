using System;

namespace ERP.Domain.Entities
{
    public partial class ViewBuyerInstruction
    {
        public string BuyerName { get; set; }
        public long BuyerInstructionId { get; set; }
        public long buyerId { get; set; }
        public string Instruction { get; set; }
        public DateTime ApplyDate { get; set; }
        public string InstructionRefrence { get; set; }
        public string InstructionDocument { get; set; }
        public int ActiveStatus { get; set; }
        public string BuyerCode { get; set; }

    }
}
