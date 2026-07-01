ALTER TABLE Approval_Head ALTER COLUMN User_Name nvarchar(100) NOT NULL

ALTER TABLE Approval_Head ADD
	Request_SysNo varchar(12) NULL,
	HODApprover_By varchar(12) NULL,
	HODApprover_Date datetime NULL,
	HODApprover_Remark varchar(MAX) NULL
	
ALTER TABLE Employee_Head ADD
	OfficialLast_Date datetime NULL,
	PhysicalLast_Date datetime NULL,
	Commencement_Date datetime NULL,
	PhysicalLast_Reminder varchar(1) NULL	
	
ALTER TABLE History_Head ADD
	HODApprover_By varchar(12) NULL,
	HODApprover_Date datetime NULL,
	HODApprover_Remark varchar(MAX) NULL
	
ALTER TABLE Menu_Head ALTER COLUMN Description nvarchar(50) NULL

ALTER TABLE SYS_AccessControlObject ADD Status varchar(1) NULL
ALTER TABLE SYS_AccessControlSection ADD Status varchar(1) NULL
ALTER TABLE SYS_AccessControlUserGroupType ADD Status varchar(1) NULL
ALTER TABLE SYS_AccessControlValue ADD Status varchar(1) NULL
ALTER TABLE SYS_ApprovalCondition ADD Status varchar(1) NULL
ALTER TABLE SYS_ApprovalStatus ADD Status varchar(1) NULL
ALTER TABLE SYS_CompanyHeadStatus ADD Status varchar(1) NULL
ALTER TABLE SYS_EmployeeHeadStatus ADD Status varchar(1) NULL
ALTER TABLE SYS_MasterStatus ADD Status varchar(1) NULL
ALTER TABLE SYS_OrgStructHeadStatus ADD Status varchar(1) NULL
ALTER TABLE SYS_OrgStructLevel ADD Status varchar(1) NULL
ALTER TABLE SYS_PositionType ADD Status varchar(1) NULL
ALTER TABLE SYS_RequestType ADD Status varchar(1) NULL
ALTER TABLE SYS_SystemType ADD Status varchar(1) NULL
ALTER TABLE SYS_UserHeadStatus ADD Status varchar(1) NULL
ALTER TABLE SYS_UserIDFormat ADD Status varchar(1) NULL
ALTER TABLE SYS_YesNo ADD Status varchar(1) NULL

ALTER TABLE User_Head_Temp ADD
	User_ItemProviderCode varchar(8) NULL

GO


UPDATE SYS_AccessControlObject SET Status='A'
UPDATE SYS_AccessControlSection SET Status='A'
UPDATE SYS_AccessControlUserGroupType SET Status='A'
UPDATE SYS_AccessControlValue SET Status='A'
UPDATE SYS_ApprovalCondition SET Status='A'
UPDATE SYS_ApprovalStatus SET Status='A'
UPDATE SYS_CompanyHeadStatus SET Status='A'
UPDATE SYS_EmployeeHeadStatus SET Status='A'
UPDATE SYS_MasterStatus SET Status='A'
UPDATE SYS_OrgStructHeadStatus SET Status='A'
UPDATE SYS_OrgStructLevel SET Status='A'
UPDATE SYS_PositionType SET Status='A'
UPDATE SYS_RequestType SET Status='A'
UPDATE SYS_SystemType SET Status='A'
UPDATE SYS_UserHeadStatus SET Status='A'
UPDATE SYS_UserIDFormat SET Status='A'
UPDATE SYS_YesNo SET Status='A'
	
