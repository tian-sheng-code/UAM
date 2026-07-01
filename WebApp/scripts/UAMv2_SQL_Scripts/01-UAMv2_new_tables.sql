CREATE TABLE [Approval_Delegation_History](
	[Company_Code] [varchar](6) NOT NULL,
	[Approver_ID] [varchar](12) NOT NULL,
	[Delegatee_ID] [varchar](12) NOT NULL,
	[Delegate_Period_From] [datetime] NULL,
	[Delegate_Period_To] [datetime] NULL,
	[Created_By] [varchar](12) NOT NULL,
	[Creation_Date] [datetime] NOT NULL,
	[LastUpdated_By] [varchar](12) NOT NULL,
	[LastUpdated_Date] [datetime] NOT NULL
)

CREATE TABLE [Employee_TransferHistory](
	[Company_Code] [varchar](6) NOT NULL,
	[Emp_ID] [varchar](12) NOT NULL,
	[Sequence] [int] NOT NULL,
	[Commencement_Date] [datetime] NULL,
	[OrgStruct_Code] [varchar](6) NULL,
	[Dept_Code] [varchar](6) NULL,
	[Reporting_To] [varchar](12) NULL,
	[HOD_ID] [varchar](12) NULL,
	[Designation] [varchar](100) NULL,
	[Position_Type] [varchar](3) NULL,
	[Ext_Number] [varchar](10) NULL,
	[Location] [varchar](20) NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Employee_TransferHistory] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Emp_ID] ASC,
	[Sequence] ASC
)
)

CREATE TABLE [ExitClearance_Detail](
	[Company_Code] [varchar](6) NOT NULL,
	[ExitClearance_SysNo] [varchar](12) NOT NULL,
	[ExitClearanceChecklist_Code] [varchar](6) NOT NULL,
	[ExitClearanceChecklist_Value] [varchar](1) NULL,
 CONSTRAINT [PK_ExitClearance_Detail] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[ExitClearance_SysNo] ASC,
	[ExitClearanceChecklist_Code] ASC
)
)

CREATE TABLE [ExitClearance_Head](
	[Company_Code] [varchar](6) NOT NULL,
	[ExitClearance_SysNo] [varchar](12) NOT NULL,
	[ExitClearance_RefNo] [varchar](20) NULL,
	[Emp_ID] [varchar](12) NULL,
	[LastPhysicalday_Date] [datetime] NULL,
	[LastOfficialday_Date] [datetime] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_ExitClearance_Head] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[ExitClearance_SysNo] ASC
)
)

CREATE TABLE [ExitClearance_Remark](
	[Company_Code] [varchar](6) NOT NULL,
	[ExitClearance_SysNo] [varchar](12) NOT NULL,
	[ExitClearanceHandler_Code] [varchar](8) NOT NULL,
	[Status] [varchar](1) NULL,
	[Remark] [nvarchar](max) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[Cleared_By] [varchar](12) NULL,
	[Cleared_Date] [datetime] NULL,
 CONSTRAINT [PK_ExitClearance_Remark] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[ExitClearance_SysNo] ASC,
	[ExitClearanceHandler_Code] ASC
)
)

CREATE TABLE [Handover_Item_Detail](
	[Company_Code] [varchar](6) NOT NULL,
	[Handover_SysNo] [varchar](12) NOT NULL,
	[Sequence] [int] NOT NULL,
	[Item_Code] [varchar](12) NULL,
	[Item_Description] [nvarchar](max) NULL,
	[Item_Remark] [nvarchar](max) NULL,
	[Quantity] [int] NULL,
	[HandoverItemDetail_Status] [varchar](1) NULL,
	[Status_Date] [datetime] NULL,
	[Status_Remark] [nvarchar](max) NULL,
	[Item_SysNo] [varchar](12) NULL,
	[Item_Info] [nvarchar](max) NULL,
	[MobilePlan_SysNo] [varchar](12) NULL,
 CONSTRAINT [PK_Handover_Item_Detail] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Handover_SysNo] ASC,
	[Sequence] ASC
)
)

