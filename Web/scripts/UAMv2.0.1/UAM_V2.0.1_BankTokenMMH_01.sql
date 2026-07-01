Use UAM_Set1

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



insert into Master_BankTokenBank Select 'C001','B00001','Bank of China','','China',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00002','BNP Paribas','','Italy',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00003','BNP Paribas','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00004','BNP Paribas','','Spain',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00005','BTMU','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00006','CCB','','China',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00007','DBS','','China',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00008','DBS','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00009','Deutsche','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00010','Deutsche (Corporate)','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00011','Deutsche (Private)','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00012','HSBC ','','China',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00013','HSBC ','','India',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00014','HSBC ','','Malaysia',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00015','HSBC ','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00016','HSBC ','','UK',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00017','HSBC ','','USA',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00018','HSBC ','','Vietnam',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00019','ING','','Italy',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00020','Morgan Stanley','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00021','Natixis','','Italy',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00022','Natixis','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00023','Natixis','','Spain',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00024','OCBC','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00025','Rabobank','','Germany',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00026','Rabobank','','Netherland',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00027','Rabobank','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00028','SCB','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenBank Select 'C001','B00029','UOB','','Singapore',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()



insert into Master_BankTokenEntity Select 'C001','COM0001','CAMPA IBERIA, S.A.U.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0002','ICOF (MALAYSIA) SDN. BHD. ','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0003','ICOF AMERICA INC.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0004','ICOF EUROPE GMBH','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0005','ICOF EUROPE LTD','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0006','ICOF SHIP CHARTERING PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0007','ICOF SHIPPING PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0008','ICOF VIETNAM COMPANY LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0009','IM BIOFUEL ITALY S.r.l.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0010','IM BIOFUEL PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0011','IMBE TRADING SDN. BHD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0012','INTER-CONTINENTAL OILS & FATS PTE. LTD. ','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0013','MASCHEM B.V.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0014','MASOL CONTINENTAL BIOFUEL S.R.L.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0015','Masol S.r.l.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0016','MASTIKA BULKING SDN. BHD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0017','MAXIMUS MARINE PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0018','MUSIM MAS (DONGGUAN) OILS & FATS INDUSTRIAL CO., LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0019','MUSIM MAS (TIANJIN) OILS & FATS CO., LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0020','MUSIM MAS EUROPE PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0021','MUSIM MAS HOLDINGS PTE. LTD. ','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0022','MUSIM MAS INTERNATIONAL (NORTH ASIA) PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0023','MUSIM MAS INTERNATIONAL (SOUTH ASIA) PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0024','MUSIM MAS INTERNATIONAL CONSULTING (BEIJING) COMPANY LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0025','MUSIM MAS INTERNATIONAL PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0026','MUSIM MAS VIETNAM OILS & FATS PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0027','MUSIM MASTIKA (MALAYSIA) SDN. BHD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0028','MUSIM MASTIKA OILS & FATS (MALAYSIA) SDN. BHD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0029','NAGA OILS AND FATS PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0030','NORTH CONTINENTAL OILS & FATS VIETNAM COMPANY LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0031','SOUTH INDIA KRISHNA OIL AND FATS PRIVATE LIMITED','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0032','SOUTH INDIA OILS & FATS PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntity Select 'C001','COM0033','WEST INDIA OILS & FATS PTE. LTD.','',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()


insert into Master_BankTokenEntityGroup Select 'C001','GROUP000001','MMBJ Group','', 'B00001',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000002','IMBS Group','', 'B00002',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000003','IMBS Group','', 'B00003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000004','IMBS Group','', 'B00004',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000005','ICOF Group ','', 'B00005',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000006','MMBJ Group','', 'B00006',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000007','MMDG Group','', 'B00006',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000008','MMTJ Group','', 'B00006',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000009','MMDG Group','', 'B00007',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000010','ICOF Group ','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000011','ICOF SC Group','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000012','Maximus Group','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000013','MMH Group ','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000014','MMI Group ','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000015','MMINA Group ','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000016','MMISA Group','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000017','Naga Group','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000018','SIOF Group','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000019','WIOF Group','', 'B00008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000020','ICOF Group ','', 'B00009',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000021','ICOF Group ','', 'B00010',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000022','ICOF SC Group','', 'B00010',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000023','MMH Group ','', 'B00010',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000024','ICOF Group ','', 'B00011',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000025','ICOF SC Group','', 'B00011',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000026','Maximus Group','', 'B00011',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000027','MMH Group ','', 'B00011',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000028','MMDG Group','', 'B00012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000029','MMH Group ','', 'B00012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000030','MMTJ Group','', 'B00012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000031','SIOF Group','', 'B00013',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000032','ICOF Group ','', 'B00014',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000033','MMH Group ','', 'B00014',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000034','ICOF Group ','', 'B00015',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000035','IMBS Group','', 'B00015',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000036','MMH Group ','', 'B00015',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000037','Naga Group','', 'B00015',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000038','SIOF Group','', 'B00015',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000039','WIOF Group','', 'B00015',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000040','ICOF Group ','', 'B00016',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000041','ICOF Group ','', 'B00017',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000042','ICOF Group ','', 'B00018',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000043','MMH Group ','', 'B00018',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000044','NORTALIC Group','', 'B00018',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000045','Masol S.r.l.','', 'B00019',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000046','Masol S.r.l. Group ','', 'B00019',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000047','MCB Group','', 'B00019',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000048','ICOF Group','', 'B00020',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000049','MMH Group ','', 'B00020',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000050','IMBI Group','', 'B00021',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000051','Campa Group','', 'B00022',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000052','IMBI Group','', 'B00022',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000053','IMBS Group','', 'B00022',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000054','Campa Group','', 'B00023',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000055','ICOF Group','', 'B00024',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000056','ICOF SC Group','', 'B00024',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000057','MMH Group ','', 'B00024',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000058','ICOF Germany','', 'B00025',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000059','Maschem ','', 'B00026',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000060','Maschem Group','', 'B00026',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000061','IMBS Group','', 'B00027',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000062','ICOF Group ','', 'B00029',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000063','ICOF SC Group','', 'B00029',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000064','MMH Group ','', 'B00029',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityGroup Select 'C001','GROUP000065','ICOF Group ','', 'B00030',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()



insert into Master_BankTokenEntityDetail Select 'C001','GROUP000001','COM0024',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000002','COM0009',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000003','COM0010',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000004','COM0001',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000005','COM0012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000006','COM0019',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000007','COM0018',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000008','COM0019',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000009','COM0018',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000010','COM0012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000011','COM0006',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000012','COM0017',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000013','COM0021',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000014','COM0025',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000015','COM0022',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000016','COM0023',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000017','COM0029',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000018','COM0032',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000019','COM0033',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000020','COM0012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000021','COM0012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000022','COM0006',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000023','COM0021',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000024','COM0012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000025','COM0006',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000026','COM0017',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000027','COM0021',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000028','COM0018',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000029','COM0018',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000029','COM0019',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000030','COM0019',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000031','COM0031',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000032','COM0002',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000032','COM0003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000032','COM0011',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000032','COM0027',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000033','COM0016',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000033','COM0028',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000034','COM0006',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000034','COM0007',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000034','COM0008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000034','COM0011',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000034','COM0012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000034','COM0017',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000034','COM0020',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000035','COM0010',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000036','COM0020',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000036','COM0021',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000036','COM0022',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000036','COM0023',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000036','COM0025',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000036','COM0026',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000037','COM0029',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000038','COM0032',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000039','COM0033',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000040','COM0005',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000041','COM0003',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000042','COM0008',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000043','COM0026',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000044','COM0030',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000045','COM0015',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000046','COM0015',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000047','COM0014',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000048','COM0012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000049','COM0021',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000050','COM0009',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000051','COM0001',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000052','COM0009',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000053','COM0010',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000054','COM0001',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000055','COM0012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000056','COM0006',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000057','COM0021',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000058','COM0004',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000059','COM0013',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000060','COM0013',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000060','COM0010',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000061','COM0006',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000062','COM0012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000063','COM0006',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000064','COM0021',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Master_BankTokenEntityDetail Select 'C001','GROUP000065','COM0012',1,'A','ADMIN', GETDATE(), 'ADMIN', GETDATE()





