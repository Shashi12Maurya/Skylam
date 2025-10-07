
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IUserIPSetingContract
    {        
        Task<List<ViewUserIPSettings>> GetUserListForIpSetting();
        Task<string> UpdateIPRestriction(TblUserIPSettings value);
    }
}