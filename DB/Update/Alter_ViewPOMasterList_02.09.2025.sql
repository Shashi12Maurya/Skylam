
ALTER VIEW [dbo].[ViewPOMasterList]
AS
SELECT        dbo.POMaster.POID, dbo.POMaster.PONO, dbo.POMaster.PODate, dbo.POMaster.DLDate, dbo.POMaster.Amount, dbo.POMaster.BranchId, dbo.POMaster.SID, dbo.SupplierDetails.SupplierName, dbo.BranchDetails.BranchName, 
                         dbo.POMaster.CurrencyName, dbo.POMaster.CancelStatus, dbo.POMaster.IsApproved, dbo.POMaster.CID, dbo.POMaster.POTypeId, dbo.POType.POTypeName, dbo.POMaster.Sessionyear, dbo.POMaster.Buyerid, 
                         dbo.BranchDetails.BranchCode, dbo.POMaster.EmailDate AS EntryDate, ISNULL(dbo.BuyerDetails.BuyerName, N'-') AS BuyerName, dbo.POMaster.NetAmount, dbo.POMaster.ShipToId, BranchDetails_1.BranchName AS ShipTo, 
                         dbo.POMaster.ShipToAddress, dbo.UserDetails.UserName
FROM            dbo.POMaster INNER JOIN
                         dbo.SupplierDetails ON dbo.POMaster.SID = dbo.SupplierDetails.SupplierId INNER JOIN
                         dbo.BranchDetails ON dbo.POMaster.BranchId = dbo.BranchDetails.BranchID INNER JOIN
                         dbo.POType ON dbo.POMaster.POTypeId = dbo.POType.POTypeId INNER JOIN
                         dbo.BranchDetails AS BranchDetails_1 ON dbo.POMaster.ShipToId = BranchDetails_1.BranchID LEFT OUTER JOIN
                         dbo.UserDetails ON dbo.POMaster.UserID = dbo.UserDetails.UserId LEFT OUTER JOIN
                         dbo.BuyerDetails ON dbo.POMaster.Buyerid = dbo.BuyerDetails.BuyerId
GO


