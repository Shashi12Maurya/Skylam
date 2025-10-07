using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IIssueComponentToNickelContract
    {
        Task<string> GetDepartmentList();
        Task<string> GetProductCodeandNameList();
        Task<string> GetListBranch();
        Task<string> GetStoreList();
        Task<string> GetNewIssueComponentToNickleNo();
        Task<List<ViewIssueComponentToNickle>> GetIssueComponentToNickel(long fitemid,long branchid);
        Task<string> PutIssueComponentToNickel(TblIssueComponentToNickelMaster value);
        Task<string> PostIssueComponentToNickel(TblIssueComponentToNickelMaster value);
        Task<string> GetUserList();
        Task<JsonIssueComponentToNickel> LoadIssueComponentToNickelData(IssueComponentToNickelSearch _obj);
        Task<List<ViewIssueComponentToNickelChild>> GetIssueComponentToNickelChildDetails(long comptonickelid);
    }
}