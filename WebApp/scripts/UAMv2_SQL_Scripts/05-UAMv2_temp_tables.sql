CREATE TABLE [Temp_CarPark](
	[No] [varchar](4) NOT NULL,
	[OwnedCompany_Code] [varchar](6) NULL,
	[CarPlate_No] [nvarchar](30) NULL,
	[IU_Code] [nvarchar](50) NULL,
	[PeriodStart_Date] [datetime] NULL,
	[PeriodEnd_Date] [datetime] NULL,
	[Emp_ID] [varchar](12) NULL,
 CONSTRAINT [PK_Temp_CarPark] PRIMARY KEY CLUSTERED 
(
	[No] ASC
)
)

CREATE TABLE [Temp_CorpCard](
	[No] [varchar](4) NOT NULL,
	[OwnedCompany_Code] [varchar](6) NULL,
	[Bank] [varchar](50) NULL,
	[Card_No] [nvarchar](20) NULL,
	[Card_Type] [nvarchar](20) NULL,
	[Displayed_Name] [nvarchar](50) NULL,
	[CardHolder_Name] [nvarchar](50) NULL,
	[Expiry_Date] [datetime] NULL,
	[Currency] [nvarchar](3) NULL,
	[Credit_Limit] [decimal](18, 2) NULL,
	[Emp_ID] [varchar](12) NULL,
	[Handover_Date] [datetime] NULL,
 CONSTRAINT [PK_Temp_CorpCard] PRIMARY KEY CLUSTERED 
(
	[No] ASC
)
)

CREATE TABLE [Temp_Handover](
	[No] [varchar](10) NOT NULL,
	[Ref_No] [varchar](20) NULL,
	[Item_Provider] [varchar](20) NULL,
	[Emp_ID] [varchar](12) NULL,
	[Request_Date] [datetime] NULL,
	[Handover_Date] [datetime] NULL,
	[Status_Date] [datetime] NULL,
	[Item_Description] [nvarchar](50) NULL,
	[Item_SN] [varchar](10) NULL,
	[Item_Remark] [nvarchar](max) NULL,
	[Status] [varchar](10) NULL,
	[Status_Remark] [nvarchar](max) NULL,
 CONSTRAINT [PK_Temp_Handover] PRIMARY KEY CLUSTERED 
(
	[No] ASC
)
)

CREATE TABLE [Temp_Key](
	[No] [varchar](4) NOT NULL,
	[Key_Name] [nvarchar](50) NULL,
	[Key_Type] [nvarchar](50) NULL,
	[Key_Location] [nvarchar](50) NULL,
	[Emp_ID] [varchar](12) NULL,
	[Handover_Date] [datetime] NULL,
 CONSTRAINT [PK_Temp_Key] PRIMARY KEY CLUSTERED 
(
	[No] ASC
)
)

CREATE TABLE [Temp_MobilePhone](
	[No] [varchar](4) NOT NULL,
	[OwnedCompany_Code] [varchar](6) NULL,
	[IMEI_Number] [nvarchar](50) NULL,
	[PIN_Number] [nvarchar](20) NULL,
	[Brand] [nvarchar](50) NULL,
	[Model] [nvarchar](100) NULL,
	[Serial_Number] [nvarchar](50) NULL,
	[Provider] [nvarchar](50) NULL,
	[Remarks] [nvarchar](max) NULL,
	[Emp_ID] [varchar](12) NULL,
	[Handover_Date] [datetime] NULL,
 CONSTRAINT [PK_Temp_MobilePhone] PRIMARY KEY CLUSTERED 
(
	[No] ASC
)
)

CREATE TABLE [dbo].[Temp_MobilePlan](
	[No] [varchar](4) NOT NULL,
	[OwnedCompany_Code] [varchar](6) NULL,
	[Account_Number] [nvarchar](25) NULL,
	[Phone_Number] [varchar](15) NULL,
	[Provider] [nvarchar](50) NULL,
	[Plan_Description] [nvarchar](max) NULL,
	[PeriodStart_Date] [datetime] NULL,
	[PeriodEnd_Date] [datetime] NULL,
	[SimCard_Number] [varchar](20) NULL,
	[Emp_ID] [varchar](12) NULL,
 CONSTRAINT [PK_Temp_MobilePlan] PRIMARY KEY CLUSTERED 
(
	[No] ASC
)
)

CREATE TABLE [dbo].[Temp_BankToken](
	[No] [varchar](4) NOT NULL,
	[Bank] [nvarchar](50) NULL,
	[Company] [nvarchar](50) NULL,
	[TokenRight] [nvarchar](50) NULL,
 CONSTRAINT [PK_Temp_BankToken] PRIMARY KEY CLUSTERED 
(
	[No] ASC
)
) 
