
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IUserContract
    {
        Task<List<UserDetails>> Get();
        Task<UserDetails> Get(int id);
        Task<LoginModel> Login(UserDetails value);
        Task<List<ViewUserDetails>> GetUserList(string search);
        Task<string> GetDepartmentList();
        Task<int> GetNewUserId();
        Task<int> CheckDuplicate(string value);
        Task<string> Post(UserDetails value);
        Task<string> Put(UserDetails value);
        Task<int> Delete(int id);
        Task<string> GetUserTypeList();
        Task<ViewUserDetails> GetUserDetails(int userid);

        Task<string> GetCheckPassword(int userid);
        Task<string> ChangePassword(UserDetails value);
        Task<List<BranchDetails>> GetBranchDetailsList();
        Task<List<UserBranch>> GetUserBranchDetails(int userid);
        Task<string> GetUserList();
        Task<string> Logout(LoginLogDetails value);
        Task<List<ViewLoginLogDetails>> GetUserLoginLogList(int UserId);
        //pragya
        Task<int> GetId(string name, string psd);
    }
}