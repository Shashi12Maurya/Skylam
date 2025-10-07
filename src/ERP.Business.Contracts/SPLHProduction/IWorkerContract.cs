using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace ERP.Business.Contracts.SPLHProduction
{
    public interface IWorkerContract
    {
        Task<List<WorkerDetails>> Get();
        Task<WorkerDetails> Get(int id);
        Task<int> GetNewWorkerId();
        Task<string> GetWProfileList();
        Task<int> CheckDuplicate(string value);
        Task<string> Post(WorkerDetails value);
        Task<string> Put(WorkerDetails value);
        //Task<int> Delete(int id);
        Task<List<ViewWorker>> GetWorkerList(string search);
        Task<string> GetContractorList();
    }
}