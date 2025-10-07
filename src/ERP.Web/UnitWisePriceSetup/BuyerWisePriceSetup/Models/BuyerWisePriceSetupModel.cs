using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web
{
    public class BuyerWisePriceSetupModel
    {
        //public List<ProductSubCategoryDetails> SubCategories { get; set; }
        //public List<FactoryUnitLocation> UnitLocations { get; set; }
        public List<BuyerWisePriceInputModel> Prices { get; set; }
        public List<ViewUnitWiseWithBuyerWisePrices> ViewUnitWiseWithBuyerWisePrices { get; set; }
        [Display(Name = "Effected Date")]
        public DateTime EffectiveDate { get; set; }
        [Display(Name = "Unit")]
        public int UnitLocationId { get; set; }
        public SelectList UnitLocationList { get; set; }
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        public SelectList BuyerList { get; set; }
        public double DiscountPrice { get; set; }

    }

    //public class SubCategoryViewModel
    //{
    //    public long SubCategoryId { get; set; }
    //    public string SubCategoryName { get; set; }
    //}

    //public class UnitLocationViewModel
    //{
    //    public int UnitLocationId { get; set; }
    //    public string UnitLocationName { get; set; }
    //}

    public class BuyerWisePriceInputModel
    {
        public long SubCategoryId { get; set; }
        public int UnitLocationId { get; set; }
        public double? DefaultPrice { get; set; }//UnitWisePrice
        public double? NewPrice { get; set; }
        public double? CurrentBuyerPrice { get; set; }//previous buyer Wise Price
    }
    //public class UnitWisePriceSaveModel
    //{
    //    public DateTime EffectedDate { get; set; }
    //    public List<PriceInputModel> Prices { get; set; }
    //}

}