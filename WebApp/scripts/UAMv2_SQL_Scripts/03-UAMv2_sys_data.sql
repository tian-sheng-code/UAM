--!!IMPORTANT!! Please capture the output table into excel file

insert into SYS_ItemMobilePhoneHeadStatus
select 'C001','A','Available','Available',1,'A'
union select 'C001','I','Issued','Issued',2,'A'
union select 'C001','L','Lost','Lost',3,'A'
union select 'C001','D','Damaged','Damaged',4,'A'
union select 'C001','X','Disposed','Disposed',5,'A'

insert into SYS_ItemMobilePlanDetailStatus
select 'C001','A','Active','Active',1,'A'
union select 'C001','E','Expired','Expired',2,'A'
union select 'C001','T','Terminated','Terminated',3,'A'

insert into SYS_ItemMobilePlanHeadStatus
select 'C001','A','Available','Available',1,'A'
union select 'C001','I','Issued','Issued',2,'A'
union select 'C001','T','Terminated','Terminated',3,'A'
union select 'C001','L','Lost','Lost',4,'A'
union select 'C001','D','Damaged','Damaged',5,'A'

insert into SYS_ItemCarParkHeadStatus
select 'C001','A','Available','Available',1,'A'
union select 'C001','I','Issued','Issued',2,'A'
union select 'C001','L','Lost','Lost',3,'A'
union select 'C001','D','Damaged','Damaged',4,'A'
union select 'C001','X','Disposed','Disposed',5,'A'
union select 'C001','R','Returned','Returned',6,'A'

insert into SYS_ItemCorporateCardHeadStatus
select 'C001','A','Available','Available',1,'A'
union select 'C001','I','Issued','Issued',2,'A'
union select 'C001','L','Lost','Lost',3,'A'
union select 'C001','D','Damaged','Damaged',4,'A'
union select 'C001','X','Disposed','Disposed',5,'A'
union select 'C001','R','Returned','Returned',6,'A'

insert into SYS_AutoNumberItemCarParkHead values('C001','CP',1,'','0000')
insert into SYS_AutoNumberItemCorporateCardHead values('C001','CC',1,'','0000')
insert into SYS_AutoNumberItemMobilePhoneHead values('C001','HP',1,'','0000')
insert into SYS_AutoNumberItemMobilePlanHead values('C001','MP',1,'','0000')

