using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IQCSummaryContract
    {
      
        Task<string> GetErrorCodeList();
     
    }
}