CREATE TABLE [Handover_Item_Detail_History](
	[Company_Code] [varchar](6) NOT NULL,
	[Handover_SysNo] [varchar](12) NOT NULL,
	[Sequence] [int] NOT NULL,
	[Item_Code] [varchar](12) NULL,
	[Item_Description] [nvarchar](max) NULL,
	[Item_Remark] [nvarchar](max) NULL,
	[Quantity] [int] NULL,
	[HandoverItemDetail_Status] [varchar](1) NULL,
	[Status_Date] [datetime] NULL,
	[Status_Remark] [nvarchar](max) NULL,
	[Item_SysNo] [varchar](12) NULL,
	[Item_Info] [varchar](max) NULL,
	[MobilePlan_SysNo] [varchar](12) NULL,
	[isDeleted] [char](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
)

CREATE TABLE [Handover_Item_Head](
	[Company_Code] [varchar](6) NOT NULL,
	[Handover_SysNo] [varchar](12) NOT NULL,
	[Handover_RefNo] [varchar](20) NULL,
	[Request_SysNo] [varchar](12) NULL,
	[ItemProvider_Code] [varchar](8) NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Handover_Item_Head] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Handover_SysNo] ASC
)
)

CREATE TABLE [Item_CarPark_Detail](
	[Company_Code] [varchar](6) NOT NULL,
	[CarPark_SysNo] [varchar](12) NOT NULL,
	[PeriodStart_Date] [datetime] NOT NULL,
	[PeriodEnd_Date] [datetime] NULL,
	[CarPlate_No] [nvarchar](30) NULL,
	[IU_Code] [nvarchar](50) NULL,
	[Remark] [nvarchar](max) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Item_CarPark_Detail] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[CarPark_SysNo] ASC,
	[PeriodStart_Date] ASC
)
)

CREATE TABLE [Item_CarPark_Head](
	[Company_Code] [varchar](6) NOT NULL,
	[CarPark_SysNo] [varchar](12) NOT NULL,
	[Item_Code] [varchar](12) NULL,
	[CarPlate_No] [nvarchar](30) NULL,
	[IU_Code] [nvarchar](50) NULL,
	[PeriodStart_Date] [datetime] NULL,
	[PeriodEnd_Date] [datetime] NULL,
	[OwnedCompany_Code] [varchar](6) NULL,
	[Remark] [nvarchar](max) NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Item_CarPark_Head] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[CarPark_SysNo] ASC
),
 CONSTRAINT [IX_Item_CarPark_Head_Company_Code_Item_Code] UNIQUE NONCLUSTERED 
(
	[Company_Code] ASC,
	[Item_Code] ASC
)
)

CREATE TABLE [Item_CorporateCard_Detail](
	[Company_Code] [varchar](6) NOT NULL,
	[CorporateCard_SysNo] [varchar](12) NOT NULL,
	[Card_Type] [nvarchar](20) NOT NULL,
	[Card_No] [nvarchar](20) NOT NULL,
	[Expiry_Date] [datetime] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_Item_CorporateCard_Detail] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[CorporateCard_SysNo] ASC,
	[Card_Type] ASC,
	[Card_No] ASC
)
)

CREATE TABLE [Item_CorporateCard_Head](
	[Company_Code] [varchar](6) NOT NULL,
	[CorporateCard_SysNo] [varchar](12) NOT NULL,
	[Item_Code] [varchar](12) NULL,
	[OwnedCompany_Code] [varchar](6) NULL,
	[Bank] [varchar](50) NULL,
	[Card_No] [nvarchar](20) NULL,
	[Card_Type] [nvarchar](20) NULL,
	[Displayed_Name] [nvarchar](50) NULL,
	[CardHolder_Name] [nvarchar](50) NULL,
	[Expiry_Date] [datetime] NULL,
	[Remark] [nvarchar](max) NULL,
	[Credit_Limit] [decimal](18, 2) NULL,
	[Currency] [nvarchar](3) NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Item_CorporateCard_Head] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[CorporateCard_SysNo] ASC
),
 CONSTRAINT [IX_Item_CorporateCard_Head_Company_Code_Item_Code] UNIQUE NONCLUSTERED 
(
	[Company_Code] ASC,
	[Item_Code] ASC
)
)

CREATE TABLE [Item_CustomDropDown](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](12) NOT NULL,
	[Custom_Code] [varchar](8) NOT NULL,
	[Custom_Value] [varchar](50) NULL,
 CONSTRAINT [PK_Item_CustomDropDown] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC,
	[Custom_Code] ASC
)
)

