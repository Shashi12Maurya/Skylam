CREATE TABLE DelLog_POApproval
(
    LogId INT IDENTITY(1,1) PRIMARY KEY,
    Poid bigint NOT NULL,
    IsApproved int,
    ApprovedBy bigint,
    ApprovedDate DATETIME,
    ActionDate DATETIME DEFAULT GETDATE()
);