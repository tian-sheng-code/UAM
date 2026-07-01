Use UAM_Set1

alter table Approval_Head alter column User_ID varchar(50) not null

/* REquester Running Number  */

Delete SYS_AutoNumberRequestHead where Company_Code = 'C001'
Insert into SYS_AutoNumberRequestHead(Company_Code, Prefix, LastReadyNumber, Suffix, Format )
VALUES ('C001','R','1',NULL, '00000000')

/* Add Requester User Group */

INSERT [dbo].[Master_UserGroup] ([Company_Code], [Code], [Description], [Description_Local], [Sequence], [Status], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) 
VALUES ('C001', 'REQUESTER', 'Requester', '', 6, 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE())

/* Add Requester Button */
insert into SYS_AccessControlObject(Code, Description, Description_Info		)
VALUES ('EMHD013','Button New System Request','Employee Head, Button New System Request')
insert into SYS_AccessControlObject(Code, Description, Description_Info		)
VALUES ('EMHD014','Button Existing System Request','Employee Head, Button Existing System Request')

insert into AccessControlObject_Link(Company_Code, Code, Link_Code, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
VALUES ('C001','EMHD013','EMHD003','ADMIN',GETDATE(), 'ADMIN', GETDATE())
insert into AccessControlObject_Link(Company_Code, Code, Link_Code, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
VALUES ('C001','EMHD014','EMHD003','ADMIN',GETDATE(), 'ADMIN', GETDATE())

insert into User_AccessControl(Company_Code, UserGroup_ID, UserGroup_Type, Object_ID, Access_Value, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
VALUES ('C001','REQUESTER','G','EMHD013','Y', 'ADMIN', GETDATE(), 'ADMIN', GETDATE())
insert into User_AccessControl(Company_Code, UserGroup_ID, UserGroup_Type, Object_ID, Access_Value, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
VALUES ('C001','REQUESTER','G','EMHD014','Y', 'ADMIN', GETDATE(), 'ADMIN', GETDATE())

/*Org Struct Dep*/

INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'OSDE001', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'OSDE004', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'OSDE003', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('OSDE001', 'Organization Structure Department, Screen Browse', 'Organization Structure Department, Screen Browse', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('OSDE003', 'Organization Structure Department, Screen Entry Edit', 'Organization Structure Department, Screen Entry Edit', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('OSDE004', 'Button Add New Organization Structure Department', 'Organization Structure Department, Button Add New Organization Structure Department', NULL)

INSERT [dbo].[Menu_AccessControlObject] ([Company_Code], [Menu_ID], [AccessControlObject_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', '1012', 'OSDE001', 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'OSDE003', 'OSDE001', 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'OSDE004', 'OSDE001', 'ADMIN', getdate(), 'ADMIN', getdate())


/* Server Dept */

INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'MSDE001', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'MSDE004', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'MSDE003', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('MSDE001', 'Master System Department, Screen Browse', 'Master System Department, Screen Browse', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('MSDE003', 'Master System Department, Screen Entry Edit', 'Master System Department, Screen Entry Edit', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('MSDE004', 'Button Add New Master System Department', 'Master System Department, Button Add Master System Department', NULL)

INSERT [dbo].[Menu_AccessControlObject] ([Company_Code], [Menu_ID], [AccessControlObject_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', '1005', 'MSDE001', 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'MSDE003', 'MSDE001', 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'MSDE004', 'MSDE001', 'ADMIN', getdate(), 'ADMIN', getdate())


/*  Print Button */

select * from SYS_AccessControlObject 
where Code like '%14'


INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'ACUH009', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('ACUH009', 'Button Print CMS Aspen User', 'CMS Aspen User Head, Button Save User', NULL)
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ACUH009', 'ACUH003', 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'CFUH009', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('CFUH009', 'Button Print CFS User', 'CFS User Head, Button Save User', NULL)
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'CFUH009', 'CFUH003', 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'CLUH009', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('CLUH009', 'Button Print CLS User', 'CLS User Head, Button Save User', NULL)
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'CLUH009', 'CLUH003', 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'CMUH009', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('CMUH009', 'Button Print CMS User', 'CMS User Head, Button Save User', NULL)
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'CMUH009', 'CMUH003', 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'EXUH009', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('EXUH009', 'Button Print External User', 'External User Head, Button Save User', NULL)
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'EXUH009', 'EXUH003', 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'FPUH009', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('FPUH009', 'Button Print FPS User', 'FPS User Head, Button Save User', NULL)
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'FPUH009', 'FPUH003', 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'HDUH009', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('HDUH009', 'Button Print HDP User', 'HDP User Head, Button Save User', NULL)
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'HDUH009', 'HDUH003', 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'ICUH009', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('ICUH009', 'Button Print ICP User', 'ICP User Head, Button Save User', NULL)
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ICUH009', 'ICUH003', 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'IFUH009', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('IFUH009', 'Button Print iFund User', 'iFund User Head, Button Save User', NULL)
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'IFUH009', 'IFUH003', 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'RCUH009', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('RCUH009', 'Button Print RCS User', 'RCS User Head, Button Save User', NULL)
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'RCUH009', 'RCUH003', 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'RMUH009', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('RMUH009', 'Button Print RMI User', 'RMI User Head, Button Save User', NULL)
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'RMUH009', 'RMUH003', 'ADMIN', getdate(), 'ADMIN', getdate())

INSERT [dbo].[User_AccessControl] ([Company_Code], [UserGroup_ID], [UserGroup_Type], [Object_ID], [Access_Value], [Active_From], [Active_Until], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'ALLMODULES', 'G', 'SDUH009', 'Y', NULL, NULL, 'ADMIN', getdate(), 'ADMIN', getdate())
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES ('SDUH009', 'Button Print Standard User', 'Standard User Head, Button Save User', NULL)
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES ('C001', 'SDUH009', 'SDUH003', 'ADMIN', getdate(), 'ADMIN', getdate())


/* fix print button description */

update SYS_AccessControlObject
set Description_Info = REPLACE(description_info, 'Save User', 'Print User')
where Code like '%009'

/* External user */

CREATE TABLE [dbo].[ExternalApp_Master_UserRole](
	[Company_Code] [varchar](6) NOT NULL,
	[System_Code] [varchar](12) NOT NULL,
	[Code] [varchar](12) NOT NULL,
	[Description] [nvarchar](30) NULL,
	[Description_Local] [nvarchar](30) NULL,
	[Sequence] [int] NULL,
	[Status] [varchar](1) NULL,
	[Created_By] [varchar](12) NULL,
	[Creation_Date] [datetime] NULL,
	[LastUpdated_By] [varchar](12) NULL,
	[LastUpdated_Date] [datetime] NULL,
 CONSTRAINT [PK_ExternalApp_Master_UserRole] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[System_Code] ASC,
	[Code] ASC
))

CREATE TABLE [dbo].[ExternalApp_UserRole](
	[Company_Code] [varchar](6) NOT NULL,
	[System_Code] [varchar](12) NOT NULL,
	[User_ID] [varchar](50) NOT NULL,
	[UserRole_Code] [varchar](12) NOT NULL,
	[Created_By] [varchar](12) NOT NULL,
	[Creation_Date] [datetime] NOT NULL,
	[LastUpdated_By] [varchar](12) NOT NULL,
	[LastUpdated_Date] [datetime] NOT NULL,
 CONSTRAINT [PK_ExternalApp_UserRole] PRIMARY KEY CLUSTERED 
(
	[Company_Code] ASC,
	[System_Code] ASC,
	[User_ID] ASC,
	[UserRole_Code] ASC
))

CREATE TABLE [dbo].[ExternalApp_UserRole_Temp](
	[Company_Code] [varchar](6) NOT NULL,
	[System_Code] [varchar](12) NOT NULL,
	[User_ID] [varchar](50) NOT NULL,
	[UserRole_Code] [varchar](12) NOT NULL,
	[Created_By] [varchar](12) NOT NULL,
	[Creation_Date] [datetime] NOT NULL,
	[LastUpdated_By] [varchar](12) NOT NULL,
	[LastUpdated_Date] [datetime] NOT NULL
) 


/* External App Access Rights */

/****** Object:  Table [dbo].[SYS_AccessControlObject]    Script Date: 04/24/2013 17:21:00 ******/
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES (N'EMUR001', N'External Master User Role, Screen Browse', N'External Master User Role, Screen Browse', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES (N'EMUR002', N'External Master User Role, Screen Entry Insert', N'External Master User Role, Screen Entry Insert', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES (N'EMUR003', N'External Master User Role, Screen Entry Edit', N'External Master User Role, Screen Entry Edit', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES (N'EMUR004', N'Button Add New Master', N'External Master User Role, Button Add New Master', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES (N'EMUR005', N'Button Save Master', N'External Master User Role, Button Save Master', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES (N'EMUR006', N'Button Delete Master', N'External Master User Role, Button Delete Master', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES (N'EMUR007', N'Button Edit Master', N'External Master User Role, Button Lock Mode Master', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES (N'EXUR001', N'External User Role, Screen Browse', N'External User Role, Screen Browse', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES (N'EXUR002', N'External User Role, Screen Entry Insert', N'External User Role, Screen Entry Insert', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES (N'EXUR003', N'External User Role, Screen Entry Edit', N'External User Role, Screen Entry Edit', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES (N'EXUR004', N'Button Add New User Role', N'External User Role, Button Add New User Role', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES (N'EXUR005', N'Button Save User Role', N'External User Role, Button Save User Role', NULL)
INSERT [dbo].[SYS_AccessControlObject] ([Code], [Description], [Description_Info], [Sequence]) VALUES (N'EXUR006', N'Button Delete User Role', N'External User Role, Button Delete User Role', NULL)
/****** Object:  Table [dbo].[Menu_AccessControlObject]    Script Date: 04/24/2013 17:21:00 ******/
INSERT [dbo].[Menu_AccessControlObject] ([Company_Code], [Menu_ID], [AccessControlObject_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES (N'C001', N'1008', N'EMUR001', N'ICOF-160', CAST(0x0000A1A801118F40 AS DateTime), N'ICOF-160', CAST(0x0000A1A801118F40 AS DateTime))
INSERT [dbo].[Menu_AccessControlObject] ([Company_Code], [Menu_ID], [AccessControlObject_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES (N'C001', N'1008', N'EMUR002', N'ICOF-160', CAST(0x0000A1A801118F40 AS DateTime), N'ICOF-160', CAST(0x0000A1A801118F40 AS DateTime))
INSERT [dbo].[Menu_AccessControlObject] ([Company_Code], [Menu_ID], [AccessControlObject_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES (N'C001', N'1008', N'EMUR003', N'ICOF-160', CAST(0x0000A1A801118F40 AS DateTime), N'ICOF-160', CAST(0x0000A1A801118F40 AS DateTime))
INSERT [dbo].[Menu_AccessControlObject] ([Company_Code], [Menu_ID], [AccessControlObject_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES (N'C001', N'1008', N'EXUR001', N'ICOF-160', CAST(0x0000A11800F0CB31 AS DateTime), N'ICOF-160', CAST(0x0000A11800F0CB31 AS DateTime))
INSERT [dbo].[Menu_AccessControlObject] ([Company_Code], [Menu_ID], [AccessControlObject_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES (N'C001', N'1008', N'EXUR002', N'ICOF-160', CAST(0x0000A11800F0CB31 AS DateTime), N'ICOF-160', CAST(0x0000A11800F0CB31 AS DateTime))
INSERT [dbo].[Menu_AccessControlObject] ([Company_Code], [Menu_ID], [AccessControlObject_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES (N'C001', N'1008', N'EXUR003', N'ICOF-160', CAST(0x0000A11800F0CB31 AS DateTime), N'ICOF-160', CAST(0x0000A11800F0CB31 AS DateTime))
/****** Object:  Table [dbo].[AccessControlObject_Link]    Script Date: 04/24/2013 17:21:00 ******/
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES (N'C001', N'EMUR004', N'EMUR002', N'ICOF-160', CAST(0x0000A0ED01328AED AS DateTime), N'ICOF-160', CAST(0x0000A0ED01328AED AS DateTime))
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES (N'C001', N'EMUR005', N'EMUR003', N'ICOF-160', CAST(0x0000A0ED01328AED AS DateTime), N'ICOF-160', CAST(0x0000A0ED01328AED AS DateTime))
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES (N'C001', N'EMUR006', N'EMUR003', N'ICOF-160', CAST(0x0000A0ED01328AED AS DateTime), N'ICOF-160', CAST(0x0000A0ED01328AED AS DateTime))
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES (N'C001', N'EMUR007', N'EMUR003', N'ICOF-160', CAST(0x0000A0ED01328AED AS DateTime), N'ICOF-160', CAST(0x0000A0ED01328AED AS DateTime))
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES (N'C001', N'EXUR004', N'EXUR002', N'ICOF-160', CAST(0x0000A0ED01328AD5 AS DateTime), N'ICOF-160', CAST(0x0000A0ED01328AD5 AS DateTime))
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES (N'C001', N'EXUR005', N'EXUR003', N'ICOF-160', CAST(0x0000A0ED01328AD5 AS DateTime), N'ICOF-160', CAST(0x0000A0ED01328AD5 AS DateTime))
INSERT [dbo].[AccessControlObject_Link] ([Company_Code], [Code], [Link_Code], [Created_By], [Creation_Date], [LastUpdated_By], [LastUpdated_Date]) VALUES (N'C001', N'EXUR006', N'EXUR003', N'ICOF-160', CAST(0x0000A0ED01328AD5 AS DateTime), N'ICOF-160', CAST(0x0000A0ED01328AD5 AS DateTime))


