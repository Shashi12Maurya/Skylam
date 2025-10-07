
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IMenuCategoryContract
    {
        Task<int> Delete(int id);
        Task<int> GetNewMenuCategoryId();
        Task<string> Post(MenuCategoryDetails value);
        Task<string> Put(MenuCategoryDetails value);
        Task<List<MenuCategoryDetails>> Get();
        Task<MenuCategoryDetails> Get(int id);
        Task<List<MenuCategoryDetails>> GetMenuCategoryList(string search);
        Task<int> CheckDuplicate(string value);

    }
}