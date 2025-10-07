ALTER VIEW [dbo].[ViewRMStock]
AS
WITH StockAgg AS
(
    SELECT 
        RItem_Id,
        StoreId    = ISNULL(StoreId, 0),
        StoreName  = ISNULL(StoreName, N'-'),
        BranchId   = ISNULL(BranchId, 0),
        BranchName = ISNULL(BranchName, N'-'),
        BranchCode = ISNULL(BranchCode, N'-'),
        SUM(ISNULL(CurrentStock, 0)) AS CurrentStock,
        SUM(ISNULL(CurrentStock * Rate, 0)) AS Amount
    FROM dbo.ViewRMStockRackWise
    GROUP BY 
        RItem_Id,
        ISNULL(StoreId, 0),
        ISNULL(StoreName, N'-'),
        ISNULL(BranchId, 0),
        ISNULL(BranchName, N'-'),
        ISNULL(BranchCode, N'-')
)
SELECT
    c.CategoryID,
    c.CategoryName,
    sc.SubCategoryID,
    sc.SubCategoryName,
    rm.BelongTo,
    rm.Code,
    rm.Full_Name,
    rm.CostUnit,
    ud.UName  AS CostUnitName,
    ud.USName AS CostUnitSName,
    rm.Title,
    rm.Min_Stock,
    rm.Max_Stock,
    ISNULL(sa.CurrentStock, 0) AS CurrentStock,
    ISNULL(sa.Amount, 0)       AS Amount,
    rm.Name,
    h.HSNId,
    h.HSNCode,
    t.TaxId,
    t.TaxFullName,
    t.TaxPer,
    rm.ConversionFactor,
    ud1.UName AS SUnit,
    sa.StoreId,
    sa.StoreName,
    sa.BranchId,
    sa.BranchName,
    sa.BranchCode,
    rm.SFG,
    rm.Max_Stock AS GRNAmount,
    rm.Op_Stock  AS GRNRate,
    rm.RItem_Id,
    v.POPL
FROM dbo.RItem_Master rm
INNER JOIN dbo.RMSubCategory sc ON rm.BelongTo = sc.SubCategoryID
INNER JOIN dbo.RMCategory c ON sc.CategoryID = c.CategoryID
INNER JOIN dbo.Unit_Details ud ON rm.CostUnit = ud.UID
INNER JOIN dbo.Unit_Details ud1 ON rm.PUnit = ud1.UID
INNER JOIN dbo.HSNDetails h ON rm.HSNId = h.HSNId
INNER JOIN dbo.TaxDetails t ON h.TaxId = t.TaxId
INNER JOIN dbo.ViewRItemShow v ON rm.RItem_Id = v.RItem_Id
LEFT JOIN StockAgg sa ON rm.RItem_Id = sa.RItem_Id;
GO
