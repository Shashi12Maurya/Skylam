
ALTER VIEW [dbo].[ViewSupplierPerformance]
AS
SELECT DISTINCT 
                         dbo.POMaster.POID, dbo.POMaster.PONO, dbo.POMaster.DLDate, dbo.SupplierDetails.SupplierName, dbo.SupplierDetails.SupplierId, dbo.GRNMaster.GRNNO, dbo.GRNMaster.GRNDate, DATEDIFF(day, dbo.POMaster.DLDate, 
                         dbo.GRNMaster.GRNDate) AS Days, dbo.GRNChild.GRNID
FROM            dbo.POChild INNER JOIN
                         dbo.GRNChild ON dbo.POChild.POChildID = dbo.GRNChild.POChildID INNER JOIN
                         dbo.POMaster ON dbo.POChild.POID = dbo.POMaster.POID INNER JOIN
                         dbo.SupplierDetails ON dbo.POMaster.SID = dbo.SupplierDetails.SupplierId INNER JOIN
                         dbo.GRNMaster ON dbo.GRNChild.GRNID = dbo.GRNMaster.GRNID
WHERE        (dbo.GRNChild.GRNChildID =
                             (SELECT        ISNULL(MIN(GRNChildID), 0) AS Expr1
                               FROM            dbo.GRNChild AS GRNChild_1
                               WHERE        (POChildID = dbo.POChild.POChildID)))
GO


