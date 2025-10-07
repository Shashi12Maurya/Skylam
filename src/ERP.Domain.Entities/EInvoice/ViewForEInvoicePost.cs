using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class ViewForEInvoicePost
    {
        public long InvoiceId { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }

        public string SellerDtls_Gstin { get; set; }
        public string SellerDtls_LglNm { get; set; }
        public string SellerDtls_TrdNm { get; set; }
        public string SellerDtls_Addr1 { get; set; }
        public string SellerDtls_Addr2 { get; set; }
        public string SellerDtls_Loc { get; set; }
        public int SellerDtls_Pin { get; set; }
        public string SellerDtls_Stcd { get; set; }
        public string SellerDtls_Ph { get; set; }
        public string SellerDtls_Em { get; set; }

        public string BuyerDtls_Gstin { get; set; }
        public string BuyerDtls_LglNm { get; set; }
        public string BuyerDtls_TrdNm { get; set; }
        public string BuyerDtls_Pos { get; set; }
        public string BuyerDtls_Addr1 { get; set; }
        public string BuyerDtls_Loc { get; set; }
        public int BuyerDtls_Pin { get; set; }
        public string BuyerDtls_Stcd { get; set; }
        public int ItemNo { get; set; }
        public long SlNo { get; set; }
        public string IsServc { get; set; }
        public string PrdDesc { get; set; }
        public string HsnCd { get; set; }
        public int Qty { get; set; }
        public int FreeQty { get; set; }
        public string Unit { get; set; }
        public double UnitPrice { get; set; }
        public double TotAmt { get; set; }
        public double Discount { get; set; }
        public double PreTaxVal { get; set; }
        public double AssAmt { get; set; }
        public double GstRt { get; set; }
        public double IgstAmt { get; set; }
        public double CgstAmt { get; set; }
        public double SgstAmt { get; set; }
        public double CesRt { get; set; }
        public double CesAmt { get; set; }
        public double CesNonAdvlAmt { get; set; }
        public double StateCesRt { get; set; }
        public double StateCesAmt { get; set; }
        public double StateCesNonAdvlAmt { get; set; }
        public double OthChrg { get; set; }
        public double TotItemVal { get; set; }
        //public BchDtls BchDtls { get; set; }

        public double ValDtls_AssVal { get; set; }
        public double ValDtls_CgstVal { get; set; }
        public double ValDtls_SgstVal { get; set; }
        public double ValDtls_IgstVal { get; set; }
        public double ValDtls_CesVal { get; set; }
        public double ValDtls_StCesVal { get; set; }
        public double ValDtls_Discount { get; set; }
        public double ValDtls_OthChrg { get; set; }
        public double ValDtls_RndOffAmt { get; set; }
        public double ValDtls_TotInvVal { get; set; }

    }
}
