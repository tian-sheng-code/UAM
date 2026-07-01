Use UAM_Set2

delete Master_BankTokenAccessRight
delete Master_BankTokenBank 
delete Master_BankTokenEntity 
delete Master_BankTokenEntityGroup 
delete Master_BankTokenEntityDetail 
delete Item_BankToken_Head 
delete Item_BankToken_Detail 


insert into Master_BankTokenAccessRight
Select 'C001','BTAR01','User','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
UNION
Select 'C001','BTAR02','Preparer','',2,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
UNION
Select 'C001','BTAR03','User & Preparer','',3,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
UNION
Select 'C001','BTAR04','Authorizer','',4,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
UNION
Select 'C001','BTAR05','Administrator','',5,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
UNION
Select 'C001','BTAR06','Super User','',6,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()

insert into Master_BankTokenBank Select 'C001','B00001','Credit Suisse','','Hong Kong',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00002','Credit Suisse','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00003','DBS','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00004','Deutsche Bank','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00005','HSBC','','Hong Kong',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00006','HSBC','','Malaysia',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00007','HSBC','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00008','OCBC','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00009','SCB','','Hong Kong',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00010','SCB','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00011','SCB','','UAE',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00012','UOB','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()



insert into Master_BankTokenEntity Select 'C001','COM0001','ASCEND INTERNATIONAL ENTERPRISE LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0002','ASPEN INTERNATIONAL (FZE)','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0003','ASTER CAPITAL INVESTMENTS LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0004','ATLANTIC INTERNATIONAL LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0005','BESDALE INTERNATIONAL INC.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0006','BESDALE TRADING LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0007','BESDALE TRADING PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0008','CHOICE HERITAGE INTERNATIONAL LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0009','EASTERN ORIENT HOLDINGS LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0010','EASTWAY TRADE CORPORATION','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0011','FALCON TRADING ASIA LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0012','FALCON TRADING ASIA LIMITED (HONG KONG)','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0013','FOUR SEASONS CAPITAL INC','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0014','GEM AVIATION PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0015','GOLDEN GLOBE PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0016','GOLDHILL ENTERPRISE FZE','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0017','GREENRICH TRADE LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0018','HELIOS CAPITAL LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0019','HERACLES AVIATION LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0020','HERMES AVIATION PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0021','HERMES CAPITAL LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0022','IE SYSTEM HOLDINGS LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0023','INDUSTRIAL ENGINEERING SYSTEM SDN. BHD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0024','JEWEL STAR INVESTMENTS LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0025','LANCASTER ALLIANCE PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0026','LANCASTER HOLDINGS INC','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0027','MANCHESTER CAPITAL PTE. LTD. ','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0028','MAPLETREE CAPITAL INC','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0029','MATRIX INTERNATIONAL LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0030','MAX MILLION INTERNATIONAL LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0031','MAXKENT HOLDINGS SDN. BHD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0032','MINETTA CAPITAL LTD','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0033','NEXUS JUNCTION PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0034','OL CAPITAL INC','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0035','OL CAPITAL PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0036','PALMESCO CAPITAL LTD','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0037','POLYWISE INTERNATIONAL LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0038','PRIME SEASON INTERNATIONAL LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0039','PROVEST INTERNATIONAL PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0040','SALIENT OSCAR SDN. BHD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0041','SMART INTERNATIONAL TRADING LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0042','SUN ALLIANCE ENTERPRISE LTD','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0043','TESCO ENTERPRISES CO. LTD','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0044','UNITY CAPITAL INC','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0045','VERZITECH INVESTMENTS PTE. LTD. ','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0046','WESLEY INTERNATIONAL PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0047','WINGMAN ENTERPRISES LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0048','WISE MAX HOLDINGS LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()


insert into Master_BankTokenEntityGroup Select 'C001','GROUP000001','HERACLES AVIATION LIMITED','', 'B00001',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000002','HERMES CAPITAL LIMITED','', 'B00001',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000003','MINETTA CAPITAL LTD','', 'B00001',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000004','MINETTA CAPITAL LTD','', 'B00002',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000005','EASTWAY TRADE CORPORATION','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000006','FALCON TRADING ASIA LIMITED','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000007','FOUR SEASONS CAPITAL INC','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000008','GEM AVIATION PTE. LTD.','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000009','GREENRICH TRADE LIMITED','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000010','HERMES AVIATION PTE. LTD.','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000011','INDUSTRIAL ENGINEERING SYSTEM SDN. BHD.','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000012','LANCASTER ALLIANCE PTE. LTD.','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000013','LANCASTER HOLDINGS INC','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000014','MAPLETREE CAPITAL INC','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000015','OL CAPITAL INC','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000016','PALMESCO CAPITAL LTD','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000017','TESCO ENTERPRISES CO. LTD','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000018','UNITY CAPITAL INC','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000019','BESDALE TRADING PTE. LTD.','', 'B00004',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000020','HELIOS CAPITAL LIMITED','', 'B00004',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000021','JEWEL STAR INVESTMENTS LIMITED','', 'B00004',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000022','MAPLETREE CAPITAL INC','', 'B00004',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000023','BESDALE GROUP','', 'B00005',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000024','GOLDEN GLOBE GROUP','', 'B00005',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000025','PROVEST GROUP','', 'B00005',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000026','GOLDEN GLOBE GROUP','', 'B00006',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000027','BESDALE GROUP','', 'B00007',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000028','GOLDEN GLOBE GROUP','', 'B00007',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000029','MINETTA GROUP','', 'B00007',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000030','OL CAPITAL GROUP','', 'B00007',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000031','PROVEST GROUP','', 'B00007',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000032','WESLEY GROUP','', 'B00007',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000033','ASTER CAPITAL INVESTMENTS LIMITED','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000034','BESDALE TRADING PTE. LTD.','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000035','EASTERN ORIENT HOLDINGS LIMITED','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000036','JEWEL STAR INVESTMENTS LIMITED','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000037','PRIME SEASON INTERNATIONAL LIMITED','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000038','WINGMAN ENTERPRISES LIMITED','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000039','ASPEN INTERNATIONAL (FZE)','', 'B00009',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000040','GOLDEN GLOBE GROUP','', 'B00009',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000041','GOLDEN GLOBE GROUP','', 'B00010',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000042','GOLDEN GLOBE GROUP','', 'B00011',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000043','BESDALE TRADING PTE. LTD.','', 'B00012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000044','MANCHESTER CAPITAL PTE. LTD. ','', 'B00012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()



insert into Master_BankTokenEntityDetail Select 'C001','GROUP000001','COM0019',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000002','COM0021',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000003','COM0032',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000004','COM0032',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000005','COM0010',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000006','COM0011',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000007','COM0013',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000008','COM0014',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000009','COM0017',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000010','COM0020',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000011','COM0023',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000012','COM0025',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000013','COM0026',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000014','COM0028',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000015','COM0034',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000016','COM0036',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000017','COM0043',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000018','COM0044',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000019','COM0007',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000020','COM0018',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000021','COM0024',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000022','COM0028',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000023','COM0005',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000023','COM0006',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000024','COM0001',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000024','COM0012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000024','COM0037',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000024','COM0041',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000024','COM0048',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000025','COM0016',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000026','COM0004',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000026','COM0029',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000026','COM0031',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000026','COM0040',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000027','COM0003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000027','COM0006',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000027','COM0007',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000027','COM0009',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000027','COM0024',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000027','COM0027',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000027','COM0036',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000027','COM0038',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000028','COM0001',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000028','COM0004',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000028','COM0008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000028','COM0015',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000028','COM0022',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000028','COM0029',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000028','COM0033',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000028','COM0045',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000029','COM0014',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000029','COM0018',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000029','COM0019',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000029','COM0020',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000029','COM0021',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000029','COM0032',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000030','COM0035',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000031','COM0039',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000032','COM0042',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000032','COM0046',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000033','COM0003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000034','COM0003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000034','COM0007',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000035','COM0009',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000036','COM0024',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000037','COM0038',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000038','COM0047',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000039','COM0002',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000040','COM0030',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000041','COM0015',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000042','COM0002',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000043','COM0007',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000044','COM0027',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()