insert into Item_BankToken_Head Select 'C001','BT000001','BT000001','GROUP000001','MMBJ Group','MMH-42','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000002','BT000002','GROUP000001','MMBJ Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000003','BT000003','GROUP000001','MMBJ Group','MMH-49','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000009','BT000009','GROUP000003','IMBS Group','MMH-50','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000010','BT000010','GROUP000003','IMBS Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000011','BT000011','GROUP000003','IMBS Group','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000012','BT000012','GROUP000003','IMBS Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000013','BT000013','GROUP000003','IMBS Group','MMH-12','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000014','BT000014','GROUP000003','IMBS Group','ICOF-001','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000015','BT000015','GROUP000003','IMBS Group','MMH-07','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000021','BT000021','GROUP000005','ICOF Group','ICOF-034','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000022','BT000022','GROUP000005','ICOF Group ','ICOF-043','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000023','BT000023','GROUP000005','ICOF Group ','ICOF-059','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000024','BT000024','GROUP000005','ICOF Group ','ICOF-085','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000025','BT000025','GROUP000005','ICOF Group ','ICOF-091','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000026','BT000026','GROUP000005','ICOF Group ','ICOF-168','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000027','BT000027','GROUP000005','ICOF Group ','ICOF-198','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000028','BT000028','GROUP000005','ICOF Group ','ICOF-095','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000029','BT000029','GROUP000005','ICOF Group','ICOF-245','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000030','BT000030','GROUP000005','ICOF Group ','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000031','BT000031','GROUP000005','ICOF Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000032','BT000032','GROUP000006','MMBJ Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000033','BT000033','GROUP000006','MMBJ Group','BOD-02','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000034','BT000034','GROUP000006','MMBJ Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000035','BT000035','GROUP000006','MMBJ Group','MMH-06','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000036','BT000036','GROUP000007','MMDG Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000037','BT000037','GROUP000007','MMDG Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000038','BT000038','GROUP000007','MMDG Group','MMH-42','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000039','BT000039','GROUP000007','MMDG Group','BOD-02','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000040','BT000040','GROUP000007','MMDG Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000041','BT000041','GROUP000007','MMDG Group','MMH-06','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000042','BT000042','GROUP000008','MMTJ Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000043','BT000043','GROUP000008','MMTJ Group','MMH-42','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000044','BT000044','GROUP000009','MMDG Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000045','BT000045','GROUP000009','MMDG Group','MMH-50','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000046','BT000046','GROUP000009','MMDG Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000047','BT000047','GROUP000009','MMDG Group','MMH-42','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000048','BT000048','GROUP000010','ICOF Group','ICOF-034','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000049','BT000049','GROUP000010','ICOF Group ','ICOF-198','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000050','BT000050','GROUP000010','ICOF Group ','ICOF-091','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000051','BT000051','GROUP000010','ICOF Group ','ICOF-043','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000052','BT000052','GROUP000011','ICOF SC Group','ICOF-043','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000053','BT000053','GROUP000011','ICOF SC Group','ICOF-168','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000054','BT000054','GROUP000011','ICOF SC Group','ICOF-198','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000055','BT000055','GROUP000011','ICOF SC Group','ICOF-091','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000056','BT000056','GROUP000011','ICOF SC Group','ICOF-034','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000057','BT000057','GROUP000012','Maximus Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000058','BT000058','GROUP000012','Maximus Group','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000059','BT000059','GROUP000012','Maximus Group','MM-08','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000060','BT000060','GROUP000013','MMH Group ','MMH-05','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000061','BT000061','GROUP000014','MMI Group ','MMH-05','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000062','BT000062','GROUP000015','MMINA Group ','MMH-12','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000063','BT000063','GROUP000016','MMISA Group','MMH-44','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000064','BT000064','GROUP000017','Naga Group','MMH-44','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000065','BT000065','GROUP000018','SIOF Group','MMH-44','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000066','BT000066','GROUP000019','WIOF Group','MMH-44','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000067','BT000067','GROUP000019','WIOF Group','MMH-26','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000068','BT000068','GROUP000020','ICOF Group ','ICOF-059','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000069','BT000069','GROUP000021','ICOF Group ','ICOF-168','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000070','BT000070','GROUP000021','ICOF Group ','ICOF-043','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000071','BT000071','GROUP000022','ICOF SC Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000072','BT000072','GROUP000022','ICOF SC Group','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000073','BT000073','GROUP000023','MMH Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000074','BT000074','GROUP000024','ICOF Group','ICOF-034','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000075','BT000075','GROUP000024','ICOF Group ','ICOF-198','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000076','BT000076','GROUP000024','ICOF Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000077','BT000077','GROUP000024','ICOF Group ','ICOF-091','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000078','BT000078','GROUP000024','ICOF Group','ICOF-245','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000079','BT000079','GROUP000025','ICOF SC Group','ICOF-168','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000080','BT000080','GROUP000025','ICOF SC Group','ICOF-235','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000081','BT000081','GROUP000026','Maximus Group','MM-11','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000082','BT000082','GROUP000026','Maximus Group','MM-08','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000083','BT000083','GROUP000026','Maximus Group','MM-14','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000084','BT000084','GROUP000027','MMH Group ','MMH-05','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000085','BT000085','GROUP000028','MMDG Group','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000086','BT000086','GROUP000029','MMH Group ','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000087','BT000087','GROUP000029','MMH Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000088','BT000088','GROUP000029','MMH Group ','ICOF-063','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000089','BT000089','GROUP000030','MMTJ Group','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000090','BT000090','GROUP000031','SIOF Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000091','BT000091','GROUP000031','SIOF Group','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000092','BT000092','GROUP000031','SIOF Group','ICOF-063','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000093','BT000093','GROUP000031','SIOF Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000094','BT000094','GROUP000032','ICOF Group ','ICOF-198','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000095','BT000095','GROUP000032','ICOF Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000096','BT000096','GROUP000032','ICOF Group ','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000097','BT000097','GROUP000032','ICOF Group ','MMH-64','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000098','BT000098','GROUP000032','ICOF Group ','ICOF-168','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000099','BT000099','GROUP000032','ICOF Group ','ICOF-043','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000100','BT000100','GROUP000032','ICOF Group ','ICOF-001','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000101','BT000101','GROUP000032','ICOF Group ','ICOF-034','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000102','BT000102','GROUP000032','ICOF Group ','ICOF-063','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000103','BT000103','GROUP000033','MMH Group ','MMH-37','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000104','BT000104','GROUP000033','MMH Group ','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000105','BT000105','GROUP000033','MMH Group ','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000106','BT000106','GROUP000033','MMH Group ','MMH-05','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000107','BT000107','GROUP000033','MMH Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000108','BT000108','GROUP000033','MMH Group ','ICOF-063','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000109','BT000109','GROUP000033','MMH Group','MMH-61','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000110','BT000110','GROUP000033','MMH group','ICOF-306','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000111','BT000111','GROUP000034','ICOF Group ','ICOF-085','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000112','BT000112','GROUP000034','ICOF Group ','ICOF-277','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000113','BT000113','GROUP000034','ICOF Group ','ICOF-095','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000114','BT000114','GROUP000034','ICOF Group ','ICOF-144','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000115','BT000115','GROUP000034','ICOF Group ','MM-11','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000116','BT000116','GROUP000034','ICOF Group ','ICOF-198','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000117','BT000117','GROUP000034','ICOF Group ','ICOF-009','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000118','BT000118','GROUP000034','ICOF Group ','ICOF-091','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000119','BT000119','GROUP000034','ICOF Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000120','BT000120','GROUP000034','ICOF Group ','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000121','BT000121','GROUP000034','ICOF Group ','MMH-50','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000122','BT000122','GROUP000034','ICOF Group ','ICOF-235','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000123','BT000123','GROUP000034','ICOF Group ','MM-14','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000124','BT000124','GROUP000034','ICOF Group ','IS-4','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000125','BT000125','GROUP000034','ICOF Group ','ICOF-168','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000126','BT000126','GROUP000034','ICOF Group ','ICOF-059','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000127','BT000127','GROUP000034','ICOF Group ','ICOF-043','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000128','BT000128','GROUP000034','ICOF Group ','ICOF-306','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000129','BT000129','GROUP000034','ICOF Group ','ICOF-001','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000130','BT000130','GROUP000034','ICOF Group ','ICOF-034','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000131','BT000131','GROUP000034','ICOF Group ','MM-08','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000132','BT000132','GROUP000034','ICOF Group ','ICOF-063','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000133','BT000133','GROUP000035','IMBS Group','MMH-41','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000134','BT000134','GROUP000035','IMBS Group','ICOF-001','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000135','BT000135','GROUP000035','IMBS Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000136','BT000136','GROUP000035','IMBS Group','MMH-50','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000137','BT000137','GROUP000035','IMBS Group','MMH-12','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000138','BT000138','GROUP000035','IMBS Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000139','BT000139','GROUP000035','IMBS Group','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000140','BT000140','GROUP000035','IMBS Group','ICOF-063','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000141','BT000141','GROUP000036','MMH Group ','MMH-44','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000142','BT000142','GROUP000036','MMH Group ','ICOF-009','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000143','BT000143','GROUP000036','MMH Group ','MMH-37','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000144','BT000144','GROUP000036','MMH Group ','MMH-41','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000145','BT000145','GROUP000036','MMH Group ','MMH-26','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000146','BT000146','GROUP000036','MMH Group ','MMH-12','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000147','BT000147','GROUP000036','MMH Group ','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000148','BT000148','GROUP000036','MMH Group ','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000149','BT000149','GROUP000036','MMH Group ','ICOF-001','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000150','BT000150','GROUP000036','MMH Group ','MMH-05','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000151','BT000151','GROUP000036','MMH Group ','MMH-50','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000152','BT000152','GROUP000036','MMH Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000153','BT000153','GROUP000036','MMH Group ','ICOF-063','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000154','BT000154','GROUP000037','Naga Group','MMH-37','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000155','BT000155','GROUP000037','Naga Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000156','BT000156','GROUP000037','Naga Group','MMH-44','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000157','BT000157','GROUP000037','Naga Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000158','BT000158','GROUP000037','Naga Group','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000159','BT000159','GROUP000037','Naga Group','ICOF-063','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000160','BT000160','GROUP000037','Naga Group','ICOF-001','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000161','BT000161','GROUP000037','Naga Group','MMH-39','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000162','BT000162','GROUP000038','SIOF Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000163','BT000163','GROUP000038','SIOF Group','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000164','BT000164','GROUP000038','SIOF Group','ICOF-063','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000165','BT000165','GROUP000038','SIOF Group','ICOF-001','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000166','BT000166','GROUP000038','SIOF Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000167','BT000167','GROUP000039','WIOF Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000168','BT000168','GROUP000039','WIOF Group','MMH-44','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000169','BT000169','GROUP000039','WIOF Group','MMH-37','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000170','BT000170','GROUP000039','WIOF Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000171','BT000171','GROUP000039','WIOF Group','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000172','BT000172','GROUP000039','WIOF Group','ICOF-063','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000173','BT000173','GROUP000039','WIOF Group','MMH-39','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000174','BT000174','GROUP000039','WIOF Group','ICOF-001','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000175','BT000175','GROUP000040','ICOF Group ','MMH-61','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000176','BT000176','GROUP000040','ICOF Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000177','BT000177','GROUP000040','ICOF Group ','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000178','BT000178','GROUP000040','ICOF Group ','MMH-64','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000179','BT000179','GROUP000040','ICOF Group ','ICOF-306','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000180','BT000180','GROUP000040','ICOF Group ','ICOF-001','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000181','BT000181','GROUP000040','ICOF Group ','ICOF-063','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000182','BT000182','GROUP000041','ICOF Group ','MMH-61','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000183','BT000183','GROUP000041','ICOF Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000184','BT000184','GROUP000041','ICOF Group ','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000185','BT000185','GROUP000041','ICOF Group ','ICOF-306','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000186','BT000186','GROUP000041','ICOF Group ','ICOF-001','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000187','BT000187','GROUP000041','ICOF Group ','ICOF-063','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000188','BT000188','GROUP000042','ICOF Group ','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000189','BT000189','GROUP000042','ICOF Group ','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000190','BT000190','GROUP000042','ICOF Group ','MMH-50','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000191','BT000191','GROUP000042','ICOF Group ','MMH-37','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000192','BT000192','GROUP000042','ICOF Group ','MMH-26','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000193','BT000193','GROUP000042','ICOF Group ','ICOF-001','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000194','BT000194','GROUP000043','MMH Group ','MMH-37','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000195','BT000195','GROUP000043','MMH Group ','MMH-05','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000196','BT000196','GROUP000044','NORTALIC Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000197','BT000197','GROUP000044','NORTALIC Group','MMH-26','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000198','BT000198','GROUP000044','NORTALIC Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000199','BT000199','GROUP000044','NORTALIC Group','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000200','BT000200','GROUP000044','NORTALIC Group','ICOF-063','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000201','BT000201','GROUP000044','NORTALIC Group','MMH-50','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000202','BT000202','GROUP000045','Masol S.r.l.','MMH-29','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000203','BT000203','GROUP000045','Masol S.r.l.','MMH-54','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000204','BT000204','GROUP000046','Masol S.r.l. Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000205','BT000205','GROUP000046','Masol S.r.l. Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000206','BT000206','GROUP000047','MCB Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000207','BT000207','GROUP000047','MCB Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000208','BT000208','GROUP000047','MCB Group','MMH-29','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000209','BT000209','GROUP000047','MCB Group','MMH-54','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000210','BT000210','GROUP000048','ICOF Group','ICOF-198','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000211','BT000211','GROUP000048','ICOF Group','ICOF-034','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000212','BT000212','GROUP000049','MMH Group ','MMH-05','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000213','BT000213','GROUP000049','MMH Group ','MMH-50','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000214','BT000214','GROUP000050','IMBI Group','MMH-12','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000215','BT000215','GROUP000050','IMBI Group','MMH-29','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000216','BT000216','GROUP000050','IMBI Group','MMH-41','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000217','BT000217','GROUP000051','Campa Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000218','BT000218','GROUP000051','Campa Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000219','BT000219','GROUP000052','IMBI Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000220','BT000220','GROUP000052','IMBI Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000221','BT000221','GROUP000053','IMBS Group','MMH-12','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000222','BT000222','GROUP000053','IMBS Group','MMH-41','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000223','BT000223','GROUP000053','IMBS Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000224','BT000224','GROUP000054','Campa Group','MMH-12','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000225','BT000225','GROUP000054','Campa Group','MMH-41','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000226','BT000226','GROUP000055','ICOF Group','ICOF-095','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000227','BT000227','GROUP000055','ICOF Group','ICOF-198','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000228','BT000228','GROUP000055','ICOF Group','ICOF-091','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000229','BT000229','GROUP000055','ICOF Group','ICOF-245','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000230','BT000230','GROUP000056','ICOF SC Group','ICOF-043','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000231','BT000231','GROUP000056','ICOF SC Group','ICOF-034','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000232','BT000232','GROUP000056','ICOF SC Group','ICOF-168','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000233','BT000233','GROUP000057','MMH Group ','MMH-37','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000234','BT000234','GROUP000057','MMH Group ','MMH-05','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000235','BT000235','GROUP000058','ICOF Germany','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000236','BT000236','GROUP000058','ICOF Germany','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000237','BT000237','GROUP000058','ICOF Germany','MMH-26','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000238','BT000238','GROUP000058','ICOF Germany','MMH-61','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000239','BT000239','GROUP000058','ICOF Germany','ICOF-306','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000240','BT000240','GROUP000058','ICOF Germany','MMH-64','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000241','BT000241','GROUP000059','Maschem ','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000242','BT000242','GROUP000060','Maschem Group','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000243','BT000243','GROUP000060','Maschem Group','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000244','BT000244','GROUP000060','Maschem Group','MMH-26','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000245','BT000245','GROUP000061','IMBS Group','MMH-12','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000246','BT000246','GROUP000062','ICOF Group ','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000247','BT000247','GROUP000062','ICOF Group','ICOF-245','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000248','BT000248','GROUP000062','ICOF Group ','ICOF-198','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000249','BT000249','GROUP000062','ICOF Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000250','BT000250','GROUP000062','ICOF Group','ICOF-034','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000251','BT000251','GROUP000062','ICOF Group ','ICOF-059','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000252','BT000252','GROUP000062','ICOF Group','ICOF-091','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000253','BT000253','GROUP000063','ICOF SC Group','ICOF-168','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000254','BT000254','GROUP000063','ICOF SC Group','ICOF-043','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000255','BT000255','GROUP000063','ICOF SC Group','ICOF-198','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000256','BT000256','GROUP000063','ICOF SC Group','ICOF-235','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000257','BT000257','GROUP000063','ICOF SC Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000258','BT000258','GROUP000063','ICOF SC Group','ICOF-034','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000259','BT000259','GROUP000064','MMH Group ','MMH-50','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000260','BT000260','GROUP000064','MMH Group ','MMH-05','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000261','BT000261','GROUP000064','MMH Group ','MMH-19','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000262','BT000262','GROUP000064','MMH Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000263','BT000263','GROUP000065','ICOF Group ','ICOF-003','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000264','BT000264','GROUP000065','ICOF Group','ICOF-059','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000265','BT000265','GROUP000065','ICOF Group','ICOF-091','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000266','BT000266','GROUP000065','ICOF Group ','ICOF-041','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000267','BT000267','GROUP000065','ICOF Group','ICOF-198','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()
insert into Item_BankToken_Head Select 'C001','BT000268','BT000268','GROUP000065','ICOF Group ','ICOF-001','I','ADMIN', GETDATE(), 'ADMIN', GETDATE()





