
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IBOMContract
    {
        Task<ViewShowCosting> Get(long CostingID);
        Task<long> GetCostingId(long FitemId, int sizeid);
        Task<string> GetProductList(long subcategoryid); // subcategoryid 0 for all product 
        Task<string> GetSizeForCasting(long fitemid);
        Task<List<ViewCostingRM>> GetCostingRM(long id);
        Task<string> GetOrderNoList(long buyerid);
        Task<List<ViewOrderBOMSUM>> GetOrderBOMSum(long ordermasterid);
        Task<List<ViewItemBOM>> GetItemBOMDetails(long id);
        Task<List<ViewOrderBOM>> OrderItemInBOM(CostingSearch CS);

        Task<List<ViewRMSupplier>> GetSupplierRecord(long rmid);
        Task<string> SaveTempPOChild(List<TempPOChild> value);
        Task<string> DeleteTempPOChild();

        //workplan bom
        Task<string> GetPlanNoList();
        Task<List<ViewWorkPlanBOM>> GetWorkPlanRMDetails(long planid);
        Task<string> GetBuyerList();
        Task<List<ViewOrderBOMSUM>> MultipleOrderIndent_Partial(long[] OrderMasterId);
        Task<string> GetOrderNoListWithBuyer();

        Task<List<ReserveStockMaster>> Get();
        Task<List<ReserveStockMaster>> GetList(string search);
        Task<long> GetNewReserveStockId();
        Task<string> PostReserveStock(ReserveStockMaster value);
        Task<string> DeleteReserveStock(long reserveid);
        Task<List<ViewReserveStock>> GetReserveReportList(string search);
        Task<string> PutReserveStatus(long reserveid);
        Task<APIPostResponse> SaveTempRequisitionRMDetails(List<TempRequisitionRMDetails> value);
    }
}