insert into Item_BankToken_Head Select 'C001','BT000001','BT000001','GROUP000001','216161085','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000002','BT000002','GROUP000002','216161118','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000003','BT000003','GROUP000003','216161134','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000004','BT000004','GROUP000004','231585273','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000005','BT000005','GROUP000005','39-0040338-4','Same token can view Easway Trade, Unity Capital, Four Seasons, Mapletree, Tesco, Wingman, Quesico,  Orenski Bank Balance','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000006','BT000006','GROUP000006','40-3628835-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000007','BT000007','GROUP000006','40-3628836-4','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000008','BT000008','GROUP000006','40-3628837-1','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000009','BT000009','GROUP000007','39-0040338-4','Same token can view Easway Trade, Unity Capital, Four Seasons, Mapletree, Tesco, Wingman, Quesico,  Orenski Bank Balance','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000010','BT000010','GROUP000008','40-3640056-8','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000011','BT000011','GROUP000008','40-3640141-1','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000012','BT000012','GROUP000008','40-3640142-8','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000013','BT000013','GROUP000009','40-3628958-3','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000014','BT000014','GROUP000009','40-3628987-3','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000015','BT000015','GROUP000009','40-3629010-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000016','BT000016','GROUP000010','40-0485078-4','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000017','BT000017','GROUP000010','40-0485130-9','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000018','BT000018','GROUP000011','40-0482141-8','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000019','BT000019','GROUP000011','40-04821432','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000020','BT000020','GROUP000011','40-3642021-4','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000021','BT000021','GROUP000012','40-3631721-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000022','BT000022','GROUP000012','40-3631722-4','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000023','BT000023','GROUP000012','40-3631744-6','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000024','BT000024','GROUP000013','40-3626915-8','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000025','BT000025','GROUP000013','40-3626945-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000026','BT000026','GROUP000013','40-3626977-6','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000027','BT000027','GROUP000013','40-3626986-8','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000028','BT000028','GROUP000014','39-0040338-4','Same token can view Easway Trade, Unity Capital, Four Seasons, Mapletree, Tesco, Wingman, Quesico,  Orenski Bank Balance','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000029','BT000029','GROUP000015','40-3626935-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000030','BT000030','GROUP000015','40-3626958-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000031','BT000031','GROUP000015','40-3626968-4','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000032','BT000032','GROUP000015','40-3626978-3','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000033','BT000033','GROUP000016','40-3642967-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000034','BT000034','GROUP000016','40-3643011-4','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000035','BT000035','GROUP000016','40-3643015-2','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000036','BT000036','GROUP000017','39-0040338-4','Same token can view Easway Trade, Unity Capital, Four Seasons, Mapletree, Tesco, Wingman, Quesico,  Orenski Bank Balance','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000037','BT000037','GROUP000018','39-0040338-4','Same token can view Easway Trade, Unity Capital, Four Seasons, Mapletree, Tesco, Wingman, Quesico,  Orenski Bank Balance','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000038','BT000038','GROUP000019','213538343','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000039','BT000039','GROUP000019','213538344','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000040','BT000040','GROUP000019','215643404','Same Token can view ICOF SG, ICOF SC, Besdale SG, Jewel Star bank balance','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000041','BT000041','GROUP000020','220491690','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000042','BT000042','GROUP000020','220491695','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000043','BT000043','GROUP000020','220491707','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000044','BT000044','GROUP000021','215643404','Same Token can view ICOF SG, ICOF SC, Besdale SG, Jewel Star bank balance','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000045','BT000045','GROUP000021','2334444553','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000046','BT000046','GROUP000021','233444602','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000047','BT000047','GROUP000021','233444659','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000048','BT000048','GROUP000022','220491696','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000049','BT000049','GROUP000022','220491697','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000050','BT000050','GROUP000022','220491708','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000051','BT000051','GROUP000023','87-3793267-0','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000052','BT000052','GROUP000023','87-5457821-9','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000053','BT000053','GROUP000023','87-55479566-0','User Name: nsm_bt','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000054','BT000054','GROUP000023','87-5579567-7','User Name: sam_bt','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000055','BT000055','GROUP000023','87-5579568-4','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000056','BT000056','GROUP000023','87-5579569-1','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000057','BT000057','GROUP000023','87-5579570-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000058','BT000058','GROUP000023','87-5605084-3','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000059','BT000059','GROUP000024','87-5463634-6','User Name: sam_gg','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000060','BT000060','GROUP000024','87-5494321-5','User Name: nsm_gg','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000061','BT000061','GROUP000024','87-5494322-2','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000062','BT000062','GROUP000024','87-5494324-6','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000063','BT000063','GROUP000024','87-5494326-0','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000064','BT000064','GROUP000024','87-5494327-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000065','BT000065','GROUP000024','87-9776366-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000066','BT000066','GROUP000025','87-5577506-8','User Name: nsm_ge','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000067','BT000067','GROUP000025','87-5577507-6','User Name: sam_ge','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000068','BT000068','GROUP000025','87-5577508-2','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000069','BT000069','GROUP000025','87-5577510-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000070','BT000070','GROUP000025','87-5601385-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000071','BT000071','GROUP000026','87-5462913-3','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000072','BT000072','GROUP000026','87-5462916-4','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000073','BT000073','GROUP000026','87-5463634-6','User Name: sam_gg','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000074','BT000074','GROUP000026','87-5494321-5','User Name: nsm_gg','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000075','BT000075','GROUP000026','87-5494322-2','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000076','BT000076','GROUP000026','87-5494324-6','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000077','BT000077','GROUP000026','87-5494326-0','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000078','BT000078','GROUP000026','87-5494327-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000079','BT000079','GROUP000026','87-9776366-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000080','BT000080','GROUP000027','87-3793267-0','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000081','BT000081','GROUP000027','87-3793268-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000082','BT000082','GROUP000027','87-5457821-9','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000083','BT000083','GROUP000027','87-5457823-3','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000084','BT000084','GROUP000027','87-55479566-0','User Name: nsm_bt','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000085','BT000085','GROUP000027','87-5579567-7','User Name: sam_bt','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000086','BT000086','GROUP000027','87-5579568-4','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000087','BT000087','GROUP000027','87-5579569-1','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000088','BT000088','GROUP000027','87-5579570-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000089','BT000089','GROUP000027','87-5605083-6','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000090','BT000090','GROUP000027','87-5605084-3','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000091','BT000091','GROUP000028','87-5462913-3','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000092','BT000092','GROUP000028','87-5462914-0','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000093','BT000093','GROUP000028','87-5462915-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000094','BT000094','GROUP000028','87-5462916-4','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000095','BT000095','GROUP000028','87-5463634-6','User Name: sam_gg','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000096','BT000096','GROUP000028','87-5494321-5','User Name: nsm_gg','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000097','BT000097','GROUP000028','87-5494322-2','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000098','BT000098','GROUP000028','87-5494323-9','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000099','BT000099','GROUP000028','87-5494324-6','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000100','BT000100','GROUP000028','87-5494325-3','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000101','BT000101','GROUP000028','87-5494326-0','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000102','BT000102','GROUP000028','87-5494327-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000103','BT000103','GROUP000028','87-5494330-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000104','BT000104','GROUP000028','87-9776366-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000105','BT000105','GROUP000028','87-9776367-2','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000106','BT000106','GROUP000029','87-5598511-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000107','BT000107','GROUP000029','87-5598512-2','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000108','BT000108','GROUP000029','87-5598513-9','User Name: nsm_minetta','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000109','BT000109','GROUP000029','87-5598514-6','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000110','BT000110','GROUP000029','87-5598515-3','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000111','BT000111','GROUP000029','87-9777483-8','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000112','BT000112','GROUP000029','87-9777485-2','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000113','BT000113','GROUP000030','87-9777416-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000114','BT000114','GROUP000030','87-9777417-3','User Name: nsm_OL','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000115','BT000115','GROUP000030','87-9777418-0','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000116','BT000116','GROUP000030','87-9777419-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000117','BT000117','GROUP000030','87-9777420-3','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000118','BT000118','GROUP000030','87-9778686-2','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000119','BT000119','GROUP000031','87-5577506-8','User Name: nsm_ge','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000120','BT000120','GROUP000031','87-5577507-6','User Name: sam_ge','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000121','BT000121','GROUP000031','87-5577508-2','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000122','BT000122','GROUP000031','87-5577510-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000123','BT000123','GROUP000031','87-5601385-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000124','BT000124','GROUP000032','87-5462831-0','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000125','BT000125','GROUP000032','87-5598521-4','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000126','BT000126','GROUP000032','87-5598523-8','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000127','BT000127','GROUP000032','87-5598524-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000128','BT000128','GROUP000032','87-5602247-5','User Name: nsm_wesley','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000129','BT000129','GROUP000032','87-5602248-2','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000130','BT000130','GROUP000032','87-9777851-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000131','BT000131','GROUP000032','87-9777854-6','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000132','BT000132','GROUP000033','26-8126603-4','Bank upgrade token','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000133','BT000133','GROUP000033','26-8126604-1','Bank upgrade token','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000134','BT000134','GROUP000034','26-8130633-4','Bank upgrade token','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000135','BT000135','GROUP000034','26-8263843-4','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000136','BT000136','GROUP000034','26-8263844-1','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000137','BT000137','GROUP000035','26-8128854-8','Bank upgrade token','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000138','BT000138','GROUP000035','26-8128855-5','Bank upgrade token','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000139','BT000139','GROUP000036','26-8158972-0','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000140','BT000140','GROUP000036','26-8267632-0','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000141','BT000141','GROUP000036','79-6705663-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000142','BT000142','GROUP000037','26-8129596-6','Bank upgrade token','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000143','BT000143','GROUP000037','26-812959-9','Bank upgrade token','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000144','BT000144','GROUP000038','26-8144976-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000145','BT000145','GROUP000038','26-8267758-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000146','BT000146','GROUP000039','15-3675036-0','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000147','BT000147','GROUP000039','15-3675037-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000148','BT000148','GROUP000039','15-3675038-4','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000149','BT000149','GROUP000039','15-3675039-1','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000150','BT000150','GROUP000039','15-3675040-7','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000151','BT000151','GROUP000040','15-2800299-6','same token can view & prepare payment for Aspen (SCB UAE)','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000152','BT000152','GROUP000040','15-2800300-9','Same token can view & prepare payment for Aspen UAE a/c (SCB UAE)','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000153','BT000153','GROUP000040','31-81047467-9','Same token can set right and approve payment for Golden Globe (SCB SG) and Aspen (SCB UAE)','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000154','BT000154','GROUP000040','31-8107468-6','Same token can view & prepare mayment for Aspen a/c (Bank: UAE); Golden Globe (SCB SG)','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000155','BT000155','GROUP000041','31-81047467-9','Same token can set right and approve payment for Max Million (SCB HK) and Aspen (SCB UAE)','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000156','BT000156','GROUP000041','31-8107465-5','Same token can view & prepare payment for Aspen a/c (SCB UAE)','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000157','BT000157','GROUP000041','31-8107468-6','Same token can view & prepare mayment for Aspen a/c (Bank: UAE); Max Million a/c (SCB HK)','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000158','BT000158','GROUP000042','15-2800299-6','same token can view & prepare payment for Max Million (SCB HK)','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000159','BT000159','GROUP000042','15-2800300-9','Same token can view & prepare payment for  Max Million HK a/c (SCB HK)','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000160','BT000160','GROUP000042','31-81047467-9','Same token can set right and approve payment for Max Million (SCB HK) and Golden Globe (SCB SG)','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000161','BT000161','GROUP000042','31-8107465-5','Same token can view & prepare payment for Golden Globe a/c (SCB SG)','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000162','BT000162','GROUP000042','31-8107468-6','Same token can view & prepare mayment for Aspen a/c (Bank: UAE); Golden Globe a/c (SCB SG)','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000163','BT000163','GROUP000043','31-8107468-6','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000164','BT000164','GROUP000043','79-6573829-0','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000165','BT000165','GROUP000044','79-9770310-5','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000166','BT000166','GROUP000044','79-9770311-2','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000167','BT000167','GROUP000044','79-9770312-9','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000168','BT000168','GROUP000044','79-9770313-6','','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()