Insert Into Item_BankToken_Detail Select 'C001','BT000245','COM0010','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000210','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000212','COM0021','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000211','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000213','COM0021','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000253','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000254','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000255','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000044','COM0018','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000045','COM0018','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000046','COM0018','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000259','COM0021','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000009','COM0010','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000246','COM0006','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000246','COM0012','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000247','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000248','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000256','COM0006','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000074','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000075','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000071','COM0006','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000071','COM0012','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000079','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000080','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000084','COM0021','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000032','COM0018','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000032','COM0019','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000037','COM0018','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000037','COM0019','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000038','COM0018','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000038','COM0019','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000033','COM0018','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000033','COM0019','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000035','COM0018','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000035','COM0019','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000081','COM0017','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000077','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000078','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000082','COM0017','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000083','COM0017','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000021','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000022','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000023','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000024','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000025','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000026','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000027','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000028','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000029','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000030','COM0012','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000031','COM0012','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000230','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000231','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000232','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000226','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000227','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000228','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000229','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000233','COM0021','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000234','COM0021','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000235','COM0004','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000236','COM0004','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000242','COM0013','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000241','COM0013','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000243','COM0013','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000237','COM0004','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000237','COM0013','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000238','COM0004','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000239','COM0004','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000240','COM0004','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000260','COM0021','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000261','COM0021','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000262','COM0021','BTAR06'

Insert Into Item_BankToken_Detail Select 'C001','BT000005','COM0001','BTAR06'

Insert Into Item_BankToken_Detail Select 'C001','BT000005','COM0009','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000005','COM0010','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000007','COM0010','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000013','COM0010','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000004','COM0010','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000008','COM0001','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000008','COM0009','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000008','COM0010','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000249','COM0006','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000249','COM0012','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000250','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000250','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000251','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000048','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000049','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000060','COM0021','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000050','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000051','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000061','COM0025','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000065','COM0032','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000063','COM0023','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000062','COM0022','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000052','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000053','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000054','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000055','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000056','COM0006','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000064','COM0029','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000057','COM0017','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000066','COM0033','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000067','COM0033','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000047','COM0018','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000059','COM0017','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000263','COM0012','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000264','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000266','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000267','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000268','COM0012','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000111','COM0006','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000111','COM0012','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000175','COM0003','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000175','COM0005','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000112','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000113','COM0006','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000113','COM0012','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000115','COM0017','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000141','COM0023','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000142','COM0020','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000142','COM0021','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000142','COM0022','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000142','COM0023','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000142','COM0025','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000142','COM0026','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000103','COM0016','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000103','COM0021','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000103','COM0022','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000103','COM0023','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000103','COM0025','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000103','COM0026','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000144','COM0020','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000145','COM0026','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000146','COM0020','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000146','COM0022','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000188','COM0008','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000094','COM0002','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000094','COM0006','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000094','COM0007','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000094','COM0011','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000094','COM0012','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000094','COM0027','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000117','COM0006','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000117','COM0007','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000117','COM0012','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000117','COM0017','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000118','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000095','COM0002','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000095','COM0003','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000095','COM0005','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000095','COM0006','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000095','COM0007','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000095','COM0008','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000095','COM0011','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000095','COM0012','BTAR06'

Insert Into Item_BankToken_Detail Select 'C001','BT000090','COM0031','BTAR06'

Insert Into Item_BankToken_Detail Select 'C001','BT000090','COM0032','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000165','COM0032','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000093','COM0031','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000093','COM0032','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000121','COM0008','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000121','COM0020','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000097','COM0003','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000097','COM0005','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000122','COM0006','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000122','COM0012','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000191','COM0008','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000123','COM0017','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000192','COM0008','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000124','COM0017','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000098','COM0002','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000098','COM0006','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000098','COM0007','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000098','COM0011','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000098','COM0012','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000098','COM0027','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000126','COM0012','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000099','COM0002','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000099','COM0006','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000099','COM0007','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000099','COM0011','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000099','COM0012','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000099','COM0027','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000128','COM0003','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000128','COM0005','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000128','COM0017','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000100','COM0002','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000100','COM0003','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000100','COM0005','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000100','COM0006','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000100','COM0007','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000100','COM0008','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000100','COM0011','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000100','COM0012','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000100','COM0017','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000100','COM0027','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000101','COM0002','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000101','COM0006','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000101','COM0007','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000101','COM0011','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000101','COM0012','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000101','COM0027','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000131','COM0017','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000085','COM0016','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000085','COM0018','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000085','COM0019','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000085','COM0020','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000085','COM0021','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000085','COM0022','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000085','COM0023','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000085','COM0025','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000085','COM0026','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000085','COM0028','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000086','COM0016','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000086','COM0018','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000086','COM0019','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000086','COM0020','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000086','COM0021','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000086','COM0022','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000086','COM0023','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000086','COM0025','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000086','COM0026','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000149','COM0020','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000149','COM0021','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000149','COM0022','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000149','COM0023','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000149','COM0025','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000149','COM0026','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000106','COM0016','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000106','COM0020','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000106','COM0021','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000106','COM0022','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000106','COM0023','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000106','COM0025','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000106','COM0026','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000151','COM0021','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000151','COM0022','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000151','COM0025','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000151','COM0026','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000087','COM0016','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000087','COM0018','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000087','COM0019','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000087','COM0020','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000087','COM0021','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000087','COM0022','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000087','COM0023','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000087','COM0025','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000087','COM0026','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000087','COM0028','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000133','COM0010','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000134','COM0010','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000135','COM0010','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000136','COM0010','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000137','COM0010','BTAR03'

Insert Into Item_BankToken_Detail Select 'C001','BT000138','COM0010','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000154','COM0029','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000155','COM0029','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000156','COM0029','BTAR03'

Insert Into Item_BankToken_Detail Select 'C001','BT000157','COM0029','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000167','COM0033','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000168','COM0033','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000169','COM0033','BTAR04'

