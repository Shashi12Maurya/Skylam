
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IBuyerContract
    {
        Task<List<BuyerDetails>> Get();
        Task<BuyerDetails> Get(int id);
        Task<string> GetBuyerTypeList();
        Task<string> GetCountryList();
        Task<string> GetCurrencyList();
        Task<string> GetStateList(int Countryid);
        Task<string> GetCityList(int Stateid);
        Task<List<ViewBuyerDetails>> GetBuyerList(string search);
        Task<int> GetNewBuyerId();
        Task<int> CheckDuplicate(string value);
        Task<string> Post(BuyerDetails value);
        Task<string> Put(BuyerDetails value);
        Task<int> Delete(int id);
        Task<List<ConsigneeDetails>> GetConsigneeName();
        Task<string> GetBankNameList();
        Task<int> GetNewBuyerConsigneeId();
        Task<List<BuyerConsigneeDetails>> GetBuyerConsignee(int BuyerId);
        Task<List<ConsigneeDetails>> GetConsigneeList(int buyerid);
        Task<List<ViewBuyerBank>> GetBuyerBank(long id);
        Task<int> GetNewBuyerBankId();
        Task<string> PostBuyerBank(BuyerBankDetails value);
        Task<int> DeleteBuyerBank(int id);
        Task<List<ViewBuyerDetails>> GetBuyerDetails(long id);
        Task<List<ViewBuyerConsignee>> BuyerConsigneePrint(long id);

        /////
        Task<string> GetBuyerList();
        Task<List<ViewBuyerInstruction>> GetBuyerInstructionList(BuyerInstructionSearch BI);
        Task<string> PostBuyerInstruction(BuyerInstruction value);
        Task<string> PutBuyerInstruction(BuyerInstruction value);
        Task<BuyerInstruction> GetBuyerInstruction(long id);
        Task<string> DeleteBuyerInstruction(int id);
        Task<string> PutActiveStatus(long BuyerInstructionId);
        Task<string> FOBCIFList();
        Task<List<BranchDetails>> GetBranchDetailsList();
        Task<List<BuyerBranch>> GetBuyerBranchDetails(long id);
        Task<List<ViewBuyerApprovalDetails>> BuyerListForApproval();
        Task<string> SaveApprovedStatus(BuyerApprovalDetails value);
        Task<List<BuyerDetails>> GetBuyerListForMerging(string search);
        //Task<string> MergeBuyer(long[] buyerids);
        Task<string> MergeBuyer(long BuyerFromId, long BuyerToId);
        Task<string> GetSalesPersonList();
    }
}