CREATE TABLE [Item_Head](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](12) NOT NULL,
	[Description] [nvarchar](50) NULL,
	[Remark_External] [nvarchar](max) NULL,
	[Remark_Internal] [nvarchar](max) NULL,
	[ItemCategory_Code] [varchar](8) NULL,
	[ItemApprovalMgt_Code] [varchar](8) NULL,
	[System_Code] [varchar](12) NULL,
	[Total_Quantity] [int] NULL,
	[Sequence] [int] NULL,
	[Note_Is_Mandatory] [varchar](1) NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Item_Head] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [Item_MobilePhone_Head](
	[Company_Code] [varchar](6) NOT NULL,
	[MobilePhone_SysNo] [varchar](12) NOT NULL,
	[Item_Code] [varchar](12) NULL,
	[Brand_Code] [varchar](6) NULL,
	[Model] [nvarchar](100) NULL,
	[Serial_Number] [nvarchar](50) NULL,
	[IMEI_Number] [nvarchar](50) NULL,
	[PIN_Number] [nvarchar](20) NULL,
	[ItemMobileProvider_Code] [nvarchar](6) NULL,
	[OwnedCompany_Code] [varchar](6) NULL,
	[Remark] [nvarchar](max) NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Item_MobilePhone_Head] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[MobilePhone_SysNo] ASC
),
 CONSTRAINT [IX_Item_MobilePhone_Head_Company_Code_Item_Code] UNIQUE NONCLUSTERED 
(
	[Company_Code] ASC,
	[Item_Code] ASC
)
)

CREATE TABLE [Item_MobilePlan_Detail](
	[Company_Code] [varchar](6) NOT NULL,
	[MobilePlan_SysNo] [varchar](12) NOT NULL,
	[PeriodStart_Date] [datetime] NOT NULL,
	[PeriodEnd_Date] [datetime] NULL,
	[Contract_Status] [varchar](1) NULL,
	[SimCard_Number] [varchar](20) NULL,
	[ReContractEligibility_Date] [datetime] NULL,
	[Plan_Description] [nvarchar](max) NULL,
	[Remark] [nvarchar](max) NULL,
	[ComeWithMobilePhone] [varchar](1) NULL,
	[MobilePhoneIssued] [varchar](1) NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
	[Sequence] [int] NULL,
 CONSTRAINT [PK_Item_MobilePlan_Detail] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[MobilePlan_SysNo] ASC,
	[PeriodStart_Date] ASC
)
)

CREATE TABLE [Item_MobilePlan_Head](
	[Company_Code] [varchar](6) NOT NULL,
	[MobilePlan_SysNo] [varchar](12) NOT NULL,
	[Item_Code] [varchar](12) NULL,
	[Phone_Number] [varchar](15) NULL,
	[ItemMobileProvider_Code] [varchar](6) NULL,
	[OwnedCompany_Code] [varchar](6) NULL,
	[Account_Number] [nvarchar](25) NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Item_MobilePlan_Head] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[MobilePlan_SysNo] ASC
),
 CONSTRAINT [IX_Item_MobilePlan_Head_Company_Code_Item_Code] UNIQUE NONCLUSTERED 
(
	[Company_Code] ASC,
	[Item_Code] ASC
)
)

CREATE TABLE [Item_MobilePlan_ValueAdded](
	[Company_Code] [varchar](6) NOT NULL,
	[MobilePlan_SysNo] [varchar](12) NOT NULL,
	[ValueAdded_Code] [varchar](12) NOT NULL,
	[PeriodStart_Date] [datetime] NOT NULL,
	[PeriodEnd_Date] [datetime] NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Item_MobilePlan_ValueAdded] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[MobilePlan_SysNo] ASC,
	[ValueAdded_Code] ASC,
	[PeriodStart_Date] ASC
)
)

CREATE TABLE [ItemApprovalMgt_Detail](
	[Company_Code] [varchar](6) NOT NULL,
	[ItemApprovalMgt_Code] [varchar](8) NOT NULL,
	[User_ID] [varchar](12) NOT NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
 CONSTRAINT [PK_ItemApprovalMgt_Detail] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[ItemApprovalMgt_Code] ASC,
	[User_ID] ASC
)
)

CREATE TABLE [ItemProviderReview_Detail](
	[Company_Code] [varchar](6) NOT NULL,
	[ItemProvider_Code] [varchar](8) NOT NULL,
	[ReviewItemRequired] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_ItemProviderReview_Detail] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[ItemProvider_Code] ASC
)
)