Insert Into Item_BankToken_Detail Select 'C001','BT000170','COM0033','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000196','COM0030','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000197','COM0030','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000198','COM0030','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000160','COM0029','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000161','COM0029','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000173','COM0033','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000174','COM0033','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000088','COM0016','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000088','COM0018','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000088','COM0019','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000088','COM0020','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000088','COM0021','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000088','COM0022','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000088','COM0023','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000088','COM0025','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000088','COM0026','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000088','COM0028','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000201','COM0030','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000102','COM0002','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000102','COM0003','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000102','COM0005','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000102','COM0006','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000102','COM0007','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000102','COM0008','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000102','COM0011','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000102','COM0012','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000102','COM0017','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000102','COM0027','BTAR05'
Insert Into Item_BankToken_Detail Select 'C001','BT000109','COM0028','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000110','COM0028','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000001','COM0024','BTAR03'
Insert Into Item_BankToken_Detail Select 'C001','BT000002','COM0024','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000003','COM0024','BTAR04'
Insert Into Item_BankToken_Detail Select 'C001','BT000073','COM0021','BTAR06'
Insert Into Item_BankToken_Detail Select 'C001','BT000068','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000070','COM0012','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000202','COM0001','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000202','COM0009','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000202','COM0010','BTAR01'
Insert Into Item_BankToken_Detail Select 'C001','BT000202','COM0014','BTAR04'

Insert Into Item_BankToken_Detail Select 'C001','BT000202','COM0015','BTAR04'

Insert Into Item_BankToken_Detail Select 'C001','BT000223','COM0010','BTAR01'




delete Temp_Handover


