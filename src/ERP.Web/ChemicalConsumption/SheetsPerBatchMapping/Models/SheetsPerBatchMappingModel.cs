using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.ChemicalConsumption.SheetsPerBatchMapping.Models
{
    public class SheetsPerBatchMappingModel
    {
        public long BatchMappingId { get; set; }
        public int CompositionTypeId { get; set; }
        public string CompositionType { get; set; }
        public SelectList CompositionTypeList { get; set; }
        public int GSMId { get; set; }
        public SelectList GSMList { get; set; }
        public int NoOfSheets { get; set; }
        public string Remarks { get; set; }

        public double BatchCapacity { get; set; }
        public double ChemPerSheet { get; set; }

    }
}
