using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface ISaleArticleWiseContract
    {
        Task<string> GetBuyerList();
        Task<string> GetMonthList();
        Task<string> GetYearList();
        Task<string> GetProCategoryList();
        Task<string> GetAllProSubCategoryList();
    }
}