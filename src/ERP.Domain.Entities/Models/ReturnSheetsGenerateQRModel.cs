
namespace ERP.Domain.Entities
{
    public class ReturnSheetsGenerateQRModel
    {
        public long BuyerId { get; set; }
        public long SheetsReturnId { get; set; }
        public ProductOpStockDetails ProductOpStockDetails { get; set; }
    }

}
