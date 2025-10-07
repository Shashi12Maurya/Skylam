using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IGRNContract
    {
        Task<long> GetNewGRNID();
        Task<long> GetNewGRNChildID();
        Task<long> GetNewGRNSerial();
        Task<long> GetNewGRNFileId();
        Task<string> GetNewGRNNO();

        Task<string> GetSupplierList();
        Task<string> GetPONoList(long suppid);
        Task<APIPostResponse> Post(GRNMaster value);
        Task<APIPostResponse> Put(GRNMaster value);
        //Task<string> PostGRNFile(List<GRNFile> value);
        Task<string> PutGRNStatus(long grnid);
        Task<string> PutStoreKeepingStatus(long grnid);
        Task<List<ViewGRNMaster>> Get();
        Task<GRNMaster> Get(long Grnid);
        Task<List<ViewPOForGRN>> GetPoChildRecord(long poid);
        Task<List<ViewPOForGRN>> GetMultiPOChildRecord(long[] poids);
        Task<List<ViewGRN>> GetList(string search);
        Task<List<ViewGRN>> GetListCancel(string search);
        void Delete(int id);
        Task<List<ViewGRN>> GetGRNList(GRNSearch GS);
        Task<List<GRNMaster>> CheckBillChallan(GRNSearch GS);
        Task<string> GetMonthList();
        Task<string> GetYearList();
        Task<string> GetSessionYearList();
        Task<List<ViewGRN>> GetGRNPrint(long GRNId);
        Task<int> GetIsBatchOfRM();

        Task<string> GetRMList(long supplierid);
        Task<string> GetRMDetails(int ritemid);
        Task<string> GetListBranch();
        Task<List<ViewGRNFile>> GetGRNFileRecord(long id);
        Task<string> GRNDocumentTypeList(long GRNId);
        Task<string> PostGRNFile(GRNFile value);
        Task<int> DeleteGRNFile(long id);
        Task<string> GRNFileLocation(long Id);

        Task<string> GetJWNoList(long suppid);
        Task<List<ViewJWForGRN>> GetMultiJWChildRecord(long[] issuermchangeid);
        Task<List<ViewIssueRMForChange>> GetMultiJWIssueRMList(long[] issuermchangeid);

        Task<string> GetPONoListAgainstDate(GRNSearch search);
        Task<string> GetJWNoListAgainstDate(GRNSearch search);
        Task<GRNMaster> GetGRNNo_Session(GRNMaster _oGRNMaster);

        Task<ViewSupplierDetails> GetSupplierDetails(long suppid);
        Task<ViewBranchDetails> GetBranchDetails(long branchid);
        Task<string> GetTaxList();

        Task<string> GetSTINoListAgainstDate(GRNSearch search);
        Task<List<ViewStockTransferIssue>> GetMultiSTIChildRecord(long[] StockTransferIssueId);

        Task<JsonForGRN> LoadDataGRNList(GRNSearch _obj);
        Task<string> DeleteGRNChid(long id);
        Task<string> GetGRNTypeList(int id);
        Task<string> GetRawMaterialList();
        Task<string> GetSupplierListAgainstRM(int id);
        Task<string> CheckForEditCurrency(long Id);
        Task<string> UpdateGRNRate(GRNMaster value);
        Task<List<ViewGRNList>> BillEntry(GRNSearch grn);
        Task<string> PostBillEntry(GRNBillMaster value);
        Task<ViewGRNBill> GetBillEntryForGRN(long grnid);
        Task<List<ViewGRNList>> BalanceForGRNEntry();
        Task<List<ViewGRNList>> GetGRNRMHistoryList(long ritemid);
        Task<string> RMSuppRate(long rmid, long suppid);
        Task<string> GetUser();
        Task<JsonForGRNMasterList> LoadGRNMasterData(GRNSearch GS);
        Task<List<ViewGRN>> GRNChildDetails(long id);
        Task<APIPostResponse> DeleteGRN(long id);
        Task<string> GetGRNTax(int taxid);

        Task<JsonForViewGRNApprovalList> LoadGRNApprovalList(GRNSearch search);
        Task<string> PutApprovedStatus(GRNMaster value);
        Task<string> GetRMCategoryList();
        Task<string> GetRMSubCategoryList(long catid);
        Task<GRNSetUp> GRNExtra();
    }

}