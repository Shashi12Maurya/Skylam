using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts.POImport
{
    public interface IPOImportContract
    {
        Task<string> GetCurrencyNameList();
        Task<string> GetListBranch();
        Task<string> GetSupplierList();
        Task<APIPostResponse> PutImportForm(ImportFormMaster value);
        Task<APIPostResponse> PostImportForm(ImportFormMaster value);
        Task<int> DeleteImportForm(int id);
        Task<string> GetPONoList(long suppid);
        Task<List<ViewPOForImport>> GetMultiPOChildRecord(long[] poids);
        Task<JsonForImportFormList> LoadDataImportForm(POSearch _obj);
        Task<List<ViewImportFormList>> GetImportFormList(long id);
        Task<int> CheckInvoiceNo(string InvoiceNo);
    }
}