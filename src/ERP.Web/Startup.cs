using ERP.Business;
using ERP.Business.AlmahaMasters;
using ERP.Business.Contracts;
using ERP.Business.Contracts.POImport;
using ERP.Business.Contracts.POTransit;
using ERP.Business.Contracts.PR;
using ERP.Business.Contracts.SPLHProduction;
using ERP.Business.POImport;
using ERP.Business.POTransit;
using ERP.Business.Store;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.IO;

namespace ERP.Web
{
    public class Startup
    {
        public Startup(IHostingEnvironment env)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true)
                .AddJsonFile("IPValidation.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();


            Configuration = builder.Build();
        }

        public IConfigurationRoot Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // services.AddDataProtection()
            //.DisableAutomaticKeyGeneration();

            services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(@".\logskey\"));

            // Add framework services.
            services.AddSession(options => { options.IdleTimeout = TimeSpan.FromMinutes(240); });


            services.AddMvc();
            services.AddControllersWithViews().AddRazorRuntimeCompilation();
            //services.AddMvc().AddRazorOptions(options => options.AllowRecompilingViewsOnFileChange = true);

            services.AddHttpClient();


            // Add functionality to inject IOptions<T>
            services.AddOptions();

            // Add our Config object so it can be injected
            services.Configure<WebApplicationSettings>(Configuration.GetSection("WebApplicationSettings"));
            services.Configure<FormOptions>(x => x.ValueCountLimit = 4096);

            services.Configure<IISServerOptions>(options =>
            {
                options.MaxRequestBodySize = 552428800;
            });

            services.Configure<FormOptions>(x => x.MultipartBodyLengthLimit = 552428800);


            //services.AddSingleton<IConfigurationRoot>(Configuration);   // IConfigurationRoot
            ////// *If* you need access to generic IConfiguration this is **required**
            //services.AddSingleton<IConfiguration>(Configuration);
            services.AddSingleton<IConfigurationRoot>(Configuration);   // IConfigurationRoot
            services.AddSingleton<IConfiguration>(Configuration);   // IConfiguration explicitly

            //services.AddScoped<IWebApplicationSettings, WebApplicationSettings>();

            services.Configure<RazorViewEngineOptions>(options =>
            {
                options.AreaViewLocationFormats.Clear();
                options.AreaViewLocationFormats.Add("/Areas/{2}/Views/{1}/{0}.cshtml");

                options.AreaViewLocationFormats.Add("/Costing/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/HistoryRoom/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/HR/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/IN/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Integration/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Masters/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Order/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/PackingInvoice/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Production/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Products/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Purchase/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/RawMaterial/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Store/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Tools/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/ZohoBooks/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Views/Shared/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/ExcelReaderWeb/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Requisition/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Dispatch/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/POGateEntry/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Pack/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/ProductPO/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/ProductGRN/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/QCSummary/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/NonMovingProduct/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/SheetsReturn/{2}/Views/{1}/{0}.cshtml");
                //options.AreaViewLocationFormats.Add("/Invoice/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Invoice/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Dryer/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Dryer/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Buyer/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/SaleMonthCategoryWise/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/SaleArticleWise/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/ChemicalConsumption/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/SPLHProduction/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/Kit/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/POPDispatch/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/EdgeBandProduction/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/UserIPSetting/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/GatePass/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/MISReports/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/BatchConsumption/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/AcrylicProduction/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/CarpenterDashBoard/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/UnitWisePriceSetup/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/ProductLedger/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/POTransit/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/POImport/{2}/Views/{1}/{0}.cshtml");
                options.AreaViewLocationFormats.Add("/RMSale/{2}/Views/{1}/{0}.cshtml");
            });

            #region Transient
            services.AddScoped<IRMCategoryContract, RMCat>();
            services.AddScoped<IRMSubCategoryContract, RMSubCat>();
            services.AddScoped<IRMContract, RM>();
            services.AddScoped<IAdhesiveContract, Adhesive>();
            services.AddScoped<IClothContract, Cloth>();
            services.AddScoped<IColorContract, Color>();
            services.AddScoped<IFinishMetalContract, FinishMetal>();
            services.AddScoped<IMetalPartContract, MetalPart>();
            services.AddScoped<IPanningContract, Panning>();
            services.AddScoped<IQalityContract, Quality>();
            services.AddScoped<ISelectionContract, Selection>();
            services.AddScoped<IShapeContract, Shape>();
            services.AddScoped<ISizeContract, Size>();
            services.AddScoped<IStrucureContract, Structure>();
            services.AddScoped<IThicknessContract, Thickness>();
            services.AddScoped<IUnitContract, Unit>();
            services.AddScoped<ICurrencyContract, Currency>();
            services.AddScoped<ITrimmingContract, Trimming>();
            services.AddScoped<IEmbossmentContract, Embossment>();
            services.AddScoped<IWaxContract, Wax>();
            services.AddScoped<IBackingContract, Backing>();
            services.AddScoped<IQuickTestContract, QuickTest>();
            services.AddScoped<ILiningContract, Lining>();
            services.AddScoped<IWashContract, Wash>();
            services.AddScoped<IQalityContract, Quality>();
            services.AddScoped<IStitchingContract, Stitching>();
            services.AddScoped<IGroupContract, Group>();
            services.AddScoped<IDesignerContract, Designer>();
            services.AddScoped<ICountryContract, Country>();
            services.AddScoped<IStateContract, State>();
            services.AddScoped<ICityContract, City>();
            services.AddScoped<ISupplierContract, Supplier>();
            services.AddScoped<IConsigneeContract, Consignee>();
            services.AddScoped<IProductCategoryContract, ProductCategory>();
            services.AddScoped<IProductSubCategoryContract, ProductSubCategory>();
            services.AddScoped<IStickerContract, Sticker>();
            services.AddScoped<ICareLabelContract, CareLabel>();
            services.AddScoped<IHandTagContract, HandTag>();
            services.AddScoped<ITransportContract, Transport>();
            services.AddScoped<IBuyerContract, Buyer>();
            services.AddScoped<IWidthContract, Width>();
            services.AddScoped<IGSMContract, GSM>();
            services.AddScoped<ICompanyContract, Company>();
            services.AddScoped<IBrandContract, Brand>();
            services.AddScoped<IIssuedByContract, IssuedBy>();
            services.AddScoped<ILabelContract, Label>();
            services.AddScoped<ITreatmentContract, Treatment>();
            services.AddScoped<IProductSizeContract, ProductSize>();
            services.AddScoped<IRackMasterContract, Rack>();
            services.AddScoped<IProductContract, Product>();
            services.AddScoped<IBranchContract, Branch>();
            services.AddScoped<IBankContract, Bank>();

            services.AddScoped<IUserContract, User>();
            services.AddScoped<IMenuContract, Menu>();
            services.AddScoped<IPOContract, PO>();
            services.AddScoped<ITaxContract, Tax>();


            services.AddScoped<ISaleOrderContract, SaleOrder>();
            services.AddScoped<IEmailsContract, Emails>();
            services.AddScoped<IOpeningStockContract, OpeningStock>();
            services.AddScoped<IStyleContract, Style>();
            services.AddScoped<IContractorContract, Contractor>();



            services.AddScoped<IIssueContract, Issue>();
            services.AddScoped<IGRNContract, GRN>();
            services.AddScoped<IStoreKeepingContract, StoreKeeping>();
            services.AddScoped<IRMStockContract, RMStock>();

            services.AddScoped<IPackingContract, Packing>();
            services.AddScoped<IPackingWeightContract, PackingWeight>();
            services.AddScoped<IInvoiceContract, Invoice>();
            services.AddScoped<IPIContract, PI>();


            services.AddScoped<ISampleChangeRequestContract, SampleChangeRequest>();
            services.AddScoped<IStoreMasterContract, StoreMaster>();

            services.AddScoped<IFormSettingContract, FormSetting>();
            //services.AddScoped<IDBBackup, DBBackupEntry>();
            services.AddScoped<IUserRightContract, UserRight>();
            services.AddScoped<IMoveRMStockContract, MoveRMStock>();
            services.AddScoped<IAdjustmentRMContract, AdjustmentRM>();

            services.AddScoped<IUploadContract, Upload>();

            services.AddScoped<IRMForChangeContract, IuuseRMForChange>();
            services.AddScoped<IRMBrandContract, RMBrand>();

            services.AddScoped<IHSNContract, HSN>();
            services.AddScoped<IPrintContract, Print>();
            services.AddScoped<IPOPTContract, POPT>();
            services.AddScoped<IPODTContract, PODT>();
            services.AddScoped<IPOTContract, POT>();
            services.AddScoped<IConstructionContract, Construction>();
            services.AddScoped<IGenderContract, Gender>();
            services.AddScoped<IHeelContract, Heel>();
            services.AddScoped<IDocumentType, DocumentType>();
            services.AddScoped<IDepartmentContract, Department>();

            services.AddScoped<ICompanyBeneficiaryContract, CompanyBeneficiary>();
            services.AddScoped<ICompanyIntermediaryContract, CompanyIntermediary>();

            services.AddScoped<IRMPropertiesContract, BRMProperties>();
            services.AddScoped<IUserAsSupervisorContract, UserAsSupervisor>();
            services.AddScoped<IPOSettingsContract, POSettings>();

            services.AddScoped<IIssueRMForSampleContract, IusseRMForSample>();

            services.AddScoped<IModeOfShipmentContract, ModeOfShipment>();

            services.AddScoped<IInvoiceSettingContract, InvoiceSetting>();


            services.AddScoped<IBOMContract, BOM>();
            services.AddScoped<IRMGroupContract, RMGroup>();

            services.AddScoped<IInvoicePaymentTermsContract, InvoicePaymentTerms>();
            services.AddScoped<IInvoiceDeliveryTermsContract, InvoiceDeliveryTerms>();
            services.AddScoped<IInvoiceNotifyContract, InvoiceNotify>();
            services.AddScoped<IPortOfLoadingContract, PortOfLoading>();
            services.AddScoped<IPortOfDischargeContract, PortOfDischarge>();
            services.AddScoped<IBuyerIfOtherThenConsigneeContract, BuyerIfOtherThenConsignee>();
            services.AddScoped<IExtraIssueReasonontract, ExtraIssueReason>();

            services.AddScoped<IImportRMCategoryContract, ImportRMCategory>();
            services.AddScoped<IImportRMSizeContract, ImportRMSize>();
            services.AddScoped<IImportRMSubCategoryContract, ImportRMSubCategory>();

            services.AddScoped<IImportProductCategoryContract, ImportProductCategory>();
            services.AddScoped<IImportProductSubCategoryContract, ImportProductSubCategory>();
            services.AddScoped<IImportUnitContract, ImportUnit>();
            services.AddScoped<IImportColorContract, ImportColor>();
            services.AddScoped<IImportProductSizeContract, ImportProductSize>();

            services.AddScoped<IImportTaxContract, ImportTax>();
            services.AddScoped<IImportHSNContract, ImportHSN>();
            services.AddScoped<IImportStyleContract, ImportStyle>();

            //services.AddScoped<IDryerDailyEntryContract, DryerDailyEntry>();
            //services.AddScoped<IDryerContract, Dryer>();
            services.AddScoped<IImportProductContract, ImportProduct>();
            services.AddScoped<IImportCurrencyContract, ImportCurrency>();
            services.AddScoped<IImportCountryContract, ImportCountry>();
            services.AddScoped<IImportStateContract, ImportState>();
            services.AddScoped<IImportCityContract, ImportCity>();
            services.AddScoped<IImportSupplierContract, ImportSupplier>();
            services.AddScoped<IImportRawMaterialContract, ImportRawMaterial>();
            services.AddScoped<IRequisitionContract, Requisition>();
            services.AddScoped<IImportComponentContract, ImportComponent>();
            services.AddScoped<IImportProductionProcessContract, ImportProductionProcess>();
            services.AddScoped<IImportDocumentTypeContract, ImportDocumentType>();
            services.AddScoped<IImportComponentStockContract, ImportComponentStock>();
            services.AddScoped<IProductOpeningStockContract, ProductOpeningStock>();

            services.AddScoped<IImportProductOPExcelContract, ImportProductOPExcel>();
            services.AddScoped<IImportBuyerContract, ImportBuyer>();
            services.AddScoped<IDispatchContract, Dispatch>();

            services.AddScoped<IImportProductOpStockContract, ImportProductOPStock>();
            services.AddScoped<IImportStoreKeepingContract, ImportStoreKeepingExcel>();

            services.AddScoped<IUserDashBoardContract, UserDashBoard>();
            services.AddScoped<IPOGateContract, POGate>();
            services.AddScoped<IShiftContract, Shift>();
            services.AddScoped<IErrorCodeContract, ErrorCode>();
            services.AddScoped<IProductStatusContract, ProductStatusService>();
            services.AddScoped<IPackContract, Pack>();
            services.AddScoped<IMenuCategoryContract, MenuCategory>();
            services.AddScoped <IProductPOContract,ProductPO>();
            services.AddScoped<IProductGRNContract, ProductGRN>();
            services.AddScoped<IDayLiteContract, DayLite>();
            services.AddScoped<IPressMasterContract, PressMaster>();
            services.AddScoped<IProductionPlanContract, ProductionPlan>();
            services.AddScoped<IPrductBrandChangeContract, ProductBrandChangeBussiness>();
            services.AddScoped<IProductIssueToSampleContract, ProductIssueToSample>();
            services.AddScoped<IProductAgeingContract, ProductAgeing>();
            services.AddScoped<IFolderProductionContract, FolderProduction>();
            services.AddScoped<ISheetsReturnContract, SheetsReturn>();
            //services.AddScoped<IDryerContract, Dryer>();
            //services.AddScoped<IFactoryContract, Factory>();
            services.AddScoped<IReceiveOrderContract, ReceiveOrder>();
            services.AddScoped<IDryerDailyEntryContract, DryerDailyEntry>();
            services.AddScoped<IDryerContract, Dryer>();
            services.AddScoped<IBuyerCountryContract, BuyerCountry>();
            services.AddScoped<IBuyerStateContract, BuyerState>();
            services.AddScoped<IBuyerCityContract, BuyerCity>();
            services.AddScoped<IProductHSNContract, ProductHSN>();
            services.AddScoped<IProductTaxContract, ProductTax>();
            services.AddScoped<IProductColorContract, ProductColor>();
            services.AddScoped<IProductUnitContract, ProductUnit>();
            services.AddScoped<ISaleMonthCategoryWiseContract, SaleMonthCategoryWise>();
            services.AddScoped<ISaleArticleWiseContract, SaleArticleWise>();

            services.AddScoped<ISheetsPerBatchMappingContract, SheetsPerBatchMapping>();
            services.AddScoped<IBatchEntryContract, BatchEntry>();
            services.AddScoped<ITankDippingContract, TankDipping>();
            services.AddScoped<IProductMovementContract, ProductMovement>();
            services.AddScoped<IRMMinMaxLevelContract, RMMinMaxLevel>();
            services.AddScoped<IWorkerContract, Worker>();
            services.AddScoped<ISPLHPRDPlanContract, SPLHPRDPlan>();
            services.AddScoped<IScrapProcessContract, ScrapProcess>();
            services.AddScoped<IMasterFinishContract, MasterFinish>();
            services.AddScoped<IQCSummaryContract, QCSummary>();
            services.AddScoped<IKitContract, Kit>();
            services.AddScoped<IPOPDispatchContract, POPDispatch>();
            services.AddScoped<IEdgeBandProductionContract, EdgeBandProduction>();
            services.AddScoped<IEmployeeContract, Employee>();
            services.AddScoped<IUserIPSetingContract, UserIPSetting>();
            services.AddScoped<IGatePassContract, GatePass>();
            services.AddScoped<IProductStockOfAllUnitContract, ProductStockOfAllUnit>();
            services.AddScoped<IProductLedgerContract, ProductLedger>();
            services.AddScoped<IRMWiseSalesContract, RMWiseSales>();
            services.AddScoped<IAgingReportContract, AgingReport>();
            services.AddScoped<IMISDispatchContract, MISDispatch>();
            services.AddScoped<IMISDispatchSummaryContract, MISDispatchSummary>();
            services.AddScoped<ISalesOrderPendingReportContract, SalesOrderPendingReport>();
            services.AddScoped<IEInvoiceContract, EInvoice>();
            services.AddScoped<IProductionScrapContract, ProductionScrap>();
            services.AddScoped<ISuperAdminDashBoardContract, SuperAdminDashBoard>();
            services.AddScoped<IRMLeadTimeSetUpContract, RMLeadTimeSetUpServices>();
            services.AddScoped<IDailyCuttingEntryContract, DailyCuttingEntry>();
            services.AddScoped<IKraftPaperCuttingPlanContract, KraftPaperCuttingPlan>();
            services.AddScoped<IAcrylicProductionContract, AcrylicProduction>();
            services.AddScoped<ICarpenterDashBoardContract, CarpenterDashBoard>();
            services.AddScoped<IBatchRecipeContract, BatchRecipe>();
            services.AddScoped<IMasterCodeRMContract, MasterCodeRM>();
            services.AddScoped<IFolderPackingContract, FolderPacking>();
            services.AddScoped<IAllowedIPContract, AllowedIP>();
            services.AddScoped<IUnitWisePriceSetupContract, UnitWisePriceSetupServices>();
            services.AddScoped<IGRNSettingContract, GRNSetting>();
            services.AddScoped<IBuyerWisePriceSetupContract, BuyerWisePriceSetupServices>();
            services.AddScoped<ILessSupplyContract, LessSupply>();
            services.AddTransient<IPOTransitTagContract, POTransitTag>();
            services.AddTransient<IPOTrackingContract, POTracking>();
            services.AddScoped<IRMConsumptionContract, RMConsumption>();
            services.AddScoped<IPOImportContract, POImport>();
            services.AddScoped<IRMSaleContract, RMSale>();

            #endregion

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory)
        {
            //loggerFactory.AddConsole(Configuration.GetSection("Logging"));
            //loggerFactory.AddDebug();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseBrowserLink();
            }
            else
            {
                app.UseDeveloperExceptionPage();
                app.UseBrowserLink();
                //app.UseExceptionHandler("/Home/Error");
            }

            app.UseStaticFiles();
           
            app.UseSession();

            app.UseRouting();

            app.UseMiddleware<IpRestrictionMiddleware>();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(name: "areaRoute", pattern: "{area:exists}/{controller=Login}/{action=Login}/{id?}");

                endpoints.MapControllerRoute(name: "default", pattern: "{controller=Login}/{action=Login}/{id?}");
            });
            
            //app.UseMvc(routes =>
            //{
            //    // Areas support
            //    routes.MapRoute(
            //    name: "areaRoute",
            //    template: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            //    //routes.MapRoute(
            //    //    name: "default",
            //    //    template: "{controller=Home}/{action=Index}/{id?}");

            //    routes.MapRoute(
            //       name: "default",
            //       template: "{controller=Login}/{action=Login}/{id?}");
            //});
        }
    }
}
