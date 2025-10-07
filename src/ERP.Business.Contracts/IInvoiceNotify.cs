using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IInvoiceNotifyContract
    {
        Task<List<InvoiceNotifyDetails>> Get();
        Task<InvoiceNotifyDetails> Get(int id);
        Task<List<InvoiceNotifyDetails>> GetInvoiceNotifyList(string search);
        Task<int> CheckDuplicate(string value);
        Task<string> Post(InvoiceNotifyDetails value);
        Task<string> Put(InvoiceNotifyDetails value);
        Task<string> Delete(int id);

    }
}