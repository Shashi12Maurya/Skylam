

ALTER VIEW [dbo].[ViewPOPrint]
AS
SELECT        dbo.POMaster.POID, dbo.POMaster.PONO, dbo.POMaster.PODate, dbo.POMaster.DLDate, dbo.POMaster.SID, dbo.POMaster.Mode, dbo.POMaster.SRef, dbo.POMaster.ORf, dbo.POMaster.Dispatch, dbo.POMaster.Destination, 
                         dbo.POMaster.Terms, dbo.POMaster.Remark, dbo.POMaster.AMTWords, dbo.POMaster.Sessionyear, dbo.POMaster.UserID, dbo.POMaster.PoAgainstOrder, dbo.POMaster.IssuedBy, dbo.POMaster.OrderId, 
                         dbo.POMaster.ItemID, dbo.POMaster.ItemCode, dbo.POMaster.ChangeDilervery, dbo.POMaster.NewDate, dbo.POMaster.ReasonforChange, dbo.POMaster.CancelStatus, dbo.POMaster.ReasonforModify, 
                         dbo.POMaster.MultipleOrders, dbo.POMaster.POSerial, dbo.POMaster.RMTotal, dbo.POMaster.TaxAmount, dbo.POMaster.SH, dbo.POMaster.Other, dbo.POMaster.RoundOff, dbo.POMaster.NetAmount, dbo.POChild.POChildID, 
                         dbo.POChild.SNo, dbo.POChild.RItem_Id, dbo.POChild.Qty, dbo.POChild.Rate, dbo.POChild.Amount, dbo.POChild.Unit, dbo.POChild.RDesc, dbo.RItem_Master.Code, dbo.BranchDetails.BranchName AS CName, 
                         dbo.CompanyDetails.AddressOffice, dbo.CompanyDetails.AddressWork, dbo.CompanyDetails.Phone, dbo.CompanyDetails.Fax, dbo.CompanyDetails.Email, dbo.CompanyDetails.Web, dbo.CompanyDetails.CSTT, 
                         dbo.CompanyDetails.UPTT, dbo.CompanyDetails.TIN, dbo.CompanyDetails.PANNo, dbo.RMSubCategory.SubCategoryID, dbo.RMSubCategory.SubCategoryName, dbo.SupplierDetails.SupplierName, 
                         dbo.SupplierDetails.SupplierCode, dbo.SupplierDetails.SupplierAddress, dbo.SupplierDetails.ContactPerson, dbo.SupplierDetails.SupplierPhoneNo, dbo.SupplierDetails.SupplierMobileNo, dbo.SupplierDetails.SupplierFaxNo, 
                         dbo.SupplierDetails.SupplierEmail, dbo.SupplierDetails.SupplierWeb, dbo.SupplierDetails.SupplierPANNo, dbo.SupplierDetails.SupplierCSTNo, dbo.SupplierDetails.SupplierUPTTNo, dbo.SupplierDetails.SupplierTINNo, 
                         dbo.RItem_Master.Full_Name, dbo.RItem_Master.SuppCode, dbo.POMaster.Freight, dbo.CompanyDetails.POFooter1, dbo.CompanyDetails.POFooter2, dbo.POMaster.EmailStatus, dbo.POMaster.EmailDate, 
                         dbo.POMaster.Complete, dbo.RMSubCategory.CategoryID, dbo.POChild.HSNCode, dbo.TaxDetails.TaxId, dbo.TaxDetails.TaxPer, dbo.TaxDetails.TaxFullName, dbo.POChild.IGSTPer, dbo.POChild.IGSTAmt, dbo.POChild.CGSTPer,
                          dbo.POChild.CGSTAmt, dbo.POChild.SGSTPer, dbo.POChild.SGSTAmt, dbo.POChild.AmtAfterTax, dbo.BranchDetails.BranchName, dbo.BranchDetails.Address AS BranchAddress, dbo.SupplierDetails.GSTN AS SupplierGSTN, 
                         dbo.CompanyDetails.GSTN AS CompanyGSTN, dbo.POMaster.PaymentTerm, dbo.POMaster.DeliveryTerm, dbo.POMaster.Transport, dbo.POMaster.Declaration, dbo.POMaster.ForAnyQuery, dbo.POMaster.TotalIGST, 
                         dbo.POMaster.TotalCGST, dbo.POMaster.TotalSGST, dbo.POMaster.TotalAmtAfterTax, dbo.SupplierDetails.StateId AS SupplierStateId, dbo.BranchDetails.StateId AS BranchStateId, dbo.RItemSupp.SupplierRMCode, 
                         dbo.POChild.FactoryQty, dbo.POChild.FactoryUnit, dbo.POChild.ConversionFactor, dbo.RItem_Master.Title, dbo.POMaster.Buyerid, ISNULL(dbo.BuyerDetails.BuyerCode, N'-') AS BuyerName, dbo.BranchDetails.BranchID, 
                         dbo.POMaster.EmailDate AS EntryDate, dbo.RItem_Master.ActualPurPrice AS PCSWeightGrm, dbo.POChild.FactoryQty * dbo.RItem_Master.ActualPurPrice / 1000 AS PCSTotalWeightKg, dbo.POType.POTypeId, 
                         dbo.POType.POTypeName, dbo.POMaster.CurrencyName, dbo.POMaster.ApprovedBy, dbo.POMaster.IsApproved, dbo.POMaster.CID, dbo.Currency_Details.CSName, dbo.BranchDetails.BranchCode, dbo.POMaster.ShipToId, 
                         dbo.POMaster.ShipToAddress, BranchDetails_1.BranchName AS ShipTo, dbo.POChild.LineDiscountPer, dbo.POChild.LineDiscountAmount, dbo.POChild.ActualRate, dbo.POMaster.FreightTaxPer, 
                         dbo.POMaster.AfterTaxFreightAmt, dbo.POMaster.FreightTaxId, dbo.POSettingsDetails.TermsAndConditions, dbo.RItem_Master.RMLevelTermsCondition, dbo.RMCategory.CatLevelTermsCondition, 
                         dbo.UserDetails.UserName AS ApprovedName, UserDetails_1.UserName
