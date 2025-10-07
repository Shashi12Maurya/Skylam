using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductPOContract
    {
        //ProductPO
        //add
        Task<string> GetPOTypeList();
        Task<string> GetListBranch();
        Task<string> GetSupplierList();
        Task<string> FillTax();
        Task<string> GetListPOPT();
        Task<string> GetListPODT();
        Task<string> GetListPOT();
        Task<string> GetProductList(long subcategoryid);
        Task<string> GetNewProductPONO();
        Task<APIPostResponse> Post(ProductPOMaster value);
        Task<double> GetTaxRate(int taxid);
        Task<string> GetCurrencyofSupplier(long suppid);
        Task<ViewBranchDetails> GetBranchDetails(long branchid);
        Task<ViewSupplierDetails> GetSupplierDetails(long suppid);
        Task<string> GetSupplierCurrencyList(long suppid);
        Task<string> GetFitemDetails(long id);
        Task<string> GetProductPONoList();
        Task<JsonForProductPOList> LoadData(ProductPOSearch _obj);
    }
}