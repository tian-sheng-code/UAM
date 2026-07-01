/*
--cleanup existing data, comment this section to import additional data
truncate table Master_CustomCorpSecBank
truncate table Master_CustomCorpSecCompany
truncate table Master_CustomCorpSecTokenRight

delete Item_CustomDropDown where Custom_Code in ('BANK','COMPANY','RIGHTS')

delete Item_Head where ItemCategory_Code='CSBNKTOK'

--variables
DECLARE	@No varchar(4), 
	@Bank nvarchar(50),
	@Company nvarchar(50),
	@TokenRight nvarchar(50),
	@Counter int

declare @Company_Code as varchar(6)

select @Company_Code = 'C001'

--master bank token dropdown
begin
insert into Master_CustomCorpSecBank (Company_Code, Code, Description, Description_Local, Sequence, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select distinct @Company_Code, Bank, Bank, Bank, 999, 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
from Temp_BankToken
where Bank NOT IN (select Code from Master_CustomCorpSecBank)

insert into Master_CustomCorpSecCompany (Company_Code, Code, Description, Description_Local, Sequence, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select distinct @Company_Code, Company, Company, Company, 999, 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
from Temp_BankToken
where Company NOT IN (select Code from Master_CustomCorpSecCompany)

insert into Master_CustomCorpSecTokenRight (Company_Code, Code, Description, Description_Local, Sequence, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select distinct @Company_Code, TokenRight, TokenRight, TokenRight, 999, 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
from Temp_BankToken
where TokenRight NOT IN (select Code from Master_CustomCorpSecTokenRight)
end

--auto number for bank token
begin
select @Counter = CAST(SUBSTRING(MAX(Code),4,4) AS INT) from Item_Head where ItemCategory_Code = 'CSBNKTOK' AND Code LIKE 'BANKTOKEN___'
select @Counter = ISNULL(@Counter, 0)
end

--save bank token and custom dropdown
begin
insert into Item_Head (Company_Code, Code, Description, Remark_External, Remark_Internal, ItemCategory_Code, ItemApprovalMgt_Code,
	System_Code, Total_Quantity, Sequence, Note_Is_Mandatory, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
select @Company_Code, 'CSBNKTOK' + RIGHT('0000' + No, 4) , Company + ' ' + Bank + ' ' + TokenRight, '', '', 'CSBNKTOK', 'APP001', 
	'', 1, 999, 'N', 'A', 'ADMIN', GETDATE(), 'ADMIN', GETDATE()
from Temp_BankToken

insert into Item_CustomDropDown(Company_Code, Code, Custom_Code, Custom_Value)
select @Company_Code, 'CSBNKTOK' + RIGHT('0000' + No, 4), 'BANK', Company from Temp_BankToken
union select @Company_Code, 'CSBNKTOK' + RIGHT('0000' + No, 4), 'COMPANY', Bank from Temp_BankToken
union select @Company_Code, 'CSBNKTOK' + RIGHT('0000' + No, 4), 'RIGHTS', TokenRight from Temp_BankToken

end
*/