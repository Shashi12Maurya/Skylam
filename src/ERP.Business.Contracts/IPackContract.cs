
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace ERP.Business.Contracts
{
    public interface IPackContract
    {
        Task<long> GetNewPackMasterId();
        Task<long> GetPackChildId();
        Task<APIPostResponse> Post(TblPackDetails value);
        Task<APIPostResponse> Put(TblPackDetails value);
        
        Task<string> GetRitemDetails(long ritemId);
		Task<int> Delete(int id);
        Task<string> GetRMForListPack();
        Task<string> GetPRDPackFinish();
        Task<string> GetListThickness();
        
        Task<List<TblPackDetails>> Get();
        Task<TblPackDetails> Get(int id);
        //Task<List<ViewPackMasterList>> GetPackList(string search);
        Task<List<ViewPackMasterList>> GetPackList(string search);

        Task<ViewPackDetails> Get(long PackMasterId);
		Task<List<ViewPackDetails>> GetPackChild(long PackMasterId);
		
		//Task<List<ViewPackDetails>> GetPackDetailsList(int MFID, int THID);
		Task<List<ViewPackDetails>> GetPackDetailsList(int packmasterid);
		Task<int> CheckDuplicate(string value);
		Task<string> GetTissueOrBarrierList();




	}

}