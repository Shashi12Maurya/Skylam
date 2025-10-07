
Create VIEW [dbo].[ViewPOApprovalList]
AS
SELECT        dbo.POMaster.POID, dbo.POMaster.PONO, dbo.POMaster.PODate, dbo.POMaster.DLDate, dbo.POMaster.Amount, dbo.POMaster.BranchId, dbo.POMaster.SID, dbo.SupplierDetails.SupplierName, dbo.BranchDetails.BranchName, 
                         dbo.POMaster.CurrencyName, dbo.POMaster.CancelStatus, dbo.POMaster.IsApproved, dbo.POMaster.CID, dbo.POMaster.POTypeId, dbo.POType.POTypeName, dbo.POMaster.Sessionyear, dbo.POMaster.Buyerid, 
                         dbo.BranchDetails.BranchCode, dbo.POMaster.EmailDate AS EntryDate, ISNULL(dbo.BuyerDetails.BuyerName, N'-') AS BuyerName, dbo.POMaster.NetAmount, dbo.POMaster.ShipToId, BranchDetails_1.BranchName AS ShipTo, 
                         dbo.POMaster.ShipToAddress, UserDetails_1.UserName, dbo.POMaster.ApprovedDate, dbo.POMaster.ApprovedBy, dbo.UserDetails.UserName AS ApprovalName, dbo.POMaster.NewDate
FROM            dbo.POMaster INNER JOIN
                         dbo.SupplierDetails ON dbo.POMaster.SID = dbo.SupplierDetails.SupplierId INNER JOIN
                         dbo.BranchDetails ON dbo.POMaster.BranchId = dbo.BranchDetails.BranchID INNER JOIN
                         dbo.POType ON dbo.POMaster.POTypeId = dbo.POType.POTypeId INNER JOIN
                         dbo.BranchDetails AS BranchDetails_1 ON dbo.POMaster.ShipToId = BranchDetails_1.BranchID LEFT OUTER JOIN
                         dbo.UserDetails ON dbo.POMaster.ApprovedBy = dbo.UserDetails.UserId LEFT OUTER JOIN
                         dbo.UserDetails AS UserDetails_1 ON dbo.POMaster.UserID = UserDetails_1.UserId LEFT OUTER JOIN
                         dbo.BuyerDetails ON dbo.POMaster.Buyerid = dbo.BuyerDetails.BuyerId
WHERE        (dbo.POMaster.CancelStatus = 0) AND (dbo.POMaster.IsApproved = 0)
GO


