using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IProductAgeingContract
    {
        Task<string> GetProductList();
        Task<JsonForProductAgeingList> LoadData(ProductAgeingSearch _obj);
    }
}
