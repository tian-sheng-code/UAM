delete item_head where ItemCategory_Code = 'CSSTAMP'
delete Temp_Handover where Item_Provider = 'Corporate Secretary'

insert into item_head
select 'C001','CSSTAMP0001','ICOF SG Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0002','ICOF SC Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0003','ICOF Shipping Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0004','ICOF America Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0005','ICOF Europe Ltd Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0006','ICOF Europe GmbH Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0007','IMBS Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0008','IMBI Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0009','ICOF Vietnam Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0010','IMBE Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0011','MME Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0012','MMISA Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0013','MMI Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0014','MMV Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0015','MMOF Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0016','Mastika Bulking Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0017','Masol S.r.l. Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0018','Maschem Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0019','MIB Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0020','NAGA Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0021','SIOF Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0022','PT Megasurya Mas Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0023','Maximus Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0024','MMINA Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0025','MMH Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0026','Musim Mastika Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0027','ICOF (M) Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()
union select 'C001','CSSTAMP0028','WIOF Company Stamp','','','CSSTAMP','APP001',NULL,1,999,'N','A','ADMIN',GETDATE(),'ADMIN',GETDATE()


insert into temp_handover
select 'CS0001','','Corporate Secretary','MM-07','08-Apr-2013','08-Apr-2013','08-Apr-2013','Maximus Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0002','','Corporate Secretary','MM-03','01-Sep-2012','21-Nov-2012','21-Nov-2012','Maximus Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0003','','Corporate Secretary','IS-4','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF Shipping Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0004','','Corporate Secretary','IS-4','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SC Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0005','','Corporate Secretary','MM-02','01-Sep-2012','25-Sep-2012','25-Sep-2012','Maximus Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0006','','Corporate Secretary','ICOF-040','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0007','','Corporate Secretary','ICOF-040','01-Sep-2012','19-Sep-2012','19-Sep-2012','MMH Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0008','','Corporate Secretary','ICOF-040','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SC Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0009','','Corporate Secretary','ICOF-040','01-Sep-2012','19-Sep-2012','19-Sep-2012','Maximus Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0010','','Corporate Secretary','ICOF-040','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF Shipping Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0011','','Corporate Secretary','ICOF-239','05-Jun-2013','24-Jun-2013','24-Jun-2013','MMH Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0012','','Corporate Secretary','ICOF-305','23-May-2014','29-May-2014','29-May-2014','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0013','','Corporate Secretary','MMH-44','10-Jul-2013','21-Aug-2013','21-Aug-2013','WIOF Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0014','','Corporate Secretary','MMH-12','23-Apr-2013','30-Apr-2013','30-Apr-2013','MMINA Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0015','','Corporate Secretary','MMH-12','01-Sep-2012','19-Sep-2012','19-Sep-2012','IMBS Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0016','','Corporate Secretary','MMH-05','01-Sep-2012','19-Sep-2012','19-Sep-2012','MMH Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0017','','Corporate Secretary','MMH-05','13-Dec-2013','17-Dec-2013','17-Dec-2013','MMOF company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0018','','Corporate Secretary','MMH-26','19-Apr-2013','30-Apr-2013','30-Apr-2013','MMISA Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0019','','Corporate Secretary','MMH-26','19-Apr-2013','30-Apr-2013','30-Apr-2013','NAGA Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0020','','Corporate Secretary','MMH-26','19-Apr-2013','30-Apr-2013','30-Apr-2013','SIOF Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0021','','Corporate Secretary','MMH-26','24-Apr-2014','25-Apr-2014','25-Apr-2014','MMV Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0022','','Corporate Secretary','MMH-19','01-Sep-2012','20-Sep-2012','20-Sep-2012','Masol S.r.l. Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0023','','Corporate Secretary','MMH-19','01-Sep-2012','20-Sep-2012','20-Sep-2012','IMBI Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0024','','Corporate Secretary','MMH-41','01-Sep-2012','20-Sep-2012','20-Sep-2012','MME Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0025','','Corporate Secretary','ICOF-280','10-Oct-2013','16-Oct-2013','16-Oct-2013','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0026','','Corporate Secretary','ICOF-267','12-Aug-2013','14-Aug-2013','14-Aug-2013','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0027','','Corporate Secretary','ICOF-092','03-Jun-2013','03-Jun-2013','03-Jun-2013','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0028','','Corporate Secretary','ICOF-112','18-Apr-2013','22-Apr-2013','22-Apr-2013','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0029','','Corporate Secretary','ICOF-009','01-Sep-2012','20-Sep-2012','20-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0030','','Corporate Secretary','ICOF-009','01-Sep-2012','20-Sep-2012','20-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0031','','Corporate Secretary','ICOF-039','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0032','','Corporate Secretary','ICOF-039','13-Nov-2013','13-Nov-2013','13-Nov-2013','PT Megasurya Mas Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0033','','Corporate Secretary','ICOF-108','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0034','','Corporate Secretary','ICOF-105','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0035','','Corporate Secretary','ICOF-134','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0036','','Corporate Secretary','ICOF-101','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0037','','Corporate Secretary','ICOF-025','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0038','','Corporate Secretary','ICOF-001','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0039','','Corporate Secretary','ICOF-001','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder (Small round stamp for endorsement)','Issued',''
union select 'CS0040','','Corporate Secretary','ICOF-042','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0041','','Corporate Secretary','ICOF-127','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0042','','Corporate Secretary','ICOF-052','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0043','','Corporate Secretary','ICOF-019','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0044','','Corporate Secretary','ICOF-214','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0045','','Corporate Secretary','ICOF-214','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder (Small round stamp for endorsement)','Issued',''
union select 'CS0046','','Corporate Secretary','ICOF-034','01-Sep-2012','20-Sep-2012','20-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0047','','Corporate Secretary','ICOF-095','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0048','','Corporate Secretary','ICOF-235','01-Sep-2012','27-Sep-2012','27-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0049','','Corporate Secretary','ICOF-235','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF SC Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0050','','Corporate Secretary','ICOF-085','01-Sep-2012','19-Sep-2012','19-Sep-2012','ICOF Shipping Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0051','','Corporate Secretary','ICOF-198','01-Sep-2012','21-Sep-2012','21-Sep-2012','ICOF SG Company Stamp','','Company Stamp Holder','Issued',''
union select 'CS0052','','Corporate Secretary','MMH-68','26-Jun-2013',NULL,NULL,'ICOF SG Company Stamp','','','',''
union select 'CS0053','','Corporate Secretary','MM-07','08-Apr-2013','08-Apr-2013','08-Apr-2013','Maximus Company Stamp','','Company Stamp Holder','Issued',''
