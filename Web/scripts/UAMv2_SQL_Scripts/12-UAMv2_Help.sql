DELETE from Menu_Head where Description ='Help'
insert Menu_Head
select 'C001','1016','Help','1000','999','_self','..\HelpBrowse.aspx','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

GO 

DECLARE @MenuHelp as VARCHAR(4)
DECLARE @Company as VARCHAR(4)
select @MenuHelp=menu_ID from Menu_Head where Description ='Help'
select @Company='C001'

DELETE User_AccessControl WHERE Object_ID in (@MenuHelp,'HEBR001','HEBR002','HEBR003','HEBR004','HEBR005','HEBR006','HEBR007')
INSERT User_AccessControl (Company_Code,object_id,usergroup_type,UserGroup_ID,access_value,active_from,active_until,created_by,Creation_Date,lastupdated_by,lastupdated_date)
SELECT @Company,@MenuHelp,'G',code,'Y',null,null,'ADMIN',GETDATE(),'ADMIN',GETDATE() from Master_UserGroup WHERE Status ='A'
UNION
SELECT @Company,'HEBR001','G',code,'Y',null,null,'ADMIN',GETDATE(),'ADMIN',GETDATE() from Master_UserGroup WHERE Status ='A'
UNION
SELECT @Company,'HEBR002','G',code,'Y',null,null,'ADMIN',GETDATE(),'ADMIN',GETDATE() from Master_UserGroup 
WHERE Status ='A' AND Code IN ('ITGROUP','ALLMODULES', 'LIMITEDADMIN')
UNION
SELECT @Company,'HEBR003','G',code,'Y',null,null,'ADMIN',GETDATE(),'ADMIN',GETDATE() from Master_UserGroup 
WHERE Status ='A' AND Code IN ('ADMINGROUP','ALLMODULES', 'LIMITEDADMIN')
UNION
SELECT @Company,'HEBR004','G',code,'Y',null,null,'ADMIN',GETDATE(),'ADMIN',GETDATE() from Master_UserGroup 
WHERE Status ='A' AND Code IN ('Approver','ALLMODULES', 'LIMITEDADMIN')
UNION
SELECT @Company,'HEBR005','G',code,'Y',null,null,'ADMIN',GETDATE(),'ADMIN',GETDATE() from Master_UserGroup 
WHERE Status ='A' AND Code IN ('HRGROUP','ALLMODULES', 'LIMITEDADMIN')
UNION
SELECT @Company,'HEBR006','G',code,'Y',null,null,'ADMIN',GETDATE(),'ADMIN',GETDATE() from Master_UserGroup 
WHERE Status ='A' AND Code IN ('REQUESTER','ALLMODULES', 'LIMITEDADMIN')
UNION
SELECT @Company,'HEBR007','G',code,'Y',null,null,'ADMIN',GETDATE(),'ADMIN',GETDATE() from Master_UserGroup 
WHERE Status ='A' AND Code IN ('ITEMPROVIDER','ALLMODULES', 'LIMITEDADMIN')