FROM            dbo.POMaster INNER JOIN
                         dbo.POChild ON dbo.POMaster.POID = dbo.POChild.POID INNER JOIN
                         dbo.RItem_Master ON dbo.POChild.RItem_Id = dbo.RItem_Master.RItem_Id INNER JOIN
                         dbo.RMSubCategory ON dbo.RItem_Master.BelongTo = dbo.RMSubCategory.SubCategoryID INNER JOIN
                         dbo.SupplierDetails ON dbo.POMaster.SID = dbo.SupplierDetails.SupplierId INNER JOIN
                         dbo.TaxDetails ON dbo.POChild.TaxId = dbo.TaxDetails.TaxId INNER JOIN
                         dbo.BranchDetails ON dbo.POMaster.BranchId = dbo.BranchDetails.BranchID INNER JOIN
                         dbo.RItemSupp ON dbo.RItem_Master.RItem_Id = dbo.RItemSupp.RItem_Id AND dbo.SupplierDetails.SupplierId = dbo.RItemSupp.SupplierId INNER JOIN
                         dbo.POType ON dbo.POMaster.POTypeId = dbo.POType.POTypeId INNER JOIN
                         dbo.Currency_Details ON dbo.POMaster.CID = dbo.Currency_Details.CID INNER JOIN
                         dbo.BranchDetails AS BranchDetails_1 ON dbo.POMaster.ShipToId = BranchDetails_1.BranchID INNER JOIN
                         dbo.RMCategory ON dbo.RMSubCategory.CategoryID = dbo.RMCategory.CategoryID INNER JOIN
                         dbo.UserDetails ON dbo.RItem_Master.UserID = dbo.UserDetails.UserId LEFT OUTER JOIN
                         dbo.UserDetails AS UserDetails_1 ON dbo.POMaster.UserID = UserDetails_1.UserId LEFT OUTER JOIN
                         dbo.BuyerDetails ON dbo.POMaster.Buyerid = dbo.BuyerDetails.BuyerId CROSS JOIN
                         dbo.CompanyDetails CROSS JOIN
                         dbo.POSettingsDetails
GO


