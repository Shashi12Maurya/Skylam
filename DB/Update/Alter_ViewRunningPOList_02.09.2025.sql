

ALTER VIEW [dbo].[ViewRunningPOList]
AS
SELECT        dbo.POMaster.POID, dbo.POMaster.PONO, dbo.POMaster.PODate, dbo.SupplierDetails.SupplierName, dbo.SupplierDetails.SupplierId, dbo.POMaster.SID, dbo.POMaster.Complete, dbo.BranchDetails.BranchCode, 
                         dbo.POMaster.BranchId, dbo.UserDetails.UserName
FROM            dbo.POMaster INNER JOIN
                         dbo.SupplierDetails ON dbo.POMaster.SID = dbo.SupplierDetails.SupplierId INNER JOIN
                         dbo.BranchDetails ON dbo.POMaster.BranchId = dbo.BranchDetails.BranchID INNER JOIN
                         dbo.UserDetails ON dbo.POMaster.UserID = dbo.UserDetails.UserId
WHERE        (dbo.POMaster.Complete = 0) AND (dbo.POMaster.CancelStatus = 0)
GO


