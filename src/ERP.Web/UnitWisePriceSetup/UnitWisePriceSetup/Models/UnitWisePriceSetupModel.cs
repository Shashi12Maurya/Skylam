using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web
{
    public class UnitWisePriceSetupModel
    {
        public List<ProductSubCategoryDetails> SubCategories { get; set; }
        public List<FactoryUnitLocation> UnitLocations { get; set; }
        public List<PriceInputModel> Prices { get; set; }
        [Display(Name = "Effected Date")]
        public DateTime EffectedDate { get; set; }
        [Display(Name = "Sub Category")]
        public long SubCategoryId { get; set; }
        public SelectList ProductSubCategoryList { get; set; }
        [Display(Name = "Category")]
        public long CategoryId { get; set; }
        public SelectList ProductCategoryList { get; set; }

    }

    public class SubCategoryViewModel
    {
        public long SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
    }

    public class UnitLocationViewModel
    {
        public int UnitLocationId { get; set; }
        public string UnitLocationName { get; set; }
    }

    public class PriceInputModel
    {
        public long SubCategoryId { get; set; }
        public int UnitLocationId { get; set; }
        public double? Price { get; set; }
    }
    public class UnitWisePriceSaveModel
    {
        public DateTime EffectedDate { get; set; }
        public List<PriceInputModel> Prices { get; set; }
    }

}