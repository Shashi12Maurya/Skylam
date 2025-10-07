
ALTER VIEW [dbo].[ViewPOBalance]
AS
SELECT        dbo.POChild.POChildID, dbo.POChild.POID, dbo.POChild.Qty, dbo.POChild.Rate, dbo.POChild.Amount, dbo.POChild.Unit, dbo.POChild.FactoryQty, dbo.POChild.FactoryUnit, dbo.POChild.RItem_Id, dbo.POMaster.PONO, 
                         dbo.POMaster.PODate, dbo.POMaster.DLDate, dbo.POMaster.SID, dbo.RItem_Master.Name, dbo.RItem_Master.Code, dbo.SupplierDetails.SupplierName, dbo.POMaster.CancelStatus, 
                         dbo.FuncGRNQtySuppUnit(dbo.POChild.POChildID) AS GRNQtySuppUnit, dbo.FuncGRNQtyFUnit(dbo.POChild.POChildID) AS GRNQtyFUnit, dbo.BranchDetails.BranchID, dbo.BranchDetails.BranchName, 
                         dbo.POMaster.Sessionyear, dbo.RMSubCategory.SubCategoryID, dbo.RMSubCategory.SubCategoryName, dbo.RMCategory.CategoryID, dbo.RMCategory.CategoryName, dbo.POMaster.Complete, 
                         dbo.BranchDetails.BranchCode, dbo.RItem_Master.SuppCode AS SupplierCode, dbo.POMaster.UserID, dbo.UserDetails.UserName
FROM            dbo.RMSubCategory INNER JOIN
                         dbo.RMCategory ON dbo.RMSubCategory.CategoryID = dbo.RMCategory.CategoryID INNER JOIN
                         dbo.POChild INNER JOIN
                         dbo.POMaster ON dbo.POChild.POID = dbo.POMaster.POID INNER JOIN
                         dbo.RItem_Master ON dbo.POChild.RItem_Id = dbo.RItem_Master.RItem_Id INNER JOIN
                         dbo.SupplierDetails ON dbo.POMaster.SID = dbo.SupplierDetails.SupplierId INNER JOIN
                         dbo.BranchDetails ON dbo.POMaster.BranchId = dbo.BranchDetails.BranchID ON dbo.RMSubCategory.SubCategoryID = dbo.RItem_Master.BelongTo LEFT OUTER JOIN
                         dbo.UserDetails ON dbo.POMaster.UserID = dbo.UserDetails.UserId
WHERE        (dbo.POMaster.CancelStatus = 0) AND (dbo.POMaster.Complete = 0)
GO


