using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using System.IO;

namespace ERP.Business.Contracts
{
    public interface IEInvoiceContract
    {
        Task<List<ViewForEInvoicePost>> GetInvoiceForGSTZEN(long invoiceid);

        Task<GSTZENResponse> PostInvoice(InvoiceModelForGSTZEN obj);

        Task<string> PostGSTZENResponse(GSTZENResponse obj);
    }
}