INSERT INTO Temp_handover Select 'BR0001','','CORSECTOKEN','MMH-42','18-Nov-2013','18-Nov-2013','18-Nov-2013','Bank Token','BT000001','','I',''
INSERT INTO Temp_handover Select 'BR0002','','CORSECTOKEN','MMH-19','18-Nov-2013','18-Nov-2013','18-Nov-2013','Bank Token','BT000002','','I',''
INSERT INTO Temp_handover Select 'BR0003','','CORSECTOKEN','MMH-49','27-Dec-2013','27-Dec-2013','27-Dec-2013','Bank Token','BT000003','','I',''
INSERT INTO Temp_handover Select 'BR0009','','CORSECTOKEN','MMH-50','15-Nov-2013','15-Nov-2013','15-Nov-2013','Bank Token','BT000009','','I',''
INSERT INTO Temp_handover Select 'BR0010','','CORSECTOKEN','ICOF-003','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000005','','I',''
INSERT INTO Temp_handover Select 'BR0011','','CORSECTOKEN','ICOF-041','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000006','','I',''
INSERT INTO Temp_handover Select 'BR0012','','CORSECTOKEN','MMH-19','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000007','','I',''
INSERT INTO Temp_handover Select 'BR0013','','CORSECTOKEN','MMH-12','25-Oct-2011','25-Oct-2011','25-Oct-2011','Bank Token','BT000013','','I',''
INSERT INTO Temp_handover Select 'BR0014','','CORSECTOKEN','ICOF-001','28-Apr-2011','28-Apr-2011','28-Apr-2011','Bank Token','BT000004','','I',''
INSERT INTO Temp_handover Select 'BR0015','','CORSECTOKEN','MMH-07','28-Apr-2011','28-Apr-2011','28-Apr-2011','Bank Token','BT000008','','I',''
INSERT INTO Temp_handover Select 'BR0021','','CORSECTOKEN','ICOF-034','22-Nov-2012','22-Nov-2012','22-Nov-2012','Bank Token','BT000021','','I',''
INSERT INTO Temp_handover Select 'BR0022','','CORSECTOKEN','ICOF-043','22-Nov-2011','22-Nov-2011','22-Nov-2011','Bank Token','BT000022','','I',''
INSERT INTO Temp_handover Select 'BR0023','','CORSECTOKEN','ICOF-059','22-Nov-2011','22-Nov-2011','22-Nov-2011','Bank Token','BT000023','','I',''
INSERT INTO Temp_handover Select 'BR0024','','CORSECTOKEN','ICOF-085','22-Nov-2012','22-Nov-2012','22-Nov-2012','Bank Token','BT000024','','I',''
INSERT INTO Temp_handover Select 'BR0025','','CORSECTOKEN','ICOF-091','22-Nov-2012','22-Nov-2012','22-Nov-2012','Bank Token','BT000025','','I',''
INSERT INTO Temp_handover Select 'BR0026','','CORSECTOKEN','ICOF-168','22-Nov-2012','22-Nov-2012','22-Nov-2012','Bank Token','BT000026','','I',''
INSERT INTO Temp_handover Select 'BR0027','','CORSECTOKEN','ICOF-198','10-Oct-2013','03-Dec-2013','03-Dec-2013','Bank Token','BT000027','','I',''
INSERT INTO Temp_handover Select 'BR0028','','CORSECTOKEN','ICOF-095','22-Nov-2012','22-Nov-2012','22-Nov-2012','Bank Token','BT000028','','I',''
INSERT INTO Temp_handover Select 'BR0029','','CORSECTOKEN','ICOF-245','11-Mar-2014','11-Mar-2014','11-Mar-2014','Bank Token','BT000029','','I',''
INSERT INTO Temp_handover Select 'BR0030','','CORSECTOKEN','ICOF-041','14-Jan-2014','14-Jan-2014','14-Jan-2014','Bank Token','BT000030','','I',''
INSERT INTO Temp_handover Select 'BR0031','','CORSECTOKEN','ICOF-003','14-Jan-2014','14-Jan-2014','14-Jan-2014','Bank Token','BT000031','','I',''
INSERT INTO Temp_handover Select 'BR0032','','CORSECTOKEN','ICOF-003','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000032','','I',''
INSERT INTO Temp_handover Select 'BR0033','','CORSECTOKEN','BOD-02','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000033','','I',''
INSERT INTO Temp_handover Select 'BR0034','','CORSECTOKEN','ICOF-003','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000033','','I',''
INSERT INTO Temp_handover Select 'BR0035','','CORSECTOKEN','MMH-06','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000035','','I',''
INSERT INTO Temp_handover Select 'BR0036','','CORSECTOKEN','ICOF-003','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000032','','I',''
INSERT INTO Temp_handover Select 'BR0037','','CORSECTOKEN','MMH-19','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000037','','I',''
INSERT INTO Temp_handover Select 'BR0038','','CORSECTOKEN','MMH-42','08-May-2013','08-May-2013','08-May-2013','Bank Token','BT000038','','I',''
INSERT INTO Temp_handover Select 'BR0039','','CORSECTOKEN','BOD-02','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000033','','I',''
INSERT INTO Temp_handover Select 'BR0040','','CORSECTOKEN','ICOF-003','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000033','','I',''
INSERT INTO Temp_handover Select 'BR0041','','CORSECTOKEN','MMH-06','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000035','','I',''
INSERT INTO Temp_handover Select 'BR0042','','CORSECTOKEN','MMH-19','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000037','','I',''
INSERT INTO Temp_handover Select 'BR0043','','CORSECTOKEN','MMH-42','08-May-2013','08-May-2013','08-May-2013','Bank Token','BT000038','','I',''
INSERT INTO Temp_handover Select 'BR0044','','CORSECTOKEN','MMH-19','08-Jan-2014','08-Jan-2014','08-Jan-2014','Bank Token','BT000044','','I',''
INSERT INTO Temp_handover Select 'BR0045','','CORSECTOKEN','MMH-50','30-Oct-2013','30-Oct-2013','30-Oct-2013','Bank Token','BT000045','','I',''
INSERT INTO Temp_handover Select 'BR0046','','CORSECTOKEN','ICOF-003','21-Feb-2013','21-Feb-2013','21-Feb-2013','Bank Token','BT000046','','I',''
INSERT INTO Temp_handover Select 'BR0047','','CORSECTOKEN','MMH-42','27-Dec-2013','27-Dec-2013','27-Dec-2013','Bank Token','BT000047','','I',''
INSERT INTO Temp_handover Select 'BR0048','','CORSECTOKEN','ICOF-034','15-Nov-2011','15-Nov-2011','15-Nov-2011','Bank Token','BT000048','','I',''
INSERT INTO Temp_handover Select 'BR0049','','CORSECTOKEN','ICOF-198','03-May-2011','03-May-2011','03-May-2011','Bank Token','BT000049','','I',''
INSERT INTO Temp_handover Select 'BR0050','','CORSECTOKEN','ICOF-091','24-Oct-2009','24-Oct-2009','24-Oct-2009','Bank Token','BT000050','','I',''
INSERT INTO Temp_handover Select 'BR0051','','CORSECTOKEN','ICOF-043','23-Nov-2007','23-Nov-2007','23-Nov-2007','Bank Token','BT000051','','I',''
INSERT INTO Temp_handover Select 'BR0052','','CORSECTOKEN','ICOF-043','10-Apr-2012','10-Apr-2012','10-Apr-2012','Bank Token','BT000052','','I',''
INSERT INTO Temp_handover Select 'BR0053','','CORSECTOKEN','ICOF-168','10-Apr-2012','10-Apr-2012','10-Apr-2012','Bank Token','BT000053','','I',''
INSERT INTO Temp_handover Select 'BR0054','','CORSECTOKEN','ICOF-198','10-Apr-2012','10-Apr-2012','10-Apr-2012','Bank Token','BT000054','','I',''
INSERT INTO Temp_handover Select 'BR0055','','CORSECTOKEN','ICOF-091','10-Apr-2012','10-Apr-2012','10-Apr-2012','Bank Token','BT000055','','I',''
INSERT INTO Temp_handover Select 'BR0056','','CORSECTOKEN','ICOF-034','10-Apr-2012','10-Apr-2012','10-Apr-2012','Bank Token','BT000056','','I',''
INSERT INTO Temp_handover Select 'BR0057','','CORSECTOKEN','ICOF-003','20-Jun-2012','20-Jun-2012','20-Jun-2012','Bank Token','BT000057','','I',''
INSERT INTO Temp_handover Select 'BR0058','','CORSECTOKEN','ICOF-041','20-Jun-2012','20-Jun-2012','20-Jun-2012','Bank Token','BT000057','','I',''
INSERT INTO Temp_handover Select 'BR0059','','CORSECTOKEN','MM-08','24-Apr-2013','24-Apr-2013','24-Apr-2013','Bank Token','BT000059','','I',''
INSERT INTO Temp_handover Select 'BR0060','','CORSECTOKEN','MMH-05','10-Nov-2011','10-Nov-2011','10-Nov-2011','Bank Token','BT000060','','I',''
INSERT INTO Temp_handover Select 'BR0061','','CORSECTOKEN','MMH-05','10-Nov-2011','10-Nov-2011','10-Nov-2011','Bank Token','BT000061','','I',''
INSERT INTO Temp_handover Select 'BR0062','','CORSECTOKEN','MMH-12','02-May-2013','02-May-2013','02-May-2013','Bank Token','BT000062','','I',''
INSERT INTO Temp_handover Select 'BR0063','','CORSECTOKEN','MMH-44','12-Sep-2012','12-Sep-2012','12-Sep-2012','Bank Token','BT000063','','I',''
INSERT INTO Temp_handover Select 'BR0064','','CORSECTOKEN','MMH-44','13-Sep-2013','17-Sep-2013','17-Sep-2013','Bank Token','BT000064','','I',''
INSERT INTO Temp_handover Select 'BR0065','','CORSECTOKEN','MMH-44','12-Sep-2012','12-Sep-2012','12-Sep-2012','Bank Token','BT000065','','I',''
INSERT INTO Temp_handover Select 'BR0066','','CORSECTOKEN','MMH-44','31-Jan-2013','01-Feb-2013','01-Feb-2013','Bank Token','BT000066','','I',''
INSERT INTO Temp_handover Select 'BR0067','','CORSECTOKEN','MMH-26','31-Jan-2013','01-Feb-2013','01-Feb-2013','Bank Token','BT000067','','I',''
INSERT INTO Temp_handover Select 'BR0068','','CORSECTOKEN','ICOF-059','16-Jul-2007','16-Jul-2007','16-Jul-2007','Bank Token','BT000068','','I',''
INSERT INTO Temp_handover Select 'BR0069','','CORSECTOKEN','ICOF-168','20-Nov-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000026','','I',''
INSERT INTO Temp_handover Select 'BR0070','','CORSECTOKEN','ICOF-043','03-Apr-2008','03-Apr-2008','03-Apr-2008','Bank Token','BT000070','','I',''
INSERT INTO Temp_handover Select 'BR0071','','CORSECTOKEN','ICOF-003','20-Nov-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000071','','I',''
INSERT INTO Temp_handover Select 'BR0072','','CORSECTOKEN','ICOF-041','20-Nov-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000071','','I',''
INSERT INTO Temp_handover Select 'BR0073','','CORSECTOKEN','ICOF-003','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000073','','I',''
INSERT INTO Temp_handover Select 'BR0074','','CORSECTOKEN','ICOF-034','23-Jun-2011','23-Jun-2011','23-Jun-2011','Bank Token','BT000074','','I',''
INSERT INTO Temp_handover Select 'BR0075','','CORSECTOKEN','ICOF-198','08-Jul-2013','08-Jul-2013','08-Jul-2013','Bank Token','BT000075','','I',''
INSERT INTO Temp_handover Select 'BR0076','','CORSECTOKEN','ICOF-003','20-Nov-2012','20-Nov-2012','20-Nov-2012','Bank Token','BT000071','','I',''
INSERT INTO Temp_handover Select 'BR0077','','CORSECTOKEN','ICOF-091','08-Jul-2013','08-Jul-2013','08-Jul-2013','Bank Token','BT000077','','I',''
INSERT INTO Temp_handover Select 'BR0078','','CORSECTOKEN','ICOF-245','05-Aug-2013','05-Aug-2013','05-Aug-2013','Bank Token','BT000078','','I',''
INSERT INTO Temp_handover Select 'BR0079','','CORSECTOKEN','ICOF-168','14-Dec-2012','14-Dec-2012','14-Dec-2012','Bank Token','BT000079','','I',''
INSERT INTO Temp_handover Select 'BR0080','','CORSECTOKEN','ICOF-235','14-Dec-2012','14-Dec-2012','14-Dec-2012','Bank Token','BT000080','','I',''
INSERT INTO Temp_handover Select 'BR0081','','CORSECTOKEN','MM-11','11-Jun-2013','01-Jul-2013','01-Jul-2013','Bank Token','BT000081','','I',''
INSERT INTO Temp_handover Select 'BR0082','','CORSECTOKEN','MM-08','29-Aug-2013','21-Nov-2013','21-Nov-2013','Bank Token','BT000082','','I',''
INSERT INTO Temp_handover Select 'BR0083','','CORSECTOKEN','MM-14','29-Aug-2013','21-Nov-2013','21-Nov-2013','Bank Token','BT000083','','I',''
INSERT INTO Temp_handover Select 'BR0084','','CORSECTOKEN','MMH-05','10-Dec-2012','10-Dec-2012','10-Dec-2012','Bank Token','BT000084','','I',''
INSERT INTO Temp_handover Select 'BR0085','','CORSECTOKEN','ICOF-041','01-Mar-2013','01-Mar-2013','01-Mar-2013','Bank Token','BT000085','','I',''
INSERT INTO Temp_handover Select 'BR0086','','CORSECTOKEN','MMH-19','01-Mar-2013','01-Mar-2013','01-Mar-2013','Bank Token','BT000086','','I',''
INSERT INTO Temp_handover Select 'BR0087','','CORSECTOKEN','ICOF-003','01-Mar-2013','01-Mar-2013','01-Mar-2013','Bank Token','BT000087','','I',''
INSERT INTO Temp_handover Select 'BR0088','','CORSECTOKEN','ICOF-063','02-May-2014','02-May-2014','02-May-2014','Bank Token','BT000088','','I',''
INSERT INTO Temp_handover Select 'BR0089','','CORSECTOKEN','ICOF-041','01-Mar-2013','01-Mar-2013','01-Mar-2013','Bank Token','BT000085','','I',''
INSERT INTO Temp_handover Select 'BR0090','','CORSECTOKEN','ICOF-003','29-Nov-2011','30-Nov-2011','30-Nov-2011','Bank Token','BT000090','','I',''
INSERT INTO Temp_handover Select 'BR0091','','CORSECTOKEN','ICOF-041','29-Nov-2011','30-Nov-2011','30-Nov-2011','Bank Token','BT000090','','I',''
INSERT INTO Temp_handover Select 'BR0092','','CORSECTOKEN','ICOF-063','02-May-2014','02-May-2014','02-May-2014','Bank Token','BT000090','','I',''
INSERT INTO Temp_handover Select 'BR0093','','CORSECTOKEN','MMH-19','13-Dec-2011','13-Dec-2011','13-Dec-2011','Bank Token','BT000093','','I',''
INSERT INTO Temp_handover Select 'BR0094','','CORSECTOKEN','ICOF-198','03-Nov-2011','03-Nov-2011','03-Nov-2011','Bank Token','BT000094','','I',''
INSERT INTO Temp_handover Select 'BR0095','','CORSECTOKEN','ICOF-003','28-Oct-2011','28-Oct-2011','28-Oct-2011','Bank Token','BT000095','','I',''
INSERT INTO Temp_handover Select 'BR0096','','CORSECTOKEN','ICOF-041','28-Oct-2011','28-Oct-2011','28-Oct-2011','Bank Token','BT000095','','I',''
INSERT INTO Temp_handover Select 'BR0097','','CORSECTOKEN','ICOF-041','18-Jan-2013','18-Jan-2013','18-Jan-2013','Bank Token','BT000095','','I',''
INSERT INTO Temp_handover Select 'BR0098','','CORSECTOKEN','MMH-64','21-May-2014','21-May-2014','21-May-2014','Bank Token','BT000097','','I',''
INSERT INTO Temp_handover Select 'BR0099','','CORSECTOKEN','ICOF-168','02-Nov-2011','02-Nov-2011','02-Nov-2011','Bank Token','BT000098','','I',''
INSERT INTO Temp_handover Select 'BR0100','','CORSECTOKEN','ICOF-168','18-Jan-2013','18-Jan-2013','18-Jan-2013','Bank Token','BT000098','','I',''
INSERT INTO Temp_handover Select 'BR0101','','CORSECTOKEN','ICOF-043','02-Nov-2011','02-Nov-2011','02-Nov-2011','Bank Token','BT000099','','I',''
INSERT INTO Temp_handover Select 'BR0102','','CORSECTOKEN','ICOF-043','18-Jan-2013','18-Jan-2013','18-Jan-2013','Bank Token','BT000099','','I',''
INSERT INTO Temp_handover Select 'BR0103','','CORSECTOKEN','ICOF-001','03-Nov-2011','03-Nov-2011','03-Nov-2011','Bank Token','BT000100','','I',''
INSERT INTO Temp_handover Select 'BR0104','','CORSECTOKEN','ICOF-034','02-Nov-2011','02-Nov-2011','02-Nov-2011','Bank Token','BT000101','','I',''
INSERT INTO Temp_handover Select 'BR0105','','CORSECTOKEN','ICOF-034','18-Jan-2013','18-Jan-2013','18-Jan-2013','Bank Token','BT000101','','I',''
INSERT INTO Temp_handover Select 'BR0106','','CORSECTOKEN','ICOF-063','02-May-2014','02-May-2014','02-May-2014','Bank Token','BT000102','','I',''
INSERT INTO Temp_handover Select 'BR0107','','CORSECTOKEN','MMH-37','21-Nov-2013','21-Nov-2013','21-Nov-2013','Bank Token','BT000103','','I',''
INSERT INTO Temp_handover Select 'BR0108','','CORSECTOKEN','ICOF-041','23-May-2013','23-May-2013','23-May-2013','Bank Token','BT000085','','I',''
INSERT INTO Temp_handover Select 'BR0109','','CORSECTOKEN','ICOF-041','11-Aug-2014','11-Aug-2014','11-Aug-2014','Bank Token','BT000085','','I',''
INSERT INTO Temp_handover Select 'BR0110','','CORSECTOKEN','MMH-19','23-May-2013','23-May-2013','23-May-2013','Bank Token','BT000086','','I',''
INSERT INTO Temp_handover Select 'BR0111','','CORSECTOKEN','MMH-05','02-May-2013','02-May-2013','02-May-2013','Bank Token','BT000106','','I',''
INSERT INTO Temp_handover Select 'BR0112','','CORSECTOKEN','ICOF-003','20-Feb-2012','20-Feb-2012','20-Feb-2012','Bank Token','BT000087','','I',''
INSERT INTO Temp_handover Select 'BR0113','','CORSECTOKEN','ICOF-003','23-May-2013','23-May-2013','23-May-2013','Bank Token','BT000087','','I',''
INSERT INTO Temp_handover Select 'BR0114','','CORSECTOKEN','ICOF-063','02-May-2014','02-May-2014','02-May-2014','Bank Token','BT000088','','I',''
INSERT INTO Temp_handover Select 'BR0115','','CORSECTOKEN','MMH-61','11-Aug-2014','18-Aug-2014','18-Aug-2014','Bank Token','BT000109','','I',''
INSERT INTO Temp_handover Select 'BR0116','','CORSECTOKEN','ICOF-306','11-Aug-2014','13-Aug-2014','13-Aug-2014','Bank Token','BT000110','','I',''
INSERT INTO Temp_handover Select 'BR0117','','CORSECTOKEN','ICOF-085','09-Mar-2011','09-Mar-2011','09-Mar-2011','Bank Token','BT000111','','I',''
INSERT INTO Temp_handover Select 'BR0118','','CORSECTOKEN','ICOF-277','08-Oct-2013','09-Oct-2013','09-Oct-2013','Bank Token','BT000112','','I',''
INSERT INTO Temp_handover Select 'BR0119','','CORSECTOKEN','ICOF-095','09-Mar-2011','09-Mar-2011','09-Mar-2011','Bank Token','BT000113','','I',''
INSERT INTO Temp_handover Select 'BR0120','','CORSECTOKEN','ICOF-144','09-Mar-2011','09-Mar-2011','09-Mar-2011','Bank Token','BT000113','','I',''
INSERT INTO Temp_handover Select 'BR0121','','CORSECTOKEN','MM-11','11-Jun-2013','19-Aug-2013','19-Aug-2013','Bank Token','BT000115','','I',''
INSERT INTO Temp_handover Select 'BR0122','','CORSECTOKEN','ICOF-198','03-Nov-2011','03-Nov-2011','03-Nov-2011','Bank Token','BT000094','','I',''
INSERT INTO Temp_handover Select 'BR0123','','CORSECTOKEN','ICOF-009','10-Nov-2011','10-Nov-2011','10-Nov-2011','Bank Token','BT000117','','I',''
INSERT INTO Temp_handover Select 'BR0124','','CORSECTOKEN','ICOF-091','02-Nov-2011','02-Nov-2011','02-Nov-2011','Bank Token','BT000118','','I',''
INSERT INTO Temp_handover Select 'BR0125','','CORSECTOKEN','ICOF-003','28-Oct-2011','28-Oct-2011','28-Oct-2011','Bank Token','BT000095','','I',''
INSERT INTO Temp_handover Select 'BR0126','','CORSECTOKEN','ICOF-003','18-Jan-2013','18-Jan-2013','18-Jan-2013','Bank Token','BT000095','','I',''
INSERT INTO Temp_handover Select 'BR0127','','CORSECTOKEN','ICOF-003','28-Jun-2013','01-Jul-2013','01-Jul-2013','Bank Token','BT000095','','I',''
INSERT INTO Temp_handover Select 'BR0128','','CORSECTOKEN','ICOF-041','28-Oct-2011','28-Oct-2011','28-Oct-2011','Bank Token','BT000095','','I',''
INSERT INTO Temp_handover Select 'BR0129','','CORSECTOKEN','MMH-50','01-Oct-2013','01-Oct-2013','01-Oct-2013','Bank Token','BT000121','','I',''
INSERT INTO Temp_handover Select 'BR0130','','CORSECTOKEN','ICOF-235','23-May-2013','27-May-2013','27-May-2013','Bank Token','BT000122','','I',''
INSERT INTO Temp_handover Select 'BR0131','','CORSECTOKEN','MM-14','29-Aug-2013','16-Sep-2013','16-Sep-2013','Bank Token','BT000123','','I',''
INSERT INTO Temp_handover Select 'BR0132','','CORSECTOKEN','IS-4','25-Apr-2014','06-May-2014','06-May-2014','Bank Token','BT000124','','I',''
INSERT INTO Temp_handover Select 'BR0133','','CORSECTOKEN','ICOF-168','02-Nov-2011','02-Nov-2011','02-Nov-2011','Bank Token','BT000098','','I',''
INSERT INTO Temp_handover Select 'BR0134','','CORSECTOKEN','ICOF-059','02-Nov-2011','02-Nov-2011','02-Nov-2011','Bank Token','BT000126','','I',''
INSERT INTO Temp_handover Select 'BR0135','','CORSECTOKEN','ICOF-043','02-Nov-2011','02-Nov-2011','02-Nov-2011','Bank Token','BT000099','','I',''
INSERT INTO Temp_handover Select 'BR0136','','CORSECTOKEN','ICOF-306','25-Apr-2014','07-May-2014','07-May-2014','Bank Token','BT000128','','I',''
INSERT INTO Temp_handover Select 'BR0137','','CORSECTOKEN','ICOF-001','03-Nov-2011','03-Nov-2011','03-Nov-2011','Bank Token','BT000100','','I',''
INSERT INTO Temp_handover Select 'BR0138','','CORSECTOKEN','ICOF-034','13-Feb-2012','13-Feb-2012','13-Feb-2012','Bank Token','BT000101','','I',''
INSERT INTO Temp_handover Select 'BR0139','','CORSECTOKEN','MM-08','03-Apr-2013','02-May-2013','02-May-2013','Bank Token','BT000131','','I',''
INSERT INTO Temp_handover Select 'BR0140','','CORSECTOKEN','ICOF-063','02-May-2014','02-May-2014','02-May-2014','Bank Token','BT000102','','I',''
INSERT INTO Temp_handover Select 'BR0141','','CORSECTOKEN','MMH-41','04-Oct-2013','11-Oct-2013','11-Oct-2013','Bank Token','BT000133','','I',''
INSERT INTO Temp_handover Select 'BR0142','','CORSECTOKEN','ICOF-001','23-Apr-2012','23-Apr-2012','23-Apr-2012','Bank Token','BT000134','','I',''
INSERT INTO Temp_handover Select 'BR0143','','CORSECTOKEN','MMH-19','23-Apr-2012','23-Apr-2012','23-Apr-2012','Bank Token','BT000135','','I',''
INSERT INTO Temp_handover Select 'BR0144','','CORSECTOKEN','MMH-50','27-May-2013','27-May-2015','27-May-2015','Bank Token','BT000136','','I',''
INSERT INTO Temp_handover Select 'BR0145','','CORSECTOKEN','MMH-12','23-Apr-2012','23-Apr-2012','23-Apr-2012','Bank Token','BT000137','','I',''
INSERT INTO Temp_handover Select 'BR0146','','CORSECTOKEN','ICOF-003','20-Apr-2012','20-Apr-2012','20-Apr-2012','Bank Token','BT000138','','I',''
INSERT INTO Temp_handover Select 'BR0147','','CORSECTOKEN','ICOF-041','20-Apr-2012','20-Apr-2012','20-Apr-2012','Bank Token','BT000138','','I',''
INSERT INTO Temp_handover Select 'BR0148','','CORSECTOKEN','ICOF-063','02-May-2014','02-May-2014','02-May-2014','Bank Token','BT000138','','I',''
INSERT INTO Temp_handover Select 'BR0149','','CORSECTOKEN','MMH-44','13-Sep-2012','05-Oct-2012','05-Oct-2012','Bank Token','BT000141','','I',''
INSERT INTO Temp_handover Select 'BR0150','','CORSECTOKEN','ICOF-009','10-Nov-2011','30-Nov-2011','30-Nov-2011','Bank Token','BT000142','','I',''
INSERT INTO Temp_handover Select 'BR0151','','CORSECTOKEN','ICOF-009','11-Mar-2014','11-Mar-2014','11-Mar-2014','Bank Token','BT000142','','I',''
INSERT INTO Temp_handover Select 'BR0152','','CORSECTOKEN','MMH-37','29-Aug-2013','29-Aug-2013','29-Aug-2013','Bank Token','BT000103','','I',''
INSERT INTO Temp_handover Select 'BR0153','','CORSECTOKEN','MMH-41','04-Oct-2013','09-Oct-2013','09-Oct-2013','Bank Token','BT000144','','I',''
INSERT INTO Temp_handover Select 'BR0154','','CORSECTOKEN','MMH-26','25-Apr-2014','17-Jul-2014','17-Jul-2014','Bank Token','BT000145','','I',''
INSERT INTO Temp_handover Select 'BR0155','','CORSECTOKEN','MMH-12','02-May-2013','02-May-2013','02-May-2013','Bank Token','BT000146','','I',''
INSERT INTO Temp_handover Select 'BR0156','','CORSECTOKEN','MMH-12','25-Feb-2014','11-Mar-2014','11-Mar-2014','Bank Token','BT000146','','I',''
INSERT INTO Temp_handover Select 'BR0157','','CORSECTOKEN','ICOF-041','20-Feb-2012','20-Feb-2012','20-Feb-2012','Bank Token','BT000085','','I',''
INSERT INTO Temp_handover Select 'BR0158','','CORSECTOKEN','ICOF-041','01-Apr-2012','01-Apr-2012','01-Apr-2012','Bank Token','BT000085','','I',''
INSERT INTO Temp_handover Select 'BR0159','','CORSECTOKEN','ICOF-041','24-Jul-2012','24-Jul-2012','24-Jul-2012','Bank Token','BT000085','','I',''
INSERT INTO Temp_handover Select 'BR0160','','CORSECTOKEN','MMH-19','01-Apr-2012','01-Apr-2012','01-Apr-2012','Bank Token','BT000086','','I',''
INSERT INTO Temp_handover Select 'BR0161','','CORSECTOKEN','MMH-19','19-Jun-2012','21-Jun-2012','21-Jun-2012','Bank Token','BT000086','','I',''
INSERT INTO Temp_handover Select 'BR0162','','CORSECTOKEN','MMH-19','24-Jul-2012','24-Jul-2012','24-Jul-2012','Bank Token','BT000086','','I',''
INSERT INTO Temp_handover Select 'BR0163','','CORSECTOKEN','ICOF-001','21-Feb-2012','21-Feb-2012','21-Feb-2012','Bank Token','BT000149','','I',''
INSERT INTO Temp_handover Select 'BR0164','','CORSECTOKEN','ICOF-001','11-Mar-2014','11-Mar-2014','11-Mar-2014','Bank Token','BT000149','','I',''
INSERT INTO Temp_handover Select 'BR0165','','CORSECTOKEN','MMH-05','20-Feb-2012','20-Feb-2012','20-Feb-2012','Bank Token','BT000106','','I',''
INSERT INTO Temp_handover Select 'BR0166','','CORSECTOKEN','MMH-05','02-Jul-2012','24-Jul-2012','24-Jul-2012','Bank Token','BT000106','','I',''
INSERT INTO Temp_handover Select 'BR0167','','CORSECTOKEN','MMH-50','23-May-2013','23-May-2013','23-May-2013','Bank Token','BT000151','','I',''
INSERT INTO Temp_handover Select 'BR0168','','CORSECTOKEN','MMH-50','01-Oct-2013','01-Oct-2013','01-Oct-2013','Bank Token','BT000151','','I',''
INSERT INTO Temp_handover Select 'BR0169','','CORSECTOKEN','ICOF-003','20-Feb-2012','20-Feb-2012','20-Feb-2012','Bank Token','BT000087','','I',''
INSERT INTO Temp_handover Select 'BR0170','','CORSECTOKEN','ICOF-003','01-Apr-2012','01-Apr-2012','01-Apr-2012','Bank Token','BT000087','','I',''
INSERT INTO Temp_handover Select 'BR0171','','CORSECTOKEN','ICOF-003','24-Jul-2012','24-Jul-2012','24-Jul-2012','Bank Token','BT000087','','I',''
INSERT INTO Temp_handover Select 'BR0172','','CORSECTOKEN','ICOF-063','02-May-2014','02-May-2014','02-May-2014','Bank Token','BT000088','','I',''
INSERT INTO Temp_handover Select 'BR0173','','CORSECTOKEN','MMH-37','04-Oct-2014','11-Oct-2013','11-Oct-2013','Bank Token','BT000154','','I',''
INSERT INTO Temp_handover Select 'BR0174','','CORSECTOKEN','MMH-19','03-Oct-2013','03-Oct-2013','03-Oct-2013','Bank Token','BT000155','','I',''
INSERT INTO Temp_handover Select 'BR0175','','CORSECTOKEN','MMH-44','03-Oct-2013','03-Oct-2013','03-Oct-2013','Bank Token','BT000156','','I',''
INSERT INTO Temp_handover Select 'BR0176','','CORSECTOKEN','ICOF-003','01-Oct-2013','01-Oct-2013','01-Oct-2013','Bank Token','BT000157','','I',''
INSERT INTO Temp_handover Select 'BR0177','','CORSECTOKEN','ICOF-041','01-Oct-2013','01-Oct-2013','01-Oct-2013','Bank Token','BT000157','','I',''
INSERT INTO Temp_handover Select 'BR0178','','CORSECTOKEN','ICOF-063','02-May-2014','02-May-2014','02-May-2014','Bank Token','BT000157','','I',''
INSERT INTO Temp_handover Select 'BR0179','','CORSECTOKEN','ICOF-001','11-Oct-2013','11-Oct-2013','11-Oct-2013','Bank Token','BT000160','','I',''
INSERT INTO Temp_handover Select 'BR0180','','CORSECTOKEN','MMH-39','04-Oct-2013','09-Oct-2013','09-Oct-2013','Bank Token','BT000161','','I',''
INSERT INTO Temp_handover Select 'BR0181','','CORSECTOKEN','ICOF-003','29-Nov-2011','30-Nov-2011','30-Nov-2011','Bank Token','BT000090','','I',''
INSERT INTO Temp_handover Select 'BR0182','','CORSECTOKEN','ICOF-041','29-Nov-2011','30-Nov-2011','30-Nov-2011','Bank Token','BT000090','','I',''
INSERT INTO Temp_handover Select 'BR0183','','CORSECTOKEN','ICOF-063','02-May-2014','02-May-2014','02-May-2014','Bank Token','BT000090','','I',''
INSERT INTO Temp_handover Select 'BR0184','','CORSECTOKEN','ICOF-001','29-Nov-2011','30-Nov-2011','30-Nov-2011','Bank Token','BT000165','','I',''
INSERT INTO Temp_handover Select 'BR0185','','CORSECTOKEN','MMH-19','13-Dec-2011','13-Dec-2011','13-Dec-2011','Bank Token','BT000093','','I',''
INSERT INTO Temp_handover Select 'BR0186','','CORSECTOKEN','MMH-19','03-Oct-2013','03-Oct-2013','03-Oct-2013','Bank Token','BT000167','','I',''
INSERT INTO Temp_handover Select 'BR0187','','CORSECTOKEN','MMH-44','03-Oct-2013','03-Oct-2013','03-Oct-2013','Bank Token','BT000168','','I',''
INSERT INTO Temp_handover Select 'BR0188','','CORSECTOKEN','MMH-37','04-Oct-2013','11-Oct-2013','11-Oct-2013','Bank Token','BT000169','','I',''
INSERT INTO Temp_handover Select 'BR0189','','CORSECTOKEN','ICOF-003','01-Oct-2013','01-Oct-2013','01-Oct-2013','Bank Token','BT000170','','I',''
INSERT INTO Temp_handover Select 'BR0190','','CORSECTOKEN','ICOF-041','01-Oct-2013','01-Oct-2013','01-Oct-2013','Bank Token','BT000170','','I',''
INSERT INTO Temp_handover Select 'BR0191','','CORSECTOKEN','ICOF-063','02-May-2014','02-May-2014','02-May-2014','Bank Token','BT000170','','I',''
INSERT INTO Temp_handover Select 'BR0192','','CORSECTOKEN','MMH-39','04-Oct-2013','25-Oct-2013','25-Oct-2013','Bank Token','BT000173','','I',''
INSERT INTO Temp_handover Select 'BR0193','','CORSECTOKEN','ICOF-001','11-Oct-2013','11-Oct-2013','11-Oct-2013','Bank Token','BT000174','','I',''
INSERT INTO Temp_handover Select 'BR0194','','CORSECTOKEN','MMH-61','13-Jun-2014','16-Jun-2014','16-Jun-2014','Bank Token','BT000175','','I',''
INSERT INTO Temp_handover Select 'BR0195','','CORSECTOKEN','ICOF-003','28-Oct-2011','28-Oct-2011','28-Oct-2011','Bank Token','BT000095','','I',''
INSERT INTO Temp_handover Select 'BR0196','','CORSECTOKEN','ICOF-041','28-Oct-2011','28-Oct-2011','28-Oct-2011','Bank Token','BT000095','','I',''
INSERT INTO Temp_handover Select 'BR0197','','CORSECTOKEN','MMH-64','05-May-2014','21-May-2014','21-May-2014','Bank Token','BT000097','','I',''
INSERT INTO Temp_handover Select 'BR0198','','CORSECTOKEN','ICOF-306','13-Jun-2014','16-Jun-2014','16-Jun-2014','Bank Token','BT000128','','I',''
INSERT INTO Temp_handover Select 'BR0199','','CORSECTOKEN','ICOF-001','03-Nov-2011','03-Nov-2011','03-Nov-2011','Bank Token','BT000100','','I',''
INSERT INTO Temp_handover Select 'BR0200','','CORSECTOKEN','ICOF-063','02-May-2014','02-May-2014','02-May-2014','Bank Token','BT000102','','I',''
INSERT INTO Temp_handover Select 'BR0201','','CORSECTOKEN','MMH-61','13-Jun-2014','16-Jun-2014','16-Jun-2014','Bank Token','BT000175','','I',''
INSERT INTO Temp_handover Select 'BR0202','','CORSECTOKEN','ICOF-003','28-Oct-2011','28-Oct-2011','28-Oct-2011','Bank Token','BT000095','','I',''
INSERT INTO Temp_handover Select 'BR0203','','CORSECTOKEN','ICOF-041','28-Oct-2011','28-Oct-2011','28-Oct-2011','Bank Token','BT000095','','I',''
INSERT INTO Temp_handover Select 'BR0204','','CORSECTOKEN','ICOF-306','13-Jun-2014','16-Jun-2014','16-Jun-2014','Bank Token','BT000128','','I',''
INSERT INTO Temp_handover Select 'BR0205','','CORSECTOKEN','ICOF-001','03-Nov-2011','03-Nov-2011','03-Nov-2011','Bank Token','BT000100','','I',''
INSERT INTO Temp_handover Select 'BR0206','','CORSECTOKEN','ICOF-063','02-May-2014','02-May-2014','02-May-2014','Bank Token','BT000102','','I',''
INSERT INTO Temp_handover Select 'BR0207','','CORSECTOKEN','MMH-19','29-Aug-2013','29-Aug-2013','29-Aug-2013','Bank Token','BT000188','','I',''
INSERT INTO Temp_handover Select 'BR0208','','CORSECTOKEN','ICOF-041','28-Jun-2013','01-Jul-2013','01-Jul-2013','Bank Token','BT000095','','I',''
INSERT INTO Temp_handover Select 'BR0209','','CORSECTOKEN','MMH-50','02-Oct-2013','02-Oct-2013','02-Oct-2013','Bank Token','BT000121','','I',''
INSERT INTO Temp_handover Select 'BR0210','','CORSECTOKEN','MMH-37','29-Aug-2013','29-Aug-2013','29-Aug-2013','Bank Token','BT000191','','I',''
INSERT INTO Temp_handover Select 'BR0211','','CORSECTOKEN','MMH-26','25-Apr-2014','17-Jul-2014','17-Jul-2014','Bank Token','BT000192','','I',''
INSERT INTO Temp_handover Select 'BR0212','','CORSECTOKEN','ICOF-001','03-Nov-2011','03-Nov-2011','03-Nov-2011','Bank Token','BT000100','','I',''
INSERT INTO Temp_handover Select 'BR0213','','CORSECTOKEN','MMH-37','29-Aug-2013','29-Aug-2013','29-Aug-2013','Bank Token','BT000103','','I',''
INSERT INTO Temp_handover Select 'BR0214','','CORSECTOKEN','MMH-05','21-Nov-2013','21-Nov-2013','21-Nov-2013','Bank Token','BT000106','','I',''
INSERT INTO Temp_handover Select 'BR0215','','CORSECTOKEN','MMH-19','04-Oct-2013','11-Oct-2013','11-Oct-2013','Bank Token','BT000196','','I',''
INSERT INTO Temp_handover Select 'BR0216','','CORSECTOKEN','MMH-26','25-Apr-2014','17-Jul-2014','17-Jul-2014','Bank Token','BT000197','','I',''
INSERT INTO Temp_handover Select 'BR0217','','CORSECTOKEN','ICOF-003','01-Oct-2013','01-Oct-2013','01-Oct-2013','Bank Token','BT000198','','I',''
INSERT INTO Temp_handover Select 'BR0218','','CORSECTOKEN','ICOF-041','01-Oct-2013','01-Oct-2013','01-Oct-2013','Bank Token','BT000198','','I',''
INSERT INTO Temp_handover Select 'BR0219','','CORSECTOKEN','ICOF-063','02-May-2014','02-May-2014','02-May-2014','Bank Token','BT000198','','I',''
INSERT INTO Temp_handover Select 'BR0220','','CORSECTOKEN','MMH-50','04-Oct-2013','29-Nov-2013','29-Nov-2013','Bank Token','BT000201','','I',''
INSERT INTO Temp_handover Select 'BR0221','','CORSECTOKEN','MMH-29','05-Dec-2013','14-Jan-2014','14-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0222','','CORSECTOKEN','MMH-54','05-Dec-2013','14-Jan-2014','14-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0223','','CORSECTOKEN','ICOF-003','05-Dec-2013','14-Jan-2014','14-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0224','','CORSECTOKEN','MMH-19','05-Dec-2013','14-Jan-2014','14-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0225','','CORSECTOKEN','ICOF-003','05-Dec-2013','14-Jan-2014','14-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0226','','CORSECTOKEN','MMH-19','05-Dec-2013','14-Jan-2014','14-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0227','','CORSECTOKEN','MMH-29','05-Dec-2013','13-Jan-2014','13-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0228','','CORSECTOKEN','MMH-54','05-Dec-2013','13-Jan-2014','13-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0229','','CORSECTOKEN','ICOF-198','08-Apr-2012','08-Apr-2012','08-Apr-2012','Bank Token','BT000210','','I',''
INSERT INTO Temp_handover Select 'BR0230','','CORSECTOKEN','ICOF-034','08-Apr-2012','08-Apr-2012','08-Apr-2012','Bank Token','BT000211','','I',''
INSERT INTO Temp_handover Select 'BR0231','','CORSECTOKEN','MMH-05','16-Nov-2012','16-Nov-2012','16-Nov-2012','Bank Token','BT000212','','I',''
INSERT INTO Temp_handover Select 'BR0232','','CORSECTOKEN','MMH-50','13-Jun-2013','13-Jun-2013','13-Jun-2013','Bank Token','BT000213','','I',''
INSERT INTO Temp_handover Select 'BR0233','','CORSECTOKEN','MMH-12','28-Nov-2013','13-Jan-2014','13-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0234','','CORSECTOKEN','MMH-29','28-Nov-2013','13-Jan-2014','13-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0235','','CORSECTOKEN','MMH-41','28-Nov-2013','13-Jan-2014','13-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0236','','CORSECTOKEN','ICOF-003','28-Nov-2013','05-Dec-2013','05-Dec-2013','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0237','','CORSECTOKEN','MMH-19','28-Nov-2013','05-Dec-2013','05-Dec-2013','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0238','','CORSECTOKEN','ICOF-003','28-Nov-2013','23-Jan-2014','23-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0239','','CORSECTOKEN','MMH-19','28-Nov-2013','23-Jan-2014','23-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0240','','CORSECTOKEN','MMH-12','05-Sep-2013','13-Sep-2013','13-Sep-2013','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0241','','CORSECTOKEN','MMH-41','05-Sep-2013','13-Sep-2013','13-Sep-2013','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0242','','CORSECTOKEN','MMH-19','05-Sep-2013','13-Sep-2013',null,'Bank Token','BT000223','','I',''
INSERT INTO Temp_handover Select 'BR0243','','CORSECTOKEN','MMH-12','28-Nov-2013','05-Dec-2013','05-Dec-2013','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0244','','CORSECTOKEN','MMH-41','28-Nov-2013','13-Jan-2014','13-Jan-2014','Bank Token','BT000202','','I',''
INSERT INTO Temp_handover Select 'BR0245','','CORSECTOKEN','ICOF-095','28-Jan-2013','29-Jan-2013','29-Jan-2013','Bank Token','BT000226','','I',''
INSERT INTO Temp_handover Select 'BR0246','','CORSECTOKEN','ICOF-198','22-Feb-2013','22-Feb-2013','22-Feb-2013','Bank Token','BT000227','','I',''
INSERT INTO Temp_handover Select 'BR0247','','CORSECTOKEN','ICOF-091','22-Feb-2013','22-Feb-2013','22-Feb-2013','Bank Token','BT000228','','I',''
INSERT INTO Temp_handover Select 'BR0248','','CORSECTOKEN','ICOF-245','19-Jul-2013','19-Jul-2013','19-Jul-2013','Bank Token','BT000229','','I',''
INSERT INTO Temp_handover Select 'BR0249','','CORSECTOKEN','ICOF-043','10-Apr-2012','10-Apr-2012','10-Apr-2012','Bank Token','BT000230','','I',''
INSERT INTO Temp_handover Select 'BR0250','','CORSECTOKEN','ICOF-034','10-Apr-2012','10-Apr-2012','10-Apr-2012','Bank Token','BT000231','','I',''
INSERT INTO Temp_handover Select 'BR0251','','CORSECTOKEN','ICOF-168','20-Nov-2012','26-Nov-2012','26-Nov-2012','Bank Token','BT000232','','I',''
INSERT INTO Temp_handover Select 'BR0252','','CORSECTOKEN','MMH-37','15-Nov-2013','16-Dec-2013','16-Dec-2013','Bank Token','BT000233','','I',''
INSERT INTO Temp_handover Select 'BR0253','','CORSECTOKEN','MMH-05','15-Nov-2013','16-Dec-2013','16-Dec-2013','Bank Token','BT000234','','I',''
INSERT INTO Temp_handover Select 'BR0254','','CORSECTOKEN','ICOF-003','04-Jul-2012','04-Jul-2012','04-Jul-2012','Bank Token','BT000235','','I',''
INSERT INTO Temp_handover Select 'BR0255','','CORSECTOKEN','ICOF-041','04-Jul-2012','04-Jul-2012','04-Jul-2012','Bank Token','BT000236','','I',''
INSERT INTO Temp_handover Select 'BR0256','','CORSECTOKEN','MMH-26','26-Nov-2013','15-Jan-2014','15-Jan-2014','Bank Token','BT000237','','I',''
INSERT INTO Temp_handover Select 'BR0257','','CORSECTOKEN','MMH-61','26-Jun-2014','05-Aug-2014','05-Aug-2014','Bank Token','BT000238','','I',''
INSERT INTO Temp_handover Select 'BR0258','','CORSECTOKEN','ICOF-306','26-Jun-2014','05-Aug-2014','05-Aug-2014','Bank Token','BT000239','','I',''
INSERT INTO Temp_handover Select 'BR0259','','CORSECTOKEN','MMH-64','05-Aug-2014','06-Aug-2014','06-Aug-2014','Bank Token','BT000240','','I',''
INSERT INTO Temp_handover Select 'BR0260','','CORSECTOKEN','ICOF-041','19-Sep-2013','19-Sep-2013','19-Sep-2013','Bank Token','BT000241','','I',''
INSERT INTO Temp_handover Select 'BR0261','','CORSECTOKEN','ICOF-003','02-Aug-2013','02-Aug-2013','02-Aug-2013','Bank Token','BT000242','','I',''
INSERT INTO Temp_handover Select 'BR0262','','CORSECTOKEN','MMH-19','22-Jul-2013','02-Aug-2013','02-Aug-2013','Bank Token','BT000243','','I',''
INSERT INTO Temp_handover Select 'BR0263','','CORSECTOKEN','MMH-26','26-Nov-2013','15-Jan-2014','15-Jan-2014','Bank Token','BT000237','','I',''
INSERT INTO Temp_handover Select 'BR0264','','CORSECTOKEN','MMH-12','03-Oct-2011','03-Oct-2011','03-Oct-2011','Bank Token','BT000245','','I',''
INSERT INTO Temp_handover Select 'BR0265','','CORSECTOKEN','ICOF-041','19-Jun-2014','02-Jul-2014','02-Jul-2014','Bank Token','BT000246','','I',''
INSERT INTO Temp_handover Select 'BR0266','','CORSECTOKEN','ICOF-245','20-Jun-2013','04-Jul-2013','04-Jul-2013','Bank Token','BT000247','','I',''
INSERT INTO Temp_handover Select 'BR0267','','CORSECTOKEN','ICOF-198','11-Jun-2013','04-Jul-2013','04-Jul-2013','Bank Token','BT000248','','I',''
INSERT INTO Temp_handover Select 'BR0268','','CORSECTOKEN','ICOF-003','15-Nov-2011','15-Nov-2011','15-Nov-2011','Bank Token','BT000249','','I',''
INSERT INTO Temp_handover Select 'BR0269','','CORSECTOKEN','ICOF-034','15-Nov-2011','15-Nov-2011','15-Nov-2011','Bank Token','BT000250','','I',''
INSERT INTO Temp_handover Select 'BR0270','','CORSECTOKEN','ICOF-059','23-Sep-2009','23-Sep-2009','23-Sep-2009','Bank Token','BT000251','','I',''