CREATE TABLE [Master_CustomCorpSecBank](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](50) NOT NULL,
	[Description] [nvarchar](50) NULL,
	[Description_Local] [nvarchar](50) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Master_CustomCorpSecBank] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [Master_CustomCorpSecCompany](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](50) NOT NULL,
	[Description] [nvarchar](50) NULL,
	[Description_Local] [nvarchar](50) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Master_CustomCorpSecCompany] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [Master_CustomCorpSecTokenRight](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](50) NOT NULL,
	[Description] [nvarchar](50) NULL,
	[Description_Local] [nvarchar](50) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Master_CustomCorpSecTokenRight] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [Master_CustomKeyLocation](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](50) NOT NULL,
	[Description] [nvarchar](50) NULL,
	[Description_Local] [nvarchar](50) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Master_CustomKeyLocation] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [Master_CustomKeyName](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](50) NOT NULL,
	[Description] [nvarchar](50) NULL,
	[Description_Local] [nvarchar](50) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Master_CustomKeyName] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [Master_CustomKeyType](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](50) NOT NULL,
	[Description] [nvarchar](50) NULL,
	[Description_Local] [nvarchar](50) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Master_CustomKeyType] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [Master_ExitClearanceChecklist](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](6) NOT NULL,
	[Description] [nvarchar](255) NULL,
	[Description_Local] [nvarchar](255) NULL,
	[ExitClearanceHandler_Code] [varchar](8) NULL,
	[Mandatory] [varchar](1) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Master_ExitClearanceChecklist] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [Master_ItemCategory](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](8) NOT NULL,
	[Description] [nvarchar](50) NULL,
	[Description_Local] [nvarchar](50) NULL,
	[Remark_External] [nvarchar](max) NULL,
	[Remark_Internal] [nvarchar](max) NULL,
	[ItemProvider_Code] [varchar](8) NULL,
	[ItemForm_Code] [varchar](1) NULL,
	[ItemColumn_Code] [varchar](1) NULL,
	[ControlType_Code] [varchar](3) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Master_ItemCategory] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [Master_ItemMobilePhone](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](6) NOT NULL,
	[Description] [nvarchar](50) NULL,
	[Description_Local] [nvarchar](50) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Master_ItemMobilePhone] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [Master_ItemMobilePlanValueAdded](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](12) NOT NULL,
	[Description] [nvarchar](30) NULL,
	[Description_Local] [nvarchar](30) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Master_ItemMobilePlanValueAdded] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [Master_ItemMobileProvider](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](6) NOT NULL,
	[Description] [nvarchar](50) NULL,
	[Description_Local] [nvarchar](50) NULL,
	[Interface_Vendor_Code] [varchar](12) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Master_ItemMobileProvider] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [Request_Item_Detail](
	[Company_Code] [varchar](6) NOT NULL,
	[Request_SysNo] [varchar](12) NOT NULL,
	[Item_Code] [varchar](12) NOT NULL,
	[Quantity] [int] NULL,
	[RequestItemAction_Code] [varchar](1) NULL,
	[RequestItemDetail_Status] [varchar](1) NULL,
	[Remark] [nvarchar](max) NULL,
 CONSTRAINT [PK_Request_Item_Detail] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Request_SysNo] ASC,
	[Item_Code] ASC
)
)

CREATE TABLE [Request_Item_Head](
	[Company_Code] [varchar](6) NOT NULL,
	[Request_SysNo] [varchar](12) NOT NULL,
	[Request_RefNo] [varchar](20) NULL,
	[Emp_ID] [varchar](12) NULL,
	[Request_By] [varchar](12) NULL,
	[Effective_Date] [datetime] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_Request_Item_Head] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Request_SysNo] ASC
)
)

CREATE TABLE [Request_Item_Remark](
	[Company_Code] [varchar](6) NOT NULL,
	[Request_SysNo] [varchar](12) NOT NULL,
	[Provider_Code] [varchar](8) NOT NULL,
	[Remark] [nvarchar](max) NULL,
	[Reviewed_Status] [varchar](1) NULL,
	[Reviewed_Comment] [nvarchar](max) NULL,
	[Reviewed_By] [varchar](12) NULL,
	[Reviewed_Date] [datetime] NULL,
 CONSTRAINT [PK_Request_Item_Remark] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Request_SysNo] ASC,
	[Provider_Code] ASC
)
)