Insert Into Item_BankToken_Detail Select 'C001','BT000141','COM0024','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000153','COM0015','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000153','COM0030','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000153','COM0002','BTAR06'

Insert Into Item_BankToken_Detail Select 'C001','BT000167','COM0027','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000040','COM0007','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000040','COM0024','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0015','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0037','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0048','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0001','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0041','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0012','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0029','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0029','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0045','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0008','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0022','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0033','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0004','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0004','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0031','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0040','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0015','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0037','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0048','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0001','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0041','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0012','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0029','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0029','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0045','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0008','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0022','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0033','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0004','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0004','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0031','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0040','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000053','COM0007','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000053','COM0005','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000053','COM0006','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000053','COM0006','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000053','COM0027','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000053','COM0009','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000053','COM0038','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000053','COM0024','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000053','COM0003','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000054','COM0007','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000054','COM0005','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000054','COM0006','BTAR06'

Insert Into Item_BankToken_Detail Select 'C001','BT000054','COM0027','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000054','COM0009','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000054','COM0038','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000054','COM0024','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000054','COM0003','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000054','COM0036','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000108','COM0032','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000108','COM0021','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000108','COM0020','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000108','COM0018','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000108','COM0019','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000108','COM0014','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000114','COM0035','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000128','COM0046','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000128','COM0042','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000066','COM0039','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000066','COM0016','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000067','COM0039','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000067','COM0016','BTAR06'

Insert Into Item_BankToken_Detail Select 'C001','BT000168','COM0027','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000093','COM0015','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000051','COM0005','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000051','COM0036','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000110','COM0032','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000110','COM0021','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000110','COM0020','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000110','COM0018','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000110','COM0019','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000110','COM0014','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000115','COM0035','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000126','COM0046','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000126','COM0042','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000147','COM0002','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000140','COM0024','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000132','COM0003','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000137','COM0009','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000143','COM0038','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000134','COM0007','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000145','COM0047','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000154','COM0015','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000154','COM0002','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000154','COM0030','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000148','COM0002','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000154','COM0007','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000166','COM0027','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000047','COM0024','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000016','COM0020','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000008','COM0011','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000014','COM0017','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000030','COM0034','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000025','COM0026','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000023','COM0025','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000011','COM0014','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000033','COM0036','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000038','COM0007','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000041','COM0018','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000050','COM0028','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000061','COM0015','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000061','COM0037','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000061','COM0048','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000061','COM0001','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000061','COM0041','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000061','COM0012','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000061','COM0029','BTAR04'

Insert Into Item_BankToken_Detail Select 'C001','BT000061','COM0008','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000061','COM0022','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000061','COM0004','BTAR03'

Insert Into Item_BankToken_Detail Select 'C001','BT000061','COM0031','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000061','COM0040','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000055','COM0007','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000055','COM0005','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000055','COM0006','BTAR04'

Insert Into Item_BankToken_Detail Select 'C001','BT000055','COM0027','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000055','COM0009','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000055','COM0038','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000055','COM0024','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000055','COM0003','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000055','COM0036','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000107','COM0032','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000107','COM0021','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000107','COM0020','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000107','COM0018','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000107','COM0019','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000107','COM0014','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000117','COM0035','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000124','COM0042','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000069','COM0039','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000069','COM0016','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000139','COM0024','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000144','COM0047','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000156','COM0015','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000156','COM0002','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000165','COM0027','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000046','COM0024','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000017','COM0020','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000031','COM0034','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000010','COM0014','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000039','COM0007','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000043','COM0018','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000062','COM0015','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000062','COM0001','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000062','COM0029','BTAR03'

Insert Into Item_BankToken_Detail Select 'C001','BT000062','COM0004','BTAR03'

Insert Into Item_BankToken_Detail Select 'C001','BT000062','COM0031','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000062','COM0040','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000081','COM0027','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000081','COM0009','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000081','COM0038','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000081','COM0024','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000081','COM0003','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000109','COM0032','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000109','COM0021','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000109','COM0020','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000109','COM0018','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000109','COM0019','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000109','COM0014','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000116','COM0035','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000070','COM0039','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000070','COM0016','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000133','COM0003','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000135','COM0003','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000138','COM0009','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000072','COM0015','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000072','COM0004','BTAR03'

Insert Into Item_BankToken_Detail Select 'C001','BT000072','COM0031','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000072','COM0040','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000057','COM0007','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000057','COM0005','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000057','COM0006','BTAR03'

Insert Into Item_BankToken_Detail Select 'C001','BT000057','COM0027','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000057','COM0009','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000057','COM0003','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000150','COM0002','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000142','COM0038','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000005','COM0010','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000005','COM0044','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000005','COM0013','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000005','COM0028','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000005','COM0043','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000007','COM0011','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000015','COM0017','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000026','COM0026','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000022','COM0025','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000034','COM0036','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000048','COM0028','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000063','COM0037','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000063','COM0048','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000063','COM0041','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000063','COM0012','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000063','COM0029','BTAR03'

Insert Into Item_BankToken_Detail Select 'C001','BT000063','COM0008','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000089','COM0036','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000151','COM0002','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000151','COM0030','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000152','COM0030','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000152','COM0002','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000006','COM0011','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000013','COM0017','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000027','COM0026','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000021','COM0025','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000035','COM0036','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000049','COM0028','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000064','COM0037','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000064','COM0048','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000064','COM0041','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000064','COM0012','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000064','COM0029','BTAR03'

Insert Into Item_BankToken_Detail Select 'C001','BT000064','COM0008','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000064','COM0022','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000083','COM0036','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000164','COM0007','BTAR05'

Insert Into Item_BankToken_Detail Select 'C001','BT000002','COM0021','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000003','COM0032','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000004','COM0032','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000001','COM0019','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000029','COM0034','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000024','COM0026','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000065','COM0015','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000065','COM0037','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000065','COM0048','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000065','COM0001','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000065','COM0041','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000065','COM0012','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000065','COM0029','BTAR03'

Insert Into Item_BankToken_Detail Select 'C001','BT000065','COM0008','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000065','COM0022','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000065','COM0004','BTAR03'

Insert Into Item_BankToken_Detail Select 'C001','BT000065','COM0031','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000065','COM0040','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000052','COM0007','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000052','COM0005','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000052','COM0006','BTAR04'

