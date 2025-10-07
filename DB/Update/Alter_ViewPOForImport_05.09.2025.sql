
ALTER VIEW [dbo].[ViewPOForImport]
AS
SELECT        dbo.POChild.POChildID, dbo.POChild.POID, dbo.POChild.SNo, dbo.POChild.RItem_Id, dbo.POChild.Qty, dbo.POChild.Rate, dbo.POChild.Amount, dbo.RItem_Master.Code AS RMCode, dbo.RItem_Master.Full_Name, 
                         dbo.FuncImportQtySuppUnit(dbo.POChild.POChildID) AS ReceivedImportQty, dbo.POChild.Unit AS SuppUnit, dbo.POMaster.PONO, dbo.POChild.IGSTPer, dbo.POMaster.CID, dbo.POMaster.CurrencyName, 
                         dbo.Color_Details.CLName AS ColorName, dbo.SizeDetails.SizeName, dbo.POMaster.SID, dbo.POMaster.IsApproved
FROM            dbo.Color_Details RIGHT OUTER JOIN
                         dbo.POMaster INNER JOIN
                         dbo.POChild INNER JOIN
                         dbo.RItem_Master ON dbo.POChild.RItem_Id = dbo.RItem_Master.RItem_Id ON dbo.POMaster.POID = dbo.POChild.POID ON dbo.Color_Details.CLID = dbo.RItem_Master.CLID LEFT OUTER JOIN
                         dbo.SizeDetails ON dbo.RItem_Master.SizeID = dbo.SizeDetails.SizeID
GROUP BY dbo.POChild.POChildID, dbo.POChild.POID, dbo.POChild.SNo, dbo.POChild.RItem_Id, dbo.POChild.Qty, dbo.POChild.Rate, dbo.POChild.Amount, dbo.RItem_Master.Code, dbo.RItem_Master.Full_Name, dbo.POChild.Unit, 
                         dbo.POMaster.PONO, dbo.POChild.IGSTPer, dbo.POMaster.CID, dbo.POMaster.CurrencyName, dbo.Color_Details.CLName, dbo.SizeDetails.SizeName, dbo.POMaster.SID, dbo.POMaster.CancelStatus, dbo.POMaster.Complete, 
                         dbo.POMaster.POTypeId, dbo.POMaster.IsApproved
HAVING        (dbo.POMaster.CancelStatus = 0) AND (dbo.POMaster.Complete = 0) AND (dbo.POMaster.POTypeId = 4) AND (dbo.POMaster.IsApproved = 1)
GO


