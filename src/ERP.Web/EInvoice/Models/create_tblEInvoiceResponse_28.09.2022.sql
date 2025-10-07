use TackExim
/****** Object:  Table [dbo].[EInvoiceResponse]    Script Date: 28-09-2022 17:54:52 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[GSTZENResponse](
	[id] [int] NOT NULL,
	[invoiceid] [int] NOT NULL,
	[status_int] [int] NOT NULL,
	[message] [nvarchar](max) NOT NULL,
	[Irn] [nvarchar](max) NOT NULL,
	[AckDt] [datetime] NULL,
	[AckNo] [nvarchar](max) NULL,
	[EwbDt] [datetime] NULL,
	[EwbNo] [nvarchar](max) NULL,
	[CStatus] [nvarchar](max) NULL,
	[Remarks] [nvarchar](max) NULL,
	[AckNoStr] [nvarchar](max) NULL,
	[InfoDtls] [nvarchar](max) NULL,
	[EwbValidTill] [datetime] NULL,
	[SignedQRCode] [nvarchar](max) NULL,
	[SignedInvoice] [nvarchar](max) NULL,
	[uuid] [nvarchar](max) NULL,
	[SignedQrCodeImgUrl] [nvarchar](max) NULL,
	[InvoicePdfUrl] [nvarchar](max) NULL,
	[IrnStatus] [nvarchar](max) NULL,
	[EwbStatus] [nvarchar](max) NULL,
	[Irp] [nvarchar](max) NULL,
 CONSTRAINT [PK_EInvoiceResponse] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


