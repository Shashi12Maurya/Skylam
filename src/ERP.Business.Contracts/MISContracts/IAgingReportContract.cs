
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IAgingReportContract
    {
        Task<string> GetFinishList();
        Task<string> GetItemCodeList();
        Task<JsonForAgingList> LoadData(MISSearch _osearch);
        Task<string> GetProductCodesByItemCode(string itemcode);
        Task<string> GetProCategoryList();
        Task<string> GetAllProSubCategoryList();
        Task<string> GetGradeCodeList();

    }
}