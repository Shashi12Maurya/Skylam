using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IDayLiteContract
    {
        Task<int> Delete(int id);
        Task<long> GetNewDayLiteId();
        Task<string> Post(TblDayLite value);
        Task<string> Put(TblDayLite value);
        Task<List<TblDayLite>> Get();
        Task<TblDayLite> Get(int id);
        Task<List<TblDayLite>> GetDayLiteList(string search);
        Task<int> CheckDuplicate(int value);
    }                                                                                            
}