Insert Into Item_BankToken_Detail Select 'C001','BT000052','COM0027','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000052','COM0009','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000052','COM0038','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000052','COM0024','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000052','COM0003','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000052','COM0036','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000111','COM0032','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000111','COM0021','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000111','COM0020','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000111','COM0018','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000111','COM0019','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000111','COM0014','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000118','COM0035','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000045','COM0024','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000032','COM0034','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000012','COM0014','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000042','COM0018','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000106','COM0032','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000106','COM0021','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000106','COM0020','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000106','COM0018','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000106','COM0019','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000106','COM0014','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000113','COM0035','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000020','COM0023','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000103','COM0045','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000103','COM0033','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000130','COM0046','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000018','COM0023','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000100','COM0045','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000100','COM0033','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000129','COM0046','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000019','COM0023','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000098','COM0045','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000098','COM0033','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000127','COM0046','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000136','COM0007','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000071','COM0015','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000071','COM0001','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000071','COM0004','BTAR03'

Insert Into Item_BankToken_Detail Select 'C001','BT000071','COM0031','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000071','COM0040','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000056','COM0007','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000056','COM0005','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000056','COM0006','BTAR03'

Insert Into Item_BankToken_Detail Select 'C001','BT000056','COM0027','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000056','COM0009','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000056','COM0003','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000068','COM0039','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000068','COM0016','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000149','COM0002','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000092','COM0015','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000058','COM0007','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000058','COM0005','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000058','COM0006','BTAR04'

Insert Into Item_BankToken_Detail Select 'C001','BT000058','COM0009','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000058','COM0038','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000058','COM0024','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000058','COM0003','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000112','COM0032','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000112','COM0021','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000112','COM0020','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000112','COM0018','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000112','COM0019','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000112','COM0014','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000146','COM0002','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000105','COM0045','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000105','COM0033','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000131','COM0046','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000125','COM0046','BTAR04'



