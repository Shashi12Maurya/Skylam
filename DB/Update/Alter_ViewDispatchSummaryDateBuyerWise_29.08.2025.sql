

ALTER VIEW [dbo].[ViewDispatchSummaryDateBuyerWise]
AS
SELECT        
    PC.ProductCategoryName, 
    SUM(DC.Quantity) AS Quantity, 
    BD.BuyerName, 
    BD.BuyerCode, 
    CAST(DM.DispatchCompleteDate AS DATE) AS DispatchCompleteDate, 
    BD.BuyerId, 
    0 AS Folders
FROM dbo.DispatchChild AS DC
INNER JOIN dbo.ProductDetails AS PD 
    ON DC.ProductId = PD.FitemId
INNER JOIN dbo.ProductCategory AS PC 
    ON PD.MasterBelongTo = PC.ProductCategoryID
INNER JOIN dbo.ProductSubCategory AS PSC 
    ON PD.BelongTo = PSC.ProductSubCategoryID
INNER JOIN dbo.DispatchMaster AS DM 
    ON DM.DispatchMasterId = DC.DispatchMasterId
INNER JOIN dbo.BuyerDetails AS BD 
    ON DM.BuyerId = BD.BuyerId
GROUP BY 
    PC.ProductCategoryName, 
    BD.BuyerName, 
    BD.BuyerCode, 
    CAST(DM.DispatchCompleteDate AS DATE), 
    BD.BuyerId

UNION ALL

-- Extra rows from ViewFolderCountSale
SELECT
    PC.ProductCategoryName,
VFS.FolderCount AS Quantity, 
    BD.BuyerName,
    BD.BuyerCode,
    VFS.POPDispatchCompleteDate AS DispatchCompleteDate,
    BD.BuyerId,
    VFS.FolderCount AS Folders
FROM dbo.ViewFolderCountSale VFS
INNER JOIN dbo.BuyerDetails AS BD
    ON BD.BuyerId = VFS.BuyerId
INNER JOIN dbo.ProductCategory AS PC
    ON PC.ProductCategoryID = VFS.ProductCategoryID
GO


