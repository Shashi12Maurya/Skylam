

ALTER VIEW [dbo].[ViewPOGateEntryMasterList]
AS
SELECT        dbo.POGateEntryMaster.POGateEntryMasterId, dbo.POGateEntryMaster.POGateEntryDate, dbo.POGateEntryMaster.POGateEntryNO, dbo.POGateEntryMaster.SerialNo, dbo.POGateEntryMaster.EntryDateTime, 
                         dbo.POGateEntryMaster.SupplierId, dbo.POGateEntryMaster.DriverName, dbo.POGateEntryMaster.VechileNO, dbo.POGateEntryMaster.MobileNo, dbo.POGateEntryMaster.Remark, dbo.POGateEntryMaster.POIDS, 
                         dbo.POGateEntryMaster.PONOS, dbo.POGateEntryMaster.UserId, dbo.POGateEntryMaster.SessionYear, dbo.SupplierDetails.SupplierName, dbo.ViewPOGateEntryFile.NoOfFiles, dbo.POGateEntryChild.POID, 
                         dbo.UserDetails.UserName
FROM            dbo.POGateEntryMaster INNER JOIN
                         dbo.SupplierDetails ON dbo.POGateEntryMaster.SupplierId = dbo.SupplierDetails.SupplierId INNER JOIN
                         dbo.ViewPOGateEntryFile ON dbo.POGateEntryMaster.POGateEntryMasterId = dbo.ViewPOGateEntryFile.POGateEntryId INNER JOIN
                         dbo.POGateEntryChild ON dbo.POGateEntryMaster.POGateEntryMasterId = dbo.POGateEntryChild.POGateEntryMasterId INNER JOIN
                         dbo.UserDetails ON dbo.POGateEntryMaster.UserId = dbo.UserDetails.UserId
GO


