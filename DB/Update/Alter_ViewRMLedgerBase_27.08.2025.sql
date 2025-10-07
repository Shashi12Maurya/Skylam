


ALTER VIEW [dbo].[ViewRMLedgerBase]
AS

SELECT 'OP Stock Entry' RecordName,
		 1 RecordType,
		 'IN' OperationName,
		 99 OperationType,
		 OpeningStockID RecordMasterId,
		 EntryDate RecordDate,
		 '-' RecordNo,
		 UserID,
		 OpeningStockID RecordChildId,
		 RitemID RitemId,
		 SupplierID SupplierId,
		 RackID RackId,
		 LotNo,
		 OpeningStockQty INQty,
		 0 OUTQty,
		 Rate,
		 Amount,
		 OpeningStockQty Stock
FROM OpeningStockDetails

UNION
SELECT 'Store Keeping' RecordName,
		 2 RecordType,
		 'IN' OperationName,
		 99 OperationType,
		 S.StoreKeepingID RecordMasterId,
		 S.StoreKeepingDate RecordDate,
		 --GRNMaster.GRNNo RecordNo,
		 StoreKeepingNO RecordNo,
		 S.UserID,
		 StoreKeepingChildID RecordChildId,
		 RitemID RitemId,
		 StoreKeepingChild.SupplierID SupplierId,
		 RackID RackId,
		 StoreKeepingChild.LotNo,
		 StoreKeepingQty INQty,
		 0 OUTQty,
		 StoreKeepingChild.Rate,
		 (StoreKeepingQty*StoreKeepingChild.Rate) Amount,
		 0.0 Stock
FROM StoreKeepingChild INNER JOIN StoreKeepingMaster S on S.StoreKeepingID = StoreKeepingChild.StoreKeepingID
--INNER JOIN GRNChild ON GRNChild.GRNChildID = StoreKeepingChild.GRNChildID

UNION
SELECT 'Adjustment-Increase' RecordName,
		 3 RecordType,
		 'IN' OperationName,
		 99 OperationType,
		 AdjustmentRMStockID RecordMasterId,
		 AdjustmentDate RecordDate,
		 '-' RecordNo,
		 1 UserID,
		 AdjustmentRMStockID RecordChildId,
		 RitemID RitemId,
		 SupplierID SupplierId,
		 RackID RackId,
		 LotNo,
		 Quantity INQty,
		 0.0 OUTQty,
		 0.0 Rate,
		 0.0 Amount,
		 0.0 Stock
FROM [dbo].[AdjustmentRMDetails] WHERE StockType = 2 -- for increase

UNION
SELECT 'Return RM Recv' RecordName,
		 4 RecordType,
		 'IN' OperationName,
		 99 OperationType,
		 ReturnRMRecv.ReturnRMRecvID RecordMasterId,
		 ReturnRMRecv.ReturnRMRecvDate RecordDate,
		 ReturnRMRecv.ReturnRMRecvNo RecordNo,
		 ReturnRMRecv.UserID UserID,
		 ReturnRMRecvChild.ReturnRMRecvChildID RecordChildId,
		 ReturnRMRecvChild.RitemID RitemId,
		 ReturnRMRecvChild.SupplierId SupplierId,
		 ReturnRMRecvChild.RackId RackId,
		 ReturnRMRecvChild.LotNo,
		 ReturnRMRecvChild.ReturnQty INQty,
		 0.0 OUTQty,
		 0.0 Rate,
		 0.0 Amount,
		 0.0 Stock
FROM [dbo].[ReturnRMRecvChild] 
INNER JOIN  ReturnRMRecv ON ReturnRMRecvChild.ReturnRMRecvID = ReturnRMRecv.ReturnRMRecvID

UNION
SELECT 'Return RM WP' RecordName,
		 5 RecordType,
		 'IN' OperationName,
		 99 OperationType,
		 ReturnRMWP.ReturnRMWPID RecordMasterId,
		 ReturnRMWP.ReturnDate RecordDate,
		 WorkPlanMaster.PlanNo RecordNo,
		 WorkPlanMaster.UserID UserID,
		 ReturnRMWP.ReturnRMWPID RecordChildId,
		 ReturnRMWP.RitemId RitemId,
		 ReturnRMWP.SupplierId SupplierId,
		 ReturnRMWP.RackId RackId,
		 ReturnRMWP.LotNo,
		 ReturnRMWP.ReturnQty INQty,
		 0.0 OUTQty,
		 0.0 Rate,
		 0.0 Amount,
		 0.0 Stock
FROM [dbo].ReturnRMWP 
INNER JOIN  WorkPlanMaster ON ReturnRMWP.PlanId = WorkPlanMaster.PlanId


