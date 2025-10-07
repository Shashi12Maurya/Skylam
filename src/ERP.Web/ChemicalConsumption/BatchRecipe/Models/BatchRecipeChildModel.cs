using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.BatchRecipe.Models
{ 
    public class BatchRecipeChildModel
    {
        public long RItem_ID { set; get; }
        public long CompositionChildId { set; get; }
        public long CompositionMasterId { set; get; }
        public int Qty { set; get; }

    }
}