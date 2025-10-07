

ALTER VIEW [dbo].[ViewProductPOPrint]
AS
SELECT        dbo.ProductPOMaster.ProductPOId, dbo.ProductPOMaster.ProductPOSNo, dbo.ProductPOMaster.ProductPONo, dbo.ProductPOMaster.ProductPODate, dbo.ProductPOMaster.POTypeId, dbo.ProductPOMaster.BranchId, 
                         dbo.ProductPOMaster.SupplierId, dbo.ProductPOMaster.CurrencyId, dbo.ProductPOMaster.DLDate, dbo.ProductPOMaster.PaymentTerm, dbo.ProductPOMaster.DeliveryTerm, dbo.ProductPOMaster.Transport, 
                         dbo.ProductPOMaster.Remark, dbo.ProductPOMaster.Declaration, dbo.ProductPOMaster.ForAnyQuery, dbo.ProductPOMaster.TotalIGST, dbo.ProductPOMaster.TotalCGST, dbo.ProductPOMaster.TotalSGST, 
                         dbo.ProductPOMaster.AMTWords, dbo.ProductPOMaster.RMTotal, dbo.ProductPOMaster.TaxAmount, dbo.ProductPOMaster.TotalAmtAfterTax, dbo.ProductPOMaster.SH, dbo.ProductPOMaster.Freight, dbo.ProductPOMaster.Other,
                          dbo.ProductPOMaster.RoundOff, dbo.ProductPOMaster.NetAmount, dbo.ProductPOMaster.EntryDate, dbo.ProductPOMaster.SessionYear, dbo.ProductPOMaster.UserId, dbo.BranchDetails.BranchName, 
                         dbo.Currency_Details.CName, dbo.Currency_Details.CSName, dbo.SupplierDetails.SupplierName, dbo.SupplierDetails.SupplierCode, dbo.UserDetails.UserName, dbo.ProductPOChild.FItemId, dbo.ProductPOChild.HSNCode, 
                         dbo.ProductPOChild.ProductPOQty, dbo.ProductPOChild.ProductPORate, dbo.ProductPOChild.ProductPOAmount, dbo.ProductPOChild.TaxId, dbo.ProductPOChild.IGSTPer, dbo.ProductPOChild.IGSTAmt, 
                         dbo.ProductPOChild.CGSTPer, dbo.ProductPOChild.CGSTAmt, dbo.ProductPOChild.SGSTPer, dbo.ProductPOChild.SGSTAmt, dbo.ProductPOChild.AmtAfterTax, dbo.ProductDetails.Name, ISNULL(dbo.Unit_Details.USName, N'-') 
                         AS USName, dbo.ProductDetails.PhotoPath, dbo.SupplierDetails.SupplierAddress, dbo.SupplierDetails.StateId AS SupplierStateId, dbo.SupplierDetails.GSTN AS SupplierGSTN, dbo.BranchDetails.StateId AS BranchStateId, 
                         dbo.BranchDetails.Address AS BranchAddress, dbo.CompanyDetails.AddressOffice, dbo.CompanyDetails.AddressWork, dbo.CompanyDetails.CName AS CompanyName, dbo.CompanyDetails.UPTT AS CompanyGSTN
FROM            dbo.ProductPOMaster INNER JOIN
                         dbo.BranchDetails ON dbo.ProductPOMaster.BranchId = dbo.BranchDetails.BranchID INNER JOIN
                         dbo.Currency_Details ON dbo.ProductPOMaster.CurrencyId = dbo.Currency_Details.CID INNER JOIN
                         dbo.SupplierDetails ON dbo.ProductPOMaster.SupplierId = dbo.SupplierDetails.SupplierId INNER JOIN
                         dbo.UserDetails ON dbo.ProductPOMaster.UserId = dbo.UserDetails.UserId INNER JOIN
                         dbo.ProductPOChild ON dbo.ProductPOMaster.ProductPOId = dbo.ProductPOChild.ProductPOId INNER JOIN
                         dbo.ProductDetails ON dbo.ProductPOChild.FItemId = dbo.ProductDetails.FitemId LEFT OUTER JOIN
                         dbo.Unit_Details ON dbo.ProductDetails.UnitId = dbo.Unit_Details.UID CROSS JOIN
                         dbo.CompanyDetails
GO


