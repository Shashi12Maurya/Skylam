using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IInvoicePaymentTermsContract
    {
        Task<List<InvoicePaymentTermsDetails>> Get();
        Task<InvoicePaymentTermsDetails> Get(int id);
        Task<List<InvoicePaymentTermsDetails>> GetInvoicePaymentTermsList(string search);
        Task<int> CheckDuplicate(string value);
        Task<string> Post(InvoicePaymentTermsDetails value);
        Task<string> Put(InvoicePaymentTermsDetails value);
        Task<string> Delete(int id);

    }
}