delete temp_handover
where item_provider = 'IT'

insert into temp_handover
select '0001','','IT','HA-01','18-Jul-2011','18-Jul-2011','18-Jul-2011','Notebook','','Lenovo ThinkPad X220i (S/N: R9-DFX8B)
Power Adapter with Power Cord
Notebook Bag','Issued',''
union select '0002','','IT','HA-02','18-Jul-2011','18-Jul-2011','18-Jul-2011','Notebook','','Sony PCG-41213W (S/No: 275391867006803)
Power Adaptor with Power Cord
Sony Notebook Bag
Wester Digital My Passport Essential 500GB (Black) HDD','Issued',''
union select '0003','','IT','HA-03','01-Jun-2012','01-Jun-2012','01-Jun-2012','Notebook','','Sony Vaio VPCSA (S/N: 275472747001230)
Power Adapter with Power Cord
Notebook Bag','Issued',''
union select '0004','','IT','HA-04','02-Jul-2012','02-Jul-2012','02-Jul-2012','Notebook','','Lenovo ThinkPad X220 (S/N: R9-LZ8HK)
Power Adapter with Power Cord
Notebook Bag','Issued',''
union select '0005','','IT','HA-06','28-Nov-2012','28-Nov-2012','28-Nov-2012','Notebook','','Lenovo ThinkPad X230 (S/N: R9-V530V)
Power Adapter with Power Cord
Notebook Bag','Issued',''
union select '0006','','IT','HA-08','04-Nov-2013','04-Nov-2013','04-Nov-2013','Notebook','','Lenovo ThinkPad X230 (S/N: PK-EFAR)
Power Adapter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0007','','IT','HA-09','11-Oct-2013','11-Oct-2013','11-Oct-2013','Notebook','','Lenovo ThinkPad X230 (S/N: PK-12T1K)
Power Adapter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0008','','IT','HA-10','28-Feb-2014','28-Feb-2014','28-Feb-2014','Notebook','','Lenovo ThinkPad X230 (S/N: R9-T1T9W)
Power Adapter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0009','','IT','NJ-08','23-Nov-2010','23-Nov-2010','23-Nov-2010','Notebook','','Fujitsu S6420 (S/N: C096073Z9E) 
Power Adpter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0010','','IT','NJ-08','05-Jun-2014','05-Jun-2014','05-Jun-2014','Notebook','','Dell Latitude E6320 (S/N: J2KF5Q1)
Power Adpter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0011','','IT','NJ-11','16-Oct-2009','16-Oct-2009','16-Oct-2009','Notebook','','Fujitsu S6420 (S/N: C096H3036R)
Power Adpter with Power Cord
Notebook Bag
USB Mouse','Returned',''
union select '0012','','IT','NJ-11','23-Oct-2010','23-Oct-2010','23-Oct-2010','Notebook','','Dell Latitude E4310 (S/N: BBGMZN1)
Power Adpter with Power Cord
Notebook Bag','Issued',''
union select '0013','','IT','NJ-11','24-Apr-2014','24-Apr-2014','24-Apr-2014','Notebook','','Dell Latitude E7440 (S/N: JG42YZ1)
Power Adpter with Power Cord
Notebook Bag
Dell 6 Button Laser Mouse
E-Port Plus Advance Port Replicator','Issued',''
union select '0014','','IT','NJ-13','26-Oct-2009','26-Oct-2009','26-Oct-2009','Notebook','','Fujitsu S6420 (S/N: C096DGYBQE)
Power Adpter with Power Cord','Returned',''
union select '0015','','IT','NJ-14','04-Feb-2010','04-Feb-2010','04-Feb-2010','Notebook','','Fujitsu S6420 (S/N: C0976A349C)
Power Adpter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0016','','IT','NJ-14','05-Jun-2014','05-Jun-2014','05-Jun-2014','Notebook','','Dell Latitude E6320 (S/N: C0976A349C)
Power Adpter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0017','','IT','NJ-19','10-Aug-2011','10-Aug-2011','10-Aug-2011','Notebook','','Dell Latitude E6320 (S/N: J2KF5Q1)
Power Adpter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0018','','IT','NJ-19','06-May-2014','06-May-2014','06-May-2014','Notebook','','Wyse C50M - 2G Flash/2G Ram S/N: S980DM400001','Issued',''
union select '0019','','IT','NJ-22','08-Nov-2011','08-Nov-2011','08-Nov-2011','Notebook','','Dell Latitude E6320 (S/N: 4JHB5R1)
Power Adpter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0020','','IT','NJ-22','05-Jun-2013','05-Jun-2013','05-Jun-2013','Mobile Device','','Samsung Note 8 LTE (White) - 16GB (8) S/N: R31D50M60VJ','Issued',''
union select '0021','','IT','NJ-22','14-Apr-2014','14-Apr-2014','14-Apr-2014','Mobile Device','','Microsoft Surface Pro 128GB Model: 1514 S/N:021427534253','Issued',''
union select '0022','','IT','NJ-24','14-Sep-2012','14-Sep-2012','14-Sep-2012','Notebook','','Lenovo ThinkPad L430 (S/N: R9-RT2RG)
Power Adapter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0023','','IT','NJ-25','06-May-2014','06-May-2014','06-May-2014','Notebook','','Wyse X90M7 - 4G Flash/2G Ram S/N: S95EDM400002','Issued',''
union select '0024','','IT','NJ-25','12-Sep-2012','12-Sep-2012','12-Sep-2012','Notebook','','Lenovo ThinkPad L430 (S/N: R9-RT2RH)
Power Adapter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0025','','IT','NJ-25','14-Apr-2014','14-Apr-2014','14-Apr-2014','Mobile Device','','Microsoft Surface Pro 128GB Model: 1514 S/N:017815634153','Issued',''
union select '0026','','IT','NJ-29','20-Jan-2014','20-Jan-2014','20-Jan-2014','Notebook','','Lenovo ThinkPad L430 (S/N: R9-T5KAC)
Power Adapter with Power Cord
Notebook Bag
USB Mouse','Returned',''
union select '0027','','IT','VI-02','02-May-2007','02-May-2007','02-May-2007','Notebook','','Toshiba R700
Power Adapter with Power Cord','Issued',''
union select '0028','','IT','VI-03','20-Oct-2008','20-Oct-2008','20-Oct-2008','Notebook','','Toshiba R700
Power Adapter with Power Cord','Issued',''
union select '0029','','IT','VI-04','16-May-2011','16-May-2011','16-May-2011','Notebook','','Dell Latitude E6320 (S/N: H5LF5Q1)
Power Adpter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0030','','IT','VI-05','03-Oct-2012','03-Oct-2012','03-Oct-2012','Notebook','','Lenovo ThinkPad L430 (S/N: R9-T5KAE)
Power Adapter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0031','','IT','WI-01','01-Sep-2010','01-Sep-2010','01-Sep-2010','Notebook','','Fujitsu P8020 (S/N: L3AAG4B)
Power Adapter with Power Cord
USB Mouse
Laptop Bag','Damaged','Motherboard Faulty'
union select '0032','','IT','WI-30','10-Dec-2013','10-Dec-2013','10-Dec-2013','Notebook','','Lenovo ThinkPad X201i (S/N: R9-7DTZ)
Power Adapter with Power Cord
USB Mouse','Issued',''
union select '0033','','IT','WI-32','03-Mar-2014','03-Mar-2014','03-Mar-2014','Notebook','','Fujitsu S6421 (S/N: C0982JTM2R)
Power Adapter with Power Cord
USB Mouse','Returned',''
union select '0034','','IT','HA-11','15-Apr-2014','15-Apr-2014','15-Apr-2014','Notebook','','Lenovo ThinkPad X230 (S/N: R9-V530V)
Power Adapter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0035','','IT','WI-01','16-May-2014','16-May-2014','16-May-2014','Notebook','','Lenovo ThinkPad X240 (S/N: PF-0189SL)
Power Adapter with Power Cord
Notebook Bag
USB Mouse','Issued',''
union select '0036','','IT','NJ25','14-Apr-2014','14-Apr-2014','14-Apr-2014','Mobile Device','','iPAD Mini MD543ZP/A WI-FI Cellular 16GB White S/N:DLXXF40TF19M','Issued',''

