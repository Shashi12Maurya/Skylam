USE [NewNS]
GO

/****** Object:  Table [dbo].[RMSaleChild]    Script Date: 27-08-2025 12.56.37 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[RMSaleChild](
	[RMSaleChildId] [bigint] NOT NULL,
	[RMSaleMasterId] [bigint] NULL,
	[RItemId] [bigint] NOT NULL,
	[SupplierId] [bigint] NOT NULL,
	[RackId] [bigint] NOT NULL,
	[LotNo] [nvarchar](200) NOT NULL,
	[RMSaleQty] [float] NOT NULL,
	[Rate] [float] NOT NULL,
	[Amount] [float] NOT NULL,
	[HSNCode] [nvarchar](200) NOT NULL,
	[Tax] [int] NOT NULL,
	[IGSTAmt] [float] NOT NULL,
	[SGSTAmt] [float] NOT NULL,
	[CGSTAmt] [float] NOT NULL,
	[AmountAfterTax] [float] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[RMSaleChildId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[RMSaleChild]  WITH CHECK ADD FOREIGN KEY([RMSaleMasterId])
REFERENCES [dbo].[RMSaleMaster] ([RMSaleMasterId])
GO


