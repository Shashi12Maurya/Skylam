using System;

namespace ERP.Domain.Entities
{
    //public class CarpenterListModel
    //{
    //    //public string CarpenterName { get; set; }
    //    public string full_name { get; set; }
    //    //public string Mobile { get; set; }
    //    public string mobile { get; set; }
    //    public string active_status { get; set; }
    //    //public int KYCStatus { get; set; }
    //    public string kyc_status { get; set; }
    //    //public DateTime LastScanDate { get; set; }
    //    //public int BankAccountStatus { get; set; }
    //    public string bank_status { get; set; }
    //    //public DateTime DateOfJoining { get; set; }
    //    public DateTime signup_date { get; set; }
    //    //public int CarpenterJoiningAge { get; set; }
    //    public string age_in_days { get; set; }
    //    //public int Status { get; set; }
    //    public int status { get; set; }
    //}
    //public class CarpenterListModel
    //{
    //    public string full_name { get; set; }
    //    public string mobile { get; set; }
    //    public string active_status { get; set; }
    //    public string kyc_status { get; set; }
    //    public string bank_status { get; set; }
    //    public DateTime signup_date { get; set; }
    //    public string age_in_days { get; set; }
    //    public int? status { get; set; }  // nullable int to handle null
    //}
    public class CarpenterListModel
    {
        public string Full_name { get; set; }
        public string User_type { get; set; }
        public string Mobile { get; set; }
        public string Active_status { get; set; }
        public string Verify_status { get; set; }
        public string Signup_date { get; set; }
        public string Age_in_days { get; set; }
        public string Kyc_status { get; set; }
        public string Bank_status { get; set; }
        public string Pincode { get; set; }
        public string State { get; set; }
        public string Scanned_date { get; set; }
    }
}
