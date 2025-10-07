using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IReceiveOrderContract
    {
       
        Task<string> GetDispatchList();
        Task<string> GetDispatchNoList();
        Task<string> GetFactoryList();
        Task<long> GetNewRecvOrderMasterId();
        Task<long> GetNewRecvOrderChild();
        Task<string> Post(RecvOrderModel value);
        Task<JsonForReceiveOrder> LoadData(DispatchSearch _osearch);
        Task<string> GetRecvOrderMasterIds();
        Task<List<ViewReceiveOrderChildList>> GetRecvOrderList(long id);
        Task<List<ViewDispatchForReceiveOrder>> GetDispatchProductList(long DispatchMasterId, string CompCode);
        Task<string> GetRackList();
        Task<List<ViewDispatchQR>> DispatchedQRList(long dispatchmasterid, string CompCode);
        Task<string> PostProductOpStockDetails(List<ProductOpStockDetails> value);
        Task<string> DispatchForDepo(string CompCode);
        //Task<ProductOpStockDetails> GetQRCodeDetails(string QRCode, string CompCode);
        Task<string> GetDispatchIds(long factoryid);
    }
}