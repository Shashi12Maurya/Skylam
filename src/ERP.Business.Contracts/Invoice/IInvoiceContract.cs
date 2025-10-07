using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IInvoiceContract
    {
      

        Task<ConsigneeDetails> GetConsigneeRecord(long consigneeid);
        Task<ViewBuyerDetails> GetBuyerDetails(long id);

        Task<string> GetMonthList();
        Task<string> GetYearList();
        Task<string> GetCurrencyList();
        Task<string> GetSessionYearList();
        Task<CompanyDetails> GetCompanyDetails();
        Task<ViewBranchDetails> GetBranchDetails(long branchid);
        Task<APIPostResponse> DomesticPost(INV_DomesticInvoiceMaster value);
        Task<APIPostResponse> DomesticPut(INV_DomesticInvoiceMaster value);
        Task<DataTableJsonModelForDomesticInvoice> LoadDomesticInvoiceData(InvoiceSearch IS);
        Task<INV_ViewDomesticInvoiceList> GetViewDomesticInvoiceList(long id);
        Task<List<ViewDomesticInvoice>> GetViewDomesticInvoice(long id);
        Task<string> DomesticInvoiceDelete(long id);
        Task<int> CheckDublicateDomesticInvoiceNo(string code);

        //28.11.24
        Task<string> GetBuyerCodeList();
        Task<JsonForInvoiceDispatchList> LoadData(InvoiceSearch _osearch);
        Task<string> GetListBranch();
        Task<string> GetDomesticInvoiceNoList();
        Task<string> FillTax();
        Task<long> GetNewDomesticInvoiceSerial();
        Task<string> GetNewDomesticInvoiceNO();
        Task<string> GetConsigneeNameList();
        Task<string> GetInvoicePaymentTermsList();
        Task<string> GetInvoiceDeliveryTermsList();
        Task<List<INV_ViewDispatchProductList>> GetRecordForInvoice(long id);
        Task<INV_DomesticInvoiceMaster> GetBuyerCurrentDomesticInvoiceDetails(long id, long invoiceid);
        Task<int> CheckUserDomesticInvoiceNo(int UserInvoiceNo, DateTime invoicedate);
        Task<double> GetTaxRate(int taxid);
        Task<List<INV_ViewDispatchProductList>> GetMultiRecordForInvoice(long[] ids);
        Task<string> GetProductList();
        Task<string> GetInvoiceTotalBIllOFBuyer_Session(INV_DomesticInvoiceMaster _oINVD);
        Task<string> GetProductDetails(long id);
        Task<List<INV_DispatchInvoice>> GetDispatchInvoice(long id);
        Task<List<INV_ViewDomesticInvoicePendingList>> InvoiceListForApproval();
        Task<string> SaveApprovedStatus(INV_DomesticApproval value);
    }
}