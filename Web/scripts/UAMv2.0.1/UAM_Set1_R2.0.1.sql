-- Sync Source: SIT_192.168.71.18
-- Sync Destination: Dev_Localhost
-- alter table [Employee_Head] drop column [DID_Number]
alter table [Employee_Head] add [DID_Number] varchar(20)
-- alter table [Employee_TransferHistory] drop column [DID_Number]
alter table [Employee_TransferHistory] add [DID_Number] varchar(20)
-- alter table [Handover_Item_Detail] drop column [EntityGroup_Code]
alter table [Handover_Item_Detail] add [EntityGroup_Code] varchar(12)
-- alter table [Handover_Item_Detail_History] alter column [Creation_Date] datetime
alter table [Handover_Item_Detail_History] alter column [Creation_Date] datetime NOT NULL
-- alter table [Handover_Item_Detail_History] drop column [EntityGroup_Code]
alter table [Handover_Item_Detail_History] add [EntityGroup_Code] varchar(12)
-- alter table [Handover_Item_Head] drop column [ItemRequired_Date]
alter table [Handover_Item_Head] add [ItemRequired_Date] datetime
-- alter table [Handover_Item_Head] drop column [PurchaseFormPrinted_Date]
alter table [Handover_Item_Head] add [PurchaseFormPrinted_Date] datetime
-- drop table [Item_BankToken_Detail]
create table [Item_BankToken_Detail] (Company_Code varchar(6) NOT NULL,BankToken_SysNo varchar(12) NOT NULL,Entity_Code varchar(12) NOT NULL,AccessRight_Code varchar(6), constraint [PK_Item_BankToken_Detail] primary key clustered (BankToken_SysNo,Company_Code,Entity_Code))
-- drop table [Item_BankToken_Head]
create table [Item_BankToken_Head] (Company_Code varchar(6) NOT NULL,BankToken_SysNo varchar(12) NOT NULL,Item_Code varchar(12),EntityGroup_Code varchar(12),Serial_Number nvarchar(30),Remark nvarchar(MAX),Status varchar(1),Created_By varchar(12),Creation_Date datetime,LastUpdated_By varchar(12),LastUpdated_Date datetime, constraint [PK_Item_BankToken_Head] primary key clustered (BankToken_SysNo,Company_Code))
-- drop table [Item_CarPark_Detail_History]
create table [Item_CarPark_Detail_History] (Company_Code varchar(6) NOT NULL,Handover_SysNo varchar(12) NOT NULL,CarPark_SysNo varchar(12) NOT NULL,PeriodStart_Date datetime NOT NULL,PeriodEnd_Date datetime,CarPlate_No nvarchar(30),IU_Code nvarchar(50),Remark nvarchar(MAX),Created_By varchar(12),Creation_Date datetime,LastUpdated_By varchar(12),LastUpdated_Date datetime, constraint [PK_Item_CarPark_Detail_History] primary key clustered (CarPark_SysNo,Company_Code,Handover_SysNo,PeriodStart_Date))
-- drop table [Item_CarPark_Head_History]
create table [Item_CarPark_Head_History] (Company_Code varchar(6) NOT NULL,Handover_SysNo varchar(12) NOT NULL,CarPark_SysNo varchar(12) NOT NULL,Item_Code varchar(12),CarPlate_No nvarchar(30),IU_Code nvarchar(50),PeriodStart_Date datetime,PeriodEnd_Date datetime,OwnedCompany_Code nvarchar(6),Remark nvarchar(MAX),Status varchar(1),Created_By varchar(12),Creation_Date datetime,LastUpdated_By varchar(12),LastUpdated_Date datetime, constraint [PK_Item_CarPark_Head_History] primary key clustered (CarPark_SysNo,Company_Code,Handover_SysNo))
-- alter table [Locking] alter column [Section_ID] varchar(25) NOT NULL
alter table [Locking] alter column [Section_ID] varchar(100) NOT NULL
-- drop table [Master_BankTokenAccessRight]
create table [Master_BankTokenAccessRight] (Company_Code varchar(6) NOT NULL,Code varchar(6) NOT NULL,Description nvarchar(50),Description_Local nvarchar(50) NOT NULL,Sequence int,Status varchar(1),Created_By varchar(12),Creation_Date datetime,LastUpdated_By varchar(12),LastUpdated_Date datetime, constraint [PK_Master_BankTokenAccessRight] primary key clustered (Code,Company_Code))
-- drop table [Master_BankTokenBank]
create table [Master_BankTokenBank] (Company_Code varchar(6) NOT NULL,Code varchar(6) NOT NULL,Description nvarchar(50),Description_Local nvarchar(50),Location nvarchar(100),Sequence int,Status varchar(1),Created_By varchar(12),Creation_Date datetime,LastUpdated_By varchar(12),LastUpdated_Date datetime, constraint [PK_Master_BankTokenBank] primary key clustered (Code,Company_Code))
-- drop table [Master_BankTokenEntity]
create table [Master_BankTokenEntity] (Company_Code varchar(6) NOT NULL,Code varchar(12) NOT NULL,Description nvarchar(100),Description_Local nvarchar(100),Sequence int,Status varchar(1),Created_By varchar(12),Creation_Date datetime,LastUpdated_By varchar(12),LastUpdated_Date datetime, constraint [PK_Master_BankTokenEntity] primary key clustered (Code,Company_Code))
-- drop table [Master_BankTokenEntityDetail]
create table [Master_BankTokenEntityDetail] (Company_Code varchar(6) NOT NULL,EntityGroup_Code varchar(12) NOT NULL,Entity_Code varchar(12) NOT NULL,Sequence int,Status varchar(1),Created_By varchar(12),Creation_Date datetime,LastUpdated_By varchar(12),LastUpdated_Date datetime, constraint [PK_Master_BankTokenEntityDetail] primary key clustered (Company_Code,Entity_Code,EntityGroup_Code))
-- drop table [Master_BankTokenEntityGroup]
create table [Master_BankTokenEntityGroup] (Company_Code varchar(6) NOT NULL,Code varchar(12) NOT NULL,Description nvarchar(50),Description_Local nvarchar(50),Bank_Code nvarchar(6),Sequence int,Status varchar(1),Created_By varchar(12),Creation_Date datetime,LastUpdated_By varchar(12),LastUpdated_Date datetime, constraint [PK_Master_BankTokenEntityGroup] primary key clustered (Code,Company_Code))
-- alter table [Master_ItemMobilePlanValueAdded] drop column [Default_ValueAdded]
alter table [Master_ItemMobilePlanValueAdded] add [Default_ValueAdded] varchar(1)
-- drop table [Request_Item_BankToken]
create table [Request_Item_BankToken] (Company_Code varchar(12) NOT NULL,Request_SysNo varchar(12) NOT NULL,EntityGroup_Code varchar(12) NOT NULL,Entity_Code varchar(12) NOT NULL,AccessRight_Code varchar(6),Status varchar(1),Sequence int,Remark nvarchar(MAX),Item_SysNo varchar(12),Item_Code varchar(12), constraint [PK_Request_Item_BankToken] primary key clustered (Company_Code,Entity_Code,EntityGroup_Code,Request_SysNo))
-- drop table [Request_Item_Detail_History]
create table [Request_Item_Detail_History] (Company_Code varchar(6),Request_SysNo varchar(12),Item_Code varchar(12),Action_Code varchar(1),Action_Date datetime,Action_Remark nvarchar(MAX),Action_By varchar(12))
-- drop table [SYS_AutoNumberItemBankTokenHead]
create table [SYS_AutoNumberItemBankTokenHead] (Company_Code varchar(6) NOT NULL,Prefix varchar(12),LastReadyNumber bigint,Suffix varchar(12),Format varchar(12), constraint [PK_SYS_AutoNumberItemBankTokenHead] primary key clustered (Company_Code))
-- alter table [SYS_HandoverItemDetailStatus] alter column [Description] nvarchar(15)
alter table [SYS_HandoverItemDetailStatus] alter column [Description] nvarchar(20)
-- alter table [SYS_HandoverItemDetailStatus] alter column [Description_Local] nvarchar(15)
alter table [SYS_HandoverItemDetailStatus] alter column [Description_Local] nvarchar(20)
-- drop table [SYS_ItemBankTokenHeadStatus]
create table [SYS_ItemBankTokenHeadStatus] (Company_Code varchar(6) NOT NULL,Code varchar(1) NOT NULL,Description nvarchar(20),Description_Local nvarchar(20),Sequence int,Status varchar(1), constraint [PK_SYS_ItemBankTokenHeadStatus] primary key clustered (Code,Company_Code))
-- alter table [SYS_ItemCarParkHeadStatus] alter column [Description] nvarchar(10)
alter table [SYS_ItemCarParkHeadStatus] alter column [Description] nvarchar(20)
-- alter table [SYS_ItemCarParkHeadStatus] alter column [Description_Local] nvarchar(10)
alter table [SYS_ItemCarParkHeadStatus] alter column [Description_Local] nvarchar(20)
-- alter table [SYS_ItemCorporateCardHeadStatus] alter column [Description] nvarchar(10)
alter table [SYS_ItemCorporateCardHeadStatus] alter column [Description] nvarchar(20)
-- alter table [SYS_ItemCorporateCardHeadStatus] alter column [Description_Local] nvarchar(10)
alter table [SYS_ItemCorporateCardHeadStatus] alter column [Description_Local] nvarchar(20)
-- alter table [SYS_ItemMobilePhoneHeadStatus] alter column [Description] nvarchar(10)
alter table [SYS_ItemMobilePhoneHeadStatus] alter column [Description] nvarchar(20)
-- alter table [SYS_ItemMobilePhoneHeadStatus] alter column [Description_Local] nvarchar(10)
alter table [SYS_ItemMobilePhoneHeadStatus] alter column [Description_Local] nvarchar(20)
-- alter table [SYS_ItemMobilePlanHeadStatus] alter column [Description] nvarchar(10)
alter table [SYS_ItemMobilePlanHeadStatus] alter column [Description] nvarchar(20)
-- alter table [SYS_ItemMobilePlanHeadStatus] alter column [Description_Local] nvarchar(10)
alter table [SYS_ItemMobilePlanHeadStatus] alter column [Description_Local] nvarchar(20)
-- drop table [SYS_RequestItemBankTokenStatus]
create table [SYS_RequestItemBankTokenStatus] (Company_Code varchar(6) NOT NULL,Code varchar(1) NOT NULL,Description nvarchar(15),Description_Local nvarchar(15),Sequence int,Status varchar(1), constraint [PK_SYS_RequestItemBankTokenStatus] primary key clustered (Code,Company_Code))
-- drop table [SYS_TelephoneNumberHeadStatus]
create table [SYS_TelephoneNumberHeadStatus] (Company_Code varchar(6) NOT NULL,Code varchar(1) NOT NULL,Description nvarchar(10),Description_Local nvarchar(10),Sequence int,Status varchar(1), constraint [PK_SYS_TelephoneNumberHeadStatus] primary key clustered (Code,Company_Code))
-- drop table [TelephoneNumber_Head]
create table [TelephoneNumber_Head] (Company_Code varchar(6) NOT NULL,Ext_No nvarchar(10) NOT NULL,DID_No nvarchar(20),Sequence int,Status varchar(1),Created_By varchar(12),Creation_Date datetime,LastUpdated_By varchar(12),LastUpdated_Date datetime, constraint [PK_TelephoneNumber_Head] primary key clustered (Company_Code,Ext_No))
-- delete [Item_Head]  where  [company_code]='C001' AND [code]='BTOKEN'
insert into [Item_Head] values ('C001','BTOKEN','Bank Token','','','NLISTEDP','APP001','','0','2','N','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Item_Head]  where  [company_code]='C001' AND [code]='BTOKENUPDATE'
insert into [Item_Head] values ('C001','BTOKENUPDATE','Bank Token (Update)','','','NLISTEDN','APP001','','0','1','N','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Master_ItemCategory]  where  [company_code]='C001' AND [code]='NLISTEDN'
insert into [Master_ItemCategory] values ('C001','NLISTEDN','Bank Token (Update)','','','','CORSEC','N','N','GVW','100','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Master_ItemCategory]  where  [company_code]='C001' AND [code]='NLISTEDP'
insert into [Master_ItemCategory] values ('C001','NLISTEDP','Bank Token','','','','CORSEC','P','N','GVW','100','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='CPHD009' AND [link_code]='CPHD001'
insert into [AccessControlObject_Link] values ('C001','CPHD009','CPHD001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='EMHD020' AND [link_code]='EMHD003'
insert into [AccessControlObject_Link] values ('C001','EMHD020','EMHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='EMHD021' AND [link_code]='EMHD003'
insert into [AccessControlObject_Link] values ('C001','EMHD021','EMHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='EMHD022' AND [link_code]='EMHD003'
insert into [AccessControlObject_Link] values ('C001','EMHD022','EMHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='EMHD023' AND [link_code]='EMHD003'
insert into [AccessControlObject_Link] values ('C001','EMHD023','EMHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='EMHD025' AND [link_code]='EMHD003'
insert into [AccessControlObject_Link] values ('C001','EMHD025','EMHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='HEBR002' AND [link_code]='HEBR001'
insert into [AccessControlObject_Link] values ('C001','HEBR002','HEBR001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='HEBR003' AND [link_code]='HEBR001'
insert into [AccessControlObject_Link] values ('C001','HEBR003','HEBR001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='HEBR007' AND [link_code]='HEBR001'
insert into [AccessControlObject_Link] values ('C001','HEBR007','HEBR001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='IBTD001' AND [link_code]='IBTH003'
insert into [AccessControlObject_Link] values ('C001','IBTD001','IBTH003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='IBTH004' AND [link_code]='IBTH002'
insert into [AccessControlObject_Link] values ('C001','IBTH004','IBTH002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='IBTH005' AND [link_code]='IBTH003'
insert into [AccessControlObject_Link] values ('C001','IBTH005','IBTH003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='IBTH006' AND [link_code]='IBTH003'
insert into [AccessControlObject_Link] values ('C001','IBTH006','IBTH003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='IBTH007' AND [link_code]='IBTH003'
insert into [AccessControlObject_Link] values ('C001','IBTH007','IBTH003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='IBTH008' AND [link_code]='IBTH003'
insert into [AccessControlObject_Link] values ('C001','IBTH008','IBTH003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='IHHD010' AND [link_code]='IHHD003'
insert into [AccessControlObject_Link] values ('C001','IHHD010','IHHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='IHHD011' AND [link_code]='IHHD003'
insert into [AccessControlObject_Link] values ('C001','IHHD011','IHHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='IRHD011' AND [link_code]='IRHD003'
insert into [AccessControlObject_Link] values ('C001','IRHD011','IRHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='IRHD012' AND [link_code]='IRHD003'
insert into [AccessControlObject_Link] values ('C001','IRHD012','IRHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTA004' AND [link_code]='MBTA002'
insert into [AccessControlObject_Link] values ('C001','MBTA004','MBTA002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTA005' AND [link_code]='MBTA003'
insert into [AccessControlObject_Link] values ('C001','MBTA005','MBTA003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTA006' AND [link_code]='MBTA003'
insert into [AccessControlObject_Link] values ('C001','MBTA006','MBTA003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTA007' AND [link_code]='MBTA003'
insert into [AccessControlObject_Link] values ('C001','MBTA007','MBTA003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTA008' AND [link_code]='MBTA003'
insert into [AccessControlObject_Link] values ('C001','MBTA008','MBTA003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTB004' AND [link_code]='MBTB002'
insert into [AccessControlObject_Link] values ('C001','MBTB004','MBTB002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTB005' AND [link_code]='MBTB003'
insert into [AccessControlObject_Link] values ('C001','MBTB005','MBTB003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTB006' AND [link_code]='MBTB003'
insert into [AccessControlObject_Link] values ('C001','MBTB006','MBTB003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTB007' AND [link_code]='MBTB003'
insert into [AccessControlObject_Link] values ('C001','MBTB007','MBTB003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTB008' AND [link_code]='MBTB003'
insert into [AccessControlObject_Link] values ('C001','MBTB008','MBTB003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTD004' AND [link_code]='MBTD002'
insert into [AccessControlObject_Link] values ('C001','MBTD004','MBTD002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTD005' AND [link_code]='MBTD003'
insert into [AccessControlObject_Link] values ('C001','MBTD005','MBTD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTD006' AND [link_code]='MBTD003'
insert into [AccessControlObject_Link] values ('C001','MBTD006','MBTD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTD007' AND [link_code]='MBTD003'
insert into [AccessControlObject_Link] values ('C001','MBTD007','MBTD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTD008' AND [link_code]='MBTD003'
insert into [AccessControlObject_Link] values ('C001','MBTD008','MBTD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTE004' AND [link_code]='MBTE002'
insert into [AccessControlObject_Link] values ('C001','MBTE004','MBTE002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTE005' AND [link_code]='MBTE003'
insert into [AccessControlObject_Link] values ('C001','MBTE005','MBTE003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTE006' AND [link_code]='MBTE003'
insert into [AccessControlObject_Link] values ('C001','MBTE006','MBTE003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTE007' AND [link_code]='MBTE003'
insert into [AccessControlObject_Link] values ('C001','MBTE007','MBTE003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTE008' AND [link_code]='MBTE003'
insert into [AccessControlObject_Link] values ('C001','MBTE008','MBTE003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTG004' AND [link_code]='MBTG002'
insert into [AccessControlObject_Link] values ('C001','MBTG004','MBTG002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTG005' AND [link_code]='MBTG003'
insert into [AccessControlObject_Link] values ('C001','MBTG005','MBTG003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTG006' AND [link_code]='MBTG003'
insert into [AccessControlObject_Link] values ('C001','MBTG006','MBTG003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTG007' AND [link_code]='MBTG003'
insert into [AccessControlObject_Link] values ('C001','MBTG007','MBTG003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MBTG008' AND [link_code]='MBTG003'
insert into [AccessControlObject_Link] values ('C001','MBTG008','MBTG003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MPHD009' AND [link_code]='MPHD001'
insert into [AccessControlObject_Link] values ('C001','MPHD009','MPHD001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='MSDE004' AND [link_code]='MSDE003'
insert into [AccessControlObject_Link] values ('C001','MSDE004','MSDE003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='TNEM004' AND [link_code]='TNEM002'
insert into [AccessControlObject_Link] values ('C001','TNEM004','TNEM002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='TNEM005' AND [link_code]='TNEM003'
insert into [AccessControlObject_Link] values ('C001','TNEM005','TNEM003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='TNEM006' AND [link_code]='TNEM003'
insert into [AccessControlObject_Link] values ('C001','TNEM006','TNEM003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='TNEM007' AND [link_code]='TNEM003'
insert into [AccessControlObject_Link] values ('C001','TNEM007','TNEM003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='TNEM008' AND [link_code]='TNEM003'
insert into [AccessControlObject_Link] values ('C001','TNEM008','TNEM003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='TNEM009' AND [link_code]='TNEM001'
insert into [AccessControlObject_Link] values ('C001','TNEM009','TNEM001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='UTMP001' AND [link_code]='USHD003'
insert into [AccessControlObject_Link] values ('C001','UTMP001','USHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='UTMP002' AND [link_code]='USHD003'
insert into [AccessControlObject_Link] values ('C001','UTMP002','USHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='UTMP003' AND [link_code]='USHD003'
insert into [AccessControlObject_Link] values ('C001','UTMP003','USHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='UTMP004' AND [link_code]='USHD003'
insert into [AccessControlObject_Link] values ('C001','UTMP004','USHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='UTMP005' AND [link_code]='USHD003'
insert into [AccessControlObject_Link] values ('C001','UTMP005','USHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [AccessControlObject_Link]  where  [company_code]='C001' AND [code]='UTMP006' AND [link_code]='USHD003'
insert into [AccessControlObject_Link] values ('C001','UTMP006','USHD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- update [Master_UserGroup] set  [description]='Item Provider (Corp Secretary)', [description_local]='', [sequence]='12', [status]='I', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [code]='ITEMPROVDRCS'
update [Master_UserGroup] set  [description]='Item Provider (Corp Secretary)', [description_local]='Item Provider (Corp Secretary)', [sequence]='12', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [code]='ITEMPROVDRCS'
-- update [Master_UserGroup] set  [description]='Item Provider (HR)', [description_local]='', [sequence]='10', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [code]='ITEMPROVDRHR'
update [Master_UserGroup] set  [description]='Item Provider (HR)', [description_local]='Item Provider (HR)', [sequence]='10', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [code]='ITEMPROVDRHR'
-- update [Master_UserGroup] set  [description]='Item Provider (IT)', [description_local]='', [sequence]='11', [status]='I', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [code]='ITEMPROVDRIT'
update [Master_UserGroup] set  [description]='Item Provider (IT)', [description_local]='Item Provider (IT)', [sequence]='11', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [code]='ITEMPROVDRIT'
-- update [Master_UserGroup] set  [description]='Item Provider', [description_local]='', [sequence]='7', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [code]='ITEMPROVIDER'
update [Master_UserGroup] set  [description]='Item Provider', [description_local]='', [sequence]='7', [status]='I', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [code]='ITEMPROVIDER'
-- delete [Master_UserGroup]  where  [company_code]='C001' AND [code]='ITEMREVWRCS'
insert into [Master_UserGroup] values ('C001','ITEMREVWRCS','Item Reviewer (CS)','Item Reviewer (CS)','15','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Master_UserGroup]  where  [company_code]='C001' AND [code]='ITEMREVWRHR'
insert into [Master_UserGroup] values ('C001','ITEMREVWRHR','Item Reviewer (HR)','Item Reviewer (HR)','14','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Master_UserGroup]  where  [company_code]='C001' AND [code]='ITEMREVWRIT'
insert into [Master_UserGroup] values ('C001','ITEMREVWRIT','Item Reviewer (IT)','Item Reviewer (IT)','13','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1031' AND [accesscontrolobject_code]='IIRP001'
insert into [Menu_AccessControlObject] values ('C001','1031','IIRP001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1032' AND [accesscontrolobject_code]='IPRH001'
insert into [Menu_AccessControlObject] values ('C001','1032','IPRH001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1033' AND [accesscontrolobject_code]='MBTB001'
insert into [Menu_AccessControlObject] values ('C001','1033','MBTB001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1033' AND [accesscontrolobject_code]='MBTB002'
insert into [Menu_AccessControlObject] values ('C001','1033','MBTB002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1033' AND [accesscontrolobject_code]='MBTB003'
insert into [Menu_AccessControlObject] values ('C001','1033','MBTB003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1034' AND [accesscontrolobject_code]='MBTE001'
insert into [Menu_AccessControlObject] values ('C001','1034','MBTE001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1034' AND [accesscontrolobject_code]='MBTE002'
insert into [Menu_AccessControlObject] values ('C001','1034','MBTE002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1034' AND [accesscontrolobject_code]='MBTE003'
insert into [Menu_AccessControlObject] values ('C001','1034','MBTE003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1035' AND [accesscontrolobject_code]='MBTA001'
insert into [Menu_AccessControlObject] values ('C001','1035','MBTA001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1035' AND [accesscontrolobject_code]='MBTA002'
insert into [Menu_AccessControlObject] values ('C001','1035','MBTA002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1035' AND [accesscontrolobject_code]='MBTA003'
insert into [Menu_AccessControlObject] values ('C001','1035','MBTA003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1036' AND [accesscontrolobject_code]='MBTD001'
insert into [Menu_AccessControlObject] values ('C001','1036','MBTD001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1036' AND [accesscontrolobject_code]='MBTD002'
insert into [Menu_AccessControlObject] values ('C001','1036','MBTD002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1036' AND [accesscontrolobject_code]='MBTD003'
insert into [Menu_AccessControlObject] values ('C001','1036','MBTD003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1036' AND [accesscontrolobject_code]='MBTG001'
insert into [Menu_AccessControlObject] values ('C001','1036','MBTG001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1036' AND [accesscontrolobject_code]='MBTG002'
insert into [Menu_AccessControlObject] values ('C001','1036','MBTG002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1036' AND [accesscontrolobject_code]='MBTG003'
insert into [Menu_AccessControlObject] values ('C001','1036','MBTG003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1037' AND [accesscontrolobject_code]='IBTH001'
insert into [Menu_AccessControlObject] values ('C001','1037','IBTH001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1037' AND [accesscontrolobject_code]='IBTH002'
insert into [Menu_AccessControlObject] values ('C001','1037','IBTH002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1037' AND [accesscontrolobject_code]='IBTH003'
insert into [Menu_AccessControlObject] values ('C001','1037','IBTH003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1040' AND [accesscontrolobject_code]='RIFL001'
insert into [Menu_AccessControlObject] values ('C001','1040','RIFL001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1042' AND [accesscontrolobject_code]='BTRP001'
insert into [Menu_AccessControlObject] values ('C001','1042','BTRP001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1043' AND [accesscontrolobject_code]='UARP001'
insert into [Menu_AccessControlObject] values ('C001','1043','UARP001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1044' AND [accesscontrolobject_code]='TNEM001'
insert into [Menu_AccessControlObject] values ('C001','1044','TNEM001','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1044' AND [accesscontrolobject_code]='TNEM002'
insert into [Menu_AccessControlObject] values ('C001','1044','TNEM002','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_AccessControlObject]  where  [company_code]='C001' AND [menu_id]='1044' AND [accesscontrolobject_code]='TNEM003'
insert into [Menu_AccessControlObject] values ('C001','1044','TNEM003','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='0001'
insert into [Menu_Head] values ('C001','0001','Request','','2','','','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='0002'
insert into [Menu_Head] values ('C001','0002','Approval','','3','','','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='0003'
insert into [Menu_Head] values ('C001','0003','Access Rights','','4','','','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='0004'
insert into [Menu_Head] values ('C001','0004','Report','','5','','','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='0005'
insert into [Menu_Head] values ('C001','0005','Items Setup','','6','','','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='0006'
insert into [Menu_Head] values ('C001','0006','Master Data','','7','','','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='0007'
insert into [Menu_Head] values ('C001','0007','Admin Setup','','8','','','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- update [Menu_Head] set  [description]='User Access Management', [parent_id]='', [sequence]='0', [target]='_self', [navigate_url]='', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1000'
update [Menu_Head] set  [description]='User Access Management', [parent_id]='', [sequence]='0', [target]='_self', [navigate_url]='', [status]='I', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1000'
-- update [Menu_Head] set  [description]='User Browse', [parent_id]='1000', [sequence]='8', [target]='_self', [navigate_url]='..\UserBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1001'
update [Menu_Head] set  [description]='User Browse', [parent_id]='0007', [sequence]='1', [target]='_self', [navigate_url]='..\UserBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1001'
-- update [Menu_Head] set  [description]='User Group', [parent_id]='1000', [sequence]='9', [target]='_self', [navigate_url]='..\UserGroupAccessControlBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1002'
update [Menu_Head] set  [description]='User Group', [parent_id]='0007', [sequence]='2', [target]='_self', [navigate_url]='..\UserGroupAccessControlBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1002'
-- update [Menu_Head] set  [description]='Mass User Access', [parent_id]='1000', [sequence]='1', [target]='_self', [navigate_url]='..\DisableUserAccess.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1004'
update [Menu_Head] set  [description]='Mass User Access', [parent_id]='0003', [sequence]='1', [target]='_self', [navigate_url]='..\DisableUserAccess.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1004'
-- update [Menu_Head] set  [description]='Server Setup', [parent_id]='1000', [sequence]='6', [target]='_self', [navigate_url]='..\ServerBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1005'
update [Menu_Head] set  [description]='Server Setup', [parent_id]='0006', [sequence]='3', [target]='_self', [navigate_url]='..\ServerBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1005'
-- update [Menu_Head] set  [description]='History', [parent_id]='1000', [sequence]='7', [target]='_self', [navigate_url]='..\HistoryBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1006'
update [Menu_Head] set  [description]='History', [parent_id]='0001', [sequence]='7', [target]='_self', [navigate_url]='..\HistoryBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1006'
-- update [Menu_Head] set  [description]='Locking Browse', [parent_id]='1000', [sequence]='11', [target]='_self', [navigate_url]='..\LockingBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1007'
update [Menu_Head] set  [description]='Locking Browse', [parent_id]='0007', [sequence]='5', [target]='_self', [navigate_url]='..\LockingBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1007'
-- update [Menu_Head] set  [description]='System User Browse', [parent_id]='1000', [sequence]='2', [target]='_self', [navigate_url]='..\SystemUserBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1008'
update [Menu_Head] set  [description]='System User Browse', [parent_id]='0003', [sequence]='2', [target]='_self', [navigate_url]='..\SystemUserBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1008'
-- update [Menu_Head] set  [description]='Item Approval / Access-right Activation', [parent_id]='1000', [sequence]='4', [target]='_self', [navigate_url]='..\ApprovalBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1009'
update [Menu_Head] set  [description]='Approval/Access Right Activation', [parent_id]='0002', [sequence]='1', [target]='_self', [navigate_url]='..\ApprovalBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1009'
-- update [Menu_Head] set  [description]='Approver Delegation', [parent_id]='1000', [sequence]='5', [target]='_self', [navigate_url]='..\DelegationSetup.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1010'
update [Menu_Head] set  [description]='Approver Delegation', [parent_id]='0002', [sequence]='4', [target]='_self', [navigate_url]='..\DelegationSetup.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1010'
-- update [Menu_Head] set  [description]='Approval Summary', [parent_id]='1000', [sequence]='3', [target]='_self', [navigate_url]='..\ApprovalSummary.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1011'
update [Menu_Head] set  [description]='Approval Summary', [parent_id]='0002', [sequence]='2', [target]='_self', [navigate_url]='..\ApprovalSummary.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1011'
-- update [Menu_Head] set  [description]='Company', [parent_id]='1000', [sequence]='3', [target]='_self', [navigate_url]='..\OrgStructBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1012'
update [Menu_Head] set  [description]='Company', [parent_id]='0006', [sequence]='1', [target]='_self', [navigate_url]='..\OrgStructBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1012'
-- update [Menu_Head] set  [description]='Employee', [parent_id]='1000', [sequence]='3', [target]='_self', [navigate_url]='..\EmployeeBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1013'
update [Menu_Head] set  [description]='Employee', [parent_id]='', [sequence]='1', [target]='_self', [navigate_url]='..\EmployeeBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1013'
-- update [Menu_Head] set  [description]='Requester Delegation', [parent_id]='1000', [sequence]='5', [target]='_self', [navigate_url]='..\DelegationRequesterSetup.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1014'
update [Menu_Head] set  [description]='Requester Delegation', [parent_id]='0001', [sequence]='5', [target]='_self', [navigate_url]='..\DelegationRequesterSetup.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1014'
-- update [Menu_Head] set  [description]='Outstanding System Request', [parent_id]='1000', [sequence]='6', [target]='_self', [navigate_url]='..\ApprovalList.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1015'
update [Menu_Head] set  [description]='Outstanding System Request', [parent_id]='0001', [sequence]='1', [target]='_self', [navigate_url]='..\ApprovalList.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1015'
-- update [Menu_Head] set  [description]='Help', [parent_id]='1000', [sequence]='999', [target]='_self', [navigate_url]='..\HelpBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1016'
update [Menu_Head] set  [description]='Help', [parent_id]='', [sequence]='999', [target]='_self', [navigate_url]='..\HelpBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1016'
-- update [Menu_Head] set  [description]='Item Request Browse', [parent_id]='1000', [sequence]='2', [target]='_self', [navigate_url]='..\RequestItemBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1017'
update [Menu_Head] set  [description]='Item Request Browse', [parent_id]='0001', [sequence]='2', [target]='_self', [navigate_url]='..\RequestItemBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1017'
-- update [Menu_Head] set  [description]='Item Category', [parent_id]='1000', [sequence]='12', [target]='_self', [navigate_url]='..\MasterItemCategoryBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1018'
update [Menu_Head] set  [description]='Item Category', [parent_id]='0005', [sequence]='1', [target]='_self', [navigate_url]='..\MasterItemCategoryBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1018'
-- update [Menu_Head] set  [description]='Item', [parent_id]='1000', [sequence]='13', [target]='_self', [navigate_url]='..\MasterItemBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1019'
update [Menu_Head] set  [description]='Item', [parent_id]='0005', [sequence]='2', [target]='_self', [navigate_url]='..\MasterItemBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1019'
-- update [Menu_Head] set  [description]='Handover Item Browse', [parent_id]='1000', [sequence]='2', [target]='_self', [navigate_url]='..\HandoverItemBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1020'
update [Menu_Head] set  [description]='Handover Item Browse', [parent_id]='0001', [sequence]='3', [target]='_self', [navigate_url]='..\HandoverItemBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1020'
-- update [Menu_Head] set  [description]='Master Exit Clearance', [parent_id]='1000', [sequence]='2', [target]='_self', [navigate_url]='..\MasterExitClearanceBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1021'
update [Menu_Head] set  [description]='Master Exit Clearance', [parent_id]='0006', [sequence]='2', [target]='_self', [navigate_url]='..\MasterExitClearanceBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1021'
-- update [Menu_Head] set  [description]='Exit Clearance Browse', [parent_id]='1000', [sequence]='14', [target]='_self', [navigate_url]='..\ExitClearanceBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1022'
update [Menu_Head] set  [description]='Exit Clearance Browse', [parent_id]='0001', [sequence]='6', [target]='_self', [navigate_url]='..\ExitClearanceBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1022'
-- update [Menu_Head] set  [description]='User Item Provider', [parent_id]='1000', [sequence]='15', [target]='_self', [navigate_url]='..\MasterUserItemProviderBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1023'
update [Menu_Head] set  [description]='User Item Provider', [parent_id]='1000', [sequence]='15', [target]='_self', [navigate_url]='..\MasterUserItemProviderBrowse.aspx', [status]='I', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1023'
-- update [Menu_Head] set  [description]='Mobile Phone', [parent_id]='1000', [sequence]='16', [target]='_self', [navigate_url]='..\ItemMobilePhoneBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1024'
update [Menu_Head] set  [description]='Mobile Phone', [parent_id]='0005', [sequence]='3', [target]='_self', [navigate_url]='..\ItemMobilePhoneBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1024'
-- update [Menu_Head] set  [description]='Mobile Plan', [parent_id]='1000', [sequence]='17', [target]='_self', [navigate_url]='..\ItemMobilePlanBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1025'
update [Menu_Head] set  [description]='Mobile Plan', [parent_id]='0005', [sequence]='6', [target]='_self', [navigate_url]='..\ItemMobilePlanBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1025'
-- update [Menu_Head] set  [description]='Car Park', [parent_id]='1000', [sequence]='18', [target]='_self', [navigate_url]='..\ItemCarParkBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1026'
update [Menu_Head] set  [description]='Car Park', [parent_id]='0005', [sequence]='9', [target]='_self', [navigate_url]='..\ItemCarParkBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1026'
-- update [Menu_Head] set  [description]='Corporate Card', [parent_id]='1000', [sequence]='20', [target]='_self', [navigate_url]='..\ItemCorporateCardBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1027'
update [Menu_Head] set  [description]='Corporate Card', [parent_id]='0005', [sequence]='10', [target]='_self', [navigate_url]='..\ItemCorporateCardBrowse.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1027'
-- update [Menu_Head] set  [description]='Mobile Phone Brand', [parent_id]='1000', [sequence]='21', [target]='_self', [navigate_url]='..\MasterBrowse.aspx?t=MASTERMOBILEPHONEBRAND', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1028'
update [Menu_Head] set  [description]='Mobile Phone Brand', [parent_id]='0005', [sequence]='4', [target]='_self', [navigate_url]='..\MasterBrowse.aspx?t=MASTERMOBILEPHONEBRAND', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1028'
-- update [Menu_Head] set  [description]='Mobile Provider', [parent_id]='1000', [sequence]='22', [target]='_self', [navigate_url]='..\MasterBrowse.aspx?t=MASTERMOBILEPROVIDER', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1029'
update [Menu_Head] set  [description]='Mobile Provider', [parent_id]='0005', [sequence]='5', [target]='_self', [navigate_url]='..\MasterBrowse.aspx?t=MASTERMOBILEPROVIDER', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1029'
-- update [Menu_Head] set  [description]='Mobile Plan Value Added', [parent_id]='1000', [sequence]='23', [target]='_self', [navigate_url]='..\MasterBrowse.aspx?t=MASTERMOBILEPLANVALUEADD', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1030'
update [Menu_Head] set  [description]='Mobile Plan Value Added', [parent_id]='0005', [sequence]='7', [target]='_self', [navigate_url]='..\MasterBrowse.aspx?t=MASTERMOBILEPLANVALUEADD', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1030'
-- update [Menu_Head] set  [description]='Issued Item Report', [parent_id]='1000', [sequence]='24', [target]='_self', [navigate_url]='../IssuedItemReport.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1031'
update [Menu_Head] set  [description]='Issued Item Report', [parent_id]='0004', [sequence]='1', [target]='_self', [navigate_url]='../IssuedItemReport.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1031'
-- update [Menu_Head] set  [description]='Review Item Browse', [parent_id]='1000', [sequence]='7', [target]='_self', [navigate_url]='..\ReviewList.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1032'
update [Menu_Head] set  [description]='Review Item Browse', [parent_id]='0002', [sequence]='3', [target]='_self', [navigate_url]='..\ReviewList.aspx', [status]='A', [lastupdated_by]='ADMIN', [lastupdated_date]=GETDATE() where  [company_code]='C001' AND [menu_id]='1032'
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='1033'
insert into [Menu_Head] values ('C001','1033','Bank Token (Bank)','0005','12','_self','..\MasterBrowse.aspx?t=MASTERBANKTOKENBANK','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='1034'
insert into [Menu_Head] values ('C001','1034','Bank Token (Company)','0005','13','_self','..\MasterBrowse.aspx?t=MASTERBANKTOKENENTITY','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='1035'
insert into [Menu_Head] values ('C001','1035','Bank Token (Access Right)','0005','14','_self','..\MasterBrowse.aspx?t=MASTERBANKTOKENACCESSRIGHT','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='1036'
insert into [Menu_Head] values ('C001','1036','Bank Token (Company Group)','0005','15','_self','..\MasterBankTokenEntityGroupBrowse.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='1037'
insert into [Menu_Head] values ('C001','1037','Bank Token','0005','11','_self','..\ItemBankTokenBrowse.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='1040'
insert into [Menu_Head] values ('C001','1040','Item Request Fulfillment','0001','4','_self','..\RequestItemFulfillment.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='1042'
insert into [Menu_Head] values ('C001','1042','Bank Token Report','0004','29','_self','..\BankTokenReport.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='1043'
insert into [Menu_Head] values ('C001','1043','User System Access Report','0004','30','_self','..\UserSystemAccessReport.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [Menu_Head]  where  [company_code]='C001' AND [menu_id]='1044'
insert into [Menu_Head] values ('C001','1044','Telephone Extension','0005','31','_self','..\TelephoneNumberBrowse.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [SYS_AccessControlObject]  where  [code]='BTRP001'
insert into [SYS_AccessControlObject] values ('BTRP001','Bank Token Report,Bank Token Report Screen','Bank Token Report,Bank Token Report Screen',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='CPHD009'
insert into [SYS_AccessControlObject] values ('CPHD009','Button Print Item Car Park',' Button Print Item Car Park',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='EMHD025'
insert into [SYS_AccessControlObject] values ('EMHD025','Button Grant/Revoke UAM Access','Employee Head, Button Grant/Revoke UAM Access',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='HEBR002'
insert into [SYS_AccessControlObject] values ('HEBR002','Help IT Panel','Help IT Panel',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='HEBR003'
insert into [SYS_AccessControlObject] values ('HEBR003','Help Admin Panel','Help Admin Panel',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='HEBR007'
insert into [SYS_AccessControlObject] values ('HEBR007','Help Item Provider Panel','Help Item Provider Panel',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='IBTD001'
insert into [SYS_AccessControlObject] values ('IBTD001','Item Bank Token Detail, Screen Browse','Item Bank Token Detail, Screen Browse',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='IBTH001'
insert into [SYS_AccessControlObject] values ('IBTH001','Item Bank Token, Screen Browse','Item Bank Token, Screen Browse',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='IBTH002'
insert into [SYS_AccessControlObject] values ('IBTH002','Item Bank Token, Screen Entry Insert','Item Bank Token, Screen Entry Insert',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='IBTH003'
insert into [SYS_AccessControlObject] values ('IBTH003','Item Bank Token, Screen Entry Edit','Item Bank Token, Screen Entry Edit',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='IBTH004'
insert into [SYS_AccessControlObject] values ('IBTH004','Button Add New Item Bank Token','Item Bank Token, Button Add New Item Bank Token',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='IBTH005'
insert into [SYS_AccessControlObject] values ('IBTH005','Button Save Item Bank Token','Item Bank Token, Button Save Item Bank Token',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='IBTH006'
insert into [SYS_AccessControlObject] values ('IBTH006','Button Delete Item Bank Token','Item Bank Token, Button Delete Item Bank Token',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='IBTH007'
insert into [SYS_AccessControlObject] values ('IBTH007','Button Lock Mode Item Bank Token','Item Bank Token, Button Lock Mode Item Bank Token',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='IBTH008'
insert into [SYS_AccessControlObject] values ('IBTH008','Button Audit Item Bank Token','Item Bank Token, Button Audit Item Bank Token',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='IHHD010'
insert into [SYS_AccessControlObject] values ('IHHD010','Item Handover Head, Button Print Purchase Form','Button Print Purchase Form',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='IHHD011'
insert into [SYS_AccessControlObject] values ('IHHD011','Item Handover Head, Button Unlock Purchase Form Date','Button Unlock Purchase Form Date',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTA001'
insert into [SYS_AccessControlObject] values ('MBTA001','Master Bank Token Access Right, Screen Browse','Master Bank Token Access Right, Screen Browse',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTA002'
insert into [SYS_AccessControlObject] values ('MBTA002','Master Bank Token Access Right, Screen Entry Insert','Master Bank Token Access Right, Screen Entry Insert',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTA003'
insert into [SYS_AccessControlObject] values ('MBTA003','Master Bank Token Access Right, Screen Entry Edit','Master Bank Token Access Right, Screen Entry Edit',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTA004'
insert into [SYS_AccessControlObject] values ('MBTA004','Button Add New Bank Token Access Right','Master Bank Token Access Right, Button Add New Bank Token Access Right',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTA005'
insert into [SYS_AccessControlObject] values ('MBTA005','Button Save Bank Token Access Right','Master Bank Token Access Right, Button Save Bank Token Access Right',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTA006'
insert into [SYS_AccessControlObject] values ('MBTA006','Button Delete Bank Token Access Right','Master Bank Token Access Right, Button Delete Bank Token Access Right',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTA007'
insert into [SYS_AccessControlObject] values ('MBTA007','Button Lock Mode Bank Token Access Right','Master Bank Token Access Right, Button Lock Mode Bank Token Access Right',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTA008'
insert into [SYS_AccessControlObject] values ('MBTA008','Button Audit Bank Token Access Right','Master Bank Token Access Right, Button Audit Bank Token Access Right',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTB001'
insert into [SYS_AccessControlObject] values ('MBTB001','Master Bank Token Bank, Screen Browse','Master Bank Token Bank, Screen Browse',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTB002'
insert into [SYS_AccessControlObject] values ('MBTB002','Master Bank Token Bank, Screen Entry Insert','Master Bank Token Bank, Screen Entry Insert',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTB003'
insert into [SYS_AccessControlObject] values ('MBTB003','Master Bank Token Bank, Screen Entry Edit','Master Bank Token Bank, Screen Entry Edit',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTB004'
insert into [SYS_AccessControlObject] values ('MBTB004','Button Add New Bank Token Bank','Master Bank Token Bank, Button Add New Bank Token Bank',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTB005'
insert into [SYS_AccessControlObject] values ('MBTB005','Button Save Bank Token Bank','Master Bank Token Bank, Button Save Bank Token Bank',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTB006'
insert into [SYS_AccessControlObject] values ('MBTB006','Button Delete Bank Token Bank','Master Bank Token Bank, Button Delete Bank Token Bank',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTB007'
insert into [SYS_AccessControlObject] values ('MBTB007','Button Lock Mode Bank Token Bank','Master Bank Token Bank, Button Lock Mode Bank Token Bank',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTB008'
insert into [SYS_AccessControlObject] values ('MBTB008','Button Audit Bank Token Bank','Master Bank Token Bank, Button Audit Bank Token Bank',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTD001'
insert into [SYS_AccessControlObject] values ('MBTD001','Master Bank Token Entity Detail, Screen Browse','Master Bank Token Entity Detail, Screen Browse',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTD002'
insert into [SYS_AccessControlObject] values ('MBTD002','Master Bank Token Entity Detail, Screen Entry Insert','Master Bank Token Entity Detail, Screen Entry Insert',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTD003'
insert into [SYS_AccessControlObject] values ('MBTD003','Master Bank Token Entity Detail, Screen Entry Edit','Master Bank Token Entity Detail, Screen Entry Edit',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTD004'
insert into [SYS_AccessControlObject] values ('MBTD004','Button Add New Bank Token Entity Detail','Master Bank Token Entity Detail, Button Add New Bank Token Entity Detail',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTD005'
insert into [SYS_AccessControlObject] values ('MBTD005','Button Save Bank Token Entity Detail','Master Bank Token Entity Detail, Button Save Bank Token Entity Detail',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTD006'
insert into [SYS_AccessControlObject] values ('MBTD006','Button Delete Bank Token Entity Detail','Master Bank Token Entity Detail, Button Delete Bank Token Entity Detail',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTD007'
insert into [SYS_AccessControlObject] values ('MBTD007','Button Lock Mode Bank Token Entity Detail','Master Bank Token Entity Detail, Button Lock Mode Bank Token Entity Detail',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTD008'
insert into [SYS_AccessControlObject] values ('MBTD008','Button Audit Bank Token Entity Detail','Master Bank Token Entity Detail, Button Audit Bank Token Entity Detail',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTE001'
insert into [SYS_AccessControlObject] values ('MBTE001','Master Bank Token Entity, Screen Browse','Master Bank Token Entity, Screen Browse',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTE002'
insert into [SYS_AccessControlObject] values ('MBTE002','Master Bank Token Entity, Screen Entry Insert','Master Bank Token Entity, Screen Entry Insert',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTE003'
insert into [SYS_AccessControlObject] values ('MBTE003','Master Bank Token Entity, Screen Entry Edit','Master Bank Token Entity, Screen Entry Edit',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTE004'
insert into [SYS_AccessControlObject] values ('MBTE004','Button Add New Bank Token Entity','Master Bank Token Entity, Button Add New Bank Token Entity',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTE005'
insert into [SYS_AccessControlObject] values ('MBTE005','Button Save Bank Token Entity','Master Bank Token Entity, Button Save Bank Token Entity',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTE006'
insert into [SYS_AccessControlObject] values ('MBTE006','Button Delete Bank Token Entity','Master Bank Token Entity, Button Delete Bank Token Entity',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTE007'
insert into [SYS_AccessControlObject] values ('MBTE007','Button Lock Mode Bank Token Entity','Master Bank Token Entity, Button Lock Mode Bank Token Entity',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTE008'
insert into [SYS_AccessControlObject] values ('MBTE008','Button Audit Bank Token Entity','Master Bank Token Entity, Button Audit Bank Token Entity',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTG001'
insert into [SYS_AccessControlObject] values ('MBTG001','Master Bank Token Entity Group, Screen Browse','Master Bank Token Entity Group, Screen Browse',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTG002'
insert into [SYS_AccessControlObject] values ('MBTG002','Master Bank Token Entity Group, Screen Entry Insert','Master Bank Token Entity Group, Screen Entry Insert',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTG003'
insert into [SYS_AccessControlObject] values ('MBTG003','Master Bank Token Entity Group, Screen Entry Edit','Master Bank Token Entity Group, Screen Entry Edit',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTG004'
insert into [SYS_AccessControlObject] values ('MBTG004','Button Add New Bank Token Entity Group','Master Bank Token Entity Group, Button Add New Bank Token Entity Group',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTG005'
insert into [SYS_AccessControlObject] values ('MBTG005','Button Save Bank Token Entity Group','Master Bank Token Entity Group, Button Save Bank Token Entity Group',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTG006'
insert into [SYS_AccessControlObject] values ('MBTG006','Button Delete Bank Token Entity Group','Master Bank Token Entity Group, Button Delete Bank Token Entity Group',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTG007'
insert into [SYS_AccessControlObject] values ('MBTG007','Button Lock Mode Bank Token Entity Group','Master Bank Token Entity Group, Button Lock Mode Bank Token Entity Group',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MBTG008'
insert into [SYS_AccessControlObject] values ('MBTG008','Button Audit Bank Token Entity Group','Master Bank Token Entity Group, Button Audit Bank Token Entity Group',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='MPHD009'
insert into [SYS_AccessControlObject] values ('MPHD009','Button Print Item Mobile Plan',' Button Print Item Mobile Plan',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='RIFL001'
insert into [SYS_AccessControlObject] values ('RIFL001','Request Fulfillment Browse','Request Fulfillment Browse',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='TNEM001'
insert into [SYS_AccessControlObject] values ('TNEM001','Telephone Number Head, Screen Browse','Telephone Number Head, Screen Browse',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='TNEM002'
insert into [SYS_AccessControlObject] values ('TNEM002','Telephone Number Head, Screen Entry Insert','Telephone Number Head, Screen Entry Insert',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='TNEM003'
insert into [SYS_AccessControlObject] values ('TNEM003','Telephone Number Head, Screen Entry Edit','Telephone Number Head, Screen Entry Edit',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='TNEM004'
insert into [SYS_AccessControlObject] values ('TNEM004','Button Add New Telephone Number','Button Add New Telephone Number',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='TNEM005'
insert into [SYS_AccessControlObject] values ('TNEM005','Button Save Telephone Number','Button Save Telephone Number',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='TNEM006'
insert into [SYS_AccessControlObject] values ('TNEM006','Button Delete Telephone Number','Button Delete Telephone Number',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='TNEM007'
insert into [SYS_AccessControlObject] values ('TNEM007','Button Edit Telephone Number','Button Edit Telephone Number',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='TNEM008'
insert into [SYS_AccessControlObject] values ('TNEM008','Button Audit Telephone Number','Button Audit Telephone Number',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='TNEM009'
insert into [SYS_AccessControlObject] values ('TNEM009','Button Print Telephone Number','Button Print Telephone Number',NULL,'A')
-- delete [SYS_AccessControlObject]  where  [code]='UARP001'
insert into [SYS_AccessControlObject] values ('UARP001','User System Access Report,User System Access Report Screen','User System Access Report,User System Access Report Screen',NULL,'A')
-- delete [SYS_ApprovalStatus]  where  [company_code]='C001' AND [code]='H'
insert into [SYS_ApprovalStatus] values ('C001','H','Pending HOD Approval','Pending HOD Approval','5','A')
-- update [SYS_ApprovalStatus] set  [description]='Pending Approval', [description_local]='Pending Approval', [sequence]='2', [status]='A' where  [company_code]='C001' AND [code]='P'
update [SYS_ApprovalStatus] set  [description]='Pending Approval', [description_local]='Pending', [sequence]='2', [status]='A' where  [company_code]='C001' AND [code]='P'
-- update [SYS_ApprovalStatus] set  [description]='Review', [description_local]='Review', [sequence]='6', [status]='A' where  [company_code]='C001' AND [code]='V'
update [SYS_ApprovalStatus] set  [description]='Pending Review', [description_local]='Review', [sequence]='6', [status]='A' where  [company_code]='C001' AND [code]='V'
-- delete [SYS_AutoNumberItemBankTokenHead]  where  [company_code]='C001'
insert into [SYS_AutoNumberItemBankTokenHead] values ('C001','BT',1,'','000000')
-- delete [SYS_ControlType]  where  [company_code]='C001' AND [code]='GVW'
insert into [SYS_ControlType] values ('C001','GVW','Gridview','','3','I')
-- delete [SYS_HandoverItemDetailStatus]  where  [company_code]='C001' AND [code]='C'
insert into [SYS_HandoverItemDetailStatus] values ('C001','C','Pending Collection','','2','A')
-- update [SYS_HandoverItemDetailStatus] set  [description]='Damaged', [description_local]='', [sequence]='4', [status]='A' where  [company_code]='C001' AND [code]='D'
update [SYS_HandoverItemDetailStatus] set  [description]='Damaged', [description_local]='', [sequence]='6', [status]='A' where  [company_code]='C001' AND [code]='D'
-- update [SYS_HandoverItemDetailStatus] set  [description]='Issued', [description_local]='', [sequence]='1', [status]='A' where  [company_code]='C001' AND [code]='I'
update [SYS_HandoverItemDetailStatus] set  [description]='Issued', [description_local]='', [sequence]='3', [status]='A' where  [company_code]='C001' AND [code]='I'
-- update [SYS_HandoverItemDetailStatus] set  [description]='Lost', [description_local]='', [sequence]='3', [status]='A' where  [company_code]='C001' AND [code]='L'
update [SYS_HandoverItemDetailStatus] set  [description]='Lost', [description_local]='', [sequence]='5', [status]='A' where  [company_code]='C001' AND [code]='L'
-- delete [SYS_HandoverItemDetailStatus]  where  [company_code]='C001' AND [code]='P'
insert into [SYS_HandoverItemDetailStatus] values ('C001','P','Processing','','1','A')
-- update [SYS_HandoverItemDetailStatus] set  [description]='Returned', [description_local]='', [sequence]='2', [status]='A' where  [company_code]='C001' AND [code]='R'
update [SYS_HandoverItemDetailStatus] set  [description]='Returned', [description_local]='', [sequence]='4', [status]='A' where  [company_code]='C001' AND [code]='R'
-- delete [SYS_ItemBankTokenHeadStatus]  where  [company_code]='C001' AND [code]='A'
insert into [SYS_ItemBankTokenHeadStatus] values ('C001','A','Available','','999','A')
-- delete [SYS_ItemBankTokenHeadStatus]  where  [company_code]='C001' AND [code]='C'
insert into [SYS_ItemBankTokenHeadStatus] values ('C001','C','Pending Collection','','999','A')
-- delete [SYS_ItemBankTokenHeadStatus]  where  [company_code]='C001' AND [code]='D'
insert into [SYS_ItemBankTokenHeadStatus] values ('C001','D','Damaged','','999','A')
-- delete [SYS_ItemBankTokenHeadStatus]  where  [company_code]='C001' AND [code]='I'
insert into [SYS_ItemBankTokenHeadStatus] values ('C001','I','Issued','','999','A')
-- delete [SYS_ItemBankTokenHeadStatus]  where  [company_code]='C001' AND [code]='L'
insert into [SYS_ItemBankTokenHeadStatus] values ('C001','L','Lost','','999','A')
-- delete [SYS_ItemBankTokenHeadStatus]  where  [company_code]='C001' AND [code]='P'
insert into [SYS_ItemBankTokenHeadStatus] values ('C001','P','Processing','','999','A')
-- delete [SYS_ItemBankTokenHeadStatus]  where  [company_code]='C001' AND [code]='R'
insert into [SYS_ItemBankTokenHeadStatus] values ('C001','R','Returned to Bank','','999','A')
-- delete [SYS_ItemCarParkHeadStatus]  where  [company_code]='C001' AND [code]='C'
insert into [SYS_ItemCarParkHeadStatus] values ('C001','C','Pending Collection','','999','A')
-- delete [SYS_ItemCarParkHeadStatus]  where  [company_code]='C001' AND [code]='P'
insert into [SYS_ItemCarParkHeadStatus] values ('C001','P','Processing','','999','A')
-- delete [SYS_ItemColumn]  where  [company_code]='C001' AND [code]='N'
insert into [SYS_ItemColumn] values ('C001','N','None','','3','A')
-- delete [SYS_ItemCorporateCardHeadStatus]  where  [company_code]='C001' AND [code]='C'
insert into [SYS_ItemCorporateCardHeadStatus] values ('C001','C','Pending Collection','','999','A')
-- delete [SYS_ItemCorporateCardHeadStatus]  where  [company_code]='C001' AND [code]='P'
insert into [SYS_ItemCorporateCardHeadStatus] values ('C001','P','Processing','','999','A')
-- delete [SYS_ItemMobilePhoneHeadStatus]  where  [company_code]='C001' AND [code]='C'
insert into [SYS_ItemMobilePhoneHeadStatus] values ('C001','C','Pending Collection','','999','A')
-- delete [SYS_ItemMobilePhoneHeadStatus]  where  [company_code]='C001' AND [code]='P'
insert into [SYS_ItemMobilePhoneHeadStatus] values ('C001','P','Processing','','999','A')
-- delete [SYS_ItemMobilePlanHeadStatus]  where  [company_code]='C001' AND [code]='C'
insert into [SYS_ItemMobilePlanHeadStatus] values ('C001','C','Pending Collection','','999','A')
-- delete [SYS_ItemMobilePlanHeadStatus]  where  [company_code]='C001' AND [code]='P'
insert into [SYS_ItemMobilePlanHeadStatus] values ('C001','P','Processing','','999','A')
-- delete [SYS_RequestItemBankTokenStatus]  where  [company_code]='C001' AND [code]='A'
insert into [SYS_RequestItemBankTokenStatus] values ('C001','A','Add','Add','2','A')
-- delete [SYS_RequestItemBankTokenStatus]  where  [company_code]='C001' AND [code]='N'
insert into [SYS_RequestItemBankTokenStatus] values ('C001','N','No change','No change','1','A')
-- delete [SYS_RequestItemBankTokenStatus]  where  [company_code]='C001' AND [code]='R'
insert into [SYS_RequestItemBankTokenStatus] values ('C001','R','Revoke','Revoke','4','A')
-- delete [SYS_RequestItemBankTokenStatus]  where  [company_code]='C001' AND [code]='U'
insert into [SYS_RequestItemBankTokenStatus] values ('C001','U','Update','Update','3','A')
-- delete [SYS_TelephoneNumberHeadStatus]  where  [company_code]='C001' AND [code]='A'
insert into [SYS_TelephoneNumberHeadStatus] values ('C001','A','Available','Available','1','A')
-- delete [SYS_TelephoneNumberHeadStatus]  where  [company_code]='C001' AND [code]='D'
insert into [SYS_TelephoneNumberHeadStatus] values ('C001','D','Dispose','Dispose','3','A')
-- delete [SYS_TelephoneNumberHeadStatus]  where  [company_code]='C001' AND [code]='I'
insert into [SYS_TelephoneNumberHeadStatus] values ('C001','I','Issued','Issued','2','A')
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ADMINGROUP' AND [usergroup_type]='G' AND [object_id]='1044'
insert into [User_AccessControl] values ('C001','ADMINGROUP','G','1044','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ADMINGROUP' AND [usergroup_type]='G' AND [object_id]='TNEM001'
insert into [User_AccessControl] values ('C001','ADMINGROUP','G','TNEM001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ADMINGROUP' AND [usergroup_type]='G' AND [object_id]='TNEM002'
insert into [User_AccessControl] values ('C001','ADMINGROUP','G','TNEM002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ADMINGROUP' AND [usergroup_type]='G' AND [object_id]='TNEM003'
insert into [User_AccessControl] values ('C001','ADMINGROUP','G','TNEM003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ADMINGROUP' AND [usergroup_type]='G' AND [object_id]='TNEM004'
insert into [User_AccessControl] values ('C001','ADMINGROUP','G','TNEM004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ADMINGROUP' AND [usergroup_type]='G' AND [object_id]='TNEM005'
insert into [User_AccessControl] values ('C001','ADMINGROUP','G','TNEM005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ADMINGROUP' AND [usergroup_type]='G' AND [object_id]='TNEM006'
insert into [User_AccessControl] values ('C001','ADMINGROUP','G','TNEM006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ADMINGROUP' AND [usergroup_type]='G' AND [object_id]='TNEM007'
insert into [User_AccessControl] values ('C001','ADMINGROUP','G','TNEM007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ADMINGROUP' AND [usergroup_type]='G' AND [object_id]='TNEM008'
insert into [User_AccessControl] values ('C001','ADMINGROUP','G','TNEM008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ADMINGROUP' AND [usergroup_type]='G' AND [object_id]='TNEM009'
insert into [User_AccessControl] values ('C001','ADMINGROUP','G','TNEM009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='0001'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','0001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='0002'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','0002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='0003'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','0003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='0004'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','0004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='0005'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','0005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='0006'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','0006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='0007'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','0007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='1033'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','1033','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='1034'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','1034','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='1035'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','1035','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='1036'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','1036','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='1037'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','1037','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='1040'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','1040','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='1042'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','1042','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='1043'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','1043','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='1044'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','1044','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='BTRP001'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','BTRP001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='CPHD009'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','CPHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='EMHD016'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','EMHD016','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='EMHD017'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','EMHD017','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='EMHD025'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','EMHD025','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='IBTD001'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','IBTD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='IBTH001'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','IBTH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='IBTH002'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','IBTH002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='IBTH003'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','IBTH003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='IBTH004'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','IBTH004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='IBTH005'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','IBTH005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='IBTH006'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','IBTH006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='IBTH007'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','IBTH007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='IBTH008'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','IBTH008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='IHHD010'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','IHHD010','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='IHHD011'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','IHHD011','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='IRHD011'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','IRHD011','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='IRHD012'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','IRHD012','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTA001'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTA001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTA002'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTA002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTA003'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTA003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTA004'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTA004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTA005'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTA005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTA006'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTA006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTA007'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTA007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTA008'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTA008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTB001'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTB001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTB002'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTB002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTB003'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTB003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTB004'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTB004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTB005'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTB005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTB006'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTB006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTB007'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTB007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTB008'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTB008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTD001'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTD002'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTD003'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTD004'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTD005'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTD006'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTD007'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTD008'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTE001'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTE001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTE002'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTE002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTE003'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTE003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTE004'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTE004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTE005'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTE005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTE006'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTE006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTE007'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTE007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTE008'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTE008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTG001'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTG001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTG002'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTG002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTG003'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTG003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTG004'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTG004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTG005'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTG005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTG006'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTG006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTG007'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTG007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MBTG008'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MBTG008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='MPHD009'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','MPHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='RIFL001'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','RIFL001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='TNEM001'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','TNEM001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='TNEM002'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','TNEM002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='TNEM003'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','TNEM003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='TNEM004'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','TNEM004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='TNEM005'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','TNEM005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='TNEM006'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','TNEM006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='TNEM007'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','TNEM007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='TNEM008'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','TNEM008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='TNEM009'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','TNEM009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ALLMODULES' AND [usergroup_type]='G' AND [object_id]='UARP001'
insert into [User_AccessControl] values ('C001','ALLMODULES','G','UARP001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='APPROVER' AND [usergroup_type]='G' AND [object_id]='0002'
insert into [User_AccessControl] values ('C001','APPROVER','G','0002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='APPROVER' AND [usergroup_type]='G' AND [object_id]='0004'
insert into [User_AccessControl] values ('C001','APPROVER','G','0004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='APPROVER' AND [usergroup_type]='G' AND [object_id]='1043'
insert into [User_AccessControl] values ('C001','APPROVER','G','1043','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='APPROVER' AND [usergroup_type]='G' AND [object_id]='UARP001'
insert into [User_AccessControl] values ('C001','APPROVER','G','UARP001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='DELETEACC' AND [usergroup_type]='G' AND [object_id]='0003'
insert into [User_AccessControl] values ('C001','DELETEACC','G','0003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='HRGROUP' AND [usergroup_type]='G' AND [object_id]='0001'
insert into [User_AccessControl] values ('C001','HRGROUP','G','0001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='HRGROUP' AND [usergroup_type]='G' AND [object_id]='1022'
insert into [User_AccessControl] values ('C001','HRGROUP','G','1022','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='HRGROUP' AND [usergroup_type]='G' AND [object_id]='ECHB001'
insert into [User_AccessControl] values ('C001','HRGROUP','G','ECHB001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='HRGROUP' AND [usergroup_type]='G' AND [object_id]='ECHE001'
insert into [User_AccessControl] values ('C001','HRGROUP','G','ECHE001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='HRGROUP' AND [usergroup_type]='G' AND [object_id]='ECHE002'
insert into [User_AccessControl] values ('C001','HRGROUP','G','ECHE002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='HRGROUP' AND [usergroup_type]='G' AND [object_id]='EMHD025'
insert into [User_AccessControl] values ('C001','HRGROUP','G','EMHD025','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='0001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','0001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='0004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','0004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='0005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','0005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='0006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','0006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1016'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1016','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1017'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1017','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1018'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1018','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1019'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1019','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1020'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1020','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1021'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1021','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1022'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1022','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1031'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1031','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1032'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1032','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1033'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1033','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1034'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1034','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1035'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1035','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1036'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1036','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1037'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1037','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1040'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1040','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='1042'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','1042','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='BTRP001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','BTRP001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ECHB001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ECHB001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ECHE001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ECHE001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ECHE002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ECHE002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='HEBR001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','HEBR001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='HEBR007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','HEBR007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IBTD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IBTD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IBTH001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IBTH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IBTH002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IBTH002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IBTH003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IBTH003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IBTH004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IBTH004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IBTH005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IBTH005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IBTH006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IBTH006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IBTH007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IBTH007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IBTH008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IBTH008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ICHD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ICHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ICHD002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ICHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ICHD003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ICHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ICHD004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ICHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ICHD005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ICHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ICHD006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ICHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ICHD007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ICHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ICHD008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ICHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ICHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ICHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IHHD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IHHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IHHD002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IHHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IHHD003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IHHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IHHD004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IHHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IHHD005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IHHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IHHD006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IHHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IHHD007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IHHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IHHD008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IHHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IHHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IHHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IIRP001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IIRP001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IPRH001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IPRH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IRHD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IRHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IRHD002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IRHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IRHD003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IRHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IRHD007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IRHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IRHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IRHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IRHD011'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IRHD011','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='IRHD012'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','IRHD012','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ITHD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ITHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ITHD002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ITHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ITHD003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ITHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ITHD004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ITHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ITHD005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ITHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ITHD006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ITHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ITHD007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ITHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ITHD008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ITHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='ITHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','ITHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTA001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTA001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTA002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTA002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTA003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTA003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTA004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTA004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTA005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTA005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTA006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTA006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTA007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTA007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTA008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTA008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTB001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTB001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTB002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTB002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTB003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTB003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTB004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTB004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTB005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTB005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTB006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTB006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTB007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTB007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTB008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTB008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTD002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTD003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTD004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTD005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTD006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTD007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTD008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTE001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTE001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTE002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTE002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTE003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTE003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTE004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTE004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTE005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTE005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTE006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTE006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTE007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTE007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTE008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTE008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTG001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTG001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTG002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTG002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTG003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTG003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTG004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTG004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTG005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTG005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTG006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTG006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTG007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTG007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MBTG008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MBTG008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MECH001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MECH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MECH002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MECH002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MECH003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MECH003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MECH004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MECH004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MECH005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MECH005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MECH006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MECH006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MECH007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MECH007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MECH008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MECH008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='MECH009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','MECH009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRCS' AND [usergroup_type]='G' AND [object_id]='RIFL001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRCS','G','RIFL001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='0001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','0001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='0004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','0004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='0005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','0005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='0006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','0006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='1017'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','1017','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='1018'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','1018','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='1019'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','1019','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='1020'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','1020','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='1021'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','1021','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='1022'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','1022','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='1031'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','1031','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='1032'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','1032','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='1040'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','1040','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='CPHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','CPHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ECHB001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ECHB001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ECHE001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ECHE001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ECHE002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ECHE002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='HEBR007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','HEBR007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ICHD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ICHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ICHD002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ICHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ICHD003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ICHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ICHD004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ICHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ICHD005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ICHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ICHD006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ICHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ICHD007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ICHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ICHD008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ICHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ICHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ICHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IHHD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IHHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IHHD002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IHHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IHHD003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IHHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IHHD004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IHHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IHHD005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IHHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IHHD006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IHHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IHHD007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IHHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IHHD008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IHHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IHHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IHHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IIRP001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IIRP001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IPRH001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IPRH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IRHD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IRHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IRHD002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IRHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IRHD003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IRHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IRHD007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IRHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IRHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IRHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IRHD011'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IRHD011','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='IRHD012'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','IRHD012','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ITHD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ITHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ITHD002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ITHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ITHD003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ITHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ITHD004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ITHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ITHD005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ITHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ITHD006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ITHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ITHD007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ITHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ITHD008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ITHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='ITHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','ITHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='MECH001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','MECH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='MECH002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','MECH002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='MECH003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','MECH003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='MECH004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','MECH004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='MECH005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','MECH005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='MECH006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','MECH006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='MECH007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','MECH007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='MECH008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','MECH008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='MECH009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','MECH009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='MPHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','MPHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRHR' AND [usergroup_type]='G' AND [object_id]='RIFL001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRHR','G','RIFL001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='0001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','0001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='0004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','0004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='0005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','0005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='0006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','0006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='1016'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','1016','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='1017'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','1017','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='1018'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','1018','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='1019'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','1019','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='1020'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','1020','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='1021'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','1021','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='1022'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','1022','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='1031'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','1031','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='1032'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','1032','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='1040'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','1040','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ECHB001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ECHB001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ECHE001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ECHE001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ECHE002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ECHE002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='HEBR001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','HEBR001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='HEBR007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','HEBR007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ICHD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ICHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ICHD002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ICHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ICHD003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ICHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ICHD004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ICHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ICHD005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ICHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ICHD006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ICHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ICHD007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ICHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ICHD008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ICHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ICHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ICHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IHHD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IHHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IHHD002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IHHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IHHD003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IHHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IHHD004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IHHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IHHD005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IHHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IHHD006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IHHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IHHD007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IHHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IHHD008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IHHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IHHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IHHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IHHD010'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IHHD010','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IIRP001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IIRP001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IPRH001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IPRH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IRHD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IRHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IRHD002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IRHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IRHD003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IRHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IRHD007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IRHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IRHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IRHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IRHD011'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IRHD011','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='IRHD012'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','IRHD012','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ITHD001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ITHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ITHD002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ITHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ITHD003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ITHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ITHD004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ITHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ITHD005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ITHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ITHD006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ITHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ITHD007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ITHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ITHD008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ITHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='ITHD009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','ITHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='MECH001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','MECH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='MECH002'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','MECH002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='MECH003'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','MECH003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='MECH004'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','MECH004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='MECH005'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','MECH005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='MECH006'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','MECH006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='MECH007'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','MECH007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='MECH008'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','MECH008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='MECH009'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','MECH009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVDRIT' AND [usergroup_type]='G' AND [object_id]='RIFL001'
insert into [User_AccessControl] values ('C001','ITEMPROVDRIT','G','RIFL001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVIDER' AND [usergroup_type]='G' AND [object_id]='0001'
insert into [User_AccessControl] values ('C001','ITEMPROVIDER','G','0001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVIDER' AND [usergroup_type]='G' AND [object_id]='0004'
insert into [User_AccessControl] values ('C001','ITEMPROVIDER','G','0004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVIDER' AND [usergroup_type]='G' AND [object_id]='0005'
insert into [User_AccessControl] values ('C001','ITEMPROVIDER','G','0005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMPROVIDER' AND [usergroup_type]='G' AND [object_id]='0006'
insert into [User_AccessControl] values ('C001','ITEMPROVIDER','G','0006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRCS' AND [usergroup_type]='G' AND [object_id]='0002'
insert into [User_AccessControl] values ('C001','ITEMREVWRCS','G','0002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRCS' AND [usergroup_type]='G' AND [object_id]='1032'
insert into [User_AccessControl] values ('C001','ITEMREVWRCS','G','1032','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRCS' AND [usergroup_type]='G' AND [object_id]='IPRH001'
insert into [User_AccessControl] values ('C001','ITEMREVWRCS','G','IPRH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRCS' AND [usergroup_type]='G' AND [object_id]='IRHD001'
insert into [User_AccessControl] values ('C001','ITEMREVWRCS','G','IRHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRCS' AND [usergroup_type]='G' AND [object_id]='IRHD002'
insert into [User_AccessControl] values ('C001','ITEMREVWRCS','G','IRHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRCS' AND [usergroup_type]='G' AND [object_id]='IRHD003'
insert into [User_AccessControl] values ('C001','ITEMREVWRCS','G','IRHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRCS' AND [usergroup_type]='G' AND [object_id]='IRHD007'
insert into [User_AccessControl] values ('C001','ITEMREVWRCS','G','IRHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRCS' AND [usergroup_type]='G' AND [object_id]='IRHD009'
insert into [User_AccessControl] values ('C001','ITEMREVWRCS','G','IRHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRCS' AND [usergroup_type]='G' AND [object_id]='IRHD011'
insert into [User_AccessControl] values ('C001','ITEMREVWRCS','G','IRHD011','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRCS' AND [usergroup_type]='G' AND [object_id]='IRHD012'
insert into [User_AccessControl] values ('C001','ITEMREVWRCS','G','IRHD012','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRHR' AND [usergroup_type]='G' AND [object_id]='0002'
insert into [User_AccessControl] values ('C001','ITEMREVWRHR','G','0002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRHR' AND [usergroup_type]='G' AND [object_id]='1032'
insert into [User_AccessControl] values ('C001','ITEMREVWRHR','G','1032','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRHR' AND [usergroup_type]='G' AND [object_id]='IPRH001'
insert into [User_AccessControl] values ('C001','ITEMREVWRHR','G','IPRH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRHR' AND [usergroup_type]='G' AND [object_id]='IRHD001'
insert into [User_AccessControl] values ('C001','ITEMREVWRHR','G','IRHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRHR' AND [usergroup_type]='G' AND [object_id]='IRHD002'
insert into [User_AccessControl] values ('C001','ITEMREVWRHR','G','IRHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRHR' AND [usergroup_type]='G' AND [object_id]='IRHD003'
insert into [User_AccessControl] values ('C001','ITEMREVWRHR','G','IRHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRHR' AND [usergroup_type]='G' AND [object_id]='IRHD007'
insert into [User_AccessControl] values ('C001','ITEMREVWRHR','G','IRHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRHR' AND [usergroup_type]='G' AND [object_id]='IRHD009'
insert into [User_AccessControl] values ('C001','ITEMREVWRHR','G','IRHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRHR' AND [usergroup_type]='G' AND [object_id]='IRHD011'
insert into [User_AccessControl] values ('C001','ITEMREVWRHR','G','IRHD011','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRHR' AND [usergroup_type]='G' AND [object_id]='IRHD012'
insert into [User_AccessControl] values ('C001','ITEMREVWRHR','G','IRHD012','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRIT' AND [usergroup_type]='G' AND [object_id]='0002'
insert into [User_AccessControl] values ('C001','ITEMREVWRIT','G','0002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRIT' AND [usergroup_type]='G' AND [object_id]='1032'
insert into [User_AccessControl] values ('C001','ITEMREVWRIT','G','1032','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRIT' AND [usergroup_type]='G' AND [object_id]='IHHD010'
insert into [User_AccessControl] values ('C001','ITEMREVWRIT','G','IHHD010','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRIT' AND [usergroup_type]='G' AND [object_id]='IHHD011'
insert into [User_AccessControl] values ('C001','ITEMREVWRIT','G','IHHD011','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRIT' AND [usergroup_type]='G' AND [object_id]='IPRH001'
insert into [User_AccessControl] values ('C001','ITEMREVWRIT','G','IPRH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRIT' AND [usergroup_type]='G' AND [object_id]='IRHD001'
insert into [User_AccessControl] values ('C001','ITEMREVWRIT','G','IRHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRIT' AND [usergroup_type]='G' AND [object_id]='IRHD002'
insert into [User_AccessControl] values ('C001','ITEMREVWRIT','G','IRHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRIT' AND [usergroup_type]='G' AND [object_id]='IRHD003'
insert into [User_AccessControl] values ('C001','ITEMREVWRIT','G','IRHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRIT' AND [usergroup_type]='G' AND [object_id]='IRHD007'
insert into [User_AccessControl] values ('C001','ITEMREVWRIT','G','IRHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRIT' AND [usergroup_type]='G' AND [object_id]='IRHD009'
insert into [User_AccessControl] values ('C001','ITEMREVWRIT','G','IRHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRIT' AND [usergroup_type]='G' AND [object_id]='IRHD011'
insert into [User_AccessControl] values ('C001','ITEMREVWRIT','G','IRHD011','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='ITEMREVWRIT' AND [usergroup_type]='G' AND [object_id]='IRHD012'
insert into [User_AccessControl] values ('C001','ITEMREVWRIT','G','IRHD012','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='LIMITEDADMIN' AND [usergroup_type]='G' AND [object_id]='0001'
insert into [User_AccessControl] values ('C001','LIMITEDADMIN','G','0001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='LIMITEDADMIN' AND [usergroup_type]='G' AND [object_id]='0002'
insert into [User_AccessControl] values ('C001','LIMITEDADMIN','G','0002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='LIMITEDADMIN' AND [usergroup_type]='G' AND [object_id]='0003'
insert into [User_AccessControl] values ('C001','LIMITEDADMIN','G','0003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='LIMITEDADMIN' AND [usergroup_type]='G' AND [object_id]='0004'
insert into [User_AccessControl] values ('C001','LIMITEDADMIN','G','0004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='LIMITEDADMIN' AND [usergroup_type]='G' AND [object_id]='0007'
insert into [User_AccessControl] values ('C001','LIMITEDADMIN','G','0007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='LIMITEDADMIN' AND [usergroup_type]='G' AND [object_id]='1043'
insert into [User_AccessControl] values ('C001','LIMITEDADMIN','G','1043','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='LIMITEDADMIN' AND [usergroup_type]='G' AND [object_id]='1044'
insert into [User_AccessControl] values ('C001','LIMITEDADMIN','G','1044','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='LIMITEDADMIN' AND [usergroup_type]='G' AND [object_id]='TNEM001'
insert into [User_AccessControl] values ('C001','LIMITEDADMIN','G','TNEM001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='LIMITEDADMIN' AND [usergroup_type]='G' AND [object_id]='TNEM002'
insert into [User_AccessControl] values ('C001','LIMITEDADMIN','G','TNEM002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='LIMITEDADMIN' AND [usergroup_type]='G' AND [object_id]='TNEM003'
insert into [User_AccessControl] values ('C001','LIMITEDADMIN','G','TNEM003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='LIMITEDADMIN' AND [usergroup_type]='G' AND [object_id]='TNEM008'
insert into [User_AccessControl] values ('C001','LIMITEDADMIN','G','TNEM008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='LIMITEDADMIN' AND [usergroup_type]='G' AND [object_id]='TNEM009'
insert into [User_AccessControl] values ('C001','LIMITEDADMIN','G','TNEM009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='LIMITEDADMIN' AND [usergroup_type]='G' AND [object_id]='UARP001'
insert into [User_AccessControl] values ('C001','LIMITEDADMIN','G','UARP001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='REQUESTER' AND [usergroup_type]='G' AND [object_id]='0001'
insert into [User_AccessControl] values ('C001','REQUESTER','G','0001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='TOPMGMT' AND [usergroup_type]='G' AND [object_id]='0004'
insert into [User_AccessControl] values ('C001','TOPMGMT','G','0004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='TOPMGMT' AND [usergroup_type]='G' AND [object_id]='1042'
insert into [User_AccessControl] values ('C001','TOPMGMT','G','1042','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='TOPMGMT' AND [usergroup_type]='G' AND [object_id]='1043'
insert into [User_AccessControl] values ('C001','TOPMGMT','G','1043','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='TOPMGMT' AND [usergroup_type]='G' AND [object_id]='BTRP001'
insert into [User_AccessControl] values ('C001','TOPMGMT','G','BTRP001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_AccessControl]  where  [company_code]='C001' AND [usergroup_id]='TOPMGMT' AND [usergroup_type]='G' AND [object_id]='UARP001'
insert into [User_AccessControl] values ('C001','TOPMGMT','G','UARP001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_Group]  where  [company_code]='C001' AND [user_id]='HELPDESK01' AND [group_code]='ITEMPROVDRIT'
insert into [User_Group] values ('C001','HELPDESK01','ITEMPROVDRIT',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_Group]  where  [company_code]='C001' AND [user_id]='HELPDESK02' AND [group_code]='ITEMPROVDRIT'
insert into [User_Group] values ('C001','HELPDESK02','ITEMPROVDRIT',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_Group]  where  [company_code]='C001' AND [user_id]='ICOF-033' AND [group_code]='ITEMPROVDRIT'
insert into [User_Group] values ('C001','ICOF-033','ITEMPROVDRIT',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_Group]  where  [company_code]='C001' AND [user_id]='ICOF-033' AND [group_code]='ITEMREVWRIT'
insert into [User_Group] values ('C001','ICOF-033','ITEMREVWRIT',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_Group]  where  [company_code]='C001' AND [user_id]='ICOF-063' AND [group_code]='ITEMPROVDRCS'
insert into [User_Group] values ('C001','ICOF-063','ITEMPROVDRCS',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_Group]  where  [company_code]='C001' AND [user_id]='ICOF-063' AND [group_code]='ITEMREVWRCS'
insert into [User_Group] values ('C001','ICOF-063','ITEMREVWRCS',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_Group]  where  [company_code]='C001' AND [user_id]='ICOF-208' AND [group_code]='ITEMREVWRHR'
insert into [User_Group] values ('C001','ICOF-208','ITEMREVWRHR',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_Group]  where  [company_code]='C001' AND [user_id]='ICOF-248' AND [group_code]='ITEMPROVDRCS'
insert into [User_Group] values ('C001','ICOF-248','ITEMPROVDRCS',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_Group]  where  [company_code]='C001' AND [user_id]='ICOF-248' AND [group_code]='ITEMREVWRCS'
insert into [User_Group] values ('C001','ICOF-248','ITEMREVWRCS',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_Group]  where  [company_code]='C001' AND [user_id]='ICOF-314' AND [group_code]='ITEMPROVDRCS'
insert into [User_Group] values ('C001','ICOF-314','ITEMPROVDRCS',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_Group]  where  [company_code]='C001' AND [user_id]='ICOF-314' AND [group_code]='ITEMREVWRCS'
insert into [User_Group] values ('C001','ICOF-314','ITEMREVWRCS',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_Group]  where  [company_code]='C001' AND [user_id]='MMH-72' AND [group_code]='ITEMREVWRHR'
insert into [User_Group] values ('C001','MMH-72','ITEMREVWRHR',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_Group]  where  [company_code]='C001' AND [user_id]='ICOF-308' AND [group_code]='ITEMREVWRHR'
insert into [User_Group] values ('C001','ICOF-308','ITEMREVWRHR',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE())
-- delete [User_ItemProvider]  where  [company_code]='C001' AND [user_id]='MMH-72' AND [itemprovider_code]='HRADM'
insert into [User_ItemProvider] values ('C001','MMH-72','HRADM','ADMIN',GETDATE(),'ADMIN',GETDATE())

delete User_AccessControl where Object_ID not in (
	select code from SYS_AccessControlObject where Status='A'
	union select menu_id from Menu_Head where Status='A'
	)
delete [User_Group]  where  [group_code] NOT IN (SELECT Code FROM Master_UserGroup WHERE Status = 'A')


