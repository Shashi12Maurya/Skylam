using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IInvoiceDeliveryTermsContract
    {
        Task<List<InvoiceDeliveryTermsDetails>> Get();
        Task<InvoiceDeliveryTermsDetails> Get(int id);
        Task<List<InvoiceDeliveryTermsDetails>> GetInvoiceDeliveryTermsList(string search);
        Task<int> CheckDuplicate(string value);
        Task<string> Post(InvoiceDeliveryTermsDetails value);
        Task<string> Put(InvoiceDeliveryTermsDetails value);
        Task<string> Delete(int id);

    }
}