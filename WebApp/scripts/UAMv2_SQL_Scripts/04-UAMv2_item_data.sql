insert into Master_ItemCategory
--corp sec
select 'C001','CSSTAMP','Company Stamp','','','','CORSEC','P','L','CHK',1,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
--union select 'C001','CSBNKTOK','Bank Token','','','','CORSEC','P','R','DDL',2,'I','ADMIN',GETDATE(),'ADMIN',GETDATE()

--hr/admin
union select 'C001','KEY','Key','','','','HRADM','P','L','DDL',1,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','HRMISC','Others','','','','HRADM','P','R','CHK',2,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()

--it helpdesk
union select 'C001','ITSTDDTP','Standard Desktop','','','','ITHD','P','L','CHK',1,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITSTDLTP','Standard Laptop','','','','ITHD','P','L','CHK',2,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITSTDHW','Standard Hardware','','','','ITHD','P','L','CHK',3,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITSTDCFG','Standard Configuration','','','','ITHD','N','L','CHK',4,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ACCSSCRD','Access Card','','','','ITHD','P','L','CHK',5,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITSTDSW','Standard Software (General)','','','','ITHD','N','R','CHK',6,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SHAREPNT','SharePoint Portal','','','','ITHD','N','L','CHK',7,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITSF','Shared Folder','','','','ITHD','N','L','CHK',8,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','ITSTDBA1','Business Application (Accounting)','','','','ITHD','N','R','CHK',1,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITSTDBA2','Business Application (Finance)','','','','ITHD','N','R','CHK',2,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITSTDBA3','Business Application (Corporate Secretary)','','','','ITHD','N','R','CHK',3,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITSTDBA4','Business Application (HR)','','','','ITHD','N','R','CHK',4,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITSTDBA5','Business Application (Insurance)','','','','ITHD','N','R','CHK',5,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITSTDBA6','Business Application (IT)','','','','ITHD','N','R','CHK',6,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITSTDBA7','Business Application (Operations)','','','','ITHD','N','R','CHK',7,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITSTDBA8','Business Application (Purchasing)','','','','ITHD','N','R','CHK',8,'A','ADMIN',GETDATE(),'ADMIN',GETDATE()

insert into Item_Head
--hr/admin
select 'C001','DEPTMPHONE','Mobile Phone/Tablet','','','HRMISC','','',1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','DEPTMPLAN','Mobile Plan','','','HRMISC','','',1,2,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CARD','Corporate Card','','','HRMISC','','',1,3,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CARPARK','Car Park','','','HRMISC','','',1,4,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

--it helpdesk
union select 'C001','DESKTOP','Desktop PC','','','ITSTDDTP','','',1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','THINCLIENT','Thin Client','','','ITSTDDTP','','',1,2,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','NOTEBOOK','Notebook','','','ITSTDLTP','','',1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','DOCKINGSTN','Laptop Docking Station','','','ITSTDLTP','','',1,2,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','EXTHD','External Hard Disk','','','ITSTDHW','APP001','',1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','LAPTOPPOWADP','Laptop Power Adaptor','','','ITSTDHW','','',1,2,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','MONITOR','Monitor','','','ITSTDHW','','',1,3,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','MOUSE','Mouse','','','ITSTDHW','','',1,4,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','KEYBOARD','Keyboard','','','ITSTDHW','','',1,5,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','ITMOBILE','Mobile Device','','','ITSTDHW','','',1,6,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','VIPACCESSTKN','VIP Access Token','','','ITSTDHW','','',1,6,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','USBACCSS','USB Port Access','','','ITSTDCFG','APP001','',1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CDRACCSS','CD ROM Access','','','ITSTDCFG','APP001','',1,2,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','DOORACCSS','Door Access','','','ACCSSCRD','','',1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','DHL','DHL','','','ITSTDSW','','',1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','TNT','TNT','','','ITSTDSW','','',1,2,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','SPPFIN','Finance SharePoint Portal','','','SHAREPNT','','',1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SPPINS','Insurance SharePoint Portal','','','SHAREPNT','','',1,2,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SPPLEG','Legal SharePoint Portal','','','SHAREPNT','','',1,3,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','CFS','CFS','','','ITSTDBA1','',system_code,1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='CFS' and system_description='CFS'

