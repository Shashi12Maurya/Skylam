USE [NewNS]
GO

/****** Object:  View [dbo].[ViewRMSale]    Script Date: 27-08-2025 12.57.58 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE VIEW [dbo].[ViewRMSale]
AS
SELECT        dbo.RMSaleMaster.RMSaleMasterId, dbo.RMSaleMaster.BranchId, dbo.RMSaleMaster.BuyerId, dbo.RMSaleMaster.RMSaleNo, dbo.RMSaleMaster.RMSaleSNo, dbo.RMSaleMaster.RMSaleDate, dbo.RMSaleMaster.NetAmount, 
                         dbo.RMSaleMaster.TotalIGST, dbo.RMSaleMaster.TotalCGST, dbo.RMSaleMaster.TotalSGST, dbo.RMSaleMaster.TotalAmountAfterTax, dbo.RMSaleMaster.Amtwords, dbo.RMSaleChild.RMSaleChildId, dbo.RMSaleChild.RItemId, 
                         dbo.RMSaleChild.SupplierId, dbo.RMSaleChild.RackId, dbo.RMSaleChild.LotNo, dbo.RMSaleChild.RMSaleQty, dbo.RMSaleChild.Rate, dbo.RMSaleChild.Amount, dbo.RMSaleChild.HSNCode, dbo.RMSaleChild.Tax, 
                         dbo.RMSaleChild.IGSTAmt, dbo.RMSaleChild.SGSTAmt, dbo.RMSaleChild.CGSTAmt, dbo.RMSaleChild.AmountAfterTax, dbo.BranchDetails.BranchName, dbo.BuyerDetails.BuyerName, dbo.BuyerDetails.BuyerCode, 
                         dbo.RItem_Master.Name, dbo.RItem_Master.Code, dbo.SupplierDetails.SupplierName, dbo.SupplierDetails.SupplierCode, dbo.RackMaster.RackNo, dbo.BranchDetails.BranchCode, dbo.RItem_Master.Full_Name
FROM            dbo.RMSaleMaster INNER JOIN
                         dbo.RMSaleChild ON dbo.RMSaleMaster.RMSaleMasterId = dbo.RMSaleChild.RMSaleMasterId INNER JOIN
                         dbo.BranchDetails ON dbo.RMSaleMaster.BranchId = dbo.BranchDetails.BranchID INNER JOIN
                         dbo.BuyerDetails ON dbo.RMSaleMaster.BuyerId = dbo.BuyerDetails.BuyerId INNER JOIN
                         dbo.RItem_Master ON dbo.RMSaleChild.RItemId = dbo.RItem_Master.RItem_Id INNER JOIN
                         dbo.SupplierDetails ON dbo.RMSaleChild.SupplierId = dbo.SupplierDetails.SupplierId INNER JOIN
                         dbo.RackMaster ON dbo.RMSaleChild.RackId = dbo.RackMaster.RackId
GO