INSERT INTO Temp_handover Select 'BR0272','','CORSECTOKEN','ICOF-168','01-Mar-2012','01-Mar-2012','01-Mar-2012','Bank Token','BT000253','','I',''
INSERT INTO Temp_handover Select 'BR0273','','CORSECTOKEN','ICOF-043','01-Mar-2012','01-Mar-2012','01-Mar-2012','Bank Token','BT000254','','I',''
INSERT INTO Temp_handover Select 'BR0274','','CORSECTOKEN','ICOF-198','08-Apr-2012','08-Apr-2012','08-Apr-2012','Bank Token','BT000255','','I',''
INSERT INTO Temp_handover Select 'BR0275','','CORSECTOKEN','ICOF-235','11-Jun-2013','08-Jul-2013','08-Jul-2013','Bank Token','BT000256','','I',''
INSERT INTO Temp_handover Select 'BR0276','','CORSECTOKEN','ICOF-003','15-Nov-2011','15-Nov-2011','15-Nov-2011','Bank Token','BT000249','','I',''
INSERT INTO Temp_handover Select 'BR0277','','CORSECTOKEN','ICOF-034','15-Nov-2011','15-Nov-2011','15-Nov-2011','Bank Token','BT000250','','I',''
INSERT INTO Temp_handover Select 'BR0278','','CORSECTOKEN','MMH-50','26-Sep-2013','26-Sep-2013','26-Sep-2013','Bank Token','BT000259','','I',''
INSERT INTO Temp_handover Select 'BR0279','','CORSECTOKEN','MMH-05','18-Sep-2010','18-Sep-2010','18-Sep-2010','Bank Token','BT000260','','I',''
INSERT INTO Temp_handover Select 'BR0280','','CORSECTOKEN','MMH-19','18-Feb-2011','18-Feb-2011','18-Feb-2011','Bank Token','BT000261','','I',''
INSERT INTO Temp_handover Select 'BR0281','','CORSECTOKEN','ICOF-003','07-Sep-2010','07-Sep-2010','07-Sep-2010','Bank Token','BT000262','','I',''
INSERT INTO Temp_handover Select 'BR0282','','CORSECTOKEN','ICOF-003','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000263','','I',''
INSERT INTO Temp_handover Select 'BR0283','','CORSECTOKEN','ICOF-059','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000264','','I',''
INSERT INTO Temp_handover Select 'BR0284','','CORSECTOKEN','ICOF-091','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000264','','I',''
INSERT INTO Temp_handover Select 'BR0285','','CORSECTOKEN','ICOF-041','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000266','','I',''
INSERT INTO Temp_handover Select 'BR0286','','CORSECTOKEN','ICOF-198','09-Apr-2012','09-Apr-2012','09-Apr-2012','Bank Token','BT000267','','I',''
INSERT INTO Temp_handover Select 'BR0287','','CORSECTOKEN','ICOF-001','01-Jan-2011','01-Jan-2011','01-Jan-2011','Bank Token','BT000268','','I',''




