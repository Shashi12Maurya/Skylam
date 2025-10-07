
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class RecvOrderModel
    {
        public RecvOrderMaster RecvOrderMaster { get; set; }
        public List<ProductOpStockDetails> ListProductOpStockDetails { get; set; }
    }

}
