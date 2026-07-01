--cleanup existing data, comment this section to import additional data
truncate table Master_CustomKeyLocation
truncate table Master_CustomKeyName
truncate table Master_CustomKeyType

truncate table Item_MobilePhone_Head
truncate table Item_MobilePlan_Head
truncate table Item_Carpark_Head
truncate table Item_CorporateCard_Head

truncate table Master_ItemMobilePhone
truncate table Master_ItemMobileProvider

delete Item_CustomDropDown where Custom_Code in ('NAME','LOC','TYPE')

delete Temp_Handover where Item_Provider = 'HR/Admin'

delete Item_Head where ItemCategory_Code='KEY'


--variables
DECLARE	@No varchar(4), 
	@Key_Name nvarchar(50),
	@Key_Type nvarchar(50),
	@Key_Location nvarchar(50),
	@Emp_ID varchar(12),
	@Handover_Date datetime,
	@Counter int,
	@Description nvarchar(50),
	@Code varchar(12)

declare @Company_Code as varchar(6)

select @Company_Code = 'C001'

--master keys dropdown
begin
insert into Master_CustomKeyType (Company_Code, Code, Description, Description_Local, Sequence, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select distinct @Company_Code, Key_Type, Key_Type, Key_Type, 999, 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
from Temp_Key
where Key_Type NOT IN (select Code from Master_CustomKeyType)

insert into Master_CustomKeyLocation (Company_Code, Code, Description, Description_Local, Sequence, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select distinct @Company_Code, Key_Location, Key_Location, Key_Location, 999, 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
from Temp_Key
where Key_Location NOT IN (select Code from Master_CustomKeyLocation)

insert into Master_CustomKeyName (Company_Code, Code, Description, Description_Local, Sequence, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select distinct @Company_Code, Key_Name, Key_Name, Key_Name, 999, 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
from Temp_Key
where Key_Name NOT IN (select Code from Master_CustomKeyName)
end

--auto number for key code
begin
select @Counter = CAST(SUBSTRING(MAX(Code),4,4) AS INT) from Item_Head where ItemCategory_Code = 'KEY' AND Code LIKE 'KEY____'
select @Counter = ISNULL(@Counter, 0)
end

--save key item and temp handover
begin
declare tempKey CURSOR FOR SELECT * FROM Temp_Key
OPEN tempKey
FETCH NEXT FROM tempKey INTO @No, @Key_Name, @Key_Type, @Key_Location, @Emp_ID, @Handover_Date
WHILE @@FETCH_STATUS = 0   
BEGIN	

	select @Description = @Key_Type + ' ' + @Key_Name + ' ' + @Key_Location

	select @Code = NULL

	select @Code = Code FROM Item_Head where ItemCategory_Code = 'KEY' and Description = @Description

	if @Code IS NULL
	begin
		select @Counter = @Counter + 1
		select @Code = 'KEY' + right('0000' + CAST(@Counter as VARCHAR(10)),4)

		insert into Item_Head (Company_Code, Code, Description, Remark_External, Remark_Internal, ItemCategory_Code, ItemApprovalMgt_Code,
			System_Code, Total_Quantity, Sequence, Note_Is_Mandatory, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
		select @Company_Code, @Code, @Description, '', '', 'KEY', '', 
			'', 1, 999, 'N', 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()

		insert into Item_CustomDropDown(Company_Code, Code, Custom_Code, Custom_Value)
		select @Company_Code, @Code, 'LOC', @Key_Location
		union select @Company_Code, @Code, 'NAME', @Key_Name
		union select @Company_Code, @Code, 'TYPE', @Key_Type
	end
	
	if @Emp_ID <> ''
	BEGIN
		insert into Temp_Handover(No, Ref_No, Item_Provider, Emp_ID, Request_Date, Handover_Date, Status_Date, Item_Description, Item_SN, Item_Remark, Status, Status_Remark)
		select 'KEY' + right('0000' + @No, 4), '', 'HR/Admin', @Emp_ID, @Handover_Date, @Handover_Date, @Handover_Date, @Description, '', '', 'Issued', ''
	END

	FETCH NEXT FROM tempKey INTO @No, @Key_Name, @Key_Type, @Key_Location, @Emp_ID, @Handover_Date
END 

CLOSE tempKey
DEALLOCATE tempKey
end

--mobile phone
begin

insert into Master_ItemMobilePhone(Company_Code, Code, Description, Description_Local, Sequence, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select distinct @Company_Code, UPPER(LEFT(Brand, 6)), Brand, Brand, 999, 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
from Temp_MobilePhone

insert into Master_ItemMobileProvider(Company_Code, Code, Description, Description_Local, Sequence, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select distinct @Company_Code, UPPER(LEFT(Provider, 6)), Provider, Provider, 999, 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
from Temp_MobilePhone

insert into Item_MobilePhone_Head(Company_Code, MobilePhone_SysNo, Item_Code, Brand_Code, Model, Serial_Number, 
	IMEI_Number, PIN_Number, ItemMobileProvider_Code, OwnedCompany_Code, Remark, Status, 
	Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select @Company_Code, 'HP' + RIGHT('0000' + No, 4), 'HP' + UPPER(RIGHT('0000' + No, 4)), UPPER(LEFT(Brand, 6)), Model, Serial_Number,
	IMEI_Number, PIN_Number, UPPER(LEFT(Provider, 6)), isnull((select OrgStruct_Code From OrgStruct_Head Where Short_Name = case when OwnedCompany_Code = '' then 'ICOF' else OwnedCompany_Code end),''), Remarks, CASE WHEN Emp_ID = '' THEN 'A' ELSE 'I' END,
	'ADMIN', GETDATE(), 'ADMIN', GETDATE() 
from Temp_MobilePhone

insert into Temp_Handover(No, Ref_No, Item_Provider, Emp_ID, Request_Date, Handover_Date, Status_Date, Item_Description, Item_SN, Item_Remark, Status, Status_Remark)
select 'HP' + right('0000' + No, 4), '', 'HR/Admin', Emp_ID, Handover_Date, Handover_Date, Handover_Date, 'Mobile Phone/Tablet', 'HP' + RIGHT('0000' + No, 4), '', 'Issued', ''
from Temp_MobilePhone
where Emp_ID <> ''

--update sys auto number mobile phone
select @Counter = CAST(SUBSTRING(MAX(MobilePhone_SysNo),3,4) AS INT)
FROM Item_MobilePhone_Head
WHERE Company_Code = @Company_Code

select @Counter = ISNULL(@Counter, 0)

update SYS_AutoNumberItemMobilePhoneHead SET LastReadyNumber = @Counter WHERE Company_Code = @Company_Code 
end

--carpark
begin
insert into Item_CarPark_Head(Company_Code, CarPark_SysNo, Item_Code, CarPlate_No, IU_Code, PeriodStart_Date, PeriodEnd_Date, 
	OwnedCompany_Code, Remark, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select @Company_Code, 'CP' + RIGHT('0000' + No, 4), 'CP' + RIGHT('0000' + No, 4), CarPlate_No, IU_Code, PeriodStart_Date, case when PeriodEnd_Date='' then null else PeriodEnd_Date end,
	isnull((select OrgStruct_Code From OrgStruct_Head Where Short_Name = case when OwnedCompany_Code = '' then 'ICOF' else OwnedCompany_Code end),''), '', 'I', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
from Temp_CarPark

insert into Temp_Handover(No, Ref_No, Item_Provider, Emp_ID, Request_Date, Handover_Date, Status_Date, Item_Description, Item_SN, Item_Remark, Status, Status_Remark)
select 'CP' + right('0000' + No, 4), '', 'HR/Admin', Emp_ID, PeriodStart_Date, PeriodStart_Date, PeriodStart_Date, 'Car Park', 'CP' + RIGHT('0000' + No, 4), '', 'Issued', ''
from Temp_CarPark
where Emp_ID <> ''

--update sys auto number car park
select @Counter = CAST(SUBSTRING(MAX(CarPark_SysNo),3,4) AS INT)
FROM Item_CarPark_Head
WHERE Company_Code = @Company_Code

select @Counter = ISNULL(@Counter, 0)

update SYS_AutoNumberItemCarParkHead SET LastReadyNumber = @Counter WHERE Company_Code = @Company_Code 
end

--corporate cards
begin
insert into Item_CorporateCard_Head(Company_Code, CorporateCard_SysNo, Item_Code, OwnedCompany_Code, Bank, Card_No, Card_Type, 
	Displayed_Name, CardHolder_Name, Expiry_Date, Remark, Credit_Limit, Currency, Status, 
	Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select @Company_Code, 'CC' + RIGHT('0000' + No, 4), 'CC' + RIGHT('0000' + No, 4), isnull((select OrgStruct_Code From OrgStruct_Head Where Short_Name = OwnedCompany_Code),''), Bank, Card_No, Card_Type,
	Displayed_Name, CardHolder_Name, Expiry_Date, '', Credit_Limit, Currency, 'I', 
	'ADMIN', GETDATE(), 'ADMIN', GETDATE()
from Temp_CorpCard

insert into Temp_Handover(No, Ref_No, Item_Provider, Emp_ID, Request_Date, Handover_Date, Status_Date, Item_Description, Item_SN, Item_Remark, Status, Status_Remark)
select 'CC' + right('0000' + No, 4), '', 'HR/Admin', Emp_ID, Handover_Date, Handover_Date, Handover_Date, 'Corporate Card', 'CC' + RIGHT('0000' + No, 4), '', 'Issued', ''
from Temp_CorpCard
where Emp_ID <> ''

--update sys auto number car park
select @Counter = CAST(SUBSTRING(MAX(CorporateCard_SysNo),3,4) AS INT)
FROM Item_CorporateCard_Head
WHERE Company_Code = @Company_Code

select @Counter = ISNULL(@Counter, 0)

update SYS_AutoNumberItemCorporateCardHead SET LastReadyNumber = @Counter WHERE Company_Code = @Company_Code 
end

--mobile plan
begin
insert into Item_MobilePlan_Head(Company_Code, MobilePlan_SysNo, Item_Code, Phone_Number, ItemMobileProvider_Code, OwnedCompany_Code, Account_Number, 
	Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select @Company_Code, 'MP' + RIGHT('0000' + No, 4), 'MP' + RIGHT('0000' + No, 4), Phone_Number, UPPER(LEFT(Provider,6)), isnull((select OrgStruct_Code From OrgStruct_Head Where Short_Name = OwnedCompany_Code),''), Account_Number, 
	CASE WHEN Emp_ID <> '' THEN 'I' ELSE 'A' END, 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
from Temp_MobilePlan

insert into Item_MobilePlan_Detail(Company_Code, MobilePlan_SysNo, PeriodStart_Date, PeriodEnd_Date, Contract_Status, SimCard_Number, 
	RecontractEligibility_Date, Plan_Description, Remark, ComeWithMobilePhone, MobilePhoneIssued, Status, 
	Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select @Company_Code, 'MP' + RIGHT('0000' + No, 4), PeriodStart_Date, CASE PeriodEnd_Date WHEN '' THEN NULL ELSE PeriodEnd_Date END, NULL, SimCard_Number,
	NULL, Plan_Description, '', '', 'Y', 'A',
	'ADMIN', GETDATE(), 'ADMIN', GETDATE()
from Temp_MobilePlan

insert into Temp_Handover(No, Ref_No, Item_Provider, Emp_ID, Request_Date, Handover_Date, Status_Date, Item_Description, Item_SN, Item_Remark, Status, Status_Remark)
select 'MP' + RIGHT('0000' + No, 4), '', 'HR/Admin', Emp_ID, PeriodStart_Date, PeriodStart_Date, PeriodStart_Date, 'Mobile Plan', 'MP' + RIGHT('0000' + No, 4), '', 'Issued', ''
from Temp_MobilePlan
where Emp_ID <> ''

--update sys auto number mobile plan
select @Counter = CAST(SUBSTRING(MAX(MobilePlan_SysNo),3,4) AS INT)
FROM Item_MobilePlan_Head
WHERE Company_Code = @Company_Code

select @Counter = ISNULL(@Counter, 0)

update SYS_AutoNumberItemMobilePlanHead SET LastReadyNumber = @Counter WHERE Company_Code = @Company_Code 
end