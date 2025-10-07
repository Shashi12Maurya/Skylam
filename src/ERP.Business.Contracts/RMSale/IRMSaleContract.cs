
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IRMSaleContract
    {
        Task<string> GetListBranch();
        Task<string> GetSupplierList();
        Task<string> GetBuyerCodeList();
        Task<ViewBranchDetails> GetBranchDetails(long branchid);
        Task<ViewBuyerDetails> GetBuyerDetails(long buyerid);
        Task<string> GetRMList();
        Task<string> GetSupplierListFromRM(long rmid);
        Task<string> GetRackListFromRitemNSupplierid(long ritemid, long supplierid);
        Task<string> GetBatch_LotNoFromRM_Supp_Rack(long ritemid, long suppid, long rackid);
        Task<double> GetRMRackStock(long ritemid, long suppid, long rackid, string lotno);
        Task<double> GetLotRMRate(long rmid, long suppid, string lotno);
        Task<string> GetRMDetails(int ritemid);
        Task<string> FillTax();
        Task<APIPostResponse> Post(RMSaleMaster value);
        Task<JsonForRMSaleList> RMSaleList(RMSaleSearch IS);
        Task<string> GetAllSupplier();
        Task<int> CheckRMSaleNo(string rmsaleno);
        Task<string> GetNewRMSaleNO();
        Task<string> GetRackList();
        Task<string> Delete(long id);
        Task<string> GetCategoryList();
        Task<string> GetSubCategoryList(int categoryId);
        Task<string> GetRMList(int subcatId);
        Task<string> GetUnitList();
    }
}