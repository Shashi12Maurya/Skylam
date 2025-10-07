using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts.POTransit
{
    public interface IPOTrackingContract
    {
        Task<APIPostResponse> Delete(int id);
        Task<string> Post(TblPOTracking value);
        Task<string> Put(TblPOTracking value);
        Task<TblPOTracking> Get(int id);
        Task<List<ViewPOTracking>> GetPOTrackingList(POSearch _obj);
        Task<string> GetSupplierList();
        Task<string> GetPONoList(long supplierid);
        Task<string> GetPOTransitTagList(long poid);
        Task<string> GetPOTransitTagListForEdit(long poid,long id);
    }
}