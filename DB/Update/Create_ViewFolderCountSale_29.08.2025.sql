
CREATE VIEW [dbo].[ViewFolderCountSale]
AS
SELECT        
    DM.BuyerId, 
    PC.ProductCategoryID, 
    PC.ProductCategoryName, 
    COUNT(DISTINCT PDC.ProductId) AS FolderCount, 
    CONVERT(date, DM.POPDispatchCompleteDate) AS POPDispatchCompleteDate
FROM dbo.POPDispatchChild AS PDC
INNER JOIN dbo.POPDispatchMaster AS DM 
    ON PDC.POPDispatchMasterId = DM.POPDispatchMasterId
INNER JOIN dbo.ProductDetails AS PD 
    ON PDC.ProductId = PD.FitemId
INNER JOIN dbo.ProductCategory AS PC 
    ON PD.MasterBelongTo = PC.ProductCategoryID
WHERE PC.ProductCategoryID = 106
GROUP BY 
    DM.BuyerId, 
    PC.ProductCategoryID, 
    PC.ProductCategoryName, 
    CONVERT(date, DM.POPDispatchCompleteDate)
GO