UNION
SELECT 'Move RM-IN' RecordName,
		 6 RecordType,
		 'IN' OperationName,
		 99 OperationType,
		 Move_RMStock.MoveRMStockId RecordMasterId,
		 Move_RMStock.EntryDate RecordDate,
		 'Move RM-IN' RecordNo,
		 Move_RMStock.UserId UserID,
		 Move_RMStock.MoveRMStockId RecordChildId,
		 Move_RMStock.RitemID_To RitemId,
		 Move_RMStock.SupplierID_To SupplierId,
		 Move_RMStock.RackID_To RackId,
		 Move_RMStock.LotNo,
		 Move_RMStock.Quantity INQty,
		 0.0 OUTQty,
		 0.0 Rate,
		 0.0 Amount,
		 0.0 Stock
FROM [dbo].Move_RMStock 
UNION
	SELECT 'Return Issue Sample' RecordName,
		 7 RecordType,
		 'IN' OperationName,
		 99 OperationType,
		 IssueRMForSampleReturn.IssueRMForSampleReturnId RecordMasterId,
		 IssueRMForSampleReturn.ReturnDate RecordDate,
		 'Return Issue Sample' RecordNo,
		 IssueRMForSampleReturn.UserID,
		 IssueRMForSampleReturn.IssueRMForSampleReturnId RecordChildId,
		 IssueRMForSampleReturn.RitemId RitemId,
		 IssueRMForSampleReturn.SupplierId SupplierId,
		 IssueRMForSampleReturn.RackId RackId,
		 IssueRMForSampleReturn.LotNo,
		 IssueRMForSampleReturn.ReturnQty INQty,
		 0.0 OUTQty,
		 IssueRMForSampleReturn.Rate,
		 IssueRMForSampleReturn.Amount,
		 0.0 Stock
	FROM IssueRMForSampleReturn 


---++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
---decrease section
---++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++


UNION
SELECT 'Request RM Issue' RecordName,
		 10 RecordType,
		 'OUT' OperationName,
		 100 OperationType,
		 R.ReqRMIssueId RecordMasterId,
		 R.ReqRMIssueDate RecordDate,
		 R.ReqRMIssueNo RecordNo,
		 R.UserID,
		 ReqRMIssueChildId RecordChildId,
		 RitemId RitemId,
		 SupplierId SupplierId,
		 RackId RackId,
		 LotNo,
		 0 INQty,
		 IssueQty OUTQty,
		 Rate,
		 Amount,
		 0.0 Stock
FROM RequestRMIssueChild INNER JOIN RequestRMIssue R on R.ReqRMIssueId = RequestRMIssueChild.ReqRMIssueId
UNION
SELECT 'Return To Supplier' RecordName,
		 11 RecordType,
		 'OUT' OperationName,
		 100 OperationType,
		 RTSID RecordMasterId,
		 RTSDate RecordDate,
		 RTSNo RecordNo,
		 UserID,
		 RTSID RecordChildId,
		 RItem_Id RitemId,
		 SupplierId SupplierId,
		 RackId RackId,
		 LotNo,
		 0.0 INQty,
		 RTSQty OUTQty,
		 0.0 Rate,
		 0.0 Amount,
		 0.0 Stock
  FROM [dbo].[ReturnToSupplier]

UNION
SELECT 'Adjustment-Damage' RecordName,
		 12 RecordType,
		 'OUT' OperationName,
		 100 OperationType,
		 AdjustmentRMStockID RecordMasterId,
		 AdjustmentDate RecordDate,
		 '-' RecordNo,
		 1 UserID,
		 AdjustmentRMStockID RecordChildId,
		 RitemID RitemId,
		 SupplierID SupplierId,
		 RackID RackId,
		 LotNo,
		 0.0 INQty,
		 Quantity OUTQty,
		 0.0 Rate,
		 0.0 Amount,
		 0.0 Stock
FROM [dbo].[AdjustmentRMDetails] WHERE StockType = 1 -- for damage
  
UNION
SELECT 'Adjustment-Decrease' RecordName,
		 13 RecordType,
		 'OUT' OperationName,
		 100 OperationType,
		 AdjustmentRMStockID RecordMasterId,
		 AdjustmentDate RecordDate,
		 '-' RecordNo,
		 1 UserID,
		 AdjustmentRMStockID RecordChildId,
		 RitemID RitemId,
		 SupplierID SupplierId,
		 RackID RackId,
		 LotNo,
		 0.0 INQty,
		 Quantity OUTQty,
		 0.0 Rate,
		 0.0 Amount,
		 0.0 Stock
  FROM [dbo].[AdjustmentRMDetails] WHERE StockType = 3 -- for Decrease

UNION
	SELECT 'Issue RM WP' RecordName,
		 14 RecordType,
		 'OUT' OperationName,
		 100 OperationType,
		 IssueMaster.IssueID RecordMasterId,
		 IssueMaster.IssueDate RecordDate,
		 IssueMaster.IssueNo RecordNo,
		 IssueMaster.UserID,
		 IssueChildID RecordChildId,
		 RitemID RitemId,
		 IssueChild.SupplierID SupplierId,
		 IssueChild.RackID RackId,
		 IssueChild.LotNo,
		 0 INQty,
		 IssueChild.IssueQty OUTQty,
		 0 Rate,
		 0 Amount,
		 0.0 Stock
	FROM IssueChild 
	INNER JOIN IssueMaster ON IssueMaster.IssueID = IssueChild.IssueID
	WHERE IssueMaster.CancelStatus = 0

