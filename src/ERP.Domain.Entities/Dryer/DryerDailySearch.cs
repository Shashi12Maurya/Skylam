using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class DryerDailySearch : DataTablesSearchOptions
    {
        public long DryerDailyEnteryMasterId { get; set; }
        public string DryerEnteryNo { get; set; }
        public DateTime DryerDailyEnteryDate { get; set; }
        public int ShiftId { get; set; }
        public string ShiftName { get; set; }
        public long DryerDailyEnteryChildId { get; set; }
        public string MasterCode { get; set; }
        public double NoOfSheets { get; set; }
        public int SNo { get; set; }
        public int ChkDryerDailyEnteryDateFromInt { get; set; }
        public DateTime DryerDailyEnteryDateFrom { set; get; }
        public int ChkDryerDailyEnteryDateToInt { get; set; }
        public DateTime DryerDailyEnteryDateTo { set; get; }
        public string DryerPlanNo { get; set; }
        public int DryerTypeId { get; set; }
    }

    public class JsonForDryerDailyList
    {
        public List<ViewDryerDailyEntryMasterList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForAcRoomsStock
    {

        public List<ViewACRoomStock> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForMasterCode
    {

        public List<ViewDryerDailyEntryDetails> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

}