union select 'C001','IFUNDMMH','iFUND-MMH','','','ITSTDBA1','',system_code,1,2,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='iFundMMH'

union select 'C001','IFUNDMAX','iFUND-Maximus','','','ITSTDBA1','',system_code,1,3,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='iFundMaximus'

union select 'C001','SAPB1ICO','SAP B1-ICOF','','','ITSTDBA1','',system_code,1,4,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='SAP B1 - ICOF'

union select 'C001','SAPB1IS','SAP B1-IS','','','ITSTDBA1','',system_code,1,5,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='SAP B1 - IS'

union select 'C001','SAPB1ISC','SAP B1-ISC','','','ITSTDBA1','',system_code,1,6,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='SAP B1 - ISC'

union select 'C001','SAPB1STG','SAP B1-Staging','','','ITSTDBA1','','',1,7,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','IBMCOGNS','IBM Cognos System','','','ITSTDBA2','',system_code,1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='IBM Cognos'

union select 'C001','CLS','CLS','','','ITSTDBA3','',system_code,1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='CLS'

union select 'C001','EPEMMH','EPE-MMH','','','ITSTDBA4','','',1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','ELEAVE','E-Leave','','','ITSTDBA4','','',1,2,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','RCS','RCS','','','ITSTDBA4','','',1,3,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','TRAVLMMH','Travel-MMH','','','ITSTDBA4','',system_code,1,4,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='Travel - MMH'

union select 'C001','RMI','RMI','','','ITSTDBA5','',system_code,1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='RMI'

union select 'C001','MSPRJCT','MS Project','','','ITSTDBA6','','',1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','MSVISSTD','MS Visual Studio','','','ITSTDBA6','','',1,2,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','MSVISIO','MS Visio','','','ITSTDBA6','','',1,3,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','UAMMMH','UAM-MMH','','','ITSTDBA6','',system_code,1,4,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='UAM'

union select 'C001','CMS','CMS','','','ITSTDBA7','',system_code,1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='CMS'
	
union select 'C001','FPSOTHR','FPS-Others','','','ITSTDBA7','',system_code,1,2,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='FPS Other'

union select 'C001','FPSGCTMS','FPS-GCTMS','','','ITSTDBA7','','',1,3,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','GCTMS','GCTMS','','','ITSTDBA7','',system_code,1,4,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='GCTMS'

union select 'C001','NETSICOF','NETSUITE-ICOF','','','ITSTDBA7','',system_code,1,5,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='Net Suite - ICOF'

union select 'C001','FBS','FBS','','','ITSTDBA7','','',1,6,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','ICP','ICP','','','ITSTDBA7','',system_code,1,7,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
	from master_system where company_code='C001' and system_description='ICP'

union select 'C001','OBIS','OBIS','','','ITSTDBA7','','',1,8,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()

union select 'C001','SFACT','Accounts','','','ITSF','','',1,1,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFADMIN','Admins','','','ITSF','','',1,2,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFBC','Business Control','','','ITSF','','',1,3,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFCHART','Chartering','','','ITSF','','',1,4,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFCOMC','Commercial','','','ITSF','','',1,5,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFCOMP','Compliance','','','ITSF','','',1,6,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFCOR','Corporate Secretary','','','ITSF','','',1,7,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFEVRONE','Everyone','','','ITSF','','',1,8,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFFIN','Finance','','','ITSF','','',1,9,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFHR','HR','','','ITSF','','',1,10,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFIS','ICOF Shipping','','','ITSF','','',1,11,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFINS','Insurance','','','ITSF','','',1,12,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFIT','IT','','','ITSF','','',1,13,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFLEGAL','Legal','','','ITSF','','',1,14,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFMARKET','Marketing','','','ITSF','','',1,15,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFMM','Maximus Marine','','','ITSF','','',1,16,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFOPS','Operations','','','ITSF','','',1,17,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFPURCHS','Purchasing','','','ITSF','','',1,18,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','SFSHIP','Shipping','','','ITSF','','',1,19,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()