CREATE TABLE [Requester_Delegation_History](
	[Company_Code] [varchar](6) NOT NULL,
	[Requester_ID] [varchar](12) NOT NULL,
	[Delegatee_ID] [varchar](12) NOT NULL,
	[Delegate_Period_From] [datetime] NULL,
	[Delegate_Period_To] [datetime] NULL,
	[Created_By] [varchar](12) NOT NULL,
	[Creation_Date] [datetime] NOT NULL,
	[LastUpdated_By] [varchar](12) NOT NULL,
	[LastUpdated_Date] [datetime] NOT NULL
)

CREATE TABLE [SYS_AutoNumberExitClearanceHead](
	[Company_Code] [varchar](6) NOT NULL,
	[Prefix] [varchar](12) NULL,
	[LastReadyNumber] [bigint] NULL,
	[Suffix] [varchar](12) NULL,
	[Format] [varchar](12) NULL,
 CONSTRAINT [PK_SYS_AutoNumberExitClearanceHead] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC
)
)

CREATE TABLE [SYS_AutoNumberHandoverItemHead](
	[Company_Code] [varchar](6) NOT NULL,
	[Prefix] [varchar](12) NULL,
	[LastReadyNumber] [bigint] NULL,
	[Suffix] [varchar](12) NULL,
	[Format] [varchar](12) NULL,
 CONSTRAINT [PK_SYS_AutoNumberHandoverItemHead] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC
)
)

CREATE TABLE [SYS_AutoNumberItemCarParkHead](
	[Company_Code] [varchar](6) NOT NULL,
	[Prefix] [varchar](12) NULL,
	[LastReadyNumber] [bigint] NULL,
	[Suffix] [varchar](12) NULL,
	[Format] [varchar](12) NULL,
 CONSTRAINT [PK_SYS_AutoNumberItemCarParkHead] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC
)
)

CREATE TABLE [SYS_AutoNumberItemCorporateCardHead](
	[Company_Code] [varchar](6) NOT NULL,
	[Prefix] [varchar](12) NULL,
	[LastReadyNumber] [bigint] NULL,
	[Suffix] [varchar](12) NULL,
	[Format] [varchar](12) NULL,
 CONSTRAINT [PK_SYS_AutoNumberItemCorporateCard] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC
)
)

CREATE TABLE [SYS_AutoNumberItemMobilePhoneHead](
	[Company_Code] [varchar](6) NOT NULL,
	[Prefix] [varchar](12) NULL,
	[LastReadyNumber] [bigint] NULL,
	[Suffix] [varchar](12) NULL,
	[Format] [varchar](12) NULL,
 CONSTRAINT [PK_SYS_AutoNumberItemMobilePhoneHead] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC
)
)

CREATE TABLE [SYS_AutoNumberItemMobilePlanHead](
	[Company_Code] [varchar](6) NOT NULL,
	[Prefix] [varchar](12) NULL,
	[LastReadyNumber] [bigint] NULL,
	[Suffix] [varchar](12) NULL,
	[Format] [varchar](12) NULL,
 CONSTRAINT [PK_SYS_AutoNumberItemMobilePlanHead] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC
)
)

CREATE TABLE [SYS_AutoNumberRefExitClearanceHead](
	[Company_Code] [varchar](6) NOT NULL,
	[Effective_Date] [datetime] NOT NULL,
	[Prefix] [varchar](15) NULL,
	[LastReadyNumber] [bigint] NULL,
	[Suffix] [varchar](15) NULL,
	[Format] [varchar](15) NULL,
 CONSTRAINT [PK_SYS_AutoNumberRefExitClearanceHead] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Effective_Date] ASC
)
)

CREATE TABLE [SYS_AutoNumberRefHandoverItemHead](
	[Company_Code] [varchar](6) NOT NULL,
	[Effective_Date] [datetime] NOT NULL,
	[ItemProvider_Code] [varchar](8) NOT NULL,
	[Prefix] [varchar](15) NULL,
	[LastReadyNumber] [bigint] NULL,
	[Suffix] [varchar](15) NULL,
	[Format] [varchar](15) NULL,
 CONSTRAINT [PK_SYS_AutoNumberRefHandoverItemHead] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Effective_Date] ASC,
	[ItemProvider_Code] ASC
)
)

CREATE TABLE [SYS_AutoNumberRefRequestItemHead](
	[Company_Code] [varchar](6) NOT NULL,
	[Effective_Date] [datetime] NOT NULL,
	[Prefix] [varchar](15) NULL,
	[LastReadyNumber] [bigint] NULL,
	[Suffix] [varchar](15) NULL,
	[Format] [varchar](15) NULL,
 CONSTRAINT [PK_SYS_AutoNumberRefRequestItemHead] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Effective_Date] ASC
)
)

