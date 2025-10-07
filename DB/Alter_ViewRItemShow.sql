USE [SKYDECOR]
GO



ALTER VIEW [dbo].[ViewRItemShow]
AS
SELECT        dbo.RMCategory.CategoryID, dbo.RMCategory.CategoryName, dbo.RMSubCategory.SubCategoryID, dbo.RMSubCategory.SubCategoryName, dbo.RItem_Master.RItem_Id, dbo.RItem_Master.Name, dbo.RItem_Master.Code, 
                         dbo.RItem_Master.BelongTo, dbo.RItem_Master.MasterBelongTo, dbo.RItem_Master.It_OR_Cat, dbo.RItem_Master.Finish, dbo.RItem_Master.Thickness, dbo.RItem_Master.Colour, dbo.RItem_Master.Shape, 
                         dbo.RItem_Master.NickleFree, dbo.RItem_Master.SizeName, dbo.RItem_Master.WireSize, dbo.RItem_Master.Design, dbo.RItem_Master.Stone, dbo.RItem_Master.Dim1, dbo.RItem_Master.Dim2, dbo.RItem_Master.Diameter, 
                         dbo.RItem_Master.PickThickness, dbo.RItem_Master.PUnit, dbo.RItem_Master.PucrhasePrice, dbo.RItem_Master.CostUnit, dbo.RItem_Master.CostPrice, dbo.RItem_Master.ConversionFactor, dbo.RItem_Master.Op_Stock, 
                         dbo.RItem_Master.Min_Stock, dbo.RItem_Master.Max_Stock, dbo.RItem_Master.WAS, dbo.RItem_Master.BOM_WAS_Percent, dbo.RItem_Master.PanningWay, dbo.RItem_Master.Stucture, dbo.RItem_Master.Washable, 
                         dbo.RItem_Master.AverageArea, dbo.RItem_Master.Selection, dbo.RItem_Master.StrenthTest, dbo.RItem_Master.Base, dbo.RItem_Master.DyedSpe, dbo.RItem_Master.EuNorms, dbo.RItem_Master.MinDeliveryDays, 
                         dbo.RItem_Master.Dnsity, dbo.RItem_Master.Session_year, dbo.RItem_Master.UserID, dbo.RItem_Master.ColorFast, dbo.RItem_Master.Description, dbo.RItem_Master.Cloth, dbo.RItem_Master.Metal, dbo.RItem_Master.Quality,
                          dbo.RItem_Master.Adhesive, dbo.RItem_Master.Cartoon, dbo.RItem_Master.Full_Name, dbo.RItem_Master.Purchase_Type, dbo.RItem_Master.ActualPUnit, dbo.RItem_Master.ActualPurPrice, dbo.RItem_Master.ActualCostUnit, 
                         dbo.RItem_Master.ActualCostPrice, dbo.RItem_Master.ActualConversionFactor, dbo.RItem_Master.RM_Code, dbo.RItem_Master.SuppCode, dbo.RItem_Master.Month_Year, dbo.RItem_Master.Title, 
                         dbo.RItem_Master.Max_Wastage, dbo.RItem_Master.Width, dbo.RItem_Master.GSM, dbo.RItem_Master.[Tape], dbo.RItem_Master.Valcro, dbo.Unit_Details.USName AS CostUnitSName, 
                         dbo.Unit_Details.UName AS CostUnitName, Unit_Details_1.UName AS PUnitName, Unit_Details_1.USName AS PUnitSName, dbo.RItem_Master.CreatedDate, dbo.RItem_Master.RMBrandId, 
                         ISNULL(dbo.RMBrandDetails.RMBrandName, N'-') AS RMBrandName, ISNULL(dbo.RMBrandDetails.RMBrandCode, N'-') AS RMBrandCode, ISNULL(dbo.RMBrandDetails.RMBrandDesc, N'-') AS RMBrandDesc, 
                         dbo.RItem_Master.HSNId, dbo.HSNDetails.HSNCode, dbo.HSNDetails.TaxId, dbo.TaxDetails.TaxName, dbo.TaxDetails.TaxPer, dbo.TaxDetails.TaxFullName, dbo.UserDetails.UserName, dbo.UserType.UserTypeId, 
                         dbo.RItem_Master.RMUpdateOn, dbo.RItem_Master.RMUpdateUser, dbo.RItem_Master.RMReviewOn, dbo.RItem_Master.RMReviewStatus, dbo.RItem_Master.RMReviewUser, ISNULL(UserDetails_1.UserName, N'-') 
                         AS RMUpdateUserName, ISNULL(UserDetails_2.UserName, '-') AS RMReviewUserName, dbo.FuncRMSuppMaxPrice(dbo.RItem_Master.RItem_Id) AS RMSuppMaxPrice, dbo.RMGroupDetails.RMGroupId, 
                         dbo.RMGroupDetails.RMGroupName, dbo.RMGroupDetails.InventryValuation ,dbo.FuncPOBalanceForPSBOM(dbo.RItem_Master.RItem_Id) AS POPL
FROM            dbo.RMCategory INNER JOIN
                         dbo.RMSubCategory ON dbo.RMCategory.CategoryID = dbo.RMSubCategory.CategoryID INNER JOIN
                         dbo.RItem_Master ON dbo.RItem_Master.BelongTo = dbo.RMSubCategory.SubCategoryID AND dbo.RItem_Master.MasterBelongTo = dbo.RMCategory.CategoryID INNER JOIN
                         dbo.Unit_Details ON dbo.RItem_Master.CostUnit = dbo.Unit_Details.UID INNER JOIN
                         dbo.Unit_Details AS Unit_Details_1 ON dbo.RItem_Master.PUnit = Unit_Details_1.UID INNER JOIN
                         dbo.HSNDetails ON dbo.RItem_Master.HSNId = dbo.HSNDetails.HSNId INNER JOIN
                         dbo.TaxDetails ON dbo.HSNDetails.TaxId = dbo.TaxDetails.TaxId INNER JOIN
                         dbo.UserDetails ON dbo.RItem_Master.UserID = dbo.UserDetails.UserId INNER JOIN
                         dbo.UserType ON dbo.UserDetails.UserTypeId = dbo.UserType.UserTypeId INNER JOIN
                         dbo.RMGroupDetails ON dbo.RMCategory.RMGroupId = dbo.RMGroupDetails.RMGroupId LEFT OUTER JOIN
                         dbo.UserDetails AS UserDetails_1 ON dbo.RItem_Master.RMUpdateUser = UserDetails_1.UserId LEFT OUTER JOIN
                         dbo.RMBrandDetails ON dbo.RItem_Master.RMBrandId = dbo.RMBrandDetails.RMBrandId LEFT OUTER JOIN
                         dbo.UserDetails AS UserDetails_2 ON dbo.RItem_Master.RMReviewUser = UserDetails_2.UserId
GO


