USE [NewNS]
GO

/****** Object:  Table [dbo].[RMSaleMaster]    Script Date: 27-08-2025 12.56.07 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[RMSaleMaster](
	[RMSaleMasterId] [bigint] NOT NULL,
	[BranchId] [bigint] NOT NULL,
	[BuyerId] [bigint] NOT NULL,
	[RMSaleNo] [nvarchar](300) NOT NULL,
	[RMSaleSNo] [bigint] NOT NULL,
	[RMSaleDate] [datetime] NOT NULL,
	[NetAmount] [float] NOT NULL,
	[TotalIGST] [float] NOT NULL,
	[TotalCGST] [float] NOT NULL,
	[TotalSGST] [float] NOT NULL,
	[TotalAmountAfterTax] [float] NOT NULL,
	[Amtwords] [nvarchar](max) NOT NULL,
	[UserId] [int] NOT NULL,
	[SessionYear] [nvarchar](20) NOT NULL,
	[EntryDate] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[RMSaleMasterId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


