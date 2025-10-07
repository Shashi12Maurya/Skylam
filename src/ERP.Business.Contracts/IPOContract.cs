
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IPOContract
    {
        void Delete(int id);
        Task<string> GetRMCategoryList(long suppid);
        Task<string> GetRMSubCategoryList(long suppid, long catid);
        Task<string> GetRMList(long suppid, long scatid);
        Task<string> GetRMListFromSupplier(long SupplierId);
        Task<string> GetSupplierList();
        Task<string> FillTax();
        Task<double> GetTaxRate(int taxid);
        Task<string> RMSuppRate(long rmid, long suppid);
        Task<string> GetRMDetails(int ritemid);
        Task<string> GetNewPONO();
        Task<int> GetNewPOSerial();
        Task<long> GetNewPOID();
        Task<long> GetNewPOChildID();
        Task<List<ViewPOPrint>> GetListCancel(string search);
        Task<List<ViewPOPrint>> GetPOForPrint(long Poid);
        Task<POMaster> Get(long Poid);
        Task<List<ViewPOChild>> GetPOChild(long Poid);
        Task<APIPostResponse> Post(POMaster value);
        Task<APIPostResponse> Put(POMaster value);
        Task<string> GetCurrencyofSupplier(long suppid);
        Task<string> PutPOStatus(long poid);
        Task<string> PutPOEmailStatus(long poid);
        Task<List<ViewPOBalance>> GetPOBalanceList(POSearch po);
        Task<long> GetNewEmailSendID();
        Task<string> PostEmailSend(EmailSendDetails value);
        Task<ViewSendEmail> GetViewSendEmail(long id);
        Task<ViewRItemShow> RItemShow(int ritemid);
        Task<List<TempPOChild>> GetTempPOChild();
        Task<List<ViewPODelay>> PODelayReport();
        Task<List<ViewPODelaySum>> PODelaySum();
        Task<List<ViewSupplierPerformance>> GetSupplierPerformanceList(long supplierid);
        Task<List<ViewSupplierPerformanceSumarray>> GetSupplierAverageDelayList(string search);
        Task<string> GetSessionYearList();
        Task<string> GetRMList();
        Task<List<ViewPOPrint>> ViewPo(POSearch IS);
        //Task<string> LoadPo(POSearch IS);
        Task<JsonForPOList> LoadPo(POSearch IS);
        Task<string> GetCategoryList();
        Task<string> GetSubCategoryList(long categoryId);
        Task<string> GetMonthList();
        Task<string> GetYearList();

        Task<string> GetListPOT();
        Task<string> GetListPODT();
        Task<string> GetListPOPT();
        Task<string> GetListBranch();

        Task<ViewBranchDetails> GetBranchDetails(long branchid);
        Task<ViewSupplierDetails> GetSupplierDetails(long suppid);

        Task<POMaster> GetPONO_Session(POMaster _oPOMaster);

        Task<string> GetSaleOrderList(long BuyerId);
        Task<string> GetBuyerCodeList();

        Task<JsonForPOBal> LoadDataForPOBal(POSearch _obj);
        Task<JsonForRunningPO> LoadDataForRunningPO(POSearch _obj);
        Task<JsonForPOList> LoadDataForCompletePO(POSearch _obj);
        Task<JsonForDelayedMaterial> LoadDataForDelayedMaterial(POSearch _obj);
        Task<POSettingsDetails> GetPOSettingsDetails();
        Task<string> GetPOTypeList();
        Task<string> PutApprovedStatus(POMaster value);

        #region IPOContract
        Task<List<ViewRunningPOList>> GetRunningPOList(POSearch IS);
        Task<string> RunningPOListComplete(long poid);
        Task<string> PutPOCompleteStatus(List<POMaster> value);
        Task<List<ViewPOPrint>> GetCompletedPOList(POSearch IS);
        Task<string> UndoCompletedPOList(long poid);
        Task<List<ViewDelayedMaterial>> GetDelayedMaterialList(POSearch IS);
        #endregion
        Task<string> GetSupplierCurrencyList(long suppid);
        Task<List<ViewPOPrint>> GetPORMHistoryList(long ritemid);
        Task<string> GetCurrencyNameList();
        Task<APIPostResponse> PostImportForm(ImportFormMaster value);
        Task<APIPostResponse> PutImportForm(ImportFormMaster value);
        Task<int> CheckInvoiceNo(string InvoiceNo);
        Task<int> CheckBillOfEntryNo(string BillOfEntryNo);
        Task<List<ViewImportFormList>> GetImportFormList(long id);
        Task<int> DeleteImportForm(int id);
        Task<string> GetPONoList(long id);
        Task<List<ViewPOForImport>> GetMultiPOChildRecord(long[] poids);
        Task<JsonForImportFormList> LoadDataImportForm(POSearch obj);
        Task<string> GetBranchCodeList();
        Task<APIPostResponse> PostPORMScheduling(List<TblPORMSchedulingDetails> POS);
        Task<PODetailsWithPORMSechdulingList> GetPODetailsWithPORMSechdulingList(long id);
        Task<JsonForPOMasterList> LoadPoMasterData(POSearch IS);
        Task<List<ViewPOPrint>> PODetails(long id);
        Task<string> GetSupplierForPaymentTerms(int supplierid);
        Task<ViewBranchDetails> GetShipToDetails(long shiptoid);
        Task<string> GetGRNTax(int taxid);
        Task<string> PutRejectStatus(POMaster value);
        Task<JsonForPOApproval> PoApproval(POSearch IS);
        Task<string> GetRMList(int scatid);
    }
}