INSERT INTO Temp_handover Select 'BR0001','','CORSECTOKEN','BT-29','20-Nov-2013','12-Dec-2013','12-Dec-2013','Bank Token','BT000001','','I',''
INSERT INTO Temp_handover Select 'BR0002','','CORSECTOKEN','BT-29','20-Nov-2013','12-Dec-2013','12-Dec-2013','Bank Token','BT000002','','I',''
INSERT INTO Temp_handover Select 'BR0003','','CORSECTOKEN','BT-29','20-Nov-2013','12-Dec-2013','12-Dec-2013','Bank Token','BT000003','','I',''
INSERT INTO Temp_handover Select 'BR0004','','CORSECTOKEN','BT-29','20-Nov-2013','12-Dec-2013','12-Dec-2013','Bank Token','BT000004','','I',''
INSERT INTO Temp_handover Select 'BR0005','','CORSECTOKEN','BT-28','10-Nov-2011','10-Nov-2011','10-Nov-2011','Bank Token','BT000005','Same token can view Easway Trade, Unity Capital, Four Seasons, Mapletree, Tesco, Wingman, Quesico,  Orenski Bank Balance','I',''
INSERT INTO Temp_handover Select 'BR0006','','CORSECTOKEN','BT-24','29-Nov-2013','12-Jan-2014','12-Jan-2014','Bank Token','BT000006','','I',''
INSERT INTO Temp_handover Select 'BR0007','','CORSECTOKEN','BT-28','29-Nov-2013','14-Jan-2014','14-Jan-2014','Bank Token','BT000007','','I',''
INSERT INTO Temp_handover Select 'BR0008','','CORSECTOKEN','BT-01','29-Nov-2013','14-Jan-2014','14-Jan-2014','Bank Token','BT000008','','I',''
INSERT INTO Temp_handover Select 'BR0009','','CORSECTOKEN','BT-28','10-Nov-2011','10-Nov-2011','10-Nov-2011','Bank Token','BT000005','Same token can view Easway Trade, Unity Capital, Four Seasons, Mapletree, Tesco, Wingman, Quesico,  Orenski Bank Balance','I',''
INSERT INTO Temp_handover Select 'BR0010','','CORSECTOKEN','BT-06','28-Mar-2014','14-May-2014','14-May-2014','Bank Token','BT000010','','I',''
INSERT INTO Temp_handover Select 'BR0011','','CORSECTOKEN','BT-01','28-Mar-2014','20-May-2014','20-May-2014','Bank Token','BT000011','','I',''
INSERT INTO Temp_handover Select 'BR0012','','CORSECTOKEN','BT-26','28-Mar-2014','04-Jun-2014','04-Jun-2014','Bank Token','BT000012','','I',''
INSERT INTO Temp_handover Select 'BR0013','','CORSECTOKEN','BT-24','29-Nov-2013','17-Jan-2014','17-Jan-2014','Bank Token','BT000013','','I',''
INSERT INTO Temp_handover Select 'BR0014','','CORSECTOKEN','BT-01','29-Nov-2013','17-Jan-2014','17-Jan-2014','Bank Token','BT000014','','I',''
INSERT INTO Temp_handover Select 'BR0015','','CORSECTOKEN','BT-28','29-Nov-2013','17-Jan-2014','17-Jan-2014','Bank Token','BT000015','','I',''
INSERT INTO Temp_handover Select 'BR0016','','CORSECTOKEN','BT-01','16-Jul-2012','11-Jul-2012','11-Jul-2012','Bank Token','BT000016','','I',''
INSERT INTO Temp_handover Select 'BR0017','','CORSECTOKEN','BT-06','16-Jul-2012','16-Jul-2012','16-Jul-2012','Bank Token','BT000017','','I',''
INSERT INTO Temp_handover Select 'BR0018','','CORSECTOKEN','VI-01','24-Sep-2012','24-Sep-2012','24-Sep-2012','Bank Token','BT000018','','I',''
INSERT INTO Temp_handover Select 'BR0019','','CORSECTOKEN','WI-07','24-Sep-2012','24-Sep-2012','24-Sep-2012','Bank Token','BT000019','','I',''
INSERT INTO Temp_handover Select 'BR0020','','CORSECTOKEN','NJ-28','07-May-2014','18-Jun-2014','18-Jun-2014','Bank Token','BT000020','','I',''
INSERT INTO Temp_handover Select 'BR0021','','CORSECTOKEN','BT-24','16-Jan-2014','03-Mar-2014','03-Mar-2014','Bank Token','BT000021','','I',''
INSERT INTO Temp_handover Select 'BR0022','','CORSECTOKEN','BT-28','16-Jan-2014','03-Mar-2014','03-Mar-2014','Bank Token','BT000022','','I',''
INSERT INTO Temp_handover Select 'BR0023','','CORSECTOKEN','BT-01','15-Jan-2014','03-Mar-2014','03-Mar-2014','Bank Token','BT000023','','I',''
INSERT INTO Temp_handover Select 'BR0024','','CORSECTOKEN','BT-29','18-Nov-2013','02-Dec-2013','02-Dec-2013','Bank Token','BT000024','','I',''
INSERT INTO Temp_handover Select 'BR0025','','CORSECTOKEN','BT-01','18-Nov-2013','02-Dec-2013','02-Dec-2013','Bank Token','BT000025','','I',''
INSERT INTO Temp_handover Select 'BR0026','','CORSECTOKEN','BT-28','18-Nov-2013','02-Dec-2013','02-Dec-2013','Bank Token','BT000026','','I',''
INSERT INTO Temp_handover Select 'BR0027','','CORSECTOKEN','BT-24','18-Nov-2013','02-Dec-2013','02-Dec-2013','Bank Token','BT000027','','I',''
INSERT INTO Temp_handover Select 'BR0028','','CORSECTOKEN','BT-28','10-Nov-2011','10-Nov-2011','10-Nov-2011','Bank Token','BT000005','Same token can view Easway Trade, Unity Capital, Four Seasons, Mapletree, Tesco, Wingman, Quesico,  Orenski Bank Balance','I',''
INSERT INTO Temp_handover Select 'BR0029','','CORSECTOKEN','BT-29','11-Oct-2013','02-Dec-2013','02-Dec-2013','Bank Token','BT000029','','I',''
INSERT INTO Temp_handover Select 'BR0030','','CORSECTOKEN','BT-01','11-Oct-2013','02-Dec-2013','02-Dec-2013','Bank Token','BT000030','','I',''
INSERT INTO Temp_handover Select 'BR0031','','CORSECTOKEN','BT-06','11-Oct-2013','02-Dec-2013','02-Dec-2013','Bank Token','BT000031','','I',''
INSERT INTO Temp_handover Select 'BR0032','','CORSECTOKEN','BT-26','11-Oct-2013','02-Dec-2013','02-Dec-2013','Bank Token','BT000032','','I',''
INSERT INTO Temp_handover Select 'BR0033','','CORSECTOKEN','BT-01','04-Jun-2014','24-Jun-2014','24-Jun-2014','Bank Token','BT000033','','I',''
INSERT INTO Temp_handover Select 'BR0034','','CORSECTOKEN','BT-28','04-Jun-2014','29-Jul-2014','29-Jul-2014','Bank Token','BT000034','','I',''
INSERT INTO Temp_handover Select 'BR0035','','CORSECTOKEN','BT-24','04-Jun-2014','23-Jul-2014','23-Jul-2014','Bank Token','BT000035','','I',''
INSERT INTO Temp_handover Select 'BR0036','','CORSECTOKEN','BT-28','10-Nov-2011','10-Nov-2011','10-Nov-2011','Bank Token','BT000005','Same token can view Easway Trade, Unity Capital, Four Seasons, Mapletree, Tesco, Wingman, Quesico,  Orenski Bank Balance','I',''
INSERT INTO Temp_handover Select 'BR0037','','CORSECTOKEN','BT-28','10-Nov-2011','10-Nov-2011','10-Nov-2011','Bank Token','BT000005','Same token can view Easway Trade, Unity Capital, Four Seasons, Mapletree, Tesco, Wingman, Quesico,  Orenski Bank Balance','I',''
INSERT INTO Temp_handover Select 'BR0038','','CORSECTOKEN','BT-01','23-Jun-2011','23-Jun-2011','23-Jun-2011','Bank Token','BT000038','','I',''
INSERT INTO Temp_handover Select 'BR0039','','CORSECTOKEN','BT-06','23-Jun-2011','23-Jun-2011','23-Jun-2011','Bank Token','BT000039','','I',''
INSERT INTO Temp_handover Select 'BR0040','','CORSECTOKEN','ICOF-003','20-Nov-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000040','Same Token can view ICOF SG, ICOF SC, Besdale SG, Jewel Star bank balance','I',''
INSERT INTO Temp_handover Select 'BR0041','','CORSECTOKEN','BT-01','02-Aug-2013','12-Sep-2013','12-Sep-2013','Bank Token','BT000041','','I',''
INSERT INTO Temp_handover Select 'BR0042','','CORSECTOKEN','BT-26','02-Aug-2013','10-Sep-2013','10-Sep-2013','Bank Token','BT000042','','I',''
INSERT INTO Temp_handover Select 'BR0043','','CORSECTOKEN','BT-06','05-Aug-2013','30-Sep-2013','30-Sep-2013','Bank Token','BT000043','','I',''
INSERT INTO Temp_handover Select 'BR0044','','CORSECTOKEN','ICOF-003','20-Nov-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000040','Same Token can view ICOF SG, ICOF SC, Besdale SG, Jewel Star bank balance','I',''
INSERT INTO Temp_handover Select 'BR0045','','CORSECTOKEN','BT-26','16-Apr-2014','18-Jun-2014','18-Jun-2014','Bank Token','BT000045','','I',''
INSERT INTO Temp_handover Select 'BR0046','','CORSECTOKEN','BT-06','16-Apr-2014','18-Jun-2014','18-Jun-2014','Bank Token','BT000046','','I',''
INSERT INTO Temp_handover Select 'BR0047','','CORSECTOKEN','BT-01','16-Apr-2014','31-Jul-2014','31-Jul-2014','Bank Token','BT000047','','I',''
INSERT INTO Temp_handover Select 'BR0048','','CORSECTOKEN','BT-28','02-Aug-2013','27-Aug-2013','27-Aug-2013','Bank Token','BT000048','','I',''
INSERT INTO Temp_handover Select 'BR0049','','CORSECTOKEN','BT-24','02-Aug-2013','27-Aug-2013','27-Aug-2013','Bank Token','BT000049','','I',''
INSERT INTO Temp_handover Select 'BR0050','','CORSECTOKEN','BT-01','02-Aug-2013','12-Sep-2013','12-Sep-2013','Bank Token','BT000050','','I',''
INSERT INTO Temp_handover Select 'BR0051','','CORSECTOKEN','ICOF-041','19-Aug-2013','19-Aug-2013','19-Aug-2013','Bank Token','BT000051','','I',''
INSERT INTO Temp_handover Select 'BR0052','','CORSECTOKEN','BT-29','16-Sep-2013','17-Sep-2013','17-Sep-2013','Bank Token','BT000052','','I',''
INSERT INTO Temp_handover Select 'BR0053','','CORSECTOKEN','ICOF-003','09-Mar-2012','09-Mar-2012','09-Mar-2012','Bank Token','BT000053','User Name: nsm_bt','I',''
INSERT INTO Temp_handover Select 'BR0054','','CORSECTOKEN','ICOF-003','20-Nov-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000053','User Name: nsm_bt','I',''
INSERT INTO Temp_handover Select 'BR0055','','CORSECTOKEN','ICOF-003','09-Mar-2012','09-Mar-2012','09-Mar-2012','Bank Token','BT000054','User Name: sam_bt','I',''
INSERT INTO Temp_handover Select 'BR0056','','CORSECTOKEN','ICOF-003','20-Nov-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000054','User Name: sam_bt','I',''
INSERT INTO Temp_handover Select 'BR0057','','CORSECTOKEN','BT-01','09-Mar-2012','12-Mar-2012','12-Mar-2012','Bank Token','BT000055','','I',''
INSERT INTO Temp_handover Select 'BR0058','','CORSECTOKEN','BT-01','20-Oct-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000055','','I',''
INSERT INTO Temp_handover Select 'BR0059','','CORSECTOKEN','BT-31','21-Jan-2014','20-May-2014','20-May-2014','Bank Token','BT000056','','I',''
INSERT INTO Temp_handover Select 'BR0060','','CORSECTOKEN','BT-31','21-Feb-2012','17-May-2012','17-May-2012','Bank Token','BT000057','','I',''
INSERT INTO Temp_handover Select 'BR0061','','CORSECTOKEN','BT-31','24-Oct-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000057','','I',''
INSERT INTO Temp_handover Select 'BR0062','','CORSECTOKEN','ICOF-001','19-Aug-2013','19-Aug-2013','19-Aug-2013','Bank Token','BT000058','','I',''
INSERT INTO Temp_handover Select 'BR0063','','CORSECTOKEN','ICOF-003','21-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000059','User Name: sam_gg','I',''
INSERT INTO Temp_handover Select 'BR0064','','CORSECTOKEN','ICOF-003','21-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000060','User Name: nsm_gg','I',''
INSERT INTO Temp_handover Select 'BR0065','','CORSECTOKEN','BT-01','21-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000061','','I',''
INSERT INTO Temp_handover Select 'BR0066','','CORSECTOKEN','BT-06','21-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000062','','I',''
INSERT INTO Temp_handover Select 'BR0067','','CORSECTOKEN','BT-28','02-Nov-2011','02-Nov-2011','02-Nov-2011','Bank Token','BT000063','','I',''
INSERT INTO Temp_handover Select 'BR0068','','CORSECTOKEN','BT-28','21-Feb-2012','04-May-2012','04-May-2012','Bank Token','BT000063','','I',''
INSERT INTO Temp_handover Select 'BR0069','','CORSECTOKEN','BT-24','09-Jul-2012','13-Sep-2012','13-Sep-2012','Bank Token','BT000064','','I',''
INSERT INTO Temp_handover Select 'BR0070','','CORSECTOKEN','BT-29','16-Sep-2013','17-Sep-2013','17-Sep-2013','Bank Token','BT000065','','I',''
INSERT INTO Temp_handover Select 'BR0071','','CORSECTOKEN','ICOF-003','31-Jan-2012','02-Feb-2012','02-Feb-2012','Bank Token','BT000066','User Name: nsm_ge','I',''
INSERT INTO Temp_handover Select 'BR0072','','CORSECTOKEN','ICOF-003','31-Jan-2012','02-Feb-2012','02-Feb-2012','Bank Token','BT000067','User Name: sam_ge','I',''
INSERT INTO Temp_handover Select 'BR0073','','CORSECTOKEN','BT-31','26-Apr-2013','20-Aug-2013','20-Aug-2013','Bank Token','BT000068','','I',''
INSERT INTO Temp_handover Select 'BR0074','','CORSECTOKEN','BT-01','31-Jan-2012','31-Jan-2012','31-Jan-2012','Bank Token','BT000069','','I',''
INSERT INTO Temp_handover Select 'BR0075','','CORSECTOKEN','BT-06','31-Jan-2012','31-Jan-2012','31-Jan-2012','Bank Token','BT000070','','I',''
INSERT INTO Temp_handover Select 'BR0076','','CORSECTOKEN','BT-31','26-Apr-2013','20-Aug-2013','20-Aug-2013','Bank Token','BT000071','','I',''
INSERT INTO Temp_handover Select 'BR0077','','CORSECTOKEN','BT-31','09-Jul-2013','19-Aug-2013','19-Aug-2013','Bank Token','BT000072','','I',''
INSERT INTO Temp_handover Select 'BR0078','','CORSECTOKEN','ICOF-003','21-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000059','User Name: sam_gg','I',''
INSERT INTO Temp_handover Select 'BR0079','','CORSECTOKEN','ICOF-003','21-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000060','User Name: nsm_gg','I',''
INSERT INTO Temp_handover Select 'BR0080','','CORSECTOKEN','BT-01','21-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000061','','I',''
INSERT INTO Temp_handover Select 'BR0081','','CORSECTOKEN','BT-06','21-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000062','','I',''
INSERT INTO Temp_handover Select 'BR0082','','CORSECTOKEN','BT-28','21-Feb-2012','04-May-2012','04-May-2012','Bank Token','BT000063','','I',''
INSERT INTO Temp_handover Select 'BR0083','','CORSECTOKEN','BT-24','09-Jul-2012','13-Sep-2012','13-Sep-2012','Bank Token','BT000064','','I',''
INSERT INTO Temp_handover Select 'BR0084','','CORSECTOKEN','BT-29','16-Sep-2013','17-Sep-2013','17-Sep-2013','Bank Token','BT000065','','I',''
INSERT INTO Temp_handover Select 'BR0085','','CORSECTOKEN','ICOF-041','20-Jun-2014','11-Aug-2014','11-Aug-2014','Bank Token','BT000051','','I',''
INSERT INTO Temp_handover Select 'BR0086','','CORSECTOKEN','BT-06','09-Jul-2013','20-Aug-2013','20-Aug-2013','Bank Token','BT000081','','I',''
INSERT INTO Temp_handover Select 'BR0087','','CORSECTOKEN','BT-29','16-Sep-2013','17-Sep-2013','17-Sep-2013','Bank Token','BT000052','','I',''
INSERT INTO Temp_handover Select 'BR0088','','CORSECTOKEN','BT-29','20-Jun-2014','11-Aug-2014','11-Aug-2014','Bank Token','BT000052','','I',''
INSERT INTO Temp_handover Select 'BR0089','','CORSECTOKEN','BT-24','04-Jun-2014','05-Sep-2014','05-Sep-2014','Bank Token','BT000083','','I',''
INSERT INTO Temp_handover Select 'BR0090','','CORSECTOKEN','ICOF-003','09-Mar-2012','09-Mar-2012','09-Mar-2012','Bank Token','BT000053','User Name: nsm_bt','I',''
INSERT INTO Temp_handover Select 'BR0091','','CORSECTOKEN','ICOF-003','20-Nov-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000053','User Name: nsm_bt','I',''
INSERT INTO Temp_handover Select 'BR0092','','CORSECTOKEN','ICOF-003','19-Aug-2013','19-Aug-2013','19-Aug-2013','Bank Token','BT000053','User Name: nsm_bt','I',''
INSERT INTO Temp_handover Select 'BR0093','','CORSECTOKEN','ICOF-003','09-Mar-2012','09-Mar-2012','09-Mar-2012','Bank Token','BT000054','User Name: sam_bt','I',''
INSERT INTO Temp_handover Select 'BR0094','','CORSECTOKEN','ICOF-003','20-Nov-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000054','User Name: sam_bt','I',''
INSERT INTO Temp_handover Select 'BR0095','','CORSECTOKEN','ICOF-003','19-Aug-2013','19-Aug-2013','19-Aug-2013','Bank Token','BT000054','User Name: sam_bt','I',''
INSERT INTO Temp_handover Select 'BR0096','','CORSECTOKEN','ICOF-003','11-Aug-2014','11-Aug-2014','11-Aug-2014','Bank Token','BT000054','User Name: sam_bt','I',''
INSERT INTO Temp_handover Select 'BR0097','','CORSECTOKEN','BT-01','09-Mar-2012','12-Mar-2012','12-Mar-2012','Bank Token','BT000055','','I',''
INSERT INTO Temp_handover Select 'BR0098','','CORSECTOKEN','BT-01','20-Oct-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000055','','I',''
INSERT INTO Temp_handover Select 'BR0099','','CORSECTOKEN','BT-01','09-Jul-2013','19-Aug-2013','19-Aug-2013','Bank Token','BT000055','','I',''
INSERT INTO Temp_handover Select 'BR0100','','CORSECTOKEN','BT-01','04-Jun-2014','11-Aug-2014','11-Aug-2014','Bank Token','BT000055','','I',''
INSERT INTO Temp_handover Select 'BR0101','','CORSECTOKEN','BT-31','21-Jan-2014','20-May-2014','20-May-2014','Bank Token','BT000056','','I',''
INSERT INTO Temp_handover Select 'BR0102','','CORSECTOKEN','BT-31','21-Feb-2012','17-May-2012','17-May-2012','Bank Token','BT000057','','I',''
INSERT INTO Temp_handover Select 'BR0103','','CORSECTOKEN','BT-31','24-Oct-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000057','','I',''
INSERT INTO Temp_handover Select 'BR0104','','CORSECTOKEN','BT-31','09-Jul-2013','19-Aug-2013','19-Aug-2013','Bank Token','BT000057','','I',''
INSERT INTO Temp_handover Select 'BR0105','','CORSECTOKEN','BT-28','04-Jun-2014','03-Sep-2014','03-Sep-2014','Bank Token','BT000089','','I',''
INSERT INTO Temp_handover Select 'BR0106','','CORSECTOKEN','ICOF-001','19-Aug-2013','19-Aug-2013','19-Aug-2013','Bank Token','BT000058','','I',''
INSERT INTO Temp_handover Select 'BR0107','','CORSECTOKEN','BT-31','26-Apr-2013','20-Aug-2013','20-Aug-2013','Bank Token','BT000071','','I',''
INSERT INTO Temp_handover Select 'BR0108','','CORSECTOKEN','ICOF-001','27-Jun-2013','27-Jun-2013','27-Jun-2013','Bank Token','BT000092','','I',''
INSERT INTO Temp_handover Select 'BR0109','','CORSECTOKEN','ICOF-041','27-Jun-2013','27-Jun-2013','27-Jun-2013','Bank Token','BT000093','','I',''
INSERT INTO Temp_handover Select 'BR0110','','CORSECTOKEN','BT-31','21-Feb-2012','22-May-2012','22-May-2012','Bank Token','BT000072','','I',''
INSERT INTO Temp_handover Select 'BR0111','','CORSECTOKEN','BT-31','09-Jul-2013','19-Aug-2013','19-Aug-2013','Bank Token','BT000072','','I',''
INSERT INTO Temp_handover Select 'BR0112','','CORSECTOKEN','ICOF-003','21-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000059','User Name: sam_gg','I',''
INSERT INTO Temp_handover Select 'BR0113','','CORSECTOKEN','ICOF-003','21-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000060','User Name: nsm_gg','I',''
INSERT INTO Temp_handover Select 'BR0114','','CORSECTOKEN','BT-01','21-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000061','','I',''
INSERT INTO Temp_handover Select 'BR0115','','CORSECTOKEN','BT-01','19-Apr-2012','20-Apr-2012','20-Apr-2012','Bank Token','BT000061','','I',''
INSERT INTO Temp_handover Select 'BR0116','','CORSECTOKEN','WI-07','21-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000098','','I',''
INSERT INTO Temp_handover Select 'BR0117','','CORSECTOKEN','WI-07','14-Nov-2011','30-Nov-2011','30-Nov-2011','Bank Token','BT000098','','I',''
INSERT INTO Temp_handover Select 'BR0118','','CORSECTOKEN','BT-06','21-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000062','','I',''
INSERT INTO Temp_handover Select 'BR0119','','CORSECTOKEN','VI-01','28-Aug-2013','30-Aug-2013','30-Aug-2013','Bank Token','BT000100','','I',''
INSERT INTO Temp_handover Select 'BR0120','','CORSECTOKEN','BT-28','21-Feb-2012','04-May-2012','04-May-2012','Bank Token','BT000063','','I',''
INSERT INTO Temp_handover Select 'BR0121','','CORSECTOKEN','BT-28','19-Apr-2012','20-Apr-2012','20-Apr-2012','Bank Token','BT000063','','I',''
INSERT INTO Temp_handover Select 'BR0122','','CORSECTOKEN','BT-24','09-Jul-2012','13-Sep-2012','13-Sep-2012','Bank Token','BT000064','','I',''
INSERT INTO Temp_handover Select 'BR0123','','CORSECTOKEN','NJ-28','28-Aug-2013','13-Sep-2013','13-Sep-2013','Bank Token','BT000103','','I',''
INSERT INTO Temp_handover Select 'BR0124','','CORSECTOKEN','BT-29','16-Sep-2013','17-Sep-2013','17-Sep-2013','Bank Token','BT000065','','I',''
INSERT INTO Temp_handover Select 'BR0125','','CORSECTOKEN','ICOF-306','03-Jul-2014','10-Jul-2014','10-Jul-2014','Bank Token','BT000105','','I',''
INSERT INTO Temp_handover Select 'BR0126','','CORSECTOKEN','BT-26','25-Apr-2013','20-Aug-2013','20-Aug-2013','Bank Token','BT000106','','I',''
INSERT INTO Temp_handover Select 'BR0127','','CORSECTOKEN','BT-26','02-Aug-2013','11-Oct-2013','11-Oct-2013','Bank Token','BT000106','','I',''
INSERT INTO Temp_handover Select 'BR0128','','CORSECTOKEN','BT-26','05-Nov-2013','05-Nov-2013','05-Nov-2013','Bank Token','BT000106','','I',''
INSERT INTO Temp_handover Select 'BR0129','','CORSECTOKEN','BT-26','04-Jun-2014','17-Jul-2014','17-Jul-2014','Bank Token','BT000106','','I',''
INSERT INTO Temp_handover Select 'BR0130','','CORSECTOKEN','BT-01','20-Feb-2012','20-Feb-2012','20-Feb-2012','Bank Token','BT000107','','I',''
INSERT INTO Temp_handover Select 'BR0131','','CORSECTOKEN','BT-01','02-Aug-2013','11-Oct-2013','11-Oct-2013','Bank Token','BT000107','','I',''
INSERT INTO Temp_handover Select 'BR0132','','CORSECTOKEN','BT-01','05-Nov-2013','05-Nov-2013','05-Nov-2013','Bank Token','BT000107','','I',''
INSERT INTO Temp_handover Select 'BR0133','','CORSECTOKEN','BT-01','04-Jun-2014','17-Jul-2014','17-Jul-2014','Bank Token','BT000107','','I',''
INSERT INTO Temp_handover Select 'BR0134','','CORSECTOKEN','ICOF-003','20-Feb-2012','20-Feb-2012','20-Feb-2012','Bank Token','BT000108','User Name: nsm_minetta','I',''
INSERT INTO Temp_handover Select 'BR0135','','CORSECTOKEN','ICOF-003','11-Oct-2013','11-Oct-2013','11-Oct-2013','Bank Token','BT000108','User Name: nsm_minetta','I',''
INSERT INTO Temp_handover Select 'BR0136','','CORSECTOKEN','ICOF-003','01-Nov-2013','05-Nov-2013','05-Nov-2013','Bank Token','BT000108','User Name: nsm_minetta','I',''
INSERT INTO Temp_handover Select 'BR0137','','CORSECTOKEN','ICOF-003','04-Jun-2014','17-Jul-2014','17-Jul-2014','Bank Token','BT000108','User Name: nsm_minetta','I',''
INSERT INTO Temp_handover Select 'BR0138','','CORSECTOKEN','BT-06','20-Feb-2012','20-Feb-2012','20-Feb-2012','Bank Token','BT000109','','I',''
INSERT INTO Temp_handover Select 'BR0139','','CORSECTOKEN','BT-06','02-Aug-2013','11-Oct-2013','11-Oct-2013','Bank Token','BT000109','','I',''
INSERT INTO Temp_handover Select 'BR0140','','CORSECTOKEN','BT-06','05-Nov-2013','05-Nov-2013','05-Nov-2013','Bank Token','BT000109','','I',''
INSERT INTO Temp_handover Select 'BR0141','','CORSECTOKEN','BT-06','04-Jun-2014','17-Jul-2014','17-Jul-2014','Bank Token','BT000109','','I',''
INSERT INTO Temp_handover Select 'BR0142','','CORSECTOKEN','ICOF-041','20-Feb-2012','20-Feb-2012','20-Feb-2012','Bank Token','BT000110','','I',''
INSERT INTO Temp_handover Select 'BR0143','','CORSECTOKEN','ICOF-041','11-Oct-2013','11-Oct-2013','11-Oct-2013','Bank Token','BT000110','','I',''
INSERT INTO Temp_handover Select 'BR0144','','CORSECTOKEN','ICOF-041','01-Nov-2013','05-Nov-2013','05-Nov-2013','Bank Token','BT000110','','I',''
INSERT INTO Temp_handover Select 'BR0145','','CORSECTOKEN','ICOF-041','04-Jun-2014','17-Jul-2014','17-Jul-2014','Bank Token','BT000110','','I',''
INSERT INTO Temp_handover Select 'BR0146','','CORSECTOKEN','BT-29','16-Sep-2013','14-Oct-2013','14-Oct-2013','Bank Token','BT000111','','I',''
INSERT INTO Temp_handover Select 'BR0147','','CORSECTOKEN','BT-29','01-Nov-2013','05-Nov-2013','05-Nov-2013','Bank Token','BT000111','','I',''
INSERT INTO Temp_handover Select 'BR0148','','CORSECTOKEN','BT-29','04-Jun-2014','17-Jul-2014','17-Jul-2014','Bank Token','BT000111','','I',''
INSERT INTO Temp_handover Select 'BR0149','','CORSECTOKEN','ICOF-001','20-Feb-2012','20-Feb-2012','20-Feb-2012','Bank Token','BT000112','','I',''
INSERT INTO Temp_handover Select 'BR0150','','CORSECTOKEN','ICOF-001','01-Nov-2013','05-Nov-2013','05-Nov-2013','Bank Token','BT000112','','I',''
INSERT INTO Temp_handover Select 'BR0151','','CORSECTOKEN','ICOF-001','05-Nov-2013','05-Nov-2013','05-Nov-2013','Bank Token','BT000112','','I',''
INSERT INTO Temp_handover Select 'BR0152','','CORSECTOKEN','ICOF-001','04-Jun-2014','17-Jul-2014','17-Jul-2014','Bank Token','BT000112','','I',''
INSERT INTO Temp_handover Select 'BR0153','','CORSECTOKEN','BT-26','11-Oct-2013','08-Nov-2013','08-Nov-2013','Bank Token','BT000113','','I',''
INSERT INTO Temp_handover Select 'BR0154','','CORSECTOKEN','ICOF-003','01-Oct-2013','25-Oct-2013','25-Oct-2013','Bank Token','BT000114','User Name: nsm_OL','I',''
INSERT INTO Temp_handover Select 'BR0155','','CORSECTOKEN','ICOF-041','01-Oct-2013','25-Oct-2013','25-Oct-2013','Bank Token','BT000115','','I',''
INSERT INTO Temp_handover Select 'BR0156','','CORSECTOKEN','BT-06','11-Oct-2013','08-Nov-2013','08-Nov-2013','Bank Token','BT000116','','I',''
INSERT INTO Temp_handover Select 'BR0157','','CORSECTOKEN','BT-01','11-Oct-2013','08-Nov-2013','08-Nov-2013','Bank Token','BT000117','','I',''
INSERT INTO Temp_handover Select 'BR0158','','CORSECTOKEN','BT-29','11-Oct-2013','17-Dec-2013','17-Dec-2013','Bank Token','BT000118','','I',''
INSERT INTO Temp_handover Select 'BR0159','','CORSECTOKEN','ICOF-003','31-Jan-2012','02-Feb-2012','02-Feb-2012','Bank Token','BT000066','User Name: nsm_ge','I',''
INSERT INTO Temp_handover Select 'BR0160','','CORSECTOKEN','ICOF-003','31-Jan-2012','02-Feb-2012','02-Feb-2012','Bank Token','BT000067','User Name: sam_ge','I',''
INSERT INTO Temp_handover Select 'BR0161','','CORSECTOKEN','BT-31','26-Apr-2013','20-Aug-2013','20-Aug-2013','Bank Token','BT000068','','I',''
INSERT INTO Temp_handover Select 'BR0162','','CORSECTOKEN','BT-01','31-Jan-2012','31-Jan-2012','31-Jan-2012','Bank Token','BT000069','','I',''
INSERT INTO Temp_handover Select 'BR0163','','CORSECTOKEN','BT-06','31-Jan-2012','31-Jan-2012','31-Jan-2012','Bank Token','BT000070','','I',''
INSERT INTO Temp_handover Select 'BR0164','','CORSECTOKEN','BT-01','17-Oct-2011','21-Oct-2011','21-Oct-2011','Bank Token','BT000124','','I',''
INSERT INTO Temp_handover Select 'BR0165','','CORSECTOKEN','WI-01','20-Feb-2012','20-Feb-2012','20-Feb-2012','Bank Token','BT000125','','I',''
INSERT INTO Temp_handover Select 'BR0166','','CORSECTOKEN','ICOF-041','20-Feb-2012','20-Feb-2012','20-Feb-2012','Bank Token','BT000126','','I',''
INSERT INTO Temp_handover Select 'BR0167','','CORSECTOKEN','WI-07','20-Feb-2012','20-Feb-2012','20-Feb-2012','Bank Token','BT000127','','I',''
INSERT INTO Temp_handover Select 'BR0168','','CORSECTOKEN','ICOF-003','20-Feb-2012','20-Feb-2012','20-Feb-2012','Bank Token','BT000128','User Name: nsm_wesley','I',''
INSERT INTO Temp_handover Select 'BR0169','','CORSECTOKEN','VI-01','20-Feb-2012','13-Jun-2012','13-Jun-2012','Bank Token','BT000129','','I',''
INSERT INTO Temp_handover Select 'BR0170','','CORSECTOKEN','NJ-28','28-Nov-2013','04-Dec-2013','04-Dec-2013','Bank Token','BT000130','','I',''
INSERT INTO Temp_handover Select 'BR0171','','CORSECTOKEN','ICOF-306','03-Jul-2014','10-Jul-2014','10-Jul-2014','Bank Token','BT000131','','I',''
INSERT INTO Temp_handover Select 'BR0172','','CORSECTOKEN','BT-01','14-Jun-2012','21-Jan-2013','21-Jan-2013','Bank Token','BT000132','Bank upgrade token','I',''
INSERT INTO Temp_handover Select 'BR0173','','CORSECTOKEN','BT-31','14-Jun-2012','21-Jan-2013','21-Jan-2013','Bank Token','BT000133','Bank upgrade token','I',''
INSERT INTO Temp_handover Select 'BR0174','','CORSECTOKEN','BT-01','15-Jan-2013','15-Jan-2013','15-Jan-2013','Bank Token','BT000134','Bank upgrade token','I',''
INSERT INTO Temp_handover Select 'BR0175','','CORSECTOKEN','BT-31','24-Feb-2014','19-Mar-2014','19-Mar-2014','Bank Token','BT000135','','I',''
INSERT INTO Temp_handover Select 'BR0176','','CORSECTOKEN','BT-31','15-Jan-2013','15-Jan-2013','15-Jan-2013','Bank Token','BT000136','','I',''
INSERT INTO Temp_handover Select 'BR0177','','CORSECTOKEN','BT-01','31-Jul-2012','21-Jan-2013','21-Jan-2013','Bank Token','BT000137','Bank upgrade token','I',''
INSERT INTO Temp_handover Select 'BR0178','','CORSECTOKEN','BT-31','31-Jul-2013','21-Jan-2013','21-Jan-2013','Bank Token','BT000138','Bank upgrade token','I',''
INSERT INTO Temp_handover Select 'BR0179','','CORSECTOKEN','BT-06','06-Feb-2013','18-Feb-2013','18-Feb-2013','Bank Token','BT000139','','I',''
INSERT INTO Temp_handover Select 'BR0180','','CORSECTOKEN','BT-01','12-Mar-2014','15-Apr-2014','15-Apr-2014','Bank Token','BT000140','','I',''
INSERT INTO Temp_handover Select 'BR0181','','CORSECTOKEN','ICOF-003','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000141','','I',''
INSERT INTO Temp_handover Select 'BR0182','','CORSECTOKEN','BT-28','11-Sep-2012','21-Jan-2013','21-Jan-2013','Bank Token','BT000142','Bank upgrade token','I',''
INSERT INTO Temp_handover Select 'BR0183','','CORSECTOKEN','BT-01','11-Sep-2012','21-Jan-2013','21-Jan-2013','Bank Token','BT000143','Bank upgrade token','I',''
INSERT INTO Temp_handover Select 'BR0184','','CORSECTOKEN','BT-06','05-Feb-2013','05-Feb-2013','05-Feb-2013','Bank Token','BT000144','','I',''
INSERT INTO Temp_handover Select 'BR0185','','CORSECTOKEN','BT-01','12-Mar-2014','05-May-2014','05-May-2014','Bank Token','BT000145','','I',''
INSERT INTO Temp_handover Select 'BR0186','','CORSECTOKEN','ICOF-001','20-Mar-2014','05-Sep-2014','05-Sep-2014','Bank Token','BT000146','','I',''
INSERT INTO Temp_handover Select 'BR0187','','CORSECTOKEN','ICOF-041','20-Mar-2014','05-Sep-2014','05-Sep-2014','Bank Token','BT000147','','I',''
INSERT INTO Temp_handover Select 'BR0188','','CORSECTOKEN','BT-01','10-Feb-2014','18-Aug-2014','18-Aug-2014','Bank Token','BT000148','','I',''
INSERT INTO Temp_handover Select 'BR0189','','CORSECTOKEN','BT-31','10-Feb-2014','18-Aug-2014','18-Aug-2014','Bank Token','BT000149','','I',''
INSERT INTO Temp_handover Select 'BR0190','','CORSECTOKEN','BT-31','10-Feb-2014','18-Aug-2014','18-Aug-2014','Bank Token','BT000150','','I',''
INSERT INTO Temp_handover Select 'BR0191','','CORSECTOKEN','BT-28','29-Mar-2012','29-Jun-2012','29-Jun-2012','Bank Token','BT000151','same token can view & prepare payment for Aspen (SCB UAE)','I',''
INSERT INTO Temp_handover Select 'BR0192','','CORSECTOKEN','BT-24','09-Jul-2012','10-Jul-2012','10-Jul-2012','Bank Token','BT000152','Same token can view & prepare payment for Aspen UAE a/c (SCB UAE)','I',''
INSERT INTO Temp_handover Select 'BR0193','','CORSECTOKEN','ICOF-003','29-Jun-2012','29-Jun-2012','29-Jun-2012','Bank Token','BT000153','Same token can set right and approve payment for Golden Globe (SCB SG) and Aspen (SCB UAE)','I',''
INSERT INTO Temp_handover Select 'BR0194','','CORSECTOKEN','BT-01','29-Jun-2012','29-Jun-2012','29-Jun-2012','Bank Token','BT000154','Same token can view & prepare mayment for Aspen a/c (Bank: UAE); Golden Globe (SCB SG)','I',''
INSERT INTO Temp_handover Select 'BR0195','','CORSECTOKEN','ICOF-003','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000153','Same token can set right and approve payment for Max Million (SCB HK) and Aspen (SCB UAE)','I',''
INSERT INTO Temp_handover Select 'BR0196','','CORSECTOKEN','BT-06','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000156','Same token can view & prepare payment for Aspen a/c (SCB UAE)','I',''
INSERT INTO Temp_handover Select 'BR0197','','CORSECTOKEN','BT-01','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000154','Same token can view & prepare mayment for Aspen a/c (Bank: UAE); Max Million a/c (SCB HK)','I',''
INSERT INTO Temp_handover Select 'BR0198','','CORSECTOKEN','BT-28','29-Mar-2012','29-Jun-2012','29-Jun-2012','Bank Token','BT000151','same token can view & prepare payment for Max Million (SCB HK)','I',''
INSERT INTO Temp_handover Select 'BR0199','','CORSECTOKEN','BT-24','09-Jul-2012','10-Jul-2012','10-Jul-2012','Bank Token','BT000152','Same token can view & prepare payment for  Max Million HK a/c (SCB HK)','I',''
INSERT INTO Temp_handover Select 'BR0200','','CORSECTOKEN','ICOF-003','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000153','Same token can set right and approve payment for Max Million (SCB HK) and Golden Globe (SCB SG)','I',''
INSERT INTO Temp_handover Select 'BR0201','','CORSECTOKEN','BT-06','20-Nov-2010','20-Nov-2010','20-Nov-2010','Bank Token','BT000156','Same token can view & prepare payment for Golden Globe a/c (SCB SG)','I',''
INSERT INTO Temp_handover Select 'BR0202','','CORSECTOKEN','BT-01','20-Nov-2010','20-Nov-2010','20-Nov-2010','Bank Token','BT000154','Same token can view & prepare mayment for Aspen a/c (Bank: UAE); Golden Globe a/c (SCB SG)','I',''
INSERT INTO Temp_handover Select 'BR0203','','CORSECTOKEN','BT-01','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000154','','I',''
INSERT INTO Temp_handover Select 'BR0204','','CORSECTOKEN','BT-29','01-Feb-2010','01-Feb-2010','01-Feb-2010','Bank Token','BT000164','','I',''
INSERT INTO Temp_handover Select 'BR0205','','CORSECTOKEN','BT-06','05-Oct-2012','12-Nov-2012','12-Nov-2012','Bank Token','BT000165','','I',''
INSERT INTO Temp_handover Select 'BR0206','','CORSECTOKEN','BT-01','05-Oct-2012','12-Nov-2012','12-Nov-2012','Bank Token','BT000166','','I',''
INSERT INTO Temp_handover Select 'BR0207','','CORSECTOKEN','ICOF-003','12-Nov-2012','12-Nov-2012','12-Nov-2012','Bank Token','BT000167','','I',''
INSERT INTO Temp_handover Select 'BR0208','','CORSECTOKEN','ICOF-041','12-Nov-2012','12-Nov-2012','12-Nov-2012','Bank Token','BT000168','','I',''

