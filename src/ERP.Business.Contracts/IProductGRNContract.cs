using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductGRNContract
    {
        //Product GRN
        Task<string> GetNewProductGRNNO();
        Task<string> GetListBranch();
        Task<string> GetSupplierList();
        Task<string> GetPONoListAgainstDate(ProductGRNSearch search);
        Task<List<ViewProductPOForProductGRN>> GetMultiPOChildRecord(long[] poids);
        Task<string> Post(ProductGRNMaster value);
        Task<JsonForProductGRN> LoadDataGRNList(ProductGRNSearch _obj);
        Task<string> GetOrderNoList();
        Task<string> PostQR(ProductGRNQRLog value);
        Task<ViewProductGRNList> CreateGRNQR(long productPOChildId);
        Task<string> GetRackList();
        Task<List<ViewProductOpStockDetails>> QRCodeDetails(long productGRNChildId);
        Task<string> GetProductList(long subcategoryid);
        Task<string> GetMultiLevelSubCat();
        Task<string> GetProCategoryList();
        Task<string> GetProSubCategoryList(long pcategoryId);
        Task<string> Delete(long id);
    }

}