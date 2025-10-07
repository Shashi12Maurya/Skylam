using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts.POTransit
{
    public interface IPOTransitTagContract
    {
        Task<APIPostResponse> Delete(int id);
        Task<string> Post(TblPOTransitTag value);
        Task<string> Put(TblPOTransitTag value);
        Task<List<TblPOTransitTag>> Get();
        Task<TblPOTransitTag> Get(int id);
        Task<List<TblPOTransitTag>> GetPOTransitTagList(string search);
        Task<int> CheckDuplicate(string value);
    }
}