insert into Menu_Head(Company_Code, Menu_ID, Description, Parent_ID, Sequence, Target, Navigate_Url, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select 'C001', '1024', 'Mobile Phone', 1000, 16, '_self', '..\ItemMobilePhoneBrowse.aspx', 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1025', 'Mobile Plan', 1000, 17, '_self', '..\ItemMobilePlanBrowse.aspx', 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1026', 'Car Park', 1000, 18, '_self', '..\ItemCarParkBrowse.aspx', 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1027', 'Corporate Card', 1000, 20, '_self', '..\ItemCorporateCardBrowse.aspx', 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1028', 'Mobile Phone Brand', 1000, 21, '_self', '..\MasterBrowse.aspx?t=MASTERMOBILEPHONEBRAND', 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1029', 'Mobile Provider', 1000, 22, '_self', '..\MasterBrowse.aspx?t=MASTERMOBILEPROVIDER', 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1030', 'Mobile Plan Value Added', 1000, 23, '_self', '..\MasterBrowse.aspx?t=MASTERMOBILEPLANVALUEADD', 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()

insert into SYS_AccessControlObject(Code, Description, Description_Info, Status)
select Code, Descr, Descr, 'A' from
(
--item mobile phone
select 'HPHD001' Code, 'Item Mobile Phone Head, Screen Browse' Descr
union select 'HPHD002', 'Item Mobile Phone Head, Screen Entry Insert'
union select 'HPHD003', 'Item Mobile Phone Head, Screen Entry Edit'
union select 'HPHD004', 'Button Add New Item Mobile Phone'
union select 'HPHD005', 'Button Save Item Mobile Phone'
union select 'HPHD006', 'Button Delete Item Mobile Phone'
union select 'HPHD007', 'Button Edit Item Mobile Phone'
union select 'HPHD008', 'Button Audit Item Mobile Phone'

--item mobile plan
union select 'MPHD001', 'Item Mobile Plan Head, Screen Browse'
union select 'MPHD002', 'Item Mobile Plan Head, Screen Entry Insert'
union select 'MPHD003', 'Item Mobile Plan Head, Screen Entry Edit'
union select 'MPHD004', 'Button Add New Item Mobile Plan'
union select 'MPHD005', 'Button Save Item Mobile Plan'
union select 'MPHD006', 'Button Delete Item Mobile Plan'
union select 'MPHD007', 'Button Edit Mode Item Mobile Plan'
union select 'MPHD008', 'Button Audit Item Mobile Plan'

union select 'MPDT001', 'Item Mobile Plan Detail, Screen Browse'
union select 'MPDT002', 'Button Add New Item Mobile Plan Detail'
union select 'MPDT003', 'Button Edit Item Mobile Plan Detail'
union select 'MPDT004', 'Button Delete Item Mobile Plan Detail'

union select 'MPVA001', 'Item Mobile Plan Value Added Services, Screen Browse'
union select 'MPVA002', 'Button Add New Item Mobile Plan Value Added Services'
union select 'MPVA003', 'Button Edit Item Mobile Plan Value Added Services'
union select 'MPVA004', 'Button Delete Item Mobile Plan Value Added Services'
/*
union select 'MPBC001', 'Item Mobile Plan Billing Company, Screen Browse'
union select 'MPBC002', 'Item Mobile Plan Billing Company, Screen Entry Insert'
union select 'MPBC003', 'Item Mobile Plan Billing Company, Screen Entry Edit'
union select 'MPBC004', 'Item Mobile Plan Billing Company, Screen Entry Delete'
*/
--item car park
union select 'CPHD001', 'Item Car Park Head, Screen Browse'
union select 'CPHD002', 'Item Car Park Head, Screen Entry Insert'
union select 'CPHD003', 'Item Car Park Head, Screen Entry Edit'
union select 'CPHD004', 'Button Add New Item Car Park'
union select 'CPHD005', 'Button Save Item Car Park'
union select 'CPHD006', 'Button Delete Item Car Park'
union select 'CPHD007', 'Button Edit Item Car Park'
union select 'CPHD008', 'Button Audit Item Car Park'

union select 'CPDT001', 'Item Car Park Detail, Screen Browse'
union select 'CPDT002', 'Item Car Park Card Detail, Screen Entry Insert'
union select 'CPDT003', 'Item Car Park Card Detail, Screen Entry Edit'
union select 'CPDT004', 'Item Car Park Card Detail, Screen Entry Delete'

--item corporate card
union select 'CCHD001', 'Item Corporate Card Head, Screen Browse'
union select 'CCHD002', 'Item Corporate Card Head, Screen Entry Insert'
union select 'CCHD003', 'Item Corporate Card Head, Screen Entry Edit'
union select 'CCHD004', 'Button Add New Item Corporate Card'
union select 'CCHD005', 'Button Save Item Corporate Card'
union select 'CCHD006', 'Button Delete Item Corporate Card'
union select 'CCHD007', 'Button Edit Item Corporate Card'
union select 'CCHD008', 'Button Audit Item Corporate Card'
/*
union select 'CCDT001', 'Item Corporate Card Detail, Screen Browse'
union select 'CCDT002', 'Item Corporate Card Detail, Screen Entry Insert'
union select 'CCDT003', 'Item Corporate Card Detail, Screen Entry Edit'
union select 'CCDT004', 'Item Corporate Card Detail, Screen Entry Delete'
*/
--master item mobile phone
union select 'MPBR001', 'Master Mobile Phone Brand, Screen Browse'
union select 'MPBR002', 'Master Mobile Phone Brand, Screen Entry Insert'
union select 'MPBR003', 'Master Mobile Phone Brand, Screen Entry Edit'
union select 'MPBR004', 'Button Add New Mobile Phone Brand'
union select 'MPBR005', 'Button Save Mobile Phone Brand'
union select 'MPBR006', 'Button Delete Mobile Phone Brand'
union select 'MPBR007', 'Button Edit Mobile Phone Brand'
union select 'MPBR008', 'Button Audit Mobile Phone Brand'
union select 'MPBR009', 'Button Print Mobile Phone Brand'

--master item mobile provider
union select 'MMPR001', 'Master Mobile Provider, Screen Browse'
union select 'MMPR002', 'Master Mobile Provider, Screen Entry Insert'
union select 'MMPR003', 'Master Mobile Provider, Screen Entry Edit'
union select 'MMPR004', 'Button Add New Mobile Provider'
union select 'MMPR005', 'Button Save Mobile Provider'
union select 'MMPR006', 'Button Delete Mobile Provider'
union select 'MMPR007', 'Button Edit Mobile Provider'
union select 'MMPR008', 'Button Audit Mobile Provider'
union select 'MMPR009', 'Button Print Mobile Provider'

--master item mobile plan value added
union select 'MMVA001', 'Master Mobile Plan Value Added, Screen Browse'
union select 'MMVA002', 'Master Mobile Plan Value Added, Screen Entry Insert'
union select 'MMVA003', 'Master Mobile Plan Value Added, Screen Entry Edit'
union select 'MMVA004', 'Button Add New Mobile Plan Value Added'
union select 'MMVA005', 'Button Save Mobile Plan Value Added'
union select 'MMVA006', 'Button Delete Mobile Plan Value Added'
union select 'MMVA007', 'Button Edit Mobile Plan Value Added'
union select 'MMVA008', 'Button Audit Mobile Plan Value Added'
union select 'MMVA009', 'Button Print Mobile Plan Value Added'

)x


insert into Menu_AccessControlObject(Company_Code, Menu_ID, AccessControlObject_Code, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select 'C001', '1024', 'HPHD001', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1024', 'HPHD002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1024', 'HPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1025', 'MPHD001', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1025', 'MPHD002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1025', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1026', 'CPHD001', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1026', 'CPHD002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1026', 'CPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1027', 'CCHD001', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1027', 'CCHD002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1027', 'CCHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1028', 'MPBR001', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1028', 'MPBR002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1028', 'MPBR003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1029', 'MMPR001', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1029', 'MMPR002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1029', 'MMPR003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1030', 'MMVA001', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1030', 'MMVA002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', '1030', 'MMVA003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()


insert into AccessControlObject_Link(Company_Code, Code, Link_Code, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select 'C001', 'HPHD004', 'HPHD002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', 'HPHD005', 'HPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'HPHD006', 'HPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'HPHD007', 'HPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'HPHD008', 'HPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 

union select 'C001', 'MPHD004', 'MPHD002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPHD005', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPHD006', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPHD007', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPHD008', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 

union select 'C001', 'MPDT001', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPDT002', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPDT003', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPDT004', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 

union select 'C001', 'MPVA001', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPVA002', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPVA003', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPVA004', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
/*
union select 'C001', 'MPBC001', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPBC002', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPBC003', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPBC004', 'MPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
*/
union select 'C001', 'CPHD004', 'CPHD002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CPHD005', 'CPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CPHD006', 'CPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CPHD007', 'CPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CPHD008', 'CPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 

union select 'C001', 'CPDT001', 'CPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CPDT002', 'CPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CPDT003', 'CPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CPDT004', 'CPHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 

union select 'C001', 'CCHD004', 'CCHD002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CCHD005', 'CCHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CCHD006', 'CCHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CCHD007', 'CCHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CCHD008', 'CCHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
/*
union select 'C001', 'CCDT001', 'CCHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CCDT002', 'CCHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CCDT003', 'CCHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'CCDT004', 'CCHD003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
*/
union select 'C001', 'MPBR004', 'MPBR002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPBR005', 'MPBR003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPBR006', 'MPBR003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPBR007', 'MPBR003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPBR008', 'MPBR003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MPBR009', 'MPBR003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 

union select 'C001', 'MMPR004', 'MMPR002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MMPR005', 'MMPR003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MMPR006', 'MMPR003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MMPR007', 'MMPR003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MMPR008', 'MMPR003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MMPR009', 'MMPR003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 

union select 'C001', 'MMVA004', 'MMVA002', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MMVA005', 'MMVA003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MMVA006', 'MMVA003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MMVA007', 'MMVA003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MMVA008', 'MMVA003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
union select 'C001', 'MMVA009', 'MMVA003', 'ADMIN', GETDATE(), 'ADMIN', GETDATE() 


 
insert into User_AccessControl (Company_Code ,UserGroup_ID ,UserGroup_Type,Object_ID,Access_Value,Created_By,Creation_Date ,LastUpdated_By,LastUpdated_Date )
	values('C001','ITEMPROVIDER','G','IRHD007','Y','ADMIN',getdate(),'ADMIN',getdate()) 
	
insert into User_AccessControl (Company_Code ,UserGroup_ID ,UserGroup_Type,Object_ID,Access_Value,Created_By,Creation_Date ,LastUpdated_By,LastUpdated_Date )
	values('C001','ITEMPROVIDER','G','IRHD011','Y','ADMIN',getdate(),'ADMIN',getdate()) 	
insert into User_AccessControl (Company_Code ,UserGroup_ID ,UserGroup_Type,Object_ID,Access_Value,Created_By,Creation_Date ,LastUpdated_By,LastUpdated_Date )
	values('C001','ITEMPROVIDER','G','IRHD012','Y','ADMIN',getdate(),'ADMIN',getdate()) 
insert into User_AccessControl (Company_Code ,UserGroup_ID ,UserGroup_Type,Object_ID,Access_Value,Created_By,Creation_Date ,LastUpdated_By,LastUpdated_Date )
	values('C001','ITEMPROVIDER','G','IPRH001','Y','ADMIN',getdate(),'ADMIN',getdate()) 
insert into User_AccessControl (Company_Code ,UserGroup_ID ,UserGroup_Type,Object_ID,Access_Value,Created_By,Creation_Date ,LastUpdated_By,LastUpdated_Date )
	values('C001','ALLMODULES','G','IPRH001','Y','ADMIN',getdate(),'ADMIN',getdate()) 	
insert into User_AccessControl (Company_Code ,UserGroup_ID ,UserGroup_Type,Object_ID,Access_Value,Created_By,Creation_Date ,LastUpdated_By,LastUpdated_Date )
	values('C001','ITEMPROVIDER','G','1032','Y','ADMIN',getdate(),'ADMIN',getdate()) 
insert into User_AccessControl (Company_Code ,UserGroup_ID ,UserGroup_Type,Object_ID,Access_Value,Created_By,Creation_Date ,LastUpdated_By,LastUpdated_Date )
	values('C001','ALLMODULES','G','1032','Y','ADMIN',getdate(),'ADMIN',getdate()) 	
	
 
INSERT INTO Menu_Head
	SELECT 'C001','1032','Review Item Browse','1000','7','_self','..\ReviewList.aspx','A','ADMIN',getdate(),'ADMIN',getdate()
	
 
INSERT  SYS_AccessControlObject  (code,description,description_info,status) values('IRHD011','Item Request Head, Button Item provider Review','Item Request Head, Button Item provider Review','A')
INSERT  SYS_AccessControlObject  (code,description,description_info,status) values('IRHD012','Item Request Head, Button Item provider Reject','Item Request Head, Button Item provider Reject','A')
INSERT  SYS_AccessControlObject  (code,description,description_info,status) values('IPRH001','Item Provider Review, Screen Browse','Item Provider Review, Screen Browse','A')

UPDATE SYS_RequestItemHeadStatus SET Description = 'Pending Approval' WHERE Code='P'

INSERT INTO SYS_RequestItemHeadStatus SELECT 'C001','D','Draft','','6','A'

INSERT INTO SYS_ApprovalStatus SELECT 'C001','V','Review','Review','6','A'

insert into SYS_ItemProviderReviewStatus values ('C001','P','Pending','Pending','1','A')
insert into SYS_ItemProviderReviewStatus values ('C001','V','Reviewed','Reviewed','2','A')
insert into SYS_ItemProviderReviewStatus values ('C001','R','Rejected','Rejected','3','A')  
 
update SYS_HandoverItemDetailStatus set  Code ='I' where Code ='A'

insert into ItemProviderReview_Detail (Company_Code, ItemProvider_Code, ReviewItemRequired, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
VALUES ('C001','CORSEC','Y', 'ADMIN', getdate(), 'ADMIN', getdate())
insert into ItemProviderReview_Detail (Company_Code, ItemProvider_Code, ReviewItemRequired, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
VALUES ('C001','HRADM','Y', 'ADMIN', getdate(), 'ADMIN', getdate())
insert into ItemProviderReview_Detail (Company_Code, ItemProvider_Code, ReviewItemRequired, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
VALUES ('C001','ITHD','Y', 'ADMIN', getdate(), 'ADMIN', getdate())

insert into AccessControlObject_Link
select 'C001','ECHE002','ECHE001','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','EMHD015','EMHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','EMHD016','EMHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','EMHD017','EMHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','EMHD018','EMHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','EMHD019','EMHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ICHD004','ICHD002','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ICHD005','ICHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ICHD006','ICHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ICHD007','ICHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ICHD008','ICHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ICHD009','ICHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','IHHD004','IHHD002','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','IHHD005','IHHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','IHHD006','IHHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','IHHD007','IHHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','IHHD008','IHHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','IHHD009','IHHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','IRHD004','IRHD002','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','IRHD005','IRHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','IRHD006','IRHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','IRHD007','IRHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','IRHD008','IRHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','IRHD009','IRHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','IRHD010','IRHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITHD004','ITHD002','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITHD005','ITHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITHD006','ITHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITHD007','ITHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITHD008','ITHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITHD009','ITHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','MECH004','MECH002','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','MECH005','MECH003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','MECH006','MECH003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','MECH007','MECH003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','MECH008','MECH003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','MECH009','MECH003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','RDEL004','RDEL001','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','RDEL007','RDEL001','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','RDEL008','RDEL001','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','DELS008','DELS001','ADMIN',GETDATE(),'ADMIN',GETDATE()

insert into ItemApprovalMgt_Detail
select 'C001','APP001','ICOF-003','ADMIN',GETDATE()

insert into Master_ExitClearanceChecklist
select 'C001','HRA001','Employee Handbook','','HRADMPR','Y',1,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','HRA002','Medical Card','','HRADMPR','Y',2,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','HRA003','Employement Pass/ S Pass/ Work Permit. Fin No :','','HRADMPR','N',3,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','HRA004','PR Declaration Form','','HRADMPR','N',4,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','HRA005','Any outstanding claims (e.g. Petty claim, Insurance claim or reservist make up claim). If yes, provide details :','','HRADMPR','N',5,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','HRA006','No. of No Pay Leave              day & No. of Absent              day.','','HRADMPR','N',6,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','HRA007','Others : (e.g change in mailing address for mailing of statement and IR8A, change or closure of Bank A/C)','','HRADMPR','N',7,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','HRA008','Others (where applicable) :','','HRADMPR','N',8,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITH001','Disable Employee Email Address','','ITHD','Y',1,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITH002','Disable Employee AD Account','','ITHD','Y',2,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITH003','Disable Employee Door Access','','ITHD','Y',3,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SUP001','I have discussed with my supervisor about disposal of temporary items that are no longer needed and have duly disposed those items','','IMMSUP','N',1,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SUP002','I have organized my records so that they can be easily located','','IMMSUP','N',2,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SUP003','I have transferred all records including all passwords to my supervisor or a person chosen by my supervisor','','IMMSUP','N',3,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SUP004','I have duly submitted all leaves in ePortal and have ensured my supervisor has approved my leaves in the system. (Note: any delay in leave not approved or claim not submitted and not approved will cause a delay in your final payout payment)','','IMMSUP','N',4,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()

insert into Master_UserGroup
select 'C001','ADMINGROUP','ADMIN GROUP','',9,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRCS','Item Provider (Corp Secretary)','',12,'I','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','Item Provider (HR)','',10,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRIT','Item Provider (IT)','',11,'I','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','Item Provider','',7,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','IT GROUP','',8,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()

insert into Menu_AccessControlObject
select 'C001','1014','RDEL001','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1017','IRHD001','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1017','IRHD002','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1017','IRHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1018','ICHD001','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1018','ITHD001','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1018','ITHD002','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1018','ITHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1019','ICHD001','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1019','ICHD002','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1019','ICHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1019','ITHD001','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1020','IHHD001','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1020','IHHD002','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1020','IHHD003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1021','MECH001','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1021','MECH002','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1021','MECH003','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1022','ECHB001','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1022','ECHE001','ADMIN',GETDATE(),'ADMIN',GETDATE()

update Menu_Head set Description='Item Approval / Access-right Activation' where Menu_ID='1009'
update Menu_Head set Description='Approver Delegation' where Menu_ID='1010'
update Menu_Head set Description='Outstanding System Request' where Menu_ID='1015'

insert into Menu_Head
select 'C001','1017','Item Request Browse','1000',2,'_self','..\RequestItemBrowse.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1018','Item Category','1000',12,'_self','..\MasterItemCategoryBrowse.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1019','Item','1000',13,'_self','..\MasterItemBrowse.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1020','Handover Item Browse','1000',2,'_self','..\HandoverItemBrowse.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1021','Master Exit Clearance','1000',2,'_self','..\MasterExitClearanceBrowse.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1022','Exit Clearance Browse','1000',14,'_self','..\ExitClearanceBrowse.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1023','User Item Provider','1000',15,'_self','..\MasterUserItemProviderBrowse.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','1031','Issued Item Report','1000',24,'_self','../IssuedItemReport.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

insert into SYS_AccessControlObject
select 'DELS008','Button Audit Delegation','Delegation Setup, Button Audit Delegation',NULL,'A'
union select 'ECHB001','Exit Clearance Screen Browse','Exit Clearance Screen Browse',NULL,'A'
union select 'ECHE001','Exit Clearance Screen Entry','Exit Clearance Screen Entry',NULL,'A'
union select 'ECHE002','Button Print Exit Clearance','Exit Clearance, Button Print',NULL,'A'
union select 'EMHD015','Button New Item Request','Employee Head, Button New Item Request',NULL,'A'
union select 'EMHD016','Employee Head, Access for ADMIN Group','Employee Head, Access for ADMIN Group',NULL,'A'
union select 'EMHD017','Employee Head, Access for IT Group','Employee Head, Access for IT Group',NULL,'A'
union select 'EMHD018','Button Print System List','Employee Head, Button Print System List',NULL,'A'
union select 'EMHD019','Button Print Item List','Employee Head, Button Print Item List',NULL,'A'
union select 'EMHD020','Button Transfer Department','Employee Head, Button Transfer Department',NULL,'A'
union select 'EMHD021','Button Lock Mode Transfer Department','Employee Head, Button Lock Mode Transfer Department',NULL,'A'
union select 'EMHD022','Button Save Transfer Department','Employee Head, Button Save Transfer Department',NULL,'A'
union select 'EMHD023','Button Delete Transfer Department','Employee Head, Button Delete Transfer Department',NULL,'A'

union select 'ICHD001','Master Item Category, Screen Browse','Master Item Category, Screen Browse',NULL,'A'
union select 'ICHD002','Master Item Category, Screen Insert','Master Item Category, Screen Insert',NULL,'A'
union select 'ICHD003','Master Item Category, Screen Edit','Master Item Category, Screen Edit',NULL,'A'
union select 'ICHD004','Button Add New Master Item Category','Button Add New Master Item Category',NULL,'A'
union select 'ICHD005','Button Save Master Item Category','Button Save Master Item Category',NULL,'A'
union select 'ICHD006','Button Delete Master Item Category','Button Delete Master Item Category',NULL,'A'
union select 'ICHD007','Button Edit Master Item Category','Button Edit Master Item Category',NULL,'A'
union select 'ICHD008','Button Audit Master Item Category','Button Audit Master Item Category',NULL,'A'
union select 'ICHD009','Button Print Master Item Category','Button Print Master Item Category',NULL,'A'

union select 'IHHD001','Item Handover Head, Screen Browse','Item Handover Head, Screen Browse',NULL,'A'
union select 'IHHD002','Item Handover Head, Screen Entry Insert','Item Handover Head, Screen Entry Insert',NULL,'A'
union select 'IHHD003','Item Handover Head, Screen Entry Edit','Item Handover Head, Screen Entry Edit',NULL,'A'
union select 'IHHD004','Item Handover Head, Button Add New Item Handover','Button Add New Item Handover',NULL,'A'
union select 'IHHD005','Item Handover Head, Button Save Item Handover','Button Save Item Handover',NULL,'A'
union select 'IHHD006','Item Handover Head, Button Delete Item Handover','Button Delete Item Handover',NULL,'A'
union select 'IHHD007','Item Handover Head, Button Lock Mode Item Handover','Button Lock Mode Item Handover',NULL,'A'
union select 'IHHD008','Item Handover Head, Button Audit Item Handover','Button Audit Item Handover',NULL,'A'
union select 'IHHD009','Item Handover Head, Button Print Item Handover','Button Print Item Handover',NULL,'A'
union select 'IIRP001','Issued Item Report, Issued Item Report Screen','Issued Item Report, Issued Item Report Screen',NULL,'A'

union select 'IRHD001','Item Request Head, Screen Browse','Item Request Head, Screen Browse',NULL,'A'
union select 'IRHD002','Item Request Head, Screen Entry Insert','Item Request Head, Screen Entry Insert',NULL,'A'
union select 'IRHD003','Item Request Head, Screen Entry Edit','Item Request Head, Screen Entry Edit',NULL,'A'
union select 'IRHD004','Item Request Head, Button Add New Item Request','Button Add New Item Request',NULL,'A'
union select 'IRHD005','Item Request Head, Button Save Item Request','Button Save Item Request',NULL,'A'
union select 'IRHD006','Item Request Head, Button Delete Item Request','Button Delete Item Request',NULL,'A'
union select 'IRHD007','Item Request Head, Button Lock Mode Item Request','Button Lock Mode Item Request',NULL,'A'
union select 'IRHD008','Item Request Head, Button Audit Item Request','Button Audit Item Request',NULL,'A'
union select 'IRHD009','Item Request Head, Button Print Item Request','Button Print Item Request',NULL,'A'
union select 'IRHD010','Item Request Head, Button Summary System Request','Button Summary System Request',NULL,'A'

union select 'ITHD001','Item Head, Screen Browse','Item Head, Screen Browse',NULL,'A'
union select 'ITHD002','Item Head, Screen Entry Insert','Item Head, Screen Entry Insert',NULL,'A'
union select 'ITHD003','Item Head, Screen Entry Edit','Item Head, Screen Entry Edit',NULL,'A'
union select 'ITHD004','Button Add New Item Head','Button Add New Item Head',NULL,'A'
union select 'ITHD005','Button Save Item Head','Button Save Item Head',NULL,'A'
union select 'ITHD006','Button Delete Item Head','Button Delete Item Head',NULL,'A'
union select 'ITHD007','Button Edit Item Head','Button Edit Item Head',NULL,'A'
union select 'ITHD008','Button Audit Item Head','Button Audit Item Head',NULL,'A'
union select 'ITHD009','Button Print Item Head','Button Print Item Head',NULL,'A'

union select 'MECH001','Master Exit Clearance Head, Screen Browse','Master Exit Clearance Head, Screen Browse',NULL,'A'
union select 'MECH002','Master Exit Clearance Head, Screen Entry Insert','Master Exit Clearance Head, Screen Entry Insert',NULL,'A'
union select 'MECH003','Master Exit Clearance Head, Screen Entry Edit','Master Exit Clearance Head, Screen Entry Edit',NULL,'A'
union select 'MECH004','Button Add New Master Exit Clearance','Master Exit Clearance Head, Button Add New',NULL,'A'
union select 'MECH005','Button Save Master Exit Clearance','Master Exit Clearance Head, Button Save Master Exit Clearance',NULL,'A'
union select 'MECH006','Button Delete Master Exit Clearance','Master Exit Clearance Head, Button Delete Master Exit Clearance',NULL,'A'
union select 'MECH007','Button Lock Mode Master Exit Clearance','Master Exit Clearance Head, Button Lock Mode Master Exit Clearance',NULL,'A'
union select 'MECH008','Button Audit Master Exit Clearance','Master Exit Clearance Head, Button Audit Master Exit Clearance',NULL,'A'
union select 'MECH009','Button Print Master Exit Clearance','Master Exit Clearance Head, Button Print Master Exit Clearance',NULL,'A'

union select 'UTMP001','User Item Provider, Screen Browse','User Item Provider, Screen Browse',NULL,'A'
union select 'UTMP002','User Item Provider, Screen Entry Insert','User Item Provider, Screen  Entry Insert',NULL,'A'
union select 'UTMP003','User Item Provider, Button Add New User Item Provider','User Item Provider, Button Add New User Item Provider',NULL,'A'
union select 'UTMP004','User Item Provider, Button Save User Item Provider','User Item Provider, Button Save User Item Provider',NULL,'A'
union select 'UTMP005','Button Edit User Item Provider','User Item Provier, Button Lock Mode',NULL,'A'
union select 'UTMP006','Button Audit User Item Provider','User Item Provier, Button Audit',NULL,'A'

update SYS_AccessControlObject set Description='Button Edit Delegation',Description_Info='Requester Delegation Setup, Button Edit Delegation'
where Code='RDEL007'
--
insert into SYS_AutoNumberExitClearanceHead
select 'C001','EXIT-',1,'','000000'

insert into SYS_AutoNumberHandoverItemHead
select 'C001','HO-',1,'','000000'

insert into SYS_AutoNumberRefExitClearanceHead
select 'C001','2013-01-01','EXIT-2013-',1,'','000'
union select 'C001','2014-01-01','EXIT-2014-',1,'','000'
union select 'C001','2015-01-01','EXIT-2015-',1,'','000'
union select 'C001','2016-01-01','EXIT-2016-',1,'','000'
union select 'C001','2017-01-01','EXIT-2017-',1,'','000'
union select 'C001','2018-01-01','EXIT-2018-',1,'','000'
union select 'C001','2019-01-01','EXIT-2019-',1,'','000'
union select 'C001','2020-01-01','EXIT-2020-',1,'','000'
union select 'C001','2021-01-01','EXIT-2021-',1,'','000'
union select 'C001','2022-01-01','EXIT-2022-',1,'','000'
union select 'C001','2023-01-01','EXIT-2023-',1,'','000'
union select 'C001','2024-01-01','EXIT-2024-',1,'','000'
union select 'C001','2025-01-01','EXIT-2025-',1,'','000'

insert into SYS_AutoNumberRefHandoverItemHead
select 'C001','2013-01-01','CORSEC','HO-CORSEC-2013-',1,'','000'
union select 'C001','2014-01-01','CORSEC','HO-CORSEC-2014-',1,'','000'
union select 'C001','2015-01-01','CORSEC','HO-CORSEC-2015-',1,'','000'
union select 'C001','2016-01-01','CORSEC','HO-CORSEC-2016-',1,'','000'
union select 'C001','2017-01-01','CORSEC','HO-CORSEC-2017-',1,'','000'
union select 'C001','2018-01-01','CORSEC','HO-CORSEC-2018-',1,'','000'
union select 'C001','2019-01-01','CORSEC','HO-CORSEC-2019-',1,'','000'
union select 'C001','2020-01-01','CORSEC','HO-CORSEC-2020-',1,'','000'
union select 'C001','2021-01-01','CORSEC','HO-CORSEC-2021-',1,'','000'
union select 'C001','2022-01-01','CORSEC','HO-CORSEC-2022-',1,'','000'
union select 'C001','2023-01-01','CORSEC','HO-CORSEC-2023-',1,'','000'
union select 'C001','2024-01-01','CORSEC','HO-CORSEC-2024-',1,'','000'
union select 'C001','2025-01-01','CORSEC','HO-CORSEC-2025-',1,'','000'
union select 'C001','2013-01-01','HRADM','HO-HRADM-2013-',1,'','000'
union select 'C001','2014-01-01','HRADM','HO-HRADM-2014-',1,'','000'
union select 'C001','2015-01-01','HRADM','HO-HRADM-2015-',1,'','000'
union select 'C001','2016-01-01','HRADM','HO-HRADM-2016-',1,'','000'
union select 'C001','2017-01-01','HRADM','HO-HRADM-2017-',1,'','000'
union select 'C001','2018-01-01','HRADM','HO-HRADM-2018-',1,'','000'
union select 'C001','2019-01-01','HRADM','HO-HRADM-2019-',1,'','000'
union select 'C001','2020-01-01','HRADM','HO-HRADM-2020-',1,'','000'
union select 'C001','2021-01-01','HRADM','HO-HRADM-2021-',1,'','000'
union select 'C001','2022-01-01','HRADM','HO-HRADM-2022-',1,'','000'
union select 'C001','2023-01-01','HRADM','HO-HRADM-2023-',1,'','000'
union select 'C001','2024-01-01','HRADM','HO-HRADM-2024-',1,'','000'
union select 'C001','2025-01-01','HRADM','HO-HRADM-2025-',1,'','000'
union select 'C001','2013-01-01','ITHD','HO-ITHD-2013-',1,'','000'
union select 'C001','2014-01-01','ITHD','HO-ITHD-2014-',1,'','000'
union select 'C001','2015-01-01','ITHD','HO-ITHD-2015-',1,'','000'
union select 'C001','2016-01-01','ITHD','HO-ITHD-2016-',1,'','000'
union select 'C001','2017-01-01','ITHD','HO-ITHD-2017-',1,'','000'
union select 'C001','2018-01-01','ITHD','HO-ITHD-2018-',1,'','000'
union select 'C001','2019-01-01','ITHD','HO-ITHD-2019-',1,'','000'
union select 'C001','2020-01-01','ITHD','HO-ITHD-2020-',1,'','000'
union select 'C001','2021-01-01','ITHD','HO-ITHD-2021-',1,'','000'
union select 'C001','2022-01-01','ITHD','HO-ITHD-2022-',1,'','000'
union select 'C001','2023-01-01','ITHD','HO-ITHD-2023-',1,'','000'
union select 'C001','2024-01-01','ITHD','HO-ITHD-2024-',1,'','000'
union select 'C001','2025-01-01','ITHD','HO-ITHD-2025-',1,'','000'

insert into SYS_AutoNumberRefRequestItemHead
select 'C001','2013-01-01','MYREQ-2013-',1,'','000'
union select 'C001','2014-01-01','MYREQ-2014-',1,'','000'
union select 'C001','2015-01-01','MYREQ-2015-',1,'','000'
union select 'C001','2016-01-01','MYREQ-2016-',1,'','000'
union select 'C001','2017-01-01','MYREQ-2017-',1,'','000'
union select 'C001','2018-01-01','MYREQ-2018-',1,'','000'
union select 'C001','2019-01-01','MYREQ-2019-',1,'','000'
union select 'C001','2020-01-01','MYREQ-2020-',1,'','000'
union select 'C001','2021-01-01','MYREQ-2021-',1,'','000'
union select 'C001','2022-01-01','MYREQ-2022-',1,'','000'
union select 'C001','2023-01-01','MYREQ-2023-',1,'','000'
union select 'C001','2024-01-01','MYREQ-2024-',1,'','000'
union select 'C001','2025-01-01','MYREQ-2025-',1,'','000'

insert into SYS_AutoNumberRequestItemHead
select 'C001','REQ-',1,'','000000'

insert into SYS_ControlType
select 'C001','CHK','Checkbox','',1,'A'
union select 'C001','DDL','Dropdown list','',2,'A'

insert into SYS_EmployeeHeadStatus
select 'C001','P','Pending','Pending',3,'A'

--
insert into SYS_ExitClearanceHandler
select 'C001','CORSEC','Corporate Secretary','','CORSEC',3,'A'
union select 'C001','HRADMPR','HR/Admin & Payroll','','HRADM',999,'A'
union select 'C001','IMMSUP','Immediate Supervisor','','',1,'A'
union select 'C001','ITHD','IT Helpdesk','','ITHD',2,'A'

insert into SYS_ExitClearanceHeadStatus
select 'C001','A','Active','',1,'A'
union select 'C001','C','Completed','',2,'A'
union select 'C001','I','Inactive','',3,'A'

insert into SYS_HandoverItemDetailStatus
select 'C001','D','Damaged','',4,'A'
union select 'C001','I','Issued','',1,'A'
union select 'C001','L','Lost','',3,'A'
union select 'C001','R','Returned','',2,'A'

insert into SYS_HandoverItemHeadStatus
select 'C001','A','Active','',1,'A'
union select 'C001','C','Closed','',2,'A'
union select 'C001','I','Inactive','',3,'A'

insert into SYS_ItemApprovalMgt
select 'C001','APP001','Top Mgt Group','',1,'A'

insert into SYS_ItemCategoryCustomDropDown
select 'C001','CSBNKTOK','BANK','Bank','Code','Master_CustomCorpSecBank',1,'A'
union select 'C001','CSBNKTOK','COMPANY','Company','Code','Master_CustomCorpSecCompany',2,'A'
union select 'C001','CSBNKTOK','RIGHTS','Access','Code','Master_CustomCorpSecTokenRight',3,'A'
union select 'C001','KEY','LOC','Location','Code','Master_CustomKeyLocation',1,'A'
union select 'C001','KEY','NAME','Name','Code','Master_CustomKeyName',3,'A'
union select 'C001','KEY','TYPE','Type','Code','Master_CustomKeyType',2,'A'

insert into SYS_ItemColumn
select 'C001','L','Left','',1,'A'
union select 'C001','R','Right','',2,'A'

insert into SYS_ItemForm
select 'C001','N','Non-Physical','',2,'A'
union select 'C001','P','Physical','',1,'A'

insert into SYS_ItemHeadStatus
select 'C001','A','Active','',1,'A'
union select 'C001','I','Inactive','don''t show',2,'A'
union select 'C001','O','Obsolete','can revoke',3,'A'

insert into SYS_ItemProvider
select 'C001','CORSEC','Corporate Secretary','',3,'A'
union select 'C001','HRADM','HR/Admin','',2,'A'
union select 'C001','ITHD','IT Helpdesk','',1,'A'

insert into SYS_RequestItemAction
select 'C001','Q','Request','',1,'A'
union select 'C001','V','Revoke','',2,'A'

insert into SYS_RequestItemDetailStatus
select 'C001','A','Active','',1,'A'
union select 'C001','F','Fulfilled','',2,'A'
union select 'C001','T','Partial','',3,'A'

insert into SYS_RequestItemHeadStatus
select 'C001','A','Active','',1,'A'
union select 'C001','F','Fulfilled','',2,'A'
union select 'C001','I','Inactive','',3,'A'
union select 'C001','P','Pending Approval','',4,'A'
union select 'C001','R','Rejected','',5,'A'

insert into User_AccessControl
select 'C001','ADMINGROUP','G','1000','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ADMINGROUP','G','1013','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ADMINGROUP','G','EEMA001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ADMINGROUP','G','EMHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ADMINGROUP','G','EMHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ADMINGROUP','G','EMHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ADMINGROUP','G','EMHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ADMINGROUP','G','EMHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ADMINGROUP','G','EMHD016','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ADMINGROUP','G','EMHD021','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ADMINGROUP','G','EMHD022','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1010','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1017','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1018','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1019','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1020','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1021','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1022','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1023','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1024','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1025','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1026','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1027','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1028','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1029','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1030','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','1031','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CCDT001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CCDT002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CCDT003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CCDT004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CCHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CCHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CCHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CCHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CCHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CCHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CCHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CCHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CPDT001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CPDT002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CPDT003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CPDT004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CPHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CPHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CPHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CPHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CPHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CPHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CPHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','CPHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','DELS001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','DELS004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','DELS007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','DELS008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ECHB001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ECHE001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ECHE002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','EMHD015','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','EMHD018','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','EMHD019','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','EMHD020','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','EMHD021','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','EMHD022','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','EMHD023','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','HPHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','HPHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','HPHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','HPHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','HPHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','HPHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','HPHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','HPHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ICHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ICHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ICHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ICHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ICHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ICHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ICHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ICHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ICHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IHHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IHHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IHHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IHHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IHHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IHHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IHHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IHHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IHHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IIRP001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IRHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IRHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IRHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IRHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IRHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IRHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IRHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IRHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IRHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','IRHD010','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ITHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ITHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ITHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ITHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ITHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ITHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ITHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ITHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','ITHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MECH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MECH002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MECH003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MECH004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MECH005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MECH006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MECH007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MECH008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MECH009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMPR001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMPR002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMPR003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMPR004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMPR005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMPR006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMPR007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMPR008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMPR009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMVA001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMVA002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMVA003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMVA004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMVA005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMVA006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMVA007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMVA008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MMVA009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPBC001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPBC002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPBC003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPBC004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPBR001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPBR002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPBR003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPBR004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPBR005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPBR006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPBR007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPBR008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPBR009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPDT001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPDT002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPDT003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPDT004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPVA001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPVA002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPVA003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','MPVA004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','UTMP001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','UTMP002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','UTMP003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','UTMP004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','UTMP005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ALLMODULES','G','UTMP006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','1010','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','DELS001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','DELS004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','DELS007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','DELS008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','IRHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','IRHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','IRHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','IRHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','IRHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','IRHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','IRHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','IRHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','APPROVER','G','IRHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','HRGROUP','G','EMHD020','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','HRGROUP','G','EMHD021','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','HRGROUP','G','EMHD022','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','HRGROUP','G','EMHD023','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','1027','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CCDT001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CCDT002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CCDT003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CCDT004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CCHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CCHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CCHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CCHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CCHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CCHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CCHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CCHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','1024','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','1025','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','1026','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','1028','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','1029','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','1030','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CPDT001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CPDT002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CPDT003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CPDT004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CPHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CPHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CPHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CPHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CPHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CPHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CPHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','CPHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','HPHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','HPHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','HPHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','HPHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','HPHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','HPHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','HPHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','HPHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMPR001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMPR002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMPR003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMPR004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMPR005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMPR006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMPR007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMPR008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMPR009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMVA001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMVA002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMVA003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMVA004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMVA005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMVA006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMVA007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMVA008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MMVA009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPBR001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPBR002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPBR003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPBR004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPBR005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPBR006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPBR007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPBR008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPBR009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPDT001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPDT002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPDT003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPDT004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPVA001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPVA002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPVA003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVDRHR','G','MPVA004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','1017','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','1018','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','1019','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','1020','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','1021','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','1022','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','1031','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ECHB001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ECHE001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ECHE002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ICHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ICHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ICHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ICHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ICHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ICHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ICHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ICHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ICHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IHHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IHHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IHHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IHHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IHHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IHHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IHHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IHHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IHHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IIRP001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IRHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IRHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IRHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','IRHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ITHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ITHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ITHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ITHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ITHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ITHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ITHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ITHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','ITHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','MECH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','MECH002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','MECH003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','MECH004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','MECH005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','MECH006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','MECH007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','MECH008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITEMPROVIDER','G','MECH009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','1000','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','1013','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','EEMA001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','EEMA002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','EEMA003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','EEMA004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','EEMA005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','EEMA006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','EMHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','EMHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','EMHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','EMHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','EMHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','EMHD017','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','SAMH001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITGROUP','G','SAMH010','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','LIMITEDADMIN','G','1017','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','LIMITEDADMIN','G','EMDB001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','LIMITEDADMIN','G','EMHD018','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','LIMITEDADMIN','G','EMHD019','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','LIMITEDADMIN','G','EMUR001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','LIMITEDADMIN','G','IRHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','LIMITEDADMIN','G','IRHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','LIMITEDADMIN','G','IRHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','1017','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','1022','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','ECHB001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','ECHE001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','EMHD015','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','EMHD018','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','EMHD019','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','IRHD001','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','IRHD002','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','IRHD003','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','IRHD004','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','IRHD005','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','IRHD006','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','IRHD007','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','IRHD008','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','IRHD009','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','REQUESTER','G','IRHD010','Y',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()

insert into User_ItemProvider
select 'C001','ADMIN','HRADM','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ADMIN','CORSEC','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ADMIN','ITHD','ADMIN',GETDATE(),'ADMIN',GETDATE()

--assign all HOD with approver role
insert into User_Group
select distinct 'C001',HOD_ID,'APPROVER',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
from Employee_Head
where ISNULL(HOD_ID,'')<>''
	and ISNULL(HOD_ID,'') not in (select User_ID from User_Group where Group_Code='APPROVER')
	and status = 'A'

--assign all HOD with requester
insert into User_Group
select distinct 'C001',HOD_ID,'REQUESTER',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
from Employee_Head
where ISNULL(HOD_ID,'')<>''
	and ISNULL(HOD_ID,'') not in (select User_ID from User_Group where Group_Code='REQUESTER')
	and status = 'A'

--assign all supervisor with requester
insert into User_Group
select distinct 'C001',REPORTING_TO,'REQUESTER',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
from Employee_Head
where ISNULL(REPORTING_TO,'')<>''
	and ISNULL(REPORTING_TO,'') not in (select User_ID from User_Group where Group_Code='REQUESTER')
	and status = 'A'

--assign item provider HR
insert into User_Group
select distinct 'C001',Emp_ID,'ITEMPROVIDER',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
from employee_head 
where dept_code in ('HR','ADMIN')
	and emp_id in (select USER_ID from user_head where status='A')
union select 'C001',Emp_ID,'ITEMPROVDRHR',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
from User_Head
where User_ID in ('ICOF-040','ICOF-208','ICOF-254')
	and Status='A'

insert into User_Group
select 'C001',User_ID,'ADMINGROUP',NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
from User_Head 
where User_ID in ('ICOF-040','ICOF-208','ICOF-254')
	and Status='A'

insert into User_ItemProvider
select 'C001',Emp_ID,'HRADM','ADMIN',GETDATE(),'ADMIN',GETDATE()
from employee_head 
where dept_code in ('HR','ADMIN')
	and emp_id in (select USER_ID from user_head where status='A')

delete user_group
where user_id in ('ICOF-003', 'ICOF-256', 'ICOF-265')
and group_code = 'HRGROUP'

--assign item provider IT
insert into User_Group
select distinct 'C001',a.User_ID,b.Code,NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
from User_Head a, Master_UserGroup b
where  a.User_ID in ('ICOF-033','ICOF-227','VI-02','VI-03','HELPDESK01','HELPDESK02')
	and a.status='A'
	and b.Code in ('ITEMPROVIDER','ITGROUP')

insert into User_ItemProvider
select 'C001',User_ID,'ITHD','ADMIN',GETDATE(),'ADMIN',GETDATE()
from User_Head 
where User_ID in ('ICOF-033','ICOF-227','VI-02','VI-03','HELPDESK01','HELPDESK02')
	and Status='A'

--assign item provider corp secretary
insert into User_Group
select distinct 'C001',Emp_ID,Code,NULL,NULL,'ADMIN',GETDATE(),'ADMIN',GETDATE()
from employee_head, Master_UserGroup
where  emp_id in ('ICOF-063','ICOF-248','ICOF-314')
	and emp_id in (select USER_ID from user_head where status='A')
	and Code in ('ITEMPROVIDER')

insert into User_ItemProvider
select 'C001',Emp_ID,'CORSEC','ADMIN',GETDATE(),'ADMIN',GETDATE()
from employee_head 
where emp_id in ('ICOF-063','ICOF-248','ICOF-314')
	and emp_id in (select USER_ID from user_head where status='A')

--add missing user for supervisor and HOD
insert into User_Head
select company_code, emp_id as user_id, emp_name as user_name, 'e10adc3949ba59abbe56e057f20f883e' as password, 
	(select top 1 email from Employee_Email where Emp_ID = a.Emp_ID) as email,
	'A' as status, NULL as active_from, NULL as active_to, 'ADMIN' as created_by, GETDATE() as creation_date,
	'ADMIN' as lastupdated_by, GETDATE() as lastupdated_date, emp_id
from Employee_Head a 
where Emp_ID in (
	select distinct Reporting_To
	from Employee_Head 
	where Status='A'
		and isnull(Reporting_To,'')<>''
		and isnull(Reporting_To,'') not in (select USER_ID from User_Head where Status='A')
	union select distinct HOD_ID
	from Employee_Head 
	where Status='A'
		and isnull(HOD_ID,'')<>''
		and isnull(HOD_ID,'') not in (select USER_ID from User_Head where Status='A')
	)

select * from User_Head 
where Password = 'e10adc3949ba59abbe56e057f20f883e' 
	and status = 'A'
	and convert(varchar(10), Creation_Date, 120) = convert(varchar(10), GETDATE(), 120)

--delegate top management account to ICOF-003
declare @Counter as int
select @Counter = max(Unikey) from Requester_Delegation
select @Counter = ISNULL(@Counter, 0)

insert into Requester_Delegation
select @Counter + 1, 'C001', 'BOD-01', 'ICOF-003', '1-JAN-2014', '31-DEC-2099', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select @Counter + 2, 'C001', 'BOD-02', 'ICOF-003', '1-JAN-2014', '31-DEC-2099', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select @Counter + 3, 'C001', 'BOD-03', 'ICOF-003', '1-JAN-2014', '31-DEC-2099', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()

select @Counter = max(Unikey) from Approval_Delegation
select @Counter = ISNULL(@Counter, 0)

insert into Approval_Delegation
select @Counter + 1, 'C001', 'BOD-01', 'ICOF-003', '1-JAN-2014', '31-DEC-2099', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select @Counter + 2, 'C001', 'BOD-02', 'ICOF-003', '1-JAN-2014', '31-DEC-2099', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select @Counter + 3, 'C001', 'BOD-03', 'ICOF-003', '1-JAN-2014', '31-DEC-2099', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()


--new user group
delete Master_UserGroup where Code = 'TOPMGMT'
delete User_Group where Group_Code = 'TOPMGMT'
delete User_AccessControl where UserGroup_ID = 'TOPMGMT' OR Object_ID = 'EMHD024'
delete SYS_AccessControlObject where Code = 'EMHD024'
delete AccessControlObject_Link where Code = 'EMHD024'

insert into Master_UserGroup
select 'C001','TOPMGMT','Top Management', '', 999, 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()

insert into User_Group
select 'C001', 'ICOF-003', 'TOPMGMT', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()

insert into User_AccessControl
select 'C001', 'TOPMGMT', 'G', '1000', 'Y', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', 'TOPMGMT', 'G', '1013', 'Y', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', 'TOPMGMT', 'G', 'EEMA001', 'Y', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', 'TOPMGMT', 'G', 'EMHD001', 'Y', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', 'TOPMGMT', 'G', 'EMHD003', 'Y', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', 'TOPMGMT', 'G', 'EMHD009', 'Y', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', 'TOPMGMT', 'G', 'EMHD008', 'Y', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', 'TOPMGMT', 'G', 'EMHD024', 'Y', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', 'HRGROUP', 'G', 'EMHD024', 'Y', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', 'ADMINGROUP', 'G', 'EMHD024', 'Y', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', 'ITGROUP', 'G', 'EMHD024', 'Y', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', 'LIMITEDADMIN', 'G', 'EMHD024', 'Y', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
union select 'C001', 'ALLMODULES', 'G', 'EMHD024', 'Y', NULL, NULL, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()

insert into SYS_AccessControlObject
select 'EMHD024', 'Employee Head, Screen Browse Filter', 'Employee Head, Screen Browse Filter', NULL, 'A'

insert into AccessControlObject_Link
select 'C001', 'EMHD024', 'EMHD001', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