CREATE TABLE [SYS_AutoNumberRequestItemHead](
	[Company_Code] [varchar](6) NOT NULL,
	[Prefix] [varchar](12) NULL,
	[LastReadyNumber] [bigint] NULL,
	[Suffix] [varchar](12) NULL,
	[Format] [varchar](12) NULL,
 CONSTRAINT [PK_SYS_AutoNumberRequestItemHead] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC
)
)

CREATE TABLE [SYS_ControlType](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](3) NOT NULL,
	[Description] [nvarchar](20) NULL,
	[Description_Local] [nvarchar](20) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ControlType] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_ExitClearanceHandler](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](8) NOT NULL,
	[Description] [nvarchar](40) NULL,
	[Description_Local] [nvarchar](40) NULL,
	[ItemProvider_Code] [varchar](8) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ExitClearanceHandler] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_ExitClearanceHeadStatus](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](10) NULL,
	[Description_Local] [nvarchar](10) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ExitClearanceHeadStatus] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_HandoverItemDetailStatus](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](15) NULL,
	[Description_Local] [nvarchar](15) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_HandoverItemDetailStatus] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_HandoverItemHeadStatus](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](10) NULL,
	[Description_Local] [nvarchar](10) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_HandoverItemHeadStatus] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_ItemApprovalMgt](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](8) NOT NULL,
	[Description] [nvarchar](50) NULL,
	[Description_Local] [nvarchar](50) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ItemApprovalMgt] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_ItemCarParkHeadStatus](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](10) NULL,
	[Description_Local] [nvarchar](10) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ItemCarParkHeadStatus] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_ItemCategoryCustomDropDown](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](8) NOT NULL,
	[Custom_Code] [varchar](8) NOT NULL,
	[Custom_FieldLabel] [varchar](50) NULL,
	[Custom_FieldCode] [varchar](50) NULL,
	[Custom_Table] [varchar](50) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ItemCategoryCustomDropDown] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC,
	[Custom_Code] ASC
)
)

CREATE TABLE [SYS_ItemColumn](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](10) NULL,
	[Description_Local] [nvarchar](10) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ItemColumn] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_ItemCorporateCardHeadStatus](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](10) NULL,
	[Description_Local] [nvarchar](10) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ItemCorporateCardHeadStatus] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_ItemForm](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](20) NULL,
	[Description_Local] [nvarchar](20) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ItemForm] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_ItemHeadStatus](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](10) NULL,
	[Description_Local] [nvarchar](10) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ItemHeadStatus] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_ItemMobilePhoneHeadStatus](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](10) NULL,
	[Description_Local] [nvarchar](10) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ItemMobilePhoneHeadStatus] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_ItemMobilePlanDetailStatus](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](10) NULL,
	[Description_Local] [nvarchar](10) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ItemMobilePlanDetailStatus] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_ItemMobilePlanHeadStatus](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](10) NULL,
	[Description_Local] [nvarchar](10) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ItemMobilePlanHeadStatus] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_ItemProvider](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](8) NOT NULL,
	[Description] [nvarchar](40) NULL,
	[Description_Local] [nvarchar](40) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ItemProvider] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_ItemProviderReviewStatus](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](10) NULL,
	[Description_Local] [nvarchar](10) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_ItemProviderReviewStatus] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_RequestItemAction](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](10) NULL,
	[Description_Local] [nvarchar](10) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_RequestItemAction] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_RequestItemDetailStatus](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](15) NULL,
	[Description_Local] [nvarchar](15) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_RequestItemDetailStatus] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [SYS_RequestItemHeadStatus](
	[Company_Code] [varchar](6) NOT NULL,
	[Code] [varchar](1) NOT NULL,
	[Description] [nvarchar](50) NULL,
	[Description_Local] [nvarchar](50) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
 CONSTRAINT [PK_SYS_RequestItemHeadStatus] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[Code] ASC
)
)

CREATE TABLE [User_ItemProvider](
	[Company_Code] [varchar](6) NOT NULL,
	[User_ID] [varchar](12) NOT NULL,
	[ItemProvider_Code] [varchar](8) NOT NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_User_ItemProvider] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[User_ID] ASC,
	[ItemProvider_Code] ASC
)
)

