using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IBrandChangeByQRContract
    {
        Task<string> Post(BrandChangeByQRLog value);
    }
}