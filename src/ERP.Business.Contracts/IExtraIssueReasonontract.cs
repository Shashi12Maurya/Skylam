using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts.PR
{
    public interface IExtraIssueReasonontract
    {
        Task<int> Delete(int id);
        Task<int> GetNewExtraIssueReasononId();
        Task<string> Post(TblExtraIssueReason value);
        Task<string> Put(TblExtraIssueReason value);
        Task<TblExtraIssueReason> Get(int id);
        Task<List<TblExtraIssueReason>> GetExtraIssueReasonList(string search);
        Task<int> CheckDuplicate(string value);
    }
}