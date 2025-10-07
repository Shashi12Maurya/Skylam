
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IEmployeeContract
    {
        Task<string> GetRoleList();
        Task<string> GetEmployeesList();
        Task<int> CheckDuplicate(string search);
        Task<ViewEmployeeList> Get(int id);

        Task<List<ViewEmployeeList>> GetEmployeeList(string search);
        Task<int> Delete(int id);
        Task<string> Post(Employees value);
        Task<string> Put(Employees value);
    }
}