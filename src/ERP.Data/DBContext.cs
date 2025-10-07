using ERP.Domain.Entities;
using ERP.Domain.Entities.PRDEntites;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace ERP.DataAccess
{
    public partial class DBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
            //optionsBuilder.UseSqlServer(@"Server=localhost;Database=IK;Trusted_Connection=True;");
        }

        public DBContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Entities

            //26-12-2024
            modelBuilder.Entity<TblPRDPackFinish>(entity =>
            {
                entity.HasKey(e => e.PRDPackFinishId);
            });

            modelBuilder.Entity<ViewProductPOPrint>().HasNoKey();

            //27-08-2024
            modelBuilder.Entity<TblUserDashBoard>(entity =>
            {
                entity.HasKey(e => e.UserDashBoardId);
            });
            modelBuilder.Entity<TblDashBoardPoint>(entity =>
            {
                entity.HasKey(e => e.DashBoardPointId);
            });
            modelBuilder.Entity<ViewDashBoardProcessDelay>(entity =>
            {
                entity.HasKey(e => e.PRRecvId);
            });
            modelBuilder.Entity<ViewOrderConfirmationDaysForDash>(entity =>
            {
                entity.HasKey(e => e.OrderMasterID);
            });
            modelBuilder.Entity<ViewUserDashBoard>(entity =>
            {
                entity.HasKey(e => new { e.UserDashBoardId, e.DashBoardPointId });
            });
            modelBuilder.Entity<ViewTodayDispatchSummary>(entity =>
            {
                entity.HasKey(e => new { e.ProductCategoryName, e.DispatchedProductCount });
            });


            modelBuilder.Entity<DispatchChildLog>(entity =>
            {
                entity.HasKey(e => e.DispatchChildLogId);
            });

            modelBuilder.Entity<QRDispatchStatusLog>(entity =>
            {
                entity.HasKey(e => e.QRDispatchStatusLogId);
            });

            modelBuilder.Entity<POGateEntryMaster>(entity =>
            {
                entity.HasKey(e => e.POGateEntryMasterId);
                entity.Property(e => e.POGateEntryMasterId).ValueGeneratedNever();
            });

            modelBuilder.Entity<POGateEntryChild>(entity =>
            {
                entity.HasKey(e => e.POGateEntryChildId).HasName("PK_POGateEntryChildId");

                entity.HasOne(d => d.POGateEntryMaster)
                    .WithMany(p => p.POGateEntryChild)
                    .HasForeignKey(d => d.POGateEntryMasterId);

                entity.Property(e => e.POGateEntryChildId).ValueGeneratedNever();
            });

            modelBuilder.Entity<POGateEntryFile>(entity =>
            {
                entity.HasKey(e => e.POGateEntryFileId).HasName("PK_POGateEntryFileId");

                entity.HasOne(d => d.POGateEntryMaster)
                    .WithMany(p => p.POGateEntryFile)
                    .HasForeignKey(d => d.POGateEntryId);

                entity.Property(e => e.POGateEntryFileId).ValueGeneratedNever();
            });

            modelBuilder.Entity<ViewPOGateEntryMasterList>(entity =>
            {
                entity.HasKey(e => e.POGateEntryMasterId);
            });
            modelBuilder.Entity<ViewGRNApprovalList>(entity =>
            {
                entity.HasKey(e => e.GRNID);
            });

            ////////////// 27-08-2024


            modelBuilder.Entity<ProductOpStockLog>(entity =>
            {
                entity.HasKey(e => e.ProductOpStockLogId);
            });

            modelBuilder.Entity<ProductStatus>(entity =>
            {
                entity.HasKey(e => e.ProductStatusId);
            });

            modelBuilder.Entity<GradeChangeLog>(entity =>
            {
                entity.HasKey(e => e.GradeChangeLogId);
            });

            modelBuilder.Entity<ViewDispatchMasterList>(entity =>
            {
                entity.HasKey(e => e.DispatchMasterId);
            });
            modelBuilder.Entity<ViewDispatchProductList>(entity =>
            {
                entity.HasKey(e => new
                {
                    e.DispatchMasterId,
                    e.OrderNo,
                    e.FitemId,
                    e.GradeCode

                });
            });
            modelBuilder.Entity<ViewDispatchProductListForPrint>(entity =>
            {
                entity.HasKey(e => new
                {
                    e.DispatchMasterId,
                    e.OrderNo,
                    e.FitemId,
                    e.GradeCode
                });
            });
            modelBuilder.Entity<ViewDispatchProductListForScanForm>(entity =>
            {
                entity.HasKey(e => new
                {
                    e.DispatchMasterId,
                    e.FitemId,
                    e.OrderMasterId,
                    e.OrderNo,
                    e.GradeCode
                });
            });

            modelBuilder.Entity<ViewDispatchForCarpenterApp>().HasNoKey();
            //modelBuilder.Entity<QRPostToAppLog>().HasNoKey();
            modelBuilder.Entity<QRPostToAppLog>(entity =>
            {
                entity.HasKey(e => e.QRPostToAppLogId);
            });
            modelBuilder.Entity<ProductMoveAwayLog>(entity =>
            {
                entity.HasKey(e => e.ProductMoveAwayLogId);
            });
            modelBuilder.Entity<ViewProductMinLevelReport>(entity =>
            {
                entity.HasKey(e => new { e.FitemId, e.GradeCode });
            });
            modelBuilder.Entity<ShiftDetails>(entity =>
            {
                entity.HasKey(e => e.ShiftId)
                    .HasName("PK_Shift_Details");
            });
            modelBuilder.Entity<ErrorCodeDetails>(entity =>
            {
                entity.HasKey(e => e.ErrorCodeId);
            });
            modelBuilder.Entity<ViewGradeChangeLog>(entity =>
            {
                entity.HasKey(e => e.GradeChangeLogId);
            });
            modelBuilder.Entity<ViewProductOpStockLog>(entity =>
            {
                entity.HasKey(e => e.ProductOpStockLogId);
            });
            modelBuilder.Entity<TblPackDetails>(entity =>
            {
                entity.HasKey(e => e.PackMasterId);
                entity.Property(e => e.PackMasterId).ValueGeneratedNever();
            });

            modelBuilder.Entity<TblPackRM>(entity =>
            {
                entity.HasKey(e => e.PackChildId).HasName("PK_PackChildId");


                entity.HasOne(d => d.TblPackDetails)
                    .WithMany(p => p.TblPackRM)
                    .HasForeignKey(d => d.PackMasterId);

                entity.Property(e => e.PackChildId).ValueGeneratedNever();
            });
            modelBuilder.Entity<ViewPackMasterList>(entity =>
            {
                entity.HasKey(e => new { e.PackMasterId });

            });
            modelBuilder.Entity<ViewPackDetails>(entity =>
            {
                entity.HasKey(e => new { e.PackChildId });

            });
            modelBuilder.Entity<MenuCategoryDetails>(entity =>
            {
                entity.HasKey(e => e.MenuCategoryID);
                entity.Property(e => e.MenuCategoryID).ValueGeneratedNever();
            });

            modelBuilder.Entity<ProductLedgerView>().HasNoKey();
            modelBuilder.Entity<ProductOPExcel>(entity =>
            {
                entity.HasKey(e => e.ProductOPExcelId);
            });

            modelBuilder.Entity<TblIssueComponentToNickelChild>(entity =>
            {
                entity.HasKey(e => e.CompToNickelChildID);
                entity.HasOne(d => d.TblIssueComponentToNickelMaster)
                .WithMany(p => p.TblIssueComponentToNickelChild)
                .HasForeignKey(d => d.CompToNickelID);
            });

            modelBuilder.Entity<TblIssueComponentToNickelMaster>(entity =>
            {
                entity.HasKey(e => e.CompToNickelID);
            });
            modelBuilder.Entity<TblDailyProductionEntryMaster>(entity =>
            {
                entity.HasKey(e => e.DailyProductionEntryID);
            });

            modelBuilder.Entity<TblDailyProductionEntryChild>(entity =>
            {
                entity.HasKey(e => e.DailyProductionEntryChildID);
                entity.HasOne(d => d.TblDailyProductionEntryMaster)
          .WithMany(p => p.TblDailyProductionEntryChild)
          .HasForeignKey(d => d.DailyProductionEntryID);
                entity.Property(e => e.DailyProductionEntryChildID).ValueGeneratedNever();
            });

            modelBuilder.Entity<ProductComponentStock>(entity =>
            {
                entity.HasKey(e => e.ComponentStockID);
            });
            modelBuilder.Entity<ComponentType>(entity =>
            {
                entity.HasKey(e => e.ComponentTypeID);
            });

            modelBuilder.Entity<TblOperationCost>(entity =>
            {
                entity.HasKey(e => e.OperationCostID);
            });

            modelBuilder.Entity<ProductionSettingLogDetails>(entity =>
            {
                entity.HasKey(e => e.ProductionSettingLogID);
            });

            modelBuilder.Entity<ProductionSettingDetails>(entity =>
            {
                entity.HasKey(e => e.ProductionSettingID);
            });

            modelBuilder.Entity<TblDailyProductionEntry>(entity =>
            {
                entity.HasKey(e => e.DailyProductionEntryID);
            });
            modelBuilder.Entity<TblPart>(entity =>
            {
                entity.HasKey(e => e.PartID);
            });
            modelBuilder.Entity<GRNBillMaster>(entity =>
            {
                entity.HasKey(e => e.GRNBillID);
            });
            modelBuilder.Entity<GRNBillChild>(entity =>
            {
                entity.HasKey(e => e.GRNBillChildID);
                entity.HasOne(d => d.GRNBillMaster)
           .WithMany(p => p.GRNBillChild)
           .HasForeignKey(d => d.GRNBillID);
                entity.Property(e => e.GRNBillChildID).ValueGeneratedNever();

            });

            modelBuilder.Entity<TblWPRequisitionChild>(entity =>
            {
                entity.HasKey(e => e.WPRequisitionChildId);
                entity.HasOne(d => d.TblWPRequisitionMaster)
           .WithMany(p => p.TblWPRequisitionChild)
           .HasForeignKey(d => d.WPRequisitionMasterId);
                entity.Property(e => e.WPRequisitionChildId).ValueGeneratedNever();

            });
            modelBuilder.Entity<TblWPRequisitionMaster>(entity =>
            {
                entity.HasKey(e => e.WPRequisitionMasterId);
            });
            modelBuilder.Entity<Tbl_Requisition>(entity =>
            {
                entity.HasKey(e => e.RequisitionId);
            });
            modelBuilder.Entity<TblPORMSchedulingDetails>(entity =>
            {
                entity.HasKey(e => e.PORMSchedulingId);
            });
            modelBuilder.Entity<TblExtraIssueReason>(entity =>
            {
                entity.HasKey(e => e.ExtraIssueReasonId)
                    .HasName("PK_TblExtraIssueReason");
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.ExtraIssueReasonId)
                    .IsRequired()
                    .ValueGeneratedNever();
            });
            modelBuilder.Entity<TblProductionScrapUses>(entity =>
            {
                entity.HasKey(e => e.ScrapUsesId);
            });
            modelBuilder.Entity<TblDashboard>(entity =>
            {
                entity.HasKey(e => e.DashboardIndex);
            });

            modelBuilder.Entity<ImportFormMaster>(entity =>
            {
                entity.HasKey(e => e.ImportFormMasterID).HasName("PK_ImportFormMaster");
                entity.Property(e => e.ImportFormMasterID).ValueGeneratedNever();
            });

            modelBuilder.Entity<ImportFormChild>(entity =>
            {
                entity.HasKey(e => e.ImportFormChildID).HasName("PK_ImportFormChild");
                entity.HasOne(d => d.ImportFormMaster)
                    .WithMany(p => p.ImportFormChild)
                    .HasForeignKey(d => d.ImportFormMasterID);
                entity.Property(e => e.ImportFormChildID).ValueGeneratedNever();
            });

            modelBuilder.Entity<InvoiceForPackingDetails>(entity =>
            {
                entity.HasKey(e => e.InvoiceForPackingId);
                entity.HasOne(d => d.InvoiceMaster)
                    .WithMany(p => p.InvoiceForPackingDetails)
                    .HasForeignKey(d => d.InvoiceId);
                entity.Property(e => e.InvoiceForPackingId).ValueGeneratedNever();
            });
            modelBuilder.Entity<CostingSettingDetails>(entity =>
            {
                entity.HasKey(e => e.CostingSettingID);
            });
            modelBuilder.Entity<BuyerInstruction>(entity =>
            {
                entity.HasKey(e => e.BuyerInstructionId);
            });

            modelBuilder.Entity<ModeOfShipmentDetails>(entity =>
            {
                entity.HasKey(e => e.ModeOfShipmentID);
            });

            modelBuilder.Entity<WorkPlanSettingDetails>(entity =>
            {
                entity.HasKey(e => e.WorkPlanSettingId);
            });

            modelBuilder.Entity<IssueRMForSampleReturn>(entity =>
            {
                entity.HasKey(e => e.IssueRMForSampleReturnID);
            });

            modelBuilder.Entity<SampleConvertInProduct>(entity =>
            {
                entity.HasKey(e => e.FitemId);
            });

            modelBuilder.Entity<POSettingsDetails>(entity =>
            {
                entity.HasKey(e => e.POSettingID);
            });

            modelBuilder.Entity<POMaster>(entity =>
               {
                   entity.HasKey(e => e.Poid).HasName("PK_POMaster");
                   entity.Property(e => e.Podate).HasColumnType("datetime");
                   entity.Property(e => e.EmailDate).HasColumnType("datetime");
                   entity.Property(e => e.NewDate).HasColumnType("datetime");
                   entity.Property(e => e.Dldate).HasColumnType("datetime");
                   entity.Property(e => e.Poid).ValueGeneratedNever();
               });

            modelBuilder.Entity<POChild>(entity =>
            {
                entity.HasKey(e => e.POChildID)
                    .HasName("PK_POChild");

                entity.Property(e => e.POChildID).ValueGeneratedNever();

                entity.HasOne(d => d.POMaster)
                    .WithMany(p => p.POChild)
                    .HasForeignKey(d => d.POID);
            });

            modelBuilder.Entity<POForSaleOrderDetails>(entity =>
            {
                entity.HasKey(e => e.POForSaleOrderId);
                entity.HasOne(d => d.POMaster)
                    .WithMany(p => p.POForSaleOrderDetails)
                    .HasForeignKey(d => d.Poid);
                entity.Property(e => e.POForSaleOrderId).ValueGeneratedNever();
            });

            modelBuilder.Entity<RItemSupp>(entity =>
            {
                entity.HasKey(e => e.RItemSuppID)
                    .HasName("PK_RItemSupp");

                entity.Property(e => e.RItemSuppID).ValueGeneratedNever();

                entity.HasOne(d => d.RitemMaster)
                    .WithMany(p => p.RItemSupp)
                    .HasForeignKey(d => d.RItem_Id);
            });

            modelBuilder.Entity<TaxDetails>(entity =>
            {
                entity.HasKey(e => e.TaxId)
                    .HasName("PK_TaxDetails");

                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.TaxId)
                    .IsRequired()
                    .ValueGeneratedNever();
            });

            //modelBuilder.Entity<ActualRateRmhistory>(entity =>
            //{
            //    entity.HasKey(e => e.RmHistoryId)
            //        .HasName("PK_ActualRate_RMHistory");

            //    entity.ToTable("ActualRate_RMHistory");

            //    entity.Property(e => e.RmHistoryId)
            //        .HasColumnName("RM_History_ID")
            //        .ValueGeneratedNever();

            //    entity.Property(e => e.CostingPrice)
            //        .HasColumnName("Costing_Price")
            //        .HasColumnType("money");

            //    entity.Property(e => e.CostingUnit)
            //        .IsRequired()
            //        .HasColumnName("Costing_Unit")
            //        .HasMaxLength(50);

            //    entity.Property(e => e.Date).HasColumnType("datetime");

            //    entity.Property(e => e.PurchasePrice)
            //        .HasColumnName("Purchase_Price")
            //        .HasColumnType("money");

            //    entity.Property(e => e.PurchaseUnit)
            //        .IsRequired()
            //        .HasMaxLength(50);

            //    entity.Property(e => e.RmId).HasColumnName("RM_ID");
            //});


            modelBuilder.Entity<CartonDetails>(entity =>
            {
                entity.HasKey(e => e.CartonId)
                    .HasName("PK_Carton_Details");

                entity.ToTable("Carton_Details");

                entity.Property(e => e.CartonId)
                    .HasColumnName("CartonID")
                    .ValueGeneratedNever();

                entity.Property(e => e.BrandId).HasColumnName("Brand_Id");

                entity.Property(e => e.Dimension)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.OuterInner).HasColumnName("Outer_Inner");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<ChallanEsiDetails>(entity =>
            {
                entity.HasKey(e => e.ChEsiId)
                    .HasName("PK_ChallanEsi_Details");

                entity.ToTable("ChallanEsi_Details");

                entity.Property(e => e.ChEsiId).ValueGeneratedNever();

                entity.Property(e => e.AmtInWords).HasColumnName("Amt_in_words");

                entity.Property(e => e.ChEsiBankDrawn)
                    .HasColumnName("ChEsi_Bank_drawn")
                    .HasMaxLength(50);

                entity.Property(e => e.ChEsiBankname)
                    .HasColumnName("ChEsi_Bankname")
                    .HasMaxLength(50);

                entity.Property(e => e.ChEsiBranch)
                    .HasColumnName("ChEsi_Branch")
                    .HasMaxLength(50);

                entity.Property(e => e.ChEsiDamages)
                    .HasColumnName("ChEsi_Damages")
                    .HasColumnType("money");

                entity.Property(e => e.ChEsiDateday)
                    .HasColumnName("ChEsi_Dateday")
                    .HasColumnType("datetime");

                entity.Property(e => e.ChEsiDatedday)
                    .HasColumnName("ChEsi_Datedday")
                    .HasColumnType("datetime");

                entity.Property(e => e.ChEsiDdno)
                    .HasColumnName("ChEsi_Ddno")
                    .HasMaxLength(20);

                entity.Property(e => e.ChEsiEmpContri)
                    .HasColumnName("ChEsi_EmpContri")
                    .HasColumnType("money");

                entity.Property(e => e.ChEsiEmployerContri)
                    .HasColumnName("ChEsi_EmployerContri")
                    .HasColumnType("money");

                entity.Property(e => e.ChEsiInterest)
                    .HasColumnName("ChEsi_Interest")
                    .HasColumnType("money");

                entity.Property(e => e.ChEsiMonthid).HasColumnName("ChEsi_Monthid");

                entity.Property(e => e.ChEsiNoofEmp).HasColumnName("ChEsi_NoofEmp");

                entity.Property(e => e.ChEsiOthers)
                    .HasColumnName("ChEsi_Others")
                    .HasColumnType("money");

                entity.Property(e => e.ChEsiPaydetail)
                    .HasColumnName("ChEsi_Paydetail")
                    .HasMaxLength(50);

                entity.Property(e => e.ChEsiPaymode)
                    .HasColumnName("ChEsi_Paymode")
                    .HasMaxLength(20);

                entity.Property(e => e.ChEsiTotal)
                    .HasColumnName("ChEsi_Total")
                    .HasColumnType("money");

                entity.Property(e => e.ChEsiTotwages)
                    .HasColumnName("ChEsi_Totwages")
                    .HasColumnType("money");

                entity.Property(e => e.ChEsiYear).HasColumnName("ChEsi_Year");

                entity.Property(e => e.Cid).HasColumnName("CId");

                entity.Property(e => e.DepositBank).HasMaxLength(50);

                entity.Property(e => e.DepositBranch).HasMaxLength(50);

                entity.Property(e => e.DepositDate).HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<ChallanPfDetail>(entity =>
            {
                entity.HasKey(e => e.ChPfid)
                    .HasName("PK_Challan_PF_Detail");

                entity.ToTable("Challan_PF_Detail");

                entity.Property(e => e.ChPfid)
                    .HasColumnName("ChPFId")
                    .ValueGeneratedNever();

                entity.Property(e => e.AmtInWords).HasColumnName("Amt_in_words");

                entity.Property(e => e.ChPfAdm2)
                    .HasColumnName("ChPF_Adm2")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfAdm22)
                    .HasColumnName("ChPF_Adm22")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfBankcode)
                    .HasColumnName("ChPF_bankcode")
                    .HasMaxLength(50);

                entity.Property(e => e.ChPfEmployec1)
                    .HasColumnName("ChPF_Employec1")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfEmprcon1)
                    .HasColumnName("ChPF_Emprcon1")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfEmprcon10)
                    .HasColumnName("ChPF_Emprcon10")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfEmprcon21)
                    .HasColumnName("ChPF_Emprcon21")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfInsp2)
                    .HasColumnName("ChPF_Insp2")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfInsp22)
                    .HasColumnName("ChPF_Insp22")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfMisc2)
                    .HasColumnName("ChPF_Misc2")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfMisc22)
                    .HasColumnName("ChPF_Misc22")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfMonthid).HasColumnName("ChPF_Monthid");

                entity.Property(e => e.ChPfPaydate)
                    .HasColumnName("ChPF_Paydate")
                    .HasColumnType("datetime");

                entity.Property(e => e.ChPfPenal1)
                    .HasColumnName("ChPF_Penal1")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfPenal10)
                    .HasColumnName("ChPF_Penal10")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfPenal2)
                    .HasColumnName("ChPF_Penal2")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfPenal21)
                    .HasColumnName("ChPF_Penal21")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfPenal22)
                    .HasColumnName("ChPF_Penal22")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfTsac1).HasColumnName("ChPF_TSac1");

                entity.Property(e => e.ChPfTsac10).HasColumnName("ChPF_TSac10");

                entity.Property(e => e.ChPfTsac21).HasColumnName("ChPF_TSac21");

                entity.Property(e => e.ChPfTwac1)
                    .HasColumnName("ChPF_TWac1")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfTwac10)
                    .HasColumnName("ChPF_TWac10")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfTwac21)
                    .HasColumnName("ChPF_TWac21")
                    .HasColumnType("money");

                entity.Property(e => e.ChPfYearPf)
                    .HasColumnName("ChPF_YearPf")
                    .HasMaxLength(10);

                entity.Property(e => e.Cid).HasColumnName("CID");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<ClickProcessDetails>(entity =>
            {
                entity.HasKey(e => e.ClickId)
                    .HasName("PK_ClickProcess_Details");

                entity.ToTable("ClickProcess_Details");

                entity.Property(e => e.ClickId)
                    .HasColumnName("Click_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.ClickDescrpt)
                    .HasColumnName("Click_Descrpt")
                    .HasMaxLength(150);

                entity.Property(e => e.ClickEnd)
                    .HasColumnName("Click_End")
                    .HasColumnType("datetime");

                entity.Property(e => e.ClickRate)
                    .HasColumnName("Click_Rate")
                    .HasColumnType("money");

                entity.Property(e => e.ClickStart)
                    .HasColumnName("Click_Start")
                    .HasColumnType("datetime");

                entity.Property(e => e.JobCardId).HasColumnName("JobCard_Id");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.SoId).HasColumnName("SO_Id");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<ClosingMaster>(entity =>
            {
                entity.HasKey(e => e.ClosingTid)
                    .HasName("PK_Closing_Master");

                entity.ToTable("Closing_Master");

                entity.Property(e => e.ClosingTid)
                    .HasColumnName("Closing_TID")
                    .ValueGeneratedNever();

                entity.Property(e => e.ClosingDate)
                    .HasColumnName("Closing_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.ClosingId).HasColumnName("Closing_ID");

                entity.Property(e => e.ClosingNo)
                    .IsRequired()
                    .HasColumnName("Closing_NO")
                    .HasMaxLength(50);

                entity.Property(e => e.Comments).HasMaxLength(150);

                entity.Property(e => e.PlanId).HasColumnName("Plan_id");

                entity.Property(e => e.QcOnProcess).HasColumnName("Qc_On_Process");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("User_ID");
            });

            modelBuilder.Entity<ClothDetails>(entity =>
            {
                entity.HasKey(e => e.Chid).HasName("PK_Cloth_Details");
                entity.ToTable("Cloth_Details");
                entity.Property(e => e.Chid)
                    .HasColumnName("CHID")
                    .ValueGeneratedNever();

                entity.Property(e => e.Chname)
                    .IsRequired()
                    .HasColumnName("CHName")
                    .HasMaxLength(50);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Description).HasMaxLength(100);

                entity.Property(e => e.SessionYear)
                    .HasColumnName("session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<ColorDetails>(entity =>
            {
                entity.HasKey(e => e.Clid)
                    .HasName("PK_Color_Details");

                entity.ToTable("Color_Details");

                entity.Property(e => e.Clid)
                    .HasColumnName("CLID")
                    .ValueGeneratedNever();

                entity.Property(e => e.Clname)
                    .IsRequired()
                    .HasColumnName("CLName")
                    .HasMaxLength(50);

                entity.Property(e => e.Description).HasMaxLength(100);

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<CompanyDetails>(entity =>
            {
                entity.Property(e => e.Id).ValueGeneratedNever();
            });


            modelBuilder.Entity<CreateJobCardMaster>(entity =>
            {
                entity.HasKey(e => e.JobCardId)
                    .HasName("PK_Create_JobCard");

                entity.ToTable("Create_JobCard_Master");

                entity.Property(e => e.JobCardId)
                    .HasColumnName("JobCard_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.CheckedBy).HasMaxLength(50);

                entity.Property(e => e.ContrId).HasColumnName("Contr_ID");

                entity.Property(e => e.DeliDate)
                    .HasColumnName("Deli_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.JobCardNo).HasColumnName("JobCard_No");

                entity.Property(e => e.JobPrice)
                    .HasColumnName("Job_Price")
                    .HasColumnType("money");

                entity.Property(e => e.ReqDate)
                    .HasColumnName("Req_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.SoId).HasColumnName("SO_Id");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<CuttingMaster>(entity =>
            {
                entity.HasKey(e => e.CuttingTid)
                    .HasName("PK_Cutting_Master");

                entity.ToTable("Cutting_Master");

                entity.Property(e => e.CuttingTid)
                    .HasColumnName("Cutting_TID")
                    .ValueGeneratedNever();

                entity.Property(e => e.Comments).HasMaxLength(150);

                entity.Property(e => e.CuttingDate)
                    .HasColumnName("Cutting_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.CuttingId).HasColumnName("Cutting_ID");

                entity.Property(e => e.CuttingNo)
                    .IsRequired()
                    .HasColumnName("Cutting_NO")
                    .HasMaxLength(50);

                entity.Property(e => e.PlanId).HasColumnName("Plan_Id");

                entity.Property(e => e.QcOnProcess).HasColumnName("Qc_On_Process");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("User_ID");
            });


            modelBuilder.Entity<ExtraQtyPermission>(entity =>
            {
                entity.HasKey(e => e.MessegeId)
                    .HasName("PK_Extra_Qty_Permission");

                entity.ToTable("Extra_Qty_Permission");

                entity.Property(e => e.MessegeId)
                    .HasColumnName("Messege_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.AdminResponse).HasColumnName("Admin_Response");

                entity.Property(e => e.BalanceQty).HasColumnName("Balance_Qty");

                entity.Property(e => e.GipRead).HasColumnName("GIP_Read");

                entity.Property(e => e.Gipno)
                    .HasColumnName("GIPNO")
                    .HasMaxLength(50);

                entity.Property(e => e.ItemId).HasColumnName("Item_Id");

                entity.Property(e => e.ItemName)
                    .HasColumnName("Item_name")
                    .HasMaxLength(150);

                entity.Property(e => e.MessegeDate)
                    .HasColumnName("Messege_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.Pono)
                    .HasColumnName("PONO")
                    .HasMaxLength(50);

                entity.Property(e => e.ReceiveQty).HasColumnName("Receive_Qty");
            });

            modelBuilder.Entity<FgoodSupplier>(entity =>
            {
                entity.ToTable("FGood_Supplier");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.CPerson).HasColumnName("C_Person");

                entity.Property(e => e.Code).HasMaxLength(50);

                entity.Property(e => e.Csttno).HasColumnName("CSTTNo");

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.Faxno).HasMaxLength(20);

                entity.Property(e => e.Ltname).HasColumnName("LTName");

                entity.Property(e => e.Ltno).HasColumnName("LTNo");

                entity.Property(e => e.Mobileno).HasMaxLength(20);

                entity.Property(e => e.Phoneno).HasMaxLength(20);

                entity.Property(e => e.Pincode).HasMaxLength(20);

                entity.Property(e => e.ReadymadeJobworker).HasColumnName("Readymade_Jobworker");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.Upttno).HasColumnName("UPTTNo");

                entity.Property(e => e.UserId).HasColumnName("UserID");

                entity.Property(e => e.Zipcode).HasMaxLength(20);
            });

            modelBuilder.Entity<FinishDetails>(entity =>
            {
                entity.HasKey(e => e.Fid)
                    .HasName("PK_Finish_1");

                entity.ToTable("Finish");

                entity.Property(e => e.Fid)
                    .HasColumnName("FID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.Fdesc)
                    .HasColumnName("FDesc")
                    .HasMaxLength(500);

                entity.Property(e => e.Fname)
                    .IsRequired()
                    .HasColumnName("FName")
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<FinishMetalDetails>(entity =>
            {
                entity.HasKey(e => e.Mfid)
                    .HasName("PK_FinishMetal_Details");

                entity.ToTable("FinishMetal_Details");

                entity.Property(e => e.Mfid)
                    .HasColumnName("MFID")
                    .ValueGeneratedNever();

                entity.Property(e => e.Description).HasMaxLength(100);

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.Mfname)
                    .HasColumnName("MFName")
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<FinishReceive>(entity =>
            {
                entity.HasKey(e => e.Frid)
                    .HasName("PK_FinishReceive");

                entity.Property(e => e.Frid)
                    .HasColumnName("FRID")
                    .ValueGeneratedNever();

                entity.Property(e => e.Frdate)
                    .HasColumnName("FRDate")
                    .HasColumnType("datetime");

                entity.Property(e => e.ReceiveBy)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Remark).IsRequired();

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(10);
            });

            modelBuilder.Entity<FitemQcentry>(entity =>
            {
                entity.ToTable("FItem_QCEntry");

                entity.Property(e => e.FitemQcentryId)
                    .HasColumnName("FItem_QCEntry_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.PlanId).HasColumnName("Plan_Id");

                entity.Property(e => e.QcBy)
                    .IsRequired()
                    .HasColumnName("QC_By")
                    .HasMaxLength(50);

                entity.Property(e => e.QcDate)
                    .HasColumnName("QC_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.QcPass).HasColumnName("QC_Pass");

                entity.Property(e => e.QcQty).HasColumnName("QC_Qty");

                entity.Property(e => e.QcReject).HasColumnName("QC_Reject");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.SubWpId).HasColumnName("SubWP_ID");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<Fitting>(entity =>
            {
                entity.HasKey(e => e.Ftid)
                    .HasName("PK_Fitting");

                entity.Property(e => e.Ftid)
                    .HasColumnName("FTID")
                    .ValueGeneratedNever();

                entity.Property(e => e.FittingDesc).HasMaxLength(500);

                entity.Property(e => e.FittingName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_Year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<Gipmaster>(entity =>
            {
                entity.HasKey(e => e.Gipno)
                    .HasName("PK_GIPMaster");

                entity.ToTable("GIPMaster");

                entity.Property(e => e.Gipno)
                    .HasColumnName("GIPNO")
                    .HasMaxLength(20);

                entity.Property(e => e.Billno).HasMaxLength(50);

                entity.Property(e => e.Challanno).HasMaxLength(50);

                entity.Property(e => e.Drivername).HasMaxLength(50);

                entity.Property(e => e.Gipdate)
                    .HasColumnName("GIPDate")
                    .HasColumnType("datetime");

                entity.Property(e => e.Gipid).HasColumnName("GIPID");

                entity.Property(e => e.PoManual)
                    .IsRequired()
                    .HasColumnName("PO_Manual")
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.Sid).HasColumnName("SID");

                entity.Property(e => e.StoreMis)
                    .IsRequired()
                    .HasColumnName("Store_Mis")
                    .HasMaxLength(50);

                entity.Property(e => e.TableId).HasColumnName("Table_ID");

                entity.Property(e => e.UserId).HasColumnName("UserID");

                entity.Property(e => e.Vehcilno).HasMaxLength(50);
            });

            modelBuilder.Entity<GoodsReceivedMaster>(entity =>
            {
                entity.HasKey(e => e.GreceiveId)
                    .HasName("PK_GoodsReceived_Details");

                entity.ToTable("GoodsReceived_Master");

                entity.Property(e => e.GreceiveId)
                    .HasColumnName("GReceive_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.GreceiveDate)
                    .HasColumnName("GReceive_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.GreceivedBy)
                    .HasColumnName("GReceived_By")
                    .HasMaxLength(50);

                entity.Property(e => e.JobCardId).HasColumnName("JobCard_Id");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.SoId).HasColumnName("SO_Id");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<GroupName>(entity =>
            {
                entity.HasKey(e => e.GroupId)
                    .HasName("PK_Group_Name");

                entity.ToTable("Group_Name");

                entity.Property(e => e.GroupId)
                    .HasColumnName("Group_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.GroupName1)
                    .IsRequired()
                    .HasColumnName("Group_Name")
                    .HasMaxLength(50);

                entity.Property(e => e.NatureId).HasColumnName("Nature_ID");
            });

            modelBuilder.Entity<GspMaster>(entity =>
            {
                entity.HasKey(e => e.GspId)
                    .HasName("PK_GSP_Master");

                entity.ToTable("GSP_Master");

                entity.Property(e => e.GspId)
                    .HasColumnName("GSP_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.GoodsConsignedFrom)
                    .IsRequired()
                    .HasColumnName("Goods_Consigned_From");

                entity.Property(e => e.GoodsConsignedTo)
                    .IsRequired()
                    .HasColumnName("Goods_Consigned_To");

                entity.Property(e => e.InvoiceNo)
                    .IsRequired()
                    .HasColumnName("Invoice_No")
                    .HasMaxLength(50);

                entity.Property(e => e.MeansOfTransport)
                    .IsRequired()
                    .HasColumnName("MeansOf_Transport");

                entity.Property(e => e.OriginCriterion)
                    .IsRequired()
                    .HasColumnName("Origin_Criterion")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Idtable>(entity =>
            {
                entity.HasKey(e => e.Idname)
                    .HasName("PK_IDTable");

                entity.ToTable("IDTable");

                entity.Property(e => e.Idname)
                    .HasColumnName("IDName")
                    .HasMaxLength(5);

                entity.Property(e => e.Idcode)
                    .IsRequired()
                    .HasColumnName("IDCode")
                    .HasMaxLength(5);

                entity.Property(e => e.Idcount).HasColumnName("IDCount");
            });

            modelBuilder.Entity<InpassMaster>(entity =>
            {
                entity.HasKey(e => e.InpassTableId)
                    .HasName("PK_INPass_Master");

                entity.ToTable("INPass_Master");

                entity.Property(e => e.InpassTableId)
                    .HasColumnName("INPassTable_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.InpassBy)
                    .IsRequired()
                    .HasColumnName("INPass_By")
                    .HasMaxLength(50);

                entity.Property(e => e.InpassDate)
                    .HasColumnName("INPass_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.InpassId).HasColumnName("INPass_ID");

                entity.Property(e => e.InpassNo)
                    .IsRequired()
                    .HasColumnName("INPass_No")
                    .HasMaxLength(50);

                entity.Property(e => e.IssueId).HasColumnName("IssueID");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("User_Id");
            });

            modelBuilder.Entity<InsMaster>(entity =>
            {
                entity.HasKey(e => e.InsId)
                    .HasName("PK_Ins_Master");

                entity.ToTable("Ins_Master");

                entity.Property(e => e.InsId)
                    .HasColumnName("Ins_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.Assorment).IsRequired();

                entity.Property(e => e.InsBy)
                    .IsRequired()
                    .HasColumnName("Ins_By")
                    .HasMaxLength(50);

                entity.Property(e => e.InsDate)
                    .HasColumnName("Ins_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.OrderId).HasColumnName("Order_ID");
            });

            modelBuilder.Entity<InsertRecord>(entity =>
            {
                entity.HasKey(e => e.NumberId)
                    .HasName("PK_Insert_Record");

                entity.ToTable("Insert_Record");

                entity.Property(e => e.NumberId).HasColumnName("NumberID");

                entity.Property(e => e.DateItime)
                    .HasColumnName("DateITime")
                    .HasColumnType("datetime");

                entity.Property(e => e.TextRemm).IsRequired();
            });

            modelBuilder.Entity<IssueRmOtherThanBomMaster>(entity =>
            {
                entity.HasKey(e => e.OtherId)
                    .HasName("PK_IssueRM_OtherThanBOM_Master");

                entity.ToTable("IssueRM_OtherThanBOM_Master");

                entity.Property(e => e.OtherId)
                    .HasColumnName("Other_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.OtherDate)
                    .HasColumnName("Other_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.OtherNo)
                    .HasColumnName("Other_No")
                    .HasMaxLength(50);

                entity.Property(e => e.OtherSno).HasColumnName("Other_SNo");

                entity.Property(e => e.PlanId).HasColumnName("Plan_Id");

                entity.Property(e => e.ReceiveBy)
                    .HasColumnName("Receive_By")
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<Journal>(entity =>
            {
                entity.HasKey(e => e.SNo)
                    .HasName("PK_Journal");

                entity.Property(e => e.SNo).HasColumnName("S_No");

                entity.Property(e => e.Bankdate).HasColumnType("datetime");

                entity.Property(e => e.Billno).HasMaxLength(50);

                entity.Property(e => e.Chqno)
                    .HasColumnName("CHQno")
                    .HasMaxLength(50);

                entity.Property(e => e.CrAmount).HasColumnType("money");

                entity.Property(e => e.DrAmount).HasColumnType("money");

                entity.Property(e => e.DrCr)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.FinYear)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.InvNo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.InvType)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Lfno).HasColumnName("LFNo");

                entity.Property(e => e.Narration)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Vdate)
                    .HasColumnName("VDate")
                    .HasColumnType("datetime");

                entity.Property(e => e.Vid).HasColumnName("VId");

                entity.Property(e => e.Vtype)
                    .IsRequired()
                    .HasColumnName("VType")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<LabourCharge>(entity =>
            {
                entity.HasKey(e => e.LcId)
                    .HasName("PK_LabourCharge");

                entity.Property(e => e.LcId)
                    .HasColumnName("LC_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.ItemId).HasColumnName("Item_ID");

                entity.Property(e => e.LabourRate).HasColumnName("Labour_rate");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_Year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<LabourTypeDetails>(entity =>
            {
                entity.ToTable("LabourType_Details");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.Description).HasMaxLength(100);

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.LabourType)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<LeaveEncashment>(entity =>
            {
                entity.HasKey(e => e.LeaveId)
                    .HasName("PK_Leave_Encashment");

                entity.ToTable("Leave_Encashment");

                entity.Property(e => e.LeaveId)
                    .HasColumnName("LeaveID")
                    .ValueGeneratedNever();

                entity.Property(e => e.LAmount)
                    .HasColumnName("L_Amount")
                    .HasColumnType("money");

                entity.Property(e => e.LDepttId).HasColumnName("L_DepttId");

                entity.Property(e => e.LDesigId).HasColumnName("L_desigId");

                entity.Property(e => e.LEmpDeduction)
                    .HasColumnName("L_EmpDeduction")
                    .HasColumnType("money");

                entity.Property(e => e.LEmpEsi)
                    .HasColumnName("L_EmpEsi")
                    .HasColumnType("money");

                entity.Property(e => e.LEmpEsiPer).HasColumnName("L_EmpEsi_Per");

                entity.Property(e => e.LEmpId).HasColumnName("L_EmpID");

                entity.Property(e => e.LEmpPf)
                    .HasColumnName("L_EmpPf")
                    .HasColumnType("money");

                entity.Property(e => e.LEmpPfPer).HasColumnName("L_EmpPf_Per");

                entity.Property(e => e.LEmployerContri)
                    .HasColumnName("L_EmployerContri")
                    .HasColumnType("money");

                entity.Property(e => e.LEmployerContriPer).HasColumnName("L_EmployerContri_Per");

                entity.Property(e => e.LEmployerEsi)
                    .HasColumnName("L_EmployerEsi")
                    .HasColumnType("money");

                entity.Property(e => e.LEmployerEsiPer).HasColumnName("L_EmployerEsi_Per");

                entity.Property(e => e.LEmployerPf)
                    .HasColumnName("L_EmployerPf")
                    .HasColumnType("money");

                entity.Property(e => e.LEmployerPfPer).HasColumnName("L_EmployerPf_Per");

                entity.Property(e => e.LForYear)
                    .HasColumnName("L_ForYear")
                    .HasMaxLength(5);

                entity.Property(e => e.LMonthid).HasColumnName("L_monthid");

                entity.Property(e => e.LPayableamt)
                    .HasColumnName("L_Payableamt")
                    .HasColumnType("money");

                entity.Property(e => e.LSalId).HasColumnName("L_salId");

                entity.Property(e => e.LYear)
                    .HasColumnName("L_Year")
                    .HasMaxLength(5);

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<MakingChargesVoucher>(entity =>
            {
                entity.HasKey(e => e.VoucherId)
                    .HasName("PK_VoucherForMakingCharges");

                entity.ToTable("MakingCharges_Voucher");

                entity.Property(e => e.VoucherId)
                    .HasColumnName("Voucher_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.AmtInWords)
                    .IsRequired()
                    .HasColumnName("Amt_InWords");

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.JbcNo)
                    .IsRequired()
                    .HasColumnName("JBC_NO")
                    .HasMaxLength(50);

                entity.Property(e => e.OrderId).HasColumnName("Order_Id");

                entity.Property(e => e.RecordNo)
                    .IsRequired()
                    .HasColumnName("Record_No")
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.TdsAmount).HasColumnName("TDS_Amount");

                entity.Property(e => e.TodayQty).HasColumnName("Today_Qty");

                entity.Property(e => e.UserId).HasColumnName("UserID");

                entity.Property(e => e.VoucherDate)
                    .HasColumnName("Voucher_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.VoucherNo)
                    .IsRequired()
                    .HasColumnName("Voucher_No")
                    .HasMaxLength(50);

                entity.Property(e => e.VoucherSno).HasColumnName("Voucher_Sno");

                entity.Property(e => e.WorkerId).HasColumnName("Worker_ID");
            });

            modelBuilder.Entity<MchMaster>(entity =>
            {
                entity.HasKey(e => e.MchId)
                    .HasName("PK_MCH_Master");

                entity.ToTable("MCH_Master");

                entity.Property(e => e.MchId)
                    .HasColumnName("MCH_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.MchCurrencyId).HasColumnName("MCH_Currency_ID");

                entity.Property(e => e.MchDate)
                    .HasColumnName("MCH_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.MchNo)
                    .IsRequired()
                    .HasColumnName("MCH_NO")
                    .HasMaxLength(50);

                entity.Property(e => e.MchSno).HasColumnName("MCH_SNO");

                entity.Property(e => e.OrderId).HasColumnName("Order_ID");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(30);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<MenOutPass>(entity =>
            {
                entity.HasKey(e => e.MenopId)
                    .HasName("PK_MEN_OutPass");

                entity.ToTable("MEN_OutPass");

                entity.Property(e => e.MenopId)
                    .HasColumnName("MENOP_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.MenopDate)
                    .HasColumnName("MENOP_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.MenopNo)
                    .IsRequired()
                    .HasColumnName("MENOP_No")
                    .HasMaxLength(50);

                entity.Property(e => e.MenopSerialNo).HasColumnName("MENOP_Serial_No");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.StaffContractor).HasColumnName("Staff_Contractor");

                entity.Property(e => e.UserId).HasColumnName("User_ID");
            });

            modelBuilder.Entity<MessageForRmfeed>(entity =>
            {
                entity.ToTable("Message_For_RMFeed");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.DoneDate)
                    .HasColumnName("Done_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.ItemId).HasColumnName("Item_ID");

                entity.Property(e => e.MessageDate)
                    .HasColumnName("Message_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.MessageFrom).HasColumnName("Message_From");

                entity.Property(e => e.MessageStatus).HasColumnName("Message_Status");

                entity.Property(e => e.MessageText)
                    .IsRequired()
                    .HasColumnName("Message_Text");

                entity.Property(e => e.ReadByOrder).HasColumnName("Read_BY_Order");
            });

            modelBuilder.Entity<MessageForSend>(entity =>
            {
                entity.HasKey(e => e.MsgId)
                    .HasName("PK_Message_For_Send");

                entity.ToTable("Message_For_Send");

                entity.Property(e => e.MsgId).HasColumnName("Msg_ID");

                entity.Property(e => e.Message).IsRequired();

                entity.Property(e => e.MessageMenuId).HasColumnName("Message_Menu_ID");

                entity.Property(e => e.MobileNo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.MsgDate)
                    .HasColumnName("Msg_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.MsgStatus).HasColumnName("msg_Status");

                entity.Property(e => e.UserId).HasColumnName("User_ID");
            });

            modelBuilder.Entity<MessageMenu>(entity =>
            {
                entity.Property(e => e.MessageMenuId)
                    .HasColumnName("Message_Menu_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.MessageMenuName)
                    .IsRequired()
                    .HasColumnName("Message_Menu_Name")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<MetalPartDetails>(entity =>
            {
                entity.HasKey(e => e.MepId)
                    .HasName("PK_MetalPart_Details");

                entity.ToTable("MetalPart_Details");

                entity.Property(e => e.MepId)
                    .HasColumnName("MepID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.MepDesc).HasMaxLength(500);

                entity.Property(e => e.MepName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<MonthDetail>(entity =>
            {
                entity.HasKey(e => e.MonthId)
                    .HasName("PK_MonthDetail");

                entity.Property(e => e.MonthId).ValueGeneratedNever();

                entity.Property(e => e.Monthname)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Nature>(entity =>
            {
                entity.HasKey(e => e.Nid)
                    .HasName("PK_Nature");

                entity.Property(e => e.Nid)
                    .HasColumnName("NID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.NatureDesc).HasMaxLength(500);

                entity.Property(e => e.NatureName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<NatureOfGroup>(entity =>
            {
                entity.HasKey(e => e.NatureId)
                    .HasName("PK_NatureOfGroup");

                entity.Property(e => e.NatureId)
                    .HasColumnName("Nature_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.NatureOfGroup1)
                    .IsRequired()
                    .HasColumnName("NatureOfGroup")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<NonRetunableOutPassFitem>(entity =>
            {
                entity.HasKey(e => e.ReturnableId)
                    .HasName("PK_NonRetunableOutPass_FItem");

                entity.ToTable("NonRetunableOutPass_FItem");

                entity.Property(e => e.ReturnableId)
                    .HasColumnName("Returnable_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.IssueTo).HasMaxLength(150);

                entity.Property(e => e.OutPassNo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Sno).HasColumnName("SNo");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<NonReturnableOutPassInvoiceMaster>(entity =>
            {
                entity.HasKey(e => e.NropInvId)
                    .HasName("PK_NonReturnableOutPass_InvoiceMaster");

                entity.ToTable("NonReturnableOutPass_InvoiceMaster");

                entity.Property(e => e.NropInvId)
                    .HasColumnName("NROP_INV_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.NropInvNo)
                    .IsRequired()
                    .HasColumnName("NROP_INV_NO")
                    .HasMaxLength(50);

                entity.Property(e => e.NropInvSno).HasColumnName("NROP_INV_SNo");

                entity.Property(e => e.Nropdate)
                    .HasColumnName("NROPDate")
                    .HasColumnType("datetime");

                entity.Property(e => e.SampleExport).HasColumnName("Sample_Export");

                entity.Property(e => e.SampleExportId).HasColumnName("Sample_Export_ID");

                entity.Property(e => e.SampleExportNo)
                    .IsRequired()
                    .HasColumnName("Sample_Export_No")
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<NropCpMaster>(entity =>
            {
                entity.HasKey(e => e.NropTableId)
                    .HasName("PK_NROP_CP_Master");

                entity.ToTable("NROP_CP_Master");

                entity.Property(e => e.NropTableId)
                    .HasColumnName("NROP_Table_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.NropDate)
                    .HasColumnName("NROP_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.NropId).HasColumnName("NROP_ID");

                entity.Property(e => e.NropNo)
                    .IsRequired()
                    .HasColumnName("NROP_No")
                    .HasMaxLength(50);

                entity.Property(e => e.OutPassBy)
                    .IsRequired()
                    .HasColumnName("OutPass_By")
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_year")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<OrderCancel>(entity =>
            {
                entity.ToTable("Order_Cancel");

                entity.Property(e => e.OrderCancelId)
                    .HasColumnName("Order_Cancel_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.CancelDate)
                    .HasColumnName("Cancel_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.CancelReason)
                    .IsRequired()
                    .HasColumnName("Cancel_Reason");

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.OrderId).HasColumnName("Order_ID");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("User_ID");
            });

            modelBuilder.Entity<OrderMaster>(entity =>
            {
                entity.HasKey(e => e.OrderId)
                    .HasName("PK_Order_Master");

                entity.ToTable("Order_Master");

                entity.Property(e => e.OrderId)
                    .HasColumnName("Order_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.AfterNoOfDays).HasColumnName("After_No_OfDays");

                entity.Property(e => e.CustOrderNo)
                    .IsRequired()
                    .HasColumnName("Cust_Order_No")
                    .HasMaxLength(50);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.DeliveryDate)
                    .HasColumnName("Delivery_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.DeliveryDateChange).HasColumnName("Delivery_Date_Change");

                entity.Property(e => e.DeliveryDateChangeDate)
                    .HasColumnName("Delivery_Date_Change_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.DeliveryDateChangeReason).HasColumnName("Delivery_Date_Change_Reason");

                entity.Property(e => e.EntryModifyDate)
                    .HasColumnName("Entry_ModifyDate")
                    .HasColumnType("datetime");

                entity.Property(e => e.FobCif)
                    .HasColumnName("FOB_CIF")
                    .HasMaxLength(50);

                entity.Property(e => e.IssuedBy).HasColumnName("Issued_By");

                entity.Property(e => e.MaterialChangeComments).HasColumnName("Material_Change_Comments");

                entity.Property(e => e.MaterialRead).HasColumnName("Material_Read");

                entity.Property(e => e.MaterialStatus).HasColumnName("Material_Status");

                entity.Property(e => e.OrderEntryDate).HasColumnType("datetime");

                entity.Property(e => e.OrderNo)
                    .HasColumnName("Order_No")
                    .HasMaxLength(50);

                entity.Property(e => e.OrderReadAfterPoread).HasColumnName("Order_Read_After_PORead");

                entity.Property(e => e.ProdApprovalKeyDate).HasColumnType("datetime");

                entity.Property(e => e.ProdStatrtingKeyDate).HasColumnType("datetime");

                entity.Property(e => e.PurchaseRead).HasColumnName("Purchase_Read");

                entity.Property(e => e.ReasonForModify).HasColumnName("Reason_For_Modify");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.ShipmentApprovlKeyDate).HasColumnType("datetime");

                entity.Property(e => e.SmsBulk).HasColumnName("SMS_BULK");

                entity.Property(e => e.TransportChange).HasColumnName("Transport_Change");

                entity.Property(e => e.TransportChangeDate)
                    .HasColumnName("Transport_Change_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.TransportChangeReason).HasColumnName("Transport_Change_Reason");

                entity.Property(e => e.TransportComment).IsRequired();

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<OrderReminder>(entity =>
            {
                entity.ToTable("Order_Reminder");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.OrderDate)
                    .HasColumnName("Order_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.OrderId).HasColumnName("Order_Id");

                entity.Property(e => e.ReceiveDate)
                    .HasColumnName("Receive_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.ReminderDate)
                    .HasColumnName("Reminder_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.ReminderFor)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("User_Id");
            });

            modelBuilder.Entity<OrderShippment>(entity =>
            {
                entity.HasKey(e => e.ShipId)
                    .HasName("PK_Order_Shippment");

                entity.ToTable("Order_Shippment");

                entity.Property(e => e.ShipId)
                    .HasColumnName("Ship_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.OrderId).HasColumnName("Order_Id");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.ShipDate)
                    .HasColumnName("Ship_Date")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<OutPassMaster>(entity =>
            {
                entity.HasKey(e => e.TableId)
                    .HasName("PK_OutPass_Master");

                entity.ToTable("OutPass_Master");

                entity.Property(e => e.TableId)
                    .HasColumnName("Table_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.OutPassBy)
                    .HasColumnName("OutPass_By")
                    .HasMaxLength(50);

                entity.Property(e => e.OutPassDate)
                    .HasColumnName("OutPass_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.OutPassId).HasColumnName("OutPass_ID");

                entity.Property(e => e.OutPassNo)
                    .HasColumnName("OutPass_No")
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("User_Id");
            });

            modelBuilder.Entity<PanningDetails>(entity =>
            {
                entity.HasKey(e => e.PanningId)
                   .HasName("PK_Panning");

                entity.ToTable("Panning");

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.PanningName)
                    .IsRequired()
                    .HasColumnName("Panning")
                    .HasMaxLength(50);

                entity.Property(e => e.PanningDesc).HasMaxLength(500);

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<PrdPlanDetails>(entity =>
            {
                entity.HasKey(e => e.PrdPlanId)
                    .HasName("PK_Prd_Plan_Details");

                entity.ToTable("Prd_Plan_Details");

                entity.Property(e => e.PrdPlanId)
                    .HasColumnName("PrdPlan_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.ClickDate)
                    .HasColumnName("Click_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.FittingDate)
                    .HasColumnName("Fitting_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.JobCardId).HasColumnName("JobCard_Id");

                entity.Property(e => e.LeatherDate)
                    .HasColumnName("Leather_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.PlanPreparedBy)
                    .IsRequired()
                    .HasColumnName("Plan_Prepared_By")
                    .HasMaxLength(50);

                entity.Property(e => e.PlanRemark)
                    .HasColumnName("Plan_Remark")
                    .HasMaxLength(250);

                entity.Property(e => e.PrdPlanDate)
                    .HasColumnName("PrdPlan_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.ReceiveDate)
                    .HasColumnName("Receive_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SampleDate)
                    .HasColumnName("Sample_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.SkivingDate)
                    .HasColumnName("Skiving_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SoId).HasColumnName("SO_Id");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<PriceQuote>(entity =>
            {
                entity.Property(e => e.PriceQuoteId)
                    .HasColumnName("PriceQuoteID")
                    .ValueGeneratedNever();

                entity.Property(e => e.AirCfa)
                    .HasColumnName("AIR_CFA")
                    .HasMaxLength(50);

                entity.Property(e => e.BrandId).HasColumnName("Brand_Id");

                entity.Property(e => e.ConversionRate).HasColumnType("money");

                entity.Property(e => e.Currency).HasMaxLength(50);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.FitemId).HasColumnName("Fitem_Id");

                entity.Property(e => e.FobCif)
                    .HasColumnName("FOB_CIF")
                    .HasMaxLength(50);

                entity.Property(e => e.PrinceRange)
                    .HasColumnName("Prince_Range")
                    .HasMaxLength(50);

                entity.Property(e => e.QuatePrice)
                    .HasColumnName("Quate_Price")
                    .HasColumnType("money");
            });

            modelBuilder.Entity<PurchaseVoucherMaster>(entity =>
            {
                entity.HasKey(e => e.PVoucherId)
                    .HasName("PK_PurchaseVoucher_Master");

                entity.ToTable("PurchaseVoucher_Master");

                entity.Property(e => e.PVoucherId)
                    .HasColumnName("P_Voucher_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.Billno).HasMaxLength(50);

                entity.Property(e => e.PVoucherDate)
                    .HasColumnName("P_Voucher_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.PVoucherSid).HasColumnName("P_Voucher_SId");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Sid).HasColumnName("SID");

                entity.Property(e => e.SipOrDirect).HasColumnName("SIP_or_Direct");

                entity.Property(e => e.TaxTotal).HasColumnName("Tax_Total");

                entity.Property(e => e.UserId).HasColumnName("User_Id");

                entity.Property(e => e.VoucherAmt).HasColumnName("Voucher_Amt");
            });

            modelBuilder.Entity<QcInProcess>(entity =>
            {
                entity.HasKey(e => e.QcProcessId)
                    .HasName("PK_QC_In_Process");

                entity.ToTable("QC_In_Process");

                entity.Property(e => e.QcProcessId)
                    .HasColumnName("Qc_Process_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.ItemId).HasColumnName("Item_Id");

                entity.Property(e => e.PlanId).HasColumnName("Plan_Id");

                entity.Property(e => e.QcDate)
                    .HasColumnName("Qc_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.Remarks).IsRequired();

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("User_ID");
            });

            modelBuilder.Entity<ReadymadeReceiving>(entity =>
            {
                entity.HasKey(e => e.ReceiveId)
                    .HasName("PK_ReadymadeReceiving");

                entity.Property(e => e.ReceiveId)
                    .HasColumnName("ReceiveID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.PlanId).HasColumnName("Plan_Id");

                entity.Property(e => e.ReadymadeOrJobwork).HasColumnName("Readymade_Or_Jobwork");

                entity.Property(e => e.ReceiveBy)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.ReceiveDate).HasColumnType("datetime");

                entity.Property(e => e.ReceiveNo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.ReceiveSno).HasColumnName("ReceiveSNo");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(20);

                entity.Property(e => e.SipDate)
                    .HasColumnName("SIP_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SipQty).HasColumnName("SIP_Qty");

                entity.Property(e => e.SipStatus).HasColumnName("SIP_Status");

                entity.Property(e => e.SipUser).HasColumnName("SIP_User");

                entity.Property(e => e.SubWpId).HasColumnName("SubWP_ID");
            });

            modelBuilder.Entity<ReciptsFromBuyerMaster>(entity =>
            {
                entity.HasKey(e => e.ReciptsId)
                    .HasName("PK_ReciptsFromBuyer_Master");

                entity.ToTable("ReciptsFromBuyer_Master");

                entity.Property(e => e.ReciptsId)
                    .HasColumnName("Recipts_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.AwbNo)
                    .HasColumnName("Awb_No")
                    .HasMaxLength(50);

                entity.Property(e => e.BuyerId).HasColumnName("Buyer_ID");

                entity.Property(e => e.CourierId).HasColumnName("Courier_Id");

                entity.Property(e => e.MadiatorId).HasColumnName("Madiator_ID");

                entity.Property(e => e.ReciptsDate)
                    .HasColumnName("Recipts_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.ReciptsNo).HasColumnName("Recipts_No");

                entity.Property(e => e.ReciptsNo1)
                    .HasColumnName("ReciptsNo")
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("User_ID");
            });

            modelBuilder.Entity<RitemMaster>(entity =>
            {
                entity.HasKey(e => e.RitemId).HasName("PK_RItem_Master");

                entity.ToTable("RItem_Master");

                entity.Property(e => e.RitemId).HasColumnName("RItem_Id").ValueGeneratedNever();

                entity.Property(e => e.ActualCostPrice);

                entity.Property(e => e.ActualCostUnit).HasMaxLength(50);

                entity.Property(e => e.ActualPunit).HasColumnName("ActualPUnit").HasMaxLength(50);

                entity.Property(e => e.ActualPurPrice);

                entity.Property(e => e.Adhesive).HasMaxLength(50);

                entity.Property(e => e.AverageArea).HasMaxLength(50);

                entity.Property(e => e.Base).HasMaxLength(50);

                entity.Property(e => e.BomWasPercent).HasColumnName("BOM_WAS_Percent");

                entity.Property(e => e.Cartoon).HasMaxLength(50);

                entity.Property(e => e.Cloth).HasMaxLength(50);

                entity.Property(e => e.Code).IsRequired().HasMaxLength(50);

                entity.Property(e => e.ColorFast).HasMaxLength(6);

                entity.Property(e => e.Colour).HasMaxLength(50);

                entity.Property(e => e.CostPrice);

                entity.Property(e => e.CostUnit).HasMaxLength(50);

                entity.Property(e => e.Design).HasMaxLength(50);

                entity.Property(e => e.Diameter).HasMaxLength(50);

                entity.Property(e => e.Dim1).HasMaxLength(50);

                entity.Property(e => e.Dim2).HasMaxLength(50);

                entity.Property(e => e.Dnsity).HasMaxLength(50);

                entity.Property(e => e.DyedSpe).HasMaxLength(50);

                entity.Property(e => e.EuNorms).HasMaxLength(50);

                entity.Property(e => e.Finish).HasMaxLength(50);

                entity.Property(e => e.FullName).HasColumnName("Full_Name");

                entity.Property(e => e.ItOrCat).HasColumnName("It_OR_Cat");

                entity.Property(e => e.MaxStock).HasColumnName("Max_Stock");

                entity.Property(e => e.MaxWastage).HasColumnName("Max_Wastage");

                entity.Property(e => e.Metal).HasMaxLength(50);

                entity.Property(e => e.MinStock).HasColumnName("Min_Stock");

                entity.Property(e => e.MonthYear).HasColumnName("Month_Year");

                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);

                entity.Property(e => e.NickleFree).HasMaxLength(50);

                entity.Property(e => e.OpStock).HasColumnName("Op_Stock");

                entity.Property(e => e.PanningWay).HasMaxLength(50);

                entity.Property(e => e.PickThickness).HasMaxLength(50);

                entity.Property(e => e.PucrhasePrice);

                entity.Property(e => e.Punit).HasColumnName("PUnit").HasMaxLength(50);

                entity.Property(e => e.PurchaseType).HasColumnName("Purchase_Type").HasMaxLength(50);

                entity.Property(e => e.Quality).HasMaxLength(50);

                entity.Property(e => e.RmCode).HasColumnName("RM_Code");

                entity.Property(e => e.Selection).HasMaxLength(50);

                entity.Property(e => e.SessionYear).HasColumnName("Session_year").HasMaxLength(20);

                entity.Property(e => e.Shape).HasMaxLength(50);

                entity.Property(e => e.SizeName).HasMaxLength(50);

                entity.Property(e => e.Stone).HasMaxLength(50);

                entity.Property(e => e.StrenthTest).HasMaxLength(50);

                entity.Property(e => e.Stucture).HasMaxLength(50);

                entity.Property(e => e.SuppCode).HasMaxLength(50);

                entity.Property(e => e.Thickness).HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("UserID");

                entity.Property(e => e.Was).HasColumnName("WAS");

                entity.Property(e => e.Washable).HasMaxLength(50);

                entity.Property(e => e.WireSize).HasMaxLength(50);
            });

            modelBuilder.Entity<RMCategory>(entity =>
            {
                entity.HasKey(e => e.CategoryID).HasName("PK_RMCategory");
                entity.Property(e => e.CategoryID).HasColumnName("CategoryID").ValueGeneratedNever();
                entity.Property(e => e.CategoryName).HasMaxLength(100);
                entity.Property(e => e.ShortCode).HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(500);
            });
          
            modelBuilder.Entity<RMSubCategory>(entity =>
            {
                entity.HasKey(e => e.SubCategoryID).HasName("PK_RMSubCategory");
                entity.Property(e => e.SubCategoryID).HasColumnName("SubCategoryID").ValueGeneratedNever();
                entity.Property(e => e.SubCategoryName).HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.CategoryID).HasColumnName("CategoryID");
            });
            modelBuilder.Entity<TblRMLeadTimeSetUp>(entity =>
            {
                entity.HasKey(e => e.RMLeadTimeSetupId);
            });
            modelBuilder.Entity<ViewCategoryWiseLeadTimeSetUp>().HasNoKey();
            modelBuilder.Entity<ViewRMWiseLeadTimeSetUp>().HasNoKey();
            modelBuilder.Entity<ShapeDetails>(entity =>
            {
                entity.HasKey(e => e.ShapeId)
                   .HasName("PK_Shape");

                entity.ToTable("Shape");

                entity.Property(e => e.ShapeId)
                    .HasColumnName("ShapeID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.ShapeName)
                    .IsRequired()
                    .HasColumnName("Shape")
                    .HasMaxLength(50);

                entity.Property(e => e.ShapeDesc).HasMaxLength(500);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<SipMaster>(entity =>
            {
                entity.HasKey(e => e.SipId)
                    .HasName("PK_SIP_Master");

                entity.ToTable("SIP_Master");

                entity.Property(e => e.SipId)
                    .HasColumnName("SIP_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.Gipno)
                    .IsRequired()
                    .HasColumnName("GIPNo")
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.SipBy)
                    .IsRequired()
                    .HasColumnName("SIP_By")
                    .HasMaxLength(50);

                entity.Property(e => e.SipDate)
                    .HasColumnName("SIP_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SipNo)
                    .IsRequired()
                    .HasColumnName("SIP_No")
                    .HasMaxLength(50);

                entity.Property(e => e.SipRemark).HasColumnName("SIP_Remark");

                entity.Property(e => e.UserId).HasColumnName("User_Id");
            });

            modelBuilder.Entity<SizeDetails>(entity =>
            {
                entity.HasKey(e => e.SizeId)
                    .HasName("PK_Size");

                entity.Property(e => e.SizeId)
                    .HasColumnName("SizeID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.SizeDesc).HasMaxLength(500);

                entity.Property(e => e.SizeName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<SkiveingDetails>(entity =>
            {
                entity.HasKey(e => e.SkiveId)
                    .HasName("PK_Skiveing_Details");

                entity.ToTable("Skiveing_Details");

                entity.Property(e => e.SkiveId)
                    .HasColumnName("Skive_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.JobCardId).HasColumnName("JobCard_Id");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.SkiveDescrpt)
                    .HasColumnName("Skive_Descrpt")
                    .HasMaxLength(150);

                entity.Property(e => e.SkiveEnd)
                    .HasColumnName("Skive_End")
                    .HasColumnType("datetime");

                entity.Property(e => e.SkiveRate)
                    .HasColumnName("Skive_Rate")
                    .HasColumnType("money");

                entity.Property(e => e.SkiveStart)
                    .HasColumnName("Skive_Start")
                    .HasColumnType("datetime");

                entity.Property(e => e.SoId).HasColumnName("SO_Id");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<SkivingMaster>(entity =>
            {
                entity.HasKey(e => e.SkivingTid)
                    .HasName("PK_Skiving_Master");

                entity.ToTable("Skiving_Master");

                entity.Property(e => e.SkivingTid)
                    .HasColumnName("Skiving_TID")
                    .ValueGeneratedNever();

                entity.Property(e => e.Comments).HasMaxLength(150);

                entity.Property(e => e.PlanId).HasColumnName("Plan_Id");

                entity.Property(e => e.QcOnProcess).HasColumnName("Qc_On_Process");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.SkivingDate)
                    .HasColumnName("Skiving_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SkivingId).HasColumnName("Skiving_ID");

                entity.Property(e => e.SkivingNo)
                    .IsRequired()
                    .HasColumnName("Skiving_NO")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("User_ID");
            });

            modelBuilder.Entity<SplittingMaster>(entity =>
            {
                entity.HasKey(e => e.SplittingTid)
                    .HasName("PK_Splitting_Master");

                entity.ToTable("Splitting_Master");

                entity.Property(e => e.SplittingTid)
                    .HasColumnName("Splitting_TID")
                    .ValueGeneratedNever();

                entity.Property(e => e.Comments).HasMaxLength(150);

                entity.Property(e => e.PlanId).HasColumnName("Plan_Id");

                entity.Property(e => e.QcOnProcess).HasColumnName("Qc_On_Process");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.SplittingDate)
                    .HasColumnName("Splitting_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SplittingId).HasColumnName("Splitting_ID");

                entity.Property(e => e.SplittingNo)
                    .IsRequired()
                    .HasColumnName("Splitting_NO")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("User_ID");
            });

            modelBuilder.Entity<Staff>(entity =>
            {
                entity.Property(e => e.StaffId)
                    .HasColumnName("Staff_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.StaffName)
                    .IsRequired()
                    .HasColumnName("STaff_Name")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Stone>(entity =>
            {
                entity.HasKey(e => e.Sid)
                    .HasName("PK_STONE");

                entity.ToTable("STONE");

                entity.Property(e => e.Sid)
                    .HasColumnName("SID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_Year")
                    .HasMaxLength(20);

                entity.Property(e => e.StoneDesc).HasMaxLength(500);

                entity.Property(e => e.StoneName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<StoreKeepingRmchangeMaster>(entity =>
            {
                entity.HasKey(e => e.SkRmChangeId)
                    .HasName("PK_StoreKeeping_RMChange_Master");

                entity.ToTable("StoreKeeping_RMChange_Master");

                entity.Property(e => e.SkRmChangeId)
                    .HasColumnName("SK_RM_Change_ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.InpassTableId).HasColumnName("INPassTable_ID");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(20);

                entity.Property(e => e.SkBy)
                    .IsRequired()
                    .HasColumnName("SK_By")
                    .HasMaxLength(50);

                entity.Property(e => e.SkRemark)
                    .HasColumnName("SK_Remark")
                    .HasMaxLength(150);

                entity.Property(e => e.SkRmChangeDate)
                    .HasColumnName("SK_RM_Change_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<StructureDetails>(entity =>
            {
                entity.HasKey(e => e.Tsid)
                    .HasName("PK_Structure");

                entity.ToTable("Structure");

                entity.Property(e => e.Tsid)
                    .HasColumnName("TSID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.Tsdesc)
                    .HasColumnName("TSDesc")
                    .HasMaxLength(500);

                entity.Property(e => e.Tsname)
                    .IsRequired()
                    .HasColumnName("TSName")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<SelectionDetails>(entity =>
            {
                entity.HasKey(e => e.SelectionID)
                    .HasName("PK_Selection");

                entity.ToTable("Selection");

                entity.Property(e => e.SelectionID)
                    .HasColumnName("SelectionID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.SelectionDesc)
                    .HasColumnName("SelectionDesc")
                    .HasMaxLength(500);

                entity.Property(e => e.Selection)
                    .IsRequired()
                    .HasColumnName("Selection")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<SupervisorDetails>(entity =>
            {
                entity.ToTable("Supervisor_Details");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.ContrOrSuper).HasColumnName("Contr_or_Super");

                entity.Property(e => e.Description).HasMaxLength(100);

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("name")
                    .HasMaxLength(50);

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<TempTable>(entity =>
            {
                entity.HasKey(e => e.EmpId)
                    .HasName("PK_Temp_Table_1");

                entity.ToTable("Temp_Table");

                entity.Property(e => e.EmpId)
                    .HasColumnName("Emp_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.AddressOffice)
                    .IsRequired()
                    .HasColumnName("Address_office");

                entity.Property(e => e.Advance).HasColumnType("money");

                entity.Property(e => e.Basic).HasColumnType("money");

                entity.Property(e => e.Cl)
                    .HasColumnName("CL")
                    .HasMaxLength(4);

                entity.Property(e => e.Cname)
                    .IsRequired()
                    .HasColumnName("CName")
                    .HasMaxLength(50);

                entity.Property(e => e.Convey).HasColumnType("money");

                entity.Property(e => e.Dept)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Designation).HasMaxLength(30);

                entity.Property(e => e.El)
                    .HasColumnName("EL")
                    .HasMaxLength(4);

                entity.Property(e => e.EmpCode).HasColumnName("Emp_Code");

                entity.Property(e => e.EmpFname)
                    .HasColumnName("Emp_Fname")
                    .HasMaxLength(50);

                entity.Property(e => e.EmpName)
                    .HasColumnName("Emp_Name")
                    .HasMaxLength(50);

                entity.Property(e => e.Esi)
                    .HasColumnName("ESI")
                    .HasColumnType("money");

                entity.Property(e => e.GraTotal)
                    .HasColumnName("Gra_Total")
                    .HasColumnType("money");

                entity.Property(e => e.Hra)
                    .HasColumnName("HRA")
                    .HasColumnType("money");

                entity.Property(e => e.Ltc)
                    .HasColumnName("LTC")
                    .HasMaxLength(4);

                entity.Property(e => e.Medical).HasColumnType("money");

                entity.Property(e => e.Month)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.NetSalary).HasColumnType("money");

                entity.Property(e => e.OtherLeave)
                    .HasColumnName("other_leave")
                    .HasMaxLength(4);

                entity.Property(e => e.PDays).HasColumnName("P_days");

                entity.Property(e => e.Pf)
                    .HasColumnName("PF")
                    .HasColumnType("money");

                entity.Property(e => e.PfNo)
                    .HasColumnName("Pf_no")
                    .HasMaxLength(20);

                entity.Property(e => e.RoundOff)
                    .HasColumnName("Round_off")
                    .HasColumnType("money");

                entity.Property(e => e.Salary)
                    .HasColumnName("salary")
                    .HasColumnType("money");

                entity.Property(e => e.Special).HasColumnType("money");

                entity.Property(e => e.Suspence).HasColumnType("money");

                entity.Property(e => e.Tds)
                    .HasColumnName("TDS")
                    .HasColumnType("money");

                entity.Property(e => e.Trp)
                    .HasColumnName("TRP")
                    .HasColumnType("money");

                entity.Property(e => e.Year)
                    .IsRequired()
                    .HasMaxLength(10);
            });

            modelBuilder.Entity<ThicknessDetails>(entity =>
            {
                entity.HasKey(e => e.Thid)
                    .HasName("PK_Thickness");

                entity.ToTable("Thickness");

                entity.Property(e => e.Thid)
                    .HasColumnName("THID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.Thdesc)
                    .HasColumnName("THDesc")
                    .HasMaxLength(500);

                entity.Property(e => e.Thname)
                    .IsRequired()
                    .HasColumnName("THName")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<TransportDetails>(entity =>
            {
                entity.HasKey(e => e.TransportId)
                    .HasName("PK_Transport_Details");

                entity.ToTable("Transport_Details");

                entity.Property(e => e.TransportId)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.TranportName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.TransportDesc)
                    .HasMaxLength(100);

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasMaxLength(20);

                entity.Property(e => e.UserId);
            });

            modelBuilder.Entity<TypeOfColourDetails>(entity =>
            {
                entity.HasKey(e => e.TypeOfColourId)
                    .HasName("PK_TypeOfColour_Details");

                entity.ToTable("TypeOfColour_Details");

                entity.Property(e => e.TypeOfColourId)
                    .HasColumnName("TypeOfColourID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.TypeOfColour)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.TypeOfColourDesc).HasMaxLength(100);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<UnitDetails>(entity =>
            {
                entity.HasKey(e => e.Uid)
                    .HasName("PK_Unit_Details");

                entity.ToTable("Unit_Details");

                entity.Property(e => e.Uid)
                    .HasColumnName("UID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.Udesc)
                    .HasColumnName("UDesc")
                    .HasMaxLength(150);

                entity.Property(e => e.Uname)
                    .IsRequired()
                    .HasColumnName("UName")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("UserID");

                entity.Property(e => e.Usname)
                    .IsRequired()
                    .HasColumnName("USName")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<WaxingMaster>(entity =>
            {
                entity.HasKey(e => e.WaxingTid)
                    .HasName("PK_Waxing_Master");

                entity.ToTable("Waxing_Master");

                entity.Property(e => e.WaxingTid)
                    .HasColumnName("Waxing_TID")
                    .ValueGeneratedNever();

                entity.Property(e => e.Comments).HasMaxLength(150);

                entity.Property(e => e.PlanId).HasColumnName("Plan_Id");

                entity.Property(e => e.QcOnProcess).HasColumnName("Qc_On_Process");

                entity.Property(e => e.SessionYear)
                    .IsRequired()
                    .HasColumnName("Session_Year")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("User_ID");

                entity.Property(e => e.WaxingDate)
                    .HasColumnName("Waxing_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.WaxingId).HasColumnName("Waxing_ID");

                entity.Property(e => e.WaxingNo)
                    .IsRequired()
                    .HasColumnName("Waxing_NO")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<WeekDays>(entity =>
            {
                entity.ToTable("Week_Days");

                entity.Property(e => e.WeekDaysId)
                    .HasColumnName("Week_DaysId")
                    .ValueGeneratedNever();

                entity.Property(e => e.Comment).HasMaxLength(250);

                entity.Property(e => e.EndDate)
                    .HasColumnName("End_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.NoOfDays).HasColumnName("No_Of_Days");

                entity.Property(e => e.StartDate)
                    .HasColumnName("Start_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.WeekId).HasColumnName("Week_Id");
            });

            modelBuilder.Entity<WeekNumber>(entity =>
            {
                entity.HasKey(e => e.WeekId)
                    .HasName("PK_WeekNumber");

                entity.Property(e => e.WeekId)
                    .HasColumnName("Week_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.WeekName)
                    .HasColumnName("Week_Name")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<AdhesiveDetails>(entity =>
            {
                entity.HasKey(e => e.ADID).HasName("PK_Adhesive_details");

                entity.ToTable("Adhesive_details");
                entity.Property(e => e.ADName);
                entity.Property(e => e.Description);
                entity.Property(e => e.Date).HasColumnType("datetime"); ;
                entity.Property(e => e.session_year);
                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<CurrencyDetails>(entity =>
            {
                entity.HasKey(e => e.Cid)
                    .HasName("PK_Currency_Details");

                entity.ToTable("Currency_Details");

                entity.Property(e => e.Cid)
                    .IsRequired()
                    .HasColumnName("CID")
                    .ValueGeneratedNever();

                entity.Property(e => e.Cname)
                    .IsRequired()
                    .HasColumnName("CName")
                    .HasMaxLength(50);

                entity.Property(e => e.Csname)
                    .IsRequired()
                    .HasColumnName("CSName")
                    .HasMaxLength(50);

                entity.Property(e => e.Crate)
                    .IsRequired()
                    .HasColumnName("CRate");

                entity.Property(e => e.EntryDate).HasColumnType("datetime")
                    .HasColumnName("Entry_Date");


                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<CurrencyHistoryDetails>(entity =>
            {
                entity.HasKey(e => e.CurrencyHistoryId).HasName("PK_CurrencyHistoryDetails");
                entity.Property(e => e.CID);
                entity.Property(e => e.ChangeDate);
                entity.Property(e => e.PreviousPrice);
                entity.Property(e => e.ChangePrice);
                entity.Property(e => e.UserId);
                entity.Property(e => e.CurrencyHistoryId)
                .IsRequired()
                .ValueGeneratedNever();
                entity.HasOne(d => d.CurrencyDetails)
                   .WithMany(p => p.CurrencyHistoryDetails)
                   .HasForeignKey(d => d.CID);
            });

            modelBuilder.Entity<TrimmingDetails>(entity =>
            {
                entity.HasKey(e => e.TrimmingId)
                    .HasName("PK_Trimming_Details");

                entity.ToTable("Trimming_Details");

                entity.Property(e => e.TrimmingId)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.TrimmingName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.TrimmingDesc)
                    .HasMaxLength(100);

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasMaxLength(20);

                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<EmbossmentDetails>(entity =>
            {
                entity.HasKey(e => e.EmbossmentId)
                    .HasName("PK_Embossment_Details");

                entity.ToTable("Embossment_Details");

                entity.Property(e => e.EmbossmentId)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.EmbossmentName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.EmbossmentDesc)
                    .HasMaxLength(100);

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasMaxLength(20);

                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<WaxDetails>(entity =>
            {
                entity.HasKey(e => e.WaxID)
                    .HasName("PK_WAX");

                entity.ToTable("WAX");

                entity.Property(e => e.WaxID)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.WaxName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.WaxDesc)
                    .HasMaxLength(100);

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasMaxLength(20);

                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<BackingDetails>(entity =>
            {
                entity.HasKey(e => e.BackingId)
                    .HasName("PK_Backing_Details");

                entity.ToTable("Backing_Details");

                entity.Property(e => e.BackingId)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.BackingName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.BackingDesc)
                    .HasMaxLength(100);

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasMaxLength(20);

                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<QualityDetails>(entity =>
            {
                entity.HasKey(e => e.QualityId)
                    .HasName("PK_Quality_Details");

                entity.ToTable("Quality_Details");

                entity.Property(e => e.QualityId)
                    .HasColumnName("QualityId")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("EntryDate")
                    .HasColumnType("datetime");

                entity.Property(e => e.QualityDesc).HasMaxLength(100);

                entity.Property(e => e.QualityName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Sessionyear)
                    .HasColumnName("Sessionyear")
                    .HasMaxLength(20);
                entity.Property(e => e.UserID).HasColumnName("UserID");
            });

            modelBuilder.Entity<QuickTestDetails>(entity =>
            {
                entity.HasKey(e => e.ID)
                    .HasName("PK_QuickTest");
                entity.ToTable("QuickTest");

                entity.Property(e => e.ID)
                    .HasColumnName("ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.TestName)
                    .HasColumnName("TestName")
                    .HasMaxLength(200);

                entity.Property(e => e.MasterBelongTo).HasColumnName("MasterBelongTo");
            });

            modelBuilder.Entity<LiningDetails>(entity =>
            {
                entity.HasKey(e => e.LiningID)
                    .HasName("PK_Lining_Details");

                entity.ToTable("Lining_Details");

                entity.Property(e => e.LiningID)
                    .HasColumnName("LiningID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("EntryDate")
                    .HasColumnType("datetime");

                entity.Property(e => e.LiningDesc).HasMaxLength(100);

                entity.Property(e => e.LiningName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Sessionyear)
                    .HasColumnName("Sessionyear")
                    .HasMaxLength(20);
                entity.Property(e => e.UserID).HasColumnName("UserID");
            });

            modelBuilder.Entity<WashDetails>(entity =>
            {
                entity.HasKey(e => e.WashID)
                    .HasName("PK_Wash");

                entity.ToTable("Wash");

                entity.Property(e => e.WashID)
                    .HasColumnName("WashID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("EntryDate")
                    .HasColumnType("datetime");

                entity.Property(e => e.Description).HasMaxLength(100);

                entity.Property(e => e.Wash)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Sessionyear)
                    .HasColumnName("Sessionyear")
                    .HasMaxLength(20);
                entity.Property(e => e.UserID).HasColumnName("UserID");
            });

            modelBuilder.Entity<StitchingDetails>(entity =>
            {
                entity.HasKey(e => e.StitchingId)
                    .HasName("PK_Stitching_Details");

                entity.ToTable("Stitching_Details");

                entity.Property(e => e.StitchingId)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.StitchingName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.StitchingDesc)
                    .HasMaxLength(100);

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasMaxLength(20);

                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<GroupDetails>(entity =>
            {
                entity.HasKey(e => e.GroupId)
                    .HasName("PK_GroupMaster");

                entity.ToTable("GroupMaster");

                entity.Property(e => e.GroupId)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.GroupName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.GroupDesc)
                    .HasMaxLength(100);

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasMaxLength(20);

                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<DesignerDetails>(entity =>
            {
                entity.HasKey(e => e.DesignerId)
                    .HasName("PK_Designer_Details");

                entity.ToTable("Designer_Details");

                entity.Property(e => e.DesignerId)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.DesignerName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.DesignerDesc)
                    .HasMaxLength(100);

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasMaxLength(20);

                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<CountryDetails>(entity =>
            {
                entity.HasKey(e => e.CountryId)
                    .HasName("PK_Country_Details");

                entity.ToTable("Country_Details");

                entity.Property(e => e.CountryId)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.CountryName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.EntryDate)
                            .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasMaxLength(20);

                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<StateDetails>(entity =>
            {
                entity.HasKey(e => e.StateId)
                    .HasName("PK_State_Details");

                entity.ToTable("State_Details");

                entity.Property(e => e.StateId)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.StateName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.StateCode)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.CountryId)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                      .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasMaxLength(20);

                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<CityDetails>(entity =>
            {
                entity.HasKey(e => e.CityId)
                    .HasName("PK_City_Details");

                entity.ToTable("City_Details");

                entity.Property(e => e.CityId)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.CityName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.StateId)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasMaxLength(20);

                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<SupplierDetails>(entity =>
            {
                entity.HasKey(e => e.SupplierId)
                    .HasName("PK_SupplierDetails");

                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.SupplierId)
                    .IsRequired()
                    .ValueGeneratedNever();
            });

            modelBuilder.Entity<ConsigneeDetails>(entity =>
            {
                entity.HasKey(e => e.ConsigneeId)
                    .HasName("PK_Consignee_Details");

                entity.ToTable("Consignee_Details");

                entity.Property(e => e.ConsigneeId)
                    .ValueGeneratedNever();

                entity.Property(e => e.ConsigneeCode)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.ConsigneeName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.ConsigneeAddress)
                    .IsRequired();

                entity.Property(e => e.CountryId);

                entity.Property(e => e.StateId);

                entity.Property(e => e.CityId);

                entity.Property(e => e.ConsigneePin)
                    .HasMaxLength(6);

                entity.Property(e => e.ConsigneeEmail);

                entity.Property(e => e.ConsigneeMobile)
                    .HasMaxLength(15);

                entity.Property(e => e.ConsigneePhone)
                    .HasMaxLength(15);

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasMaxLength(20);

                entity.Property(e => e.UserId);

            });

            modelBuilder.Entity<ProductCategoryDetails>(entity =>
            {
                entity.HasKey(e => e.ProductCategoryID).HasName("PK_ProductCategory");
                entity.ToTable("ProductCategory");
                entity.Property(e => e.ProductCategoryID).ValueGeneratedNever();
                entity.Property(e => e.ProductCategoryName);
                entity.Property(e => e.ProductShortCode);
                entity.Property(e => e.ProductStartWith);
                entity.Property(e => e.Description);
                entity.Property(e => e.SessionYear);
                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<ProductSubCategoryDetails>(entity =>
            {
                entity.HasKey(e => e.ProductSubCategoryID).HasName("PK_ProductSubCategory");
                entity.ToTable("ProductSubCategory");
                entity.Property(e => e.ProductSubCategoryID).ValueGeneratedNever();
                entity.Property(e => e.ProductCategoryID);
                entity.Property(e => e.ProductSubCategoryName);
                entity.Property(e => e.Description);
                entity.Property(e => e.SessionYear);
                entity.Property(e => e.UserID);
                entity.Property(e => e.ProductShortCode);
                entity.Property(e => e.ProductStartWith);
            });

            modelBuilder.Entity<StickerDetials>(entity =>
            {
                entity.HasKey(e => e.StickerID).HasName("PK_StickerDetials");
                entity.ToTable("StickerDetials");
                entity.Property(e => e.StickerID).ValueGeneratedNever();
                entity.Property(e => e.BuyerId);
                entity.Property(e => e.StickerName);
                entity.Property(e => e.Description);
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.Sessionyear);
                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<CareLabelDetails>(entity =>
            {
                entity.HasKey(e => e.CareLabelID).HasName("PK_CareLabelDetails");
                entity.ToTable("CareLabelDetails");
                entity.Property(e => e.BuyerId);
                entity.Property(e => e.CareLabelID).ValueGeneratedNever();
                entity.Property(e => e.CareLabelLName);
                entity.Property(e => e.Description);
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.SessionYear);
                entity.Property(e => e.UserID);
            });

            modelBuilder.Entity<HandTagDetails>(entity =>
            {
                entity.HasKey(e => e.HandTagID)
                    .HasName("PK_HandTagDetails");
                entity.ToTable("HandTagDetails");
                entity.Property(e => e.BuyerId);
                entity.Property(e => e.HandTagID).ValueGeneratedNever();
                entity.Property(e => e.HandTagName);
                entity.Property(e => e.Description);
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.SessionYear);
                entity.Property(e => e.UserID);
            });

            //modelBuilder.Entity<BuyerDetails>(entity =>
            //{
            //    entity.HasKey(e => e.BuyerId)
            //        .HasName("PK_BuyerDetails");
            //    entity.Property(e => e.EntryDate).HasColumnType("datetime");
            //    entity.Property(e => e.BuyerId)
            //        .IsRequired()
            //        .ValueGeneratedNever();

            //});

            modelBuilder.Entity<WidthDetails>(entity =>
            {
                entity.HasKey(e => e.WidthId)
                    .HasName("PK_WidthDetails");
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.WidthId)
                    .IsRequired()
                    .ValueGeneratedNever();
            });

            modelBuilder.Entity<GSMDetails>(entity =>
            {
                entity.HasKey(e => e.GSMId)
                    .HasName("PK_GSMDetails");
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.GSMId)
                    .IsRequired()
                    .ValueGeneratedNever();
            });

            modelBuilder.Entity<BrandDetails>(entity =>
            {
                entity.HasKey(e => e.BrandId)
                    .HasName("PK_BrandDetails");

                entity.Property(e => e.BrandId)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<IssuedByDetails>(entity =>
            {
                entity.HasKey(e => e.IssuedById)
                    .HasName("PK_IssuedByDetails");

                entity.Property(e => e.IssuedById)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<LabelDetails>(entity =>
            {
                entity.HasKey(e => e.LabelId)
                    .HasName("PK_LabelDetails");

                entity.Property(e => e.LabelId)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<ProductSizeDetails>(entity =>
            {
                entity.HasKey(e => e.ProductSizeId)
                    .HasName("PK_ProductSizeDetails");

                entity.Property(e => e.ProductSizeId)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<RackMaster>(entity =>
            {
                entity.HasKey(e => e.RackId)
                    .HasName("PK_RackMaster");

                entity.Property(e => e.RackId)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TreatmentDetails>(entity =>
            {
                entity.HasKey(e => e.TreatmentId)
                    .HasName("PK_TreatmentDetails");

                entity.Property(e => e.TreatmentId)
                    .IsRequired()
                    .ValueGeneratedNever();
            });

            modelBuilder.Entity<ProductDetails>(entity =>
            {
                entity.HasKey(e => e.FitemId)
                    .HasName("PK_ProductDetails");

                entity.Property(e => e.FitemId)
                    .ValueGeneratedNever();
                entity.Property(e => e.CreatedDate).HasColumnType("datetime");
                entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
                entity.Property(e => e.ActualDispatchDate).HasColumnType("datetime");
                entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
                entity.Property(e => e.PartyDate).HasColumnType("datetime");
            });
            modelBuilder.Entity<TblMasterCodeRM>(entity =>
            {
                entity.HasKey(e => e.MasterCodeRMId);
            });
            modelBuilder.Entity<ViewMasterCodeRMList>(entity =>
            {
                entity.HasKey(e => e.MasterCode);
            });
            //modelBuilder.Entity<ProductMultipleColor>(entity =>
            //{
            //    entity.HasKey(e => e.ProductMultipleColorId)
            //        .HasName("PK_ProductMultipleColor");

            //    entity.Property(e => e.ProductMultipleColorId).ValueGeneratedNever();

            //    entity.HasOne(d => d.ProductDetails)
            //        .WithMany(p => p.ProductMultipleColor)
            //        .HasForeignKey(d => d.FitemId);
            //});

            //modelBuilder.Entity<ProductMultipleSize>(entity =>
            //{
            //    entity.HasKey(e => e.ProductMultipleSizeId)
            //        .HasName("PK_ProductMultipleSize");

            //    entity.Property(e => e.ProductMultipleSizeId).ValueGeneratedNever();

            //    entity.HasOne(d => d.ProductDetails)
            //        .WithMany(p => p.ProductMultipleSize)
            //        .HasForeignKey(d => d.FitemId);
            //});

            //modelBuilder.Entity<ProductProcess>(entity =>
            //{
            //    entity.HasKey(e => e.ProductProcessID)
            //        .HasName("PK_ProductProcess");

            //    entity.Property(e => e.ProductProcessID).ValueGeneratedNever();

            //    entity.HasOne(d => d.ProductDetails)
            //        .WithMany(p => p.ProductProcess)
            //        .HasForeignKey(d => d.FitemId);
            //    entity.Property(e => e.EntryDate).HasColumnType("datetime");
            //});

            modelBuilder.Entity<ProductionProcessDetails>(entity =>
            {
                entity.HasKey(e => e.ProcessID).HasName("PK_ProductionProcessDetails");
                entity.ToTable("ProductionProcess");
                entity.Property(e => e.ProcessID);
                entity.Property(e => e.ProcessID).ValueGeneratedNever();
                entity.Property(e => e.ProcessName);
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.SessionYear);
                entity.Property(e => e.UserId);
            });

            modelBuilder.Entity<BranchDetails>(entity =>
            {
                entity.HasKey(e => e.BranchID).HasName("PK_BranchDetails");
                entity.ToTable("BranchDetails");
                entity.Property(e => e.BranchID).ValueGeneratedNever();
                entity.Property(e => e.BranchName);
                entity.Property(e => e.Address);
                entity.Property(e => e.PhoneNo);
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.SessionYear);
                entity.Property(e => e.UserId);
            });

            modelBuilder.Entity<DieDetails>(entity =>
            {
                entity.HasKey(e => e.DieId)
                    .HasName("PK_DieDetails");

                entity.Property(e => e.DieId)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<DieFitem>(entity =>
            {
                entity.HasKey(e => e.DieFitemId)
                    .HasName("PK_DieFitem");

                entity.HasOne(d => d.DieDetails)
                .WithMany(p => p.DieFitem)
                .HasForeignKey(d => d.DieId);

                entity.Property(e => e.DieFitemId)
                    .IsRequired()
                    .ValueGeneratedNever();
            });

            modelBuilder.Entity<UserDetails>(entity =>
            {
                entity.HasKey(e => e.UserId)
                    .HasName("PK_UserDetails");
                entity.Property(e => e.UserId).IsRequired()
                    .ValueGeneratedNever();
            });
            modelBuilder.Entity<UserBranch>(entity =>
            {
                entity.HasKey(e => e.UserBranchID);
                entity.Property(e => e.UserBranchID).IsRequired()
                    .ValueGeneratedNever();
                entity.HasOne(d => d.UserDetails)
                .WithMany(p => p.UserBranch)
                .HasForeignKey(d => d.UserId);
            });
            modelBuilder.Entity<StyleDetails>(entity =>
            {
                entity.HasKey(e => e.StyleID)
                    .HasName("PK_StyleDetails");
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });



            modelBuilder.Entity<MenuDetails>(entity =>
            {
                entity.HasKey(e => e.MenuID).HasName("PK_MenuDetails");
                entity.ToTable("Menu");
                entity.Property(e => e.MenuID);
                entity.Property(e => e.MenuID).ValueGeneratedNever();
                entity.Property(e => e.MenuName);
                entity.Property(e => e.MenuURL);
                entity.Property(e => e.MenuCategoryID);
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.SessionYear);
                entity.Property(e => e.UserId);
            });


            //modelBuilder.Entity<MenuCategory>(entity =>
            //{
            //    entity.HasKey(e => e.MenuCategoryID).HasName("PK_MenuCategory");
            //    entity.ToTable("MenuCategory");
            //    entity.Property(e => e.MenuCategoryID);
            //    entity.Property(e => e.MenuCategoryID).ValueGeneratedNever();
            //    entity.Property(e => e.MenuCategoryName);
            //});

            modelBuilder.Entity<SaleOrderMaster>(entity =>
            {
                entity.HasKey(e => e.OrderMasterID).HasName("PK_SaleOrderMaster");
                entity.ToTable("SaleOrderMaster");
                entity.Property(e => e.OrderNo);
                entity.Property(e => e.OrderMasterID).ValueGeneratedNever();
                entity.Property(e => e.BuyerId);
                entity.Property(e => e.OrderDate);
                entity.Property(e => e.DeliveryDate);
                entity.Property(e => e.Remark);
                entity.Property(e => e.TotalQty);
                entity.Property(e => e.TotalAmount);
                entity.Property(e => e.CancelStatus);
                entity.Property(e => e.SessionYear);
                entity.Property(e => e.UserID);
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<SaleOrderChild>(entity =>
            {
                entity.HasKey(e => e.OrderChildID).HasName("PK_SaleOrderChild");
                entity.Property(e => e.OrderMasterID);
                entity.Property(e => e.FitemId);
                entity.Property(e => e.Qty);
                entity.Property(e => e.Size);
                entity.Property(e => e.Price);
                entity.Property(e => e.Amount);

                entity.HasOne(d => d.SaleOrderMaster)
                    .WithMany(p => p.SaleOrderChild)
                    .HasForeignKey(d => d.OrderMasterID);

                entity.Property(e => e.OrderChildID).ValueGeneratedNever();
            });

            modelBuilder.Entity<FOBCIFDetails>(entity =>
            {
                entity.HasKey(e => e.FobCifID).HasName("PK_FOBCIF");
                entity.ToTable("FOBCIF");
                entity.Property(e => e.FobCifID)
                    .IsRequired()
                    .ValueGeneratedNever();
            });

            modelBuilder.Entity<StyleDetails>(entity =>
            {
                entity.HasKey(e => e.StyleID)
                    .HasName("PK_StyleDetails");

                entity.Property(e => e.StyleID)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<EmailSettings>(entity =>
            {
                entity.HasKey(e => e.EmailSettingsID)
                    .HasName("PK_EmailSettings");

                entity.Property(e => e.EmailSettingsID)
                    .IsRequired()
                    .ValueGeneratedNever();
            });

            modelBuilder.Entity<EmailType>(entity =>
            {
                entity.HasKey(e => e.EmailTypeId)
                    .HasName("PK_EmailType");

                entity.Property(e => e.EmailTypeId)
                    .IsRequired()
                    .ValueGeneratedNever();
            });

            modelBuilder.Entity<EmailSendDetails>(entity =>
            {
                entity.HasKey(e => e.EmailSendID)
                    .HasName("PK_SendEmailTable");

                entity.Property(e => e.EmailSendID)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.Property(e => e.SendDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<OpeningStockDetails>(entity =>
            {
                entity.HasKey(e => e.OpeningStockID)
                    .HasName("PK_OpeningStockDetails");
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<ContractorDetails>(entity =>
            {
                entity.HasKey(e => e.ContractorID).HasName("PK_ContractorDetails");
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.OpeningDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<TempPOChild>(entity =>
            {
                entity.HasKey(e => e.SNo)
                    .HasName("PK_TempPOChild");
            });

            modelBuilder.Entity<WorkPlanMaster>(entity =>
            {
                entity.HasKey(e => e.PlanId)
                    .HasName("PK_WorkPlanMaster");
            });

            modelBuilder.Entity<WorkPlanChild>(entity =>
            {
                entity.HasKey(e => e.PlanChildId)
                    .HasName("PK_WorkPlanChild");

                entity.Property(e => e.PlanChildId).ValueGeneratedNever();

                entity.HasOne(d => d.WorkPlanMaster)
                    .WithMany(p => p.WorkPlanChild)
                    .HasForeignKey(d => d.PlanId);
            });

            modelBuilder.Entity<IssueMaster>(entity =>
            {
                entity.HasKey(e => e.IssueID)
                    .HasName("PK_IssueMaster");
            });

            modelBuilder.Entity<IssueChild>(entity =>
            {
                entity.HasKey(e => e.IssueChildID)
                    .HasName("PK_IssueChild");

                entity.Property(e => e.IssueChildID).ValueGeneratedNever();

                entity.HasOne(d => d.IssueMaster)
                    .WithMany(p => p.IssueChild)
                    .HasForeignKey(d => d.IssueID);
            });

            modelBuilder.Entity<GRNMaster>(entity =>
            {
                entity.HasKey(e => e.GRNID)
                    .HasName("PK_GRNMaster");
            });

            modelBuilder.Entity<GRNChild>(entity =>
            {
                entity.HasKey(e => e.GRNChildID)
                    .HasName("PK_GRNChild");

                entity.Property(e => e.GRNChildID).ValueGeneratedNever();

                entity.HasOne(d => d.GRNMaster)
                    .WithMany(p => p.GRNChild)
                    .HasForeignKey(d => d.GRNID);
            });
            modelBuilder.Entity<GRNSetUp>(entity =>
            {
                entity.HasKey(e => e.GRNSetUpID);
            });
            modelBuilder.Entity<GRNSetUpLog>(entity =>
            {
                entity.HasKey(e => e.GRNSetUpLogID);
            });
            modelBuilder.Entity<GRNJWRMComsumption>(entity =>
            {
                entity.HasKey(e => e.GRNJWRMComsumptionId);
                entity.HasOne(d => d.GRNMaster)
                    .WithMany(p => p.GRNJWRMComsumption)
                    .HasForeignKey(d => d.GRNID);
            });

            modelBuilder.Entity<StoreKeepingMaster>(entity =>
            {
                entity.HasKey(e => e.StoreKeepingID)
                    .HasName("PK_StoreKeepingMaster");
                entity.Property(e => e.StoreKeepingDate).HasColumnType("datetime");
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<StoreKeepingChild>(entity =>
            {
                entity.HasKey(e => e.StoreKeepingChildID)
                    .HasName("PK_StoreKeepingChild");

                entity.HasOne(d => d.StoreKeepingMaster)
                    .WithMany(p => p.StoreKeepingChild)
                    .HasForeignKey(d => d.StoreKeepingID);
            });

            modelBuilder.Entity<ReceiveWPMaster>(entity =>
            {
                entity.HasKey(e => e.ReceiveWPID)
                    .HasName("PK_ReceiveWPMaster");
            });

            modelBuilder.Entity<PackingMaster>(entity =>
            {
                entity.HasKey(e => e.PackingID)
                    .HasName("PK_PackingMaster");
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.PackingDate).HasColumnType("datetime");
                entity.Property(e => e.PackingID).ValueGeneratedNever();
            });

            modelBuilder.Entity<PackingChild>(entity =>
            {
                entity.HasKey(e => e.PackingChildID)
                    .HasName("PK_PackingChild");

                entity.HasOne(d => d.PackingMaster)
                    .WithMany(p => p.PackingChild)
                    .HasForeignKey(d => d.PackingID);
                entity.Property(e => e.PackingChildID).ValueGeneratedNever();
            });
            modelBuilder.Entity<InvoiceMaster>(entity =>
            {
                entity.HasKey(e => e.InvoiceID)
                    .HasName("PK_InvoiceMaster");
                entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
                entity.Property(e => e.CustomPIDate).HasColumnType("datetime");
                entity.Property(e => e.InvoiceID).ValueGeneratedNever();
            });

            modelBuilder.Entity<InvoiceChild>(entity =>
            {
                entity.HasKey(e => e.InvoiceChildID)
                    .HasName("PK_InvoiceChild");
                entity.Property(e => e.InvoiceChildID).ValueGeneratedNever();
                entity.HasOne(d => d.InvoiceMaster)
                       .WithMany(p => p.InvoiceChild)
                       .HasForeignKey(d => d.InvoiceID);
            });

            modelBuilder.Entity<PIMaster>(entity =>
            {

                entity.HasKey(e => e.PIMasterId)
                    .HasName("PK_PIMaster");
                entity.Property(e => e.CustomPIDate).HasColumnType("datetime");
                entity.Property(e => e.PIDate).HasColumnType("datetime");

                entity.Property(e => e.PIMasterId).ValueGeneratedNever();
            });

            modelBuilder.Entity<PIChild>(entity =>
            {
                entity.HasKey(e => e.PIChildId)
                    .HasName("PK_PIChild");
                entity.Property(e => e.PIChildId).ValueGeneratedNever();
                entity.HasOne(d => d.PIMaster)
                    .WithMany(p => p.PIChild)
                    .HasForeignKey(d => d.PIMasterId);
            });

            modelBuilder.Entity<PackingWeightDetails>(entity =>
            {
                entity.HasKey(e => e.PackingWeightID)
                    .HasName("PK_PackingWeightDetails");

                entity.HasOne(d => d.PackingMaster)
                    .WithMany(p => p.PackingWeightDetails)
                    .HasForeignKey(d => d.PackingID);
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<CardsFolder_Details>(entity =>
            {
                entity.HasKey(e => e.CardId)
                    .HasName("PK_CardsFolder_Details");
            });

            modelBuilder.Entity<SampleRoomDetails>(entity =>
            {
                entity.HasKey(e => e.SampleRoomId)
                    .HasName("PK_SampleRoomDetails");
                entity.Property(e => e.StoreDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<PatternRoomDetails>(entity =>
            {
                entity.HasKey(e => e.PatternRoomId)
                    .HasName("PK_PatternRoomDetails");

                entity.Property(e => e.PatternRoomId)
                  .IsRequired()
                  .ValueGeneratedNever();

                entity.Property(e => e.FItemId)
                  .IsRequired()
                  .ValueGeneratedNever();

                entity.Property(e => e.StoreQty)
                  .IsRequired()
                  .ValueGeneratedNever();

                entity.Property(e => e.StoreDate).HasColumnType("datetime");

                entity.Property(e => e.RackNo)
                 .IsRequired()
                 .ValueGeneratedNever();

                entity.Property(e => e.ComponentQty)
                 .IsRequired()
                 .ValueGeneratedNever();
            });

            modelBuilder.Entity<SampleIssueDetails>(entity =>
            {
                entity.HasKey(e => e.SIID)
                    .HasName("PK_SampleIssueDetails");

                entity.Property(e => e.SIID)
                  .IsRequired()
                  .ValueGeneratedNever();

                entity.Property(e => e.FItemId)
                  .IsRequired()
                  .ValueGeneratedNever();

                entity.Property(e => e.Code)
                  .IsRequired()
                  .ValueGeneratedNever();

                entity.Property(e => e.IssueDate).HasColumnType("datetime");

                entity.Property(e => e.IssueNo)
                 .IsRequired()
                 .ValueGeneratedNever();

                entity.Property(e => e.IssueQty)
                 .IsRequired()
                 .ValueGeneratedNever();

                entity.Property(e => e.IssueTo)
                .IsRequired()
                .ValueGeneratedNever();
            });

            modelBuilder.Entity<PatternIssueDetails>(entity =>
            {
                entity.HasKey(e => e.PIID)
                    .HasName("PK_PatternIssueDetails");

                entity.Property(e => e.PIID)
                  .IsRequired()
                  .ValueGeneratedNever();

                entity.Property(e => e.FItemId)
                  .IsRequired()
                  .ValueGeneratedNever();

                entity.Property(e => e.Code)
                  .IsRequired()
                  .ValueGeneratedNever();

                entity.Property(e => e.IssueDate).HasColumnType("datetime");

                entity.Property(e => e.IssueNo)
                 .IsRequired()
                 .ValueGeneratedNever();

                entity.Property(e => e.IssueQty)
                 .IsRequired()
                 .ValueGeneratedNever();

                entity.Property(e => e.IssueTo)
                .IsRequired()
                .ValueGeneratedNever();
            });

            modelBuilder.Entity<Sample_Request>(entity =>
            {
                entity.HasKey(e => e.Request_Id)
                    .HasName("PK_Sample_Request");
                entity.Property(e => e.RequestDate).HasColumnType("datetime");
                entity.Property(e => e.ChageUpTo).HasColumnType("datetime");
                entity.Property(e => e.Change_On).HasColumnType("datetime");
                entity.Property(e => e.Change_Read_On).HasColumnType("datetime");
            });

            modelBuilder.Entity<StoreMasterDetails>(entity =>
            {
                entity.HasKey(e => e.StoreId)
                    .HasName("PK_StoreMasterDetails");
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });




            modelBuilder.Entity<MaritalStatusDetails>(entity =>
            {
                entity.HasKey(e => e.MaritalStatusId)
                      .HasName("PK_MaritalStatusDetails");
            });





            modelBuilder.Entity<FormNumberSettingsDetails>(entity =>
            {
                entity.HasKey(e => e.SNo).HasName("PK_FormNumberSettings");
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<ProductFile>(entity =>
            {
                entity.HasKey(e => e.ProductFileId).HasName("PK_ProductFile");
                entity.Property(e => e.UploadDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<GRNFile>(entity =>
            {
                entity.HasKey(e => e.GRNFileId).HasName("PK_GRNFile");
                entity.Property(e => e.UploadDate).HasColumnType("datetime");
            });

            //modelBuilder.Entity<SampleRM>(entity =>
            //{
            //    entity.HasKey(e => e.SampleRMId)
            //        .HasName("PK_SampleRM");

            //    entity.HasOne(d => d.ProductDetails)
            //        .WithMany(p => p.SampleRM)
            //        .HasForeignKey(d => d.FitemId);
            //});

            modelBuilder.Entity<ProductType>(entity =>
            {
                entity.HasKey(e => e.ProductTypeId)
                    .HasName("PK_ProductType");
            });

            modelBuilder.Entity<ReserveStockMaster>(entity =>
            {
                entity.HasKey(e => e.ReserveId)
                    .HasName("PK_ReserveStockMaster");
                entity.Property(e => e.ReserveDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<ZipperMaster>(entity =>
            {
                entity.HasKey(e => e.ZipperId)
                    .HasName("PK_ZipperMaster");
            });

            modelBuilder.Entity<SoleMaster>(entity =>
            {
                entity.HasKey(e => e.SoleId)
                    .HasName("PK_SoleMaster");
            });

            modelBuilder.Entity<UserRights>(entity =>
            {
                entity.HasKey(e => e.UserRightsId)
                .HasName("PK_UserRights");
            });

            modelBuilder.Entity<OrderShippingDetails>(entity =>
            {
                entity.HasKey(e => e.OrderShippingID)
                .HasName("PK_OrderShippingDetails");
            });

            modelBuilder.Entity<Move_RMStock>(entity =>
            {
                entity.HasKey(e => e.MoveRMStockID)
                .HasName("PK_Move_RMStock");
            });

            modelBuilder.Entity<AdjustmentRMDetails>(entity =>
            {
                entity.HasKey(e => e.AdjustmentRMStockID)
                .HasName("PK_AdjustmentRMDetails");
            });



            modelBuilder.Entity<PFDetails>(entity =>
            {
                entity.HasKey(e => e.PFID)
                .HasName("PK_PFDetails");
            });


            modelBuilder.Entity<SessionYear>(entity =>
            {
                entity.HasKey(e => e.SessionYearId)
                .HasName("PK_SessionYear");
            });
            modelBuilder.Entity<YearDetails>(entity =>
            {
                entity.HasKey(e => e.YearId)
                .HasName("PK_YearDetail");
            });
            modelBuilder.Entity<MultiLevelSubCategory>(entity =>
            {
                entity.HasKey(e => e.TableID);
            });
            modelBuilder.Entity<DisplayPosition>(entity =>
            {
                entity.HasKey(e => e.Position)
                .HasName("PK_DisplayPosition");
            });
            modelBuilder.Entity<UploadDetails>(entity =>
            {
                entity.HasKey(e => e.MYSQLServer_Name_IP);
            });

            modelBuilder.Entity<ProcessExecutionMaster>(entity =>
            {
                entity.HasKey(e => e.PRMasterId);
            });
            modelBuilder.Entity<ProcessExecutionChild>(entity =>
            {
                entity.HasKey(e => e.PRChildId);
                entity.HasOne(e => e.ProcessExecutionMaster).WithMany(e => e.ProcessExecutionChild).HasForeignKey(f => f.PRMasterId);
            });

            modelBuilder.Entity<ReturnRMWP>(entity =>
            {
                entity.HasKey(e => e.ReturnRMWPID).HasName("PK_ReturnRMWP");
            });

            modelBuilder.Entity<ProcessRecvMaster>(entity =>
            {
                entity.HasKey(e => e.PRRecvId);
            });
            modelBuilder.Entity<ProcessRecvChild>(entity =>
            {
                entity.HasKey(e => e.PRRecvChildId);
                entity.HasOne(e => e.ProcessRecvMaster).WithMany(e => e.ProcessRecvChild).HasForeignKey(x => x.PRRecvId);
            });

            modelBuilder.Entity<RMMovement>(entity =>
            {
                entity.HasKey(e => e.RitemID);
            });

            modelBuilder.Entity<ReturnToSupplier>(entity =>
            {
                entity.HasKey(e => e.RTSID);
            });

            modelBuilder.Entity<IssueRMforChangeMaster>(entity =>
            {
                entity.HasKey(e => e.IssueRMChangeID)
                    .HasName("PK_IssueRMforChangeMaster");
            });

            modelBuilder.Entity<IssueRMForChangeChild>(entity =>
            {
                entity.HasKey(e => e.IssueRMChangeChildID)
                    .HasName("PK_IssueRMForChangeChild");

                entity.HasOne(d => d.IssueRMforChangeMaster)
                    .WithMany(p => p.IssueRMForChangeChild)
                    .HasForeignKey(d => d.IssueRMChangeID);
            });

            modelBuilder.Entity<IssueRMforChangeItem>(entity =>
            {
                entity.HasKey(e => e.IssueRMChangeItemID);

                entity.HasOne(d => d.IssueRMforChangeMaster)
                    .WithMany(p => p.IssueRMforChangeItem)
                    .HasForeignKey(d => d.IssueRMChangeID);
            });
            modelBuilder.Entity<RecvJW>(entity =>
            {
                entity.HasKey(e => e.RecvJWID);
            });
            modelBuilder.Entity<UserType>(entity =>
            {
                entity.HasKey(e => e.UserTypeId);
            });

            modelBuilder.Entity<RMBrandDetails>(entity =>
            {
                entity.HasKey(e => e.RMBrandId)
                    .HasName("PK_RMBrandDetails");

                entity.Property(e => e.RMBrandId)
                    .IsRequired()
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<ComponentGroupDetails>(entity =>
            {
                entity.HasKey(e => e.CompGroupId)
                    .HasName("PK_ComponentGroupDetails");
            });
            modelBuilder.Entity<ComponentDetails>(entity =>
            {
                entity.HasKey(e => e.CompId)
                    .HasName("PK_Compo_Details");

                entity.ToTable("ComponentDetails");

                entity.Property(e => e.CompId)
                    .HasColumnName("Comp_Id")
                    .ValueGeneratedNever();

                entity.Property(e => e.CompDescr)
                    .HasColumnName("Comp_Descr")
                    .HasMaxLength(100);

                entity.Property(e => e.CompName)
                    .IsRequired()
                    .HasColumnName("Comp_Name")
                    .HasMaxLength(50);

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
                entity.Property(e => e.CompGroupId).HasColumnName("CompGroupId");
            });
            modelBuilder.Entity<HSNDetails>(entity =>
            {
                entity.HasKey(e => e.HSNId);
            });

            modelBuilder.Entity<PrintDetails>(entity =>
            {
                entity.HasKey(e => e.PrintId)
                    .HasName("PK_PrintDetails");
            });

            modelBuilder.Entity<POPaymentTerms>(entity =>
            {
                entity.HasKey(e => e.PTId)
                    .HasName("PK_POPaymentTerms");
            });

            modelBuilder.Entity<PODeliveryTerms>(entity =>
            {
                entity.HasKey(e => e.DTId)
                    .HasName("PK_PODeliveryTerms");
            });

            modelBuilder.Entity<POTransportDetails>(entity =>
            {
                entity.HasKey(e => e.POTransportId)
                    .HasName("PK_POTransportDetails");
            });

            modelBuilder.Entity<ConstructionDetails>(entity =>
            {
                entity.HasKey(e => e.ConstrnId)
                    .HasName("PK_ConstructionDetails");

                entity.Property(e => e.ConstrnId)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<GenderDetails>(entity =>
            {
                entity.HasKey(e => e.GenderId);

                entity.Property(e => e.GenderId)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<EMPGenderDetails>(entity =>
            {
                entity.HasKey(e => e.GenderId);

                entity.Property(e => e.GenderId)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<HeelDetails>(entity =>
            {
                entity.HasKey(e => e.HeelId)
                      .HasName("PK_HeelDetails");

                entity.Property(e => e.HeelId)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<BuyerConsigneeDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerConsigneeId)
                    .HasName("PK_BuyerConsigneeDetails");
                entity.Property(e => e.BuyerConsigneeId)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.HasOne(d => d.BuyerDetails)
              .WithMany(p => p.BuyerConsigneeDetails)
              .HasForeignKey(d => d.BuyerId);
            });

            modelBuilder.Entity<BuyerBankDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerBankId)
                    .HasName("PK_BuyerBankDetails");
            });

            modelBuilder.Entity<DocumentTypeDetails>(entity =>
            {
                entity.HasKey(e => e.DocumentTypeId)
                    .HasName("PK_DocumentTypeDetails");
            });

            modelBuilder.Entity<RMFile>(entity =>
            {
                entity.HasKey(e => e.RMFileId);
            });

            modelBuilder.Entity<BankDetails>(entity =>
            {
                entity.HasKey(e => e.BankId)
                      .HasName("PK_BankDetails");
            });
            modelBuilder.Entity<GradeDetails>(entity =>
            {
                entity.HasKey(e => e.GradeId)
                      .HasName("PK_GradeDetails");
            });
            modelBuilder.Entity<DesignationDetails>(entity =>
            {
                entity.HasKey(e => e.DesignationId)
                      .HasName("PK_DesignationDetails");
            });

            modelBuilder.Entity<GenderDetails>(entity =>
            {
                entity.HasKey(e => e.GenderId)
                      .HasName("PK_GenderDetails");
            });

            modelBuilder.Entity<DepartmentDetails>(entity =>
            {
                entity.HasKey(e => e.DepartmentID)
                    .HasName("PK_Department");
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.DepartmentID)
                    .IsRequired()
                    .ValueGeneratedNever();
            });

            modelBuilder.Entity<ShoesCartonMaster>(entity =>
            {
                entity.HasKey(e => e.ShoesCartonMasterId)
                    .HasName("PK_ShoesCartonMaster");
            });

            modelBuilder.Entity<ShoesCartonChild>(entity =>
            {
                entity.HasKey(e => e.ShoesCartonChildId)
                    .HasName("PK_ShoesCartonChild");

                entity.HasOne(d => d.ShoesCartonMaster)
                   .WithMany(p => p.ShoesCartonChild)
                   .HasForeignKey(d => d.ShoesCartonMasterId);
            });

            modelBuilder.Entity<ContractorPayment>(entity =>
            {
                entity.HasKey(e => e.ContractorPaymentId);
            });

            modelBuilder.Entity<ContractorPaymentChild>(entity =>
            {
                entity.HasKey(e => e.ContractorPaymentChildId);

                entity.HasOne(d => d.ContractorPayment)
                   .WithMany(p => p.ContractorPaymentChild)
                   .HasForeignKey(d => d.ContractorPaymentId);
            });

            modelBuilder.Entity<ContractorAdvanceDetails>(entity =>
            {
                entity.HasKey(e => e.ContractorAdvanceId);
            });

            modelBuilder.Entity<TempTableDetails>(entity =>
            {
                entity.HasKey(e => e.TableId);
            });

            modelBuilder.Entity<TempTableDetails>(entity =>
            {
                entity.HasKey(e => e.TableId);
            });

            modelBuilder.Entity<ProcessChargeDetails>(entity =>
            {
                entity.HasKey(e => e.ProcessChargeId);
            });

            modelBuilder.Entity<ProcessChargeHistoryDetails>(entity =>
            {
                entity.HasKey(e => e.ProcessChargeHistoryId);
            });

            modelBuilder.Entity<ProductProcessPictures>(entity =>
            {
                entity.HasKey(e => e.ProductProcessPicturesId);
            });


            modelBuilder.Entity<CostingElementDetails>(entity =>
            {
                entity.HasKey(e => e.CostingElementId)
                    .HasName("PK_CostingElementDetails");

                entity.Property(e => e.CostingElementId)
                    .IsRequired()
                    .ValueGeneratedNever();
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });
            modelBuilder.Entity<CostingMaster>(entity =>
            {
                entity.HasKey(e => e.CostingID)
                    .HasName("PK_Costing_Master");
            });

            modelBuilder.Entity<CostingRM>(entity =>
            {
                entity.HasKey(e => e.CostingRMID).HasName("PK_CostingRM");

                entity.Property(e => e.CostingRMID).ValueGeneratedNever();

                entity.HasOne(d => d.CostingMaster)
                   .WithMany(p => p.CostingRM)
                   .HasForeignKey(d => d.CostingID);
            });

            modelBuilder.Entity<CostingSizeRM>(entity =>
            {
                entity.HasKey(e => e.CostingSizeRMId);

                entity.Property(e => e.CostingSizeRMId).ValueGeneratedNever();

                entity.HasOne(d => d.CostingMaster)
                   .WithMany(p => p.CostingSizeRM)
                   .HasForeignKey(d => d.CostingID);
            });


            modelBuilder.Entity<CostingEl>(entity =>
            {
                entity.HasKey(e => e.CostingElID)
                    .HasName("PK_CostingEl");

                entity.Property(e => e.CostingElID).ValueGeneratedNever();

                entity.HasOne(d => d.CostingMaster)
                   .WithMany(p => p.CostingEl)
                   .HasForeignKey(d => d.CostingID);
            });

            modelBuilder.Entity<CostingCurrencyDetails>(entity =>
            {
                entity.HasKey(e => e.CostingCurrencyId)
                    .HasName("PK_CostingCurrencyDetails");

                entity.Property(e => e.CostingCurrencyId).ValueGeneratedNever();

                entity.HasOne(d => d.CostingMaster)
                   .WithMany(p => p.CostingCurrencyDetails)
                   .HasForeignKey(d => d.CostingId);
            });

            modelBuilder.Entity<CostingRMComponent>(entity =>
            {
                entity.HasKey(e => e.CostingRMComponentID).HasName("PK_CostingRMComponent");

                entity.Property(e => e.CostingRMComponentID).ValueGeneratedNever();

                entity.HasOne(d => d.CostingMaster)
                   .WithMany(p => p.CostingRMComponent)
                   .HasForeignKey(d => d.CostingID);
            });

            modelBuilder.Entity<TempCostigIDsForUpdateCosting>(entity =>
            {
                entity.HasKey(e => e.TempTableID);
            });

            modelBuilder.Entity<CompanyBeneficiaryBankDetails>(entity =>
            {
                entity.HasKey(e => e.BeneficiaryBankID);
            });

            modelBuilder.Entity<CompanyIntermediaryBankDetails>(entity =>
            {
                entity.HasKey(e => e.IntermediaryBankID);
            });

            modelBuilder.Entity<BuyerCartonStickerTemplate>(entity =>
            {
                entity.HasKey(e => e.BuyerCartonStickerTemplateID);
            });

            modelBuilder.Entity<RTSGRNMaster>(entity =>
            {
                entity.HasKey(e => e.RTSGRNID);
                entity.Property(e => e.RTSGRNID).ValueGeneratedNever();
            });

            modelBuilder.Entity<RTSGRNChild>(entity =>
            {
                entity.HasKey(e => e.RTSGRNChildID);
                entity.HasOne(d => d.RTSGRNMaster)
               .WithMany(p => p.RTSGRNChild)
               .HasForeignKey(d => d.RTSGRNID);
                entity.Property(e => e.RTSGRNID).ValueGeneratedNever();
            });

            modelBuilder.Entity<RTSGRNMasterDelLog>(entity =>
            {
                entity.HasKey(e => e.RTSGRNID);
                entity.Property(e => e.RTSGRNID).ValueGeneratedNever();
            });

            modelBuilder.Entity<RTSGRNChildDelLog>(entity =>
            {
                entity.HasKey(e => e.RTSGRNChildID);
                entity.Property(e => e.RTSGRNID).ValueGeneratedNever();
            });

            modelBuilder.Entity<RMProperties>(entity =>
            {
                entity.HasKey(e => e.RMPropertiesID)
                      .HasName("PK_RMProperties");
            });
            modelBuilder.Entity<DelLog_POApproval>(entity =>
            {
                entity.HasKey(e => e.LogId)
                      .HasName("PK_DelLog_POApproval");
            });

            modelBuilder.Entity<RMPropertiesValue>(entity =>
            {
                entity.HasKey(e => e.RMPropertiesValueID)
                      .HasName("PK_RMPropertiesValue");
            });

            modelBuilder.Entity<RMPropertiesMapping>(entity =>
            {
                entity.HasKey(e => e.RMMappingID)
                     .HasName("PK_RMPropertiesMapping");
            });

            modelBuilder.Entity<RMChild>(entity =>
            {
                entity.HasKey(e => e.RMChildId)
                    .HasName("PK_RMChild");

                entity.Property(e => e.RMChildId).ValueGeneratedNever();

                entity.HasOne(d => d.RitemMaster)
                    .WithMany(p => p.RMChild)
                    .HasForeignKey(d => d.RItem_Id);
            });

            modelBuilder.Entity<RItemQuickTest>(entity =>
            {
                entity.HasKey(e => e.RItemQuickTestId)
                    .HasName("PK_RItemQuickTest");

                entity.Property(e => e.RItemQuickTestId).ValueGeneratedNever();

                entity.HasOne(d => d.RitemMaster)
                    .WithMany(p => p.RItemQuickTest)
                    .HasForeignKey(d => d.RItem_Id);
            });

            modelBuilder.Entity<ProductComponent>(entity =>
            {
                entity.HasKey(e => e.ProductComponentId);
            });


            modelBuilder.Entity<ProductProcessCharge>(entity =>
            {
                entity.HasKey(e => e.ProductProcessChargeId);
            });

            modelBuilder.Entity<ProductQCPointMaster>(entity =>
            {
                entity.HasKey(e => e.QCPointID);
            });

            modelBuilder.Entity<ProductQC>(entity =>
            {
                entity.HasKey(e => e.QCID);
            });

            modelBuilder.Entity<RMSupplierPriceHistory>(entity =>
            {
                entity.HasKey(e => e.RMPriceHistoryId);
            });


            modelBuilder.Entity<RMComboMaster>(entity =>
            {
                entity.HasKey(e => e.RMComboID);
            });

            modelBuilder.Entity<RMComboChild>(entity =>
            {
                entity.HasKey(e => e.RMComboChildID);

                entity.Property(e => e.RMComboChildID).ValueGeneratedNever();

                entity.HasOne(d => d.RMComboMaster)
                  .WithMany(p => p.RMComboChild)
                  .HasForeignKey(d => d.CompID);

            });

            modelBuilder.Entity<UserAsSupervisorDetails>(entity =>
            {
                entity.HasKey(e => e.UserAsSupervisorId);
            });

            modelBuilder.Entity<IssueRMForSampleMaster>(entity =>
            {
                entity.HasKey(e => e.IssueRMSampleMasterId);
                entity.Property(e => e.IssueRMSampleMasterId).ValueGeneratedNever();
            });
            modelBuilder.Entity<IssueRMForSampleChild>(entity =>
            {
                entity.HasKey(e => e.IssueRMSampleChildId);
                entity.Property(e => e.IssueRMSampleChildId).ValueGeneratedNever();

                entity.HasOne(d => d.IssueRMForSampleMaster)
                  .WithMany(p => p.IssueRMForSampleChild)
                  .HasForeignKey(d => d.IssueRMSampleMasterId);

            });
            modelBuilder.Entity<POType>(entity =>
            {
                entity.HasKey(e => e.POTypeId)
                    .HasName("PK_POType");
            });
            modelBuilder.Entity<MaterialReviewLog>(entity =>
            {
                entity.HasKey(e => e.MatRewlogId)
                    .HasName("PK_MaterialReviewLog");
            });

            modelBuilder.Entity<GRNTypeDetails>(entity =>
            {
                entity.HasKey(e => e.GRNTypeId)
                    .HasName("PK_GRNTypeDetails");
            });
            modelBuilder.Entity<RMStockAsOnDate>(entity =>
            {
                entity.HasKey(e => e.RitemID);
            });

            modelBuilder.Entity<RMGroupDetails>(entity =>
            {
                entity.HasKey(e => e.RMGroupId);
            });

            modelBuilder.Entity<DomesticInvoiceMaster>(entity =>
            {
                entity.HasKey(e => e.DomesticInvoiceID)
                    .HasName("PK_DomesticInvoiceMaster");

                entity.Property(e => e.DomesticInvoiceID).ValueGeneratedNever();
            });

            modelBuilder.Entity<DomesticInvoiceChild>(entity =>
            {
                entity.HasKey(e => e.DomesticInvoiceChildID)
                    .HasName("PK_DomesticInvoiceChild");
                entity.Property(e => e.DomesticInvoiceChildID).ValueGeneratedNever();
                entity.HasOne(d => d.DomesticInvoiceMaster)
                       .WithMany(p => p.DomesticInvoiceChild)
                       .HasForeignKey(d => d.DomesticInvoiceID);
            });

            modelBuilder.Entity<DomesticInvoiceForPackingDetails>(entity =>
            {
                entity.HasKey(e => e.InvoiceForPackingId);
                entity.HasOne(d => d.DomesticInvoiceMaster)
                    .WithMany(p => p.DomesticInvoiceForPackingDetails)
                    .HasForeignKey(d => d.DomesticInvoiceId);
                entity.Property(e => e.InvoiceForPackingId).ValueGeneratedNever();
            });
            #region EntitiesDBContext
            modelBuilder.Entity<InvoiceSettingDetails>(entity =>
            {
                entity.HasKey(e => e.InvoiceSettingID)
                    .HasName("PK_InvoiceSettingDetails");
            });
            modelBuilder.Entity<OrderSheetClose>(entity =>
            {
                entity.HasKey(e => e.OrderSheetCloseId);
            });
            #endregion

            #region StoreRMRequest

            modelBuilder.Entity<StockTransferRequest>(entity =>
            {
                entity.HasKey(e => e.StockTransferRequestId)
                    .HasName("PK_StoreRMRequestMaster");
            });

            modelBuilder.Entity<StockTransferRequestChild>(entity =>
            {
                entity.HasKey(e => e.StockTransferRequestChildId)
                    .HasName("PK_StoreRMRequestChild");

                entity.HasOne(d => d.StockTransferRequest)
                    .WithMany(p => p.StockTransferRequestChild)
                    .HasForeignKey(d => d.StockTransferRequestId);
            });

            modelBuilder.Entity<StockTransferIssue>(entity =>
            {
                entity.HasKey(e => e.StockTransferIssueId);
            });
            modelBuilder.Entity<StockTransferIssueChild>(entity =>
            {
                entity.HasKey(e => e.StockTransferIssueChildId);
            });

            #endregion
            modelBuilder.Entity<BuyerBranch>(entity =>
            {
                entity.HasKey(e => e.BuyerBranchID);
                entity.HasOne(d => d.BuyerDetails)
                    .WithMany(p => p.BuyerBranch)
                    .HasForeignKey(d => d.BuyerId);
                entity.Property(e => e.BuyerBranchID)
                  .ValueGeneratedNever();
            });

            modelBuilder.Entity<IssueRateHistory>(entity =>
            {
                entity.HasKey(e => e.IssueRateId);
                entity.Property(e => e.IssueRateId)
                .ValueGeneratedNever();
            });

            modelBuilder.Entity<SupplierCurrency>(entity =>
            {
                entity.HasKey(e => e.SupplierCurrencyId);
                entity.HasOne(d => d.SupplierDetails)
                    .WithMany(p => p.SupplierCurrency)
                    .HasForeignKey(d => d.SupplierId);
                entity.Property(e => e.SupplierCurrencyId)
                  .ValueGeneratedNever();
            });

            modelBuilder.Entity<DelLog_GRNMaster>(entity =>
            {
                entity.HasKey(e => e.GRNID);
                entity.Property(e => e.GRNID)
                  .ValueGeneratedNever();
            });
            modelBuilder.Entity<DelLog_GRNChild>(entity =>
            {
                entity.HasKey(e => e.GRNChildID);
                entity.Property(e => e.GRNChildID)
                  .ValueGeneratedNever();
            });
            modelBuilder.Entity<DelLog_GRNFile>(entity =>
            {
                entity.HasKey(e => e.GRNFileId);
                entity.Property(e => e.GRNFileId)
                  .ValueGeneratedNever();
            });
            modelBuilder.Entity<DelLog_StoreKeepingMaster>(entity =>
            {
                entity.HasKey(e => e.StoreKeepingID);
                entity.Property(e => e.StoreKeepingID)
                  .ValueGeneratedNever();
                modelBuilder.Entity<DelLog_StoreKeepingChild>(entity =>
                {
                    entity.HasKey(e => e.StoreKeepingChildID);
                    entity.Property(e => e.StoreKeepingChildID)
                      .ValueGeneratedNever();
                });
            });

            modelBuilder.Entity<PGPMaster>(entity =>
            {
                entity.HasKey(e => e.PGPMasterId);
                entity.Property(e => e.PGPMasterId)
                .ValueGeneratedNever();
            });

            modelBuilder.Entity<PGPChild>(entity =>
            {
                entity.HasKey(e => e.PGPChildId);
                entity.HasOne(d => d.PGPMaster)
                    .WithMany(p => p.PGPChild)
                    .HasForeignKey(d => d.PGPMasterId);
                entity.Property(e => e.PGPChildId)
                  .ValueGeneratedNever();
            });

            modelBuilder.Entity<PGPRecvMaster>(entity =>
            {
                entity.HasKey(e => e.PGPRecvId);
                entity.Property(e => e.PGPRecvId)
                .ValueGeneratedNever();
            });

            modelBuilder.Entity<PGPRecvChild>(entity =>
            {
                entity.HasKey(e => e.PGPRecvChildId);
                entity.HasOne(d => d.PGPRecvMaster)
                    .WithMany(p => p.PGPRecvChild)
                    .HasForeignKey(d => d.PGPRecvId);
                entity.Property(e => e.PGPRecvChildId)
                  .ValueGeneratedNever();
            });

            modelBuilder.Entity<InvoicePaymentTermsDetails>(entity =>
            {
                entity.HasKey(e => e.InvoicePaymentTermsId);
            });
            modelBuilder.Entity<InvoiceDeliveryTermsDetails>(entity =>
            {
                entity.HasKey(e => e.InvoiceDeliveryTermsId);
            });
            modelBuilder.Entity<InvoiceNotifyDetails>(entity =>
            {
                entity.HasKey(e => e.InvoiceNotifyId);
            });
            modelBuilder.Entity<TempRequisitionRMDetails>(entity =>
            {
                entity.HasKey(e => e.SNo);
            });
            modelBuilder.Entity<LoginLogDetails>(entity =>
            {
                entity.HasKey(e => e.LoginKeyId);
            });

            modelBuilder.Entity<CostingMasterDelLog>(entity =>
            {
                entity.HasKey(e => e.CostingID)
                    .HasName("PK_Costing_Master");
            });

            modelBuilder.Entity<CostingRMDelLog>(entity =>
            {
                entity.HasKey(e => e.CostingRMID).HasName("PK_CostingRM");
                entity.Property(e => e.CostingRMID).ValueGeneratedNever();
                entity.HasOne(d => d.CostingMasterDelLog)
                   .WithMany(p => p.CostingRMDelLog)
                   .HasForeignKey(d => d.CostingID);
            });

            modelBuilder.Entity<CostingSizeRMDelLog>(entity =>
            {
                entity.HasKey(e => e.CostingSizeRMId);

                entity.Property(e => e.CostingSizeRMId).ValueGeneratedNever();

                entity.HasOne(d => d.CostingMasterDelLog)
                   .WithMany(p => p.CostingSizeRMDelLog)
                   .HasForeignKey(d => d.CostingID);
            });


            modelBuilder.Entity<CostingElDelLog>(entity =>
            {
                entity.HasKey(e => e.CostingElID)
                    .HasName("PK_CostingEl");

                entity.Property(e => e.CostingElID).ValueGeneratedNever();

                entity.HasOne(d => d.CostingMasterDelLog)
                   .WithMany(p => p.CostingElDelLog)
                   .HasForeignKey(d => d.CostingID);
            });

            modelBuilder.Entity<CostingCurrencyDetailsDelLog>(entity =>
            {
                entity.HasKey(e => e.CostingCurrencyId)
                    .HasName("PK_CostingCurrencyDetails");

                entity.Property(e => e.CostingCurrencyId).ValueGeneratedNever();

                entity.HasOne(d => d.CostingMasterDelLog)
                   .WithMany(p => p.CostingCurrencyDetailsDelLog)
                   .HasForeignKey(d => d.CostingId);
            });

            modelBuilder.Entity<CostingRMComponentDelLog>(entity =>
            {
                entity.HasKey(e => e.CostingRMComponentID).HasName("PK_CostingRMComponent");

                entity.Property(e => e.CostingRMComponentID).ValueGeneratedNever();

                entity.HasOne(d => d.CostingMasterDelLog)
                   .WithMany(p => p.CostingRMComponentDelLog)
                   .HasForeignKey(d => d.CostingID);
            });

            //Pragya
            modelBuilder.Entity<ProductOpStockDetails>(entity =>
            {
                entity.HasKey(e => e.ProductOpStockId);
            });

            modelBuilder.Entity<ViewProductOpStockDetails>(entity =>
            {
                entity.HasKey(e => e.ProductOpStockId);
            });

            modelBuilder.Entity<ViewProductOPStockSummary>(entity =>
            {
                entity.HasKey(e => new { e.BatchNo, e.ProductId, e.GradeCode, e.RackId });
            });

            modelBuilder.Entity<DispatchMaster>(entity =>
            {
                entity.HasKey(e => e.DispatchMasterId);
            });

            modelBuilder.Entity<DispatchChild>(entity =>
            {
                entity.HasKey(e => e.DispatchChildId);
                entity.HasOne(d => d.DispatchMaster)
                    .WithMany(p => p.DispatchChild)
                    .HasForeignKey(d => d.DispatchMasterId);
                entity.Property(e => e.DispatchChildId).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<OrderStockReservationMaster>(entity =>
            {
                entity.HasKey(e => e.ReservationMasterId);
            });

            modelBuilder.Entity<OrderStockReservationChild>(entity =>
            {
                entity.HasKey(e => e.ReservationChildId);
                entity.HasOne(d => d.OrderStockReservationMaster)
                    .WithMany(p => p.OrderStockReservationChild)
                    .HasForeignKey(d => d.ReservationMasterId);
                entity.Property(e => e.ReservationChildId).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<ProductPOMaster>(entity =>
            {
                entity.HasKey(e => e.ProductPOId);
            });

            modelBuilder.Entity<ProductPOChild>(entity =>
            {
                entity.HasKey(e => e.ProductPOChildId);
                entity.HasOne(d => d.ProductPOMaster)
                    .WithMany(p => p.ProductPOChild)
                    .HasForeignKey(d => d.ProductPOId);
                entity.Property(e => e.ProductPOChildId).ValueGeneratedOnAdd();
            });
            modelBuilder.Entity<ViewProductPO>(entity =>
            {
                entity.HasKey(e => e.ProductPOId);
            });
            modelBuilder.Entity<ProductGRNMaster>(entity =>
            {
                entity.HasKey(e => e.ProductGRNId)
                    .HasName("PK_ProductGRNMaster");
            });

            modelBuilder.Entity<ProductGRNChild>(entity =>
            {
                entity.HasKey(e => e.ProductGRNChildId)
                    .HasName("PK_ProductGRNChild");

                entity.Property(e => e.ProductGRNChildId).ValueGeneratedNever();

                entity.HasOne(d => d.ProductGRNMaster)
                    .WithMany(p => p.ProductGRNChild)
                    .HasForeignKey(d => d.ProductGRNId);
            });
            modelBuilder.Entity<ProductGRNQRLog>(entity =>
            {
                entity.HasKey(e => e.ProductGRNChildId);
            });
            modelBuilder.Entity<ViewProductGRNList>(entity =>
            {
                entity.HasKey(e => e.ProductGRNChildId).HasName("PK_ProductGRNChild");
            });
            modelBuilder.Entity<ViewProductPOForProductGRN>(entity =>
            {
                entity.HasKey(e => e.ProductPOChildId);
            });
            modelBuilder.Entity<ViewOrderStockReservation>(entity =>
            {
                entity.HasKey(e => e.ReservationChildId);
            });
            modelBuilder.Entity<TblDayLite>(entity =>
            {
                entity.HasKey(e => e.DayLiteId);
            });
            modelBuilder.Entity<OrderProductionPriority>(entity =>
            {
                entity.HasKey(e => e.OrderProductionPriorityId);
            });

            modelBuilder.Entity<ViewOrderProductionPriority>(entity =>
            {
                entity.HasKey(e => e.OrderProductionPriorityId);
            });

            modelBuilder.Entity<TblPressMaster>(entity =>
            {
                entity.HasKey(e => e.PressMasterId);
            });

            modelBuilder.Entity<ProductionPlanMaster>(entity =>
            {
                entity.HasKey(e => e.ProductionPlanId);
            });

            modelBuilder.Entity<ProductionPlanChild>(entity =>
            {
                entity.HasKey(e => e.ProductionPlanChildId);
                entity.HasOne(d => d.ProductionPlanMaster)
                    .WithMany(p => p.ProductionPlanChild)
                    .HasForeignKey(d => d.ProductionPlanId);
                entity.Property(e => e.ProductionPlanChildId).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<DelLog_ProductDetails>(entity =>
            {
                entity.HasKey(e => e.ProductLogId);
            });
            modelBuilder.Entity<ViewBalanceSaleOrderForScanning>(entity =>
            {
                entity.HasKey(e => new { e.OrderMasterID, e.FitemId });
            });
            modelBuilder.Entity<ViewSaleOrderScanningItem>(entity =>
            {
                entity.HasKey(e => e.OrderMasterID);
            });
            modelBuilder.Entity<ViewDispatchOrderString>(entity =>
            {
                entity.HasKey(e => e.DispatchMasterId);
            });
            modelBuilder.Entity<ViewBalanceOrderWithStock>(entity =>
            {
                entity.HasNoKey();
            });
            modelBuilder.Entity<ViewDispatchCount>(entity =>
            {
                entity.HasKey(e => e.DispatchMasterId);
            });
            modelBuilder.Entity<ViewBalanceOrderWithScanQty>(entity =>
            {
                entity.HasKey(e => new { e.OrderMasterID, e.FitemId });
            });
            modelBuilder.Entity<ViewDispatchChild>(entity =>
            {
                entity.HasKey(e => e.DispatchChildId);
            });
            modelBuilder.Entity<ProductionSide>(entity =>
            {
                entity.HasKey(e => e.ProductionSideId);
            });
            modelBuilder.Entity<ViewProductionPlanMaster>(entity =>
            {
                entity.HasKey(e => e.ProductionPlanId);
            });
            modelBuilder.Entity<ViewProductionPlanDetails>(entity =>
            {
                entity.HasKey(e => e.ProductionPlanChildId);
            });
            modelBuilder.Entity<ViewProductionPlanArticleWise>().HasNoKey();
            modelBuilder.Entity<PRDReportModel>().HasNoKey();
            modelBuilder.Entity<PRDItemWiseReportModel>().HasNoKey();

            modelBuilder.Entity<ViewProductRackChangeLog>(entity =>
                {
                    entity.HasKey(e => e.ProductMoveAwayLogId);
                });

            modelBuilder.Entity<ViewDispatchQR>(entity =>
            {
                entity.HasKey(e => new
                {
                    e.DispatchMasterId,
                    e.DispatchChildId
                });
            });

            modelBuilder.Entity<ViewRMPOBalance>(entity =>
            {
                entity.HasKey(e => e.IC);
            });
            modelBuilder.Entity<ViewProductBrandChange>(entity =>
            {
                entity.HasKey(e => e.ProductBrandChangeId);

            });
            modelBuilder.Entity<ProductBrandChange>(entity =>
            {
                entity.HasKey(e => e.ProductBrandChangeId);
            });
            modelBuilder.Entity<BrandChangeByQRLog>(entity =>
            {
                entity.HasKey(e => e.BrandChangeQRLogId);
            });
            modelBuilder.Entity<ViewDispatchDeatils>(entity =>
            {
                entity.HasKey(e => e.DispatchMasterId);
            });
            modelBuilder.Entity<ViewQCSummaryDateWise>(entity =>
            {
                entity.HasKey(e => new { e.ProductOpStockEntryDate, e.ProductSubCategoryName, e.MFName, e.THName });
                // entity.HasKey(e => e.ProductOpStockEntryDate);
            });

            modelBuilder.Entity<ViewQCSummaryDateGradeWise>(entity =>
            {
                entity.HasKey(e => new { e.ProductOpStockEntryDate, e.GradeCode });
            });

            modelBuilder.Entity<ViewBalanceOrderForProduction>(entity =>
            {
                entity.HasKey(e => new { e.OrderMasterID, e.FitemId });
            });

            modelBuilder.Entity<ViewProductionPlanPackDetails>().HasNoKey();

            modelBuilder.Entity<ProductionPlanPack>(entity =>
            {
                entity.HasKey(e => e.ProductionPlanPackId);
            });

            modelBuilder.Entity<TblTissueOrBarrier>(entity =>
            {
                entity.HasKey(e => e.TissueOrBarrierId);
            });

            modelBuilder.Entity<TblRange>(entity =>
            {
                entity.HasKey(e => e.RangeId);
            });

            modelBuilder.Entity<TblRC>(entity =>
            {
                entity.HasKey(e => e.RCId);
            });

            modelBuilder.Entity<ProductionPlanQC>(entity =>
            {
                entity.HasKey(e => e.ProductionQCId);
            });
            modelBuilder.Entity<ViewProductIssuetToSample>(entity =>
            {
                entity.HasKey(e => e.ProductIssuetToSampleId);
            });
            modelBuilder.Entity<TblProductIssuetToSample>(entity =>
            {
                entity.HasKey(e => e.ProductIssuetToSampleId);
            });
            modelBuilder.Entity<ViewProductAgeing>(entity =>
            {
                entity.HasKey(e => new { e.FitemId, e.BatchNo, e.Quantity });
            });
            modelBuilder.Entity<TblMasterFinish>(entity =>
            {
                entity.HasKey(e => e.MasterFinishId);
            });
            modelBuilder.Entity<ViewFinishMetalDetails>(entity =>
            {
                entity.HasKey(e => e.MFID);
            });
            modelBuilder.Entity<TblProductPremiumType>(entity =>
            {
                entity.HasKey(e => e.ProductPremiumTypeId);
            });
            modelBuilder.Entity<ViewDateWiseProductIssuetToSample>(entity =>
            {
                entity.HasKey(e => new { e.ProductId, e.Quantity });
            });
            modelBuilder.Entity<DelLog_SaleOrderMaster>(entity =>
            {
                entity.HasKey(e => e.SaleOrderLogId);
            });
            modelBuilder.Entity<DelLog_SaleOrderMaster>(entity =>
            {
                entity.HasKey(e => e.SaleOrderLogId);
            });
            modelBuilder.Entity<SaleOrderCancelLog>(entity =>
            {
                entity.HasKey(e => e.OrderCancelLogId);
            });
            modelBuilder.Entity<ViewSaleTrend>().HasNoKey();
            modelBuilder.Entity<ViewSaleMonthWise>().HasNoKey();
            //modelBuilder.Entity<BuyerApprovalDetails>(entity =>
            //{
            //    entity.HasKey(e => e.BuyerApprovalId);
            //});
            //modelBuilder.Entity<ViewBuyerApprovalDetails>(entity =>
            //{
            //    entity.HasKey(e => e.BuyerId);
            //});
            modelBuilder.Entity<TblSourceOfQR>(entity =>
            {
                entity.HasKey(e => e.SourceOfQRId);
            });
            modelBuilder.Entity<SheetsReturnMaster>(entity =>
            {
                entity.HasKey(e => e.SheetsReturnId);
            });

            modelBuilder.Entity<SheetsReturnChild>(entity =>
            {
                entity.HasKey(e => e.SheetsReturnChildId);
                entity.HasOne(d => d.SheetsReturnMaster)
                    .WithMany(p => p.SheetsReturnChild)
                    .HasForeignKey(d => d.SheetsReturnId);
                entity.Property(e => e.SheetsReturnChildId).ValueGeneratedOnAdd();
            });
            modelBuilder.Entity<ProductByQRCodeResult>().HasNoKey();
            modelBuilder.Entity<ViewDispatchForReturnSheets>(entity =>
            {
                entity.HasKey(e => new { e.DispatchMasterId, e.BuyerId, e.QRCode });
            });

            modelBuilder.Entity<ViewSheetsReturnProductList>(entity =>
            {
                entity.HasKey(e => new { e.ProductId, e.SheetsReturnId });
            });
            //modelBuilder.Entity<ViewQuartineStockList>(entity =>
            //{
            //    entity.HasKey(e => e.ProductionPlanId);
            //});
            modelBuilder.Entity<ViewQuartineStockList>().HasNoKey();
            modelBuilder.Entity<ViewSheetsReturnMaster>(entity =>
            {
                entity.HasKey(e => e.SheetsReturnId);
            });
            modelBuilder.Entity<ViewSheetsReturnQRList>(entity =>
            {
                entity.HasKey(e => new { e.SheetsReturnChildId, e.SheetsReturnId, e.ProductId });
            });
            modelBuilder.Entity<ViewSheetsReturnArticleWise>(entity =>
            {
                entity.HasKey(e => new { e.SheetsReturnChildId, e.SheetsReturnId, e.ProductId });
            });
            modelBuilder.Entity<DelLog_SheetsReturnChild>(entity =>
            {
                entity.HasKey(e => e.ReturnChildLogId);
            });
            modelBuilder.Entity<DelLog_ProductionPlan>(entity =>
            {
                entity.HasKey(e => e.ProductiondPlanLogId);
            });

            modelBuilder.Entity<ViewDispatchProductWithQR>().HasNoKey();
            modelBuilder.Entity<ViewDispatchForReceiveOrder>(entity =>
            {
                entity.HasKey(e => new { e.DispatchMasterId, e.DispatchChildId, e.FitemId });
            });

            modelBuilder.Entity<ProductionQCVerifyMaster>(entity =>
            {
                entity.HasKey(e => e.QCVerifyId);
            });
            modelBuilder.Entity<ProductionQCVerifyChild>(entity =>
            {
                entity.HasKey(e => e.QCVerifyChildId);
                entity.HasOne(d => d.ProductionQCVerifyMaster)
                    .WithMany(p => p.ProductionQCVerifyChild)
                    .HasForeignKey(d => d.QCVerifyId);
                entity.Property(e => e.QCVerifyChildId).ValueGeneratedOnAdd();
            });
            modelBuilder.Entity<ViewProductionQCVerifyMaster>(entity =>
            {
                entity.HasKey(e => e.QCVerifyId);
            });
            modelBuilder.Entity<ViewProductionQCVerifyDetails>(entity =>
            {
                entity.HasKey(e => new { e.QCVerifyId, e.QCVerifyChildId });
            });
            //modelBuilder.Entity<PRD_ViewBGradeDailyReport>(entity =>
            //{
            //    entity.HasKey(e => new { e.ErrorCodeId, e.FitemId });
            //});
            modelBuilder.Entity<PRD_ViewBGradeDailyReport>().HasNoKey();
            modelBuilder.Entity<PRD_ViewLoadReport>(entity =>
            {
                entity.HasKey(e => new { e.PRDId, e.LoadNo });
            });

            modelBuilder.Entity<FactoryDetails>(entity =>
            {
                entity.HasKey(e => e.FactoryId)
                    .HasName("PK_FactoryDetails");

                entity.Property(e => e.FactoryId)
                    .IsRequired()
                    .ValueGeneratedNever();
            });
            modelBuilder.Entity<RecvOrderMaster>(entity =>
            {
                entity.HasKey(e => e.RecvOrderMasterId).HasName("PK_RecvOrderMaster");
                entity.ToTable("RecvOrderMaster");
                entity.Property(e => e.RecvOrderMasterId).ValueGeneratedNever();

            });
            modelBuilder.Entity<RecvOrderChild>(entity =>
            {
                entity.HasKey(e => e.RecvOrderChildID).HasName("PK_RecvOrderChild");
                entity.Property(e => e.RecvOrderMasterId);
                entity.Property(e => e.RecvOrderChildID);

                entity.HasOne(d => d.RecvOrderMaster)
                     .WithMany(p => p.RecvOrderChild)
                     .HasForeignKey(d => d.RecvOrderMasterId);
                entity.Property(e => e.RecvOrderChildID).ValueGeneratedNever();
            });
            modelBuilder.Entity<ViewReceiveOrderChildList>(entity =>
            {
                entity.HasKey(e => e.RecvOrderChildID);
            });
            modelBuilder.Entity<ViewReceiveOrderDetailsList>(entity =>
            {
                entity.HasKey(e => e.RecvOrderMasterId);
            });
            modelBuilder.Entity<PRD_ViewFinishWiseReport>(entity =>
            {
                entity.HasKey(e => new { e.MFID, e.MasterFinishId });
            });
            modelBuilder.Entity<PRD_ViewPRDPlanSummarryThicknessWise>(entity =>
            {
                entity.HasKey(e => new { e.PlanQty, e.ThicknessId });
            });
            modelBuilder.Entity<PRDReportType>(entity =>
            {
                entity.HasKey(e => e.RepotTypeId);
            });

            modelBuilder.Entity<ProductionQCVerifyLog>(entity =>
            {
                entity.HasKey(e => e.QCVerifyLogId);
            });


            modelBuilder.Entity<ViewSaleMonthCategoryWise>(entity =>
            {
                entity.HasKey(e => new
                {
                    e.ProductCategoryID,
                    e.ProductSubCategoryID,
                    e.MonthId,
                    e.Quantity,
                    e.Year
                });
            });
            modelBuilder.Entity<ViewBalanceOrderWithSumQty>(entity =>
            {
                entity.HasKey(e => e.OrderMasterID);
            });

            #region Dryer Plan
            modelBuilder.Entity<TblDryerPlanMaster>(entity =>
            {
                entity.HasKey(e => e.DryerPlanMasterId);
                entity.Property(e => e.DryerPlanMasterId).ValueGeneratedNever();
            });

            modelBuilder.Entity<TblDryerPlanChild>(entity =>
            {
                entity.HasKey(e => e.DryerPlanChildId).HasName("PK_DryerPlanChildId");


                entity.HasOne(d => d.TblDryerPlanMaster)
                    .WithMany(p => p.TblDryerPlanChild)
                    .HasForeignKey(d => d.DryerPlanMasterId);

                entity.Property(e => e.DryerPlanChildId).ValueGeneratedNever();
            });
            modelBuilder.Entity<TblDryerDailyEntryMaster>(entity =>
            {
                entity.HasKey(e => e.DryerDailyEnteryMasterId);
                entity.Property(e => e.DryerDailyEnteryMasterId).ValueGeneratedNever();
            });

            modelBuilder.Entity<TblDryerDailyEntryChild>(entity =>
            {
                entity.HasKey(e => e.DryerDailyEnteryChildId).HasName("PK_DryerDailyEnteryChildId");


                entity.HasOne(d => d.TblDryerDailyEntryMaster)
                    .WithMany(p => p.TblDryerDailyEntryChild)
                    .HasForeignKey(d => d.DryerDailyEnteryMasterId);

                entity.Property(e => e.DryerDailyEnteryChildId).ValueGeneratedNever();
            });
            modelBuilder.Entity<TblDryerType>(entity =>
            {
                entity.HasKey(e => e.DryerTypeId);
            });
            modelBuilder.Entity<ViewOrderForDryerPlan>(entity =>
            {
                entity.HasKey(e => new { e.Required, e.MasterCode, e.TotalNoOfSheets, e.BalanceQtyForDryerPlan });
            });
            modelBuilder.Entity<ViewDryerPlanMasterList>().HasNoKey();

            modelBuilder.Entity<ViewDryerPlanDetails>(entity =>
            {
                entity.HasKey(e => e.DryerPlanChildId);
            });
            modelBuilder.Entity<ViewDryerPlanPrint>().HasNoKey();
            modelBuilder.Entity<ViewDryerDailyEntryDetails>(entity =>
            {
                entity.HasKey(e => new { e.DryerDailyEnteryMasterId, e.DryerDailyEnteryChildId });
            });
            modelBuilder.Entity<ViewDryerPlanForDryerEntry>().HasNoKey();
            modelBuilder.Entity<ViewDryerPlanForDryerEntryChild>(entity =>
            {
                entity.HasKey(e => e.DryerPlanChildId);
            });
            modelBuilder.Entity<ViewDryerDailyEntryMasterList>(entity =>
            {
                entity.HasKey(e => e.DryerDailyEnteryMasterId);
            });
            modelBuilder.Entity<ViewMISDispatchList>(entity =>
            {
                entity.HasKey(e => e.DispatchMasterId);

            });
            modelBuilder.Entity<ViewACRoomStock>().HasNoKey();
            modelBuilder.Entity<TblDailyCuttingEntryMaster>(entity =>
            {
                entity.HasKey(e => e.DailyCuttingEntryMasterId);
                entity.Property(e => e.DailyCuttingEntryMasterId).ValueGeneratedNever();
            });

            modelBuilder.Entity<TblDailyCuttingEntryChild>(entity =>
            {
                entity.HasKey(e => e.DailyCuttingEntryChildId).HasName("PK_KraftPaperCuttingPlanChildId");


                entity.HasOne(d => d.TblDailyCuttingEntryMaster)
                    .WithMany(p => p.TblDailyCuttingEntryChild)
                    .HasForeignKey(d => d.DailyCuttingEntryMasterId);

                entity.Property(e => e.DailyCuttingEntryChildId).ValueGeneratedNever();
            });

            modelBuilder.Entity<TblKraftPaperCuttingPlanMaster>(entity =>
            {
                entity.HasKey(e => e.KraftPaperCuttingPlanMasterId);
                entity.Property(e => e.KraftPaperCuttingPlanMasterId).ValueGeneratedNever();
            });

            modelBuilder.Entity<TblKraftPaperCuttingPlanChild>(entity =>
            {
                entity.HasKey(e => e.KraftPaperCuttingPlanChildId).HasName("PK_KraftPaperCuttingPlanChildId");


                entity.HasOne(d => d.TblKraftPaperCuttingPlanMaster)
                    .WithMany(p => p.TblKraftPaperCuttingPlanChild)
                    .HasForeignKey(d => d.KraftPaperCuttingPlanMasterId);

                entity.Property(e => e.KraftPaperCuttingPlanChildId).ValueGeneratedNever();
            });

            modelBuilder.Entity<ViewKraftPaperCuttingChild>(entity =>
            {
                entity.HasKey(e => e.KraftPaperCuttingPlanChildId);
            });

            modelBuilder.Entity<ViewKraftPaperCuttingPlanDetails>(entity =>
            {
                entity.HasKey(e => e.KraftPaperCuttingPlanChildId);
            });
            modelBuilder.Entity<ViewKraftPaperCuttingPlanMaster>(entity =>
            {
                entity.HasKey(e => e.KraftPaperCuttingPlanMasterId);
            });

            modelBuilder.Entity<ViewDailyCuttingPlanMasterList>(entity =>
            {
                entity.HasKey(e => e.DailyCuttingEntryMasterId);
            });
            modelBuilder.Entity<ViewDailyCuttingPlanList>(entity =>
            {
                entity.HasKey(e => e.DailyCuttingEntryChildId);
            });


            //modelBuilder.Entity<ViewOrderForDryerSum>(entity =>
            //{
            //    entity.HasKey(e => new { e.Required, e.MasterCode });
            //});
            //modelBuilder.Entity<ViewOrderForDryer>(entity =>
            //{
            //    entity.HasKey(e => new { e.OrderMasterID, e.BuyerId, e.FitemId });
            //});
            //modelBuilder.Entity<ViewDryerPlanNoDetails>(entity => entity.HasKey(e => new { e.DryerPlanMasterId,e.PlanQty});
            //});
            //modelBuilder.Entity<TblDryerDailyEntryMaster>(entity =>
            //{
            //    entity.HasKey(e => e.DryerDailyEnteryMasterId);
            //    entity.Property(e => e.DryerDailyEnteryMasterId).ValueGeneratedNever();
            //});

            //modelBuilder.Entity<TblDryerDailyEntryChild>(entity =>
            //{
            //    entity.HasKey(e => e.DryerDailyEnteryChildId).HasName("PK_PackChildId");


            //    entity.HasOne(d => d.TblDryerDailyEntryMaster)
            //        .WithMany(p => p.TblDryerDailyEntryChild)
            //        .HasForeignKey(d => d.DryerDailyEnteryMasterId);

            //    entity.Property(e => e.DryerDailyEnteryChildId).ValueGeneratedNever();
            //});
            //modelBuilder.Entity<ViewACRoomStock>(entity =>
            //{
            //    entity.HasKey(e => new { e.NoOfSheets, e.MasterCode });
            //});

            //modelBuilder.Entity<ViewDryerPlanQtyPlanWise>(entity =>
            //{
            //    entity.HasKey(e => e.DryerPlanMasterId);
            //});

            //modelBuilder.Entity<ViewPlanSheetsForDryer>(entity =>
            //{
            //    entity.HasKey(e => new { e.TotalNoOfSheets, e.MasterCode });
            //});
            //modelBuilder.Entity<ViewDryerPlanMasterList>(entity =>
            //{
            //    entity.HasKey(e => e.DryerPlanMasterId);
            //});

            //modelBuilder.Entity<ViewDryerPlanList>().HasNoKey();
            //modelBuilder.Entity<ViewDryerPlanList>(entity =>
            //{
            //    entity.HasKey(e => new { e.DryerPlanMasterId, e.BuyerId, e.FitemId });
            //});
            #endregion

            modelBuilder.Entity<ViewSaleOrderDetailsForSummary>(entity =>
            {
                entity.HasKey(e => e.OrderChildID).HasName("PK_SaleOrderChild");
            });
            modelBuilder.Entity<QRScrapLog>(entity =>
            {
                entity.HasKey(e => e.QRScrapLogId);
            });

            modelBuilder.Entity<ViewFillOrderForDispatch>().HasNoKey();
            modelBuilder.Entity<ViewOrderForScan>().HasNoKey();
            modelBuilder.Entity<ViewProductMovement>(entity =>
            {
                entity.HasKey(e => new
                {
                    e.DispatchCompleteDate,
                    e.FitemId,
                    e.Quantity
                });
            });
            modelBuilder.Entity<RMConsumptionDetail>().HasNoKey();
            modelBuilder.Entity<ScrapProcessMaster>(entity =>
            {
                entity.HasKey(e => e.ScrapProcessMasterID).HasName("PK_ScrapProcessMaster");
                entity.ToTable("ScrapProcessMaster");
                entity.Property(e => e.ScrapProcessNo);
                entity.Property(e => e.ScrapProcessMasterID).ValueGeneratedNever();
                entity.Property(e => e.ShiftId);
                entity.Property(e => e.ScrapProcessDate);
                entity.Property(e => e.SessionYear);
                entity.Property(e => e.UserID);
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<ScrapProcessChild>(entity =>
            {
                entity.HasKey(e => e.ScrapProcessChildID).HasName("PK_ScrapProcessChild");
                entity.Property(e => e.ScrapProcessMasterID);
                entity.Property(e => e.RItem_ID);
                entity.Property(e => e.NoOfBag);
                entity.Property(e => e.WeightOfBag);
                entity.Property(e => e.TotalWeight);
                entity.HasOne(d => d.ScrapProcessMaster)
                    .WithMany(p => p.ScrapProcessChild)
                    .HasForeignKey(d => d.ScrapProcessMasterID);

                entity.Property(e => e.ScrapProcessChildID).ValueGeneratedNever();
            });
            modelBuilder.Entity<SPLH_PRDPlanMaster>(entity =>
            {
                entity.HasKey(e => e.PRDPlanMasterID).HasName("PK_SPLH_PRDPlanMaster");
                entity.ToTable("SPLH_PRDPlanMaster");
                entity.Property(e => e.PlanNo);
                entity.Property(e => e.PRDPlanMasterID).ValueGeneratedNever();
                entity.Property(e => e.PressMasterId);
                entity.Property(e => e.PlanDate);
                entity.Property(e => e.SessionYear);
                entity.Property(e => e.UserID);
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<SPLH_PRDPlanChild>(entity =>
            {
                entity.HasKey(e => e.PRDPlanChildID).HasName("PK_SPLH_PRDPlanChild");
                entity.Property(e => e.PRDPlanMasterID);
                entity.Property(e => e.FItemId);
                entity.Property(e => e.NoofQR);
                entity.Property(e => e.NoofRole);
                entity.HasOne(d => d.SPLH_PRDPlanMaster)
                    .WithMany(p => p.SPLH_PRDPlanChild)
                    .HasForeignKey(d => d.PRDPlanMasterID);

                entity.Property(e => e.PRDPlanChildID).ValueGeneratedNever();
            });

            modelBuilder.Entity<ViewSPLH_PRDPlanDetailsList>(entity =>
            {
                entity.HasKey(e => e.PRDPlanChildID);
            });
            modelBuilder.Entity<ViewWorker>(entity =>
            {
                entity.HasKey(e => e.WorkerID);
            });
            modelBuilder.Entity<ViewScrapProcessList>(entity =>
            {
                entity.HasKey(e => e.ScrapProcessChildID);
            });
            modelBuilder.Entity<TblProductionScrap>(entity =>
            {
                entity.HasKey(e => e.ProductionScrapId);
            });
            modelBuilder.Entity<ViewProductionScrapList>(entity =>
            {
                entity.HasKey(e => e.ProductionScrapId);
            });
            modelBuilder.Entity<WorkerProfile>(entity =>
            {
                entity.HasKey(e => e.WorkerProfileID);
            });
            modelBuilder.Entity<WorkerDetails>(entity =>
            {
                entity.HasKey(e => e.WorkerID);
            });
            modelBuilder.Entity<ViewBalanceOrderWithDispatchQty>(entity =>
            {
                entity.HasKey(e => new { e.OrderMasterID, e.FitemId });
            });

            #region Buyer 
            modelBuilder.Entity<BuyerDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerId)
                    .HasName("PK_BuyerDetails");
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.BuyerId)
                    .IsRequired()
                    .ValueGeneratedNever();
            });
            modelBuilder.Entity<BuyerApprovalDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerApprovalId);
            });
            modelBuilder.Entity<BuyerType>(entity =>
            {
                entity.HasKey(e => e.BuyerTypeId);
            });
            modelBuilder.Entity<BuyerCountryDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerCountryId).HasName("PK_BuyerCountryDetails");
                entity.Property(e => e.BuyerCountryId).IsRequired().ValueGeneratedNever();
            });
            modelBuilder.Entity<BuyerStateDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerStateId).HasName("PK_BuyerStateDetails");
                entity.Property(e => e.BuyerStateId).IsRequired().ValueGeneratedNever();
                entity.Property(e => e.BuyerCountryId).IsRequired().ValueGeneratedNever();
            });

            modelBuilder.Entity<BuyerCityDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerCityId).HasName("PK_BuyerCityDetails");
                entity.Property(e => e.BuyerCityId).IsRequired().ValueGeneratedNever();
                entity.Property(e => e.BuyerStateId).IsRequired().ValueGeneratedNever();
            });


            modelBuilder.Entity<ViewBuyerStateDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerStateId).HasName("PK_BuyerStateDetails");
            });
            modelBuilder.Entity<ViewBuyerCityDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerCityId).HasName("PK_BuyerCityDetails");
            });
            modelBuilder.Entity<ViewBuyerDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerId).HasName("PK_BuyerDetails");
            });
            modelBuilder.Entity<ViewBuyerApprovalDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerId);
            });

            #endregion

            #region Invoice Entities
            modelBuilder.Entity<INV_DomesticInvoiceMaster>(entity =>
            {
                entity.HasKey(e => e.DomesticInvoiceID)
                    .HasName("PK_INV_DomesticInvoiceMaster");

                entity.Property(e => e.DomesticInvoiceID).ValueGeneratedNever();
            });

            modelBuilder.Entity<INV_DomesticInvoiceChild>(entity =>
            {
                entity.HasKey(e => e.DomesticInvoiceChildID)
                    .HasName("PK_INV_DomesticInvoiceChild");
                entity.Property(e => e.DomesticInvoiceChildID).ValueGeneratedNever();
                entity.HasOne(d => d.INV_DomesticInvoiceMaster)
                       .WithMany(p => p.INV_DomesticInvoiceChild)
                       .HasForeignKey(d => d.DomesticInvoiceID);
            });

            modelBuilder.Entity<INV_DispatchInvoice>(entity =>
            {
                entity.HasKey(e => e.DispatchInvoiceID)
                    .HasName("PK_INV_DispatchInvoice");
                entity.Property(e => e.DispatchInvoiceID).ValueGeneratedNever();
                entity.HasOne(d => d.INV_DomesticInvoiceMaster)
                       .WithMany(p => p.INV_DispatchInvoice)
                       .HasForeignKey(d => d.DomesticInvoiceID);
            });

            modelBuilder.Entity<INV_ViewDomesticInvoicePendingList>(entity =>
            {
                entity.HasKey(e => e.DomesticInvoiceID);
            });

            modelBuilder.Entity<INV_DomesticApproval>(entity =>
            {
                entity.HasKey(e => e.DomesticInvoiceApprovalId);
            });

            #endregion

            #region EInvoice
            modelBuilder.Entity<ViewForEInvoicePost>(entity =>
            {
                entity.HasKey(e => new { e.InvoiceId, e.SlNo });
            });
            modelBuilder.Entity<GSTZENResponse>(entity =>
            {
                entity.HasKey(e => new { e.invoiceid });
                //entity.Property(e => e.status).HasColumnName("status_int");
            });
            #endregion

            #region Invoice View
            modelBuilder.Entity<INV_ViewProductDetails>().HasNoKey();
            modelBuilder.Entity<INV_ViewDispatchMasterList>().HasNoKey();
            modelBuilder.Entity<INV_ViewDispatchProductList>().HasNoKey();
            modelBuilder.Entity<ViewDomesticInvoice>()
     .HasKey(e => e.DomesticInvoiceChildID);
            modelBuilder.Entity<INV_ViewDomesticInvoiceList>().HasNoKey();
            modelBuilder.Entity<ViewDomesticTaxSummary>().HasNoKey();
            #endregion

            #region Chemical Consumption
            modelBuilder.Entity<CH_PaperType>(entity =>
            {
                entity.HasKey(e => e.PaperTypeId);
            });

            modelBuilder.Entity<CH_CompositionType>(entity =>
            {
                entity.HasKey(e => e.CompositionTypeId);
            });

            modelBuilder.Entity<CH_BatchCompositionMaster>(entity =>
            {
                entity.HasKey(e => e.CompositionMasterId);
                entity.Property(e => e.CompositionMasterId).ValueGeneratedNever();
            });

            modelBuilder.Entity<CH_BatchCompositionChild>(entity =>
            {
                entity.HasKey(e => e.CompositionChildId).HasName("PK_PackChildId");


                entity.HasOne(d => d.CH_BatchCompositionMaster)
                    .WithMany(p => p.CH_BatchCompositionChild)
                    .HasForeignKey(d => d.CompositionMasterId);

                entity.Property(e => e.CompositionChildId).ValueGeneratedNever();
            });
            modelBuilder.Entity<CH_SheetsPerBatchMapping>(entity =>
            {
                entity.HasKey(e => e.BatchMappingId);
            });
            modelBuilder.Entity<CH_ViewSheetsPerBatchMapping>(entity =>
            {
                entity.HasKey(e => e.BatchMappingId);
            });
            modelBuilder.Entity<CH_BatchMaster>(entity =>
            {
                entity.HasKey(e => e.BatchMasterId);
                entity.Property(e => e.BatchMasterId).ValueGeneratedNever();
            });

            modelBuilder.Entity<CH_BatchChild>(entity =>
            {
                entity.HasKey(e => e.BatchChildId).HasName("PK_PackChildId");

                entity.HasOne(d => d.CH_BatchMaster)
                    .WithMany(p => p.CH_BatchChild)
                    .HasForeignKey(d => d.BatchMasterId);

                entity.Property(e => e.BatchChildId).ValueGeneratedNever();
            });
            modelBuilder.Entity<CH_ViewBatchComposition>(entity =>
            {
                entity.HasKey(e => new { e.CompositionChildId, e.CompositionMasterId, e.RItemId });
            });
            modelBuilder.Entity<CH_ViewBatchMasterList>(entity =>
            {
                entity.HasKey(e => e.BatchMasterId);
            });
            modelBuilder.Entity<CH_ViewBatchDetails>(entity =>
            {
                entity.HasKey(e => new { e.BatchChildId, e.BatchMasterId });
            });
            modelBuilder.Entity<CH_TankDipping>(entity =>
            {
                entity.HasKey(e => e.TankDippingId);
            });
            modelBuilder.Entity<CH_ViewTankDipping>(entity =>
            {
                entity.HasKey(e => e.TankDippingId);
            });
            modelBuilder.Entity<CH_ViewDippingReport>().HasNoKey();
            modelBuilder.Entity<CH_ViewBatchReport>().HasNoKey();
            modelBuilder.Entity<CH_DailyProductionReport>().HasNoKey();
            modelBuilder.Entity<CH_BatchConsumptionReport>(entity =>
            {
                entity.HasKey(e => new { e.BatchDate, e.RItem_Id, e.TotalQty, e.ClosingStock });
            });
            #endregion

        #region Kit
        modelBuilder.Entity<ViewKitList>(entity =>
            {
                entity.HasKey(e => e.KitMasterID);
            });
            modelBuilder.Entity<ViewDailyKitPRDList>(entity =>
            {
                entity.HasKey(e => e.DailyKitPRDMasterID);
            });
            modelBuilder.Entity<ViewDailyKitPRDDetails>(entity =>
            {
                entity.HasKey(e => e.DailyKitPRDChildID);
            });
            modelBuilder.Entity<ViewKitDetailsList>(entity =>
            {
                entity.HasKey(e => e.KitChildID);
            });

            modelBuilder.Entity<DailyKitPRDMaster>(entity =>
            {
                entity.HasKey(e => e.DailyKitPRDMasterID);
            });

            modelBuilder.Entity<DailyKitPRDChild>(entity =>
            {
                entity.HasKey(e => e.DailyKitPRDChildID);
                entity.HasOne(d => d.DailyKitPRDMaster)
                    .WithMany(p => p.DailyKitPRDChild)
                    .HasForeignKey(d => d.DailyKitPRDMasterID);
                entity.Property(e => e.DailyKitPRDChildID).ValueGeneratedOnAdd();
            });

            #endregion

            #region POP Dispatch
            modelBuilder.Entity<POPDispatchMaster>(entity =>
            {
                entity.HasKey(e => e.POPDispatchMasterId);
            });

            modelBuilder.Entity<POPDispatchChild>(entity =>
            {
                entity.HasKey(e => e.POPDispatchChildId);
                entity.HasOne(d => d.POPDispatchMaster)
                    .WithMany(p => p.POPDispatchChild)
                    .HasForeignKey(d => d.POPDispatchMasterId);
                entity.Property(e => e.POPDispatchChildId).ValueGeneratedOnAdd();
            });
            modelBuilder.Entity<ViewPOPDispatchProductListForScanForm>(entity =>
            {
                entity.HasKey(e => new { e.POPDispatchMasterId, e.FitemId, e.GradeCode });
            });
            modelBuilder.Entity<ViewPOPDispatchMasterList>(entity =>
            {
                entity.HasKey(e => e.POPDispatchMasterId);
            });

            modelBuilder.Entity<ViewPOPDispatchQR>(entity =>
            {
                entity.HasKey(e => new { e.POPDispatchMasterId, e.POPDispatchChildId });
            });
            modelBuilder.Entity<ViewPOPDispatchChild>(entity =>
            {
                entity.HasKey(e => e.POPDispatchChildId);
            });
            modelBuilder.Entity<ViewPOPStock>().HasNoKey();
            modelBuilder.Entity<DelLog_POPDispatchMaster>(entity =>
            {
                entity.HasKey(e => e.POPDispatchMasterId);
                entity.Property(e => e.POPDispatchMasterId)
                  .ValueGeneratedNever();
                modelBuilder.Entity<DelLog_POPDispatchChild>(entity =>
                {
                    entity.HasKey(e => e.POPDispatchChildId);
                    entity.Property(e => e.POPDispatchChildId)
                      .ValueGeneratedNever();
                });
            });
            #endregion

            #region
            //modelBuilder.Entity<TblFolderProduction>(entity =>
            //{
            //    entity.HasKey(e => e.FolderProductionId);
            //});
            modelBuilder.Entity<TblFolderProduction>(entity =>
            {
                entity.HasKey(e => e.FolderProductionId);
            });

            modelBuilder.Entity<TblFolderProductionChild>(entity =>
            {
                entity.HasKey(e => e.FolderProductionChildId);
                entity.HasOne(d => d.TblFolderProduction)
                    .WithMany(p => p.TblFolderProductionChild)
                    .HasForeignKey(d => d.FolderProductionId);
                entity.Property(e => e.FolderProductionChildId).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<FolderCartonMaster>(entity =>
            {
                entity.HasKey(e => e.CartonId);
            });

            modelBuilder.Entity<FolderCartonChild>(entity =>
            {
                entity.HasKey(e => e.CartonChildId);

                entity.Property(e => e.CartonChildId).ValueGeneratedOnAdd();

                entity.HasOne(d => d.FolderCartonMaster)
                    .WithMany(p => p.FolderCartonChild)
                    .HasForeignKey(d => d.CartonId);
            });


            modelBuilder.Entity<ViewFolderProductionList>(entity =>
            {
                entity.HasKey(e => e.FolderProductionId);
            });
            modelBuilder.Entity<ViewFolderProduction>(entity =>
            {
                entity.HasKey(e => e.FolderProductionChildId);
            });
            modelBuilder.Entity<FL_ViewFolderStock>().HasNoKey();
            modelBuilder.Entity<ViewFolderCartonMaster>().HasNoKey();
            modelBuilder.Entity<ViewFolderCartonForPrint>().HasNoKey();
            #endregion

            #region EdgeBand Production
            modelBuilder.Entity<ViewEdgeBandStock>().HasNoKey();
            #endregion
            modelBuilder.Entity<Roles>(entity =>
            {
                entity.HasKey(e => e.RoleId);
            });
            modelBuilder.Entity<Employees>(entity =>
            {
                entity.HasKey(e => e.EmployeeId);
            });

            modelBuilder.Entity<TblPOTracking>(entity =>
            {
                entity.HasKey(e => e.POTrackingId);
            });
            modelBuilder.Entity<TblPOTransitTag>(entity =>
            {
                entity.HasKey(e => e.POTransitTagId);
            });

            modelBuilder.Entity<ViewPOTracking>(entity =>
            {
                entity.HasKey(e => e.POTrackingId);
            });
            modelBuilder.Entity<ViewEmployeeList>(entity =>
            {
                entity.HasKey(e => e.EmployeeId);

            });


            modelBuilder.Entity<ViewRMConsumptionList>(entity =>
            {
                entity.HasKey(e => e.RItemID);
            });


            modelBuilder.Entity<ViewRMReorderLevelReport>(entity =>
            {
                entity.HasKey(e => e.RItemID);
            });


            modelBuilder.Entity<TblRMConsumption>(entity =>
            {
                entity.HasKey(e => e.RMConsumptionId);
            });
            modelBuilder.Entity<Tally_ViewInvoiceMaster>(entity =>
            {
                entity.HasKey(e => e.DomesticInvoiceID);
            });
            modelBuilder.Entity<Tally_ViewInvoiceChild>(entity =>
            {
                entity.HasKey(e => e.DomesticInvoiceID);
            });
            modelBuilder.Entity<DepotSetUp>(entity =>
            {
                entity.HasKey(e => e.DepotSetUpID);
            });
            modelBuilder.Entity<RMSaleMaster>(entity =>
            {
                entity.HasKey(e => e.RMSaleMasterId).HasName("PK_RMSaleMaster");
                entity.ToTable("RMSaleMaster");
                entity.Property(e => e.RMSaleMasterId).ValueGeneratedNever();
            });

            modelBuilder.Entity<RMSaleChild>(entity =>
            {
                entity.HasKey(e => e.RMSaleChildId).HasName("PK_RMSaleChild");
                entity.Property(e => e.RMSaleChildId);
                entity.HasOne(d => d.RMSaleMaster)
                    .WithMany(p => p.RMSaleChild)
                    .HasForeignKey(d => d.RMSaleMasterId);
                entity.Property(e => e.RMSaleChildId).ValueGeneratedNever();
            });
            modelBuilder.Entity<DelLog_RMSaleMaster>(entity =>
            {
                entity.HasKey(e => e.RMSaleMasterId);
                entity.Property(e => e.RMSaleMasterId)
                  .ValueGeneratedNever();
                modelBuilder.Entity<DelLog_RMSaleChild>(entity =>
                {
                    entity.HasKey(e => e.RMSaleChildId);
                    entity.Property(e => e.RMSaleChildId)
                      .ValueGeneratedNever();
                });
            });
            modelBuilder.Entity<DelLog_ProductGRNMaster>(entity =>
            {
                entity.HasKey(e => e.ProductGRNId);
                entity.Property(e => e.ProductGRNId)
                  .ValueGeneratedNever();
                modelBuilder.Entity<DelLog_ProductGRNChild>(entity =>
                {
                    entity.HasKey(e => e.ProductGRNId);
                    entity.Property(e => e.ProductGRNId)
                      .ValueGeneratedNever();
                });
            });

            modelBuilder.Entity<DelLog_ProductGRNQR>(entity =>
            {
                entity.HasKey(e => e.DelLogId);
            });

            #region Views
            #region IP SetUp
            modelBuilder.Entity<TblUserIPSettings>(entity =>
            {
                entity.HasKey(e => e.TblUserIPSettingsId);
            });
            modelBuilder.Entity<ViewUserIPSettings>(entity =>
            {
                entity.HasKey(e => e.UserId);
            });

            #endregion
            #region GatePass
            modelBuilder.Entity<TblGatePassMaster>(entity =>
            {
                entity.HasKey(e => e.GatePassMasterID).HasName("PK_TblGatePassMaster");
                entity.ToTable("TblGatePassMaster");
                entity.Property(e => e.GatePassNo);
                entity.Property(e => e.GatePassMasterID).ValueGeneratedNever();

            });
            modelBuilder.Entity<TblGatePassChild>(entity =>
            {
                entity.HasKey(e => e.GatePassChildID).HasName("PK_TblGatePassChild");
                entity.Property(e => e.GatePassMasterID);

                entity.HasOne(d => d.TblGatePassMaster)
                     .WithMany(p => p.TblGatePassChild)
                     .HasForeignKey(d => d.GatePassMasterID);
                entity.Property(e => e.GatePassChildID).ValueGeneratedNever();
            });
            modelBuilder.Entity<ViewGatePassList>(entity =>
            {
                entity.HasKey(e => e.GatePassChildID);

            });
            modelBuilder.Entity<GatePassTypeDetails>(entity =>
            {
                entity.HasKey(e => e.GatePassTypeId)
                    .HasName("PK_GatePassTypeDetails");
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.GatePassTypeId)
                    .IsRequired()
                    .ValueGeneratedNever();
            });
            #endregion
            modelBuilder.Entity<ViewOrderSalesMenList>(entity =>
            {
                entity.HasKey(e => e.OrderMasterID).HasName("PK_SaleOrderChild");

            });
            modelBuilder.Entity<ViewSalesMenMonthly>(entity =>
            {
                entity.HasKey(e => e.OrderMasterID);

            });
            modelBuilder.Entity<ViewSaleReportArticleWise>().HasNoKey();

            modelBuilder.Entity<QC_ViewItemWise>().HasNoKey();
            modelBuilder.Entity<ViewProductStockMasterFinishWise>().HasNoKey();
            modelBuilder.Entity<ViewProductStockThicknessWise>().HasNoKey();
            modelBuilder.Entity<ViewProductStockCatWise>().HasNoKey();
            modelBuilder.Entity<ProductLedgerView>().HasNoKey();
            modelBuilder.Entity<ViewScanTrend>().HasNoKey();
            modelBuilder.Entity<ViewOngoingPacking>().HasNoKey();
            #region MISReports
            modelBuilder.Entity<ProductStockSources>(entity =>
            {
                entity.HasKey(e => e.Id);
            });
            modelBuilder.Entity<ViewProductStockOfAllUnit>().HasNoKey();
            modelBuilder.Entity<ViewAgingList>(entity =>
            {
                entity.HasKey(e => new { e.BatchNo, e.Quantity, e.ProductOpStockEntryDate, e.GradeCode, e.ProductId });
            });
            modelBuilder.Entity<ViewDispatchSummaryDateBuyerWise>(entity =>
            {
                entity.HasKey(e => new { e.ProductCategoryName, e.Quantity });
            });
            modelBuilder.Entity<ViewSalesOrderPendingReport>().HasNoKey();
            modelBuilder.Entity<ViewLessSupplyReport>(entity =>
            {
                entity.HasKey(e => new { e.OrderMasterID, e.FitemId });
            });
            #endregion
            #region Super Admin DashBoard
            modelBuilder.Entity<SaleOrderDashboardModel>().HasNoKey();
            modelBuilder.Entity<ProductionDashboardModel>().HasNoKey();
            modelBuilder.Entity<ProductionDashboard_QCTrendModel>().HasNoKey();
            modelBuilder.Entity<FinishGoodsDashboardModel>().HasNoKey();
            modelBuilder.Entity<RMStockSummaryModel>().HasNoKey();
            modelBuilder.Entity<ArticleMovementDto>().HasNoKey();
            modelBuilder.Entity<RMStockConsumptionSummary>().HasNoKey();
            modelBuilder.Entity<CategoryWiseQCSummaryForPRDDashBoard>().HasNoKey();
            modelBuilder.Entity<BelowAvgDispatchReportModel>().HasNoKey();
            #endregion

            modelBuilder.Entity<TblAcrylicProduction>(entity =>
            {
                entity.HasKey(e => e.AcrylicProductionId);
            });

            modelBuilder.Entity<ViewAcrylicProductionList>(entity =>
            {
                entity.HasKey(e => e.AcrylicProductionId);
            });
            modelBuilder.Entity<AllowedIPDetails>(entity =>
            {
                entity.HasKey(e => e.AllowedIPId);
            });
            #region unit wise price set up
            modelBuilder.Entity<FactoryUnitLocation>(entity =>
            {
                entity.HasKey(e => e.UnitLocationId);
            });
            modelBuilder.Entity<UnitWisePriceSetup>(entity =>
            {
                entity.HasKey(e => e.UnitWisePriceSetupId);
            });
            modelBuilder.Entity<BuyerWisePriceSetup>(entity =>
            {
                entity.HasKey(e => e.BuyerWisePriceSetupId);
            });
            
            modelBuilder.Entity<BuyerWisePriceSetupLog>(entity =>
            {
                entity.HasKey(e => e.BuyerWisePriceSetupLogId);
            });
            modelBuilder.Entity<ViewUnitWisePriceSetup>().HasNoKey();
            modelBuilder.Entity<UnitWisePriceSetupLog>(entity =>
            {
                entity.HasKey(e => e.UnitWisePriceSetupLogId);
            });
            modelBuilder.Entity<ViewUnitWiseWithBuyerWisePrices>().HasNoKey();
            modelBuilder.Entity<BuyerWisePriceSetupLog>(entity =>
            {
                entity.HasKey(e => e.BuyerWisePriceSetupLogId);
            });
            #endregion
            //FactoryUnitLocation
            modelBuilder.Entity<ViewIssueComponentToNickelChild>(entity =>
            {
                entity.HasKey(e => e.CompToNickelChildID);
            });
            modelBuilder.Entity<ViewIssueComponentToNickelMaster>(entity =>
            {
                entity.HasKey(e => e.CompToNickelID);
            });
            modelBuilder.Entity<ViewIssueComponentToNickle>(entity =>
            {
                entity.HasKey(e => new { e.FitemId, e.ComponentID, e.StoreId, e.BranchId, e.BalanceQty });
            });

            modelBuilder.Entity<ViewProductComponentOpeningStock>(entity =>
            {
                entity.HasKey(e => e.ComponentStockID);
            });
            modelBuilder.Entity<ViewRMDepartmentWiseStock>(entity =>
            {
                entity.HasKey(e => new { e.DepartmentID, e.StoreId, e.RitemId, e.CurrentStock });
            });
            modelBuilder.Entity<ViewPartForDailyWorking>(entity =>
            {
                entity.HasKey(e => new { e.PartID, e.RitemId, e.CurrentStock });
            });
            modelBuilder.Entity<ViewGRNMasterList>(entity =>
            {
                entity.HasKey(e => e.GRNID);
            });
            modelBuilder.Entity<ViewDailyProductionWorking>(entity =>
            {
                entity.HasKey(e => e.DailyProductionEntryChildID);
            });
            modelBuilder.Entity<ViewProductionSettingLog>(entity =>
            {
                entity.HasKey(e => e.ProductionSettingLogID);
            });
            modelBuilder.Entity<ViewProductComponentStock>(entity =>
            {
                entity.HasKey(e => e.ComponentStockID);
            });
            modelBuilder.Entity<ViewPartPrint>(entity =>
            {
                entity.HasKey(e => new { e.PartID, e.FitemId });
            });

            modelBuilder.Entity<ViewOperationCostForProductList>(entity =>
            {
                entity.HasKey(e => e.ProductID);
            });

            modelBuilder.Entity<ViewOperationCost>(entity =>
            {
                entity.HasKey(e => e.OperationCostID);
            });

            modelBuilder.Entity<ViewDailyProductionEntry>(entity =>
            {
                entity.HasKey(e => e.DailyProductionEntryID);
            });

            modelBuilder.Entity<ViewPart>(entity =>
            {
                entity.HasKey(e => e.PartID);
            });
            modelBuilder.Entity<ViewGRNBill>(entity =>
            {
                entity.HasKey(e => e.GRNID);
            });
            //modelBuilder.Entity<ViewProductForList>(entity =>
            //{
            //    entity.HasKey(e => e.FitemId).HasName("PK_ProductDetails");
            //});
            modelBuilder.Entity<ViewProductForList>(entity =>
            {
                entity.HasKey(e => e.FitemId); // OK if FitemId is unique
            });
            modelBuilder.Entity<ViewPOMasterList>(entity =>
            {
                entity.HasKey(e => e.POID);
            });
            modelBuilder.Entity<ViewWPRequisitionRMDetails>(entity =>
            {
                entity.HasKey(e => new { e.WPRequisitionChildId });
            });
            modelBuilder.Entity<ViewWPRequisitionDetailsList>(entity =>
            {
                entity.HasKey(e => new { e.WPRequisitionChildId, e.SNo });
            });
            modelBuilder.Entity<ViewRequisitionMasterList>(entity =>
            {
                entity.HasKey(e => new { e.WPRequisitionMasterId });
            });
            modelBuilder.Entity<ViewWPListForRequisition>(entity =>
            {
                entity.HasKey(e => new { e.CostingRMID, e.ProductSizeId });
                //entity.HasKey(e => e.CostingRMID)
                //    .HasName("PK_CostingRM");
            });
            modelBuilder.Entity<ViewRackWiseRM>(entity =>
            {
                entity.HasKey(e => e.RackId);

            });
            modelBuilder.Entity<ViewRequisitionDetails>(entity =>
            {
                entity.HasKey(e => e.SNo);
            });
            modelBuilder.Entity<ViewProductionSummary>(entity =>
            {
                entity.HasKey(e => new { e.ProcessID, e.ProcessName, e.PRRecvQty, e.PRRecvDate, e.Count });
            });
            modelBuilder.Entity<ViewPOPrintWithScheduling>(entity =>
            {
                entity.HasKey(e => e.PORMSchedulingId);
            });
            modelBuilder.Entity<ViewPORMSechduling>(entity =>
            {
                entity.HasKey(e => e.PORMSchedulingId);
            });
            modelBuilder.Entity<ViewWPForRunnigPRNo>(entity =>
            {
                entity.HasKey(e => e.PRMasterId);
            });
            modelBuilder.Entity<ViewScrapUsesList>(entity =>
            {
                entity.HasKey(e => e.ScrapUsesId);
            });
            modelBuilder.Entity<ViewPOForImport>(entity =>
            {
                entity.HasKey(e => e.POChildID);
            });
            modelBuilder.Entity<ViewDashBoardRMMinLevel>(entity =>
            {
                entity.HasKey(e => e.RItem_Id);
            });

            modelBuilder.Entity<ViewDashBoardDelayedOrder>(entity =>
            {
                entity.HasKey(e => e.OrderMasterId);
            });


            modelBuilder.Entity<ViewImportFormList>(entity =>
            {
                entity.HasKey(e => e.ImportFormChildID);
            });
            modelBuilder.Entity<ViewImportForm>(entity =>
            {
                entity.HasKey(e => e.ImportFormMasterID);
            });
            modelBuilder.Entity<ViewPGPRecvList>(entity =>
            {
                entity.HasKey(e => e.PGPRecvChildId);
            });
            modelBuilder.Entity<ViewForPGPRecv>(entity =>
            {
                entity.HasKey(e => e.PGPChildId);
            });
            modelBuilder.Entity<ViewForPGPPrint>(entity =>
            {
                entity.HasKey(e => e.PGPChildId);
            });
            modelBuilder.Entity<ViewPGPList>(entity =>
            {
                entity.HasKey(e => e.PGPChildId);
            });
            modelBuilder.Entity<ViewInvoiceList>(entity =>
            {
                entity.HasKey(e => e.InvoiceID)
                    .HasName("PK_Invoice");
            });

            modelBuilder.Entity<ViewPackingForInvoice>(entity =>
            {
                entity.HasKey(e => e.PackingChildID)
                  .HasName("PK_PackingChild");
            });
            modelBuilder.Entity<ViewPIReports>(entity =>
            {
                entity.HasKey(e => e.PIMasterId)
                    .HasName("PK_PIMaster");
            });

            modelBuilder.Entity<ViewBuyerInstruction>(entity =>
            {
                entity.HasKey(e => e.BuyerInstructionId);
            });

            modelBuilder.Entity<ViewBalanceOrderForDispatchReport>(entity =>
            {
                entity.HasKey(e => e.OrderChildID);
            });

            modelBuilder.Entity<ViewStoreMasterDetails>(entity =>
            {
                entity.HasKey(e => e.StoreId);
            });

            modelBuilder.Entity<ViewSampleRMForMaterialAnalysis>(entity =>
            {
                entity.HasKey(e => e.RitemID);
            });

            modelBuilder.Entity<ViewRMPriceSheet>(entity =>
            {
                entity.HasKey(e => e.RItemSuppID);
            });

            modelBuilder.Entity<ViewIssueRMForSampleReturn>(entity =>
            {
                entity.HasKey(e => e.IssueRMForSampleReturnId);
            });

            modelBuilder.Entity<ViewBalanceOrderForWP>(entity =>
            {
                entity.HasKey(e => e.OrderChildID);

            });

            modelBuilder.Entity<ViewShowRMSizeCosting>(entity =>
            {
                entity.HasKey(e => e.CostingSizeRMId);

            });
            modelBuilder.Entity<ViewOrderItemsForPacking>(entity =>
            {
                entity.HasKey(e => e.OrderChildID)
                    .HasName("PK_SaleOrderChild");
            });

            modelBuilder.Entity<ViewPackingMaster>(entity =>
            {
                entity.HasKey(e => e.PackingID)
                    .HasName("PK_PackingMaster");
            });

            modelBuilder.Entity<ViewPackingChild>(entity =>
            {
                entity.HasKey(e => e.PackingChildID)
                    .HasName("PK_PackingChild");
            });

            modelBuilder.Entity<ViewPackingCartons>(entity =>
            {
                entity.HasKey(e => e.RowID);
            });

            modelBuilder.Entity<ViewReceiveWP>(entity =>
            {
                entity.HasKey(e => e.ReceiveWPID)
                    .HasName("PK_ReceiveWPMaster");
            });

            modelBuilder.Entity<ViewGetRack>(entity =>
            {
                entity.HasKey(e => new { e.RackId, e.RitemID, e.SupplierID });
            });

            modelBuilder.Entity<ViewRMStock>(entity =>
            {
                entity.HasKey(e => new { e.RItem_Id, e.StoreId, e.BranchId });
                //.HasName("PK_RItem_Master");
            });

            modelBuilder.Entity<ViewRMStockRackWise>(entity =>
            {
                //entity.HasKey(e => e.RowID).HasName("PK_RackMaster");
                entity.HasKey(e => new { e.RItem_Id, e.SupplierId, e.RackId, e.LotNo });
            });

            modelBuilder.Entity<ViewPOForGRN>(entity =>
            {
                entity.HasKey(e => e.POChildID).HasName("PK_POChild");
            });

            modelBuilder.Entity<ViewGRNMaster>(entity =>
            {
                entity.HasKey(e => e.GRNID).HasName("PK_GRNMaster");
            });

            modelBuilder.Entity<ViewGRNChild>(entity =>
            {
                entity.HasKey(e => e.GRNChildID).HasName("PK_GRNChild");
            });

            modelBuilder.Entity<ViewGRN>(entity =>
            {
                entity.HasKey(e => e.GRNChildID).HasName("PK_GRNChild");
            });

            modelBuilder.Entity<ViewGRNForStoreKeeping>(entity =>
            {
                entity.HasKey(e => e.GRNChildID);
            });

            modelBuilder.Entity<ViewIssueRMWP>(entity =>
            {
                entity.HasKey(e => e.IssueChildID)
                    .HasName("PK_IssueChild");
            });

            modelBuilder.Entity<ViewWorkPlan>(entity =>
            {
                entity.HasKey(e => e.PlanChildId)
                    .HasName("PK_WorkPlanMaster");
            });

            modelBuilder.Entity<ViewWorkPlanChild>(entity =>
            {
                entity.HasKey(e => e.PlanChildId)
                    .HasName("PK_WorkPlanChild");
            });

            modelBuilder.Entity<ViewWorkPlanBOM>(entity =>
            {
                entity.HasKey(e => new { e.CostingRMID, e.ProductSizeId });
                //entity.HasKey(e => e.CostingRMID)
                //    .HasName("PK_CostingRM");
            });

            modelBuilder.Entity<ViewContractorDetails>(entity =>
            {
                entity.HasKey(e => e.ContractorID).HasName("PK_ContractorDetails");
            });

            modelBuilder.Entity<ViewOpStockDetails>(entity =>
            {
                entity.HasKey(e => e.OpeningStockID).HasName("PK_OpeningStockDetails");
            });

            modelBuilder.Entity<ViewItemBOM>(entity =>
            {
                entity.HasKey(e => e.CostingRMID).HasName("PK_CostingRM");
            });

            modelBuilder.Entity<ViewSendEmail>(entity =>
            {
                entity.HasKey(e => e.EmailSendID)
                    .HasName("PK_SendEmailTable");
            });

            modelBuilder.Entity<ViewEmailSettings>(entity =>
            {
                entity.HasKey(e => e.EmailSettingsID).HasName("PK_EmailSettings");
            });

            //modelBuilder.Entity<ViewOrderBOM>(entity =>
            //{
            //    entity.HasKey(e => e.RowID).HasName("PK_RItem_Master");
            //});

            //modelBuilder.Entity<ViewOrderBOMSUM>(entity =>
            //{
            //    entity.HasKey(e => e.RowID).HasName("PK_RItem_Master");
            //});
            modelBuilder.Entity<ViewOrderBOM>(entity =>
            {
                entity.HasKey(e => new { e.OrderMasterID, e.FitemId, e.ProductSizeId, e.RItemID });
            });

            modelBuilder.Entity<ViewOrderBOMSUM>(entity =>
            {
                entity.HasKey(e => new { e.OrderMasterID, e.RItemID });
            });

            modelBuilder.Entity<ViewRMSupplier>(entity =>
            {
                entity.HasKey(e => e.RItemSuppID)
                    .HasName("PK_RItemSupp");
            });

            modelBuilder.Entity<ViewPOPrint>(entity =>
            {
                entity.HasKey(e => e.POChildID).HasName("PK_POChild");
            });

            modelBuilder.Entity<ViewSaleOrder>(entity =>
            {
                entity.HasKey(e => e.OrderMasterID).HasName("PK_SaleOrderMaster");
                entity.Property(e => e.OrderNo);
                entity.Property(e => e.BuyerId);
                entity.Property(e => e.OrderDate);
                entity.Property(e => e.DeliveryDate);
                entity.Property(e => e.Remark);
                entity.Property(e => e.TotalQty);
                entity.Property(e => e.TotalAmount);
                entity.Property(e => e.CancelStatus);
                entity.Property(e => e.BuyerName);
                entity.Property(e => e.BuyerCode);
            });

            modelBuilder.Entity<ViewSaleOrderDetails>(entity =>
            {
                entity.HasKey(e => e.OrderChildID).HasName("PK_SaleOrderChild");

            });

            modelBuilder.Entity<ViewShowCosting>(entity =>
            {
                entity.HasKey(e => e.CostingID).HasName("PK_Costing_Master");
            });

            modelBuilder.Entity<ViewCostingRM>(entity =>
            {
                entity.HasKey(e => e.CostingRMID).HasName("PK_CostingRM");
            });

            modelBuilder.Entity<ViewCostingEL>(entity =>
            {
                entity.HasKey(e => e.CostingElID).HasName("PK_CostingEl");
            });

            modelBuilder.Entity<ViewUserDetails>(entity =>
            {
                entity.HasKey(e => e.UserId)
                    .HasName("PK_UserDetails");
            });

            modelBuilder.Entity<ViewProductProcessDetails>(entity =>
            {
                entity.HasKey(e => e.ProductProcessID);
            });

            modelBuilder.Entity<ViewProductShow>(entity =>
            {
                entity.HasKey(e => e.FitemId).HasName("PK_ProductDetails");
            });

            modelBuilder.Entity<ViewBrandDetails>(entity =>
            {
                entity.HasKey(e => e.BrandId).HasName("PK_BrandDetails");
            });

            modelBuilder.Entity<ViewIssuedByDetails>(entity =>
            {
                entity.HasKey(e => e.IssuedById).HasName("PK_IssuedByDetails");
            });

            modelBuilder.Entity<ViewLabelDetails>(entity =>
            {
                entity.HasKey(e => e.LabelId).HasName("PK_LabelDetails");
            });

            modelBuilder.Entity<ViewRackMaster>(entity =>
            {
                entity.HasKey(e => e.RackId).HasName("PK_RackMaster");
            });

            modelBuilder.Entity<ViewRMSubCategory>(entity =>
            {
                entity.HasKey(e => e.SubCategoryID).HasName("PK_RMSubCategory");
            });

            modelBuilder.Entity<ViewStateDetails>(entity =>
            {
                entity.HasKey(e => e.StateId).HasName("PK_State_Details");
            });

            modelBuilder.Entity<ViewCityDetails>(entity =>
            {
                entity.HasKey(e => e.CityId).HasName("PK_City_Details");
            });

            modelBuilder.Entity<ViewSupplierDetails>(entity =>
            {
                entity.HasKey(e => e.SupplierId).HasName("PK_SupplierDetails");
            });

            //modelBuilder.Entity<ViewBuyerDetails>(entity =>
            //{
            //    entity.HasKey(e => e.BuyerId).HasName("PK_BuyerDetails");
            //});

            modelBuilder.Entity<ViewProduct>(entity =>
            {
                entity.HasKey(e => e.ProductSubCategoryID).HasName("PK_ProductSubCategory");
                entity.Property(e => e.ProductSubCategoryID).HasColumnName("ProductSubCategoryID");
                entity.Property(e => e.ProductCategoryID).HasColumnName("ProductCategoryID");
                entity.Property(e => e.ProductCategoryName).HasColumnName("ProductCategoryName");
                entity.Property(e => e.ProductShortCode).HasColumnName("ProductShortCode");
                entity.Property(e => e.ProductSubCategoryName).HasColumnName("ProductSubCategoryName");
                entity.Property(e => e.Description).HasColumnName("Description");
                entity.Property(e => e.ProductStartWith).HasColumnName("ProductStartWith");

            });

            modelBuilder.Entity<ViewSticker>(entity =>
            {
                entity.HasKey(e => e.StickerID).HasName("PK_StickerDetials");
                entity.Property(e => e.StickerID).HasColumnName("StickerID");
                entity.Property(e => e.BuyerId).HasColumnName("BuyerId");
                entity.Property(e => e.BuyerName).HasColumnName("BuyerName");
                entity.Property(e => e.BuyerCode).HasColumnName("BuyerCode");
                entity.Property(e => e.StickerName).HasColumnName("StickerName");
                entity.Property(e => e.Description).HasColumnName("Description");

            });

            modelBuilder.Entity<ViewCarelabel>(entity =>
            {
                entity.HasKey(e => e.CareLabelID).HasName("PK_CareLabelDetails");
                entity.Property(e => e.CareLabelID).HasColumnName("CareLabelID");
                entity.Property(e => e.BuyerId).HasColumnName("BuyerId");
                entity.Property(e => e.BuyerName).HasColumnName("BuyerName");
                entity.Property(e => e.BuyerCode).HasColumnName("BuyerCode");
                entity.Property(e => e.CareLabelLName).HasColumnName("CareLabelLName");
                entity.Property(e => e.Description).HasColumnName("Description");

            });

            modelBuilder.Entity<ViewHandTag>(entity =>
            {
                entity.HasKey(e => e.HandTagID).HasName("PK_HandTagDetails");
                entity.Property(e => e.HandTagID);
                entity.Property(e => e.BuyerId);
                entity.Property(e => e.BuyerName);
                entity.Property(e => e.BuyerCode);
                entity.Property(e => e.HandTagName);
                entity.Property(e => e.Description);
                entity.Property(e => e.SessionYear);
                entity.Property(e => e.EntryDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<ViewRMSubCategory>(entity =>
            {
                entity.HasKey(e => e.SubCategoryID).HasName("PK_RMSubCategory");
                entity.Property(e => e.SubCategoryID).HasColumnName("SubCategoryID");
                entity.Property(e => e.SubCategoryName).HasColumnName("SubCategoryName");
                entity.Property(e => e.Description).HasColumnName("Description");
                entity.Property(e => e.CategoryID).HasColumnName("CategoryID");
                entity.Property(e => e.CategoryName).HasColumnName("CategoryName");
            });

            modelBuilder.Entity<ViewMenu>(entity =>
            {
                entity.HasKey(e => e.MenuID).HasName("PK_MenuDetails");
                entity.Property(e => e.MenuID);
                entity.Property(e => e.MenuCategoryID);
                entity.Property(e => e.MenuCategoryName);
                entity.Property(e => e.MenuName);
                entity.Property(e => e.MenuURL);
            });

            modelBuilder.Entity<ViewSampleRoom>(entity =>
            {
                entity.HasKey(e => e.SampleRoomId)
                    .HasName("PK_SampleRoomDetails");
            });

            modelBuilder.Entity<ViewInvoice>(entity =>
            {
                entity.HasKey(e => e.InvoiceID)
                    .HasName("PK_Invoice");
            });

            modelBuilder.Entity<ViewPI>(entity =>
            {
                entity.HasKey(e => e.PIChildId)
                    .HasName("PK_PIMaster");
            });

            modelBuilder.Entity<ViewCurrencyHistory>(entity =>
            {
                entity.HasKey(e => e.CurrencyHistoryId)
                     .HasName("PK_CurrencyHistoryDetails");
                entity.Property(e => e.Cname);
                entity.Property(e => e.Csname);
                entity.Property(e => e.ChangeDate);
                entity.Property(e => e.PreviousPrice);
                entity.Property(e => e.ChangePrice);
                entity.Property(e => e.Cid);
            });

            modelBuilder.Entity<ViewPackingWeight>(entity =>
            {
                entity.HasKey(e => e.RowID);
            });

            modelBuilder.Entity<ViewInvoiceChild>(entity =>
            {
                entity.HasKey(e => e.InvoiceChildID)
                    .HasName("PK_InvoiceChild");
            });

            modelBuilder.Entity<ViewInvoicePrint>(entity =>
            {
                entity.HasKey(e => e.InvoiceChildID)
                    .HasName("PK_InvoiceChild");
            });

            modelBuilder.Entity<ViewPIChild>(entity =>
            {
                entity.HasKey(e => e.PIChildId)
                    .HasName("PK_PIChild");
            });

            modelBuilder.Entity<ViewPIPrint>(entity =>
            {
                entity.HasKey(e => e.PIChildId)
                    .HasName("PK_PIChild");
            });

            modelBuilder.Entity<ViewPatternRoomDetails>(entity =>
            {
                entity.HasKey(e => e.PatternRoomId)
                    .HasName("PK_PatternRoomDetails");
            });

            modelBuilder.Entity<ViewSampleIssue>(entity =>
            {
                entity.HasKey(e => e.SIID)
                    .HasName("PK_SampleIssueDetails");
            });

            modelBuilder.Entity<ViewPatternIssueDetails>(entity =>
            {
                entity.HasKey(e => e.PIID)
                    .HasName("PK_SampleIssueDetails");
            });

            modelBuilder.Entity<ViewSample_Request>(entity =>
            {
                entity.HasKey(e => e.Request_Id)
                    .HasName("PK_Sample_Request");
            });

            modelBuilder.Entity<ViewEmployeeDetails>(entity =>
            {
                entity.HasKey(e => e.EmployeeId)
                      .HasName("PK_EmployeeDetails");
            });

            modelBuilder.Entity<ViewBelowMinimumLevel>(entity =>
            {
                entity.HasKey(e => e.RItem_Id)
                    .HasName("PK_RItem_Master");
            });

            modelBuilder.Entity<ViewProductWithoutPhoto>(entity =>
            {
                entity.HasKey(e => e.FitemId).HasName("PK_ProductDetails");
            });

            modelBuilder.Entity<ViewPODelay>(entity =>
            {
                entity.HasKey(e => e.SupplierId).HasName("PK_POChild");
            });

            modelBuilder.Entity<ViewPODelaySum>(entity =>
            {
                entity.HasKey(e => e.SupplierId).HasName("PK_POChild");
            });

            modelBuilder.Entity<ViewUnusedRMList>(entity =>
            {
                entity.HasKey(e => e.RItem_Id).HasName("PK_RItem_Master");
            });

            modelBuilder.Entity<VisitorRegistorDetails>(entity =>
            {
                entity.HasKey(e => e.VisitorRegistorId).HasName("PK_VisitorRegistorDetails");
            });

            modelBuilder.Entity<ViewCostingPendingReport>(entity =>
            {
                entity.HasKey(e => e.FitemId).HasName("PK_Costing_Master");
            });

            modelBuilder.Entity<ViewPOBalance>(entity =>
            {
                entity.HasKey(e => e.POChildID)
                    .HasName("PK_POChild");
            });

            modelBuilder.Entity<ViewSampleRM>(entity =>
            {
                entity.HasKey(e => e.SampleRMId)
                    .HasName("PK_SampleRM");
            });

            modelBuilder.Entity<ViewCostingCurrencyDetails>(entity =>
            {
                entity.HasKey(e => e.RowID);
            });

            modelBuilder.Entity<ViewCostingCurrencyEdit>(entity =>
            {
                entity.HasKey(e => e.CostingCurrencyId);
            });

            modelBuilder.Entity<ViewDieFitemDetails>(entity =>
            {
                entity.HasKey(e => e.DieFitemId);
            });

            modelBuilder.Entity<ViewReserveStock>(entity =>
            {
                entity.HasKey(e => e.ReserveId)
                    .HasName("PK_ReserveStockMaster");
            });

            modelBuilder.Entity<ViewPOMaster>(entity =>
            {
                entity.HasKey(e => e.Poid).HasName("PK_POMaster");
            });

            modelBuilder.Entity<ViewPOPrint>(entity =>
            {
                entity.HasKey(e => e.POChildID).HasName("PK_POChild");
            });

            modelBuilder.Entity<ViewPOChild>(entity =>
            {
                entity.HasKey(e => e.POChildID).HasName("PK_POChild");
                entity.Property(e => e.POID);
                entity.Property(e => e.SNo);
                entity.Property(e => e.RItem_Id);
                entity.Property(e => e.Qty);
                entity.Property(e => e.Rate);
                entity.Property(e => e.Amount);
                entity.Property(e => e.Unit);
                entity.Property(e => e.RDesc);
                entity.Property(e => e.RMName);
                entity.Property(e => e.RMCode);
                entity.Property(e => e.SubCategoryName);
                entity.Property(e => e.CategoryName);
            });

            modelBuilder.Entity<ViewRItemShow>(entity =>
            {
                entity.HasKey(e => e.RitemId).HasName("PK_RItem_Master");
                entity.Property(e => e.CategoryID).HasColumnName("CategoryID");
                entity.Property(e => e.CategoryName).HasColumnName("CategoryName");
                entity.Property(e => e.SubCategoryID).HasColumnName("SubCategoryID");
                entity.Property(e => e.SubCategoryName).HasColumnName("SubCategoryName");
                entity.Property(e => e.RitemId).HasColumnName("RItem_Id");
                entity.Property(e => e.Name).HasColumnName("Name");
                entity.Property(e => e.Code).HasColumnName("Code");
                entity.Property(e => e.Title).HasColumnName("Title");
                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<ViewRMList>(entity =>
            {
                entity.HasKey(e => e.RitemId);
            });

            modelBuilder.Entity<ViewUserRights>(entity =>
            {
                entity.HasKey(e => e.UserRightsId).HasName("PK_UserRights");
            });


            modelBuilder.Entity<ViewSupplierPerformance>(entity =>
            {
                entity.HasKey(e => new { e.POID, e.GRNNO, e.Days });
            });

            modelBuilder.Entity<ViewSupplierPerformanceSumarray>(entity =>
            {
                entity.HasKey(e => e.SupplierId).HasName("PK_POMaster");
            });

            modelBuilder.Entity<ViewMoveRMStock>(entity =>
            {
                entity.HasKey(e => e.MoveRMStockID).HasName("PK_Move_RMStock");
            });

            modelBuilder.Entity<ViewAdjustmentRM>(entity =>
            {
                entity.HasKey(e => e.AdjustmentRMStockID).HasName("PK_DamageRMStock");
            });

            modelBuilder.Entity<ViewSalaryStructure>(entity =>
            {
                entity.HasKey(e => e.SalStrChildId);
            });
            modelBuilder.Entity<ViewProductSize>(entity =>
            {
                entity.HasKey(e => e.ProductMultipleSizeId);
            });
            modelBuilder.Entity<ViewProductCategory>(entity =>
            {
                entity.HasKey(e => e.ProductCategoryID);
            });
            modelBuilder.Entity<ViewReturnRMWP>(entity =>
            {
                entity.HasKey(e => e.ReturnRMWPID);
            });
            modelBuilder.Entity<ViewProcessExecution>(entity =>
            {
                entity.HasKey(e => e.PRChildId);
            });
            modelBuilder.Entity<ViewProcessRecv>(entity =>
            {
                entity.HasKey(e => e.PRRecvChildId);
            });


            modelBuilder.Entity<RequestRM>(entity =>
            {
                entity.HasKey(e => e.ReqRMId);
                entity.Property(e => e.ReqRMId).ValueGeneratedNever();
            });
            modelBuilder.Entity<RequestRMChild>(entity =>
            {
                entity.HasKey(e => e.ReqRMChildId);
                entity.HasOne(d => d.RequestRM)
              .WithMany(p => p.RequestRMChild)
              .HasForeignKey(d => d.ReqRMId);
                entity.Property(e => e.ReqRMChildId).ValueGeneratedNever();
            });
            modelBuilder.Entity<ViewReqRMList>(entity =>
            {
                entity.HasKey(e => e.ReqRMChildID);
            });
            modelBuilder.Entity<ViewRequestRM>(entity =>
            {
                entity.HasKey(e => e.ReqRMChildID);
            });
            modelBuilder.Entity<RequestRMIssue>(entity =>
            {
                entity.HasKey(e => e.ReqRMIssueId);
                entity.Property(e => e.ReqRMIssueId).ValueGeneratedNever();
            });
            modelBuilder.Entity<RequestRMIssueChild>(entity =>
            {
                entity.HasKey(e => e.ReqRMIssueChildId);

                entity.HasOne(d => d.RequestRMIssue)
                  .WithMany(p => p.RequestRMIssueChild)
                  .HasForeignKey(d => d.ReqRMIssueId);
                entity.Property(e => e.ReqRMIssueChildId).ValueGeneratedNever();
            });
            modelBuilder.Entity<ViewRequestRMIssue>(entity =>
            {
                entity.HasKey(e => e.ReqRMIssueChildID);
            });
            modelBuilder.Entity<ReturnRM>(entity =>
            {
                entity.HasKey(e => e.ReturnRMID);
            });
            modelBuilder.Entity<ReturnRMChild>(entity =>
            {
                entity.HasKey(e => e.ReturnRMChildID);
            });
            modelBuilder.Entity<ViewRetRMList>(entity =>
            {
                entity.HasKey(e => e.ReturnRMChildID);
            });
            modelBuilder.Entity<ReturnRMRecv>(entity =>
            {
                entity.HasKey(e => e.ReturnRMRecvID);
            });
            modelBuilder.Entity<ReturnRMRecvChild>(entity =>
            {
                entity.HasKey(e => e.ReturnRMRecvChildID);
            });
            modelBuilder.Entity<ViewReturnRMRecv>(entity =>
            {
                entity.HasKey(e => e.ReturnRMRecvChildID);
            });
            modelBuilder.Entity<ViewStoreKeeping>(entity =>
            {
                entity.HasKey(e => e.StoreKeepingChildID);
            });

            modelBuilder.Entity<ViewWIP>(entity =>
            {
                entity.HasKey(e => new { e.PlanChildId, e.ProcessID });
            });

            modelBuilder.Entity<ViewCostingRMComponent>(entity =>
            {
                entity.HasKey(e => e.CostingRMComponentID);
            });

            modelBuilder.Entity<ViewCostingRMPrint>(entity =>
            {
                //entity.HasKey(e => e.CostingRMID).HasName("PK_CostingRM"); //ViewCostingRMPrintOld
                entity.HasKey(e => e.CostingRMComponentID).HasName("PK_CostingRMComponent");
            });

            modelBuilder.Entity<ViewRTS>(entity =>
            {
                entity.HasKey(e => e.RTSID);
            });

            modelBuilder.Entity<ViewIssueRMForChange>(entity =>
            {
                entity.HasKey(e => e.IssueRMChangeChildID)
                    .HasName("PK_IssueRMForChangeChild");
            });

            modelBuilder.Entity<ViewIssueRMForChangeMaster>(entity =>
            {
                entity.HasKey(e => e.IssueRMChangeItemID);
            });

            modelBuilder.Entity<ViewComponentDetails>(entity =>
            {
                entity.HasKey(e => e.Comp_Id);
            });
            modelBuilder.Entity<ViewHSNDetails>(entity =>
            {
                entity.HasKey(e => e.HSNId);
            });

            modelBuilder.Entity<ViewBranchDetails>(entity =>
            {
                entity.HasKey(e => e.BranchID)
                        .HasName("PK_BranchDetails");
            });

            modelBuilder.Entity<ViewRMLotRate>(entity =>
            {
                entity.HasKey(e => e.StoreKeepingChildID)
                    .HasName("PK_StoreKeepingChild");
            });

            modelBuilder.Entity<BuyerBankDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerBankId)
                    .HasName("PK_BuyerBankDetails");
            });
            modelBuilder.Entity<BuyerConsigneeDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerConsigneeId)
                    .HasName("PK_BuyerConsigneeDetails");

                entity.HasOne(d => d.BuyerDetails)
                    .WithMany(p => p.BuyerConsigneeDetails)
                    .HasForeignKey(d => d.BuyerId);
            });

            modelBuilder.Entity<ViewProductFile>(entity =>
            {
                entity.HasKey(e => e.ProductFileId);
            });
            modelBuilder.Entity<ViewRMFile>(entity =>
            {
                entity.HasKey(e => e.RMFileId);
            });

            modelBuilder.Entity<ViewGRNFile>(entity =>
            {
                entity.HasKey(e => e.GRNFileId);
            });

            modelBuilder.Entity<ViewBuyerBank>(entity =>
            {
                entity.HasKey(e => e.BuyerBankId);
            });

            modelBuilder.Entity<ViewBuyerConsignee>(entity =>
            {
                entity.HasKey(e => e.BuyerConsigneeId);
            });
            modelBuilder.Entity<SupplierBankDetails>(entity =>
            {
                entity.HasKey(e => e.SupplierBankId);
            });

            modelBuilder.Entity<ViewSupplierBank>(entity =>
            {
                entity.HasKey(e => e.SupplierBankId);
            });

            modelBuilder.Entity<ViewShoesPacking>(entity =>
            {
                entity.HasKey(e => e.PackingChildID);
            });

            modelBuilder.Entity<ViewSaleOrderChild>(entity =>
            {
                entity.HasKey(e => e.RowID);
            });

            modelBuilder.Entity<ViewShoesCartonChild>(entity =>
            {
                entity.HasKey(e => e.ShoesCartonChildId);
            });

            modelBuilder.Entity<ViewShoesPackingChild>(entity =>
            {
                entity.HasKey(e => e.PackingChildID);
            });

            modelBuilder.Entity<ViewProcessExecutionMaster>(entity =>
            {
                entity.HasKey(e => e.PRMasterId);
            });

            modelBuilder.Entity<ViewProcessExecutionList>(entity =>
            {
                entity.HasKey(e => e.PRMasterId);
            });

            modelBuilder.Entity<ViewProcessRecvMaster>(entity =>
            {
                entity.HasKey(e => e.PRRecvId);
            });

            modelBuilder.Entity<ViewProcessRecvList>(entity =>
            {
                entity.HasKey(e => e.PRRecvId);
            });

            modelBuilder.Entity<ViewContractorPayment>(entity =>
            {
                entity.HasKey(e => e.ContractorPaymentChildId);
            });

            modelBuilder.Entity<ViewContractorAdvanceDetails>(entity =>
            {
                entity.HasKey(e => e.ContractorAdvanceId);
            });

            modelBuilder.Entity<ViewContractorBalance>(entity =>
            {
                entity.HasKey(e => e.ContractorID);
            });

            modelBuilder.Entity<ViewProductListForProcessCharge>(entity =>
            {
                entity.HasKey(e => e.ProductMultipleSizeId);
            });

            modelBuilder.Entity<ViewProductProcessPictures>(entity =>
            {
                entity.HasKey(e => e.ProductProcessPicturesId);
            });

            modelBuilder.Entity<ViewDashBoardBuyerLastOrder>(entity =>
            {
                entity.HasKey(e => e.OrderMasterID);
            });

            modelBuilder.Entity<ViewDashBoardOrderToBeDeliver>(entity =>
            {
                entity.HasKey(e => e.OrderMasterID);
            });

            modelBuilder.Entity<ViewWPQtyForNextProcess>(entity =>
            {
                entity.HasKey(e => new { e.PlanChildId, e.ProcessID });
            });

            modelBuilder.Entity<ViewRMLedger>(entity =>
            {
                entity.HasKey(e => new { e.RecordType, e.RecordChildId });
            });

            modelBuilder.Entity<ViewProductionPacking>(entity =>
           {
               entity.HasKey(e => new { e.PackingID, e.OrderMasterID, e.FitemId, e.ProductSizeId });
           });

            modelBuilder.Entity<ViewCostingSizeRM>(entity =>
            {
                entity.HasKey(e => new { e.CostingSizeRMId });
            });

            modelBuilder.Entity<ViewCompanyBeneficiaryBankDetails>(entity =>
            {
                entity.HasKey(e => new { e.BeneficiaryBankID });
            });

            modelBuilder.Entity<ViewCompanyIntermediaryBankDetails>(entity =>
            {
                entity.HasKey(e => new { e.IntermediaryBankID });
            });

            modelBuilder.Entity<ViewRTSGRN>(entity =>
            {
                entity.HasKey(e => new { e.RTSGRNChildID });
            });

            modelBuilder.Entity<ViewRMPropertiesDetails>(entity =>
            {
                entity.HasKey(e => new { e.RMPropertiesValueID });
            });

            modelBuilder.Entity<ViewRMPropertiesMapping>(entity =>
            {
                entity.HasKey(e => e.RMMappingID);
            });

            modelBuilder.Entity<ViewRMChild>(entity =>
            {
                entity.HasKey(e => e.RMChildId);
            });


            modelBuilder.Entity<ViewStockTransferRequest>(entity =>
            {
                entity.HasKey(e => e.StockTransferRequestChildId);
            });
            modelBuilder.Entity<ViewStockTransferIssue>(entity =>
            {
                entity.HasKey(e => e.StockTransferIssueChildId);
            });

            modelBuilder.Entity<ViewProcessFinishGoodsStock>(entity =>
            {
                entity.HasKey(e => e.PRChildId);
            });

            modelBuilder.Entity<ViewProcessBOM>(entity =>
            {
                entity.HasKey(e => new { e.PRMasterId, e.ProcessID, e.RItem_id });
            });

            modelBuilder.Entity<ViewPRNoForIssueRM>(entity =>
            {
                entity.HasKey(e => e.PRMasterId);
            });

            modelBuilder.Entity<ViewProductDetails>(entity =>
            {
                entity.HasKey(e => e.FitemId).HasName("PK_ProductDetails");

            });

            modelBuilder.Entity<ViewProductComponent>(entity =>
            {
                entity.HasKey(e => e.ProductComponentId).HasName("PK_ProductComponent");

            });

            modelBuilder.Entity<ViewJWForGRN>(entity =>
            {
                entity.HasKey(e => e.IssueRMChangeItemID).HasName("PK_IssueRMForChangeChild");
            });

            modelBuilder.Entity<ViewProductProcessCharge>(entity =>
            {
                entity.HasKey(e => new { e.FitemId, e.ProductSizeId, e.ProcessId });
            });

            modelBuilder.Entity<ViewSaleOrderWPStatus>(entity =>
            {
                entity.HasKey(e => new { e.OrderChildID, e.PlanId });
            });

            modelBuilder.Entity<ViewProductQC>(entity =>
            {
                entity.HasKey(e => e.QCID).HasName("PK_ProductQC");
            });

            modelBuilder.Entity<ViewRMSupplierPriceHistory>(entity =>
            {
                entity.HasKey(e => e.RMPriceHistoryId);
            });

            modelBuilder.Entity<ViewOrderStatus>(entity =>
            {
                entity.HasKey(e => new { e.PlanChildId, e.FitemId, e.OrderChildId, e.ProductSizeId });
            });

            modelBuilder.Entity<ViewProductProcess>(entity =>
            {
                entity.HasKey(e => e.ProductProcessID);
            });

            modelBuilder.Entity<ViewRMCombo>(entity =>
            {
                entity.HasKey(e => e.RMComboChildID);
            });

            modelBuilder.Entity<ViewCostingProductForRMCombo>(entity =>
            {
                entity.HasKey(e => e.CostingID);
            });

            modelBuilder.Entity<ViewRMStatus>(entity =>
            {
                entity.HasKey(e => e.RitemID);
            });

            modelBuilder.Entity<ViewWorkPlanBOMRuning>(entity =>
            {
                entity.HasKey(e => e.PlanId);
            });

            modelBuilder.Entity<ViewSaleOrderItemBalBOM>(entity =>
            {
                entity.HasKey(e => new { e.OrderMasterID, e.FitemId, e.ProductSizeId, e.RItemID });
            });

            #region DBContext View
            modelBuilder.Entity<ViewRunningProcessReport>(entity =>
            {
                entity.HasKey(e => e.PRMasterId);
            });

            modelBuilder.Entity<ViewDelayedMaterial>(entity =>
            {
                entity.HasKey(e => e.POID);
            });

            modelBuilder.Entity<ViewRunningPOList>(entity =>
            {
                entity.HasKey(e => e.Poid).HasName("PK_POMaster");
            });

            modelBuilder.Entity<ViewSaleOrderStatus>(entity =>
            {
                entity.HasKey(e => new { e.PlanChildId, e.ProcessID });
            });
            modelBuilder.Entity<ViewSaleOrderSheetClose>(entity =>
            {
                entity.HasKey(e => e.OrderMasterID);
            });

            modelBuilder.Entity<ViewSaleOrderList>(entity =>
            {
                entity.HasKey(e => e.OrderChildID);
            });
            #endregion

            modelBuilder.Entity<ViewIssueRMForSampleMaster>(entity =>
            {
                entity.HasKey(e => e.IssueRMSampleChildId);
            });

            modelBuilder.Entity<ViewBalProcessForSupervisor>(entity =>
            {
                entity.HasKey(e => e.PRMasterId);

            });

            modelBuilder.Entity<ViewProductForCopyCosting>(entity =>
            {
                entity.HasKey(e => e.ProductMultipleSizeId);

            });

            modelBuilder.Entity<ViewProductStock>(entity =>
            {
                entity.HasKey(e => new { e.FitemId, e.GradeCode });
            });
            modelBuilder.Entity<ViewCostingList>(entity =>
            {
                entity.HasKey(e => e.CostingID);

            });

            modelBuilder.Entity<ViewOrderNoWithBuyer>(entity =>
            {
                entity.HasKey(e => e.OrderMasterID);

            });
            modelBuilder.Entity<ViewProcessListForContractorPayment>(entity =>
            {
                entity.HasKey(e => e.PRMasterId);

            });
            modelBuilder.Entity<ViewGRNList>(entity =>
            {
                entity.HasKey(e => e.GRNChildID).HasName("PK_GRNChild");
            });
            modelBuilder.Entity<ViewRMDeadStock>(entity =>
            {
                entity.HasKey(e => new { e.RitemId });
            });
            modelBuilder.Entity<ViewRMDeadStockBase>(entity =>
            {
                entity.HasKey(e => new { e.RitemId, e.RecordName, e.RecordId });
            });

            modelBuilder.Entity<ViewPackingChildForCreateInvoice>(entity =>
            {
                entity.HasKey(e => e.PackingChildID)
                    .HasName("PK_PackingChild");
            });
            modelBuilder.Entity<ViewBalOrderNoForWP>(entity =>
            {
                entity.HasKey(e => e.OrderMasterID);

            });
            modelBuilder.Entity<ViewSaleOrderDetailsForPI>(entity =>
            {
                entity.HasKey(e => e.OrderChildID);

            });
            modelBuilder.Entity<ViewForStockTransferIssueNo>(entity =>
            {
                entity.HasKey(e => e.StockTransferIssueId);

            });
            modelBuilder.Entity<ViewDailyMaterialIssueNote>(entity =>
            {
                entity.HasKey(e => e.RecordChildId);

            });

            modelBuilder.Entity<ViewRMCategoryList>(entity =>
            {
                entity.HasKey(e => e.CategoryID);

            });
            modelBuilder.Entity<ViewDomesticInvoice>(entity =>
            {
                entity.HasKey(e => e.DomesticInvoiceChildID);

            });
            modelBuilder.Entity<ViewDomesticInvoiceList>(entity =>
            {
                entity.HasKey(e => e.DomesticInvoiceID);

            });
            modelBuilder.Entity<ViewPackingForDomesticInvoice>(entity =>
            {
                entity.HasKey(e => e.PackingChildID);

            });
            modelBuilder.Entity<ViewLoginLogDetails>(entity =>
            {
                entity.HasKey(e => e.LoginKeyId);
            });
            modelBuilder.Entity<BuyerIfOtherThenConsigneeDetails>(entity =>
            {
                entity.HasKey(e => e.BuyerIfOtherThenConsigneeId);
            });
            modelBuilder.Entity<PortOfDischargeDetails>(entity =>
            {
                entity.HasKey(e => e.PortOfDischargeId);
            });
            modelBuilder.Entity<PortOfLoadingDetails>(entity =>
            {
                entity.HasKey(e => e.PortOfLoadingId);
            });

            modelBuilder.Entity<ViewRMSale>(entity =>
            {
                entity.HasKey(e => e.RMSaleChildId);
            });
            modelBuilder.Entity<ViewPOApprovalList>(entity =>
            {
                entity.HasKey(e => e.POID);
            });
            #region 
            modelBuilder.Entity<ProductUnitDetails>(entity =>
            {
                entity.HasKey(e => e.ProductUID)
                    .HasName("PK_ProductUnitDetails");

                entity.ToTable("ProductUnitDetails");

                entity.Property(e => e.ProductUID)
                    .HasColumnName("ProductUID")
                    .ValueGeneratedNever();

                entity.Property(e => e.EntryDate)
                    .HasColumnName("EntryDate")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("SessionYear")
                    .HasMaxLength(20);

                entity.Property(e => e.ProductUDesc)
                    .HasColumnName("ProductUDesc")
                    .HasMaxLength(150);

                entity.Property(e => e.ProductUName)
                    .IsRequired()
                    .HasColumnName("ProductUName")
                    .HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("UserId");

                entity.Property(e => e.ProductUSName)
                    .IsRequired()
                    .HasColumnName("ProductUSName")
                    .HasMaxLength(50);
            });


            modelBuilder.Entity<ProductColorDetails>(entity =>
            {
                entity.HasKey(e => e.ProductColorID)
                    .HasName("PK_ProductColorDetails");

                entity.ToTable("ProductColorDetails");

                entity.Property(e => e.ProductColorID)
                    .HasColumnName("ProductColorID")
                    .ValueGeneratedNever();

                entity.Property(e => e.ProductColorName)
                    .IsRequired()
                    .HasColumnName("ProductColorName")
                    .HasMaxLength(50);

                entity.Property(e => e.Description).HasMaxLength(100);

                entity.Property(e => e.EntryDate)
                    .HasColumnName("Entry_Date")
                    .HasColumnType("datetime");

                entity.Property(e => e.SessionYear)
                    .HasColumnName("Session_year")
                    .HasMaxLength(20);

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<ProductTaxDetails>(entity =>
            {
                entity.HasKey(e => e.ProductTaxId)
                    .HasName("PK_ProductTaxDetails");

                entity.Property(e => e.EntryDate).HasColumnType("datetime");
                entity.Property(e => e.ProductTaxId)
                    .IsRequired()
                    .ValueGeneratedNever();
            });

            modelBuilder.Entity<ProductHSNDetails>(entity =>
            {
                entity.HasKey(e => e.ProductHSNId);
            });

            modelBuilder.Entity<ViewProductHSNDetails>(entity =>
            {
                entity.HasKey(e => e.ProductHSNId);
            });
            modelBuilder.Entity<ProductVerify>(entity =>
            {
                entity.HasKey(e => e.ProductVerifyId);
            });
            //modelBuilder.Entity<ViewProductVerifyDetails>(entity =>
            //{
            //    entity.HasKey(e => e.FitemId);
            //});
            modelBuilder.Entity<ViewProductVerifyDetails>().HasNoKey();
            modelBuilder.Entity<ViewDispatchCompleteProduct>().HasNoKey();
            modelBuilder.Entity<ViewBalanaceQRForQC>().HasNoKey();
            #endregion
            #endregion
        }

        #region EntitiesDBSet
        public virtual DbSet<Tally_ViewInvoiceMaster> Tally_ViewInvoiceMaster { get; set; }
        public virtual DbSet<Tally_ViewInvoiceChild> Tally_ViewInvoiceChild { get; set; }

        public virtual DbSet<ViewPOTracking> ViewPOTracking { get; set; }
        public virtual DbSet<TblRMConsumption> TblRMConsumption { get; set; }
        public virtual DbSet<DepotSetUp> DepotSetUp { get; set; }


        public virtual DbSet<RMSaleMaster> RMSaleMaster { get; set; }
        public virtual DbSet<RMSaleChild> RMSaleChild { get; set; }
        public virtual DbSet<DelLog_RMSaleMaster> DelLog_RMSaleMaster { get; set; }
        public virtual DbSet<DelLog_RMSaleChild> DelLog_RMSaleChild { get; set; }
        public virtual DbSet<DelLog_ProductGRNChild> DelLog_ProductGRNChild { get; set; }
        public virtual DbSet<DelLog_ProductGRNMaster> DelLog_ProductGRNMaster { get; set; }
        public virtual DbSet<DelLog_ProductGRNQR> DelLog_ProductGRNQR { get; set; }
        public virtual DbSet<ViewRMSale> ViewRMSale { get; set; }
        public DbSet<ViewRMConsumptionList> ViewRMConsumptionList { get; set; }
        public DbSet<ViewRMReorderLevelReport> ViewRMReorderLevelReport { get; set; }
        public virtual DbSet<TblPOTracking> TblPOTracking { get; set; }
        public virtual DbSet<TblPOTransitTag> TblPOTransitTag { get; set; }
        public virtual DbSet<QC_ViewItemWise> QC_ViewItemWise { get; set; }
        public DbSet<TblPRDPackFinish> TblPRDPackFinish { get; set; }
        public DbSet<ViewProductPOPrint> ViewProductPOPrint { get; set; }

        public DbSet<GradeChangeLog> GradeChangeLog { get; set; }
        public DbSet<ProductMoveAwayLog> ProductMoveAwayLog { get; set; }
        public virtual DbSet<ProductOPExcel> ProductOPExcel { get; set; }


        public virtual DbSet<TblIssueComponentToNickelChild> TblIssueComponentToNickelChild { get; set; }
        public virtual DbSet<TblIssueComponentToNickelMaster> TblIssueComponentToNickelMaster { get; set; }
        public virtual DbSet<TblDailyProductionEntryMaster> TblDailyProductionEntryMaster { get; set; }
        public virtual DbSet<TblDailyProductionEntryChild> TblDailyProductionEntryChild { get; set; }
        public virtual DbSet<ProductComponentStock> ProductComponentStock { get; set; }
        public virtual DbSet<ComponentType> ComponentType { get; set; }
        public virtual DbSet<TblOperationCost> TblOperationCost { get; set; }
        public virtual DbSet<ProductionSettingLogDetails> ProductionSettingLogDetails { get; set; }
        public virtual DbSet<ProductionSettingDetails> ProductionSettingDetails { get; set; }
        public virtual DbSet<TblDailyProductionEntry> TblDailyProductionEntry { get; set; }
        public virtual DbSet<TblPart> TblPart { get; set; }
        public virtual DbSet<GRNBillMaster> GRNBillMaster { get; set; }
        public virtual DbSet<GRNBillChild> GRNBillChild { get; set; }
        public virtual DbSet<TblWPRequisitionChild> TblWPRequisitionChild { get; set; }
        public virtual DbSet<TblWPRequisitionMaster> TblWPRequisitionMaster { get; set; }
        public virtual DbSet<Tbl_Requisition> Tbl_Requisition { get; set; }
        public virtual DbSet<TblPORMSchedulingDetails> TblPORMSchedulingDetails { get; set; }
        public virtual DbSet<TblExtraIssueReason> TblExtraIssueReason { get; set; }
        public virtual DbSet<TblProductionScrapUses> TblProductionScrapUses { get; set; }
        public virtual DbSet<TblDashboard> DashBoardTable { get; set; }
        public virtual DbSet<ImportFormMaster> ImportFormMaster { get; set; }
        public virtual DbSet<ImportFormChild> ImportFormChild { get; set; }
        public virtual DbSet<BuyerIfOtherThenConsigneeDetails> BuyerIfOtherThenConsigneeDetails { get; set; }
        public virtual DbSet<PortOfDischargeDetails> PortOfDischargeDetails { get; set; }
        public virtual DbSet<PortOfLoadingDetails> PortOfLoadingDetails { get; set; }
        public virtual DbSet<TempRequisitionRMDetails> TempRequisitionRMDetails { get; set; }
        public virtual DbSet<InvoicePaymentTermsDetails> InvoicePaymentTermsDetails { get; set; }
        public virtual DbSet<InvoiceDeliveryTermsDetails> InvoiceDeliveryTermsDetails { get; set; }
        public virtual DbSet<InvoiceNotifyDetails> InvoiceNotifyDetails { get; set; }
        public virtual DbSet<CostingSettingDetails> CostingSettingDetails { get; set; }
        public virtual DbSet<DelLog_StoreKeepingMaster> DelLog_StoreKeepingMaster { get; set; }
        public virtual DbSet<DelLog_StoreKeepingChild> DelLog_StoreKeepingChild { get; set; }
        public virtual DbSet<DelLog_GRNMaster> DelLog_GRNMaster { get; set; }
        public virtual DbSet<DelLog_GRNChild> DelLog_GRNChild { get; set; }
        public virtual DbSet<DelLog_GRNFile> DelLog_GRNFile { get; set; }
        public virtual DbSet<GRNTypeDetails> GRNTypeDetails { get; set; }
        public virtual DbSet<InvoiceForPackingDetails> InvoiceForPackingDetails { get; set; }
        public virtual DbSet<BuyerInstruction> BuyerInstruction { get; set; }
        public virtual DbSet<ModeOfShipmentDetails> ModeOfShipmentDetails { get; set; }
        public virtual DbSet<WorkPlanSettingDetails> WorkPlanSettingDetails { get; set; }
        public virtual DbSet<IssueRMForSampleReturn> IssueRMForSampleReturn { get; set; }
        public virtual DbSet<SampleConvertInProduct> SampleConvertInProduct { get; set; }

        public virtual DbSet<SaleOrderMaster> SaleOrderMaster { get; set; }
        public virtual DbSet<SaleOrderChild> SaleOrderChild { get; set; }
        public virtual DbSet<TaxDetails> TaxDetails { get; set; }
        public virtual DbSet<MenuDetails> MenuDetails { get; set; }
        //public virtual DbSet<MenuCategory> MenuCategory { get; set; }
        public virtual DbSet<UserDetails> UserDetails { get; set; }

        public virtual DbSet<DieDetails> DieDetails { get; set; }
        public virtual DbSet<DieFitem> DieFitem { get; set; }
        public virtual DbSet<BranchDetails> BranchDetails { get; set; }
        public virtual DbSet<ProductionProcessDetails> ProductionProcessDetails { get; set; }
        public virtual DbSet<ProductDetails> ProductDetails { get; set; }
        public DbSet<TblMasterCodeRM> TblMasterCodeRM { get; set; }
        public DbSet<ViewMasterCodeRMList> ViewMasterCodeRMList { get; set; }
        public virtual DbSet<ProductMultipleColor> ProductMultipleColor { get; set; }
        public virtual DbSet<ProductMultipleSize> ProductMultipleSize { get; set; }
        public virtual DbSet<ProductProcess> ProductProcess { get; set; }
        public virtual DbSet<BrandDetails> BrandDetails { get; set; }
        public virtual DbSet<IssuedByDetails> IssuedByDetails { get; set; }
        public virtual DbSet<LabelDetails> LabelDetails { get; set; }
        public virtual DbSet<ProductSizeDetails> ProductSizeDetails { get; set; }
        public virtual DbSet<RackMaster> RackMaster { get; set; }
        public virtual DbSet<TreatmentDetails> TreatmentDetails { get; set; }
        public virtual DbSet<WidthDetails> WidthDetails { get; set; }
        public virtual DbSet<GSMDetails> GSMDetails { get; set; }
        //public virtual DbSet<BuyerDetails> BuyerDetails { get; set; }
        public virtual DbSet<RItemSupp> RItemSupp { get; set; }
        public virtual DbSet<CurrencyDetails> CurrencyDetails { get; set; }
        public virtual DbSet<TrimmingDetails> TrimmingDetails { get; set; }
        public virtual DbSet<EmbossmentDetails> EmbossmentDetails { get; set; }
        public virtual DbSet<WaxDetails> WaxDetails { get; set; }
        public virtual DbSet<BackingDetails> BackingDetails { get; set; }
        public virtual DbSet<QuickTestDetails> QuickTestDetails { get; set; }
        public virtual DbSet<LiningDetails> LiningDetails { get; set; }
        public virtual DbSet<WashDetails> WashDetails { get; set; }
        public virtual DbSet<StitchingDetails> StitchingDetails { get; set; }
        public virtual DbSet<GroupDetails> GroupDetails { get; set; }
        public virtual DbSet<DesignerDetails> DesignerDetails { get; set; }
        public virtual DbSet<CountryDetails> CountryDetails { get; set; }
        public virtual DbSet<StateDetails> StateDetails { get; set; }
        public virtual DbSet<CityDetails> CityDetails { get; set; }
        public virtual DbSet<ConsigneeDetails> ConsigneeDetails { get; set; }
        public virtual DbSet<ProductCategoryDetails> ProductCategoryDetails { get; set; }
        public virtual DbSet<ProductSubCategoryDetails> ProductSubCategoryDetails { get; set; }
        public virtual DbSet<StickerDetials> StickerDetials { get; set; }
        public virtual DbSet<CareLabelDetails> CareLabelDetails { get; set; }
        public virtual DbSet<HandTagDetails> HandTagDetails { get; set; }
        public virtual DbSet<CartonDetails> CartonDetails { get; set; }
        public virtual DbSet<ChallanEsiDetails> ChallanEsiDetails { get; set; }
        public virtual DbSet<ChallanPfDetail> ChallanPfDetail { get; set; }
        public virtual DbSet<ClickProcessDetails> ClickProcessDetails { get; set; }
        public virtual DbSet<ClosingMaster> ClosingMaster { get; set; }
        public virtual DbSet<ClothDetails> ClothDetails { get; set; }
        public virtual DbSet<ColorDetails> ColorDetails { get; set; }
        public virtual DbSet<CompanyDetails> CompanyDetails { get; set; }
        public virtual DbSet<ComponentDetails> ComponentDetails { get; set; }
        public virtual DbSet<CreateJobCardMaster> CreateJobCardMaster { get; set; }
        public virtual DbSet<CuttingMaster> CuttingMaster { get; set; }

        public virtual DbSet<ExtraQtyPermission> ExtraQtyPermission { get; set; }
        public virtual DbSet<FgoodSupplier> FgoodSupplier { get; set; }
        public virtual DbSet<FinishDetails> FinishDetails { get; set; }
        public virtual DbSet<FinishMetalDetails> FinishMetalDetails { get; set; }
        public virtual DbSet<FinishReceive> FinishReceive { get; set; }
        public virtual DbSet<FitemQcentry> FitemQcentry { get; set; }
        public virtual DbSet<Fitting> Fitting { get; set; }
        public virtual DbSet<Gipmaster> Gipmaster { get; set; }
        public virtual DbSet<GoodsReceivedMaster> GoodsReceivedMaster { get; set; }
        public virtual DbSet<GroupName> GroupName { get; set; }
        public virtual DbSet<GspMaster> GspMaster { get; set; }
        public virtual DbSet<Idtable> Idtable { get; set; }
        public virtual DbSet<InpassMaster> InpassMaster { get; set; }
        public virtual DbSet<InsMaster> InsMaster { get; set; }
        public virtual DbSet<InsertRecord> InsertRecord { get; set; }
        public virtual DbSet<IssueRmOtherThanBomMaster> IssueRmOtherThanBomMaster { get; set; }
        public virtual DbSet<IssueRMForChangeChild> IssueRMForChangeChild { get; set; }
        public virtual DbSet<IssueRMforChangeMaster> IssueRMforChangeMaster { get; set; }
        public virtual DbSet<IssueRMforChangeItem> IssueRmforChangeItem { get; set; }
        public virtual DbSet<Journal> Journal { get; set; }
        public virtual DbSet<LabourCharge> LabourCharge { get; set; }
        public virtual DbSet<LabourTypeDetails> LabourTypeDetails { get; set; }
        public virtual DbSet<LeaveEncashment> LeaveEncashment { get; set; }
        public virtual DbSet<MakingChargesVoucher> MakingChargesVoucher { get; set; }
        public virtual DbSet<MchMaster> MchMaster { get; set; }
        public virtual DbSet<MenOutPass> MenOutPass { get; set; }
        public virtual DbSet<MessageForRmfeed> MessageForRmfeed { get; set; }
        public virtual DbSet<MessageForSend> MessageForSend { get; set; }
        public virtual DbSet<MessageMenu> MessageMenu { get; set; }
        public virtual DbSet<MetalPartDetails> MetalPartDetails { get; set; }
        public virtual DbSet<MonthDetail> MonthDetail { get; set; }
        public virtual DbSet<Nature> Nature { get; set; }
        public virtual DbSet<NatureOfGroup> NatureOfGroup { get; set; }
        public virtual DbSet<NonRetunableOutPassFitem> NonRetunableOutPassFitem { get; set; }
        public virtual DbSet<NonReturnableOutPassInvoiceMaster> NonReturnableOutPassInvoiceMaster { get; set; }
        public virtual DbSet<NropCpMaster> NropCpMaster { get; set; }
        public virtual DbSet<OrderCancel> OrderCancel { get; set; }
        public virtual DbSet<OrderMaster> OrderMaster { get; set; }
        public virtual DbSet<OrderReminder> OrderReminder { get; set; }
        public virtual DbSet<OrderShippment> OrderShippment { get; set; }
        public virtual DbSet<OutPassMaster> OutPassMaster { get; set; }
        public virtual DbSet<PanningDetails> PanningDetails { get; set; }
        public virtual DbSet<PFDetails> PFDetails { get; set; }


        public virtual DbSet<POSettingsDetails> POSettingsDetails { get; set; }
        public virtual DbSet<POMaster> Pomaster { get; set; }
        public virtual DbSet<POChild> POChild { get; set; }
        public virtual DbSet<POForSaleOrderDetails> POForSaleOrderDetails { get; set; }

        public virtual DbSet<PrdPlanDetails> PrdPlanDetails { get; set; }
        public virtual DbSet<PriceQuote> PriceQuote { get; set; }
        public virtual DbSet<PurchaseVoucherMaster> PurchaseVoucherMaster { get; set; }
        public virtual DbSet<QcInProcess> QcInProcess { get; set; }
        public virtual DbSet<QualityDetails> QualityDetails { get; set; }
        public virtual DbSet<ReadymadeReceiving> ReadymadeReceiving { get; set; }
        public virtual DbSet<ReciptsFromBuyerMaster> ReciptsFromBuyerMaster { get; set; }
        public virtual DbSet<RitemMaster> RitemMaster { get; set; }
        public virtual DbSet<RMSubCategory> RMSubCategory { get; set; }
        public virtual DbSet<RMCategory> RMCategory { get; set; }
        public virtual DbSet<TblRMLeadTimeSetUp> TblRMLeadTimeSetUp { get; set; }
        public virtual DbSet<ViewCategoryWiseLeadTimeSetUp> ViewCategoryWiseLeadTimeSetUp { get; set; }
        public virtual DbSet<ViewRMWiseLeadTimeSetUp> ViewRMWiseLeadTimeSetUp { get; set; }
        //public virtual DbSet<SalaryDetailsMaster> SalaryDetailsMaster { get; set; }
        // public virtual DbSet<SalaryStructMaster> SalaryStructMaster { get; set; }
        public virtual DbSet<ShapeDetails> ShapeDetails { get; set; }
        public virtual DbSet<SipMaster> SipMaster { get; set; }
        public virtual DbSet<SizeDetails> SizeDetails { get; set; }
        public virtual DbSet<SkiveingDetails> SkiveingDetails { get; set; }
        public virtual DbSet<SkivingMaster> SkivingMaster { get; set; }
        public virtual DbSet<SplittingMaster> SplittingMaster { get; set; }
        public virtual DbSet<Staff> Staff { get; set; }
        public virtual DbSet<Stone> Stone { get; set; }
        public virtual DbSet<StoreKeepingRmchangeMaster> StoreKeepingRmchangeMaster { get; set; }
        public virtual DbSet<StructureDetails> StructureDetails { get; set; }
        public virtual DbSet<SelectionDetails> SelectionDetails { get; set; }
        public virtual DbSet<SupervisorDetails> SupervisorDetails { get; set; }
        public virtual DbSet<SupplierDetails> SupplierDetails { get; set; }
        public virtual DbSet<TempTable> TempTable { get; set; }
        public virtual DbSet<ThicknessDetails> ThicknessDetails { get; set; }
        public virtual DbSet<TransportDetails> TransportDetails { get; set; }
        public virtual DbSet<TypeOfColourDetails> TypeOfColourDetails { get; set; }
        public virtual DbSet<UnitDetails> UnitDetails { get; set; }
        public virtual DbSet<WeekDays> WeekDays { get; set; }
        public virtual DbSet<WeekNumber> WeekNumber { get; set; }
        public virtual DbSet<AdhesiveDetails> AdhesiveDetails { get; set; }

        public virtual DbSet<CostingMaster> CostingMaster { get; set; }
        public virtual DbSet<CostingRM> CostingRM { get; set; }
        public virtual DbSet<CostingElementDetails> CostingElementDetails { get; set; }
        public virtual DbSet<CostingEl> CostingEl { get; set; }
        public virtual DbSet<CostingRMComponent> CostingRMComponent { get; set; }
        public virtual DbSet<CostingSizeRM> CostingSizeRM { get; set; }
        public virtual DbSet<TempCostigIDsForUpdateCosting> TempCostigIDsForUpdateCosting { get; set; }

        public virtual DbSet<FOBCIFDetails> FOBCIFDetails { get; set; }
        public virtual DbSet<EmailSettings> EmailSettings { get; set; }
        public virtual DbSet<EmailType> EmailType { get; set; }
        public virtual DbSet<EmailSendDetails> EmailSendDetails { get; set; }
        public virtual DbSet<OpeningStockDetails> OpeningStockDetails { get; set; }
        public virtual DbSet<StyleDetails> StyleDetails { get; set; }
        public virtual DbSet<ContractorDetails> ContractorDetails { get; set; }
        public virtual DbSet<TempPOChild> TempPOChild { get; set; }
        public virtual DbSet<WorkPlanMaster> WorkPlanMaster { get; set; }
        public virtual DbSet<WorkPlanChild> WorkPlanChild { get; set; }
        public virtual DbSet<IssueMaster> IssueMaster { get; set; }
        public virtual DbSet<IssueChild> IssueChild { get; set; }

        public virtual DbSet<GRNMaster> GRNMaster { get; set; }
        public virtual DbSet<GRNChild> GRNChild { get; set; }
        public virtual DbSet<GRNSetUp> GRNSetUp { get; set; }
        public virtual DbSet<GRNSetUpLog> GRNSetUpLog { get; set; }
        public virtual DbSet<GRNJWRMComsumption> GRNJWRMComsumption { get; set; }

        public virtual DbSet<ReceiveWPMaster> ReceiveWPMaster { get; set; }
        public virtual DbSet<StoreKeepingMaster> StoreKeepingMaster { get; set; }
        public virtual DbSet<StoreKeepingChild> StoreKeepingChild { get; set; }
        public virtual DbSet<PackingMaster> PackingMaster { get; set; }
        public virtual DbSet<PackingChild> PackingChild { get; set; }
        public virtual DbSet<PackingWeightDetails> PackingWeightDetails { get; set; }
        public virtual DbSet<InvoiceMaster> InvoiceMaster { get; set; }
        public virtual DbSet<InvoiceChild> InvoiceChild { get; set; }
        public virtual DbSet<PIMaster> PIMaster { get; set; }
        public virtual DbSet<PIChild> PIChild { get; set; }
        public virtual DbSet<CurrencyHistoryDetails> CurrencyHistoryDetails { get; set; }
        public virtual DbSet<CardsFolder_Details> CardsFolder_Details { get; set; }
        public virtual DbSet<SampleType> SampleType { get; set; }
        public virtual DbSet<SampleRoomDetails> SampleRoomDetails { get; set; }
        public virtual DbSet<PatternRoomDetails> PatternRoomDetails { get; set; }
        public virtual DbSet<SampleIssueDetails> SampleIssueDetails { get; set; }
        public virtual DbSet<PatternIssueDetails> PatternIssueDetails { get; set; }
        public virtual DbSet<Sample_Request> Sample_Request { get; set; }
        public virtual DbSet<StoreMasterDetails> StoreMasterDetails { get; set; }

        public virtual DbSet<MaritalStatusDetails> MaritalStatusDetails { get; set; }

        public virtual DbSet<FormNumberSettingsDetails> FormNumberSettingsDetails { get; set; }
        public virtual DbSet<ProductFile> ProductFile { get; set; }
        public virtual DbSet<GRNFile> GRNFile { get; set; }
        public virtual DbSet<SampleRM> SampleRM { get; set; }
        public virtual DbSet<ProductType> ProductType { get; set; }
        public virtual DbSet<ReserveStockMaster> ReserveStockMaster { get; set; }
        public virtual DbSet<CostingCurrencyDetails> CostingCurrencyDetails { get; set; }
        public virtual DbSet<ZipperMaster> ZipperMaster { get; set; }
        public virtual DbSet<SoleMaster> SoleMaster { get; set; }
        public virtual DbSet<UserRights> UserRights { get; set; }
        public virtual DbSet<OrderShippingDetails> OrderShippingDetails { get; set; }
        public virtual DbSet<Move_RMStock> Move_RMStock { get; set; }
        public virtual DbSet<AdjustmentRMDetails> AdjustmentRMDetails { get; set; }

        public virtual DbSet<SessionYear> SessionYear { get; set; }
        public virtual DbSet<YearDetails> YearDetails { get; set; }
        public virtual DbSet<MultiLevelSubCategory> MultiLevelSubCategory { get; set; }
        public virtual DbSet<DisplayPosition> DisplayPosition { get; set; }
        public virtual DbSet<UploadDetails> UploadDetails { get; set; }
        public virtual DbSet<ProcessExecutionMaster> ProcessExecutionMaster { get; set; }
        public virtual DbSet<ProcessExecutionChild> ProcessExecutionChild { get; set; }
        public virtual DbSet<ReturnRMWP> ReturnRMWP { get; set; }
        public virtual DbSet<ProcessRecvMaster> ProcessRecvMaster { get; set; }
        public virtual DbSet<ProcessRecvChild> ProcessRecvChild { get; set; }

        public virtual DbSet<RequestRM> RequestRM { get; set; }
        public virtual DbSet<RequestRMChild> RequestRMChild { get; set; }
        public virtual DbSet<RequestRMIssue> RequestRMIssue { get; set; }
        public virtual DbSet<RequestRMIssueChild> RequestRMIssueChild { get; set; }
        public virtual DbSet<ReturnRM> ReturnRM { get; set; }
        public virtual DbSet<ReturnRMChild> ReturnRMChild { get; set; }
        public virtual DbSet<ReturnRMRecv> ReturnRMRecv { get; set; }
        public virtual DbSet<ReturnRMRecvChild> ReturnRMRecvChild { get; set; }
        public virtual DbSet<RMMovement> RMMovement { get; set; }

        public virtual DbSet<ViewIssueRMForChange> ViewIssueRmForChange { get; set; }
        public virtual DbSet<ViewIssueRMForChangeMaster> ViewIssueRMForChangeMaster { get; set; }
        public virtual DbSet<ReturnToSupplier> ReturnToSupplier { get; set; }
        public virtual DbSet<RecvJW> RecvJW { get; set; }

        public virtual DbSet<UserType> UserType { get; set; }
        public virtual DbSet<RMBrandDetails> RMBrandDetails { get; set; }
        public virtual DbSet<ComponentGroupDetails> ComponentGroupDetails { get; set; }
        public virtual DbSet<HSNDetails> HSNDetails { get; set; }
        public virtual DbSet<PrintDetails> PrintDetails { get; set; }

        public virtual DbSet<POPaymentTerms> POPaymentTerms { get; set; }
        public virtual DbSet<PODeliveryTerms> PODeliveryTerms { get; set; }
        public virtual DbSet<POTransportDetails> POTransportDetails { get; set; }
        public virtual DbSet<ConstructionDetails> ConstructionDetails { get; set; }


        public virtual DbSet<EMPGenderDetails> EMPGenderDetails { get; set; }
        public virtual DbSet<HeelDetails> HeelDetails { get; set; }

        public virtual DbSet<BuyerConsigneeDetails> BuyerConsigneeDetails { get; set; }
        public virtual DbSet<BuyerBankDetails> BuyerBankDetails { get; set; }

        public virtual DbSet<DocumentTypeDetails> DocumentTypeDetails { get; set; }
        public virtual DbSet<RMFile> RMFile { get; set; }
        public virtual DbSet<BankDetails> BankDetails { get; set; }
        public virtual DbSet<DepartmentDetails> DepartmentDetails { get; set; }
        public virtual DbSet<GradeDetails> GradeDetails { get; set; }
        public virtual DbSet<DesignationDetails> DesignationDetails { get; set; }
        public virtual DbSet<GenderDetails> GenderDetails { get; set; }

        public virtual DbSet<ShoesCartonMaster> ShoesCartonMaster { get; set; }
        public virtual DbSet<ShoesCartonChild> ShoesCartonChild { get; set; }

        public virtual DbSet<ContractorPayment> ContractorPayment { get; set; }
        public virtual DbSet<ContractorPaymentChild> ContractorPaymentChild { get; set; }
        public virtual DbSet<ContractorAdvanceDetails> ContractorAdvanceDetails { get; set; }
        public virtual DbSet<TempTableDetails> TempTableDetails { get; set; }
        public virtual DbSet<ProcessChargeDetails> ProcessChargeDetails { get; set; }
        public virtual DbSet<ProcessChargeHistoryDetails> ProcessChargeHistoryDetails { get; set; }
        public virtual DbSet<ProductProcessPictures> ProductProcessPictures { get; set; }
        public virtual DbSet<RMSupplierPriceHistory> RMSupplierPriceHistory { get; set; }
        public virtual DbSet<RMStockAsOnDate> RMStockAsOnDate { get; set; }
        public virtual DbSet<SupplierCurrency> SupplierCurrency { get; set; }

        #region DBSet
        public virtual DbSet<InvoiceSettingDetails> InvoiceSettingDetails { get; set; }
        public virtual DbSet<OrderSheetClose> OrderSheetClose { get; set; }
        #endregion

        public virtual DbSet<CompanyBeneficiaryBankDetails> CompanyBeneficiaryBankDetails { get; set; }
        public virtual DbSet<CompanyIntermediaryBankDetails> CompanyIntermediaryBankDetails { get; set; }
        public virtual DbSet<BuyerCartonStickerTemplate> BuyerCartonStickerTemplate { get; set; }

        public virtual DbSet<RTSGRNMaster> RTSGRNMaster { get; set; }
        public virtual DbSet<RTSGRNChild> RTSGRNChild { get; set; }
        public virtual DbSet<RTSGRNMasterDelLog> RTSGRNMasterDelLog { get; set; }
        public virtual DbSet<RTSGRNChildDelLog> RTSGRNChildDelLog { get; set; }


        public virtual DbSet<DelLog_POApproval> DelLog_POApproval { get; set; }
        public virtual DbSet<RMProperties> RMProperties { get; set; }
        public virtual DbSet<RMPropertiesValue> RMPropertiesValue { get; set; }
        public virtual DbSet<RMPropertiesMapping> RMPropertiesMapping { get; set; }
        public virtual DbSet<RMChild> RMChild { get; set; }
        public virtual DbSet<RItemQuickTest> RItemQuickTest { get; set; }

        public virtual DbSet<StockTransferRequest> StockTransferRequest { get; set; }
        public virtual DbSet<StockTransferRequestChild> StockTransferRequestChild { get; set; }
        public virtual DbSet<StockTransferIssue> StockTransferIssue { get; set; }
        public virtual DbSet<StockTransferIssueChild> StockTransferIssueChild { get; set; }

        public virtual DbSet<ProductComponent> ProductComponent { get; set; }
        public virtual DbSet<ProductProcessCharge> ProductProcessCharge { get; set; }

        public virtual DbSet<ProductQCPointMaster> ProductQCPointMaster { get; set; }
        public virtual DbSet<ProductQC> ProductQC { get; set; }

        public virtual DbSet<RMComboMaster> RMComboMaster { get; set; }
        public virtual DbSet<RMComboChild> RMComboChild { get; set; }


        public virtual DbSet<UserAsSupervisorDetails> UserAsSupervisorDetails { get; set; }

        public virtual DbSet<IssueRMForSampleMaster> IssueRMForSampleMaster { get; set; }
        public virtual DbSet<IssueRMForSampleChild> IssueRMForSampleChild { get; set; }
        public virtual DbSet<POType> POType { get; set; }
        public virtual DbSet<MaterialReviewLog> MaterialReviewLog { get; set; }
        public virtual DbSet<RMGroupDetails> RMGroupDetails { get; set; }
        public virtual DbSet<DomesticInvoiceMaster> DomesticInvoiceMaster { get; set; }
        public virtual DbSet<DomesticInvoiceChild> DomesticInvoiceChild { get; set; }
        public virtual DbSet<DomesticInvoiceForPackingDetails> DomesticInvoiceForPackingDetails { get; set; }
        public virtual DbSet<UserBranch> UserBranch { get; set; }
        public virtual DbSet<BuyerBranch> BuyerBranch { get; set; }
        public virtual DbSet<IssueRateHistory> IssueRateHistory { get; set; }
        public virtual DbSet<PGPMaster> PGPMaster { get; set; }
        public virtual DbSet<PGPChild> PGPChild { get; set; }
        public virtual DbSet<PGPRecvMaster> PGPRecvMaster { get; set; }
        public virtual DbSet<PGPRecvChild> PGPRecvChild { get; set; }
        public virtual DbSet<LoginLogDetails> LoginLogDetails { get; set; }


        public virtual DbSet<CostingMasterDelLog> CostingMasterDelLog { get; set; }
        public virtual DbSet<CostingRMDelLog> CostingRMDelLog { get; set; }
        public virtual DbSet<CostingElDelLog> CostingElDelLog { get; set; }
        public virtual DbSet<CostingRMComponentDelLog> CostingRMComponentDelLog { get; set; }
        public virtual DbSet<CostingSizeRMDelLog> CostingSizeRMDelLog { get; set; }
        public virtual DbSet<CostingCurrencyDetailsDelLog> CostingCurrencyDetailsDelLog { get; set; }
        #endregion

        #region ViewsDBSet

        public virtual DbSet<ViewPOApprovalList> ViewPOApprovalList { get; set; }
        public virtual DbSet<ViewIssueComponentToNickelChild> ViewIssueComponentToNickelChild { get; set; }
        public virtual DbSet<ViewIssueComponentToNickelMaster> ViewIssueComponentToNickelMaster { get; set; }
        public virtual DbSet<ViewIssueComponentToNickle> ViewIssueComponentToNickle { get; set; }
        public virtual DbSet<ViewProductComponentOpeningStock> ViewProductComponentOpeningStock { get; set; }
        public virtual DbSet<ViewRMDepartmentWiseStock> ViewRMDepartmentWiseStock { get; set; }
        public virtual DbSet<ViewPartForDailyWorking> ViewPartForDailyWorking { get; set; }
        public virtual DbSet<ViewGRNMasterList> ViewGRNMasterList { get; set; }
        public virtual DbSet<ViewDailyProductionWorking> ViewDailyProductionWorking { get; set; }
        public virtual DbSet<ViewProductionSettingLog> ViewProductionSettingLog { get; set; }
        public virtual DbSet<ViewProductComponentStock> ViewProductComponentStock { get; set; }
        public virtual DbSet<ViewPartPrint> ViewPartPrint { get; set; }
        public virtual DbSet<ViewOperationCostForProductList> ViewOperationCostForProductList { get; set; }
        public virtual DbSet<ViewOperationCost> ViewOperationCost { get; set; }
        public virtual DbSet<ViewDailyProductionEntry> ViewDailyProductionEntry { get; set; }
        public virtual DbSet<ViewPart> ViewPart { get; set; }
        public virtual DbSet<ViewGRNBill> ViewGRNBill { get; set; }
        public virtual DbSet<ViewProductForList> ViewProductForList { get; set; }
        public virtual DbSet<ViewPOMasterList> ViewPOMasterList { get; set; }
        public virtual DbSet<ViewWPRequisitionRMDetails> ViewWPRequisitionRMDetails { get; set; }
        public virtual DbSet<ViewWPRequisitionDetailsList> ViewWPRequisitionDetailsList { get; set; }
        public virtual DbSet<ViewRequisitionMasterList> ViewRequisitionMasterList { get; set; }
        public virtual DbSet<ViewWPListForRequisition> ViewWPListForRequisition { get; set; }
        public virtual DbSet<ViewRackWiseRM> ViewRackWiseRM { get; set; }
        public virtual DbSet<ViewRequisitionDetails> ViewRequisitionDetails { get; set; }
        public virtual DbSet<ViewProductionSummary> ViewProductionSummary { get; set; }
        public virtual DbSet<ViewPOPrintWithScheduling> ViewPOPrintWithScheduling { get; set; }
        public virtual DbSet<ViewPORMSechduling> ViewPORMSechduling { get; set; }
        public virtual DbSet<ViewWPForRunnigPRNo> ViewWPForRunnigPRNo { get; set; }
        public virtual DbSet<ViewScrapUsesList> ViewScrapUsesList { get; set; }
        public virtual DbSet<ViewPOForImport> ViewPOForImport { get; set; }
        public virtual DbSet<ViewDashBoardRMMinLevel> ViewDashBoardRMMinLevel { get; set; }
        public virtual DbSet<ViewDashBoardDelayedOrder> ViewDashBoardDelayedOrder { get; set; }

        public virtual DbSet<ViewImportFormList> ViewImportFormList { get; set; }
        public virtual DbSet<ViewImportForm> ViewImportForm { get; set; }
        public virtual DbSet<ViewPGPRecvList> ViewPGPRecvList { get; set; }
        public virtual DbSet<ViewForPGPRecv> ViewForPGPRecv { get; set; }
        public virtual DbSet<ViewForPGPPrint> ViewForPGPPrint { get; set; }
        public virtual DbSet<ViewPGPList> ViewPGPList { get; set; }
        public virtual DbSet<ViewForStockTransferIssueNo> ViewForStockTransferIssueNo { get; set; }
        public virtual DbSet<ViewSaleOrderDetailsForPI> ViewSaleOrderDetailsForPI { get; set; }
        public virtual DbSet<ViewBalOrderNoForWP> ViewBalOrderNoForWP { get; set; }
        public virtual DbSet<ViewInvoiceList> ViewInvoiceList { get; set; }
        public virtual DbSet<ViewPackingForInvoice> ViewPackingForInvoice { get; set; }
        public virtual DbSet<ViewPIReports> ViewPIReports { get; set; }

        public virtual DbSet<ViewBuyerInstruction> ViewBuyerInstruction { get; set; }
        public virtual DbSet<ViewBalanceOrderForDispatchReport> ViewBalanceOrderForDispatchReport { get; set; }
        public virtual DbSet<ViewStoreMasterDetails> ViewStoreMasterDetails { get; set; }
        public virtual DbSet<ViewSampleRMForMaterialAnalysis> ViewSampleRMForMaterialAnalysis { get; set; }
        public virtual DbSet<ViewRMPriceSheet> ViewRMPriceSheet { get; set; }
        public virtual DbSet<ViewIssueRMForSampleReturn> ViewIssueRMForSampleReturn { get; set; }
        public virtual DbSet<ViewBalanceOrderForWP> ViewBalanceOrderForWP { get; set; }
        public virtual DbSet<ViewShowRMSizeCosting> ViewShowRMSizeCosting { get; set; }
        public virtual DbSet<ViewOrderItemsForPacking> ViewOrderItemsForPacking { get; set; }
        public virtual DbSet<ViewPackingMaster> ViewPackingMaster { get; set; }
        public virtual DbSet<ViewPackingChild> ViewPackingChild { get; set; }
        public virtual DbSet<ViewPackingCartons> ViewPackingCartons { get; set; }
        public virtual DbSet<ViewPackingWeight> ViewPackingWeight { get; set; }
        public virtual DbSet<ViewInvoice> ViewInvoice { get; set; }
        public virtual DbSet<ViewInvoiceChild> ViewInvoiceChild { get; set; }
        public virtual DbSet<ViewInvoicePrint> ViewInvoicePrint { get; set; }
        public virtual DbSet<ViewPI> ViewPI { get; set; }
        public virtual DbSet<ViewPIChild> ViewPIChild { get; set; }
        public virtual DbSet<ViewPIPrint> ViewPIPrint { get; set; }
        public virtual DbSet<ViewCurrencyHistory> ViewCurrencyHistory { get; set; }
        public virtual DbSet<ViewSampleRoom> ViewSampleRoom { get; set; }
        public virtual DbSet<ViewPatternRoomDetails> ViewPatternRoomDetails { get; set; }
        public virtual DbSet<ViewSampleIssue> ViewSampleIssue { get; set; }
        public virtual DbSet<ViewPatternIssueDetails> ViewPatternIssueDetails { get; set; }
        public virtual DbSet<ViewSample_Request> ViewSample_Request { get; set; }
        public virtual DbSet<ViewEmployeeDetails> ViewEmployeeDetails { get; set; }
        public virtual DbSet<ViewBelowMinimumLevel> ViewBelowMinimumLevel { get; set; }
        public virtual DbSet<ViewProductWithoutPhoto> ViewProductWithoutPhoto { get; set; }
        public virtual DbSet<ViewPODelay> ViewPODelay { get; set; }
        public virtual DbSet<ViewPODelaySum> ViewPODelaySum { get; set; }
        public virtual DbSet<ViewUnusedRMList> ViewUnusedRMList { get; set; }
        public virtual DbSet<VisitorRegistorDetails> VisitorRegistorDetails { get; set; }
        public virtual DbSet<ViewCostingPendingReport> ViewCostingPendingReport { get; set; }
        public virtual DbSet<ViewPOBalance> ViewPOBalance { get; set; }
        public virtual DbSet<ViewSampleRM> ViewSampleRM { get; set; }
        public virtual DbSet<ViewReserveStock> ViewReserveStock { get; set; }
        public virtual DbSet<ViewCostingCurrencyDetails> ViewCostingCurrencyDetails { get; set; }
        public virtual DbSet<ViewCostingCurrencyEdit> ViewCostingCurrencyEdit { get; set; }
        public virtual DbSet<ViewDieFitemDetails> ViewDieFitemDetails { get; set; }
        public virtual DbSet<ViewSaleOrderDetails> ViewSaleOrderDetails { get; set; }
        public virtual DbSet<ViewSaleOrder> ViewSaleOrder { get; set; }
        public virtual DbSet<ViewPOPrint> ViewPOPrint { get; set; }
        public virtual DbSet<ViewPOChild> ViewPOChild { get; set; }
        public virtual DbSet<ViewPOMaster> ViewPOMaster { get; set; }
        public virtual DbSet<ViewMenu> ViewMenu { get; set; }
        public virtual DbSet<ViewUserDetails> ViewUserDetails { get; set; }
        public virtual DbSet<ViewProductShow> ViewProductShow { get; set; }
        public virtual DbSet<ViewProductProcessDetails> ViewProductProcessDetails { get; set; }
        public virtual DbSet<ViewBrandDetails> ViewBrandDetails { get; set; }
        public virtual DbSet<ViewIssuedByDetails> ViewIssuedByDetails { get; set; }
        public virtual DbSet<ViewLabelDetails> ViewLabelDetails { get; set; }
        public virtual DbSet<ViewRackMaster> ViewRackMaster { get; set; }
        public virtual DbSet<ViewRMSubCategory> ViewRMSubCategory { get; set; }
        public virtual DbSet<ViewStateDetails> ViewStateDetails { get; set; }
        public virtual DbSet<ViewCityDetails> ViewCityDetails { get; set; }
        public virtual DbSet<ViewSupplierDetails> ViewSupplierDetails { get; set; }
        //
        public virtual DbSet<ViewProduct> ViewProduct { get; set; }
        public virtual DbSet<ViewSticker> ViewSticker { get; set; }
        public virtual DbSet<ViewCarelabel> ViewCarelabel { get; set; }
        public virtual DbSet<ViewHandTag> ViewHandTag { get; set; }
        public virtual DbSet<ViewRItemShow> ViewRItemShow { get; set; }
        public virtual DbSet<ViewRMList> ViewRMList { get; set; }
        public virtual DbSet<ViewShowCosting> ViewShowCosting { get; set; }
        public virtual DbSet<ViewCostingRM> ViewCostingRM { get; set; }
        public virtual DbSet<ViewCostingEL> ViewCostingEL { get; set; }
        public virtual DbSet<ViewRMSupplier> ViewRMSupplier { get; set; }
        public virtual DbSet<ViewEmailSettings> ViewEmailSettings { get; set; }
        public virtual DbSet<ViewSendEmail> ViewSendEmail { get; set; }
        public virtual DbSet<ViewOrderBOM> ViewOrderBOM { get; set; }
        public virtual DbSet<ViewOrderBOMSUM> ViewOrderBOMSUM { get; set; }
        public virtual DbSet<ViewOpStockDetails> ViewOpStockDetails { get; set; }
        public virtual DbSet<ViewItemBOM> ViewItemBOM { get; set; }
        public virtual DbSet<ViewContractorDetails> ViewContractorDetails { get; set; }
        public virtual DbSet<ViewWorkPlan> ViewWorkPlan { get; set; }
        public virtual DbSet<ViewWorkPlanChild> ViewWorkPlanChild { get; set; }
        public virtual DbSet<ViewWorkPlanBOM> ViewWorkPlanBOM { get; set; }
        public virtual DbSet<ViewIssueRMWP> ViewIssueRMWP { get; set; }

        public virtual DbSet<ViewGRNMaster> ViewGRNMaster { get; set; }
        public virtual DbSet<ViewGRNChild> ViewGRNChild { get; set; }
        public virtual DbSet<ViewGRN> ViewGRN { get; set; }
        public virtual DbSet<ViewGRNForStoreKeeping> ViewGRNForStoreKeeping { get; set; }
        public virtual DbSet<ViewPOForGRN> ViewPOForGRN { get; set; }

        public virtual DbSet<ViewGetRack> ViewGetRack { get; set; }
        public virtual DbSet<ViewReceiveWP> ViewReceiveWP { get; set; }
        public virtual DbSet<ViewRMStock> ViewRMStock { get; set; }
        public virtual DbSet<ViewRMStockRackWise> ViewRMStockRackWise { get; set; }
        public virtual DbSet<ViewUserRights> ViewUserRights { get; set; }
        public virtual DbSet<ViewSupplierPerformance> ViewSupplierPerformance { get; set; }
        public virtual DbSet<ViewSupplierPerformanceSumarray> ViewSupplierPerformanceSumarray { get; set; }
        public virtual DbSet<ViewMoveRMStock> ViewMoveRMStock { get; set; }
        public virtual DbSet<ViewAdjustmentRM> ViewAdjustmentRM { get; set; }
        public virtual DbSet<ViewSalaryStructure> ViewSalaryStructure { get; set; }
        public virtual DbSet<ViewProductSize> ViewProductSize { get; set; }
        public virtual DbSet<ViewProductCategory> ViewProductCategory { get; set; }
        public virtual DbSet<ViewProcessExecution> ViewProcessExecution { get; set; }
        public virtual DbSet<ViewReturnRMWP> ViewReturnRMWP { get; set; }
        public virtual DbSet<ViewProcessRecv> ViewProcessRecv { get; set; }

        public virtual DbSet<ViewReqRMList> ViewReqRMList { get; set; }
        public virtual DbSet<ViewRequestRM> ViewRequestRM { get; set; }
        public virtual DbSet<ViewRequestRMIssue> ViewRequestRMIssue { get; set; }
        public virtual DbSet<ViewRetRMList> ViewRetRMList { get; set; }
        public virtual DbSet<ViewReturnRMRecv> ViewReturnRMRecv { get; set; }
        public virtual DbSet<ViewStoreKeeping> ViewStoreKeeping { get; set; }

        public virtual DbSet<ViewWIP> ViewWIP { get; set; }
        public virtual DbSet<ViewCostingRMComponent> ViewCostingRMComponent { get; set; }
        public virtual DbSet<ViewCostingRMPrint> ViewCostingRMPrint { get; set; }

        public virtual DbSet<ViewRTS> ViewRTS { get; set; }
        public virtual DbSet<ViewComponentDetails> ViewComponentDetails { get; set; }

        public virtual DbSet<ViewHSNDetails> ViewHSNDetails { get; set; }
        public virtual DbSet<ViewBranchDetails> ViewBranchDetails { get; set; }
        public virtual DbSet<ViewRMLotRate> ViewRMLotRate { get; set; }

        public virtual DbSet<ViewProductFile> ViewProductFile { get; set; }
        public virtual DbSet<ViewRMFile> ViewRMFile { get; set; }
        public virtual DbSet<ViewGRNFile> ViewGRNFile { get; set; }
        public virtual DbSet<ViewBuyerBank> ViewBuyerBank { get; set; }
        public virtual DbSet<ViewBuyerConsignee> ViewBuyerConsignee { get; set; }
        public virtual DbSet<SupplierBankDetails> SupplierBankDetails { get; set; }
        public virtual DbSet<ViewSupplierBank> ViewSupplierBank { get; set; }
        public virtual DbSet<ViewShoesPacking> ViewShoesPacking { get; set; }
        public virtual DbSet<ViewSaleOrderChild> ViewSaleOrderChild { get; set; }
        public virtual DbSet<ViewShoesCartonChild> ViewShoesCartonChild { get; set; }
        public virtual DbSet<ViewShoesPackingChild> ViewShoesPackingChild { get; set; }
        public virtual DbSet<ViewProcessExecutionMaster> ViewProcessExecutionMaster { get; set; }

        public virtual DbSet<ViewProcessExecutionList> ViewProcessExecutionList { get; set; }
        public virtual DbSet<ViewProcessRecvMaster> ViewProcessRecvMaster { get; set; }

        public virtual DbSet<ViewProcessRecvList> ViewProcessRecvList { get; set; }
        public virtual DbSet<ViewContractorPayment> ViewContractorPayment { get; set; }
        public virtual DbSet<ViewContractorAdvanceDetails> ViewContractorAdvanceDetails { get; set; }
        public virtual DbSet<ViewContractorBalance> ViewContractorBalance { get; set; }
        public virtual DbSet<ViewProductListForProcessCharge> ViewProductListForProcessCharge { get; set; }
        public virtual DbSet<ViewProductProcessPictures> ViewProductProcessPictures { get; set; }

        public virtual DbSet<ViewDashBoardBuyerLastOrder> ViewDashBoardBuyerLastOrder { get; set; }
        public virtual DbSet<ViewDashBoardOrderToBeDeliver> ViewDashBoardOrderToBeDeliver { get; set; }

        public virtual DbSet<ViewWPQtyForNextProcess> ViewWPQtyForNextProcess { get; set; }
        public virtual DbSet<ViewRMLedger> ViewRMLedger { get; set; }
        public virtual DbSet<ViewProductionPacking> ViewProductionPacking { get; set; }

        public virtual DbSet<ViewCostingSizeRM> ViewCostingSizeRM { get; set; }

        public virtual DbSet<ViewCompanyBeneficiaryBankDetails> ViewCompanyBeneficiaryBankDetails { get; set; }
        public virtual DbSet<ViewCompanyIntermediaryBankDetails> ViewCompanyIntermediaryBankDetails { get; set; }

        public virtual DbSet<ViewRTSGRN> ViewRTSGRN { get; set; }

        public virtual DbSet<ViewRMPropertiesDetails> ViewRMPropertiesDetails { get; set; }
        public virtual DbSet<ViewRMPropertiesMapping> ViewRMPropertiesMapping { get; set; }
        public virtual DbSet<ViewRMChild> ViewRMChild { get; set; }

        public virtual DbSet<ViewStockTransferRequest> ViewStockTransferRequest { get; set; }
        public virtual DbSet<ViewStockTransferIssue> ViewStockTransferIssue { get; set; }

        public virtual DbSet<ViewProcessFinishGoodsStock> ViewProcessFinishGoodsStock { get; set; }

        public virtual DbSet<ViewProcessBOM> ViewProcessBOM { get; set; }
        public virtual DbSet<ViewPRNoForIssueRM> ViewPRNoForIssueRM { get; set; }

        public virtual DbSet<ViewProductDetails> ViewProductDetails { get; set; }
        public virtual DbSet<ViewProductComponent> ViewProductComponent { get; set; }
        public virtual DbSet<ViewJWForGRN> ViewJWForGRN { get; set; }

        public virtual DbSet<ViewProductProcessCharge> ViewProductProcessCharge { get; set; }
        public virtual DbSet<ViewSaleOrderWPStatus> ViewSaleOrderWPStatus { get; set; }

        public virtual DbSet<ViewProductQC> ViewProductQC { get; set; }
        public virtual DbSet<ViewRMSupplierPriceHistory> ViewRMSupplierPriceHistory { get; set; }

        public virtual DbSet<ViewOrderStatus> ViewOrderStatus { get; set; }
        public virtual DbSet<ViewProductProcess> ViewProductProcess { get; set; }

        public virtual DbSet<ViewRMStatus> ViewRMStatus { get; set; }
        public virtual DbSet<ViewWorkPlanBOMRuning> ViewWorkPlanBOMRuning { get; set; }
        public virtual DbSet<ViewSaleOrderItemBalBOM> ViewSaleOrderItemBalBOM { get; set; }


        public virtual DbSet<ViewSaleOrderList> ViewSaleOrderList { get; set; }
        #region DBSet View
        public virtual DbSet<ViewRunningProcessReport> ViewRunningProcessReport { get; set; }
        public virtual DbSet<ViewRunningPOList> ViewRunningPOList { get; set; }
        public virtual DbSet<ViewDelayedMaterial> ViewDelayedMaterial { get; set; }
        public virtual DbSet<ViewSaleOrderStatus> ViewSaleOrderStatus { get; set; }
        public virtual DbSet<ViewSaleOrderSheetClose> ViewSaleOrderSheetClose { get; set; }
        #endregion


        public virtual DbSet<ViewRMCombo> ViewRMCombo { get; set; }
        public virtual DbSet<ViewCostingProductForRMCombo> ViewCostingProductForRMCombo { get; set; }

        public virtual DbSet<ViewIssueRMForSampleMaster> ViewIssueRMForSampleMaster { get; set; }
        public virtual DbSet<ViewBalProcessForSupervisor> ViewBalProcessForSupervisor { get; set; }

        public virtual DbSet<ViewProductForCopyCosting> ViewProductForCopyCosting { get; set; }

        public virtual DbSet<ViewProductStock> ViewProductStock { get; set; }
        public virtual DbSet<ViewCostingList> ViewCostingList { get; set; }

        public virtual DbSet<ViewOrderNoWithBuyer> ViewOrderNoWithBuyer { get; set; }
        public virtual DbSet<ViewProcessListForContractorPayment> ViewProcessListForContractorPayment { get; set; }

        public virtual DbSet<ViewGRNList> ViewGRNList { get; set; }

        public virtual DbSet<ViewRMDeadStock> ViewRMDeadStock { get; set; }
        public virtual DbSet<ViewRMDeadStockBase> ViewRMDeadStockBase { get; set; }
        public virtual DbSet<ViewPackingChildForCreateInvoice> ViewPackingChildForCreateInvoice { get; set; }
        public virtual DbSet<ViewDailyMaterialIssueNote> ViewDailyMaterialIssueNote { get; set; }

        public virtual DbSet<ViewRMCategoryList> ViewRMCategoryList { get; set; }

        //public virtual DbSet<ViewDomesticInvoice> ViewDomesticInvoice { get; set; }
        public virtual DbSet<ViewDomesticInvoiceList> ViewDomesticInvoiceList { get; set; }
        public virtual DbSet<ViewPackingForDomesticInvoice> ViewPackingForDomesticInvoice { get; set; }

        public virtual DbSet<ViewLoginLogDetails> ViewLoginLogDetails { get; set; }
        public virtual DbSet<ProductStatus> ProductStatus { get; set; }
        public virtual DbSet<ProductOpStockLog> ProductOpStockLog { get; set; }
        #endregion

        //27-08-2024
        public virtual DbSet<QRDispatchStatusLog> QRDispatchStatusLog { get; set; }
        public virtual DbSet<DispatchChildLog> DispatchChildLog { get; set; }
        public virtual DbSet<POGateEntryChild> POGateEntryChild { get; set; }
        public virtual DbSet<POGateEntryMaster> POGateEntryMaster { get; set; }
        public virtual DbSet<POGateEntryFile> POGateEntryFile { get; set; }
        public virtual DbSet<ViewPOGateEntryMasterList> ViewPOGateEntryMasterList { get; set; }
        public virtual DbSet<TblUserDashBoard> TblUserDashBoard { get; set; }
        public virtual DbSet<TblDashBoardPoint> TblDashBoardPoints { get; set; }
        public virtual DbSet<ViewDashBoardProcessDelay> ViewDashBoardProcessDelay { get; set; }
        public virtual DbSet<ViewOrderConfirmationDaysForDash> ViewOrderConfirmationDaysForDash { get; set; }
        public virtual DbSet<ViewUserDashBoard> ViewUserDashBoard { get; set; }
        public virtual DbSet<ViewTodayDispatchSummary> ViewTodayDispatchSummary { get; set; }
        public virtual DbSet<ViewGRNApprovalList> ViewGRNApprovalList { get; set; }

        public virtual DbSet<ViewProductStockMasterFinishWise> ViewProductStockMasterFinishWise { get; set; }
        public virtual DbSet<ViewProductStockThicknessWise> ViewProductStockThicknessWise { get; set; }
        public virtual DbSet<ViewProductStockCatWise> ViewProductStockCatWise { get; set; }

        public virtual DbSet<ViewScanTrend> ViewScanTrend { get; set; }
        public virtual DbSet<ViewOngoingPacking> ViewOngoingPacking { get; set; }

        //27-08-2024

        //Pragya
        public virtual DbSet<ProductOpStockDetails> ProductOpStockDetails { get; set; }
        public virtual DbSet<ViewProductOpStockDetails> ViewProductOpStockDetails { get; set; }
        public virtual DbSet<ViewProductOPStockSummary> ViewProductOPStockSummary { get; set; }
        public virtual DbSet<DispatchMaster> DispatchMaster { get; set; }
        public virtual DbSet<DispatchChild> DispatchChild { get; set; }
        public virtual DbSet<ViewDispatchMasterList> ViewDispatchMasterList { get; set; }
        public virtual DbSet<ViewDispatchProductList> ViewDispatchProductList { get; set; }
        public virtual DbSet<ViewDispatchProductListForScanForm> ViewDispatchProductListForScanForm { get; set; }
        public virtual DbSet<ViewDispatchProductListForPrint> ViewDispatchProductListForPrint { get; set; }
        public virtual DbSet<ViewDispatchForCarpenterApp> ViewDispatchForCarpenterApp { get; set; }
        public virtual DbSet<QRPostToAppLog> QRPostToAppLog { get; set; }
        public virtual DbSet<ViewProductMinLevelReport> ViewProductMinLevelReport { get; set; }
        public virtual DbSet<ShiftDetails> ShiftDetails { get; set; }
        public virtual DbSet<ProductLedgerView> ProductLedgerView { get; set; }
        public virtual DbSet<ErrorCodeDetails> ErrorCodeDetails { get; set; }
        public virtual DbSet<ViewGradeChangeLog> ViewGradeChangeLog { get; set; }
        public virtual DbSet<ViewProductOpStockLog> ViewProductOpStockLog { get; set; }
        public virtual DbSet<TblPackDetails> TblPackDetails { get; set; }
        public virtual DbSet<TblPackRM> TblPackRM { get; set; }
        public virtual DbSet<ViewPackMasterList> ViewPackMasterList { get; set; }
        public virtual DbSet<ViewPackDetails> ViewPackDetails { get; set; }
        public virtual DbSet<MenuCategoryDetails> MenuCategoryDetails { get; set; }
        public virtual DbSet<OrderStockReservationMaster> OrderStockReservationMaster { get; set; }
        public virtual DbSet<OrderStockReservationChild> OrderStockReservationChild { get; set; }
        public virtual DbSet<ProductPOMaster> ProductPOMaster { get; set; }
        public virtual DbSet<ProductPOChild> ProductPOChild { get; set; }
        public virtual DbSet<ViewProductPO> ViewProductPO { get; set; }
        public virtual DbSet<ProductGRNMaster> ProductGRNMaster { get; set; }
        public virtual DbSet<ProductGRNChild> ProductGRNChild { get; set; }
        public virtual DbSet<ProductGRNQRLog> ProductGRNQRLog { get; set; }
        public virtual DbSet<ViewProductGRNList> ViewProductGRNList { get; set; }
        public virtual DbSet<ViewProductPOForProductGRN> ViewProductPOForProductGRN { get; set; }
        public virtual DbSet<ViewOrderStockReservation> ViewOrderStockReservation { get; set; }
        public virtual DbSet<TblDayLite> TblDayLite { get; set; }
        public virtual DbSet<OrderProductionPriority> OrderProductionPriority { get; set; }
        public virtual DbSet<ViewOrderProductionPriority> ViewOrderProductionPriority { get; set; }
        public virtual DbSet<TblPressMaster> TblPressMaster { get; set; }
        public virtual DbSet<ProductionPlanMaster> ProductionPlanMaster { get; set; }
        public virtual DbSet<ProductionPlanChild> ProductionPlanChild { get; set; }
        public virtual DbSet<DelLog_ProductDetails> DelLog_ProductDetails { get; set; }
        public virtual DbSet<ViewBalanceSaleOrderForScanning> ViewBalanceSaleOrderForScanning { get; set; }
        public virtual DbSet<ViewSaleOrderScanningItem> ViewSaleOrderScanningItem { get; set; }
        public virtual DbSet<ViewDispatchOrderString> ViewDispatchOrderString { get; set; }
        public virtual DbSet<ViewBalanceOrderWithStock> ViewBalanceOrderWithStock { get; set; }
        public virtual DbSet<ViewDispatchCount> ViewDispatchCount { get; set; }
        public virtual DbSet<ViewBalanceOrderWithScanQty> ViewBalanceOrderWithScanQty { get; set; }
        public virtual DbSet<ViewDispatchChild> ViewDispatchChild { get; set; }
        public virtual DbSet<ProductionSide> ProductionSide { get; set; }
        public virtual DbSet<ViewProductionPlanMaster> ViewProductionPlanMaster { get; set; }
        public virtual DbSet<ViewProductionPlanDetails> ViewProductionPlanDetails { get; set; }
        public virtual DbSet<ViewProductionPlanArticleWise> ViewProductionPlanArticleWise { get; set; }
        public virtual DbSet<PRDReportModel> PRDReportModel { get; set; }
        public virtual DbSet<PRDItemWiseReportModel> PRDItemWiseReportModel { get; set; }
        public virtual DbSet<ViewProductRackChangeLog> ViewProductRackChangeLog { get; set; }
        public virtual DbSet<ViewDispatchQR> ViewDispatchQR { get; set; }
        public virtual DbSet<ViewRMPOBalance> ViewRMPOBalance { get; set; }
        public virtual DbSet<ProductBrandChange> ProductBrandChange { get; set; }
        public virtual DbSet<BrandChangeByQRLog> BrandChangeByQRLog { get; set; }
        public virtual DbSet<ViewProductBrandChange> ViewProductBrandChange { get; set; }
        public virtual DbSet<ViewDispatchDeatils> ViewDispatchDeatils { get; set; }
        public virtual DbSet<ViewQCSummaryDateGradeWise> ViewQCSummaryDateGradeWise { get; set; }
        public virtual DbSet<ViewQCSummaryDateWise> ViewQCSummaryDateWise { get; set; }
        public virtual DbSet<ViewBalanceOrderForProduction> ViewBalanceOrderForProduction { get; set; }
        public virtual DbSet<ViewProductionPlanPackDetails> ViewProductionPlanPackDetails { get; set; }
        public virtual DbSet<ProductionPlanPack> ProductionPlanPack { get; set; }
        public virtual DbSet<TblTissueOrBarrier> TblTissueOrBarrier { get; set; }
        public virtual DbSet<TblRange> TblRange { get; set; }
        public virtual DbSet<TblRC> TblRC { get; set; }
        public virtual DbSet<ProductionPlanQC> ProductionPlanQC { get; set; }
        public virtual DbSet<TblProductIssuetToSample> TblProductIssuetToSample { get; set; }
        public virtual DbSet<ViewProductIssuetToSample> ViewProductIssuetToSample { get; set; }
        public virtual DbSet<ViewProductAgeing> ViewProductAgeing { get; set; }
        public virtual DbSet<TblMasterFinish> TblMasterFinish { get; set; }
        public virtual DbSet<ViewFinishMetalDetails> ViewFinishMetalDetails { get; set; }
        public virtual DbSet<TblProductPremiumType> TblProductPremiumType { get; set; }
        public virtual DbSet<ViewDateWiseProductIssuetToSample> ViewDateWiseProductIssuetToSample { get; set; }
        public virtual DbSet<DelLog_SaleOrderMaster> DelLog_SaleOrderMaster { get; set; }
        public virtual DbSet<SaleOrderCancelLog> SaleOrderCancelLog { get; set; }
        public virtual DbSet<ViewProductLastDispatch> ViewProductLastDispatch { get; set; }
        public virtual DbSet<ViewSaleTrend> ViewSaleTrend { get; set; }
        public virtual DbSet<ViewSaleMonthWise> ViewSaleMonthWise { get; set; }
        //public virtual DbSet<BuyerApprovalDetails> BuyerApprovalDetails { get; set; }
        //public virtual DbSet<ViewBuyerApprovalDetails> ViewBuyerApprovalDetails { get; set; }
        public virtual DbSet<TblSourceOfQR> TblSourceOfQR { get; set; }
        public virtual DbSet<ProductByQRCodeResult> ProductByQRCodeResult { get; set; }
        public virtual DbSet<SheetsReturnMaster> SheetsReturnMaster { get; set; }
        public virtual DbSet<SheetsReturnChild> SheetsReturnChild { get; set; }
        public virtual DbSet<ViewDispatchForReturnSheets> ViewDispatchForReturnSheets { get; set; }
        public virtual DbSet<ViewSheetsReturnProductList> ViewSheetsReturnProductList { get; set; }
        public virtual DbSet<ViewQuartineStockList> ViewQuartineStockList { get; set; }
        public virtual DbSet<ViewSheetsReturnMaster> ViewSheetsReturnMaster { get; set; }
        public virtual DbSet<ViewSheetsReturnQRList> ViewSheetsReturnQRList { get; set; }
        public DbSet<ViewSheetsReturnArticleWise> ViewSheetsReturnArticleWise { get; set; }
        public virtual DbSet<DelLog_SheetsReturnChild> DelLog_SheetsReturnChild { get; set; }
        public virtual DbSet<DelLog_ProductionPlan> DelLog_ProductionPlan { get; set; }
        public virtual DbSet<ViewDispatchProductWithQR> ViewDispatchProductWithQR { get; set; }
        public virtual DbSet<ViewDispatchForReceiveOrder> ViewDispatchForReceiveOrder { get; set; }
        public virtual DbSet<ProductionQCVerifyMaster> ProductionQCVerifyMaster { get; set; }
        public virtual DbSet<ProductionQCVerifyChild> ProductionQCVerifyChild { get; set; }
        public virtual DbSet<ViewProductionQCVerifyMaster> ViewProductionQCVerifyMaster { get; set; }
        public virtual DbSet<ViewProductionQCVerifyDetails> ViewProductionQCVerifyDetails { get; set; }
        public virtual DbSet<PRD_ViewBGradeDailyReport> PRD_ViewBGradeDailyReport { get; set; }
        public virtual DbSet<PRD_ViewLoadReport> PRD_ViewLoadReport { get; set; }
        public virtual DbSet<FactoryDetails> FactoryDetails { get; set; }
        public virtual DbSet<RecvOrderMaster> RecvOrderMaster { get; set; }
        public virtual DbSet<RecvOrderChild> RecvOrderChild { get; set; }
        public virtual DbSet<ViewReceiveOrderChildList> ViewReceiveOrderChildList { get; set; }
        public virtual DbSet<ViewReceiveOrderDetailsList> ViewReceiveOrderDetailsList { get; set; }
        public virtual DbSet<PRD_ViewPRDPlanSummarryThicknessWise> PRD_ViewPRDPlanSummarryThicknessWise { get; set; }
        public virtual DbSet<PRD_ViewFinishWiseReport> PRD_ViewFinishWiseReport { get; set; }
        public virtual DbSet<PRDReportType> PRDReportType { get; set; }

        public virtual DbSet<ProductionQCVerifyLog> ProductionQCVerifyLog { get; set; }
        #region ProductMaster
        public virtual DbSet<ProductHSNDetails> ProductHSNDetails { get; set; }
        public virtual DbSet<ProductColorDetails> ProductColorDetails { get; set; }
        public virtual DbSet<ProductTaxDetails> ProductTaxDetails { get; set; }
        public virtual DbSet<ProductUnitDetails> ProductUnitDetails { get; set; }
        public virtual DbSet<ViewProductHSNDetails> ViewProductHSNDetails { get; set; }
        public virtual DbSet<ProductVerify> ProductVerify { get; set; }
        public virtual DbSet<ViewProductVerifyDetails> ViewProductVerifyDetails { get; set; }
        public virtual DbSet<ViewDispatchCompleteProduct> ViewDispatchCompleteProduct { get; set; }
        public virtual DbSet<ViewBalanaceQRForQC> ViewBalanaceQRForQC { get; set; }
        #endregion

        #region Buyer
        public DbSet<BuyerCountryDetails> BuyerCountryDetails { get; set; }
        public DbSet<BuyerStateDetails> BuyerStateDetails { get; set; }
        public DbSet<BuyerCityDetails> BuyerCityDetails { get; set; }
        public virtual DbSet<BuyerDetails> BuyerDetails { get; set; }
        public virtual DbSet<BuyerApprovalDetails> BuyerApprovalDetails { get; set; }
        public virtual DbSet<ViewBuyerApprovalDetails> ViewBuyerApprovalDetails { get; set; }
        public virtual DbSet<ViewBuyerCityDetails> ViewBuyerCityDetails { get; set; }
        public virtual DbSet<ViewBuyerDetails> ViewBuyerDetails { get; set; }
        public virtual DbSet<ViewBuyerStateDetails> ViewBuyerStateDetails { get; set; }
        public virtual DbSet<BuyerType> BuyerType { get; set; }
        #endregion
        #region Invoice EntitiesDBSet
        public virtual DbSet<INV_DomesticInvoiceMaster> INV_DomesticInvoiceMaster { get; set; }
        public virtual DbSet<INV_DomesticInvoiceChild> INV_DomesticInvoiceChild { get; set; }
        public DbSet<INV_DispatchInvoice> INV_DispatchInvoice { get; set; }
        public DbSet<INV_DomesticApproval> INV_DomesticApproval { get; set; }
        public virtual DbSet<INV_ViewDomesticInvoicePendingList> INV_ViewDomesticInvoicePendingList { get; set; }
        #endregion
        #region Invoice ViewsDBSet
        public virtual DbSet<INV_ViewProductDetails> INV_ViewProductDetails { get; set; }
        public virtual DbSet<INV_ViewDispatchMasterList> INV_ViewDispatchMasterList { get; set; }
        public virtual DbSet<INV_ViewDispatchProductList> INV_ViewDispatchProductList { get; set; }
        public virtual DbSet<ViewDomesticTaxSummary> ViewDomesticTaxSummary { get; set; }
        public virtual DbSet<ViewDomesticInvoice> ViewDomesticInvoice { get; set; }
        public virtual DbSet<INV_ViewDomesticInvoiceList> INV_ViewDomesticInvoiceList { get; set; }
        #endregion

        #region EInvoice
        public virtual DbSet<ViewForEInvoicePost> ViewForEInvoicePost { get; set; }
        public virtual DbSet<GSTZENResponse> GSTZENResponse { get; set; }
        #endregion

        #region Dryer Plan
        public virtual DbSet<TblDryerPlanMaster> TblDryerPlanMaster { get; set; }
        public virtual DbSet<TblDryerPlanChild> TblDryerPlanChild { get; set; }
        public virtual DbSet<TblDryerDailyEntryMaster> TblDryerDailyEntryMaster { get; set; }
        public virtual DbSet<TblDryerDailyEntryChild> TblDryerDailyEntryChild { get; set; }
        public virtual DbSet<TblDryerType> TblDryerType { get; set; }
        public virtual DbSet<ViewOrderForDryerPlan> ViewOrderForDryerPlan { get; set; }
        public virtual DbSet<ViewDryerPlanMasterList> ViewDryerPlanMasterList { get; set; }
        public virtual DbSet<ViewDryerPlanDetails> ViewDryerPlanDetails { get; set; }
        public virtual DbSet<ViewDryerPlanPrint> ViewDryerPlanPrint { get; set; }

        public virtual DbSet<ViewDryerDailyEntryDetails> ViewDryerDailyEntryDetails { get; set; }
        public virtual DbSet<ViewDryerPlanForDryerEntry> ViewDryerPlanForDryerEntry { get; set; }
        public virtual DbSet<ViewDryerPlanForDryerEntryChild> ViewDryerPlanForDryerEntryChild { get; set; }
        public virtual DbSet<ViewDryerDailyEntryMasterList> ViewDryerDailyEntryMasterList { get; set; }
        public virtual DbSet<ViewMISDispatchList> ViewMISDispatchList { get; set; }
        public virtual DbSet<ViewACRoomStock> ViewACRoomStock { get; set; }
        public virtual DbSet<TblDailyCuttingEntryMaster> TblDailyCuttingEntryMaster { get; set; }
        public virtual DbSet<TblDailyCuttingEntryChild> TblDailyCuttingEntryChild { get; set; }
        public virtual DbSet<TblKraftPaperCuttingPlanMaster> TblKraftPaperCuttingPlanMaster { get; set; }
        public virtual DbSet<TblKraftPaperCuttingPlanChild> TblKraftPaperCuttingPlanChild { get; set; }
        public virtual DbSet<ViewKraftPaperCuttingPlanMaster> ViewKraftPaperCuttingPlanMaster { get; set; }
        public virtual DbSet<ViewDailyCuttingPlanMasterList> ViewDailyCuttingPlanMasterList { get; set; }
        public virtual DbSet<ViewDailyCuttingPlanList> ViewDailyCuttingPlanList { get; set; }
        public virtual DbSet<ViewKraftPaperCuttingPlanDetails> ViewKraftPaperCuttingPlanDetails { get; set; }
        public virtual DbSet<ViewKraftPaperCuttingChild> ViewKraftPaperCuttingChild { get; set; }
        //public virtual DbSet<ViewDryerPlanList> ViewDryerPlanList { get; set; }
        //public virtual DbSet<ViewPlanSheetsForDryer> ViewPlanSheetsForDryer { get; set; }
        //public virtual DbSet<ViewDryerPlanQtyPlanWise> ViewDryerPlanQtyPlanWise { get; set; }
        //public virtual DbSet<ViewDryerPlanNoDetails> ViewDryerPlanNoDetails { get; set; }
        //public virtual DbSet<ViewOrderForDryer> ViewOrderForDryer { get; set; }
        //public virtual DbSet<ViewOrderForDryerSum> ViewOrderForDryerSum { get; set; }
        #endregion 

        public virtual DbSet<ViewSaleMonthCategoryWise> ViewSaleMonthCategoryWise { get; set; }
        public virtual DbSet<ViewBalanceOrderWithSumQty> ViewBalanceOrderWithSumQty { get; set; }
        public virtual DbSet<ViewSaleOrderDetailsForSummary> ViewSaleOrderDetailsForSummary { get; set; }
        public virtual DbSet<QRScrapLog> QRScrapLog { get; set; }
        public virtual DbSet<ViewFillOrderForDispatch> ViewFillOrderForDispatch { get; set; }
        public virtual DbSet<ViewOrderForScan> ViewOrderForScan { get; set; }
        public virtual DbSet<ViewProductMovement> ViewProductMovement { get; set; }
        public DbSet<RMConsumptionDetail> RMConsumptionDetails { get; set; }
        public virtual DbSet<WorkerProfile> WorkerProfile { get; set; }
        public virtual DbSet<WorkerDetails> WorkerDetails { get; set; }
        public virtual DbSet<ViewWorker> ViewWorker { get; set; }
        public virtual DbSet<ScrapProcessMaster> ScrapProcessMaster { get; set; }
        public virtual DbSet<ScrapProcessChild> ScrapProcessChild { get; set; }
        public virtual DbSet<SPLH_PRDPlanMaster> SPLH_PRDPlanMaster { get; set; }
        public virtual DbSet<SPLH_PRDPlanChild> SPLH_PRDPlanChild { get; set; }
        public virtual DbSet<ViewSPLH_PRDPlanDetailsList> ViewSPLH_PRDPlanDetailsList { get; set; }
        public virtual DbSet<ViewScrapProcessList> ViewScrapProcessList { get; set; }
        public DbSet<TblProductionScrap> TblProductionScrap { get; set; }
        public DbSet<ViewProductionScrapList> ViewProductionScrapList { get; set; }
        public virtual DbSet<ViewBalanceOrderWithDispatchQty> ViewBalanceOrderWithDispatchQty { get; set; }

        #region Chemical Consumption
        public virtual DbSet<CH_PaperType> CH_PaperType { get; set; }
        public virtual DbSet<CH_CompositionType> CH_CompositionType { get; set; }
        public virtual DbSet<CH_BatchCompositionMaster> CH_BatchCompositionMaster { get; set; }
        public virtual DbSet<CH_BatchCompositionChild> CH_BatchCompositionChild { get; set; }
        public virtual DbSet<CH_SheetsPerBatchMapping> CH_SheetsPerBatchMapping { get; set; }
        public virtual DbSet<CH_ViewSheetsPerBatchMapping> CH_ViewSheetsPerBatchMapping { get; set; }
        public virtual DbSet<CH_BatchMaster> CH_BatchMaster { get; set; }
        public virtual DbSet<CH_BatchChild> CH_BatchChild { get; set; }
        public virtual DbSet<CH_ViewBatchComposition> CH_ViewBatchComposition { get; set; }
        public virtual DbSet<CH_ViewBatchMasterList> CH_ViewBatchMasterList { get; set; }
        public virtual DbSet<CH_ViewBatchDetails> CH_ViewBatchDetails { get; set; }
        public virtual DbSet<CH_TankDipping> CH_TankDipping { get; set; }
        public virtual DbSet<CH_ViewTankDipping> CH_ViewTankDipping { get; set; }
        public virtual DbSet<CH_ViewDippingReport> CH_ViewDippingReport { get; set; }
        public virtual DbSet<CH_ViewBatchReport> CH_ViewBatchReport { get; set; }
        public virtual DbSet<CH_DailyProductionReport> CH_DailyProductionReport { get; set; }
        public virtual DbSet<CH_BatchConsumptionReport> CH_BatchConsumptionReport { get; set; }
        #endregion

        #region Kit
        public virtual DbSet<ViewDailyKitPRDDetails> ViewDailyKitPRDDetails { get; set; }
        public virtual DbSet<ViewDailyKitPRDList> ViewDailyKitPRDList { get; set; }
        public virtual DbSet<ViewKitList> ViewKitList { get; set; }
        public virtual DbSet<ViewKitDetailsList> ViewKitDetailsList { get; set; }

        public virtual DbSet<KitMaster> KitMaster { get; set; }
        public virtual DbSet<KitChild> KitChild { get; set; }
        public virtual DbSet<DailyKitPRDMaster> DailyKitPRDMaster { get; set; }
        public virtual DbSet<DailyKitPRDChild> DailyKitPRDChild { get; set; }
        #endregion

        #region Folder Production
        public virtual DbSet<TblFolderProduction> TblFolderProduction { get; set; }
        public virtual DbSet<TblFolderProductionChild> TblFolderProductionChild { get; set; }

        public DbSet<FolderCartonMaster> FolderCartonMaster { get; set; }
        public DbSet<FolderCartonChild> FolderCartonChild { get; set; }
        public virtual DbSet<ViewFolderProductionList> ViewFolderProductionList { get; set; }
        public virtual DbSet<ViewFolderProduction> ViewFolderProduction { get; set; }
        public virtual DbSet<FL_ViewFolderStock> FL_ViewFolderStock { get; set; }
        public virtual DbSet<ViewFolderCartonMaster> ViewFolderCartonMaster { get; set; }
        public virtual DbSet<ViewFolderCartonForPrint> ViewFolderCartonForPrint { get; set; }
        #endregion
        #region POP Dispatch
        public virtual DbSet<POPDispatchMaster> POPDispatchMaster { get; set; }
        public virtual DbSet<POPDispatchChild> POPDispatchChild { get; set; }
        public virtual DbSet<ViewPOPDispatchProductListForScanForm> ViewPOPDispatchProductListForScanForm { get; set; }
        public virtual DbSet<ViewPOPDispatchMasterList> ViewPOPDispatchMasterList { get; set; }
        public virtual DbSet<ViewPOPDispatchQR> ViewPOPDispatchQR { get; set; }
        public virtual DbSet<ViewPOPDispatchChild> ViewPOPDispatchChild { get; set; }
        public virtual DbSet<ViewPOPStock> ViewPOPStock { get; set; }
        public virtual DbSet<DelLog_POPDispatchChild> DelLog_POPDispatchChild { get; set; }
        public virtual DbSet<DelLog_POPDispatchMaster> DelLog_POPDispatchMaster { get; set; }
        #endregion
        #region EdgeBand Production
        public virtual DbSet<ViewEdgeBandStock> ViewEdgeBandStock { get; set; }
        #endregion
        public DbSet<Roles> Roles { get; set; }
        public DbSet<Employees> Employees { get; set; }
        public virtual DbSet<ViewEmployeeList> ViewEmployeeList { get; set; }
        public virtual DbSet<ViewSaleReportArticleWise> ViewSaleReportArticleWise { get; set; }

        #region IP Setup
        public virtual DbSet<TblUserIPSettings> TblUserIPSettings { get; set; }
        public virtual DbSet<ViewUserIPSettings> ViewUserIPSettings { get; set; }
        #endregion
        #region GatePass
        public virtual DbSet<ViewGatePassList> ViewGatePassList { get; set; }
        public virtual DbSet<TblGatePassMaster> TblGatePassMaster { get; set; }
        public virtual DbSet<TblGatePassChild> TblGatePassChild { get; set; }
        public virtual DbSet<GatePassTypeDetails> GatePassTypeDetails { get; set; }
        #endregion
        public virtual DbSet<ViewOrderSalesMenList> ViewOrderSalesMenList { get; set; }
        public virtual DbSet<ViewSalesMenMonthly> ViewSalesMenMonthly { get; set; }       

        #region MISReports
        public virtual DbSet<ProductStockSources> ProductStockSources { get; set; }
        public virtual DbSet<ViewProductStockOfAllUnit> ViewProductStockOfAllUnit { get; set; }
        public virtual DbSet<ViewAgingList> ViewAgingList { get; set; }
        public virtual DbSet<ViewDispatchSummaryDateBuyerWise> ViewDispatchSummaryDateBuyerWise { get; set; }
        public virtual DbSet<ViewSalesOrderPendingReport> ViewSalesOrderPendingReport { get; set; }
        public virtual DbSet<ViewLessSupplyReport> ViewLessSupplyReport { get; set; }

        #endregion

        #endregion

        #region SuperAdmin Dashboard
        public virtual DbSet<SaleOrderDashboardModel> SaleOrderDashboardModel { get; set; }
        public virtual DbSet<ProductionDashboardModel> ProductionDashboardModel { get; set; }
        public virtual DbSet<ProductionDashboard_QCTrendModel> ProductionDashboard_QCTrendModel { get; set; }
        public virtual DbSet<FinishGoodsDashboardModel> FinishGoodsDashboardModel { get; set; }
        public virtual DbSet<RMStockSummaryModel> RMStockSummaryModel { get; set; }
        public virtual DbSet<ArticleMovementDto> ArticleMovementDto { get; set; }
        public virtual DbSet<RMStockConsumptionSummary> RMStockConsumptionSummary { get; set; }
        public virtual DbSet<CategoryWiseQCSummaryForPRDDashBoard> CategoryWiseQCSummaryForPRDDashBoard { get; set; }
        public virtual DbSet<BelowAvgDispatchReportModel> BelowAvgDispatchReportModel { get; set; }
        #endregion
        public virtual DbSet<TblAcrylicProduction> TblAcrylicProduction { get; set; }
        public virtual DbSet<ViewAcrylicProductionList> ViewAcrylicProductionList { get; set; }
        public virtual DbSet<AllowedIPDetails> AllowedIPDetails { get; set; }

        #region Unit wise price set up
        public virtual DbSet<FactoryUnitLocation> FactoryUnitLocation { get; set; }
        public virtual DbSet<UnitWisePriceSetup> UnitWisePriceSetup { get; set; }
        public virtual DbSet<BuyerWisePriceSetup> BuyerWisePriceSetup { get; set; }
        public virtual DbSet<BuyerWisePriceSetupLog> BuyerWisePriceSetupLog { get; set; }
        public virtual DbSet<ViewUnitWisePriceSetup> ViewUnitWisePriceSetup { get; set; }
        public virtual DbSet<UnitWisePriceSetupLog> UnitWisePriceSetupLog { get; set; }
        public virtual DbSet<ViewUnitWiseWithBuyerWisePrices> ViewUnitWiseWithBuyerWisePrices { get; set; }
        #endregion
    }
}