UNION
	SELECT 'Issue JobWork RM' RecordName,
		 15 RecordType,
		 'OUT' OperationName,
		 100 OperationType,
		 IssueRMForChangeMaster.IssueRMChangeID RecordMasterId,
		 IssueRMForChangeMaster.IssueRMChangeDate RecordDate,
		 IssueRMForChangeMaster.IssueRMChangeNo RecordNo,
		 IssueRMForChangeMaster.UserID,
		 IssueRMForChangeChild.IssueRMChangeID RecordChildId,
		 IssueRMForChangeChild.RItem_Id RitemId,
		 IssueRMForChangeChild.SupplierID SupplierId,
		 IssueRMForChangeChild.RackID RackId,
		 IssueRMForChangeChild.LotNo,
		 0 INQty,
		 IssueRMForChangeChild.IssueQty OUTQty,
		 0 Rate,
		 0 Amount,
		 0.0 Stock
	FROM IssueRMForChangeChild 
	INNER JOIN IssueRMForChangeMaster ON IssueRMForChangeMaster.IssueRMChangeID = IssueRMForChangeChild.IssueRMChangeID

UNION
	SELECT 'Move RM-OUT' RecordName,
		 16 RecordType,
		 'OUT' OperationName,
		 100 OperationType,
		 Move_RMStock.MoveRMStockId RecordMasterId,
		 Move_RMStock.EntryDate RecordDate,
		 'Move RM-OUT' RecordNo,
		 Move_RMStock.UserID,
		 Move_RMStock.MoveRMStockId RecordChildId,
		 Move_RMStock.RitemID_From RitemId,
		 Move_RMStock.SupplierID_From SupplierId,
		 Move_RMStock.RackID_From RackId,
		 Move_RMStock.LotNo,
		 0 INQty,
		 Move_RMStock.Quantity OUTQty,
		 0 Rate,
		 0 Amount,
		 0.0 Stock
	FROM Move_RMStock 

UNION                        --Abhay
SELECT 'Issue RM For Sample' RecordName,
		 17 RecordType,
		 'OUT' OperationName,
		 100 OperationType,
		 S.IssueRMSampleMasterId RecordMasterId,
		 S.IssueRMSampleDate RecordDate,
		 IssueRMSampleNo RecordNo,
		 S.UserID,
		 IssueRMSampleChildId RecordChildId,
		 RitemID RitemId,
		 IssueRMForSampleChild.SupplierId SupplierId,
		 RackID RackId,
		 IssueRMForSampleChild.LotNo,
		 0.0 INQty,
		 IssueRMForSampleChild.IssueQty OUTQty,
		 IssueRMForSampleChild.IssueRate,
		 IssueRMForSampleChild.Amount,
		 0.0 Stock
FROM IssueRMForSampleChild INNER JOIN IssueRMForSampleMaster S on S.IssueRMSampleMasterId = IssueRMForSampleChild.IssueRMSampleMasterId

UNION                        --Abhay
SELECT 'Stock Transfer Issue' RecordName,
		 18 RecordType,
		 'OUT' OperationName,
		 100 OperationType,
		 S.StockTransferIssueId RecordMasterId,
		 S.StockTransferIssueDate RecordDate,
		 StockTransferIssueNo RecordNo,
		 S.UserID,
		 StockTransferIssueChildId RecordChildId,
		 RitemID RitemId,
		 StockTransferIssueChild.SupplierId SupplierId,
		 RackID RackId,
		 StockTransferIssueChild.LotNo,
		 0.0 INQty,
		 StockTransferIssueChild.IssueQty OUTQty,
		 StockTransferIssueChild.Rate,
		 StockTransferIssueChild.Amount,
		 0.0 Stock
FROM StockTransferIssueChild INNER JOIN StockTransferIssue S on S.StockTransferIssueId = StockTransferIssueChild.StockTransferIssueId

UNION
SELECT 
       'RM Sale' AS RecordName,
       19 AS RecordType,
       'OUT' AS OperationName,
       100 AS OperationType,
       C.RMSaleChildId AS RecordMasterId,
       S.RMSaleDate AS RecordDate,
       S.RMSaleNo AS RecordNo,
       S.UserId,
       C.RMSaleChildId AS RecordChildId,
       C.RItemId AS RitemId,
       C.SupplierId AS SupplierId,
       C.RackId AS RackId,
       C.LotNo,
       0.0 AS INQty,
       C.RMSaleQty AS OUTQty,
       C.Rate,
       C.Amount,
       0.0 AS Stock
FROM RMSaleChild C
INNER JOIN RMSaleMaster S 
       ON S.RMSaleMasterId = C.RMSaleMasterId;





GO


