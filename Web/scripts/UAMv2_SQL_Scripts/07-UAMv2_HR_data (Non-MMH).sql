truncate table temp_key
truncate table temp_mobilephone
truncate table temp_mobileplan
truncate table temp_carpark
truncate table temp_corpcard

insert into temp_key
select '1','Door Key','Main','#07-07/08 (East)','WI-09','01-Jan-2014'
union select '2','Door Key','Main','#07-07/08 (East)','WI-07','01-Jan-2014'
union select '3','Door Key','Main','#07-07/08 (East)','WI-13','01-Jan-2014'
union select '4','Cabinet Key','Lower','LC22','WI-13','01-Jan-2014'
union select '5','Cabinet Key','Upper','UC24','WI-13','01-Jan-2014'
union select '6','Letter Box Key','Main','#07-07/08 (East)','WI-13','01-Jan-2014'
union select '7','Cabinet Key','Moveable','MC1','WI-13','01-Jan-2014'
union select '8','Cabinet Key','Moveable','MC2','WI-13','01-Jan-2014'
union select '9','Door Key','Server Room','#07-07/08 (East)','WI-13','01-Jan-2014'
union select '10','Door Key','Meeting Room','#07-07/08 (East)','WI-13','01-Jan-2014'
union select '11','Door Key','Main','#07-07/08 (East)','WI-08','01-Jan-2014'
union select '12','Cabinet Key','Main','P16','WI-08','01-Jan-2014'
union select '13','Door Key','Main','#07-07/08 (East)','WI-03','01-Jan-2014'
union select '14','Cabinet Key','Main','P17','WI-03','01-Jan-2014'
union select '15','Door Key','Main','#07-07/08 (East)','VI-02','01-Jan-2014'
union select '16','Door Key','Main','#07-07/08 (East)','WI-01','01-Jan-2014'
union select '17','Door Key','Main','#07-07/08 (East)','NJ-08','01-Jan-2014'
union select '18','Door Key','Server Room','#07-07/08 (East)','NJ-28','01-Jan-2014'
union select '19','Door Key','Main','#07-07/08 (East)','WI-26','01-Jan-2014'
union select '20','Door Key','Main','#13-01/03 (West)','NJ-11','01-Jan-2014'
union select '21','Door Key','Main','#13-01/03 (West)','NJ-08','01-Jan-2014'
union select '22','Door Key','Main','#13-01/03 (West)','VI-02','01-Jan-2014'
union select '23','Door Key','Main','#13-01/03 (West)','WI-01','01-Jan-2014'
union select '24','Cabinet Key','Lower','#13-01/03 LC72','BT-01','01-Jan-2014'
union select '25','Cabinet Key','Lower','#13-01/03 LC73','BT-01','01-Jan-2014'
union select '26','Cabinet Key','Lower','#13-01/03 LC74','BT-01','01-Jan-2014'
union select '27','Cabinet Key','Lower','#13-01/03 LC75','BT-01','01-Jan-2014'
union select '28','Door Key','Main','#15-01/04 (West)','NJ-13','01-Jan-2014'
union select '29','Door Key','Main','#15-01/04 (West)','NJ-11','01-Jan-2014'
union select '30','Cabinet Key','Moveable','#15-01/03 MC58','NJ-11','01-Jan-2014'
union select '31','Door Key','Main','#15-01/04 (West)','NJ-08','01-Jan-2014'
union select '32','Door Key','Main','#15-01/04 (West)','VI-02','01-Jan-2014'
union select '33','Door Key','Main','#15-01/04 (West)','BT-29','01-Jan-2014'
union select '34','Cabinet Key','Lower','#15-01/03 LC37','BT-29','01-Jan-2014'
union select '35','Cabinet Key','Upper','15-01/03 UC43','BT-29','01-Jan-2014'
union select '36','Door Key','Main','#15-01/04 (West)','BT-01','01-Jan-2014'
union select '37','Door Key','Main','#15-07 (West)','BT-01','01-Jan-2014'
union select '38','Door Key','Main','#15-07 (West)','BT-29','01-Jan-2014'
union select '39','Door Key','Main','#15-07 (West)','BT-18','01-Jan-2014'
union select '40','Door Key','Main','#16-01/04 (West)','BT-12','01-Jan-2014'
union select '41','Door Key','Main','#16-01/04 (West)','NJ-08','01-Jan-2014'
union select '42','Door Key','Main','#16-01/04 (West)','VI-02','01-Jan-2014'
union select '43','Door Key','Main','#16-01/04 (West)','WI-01','01-Jan-2014'
union select '44','Door Key','Main','#16-01/04 (West)','WI-13','01-Jan-2014'
union select '45','Door Key','Main','#28-07/08 (West)','NJ-08','01-Jan-2014'
union select '46','Door Key','Server Room','#28-07/08 (West)','NJ-08','01-Jan-2014'
union select '47','Door Key','Main','#32-05/08 (West)','BT-12','01-Jan-2014'
union select '48','Door Key','Main','#07-07/08 (East)','WI-27','08-May-2014'
union select '49','Door Key','Main','#15-01/04 (West)','VI-05','12-May-2014'

insert into temp_mobilephone
select '1','WI','359683046546610','2910CE40','Blackberry','Dakota Bold 9900','','Singtel','','WI-01','08-Aug-2012'
union select '2','HA','359683041673104','28CEB52F','Blackberry','Dakota Bold 9900','','Singtel','','HA-03','05-Jun-2012'
union select '3','HA','358567044584064','28455E3E','Blackberry','Dakota Bold 9900','','Singtel','','HA-04','26-Apr-2013'
union select '4','HA','359683046540464','2910AF39','Blackberry','Dakota Bold 9900','','Singtel','','HA-08','08-Aug-2012'
union select '5','HA','359684045532015','2A2B40AE','Blackberry','Dakota Bold 9900','','Singtel','','HA-01','10-Dec-2013'
union select '6','HA','359684046053698','2A5DE596','Blackberry','Dakota Bold 9900','','Singtel','','HA-11','19-Sep-2012'
union select '7','HA','354730051560427','264D4719','Blackberry','9790 Bold Blance','','Singtel','','HA-02','19-Apr-2013'
union select '8','HA','359683046547725','2B70A39F','Blackberry','Dakota Bold 9900','','Singtel','','HA-10','01-Mar-2014'
union select '9','HA','354730051921645','266274AC','Blackberry','9790 Bold Black','','Singtel','','HA-09','11-Oct-2013'

insert into temp_mobileplan
select '1','HA','35207981','91816377','Singtel','3G iOne Plus $25/mth, 3G BlackBerry Internet Services Unlimited $59/mth, Bridge DataRoam40 Plus $116, BlackBerry DataRoam Unlimited $72/mth, BroadBand on Mobile Premium $13.97/mth, Multi-SIM Subscription (Micro SIM) $10/mth 3G NEW PLAN: Flexi Lite: $39.90,Caller ID- FOC, 
AutoRoam-FOC, 3G BlackBerry Internet Service- $59, Blackberry DataRoam Unlimited - $72
','16-Apr-2013','15-Apr-2015','','HA-02'
union select '2','WI','19485445','96644513','Singtel','iOne Plus($22.40) + BB BIS 3GB($23.27), Free CID,AutoRoam for 24 months and apply v019($5.35) + BB Data Roam unlimited($72)','06-Aug-2012','05-Aug-2014','','WI-01'
union select '3','HA','35207981','97886035','Singtel','iOne Plus - $25
BBI (Local) 3GB - $23/-
BB Data Roam Unlimited - $72/- /Auto Roam & Caller ID','04-Jun-2012','03-Jun-2014','','HA-03'
union select '4','HA','35207981','97761479','Singtel','iOne Plus - $25
BBI (Local) 3GB - $23/-
BB Data Roam Unlimited - $72/- /Auto Roam & Caller ID','21-Jun-2012','20-Jun-2014','','HA-04'
union select '5','HA','','97887589','Singtel','iOne Plus - $25 / BIS Unlimited- $59 / BB Data Roam Unlimited - $72/- , Auto Roam & Caller ID- FOC','13-Aug-2012','12-Aug-2014','','HA-08'
union select '6','HA','35207981','98359943','Singtel','iOne Plus - $25 / BIS Unlimited- $59 / BB Data Roam Unlimited - $72/- , Auto Roam & Caller ID- FOC','13-Sep-2012','13-Sep-2014','','HA-01'
union select '7','HA','35207981','96581102','Singtel','iOne Plus - $25 / BIS Unlimited- / BB Data Roam Unlimited - $72/- , Auto Roam & Caller ID- FOC','01-Oct-2012','30-Sep-2014','','HA-11'
union select '8','HA','35207981','91389668','Singtel','iOne Plus / BBI (Local) 3GB / BB Data Roam Unlimited / Auto Roam & Caller ID
','17-Sep-2013','16-Sep-2015','','HA-10'
union select '9','HA','35207981','97736088','Singtel','New Simcard No: 525016114937265 iOne Plus @ $25/mth BES Unlimited @ $59/mth BB Data Roam Unlimited @ $54/mth Auto Roam & Caller ID – FOC','11-Oct-2013','10-Oct-2015','52501 6114937265','HA-09'

insert into temp_carpark
select '1','WI','SGP1688S','1124803718','01-Jan-2014','','BOD-03'
union select '2','WI','SKC9813R','1124316597','01-Jan-2014','','WI-01'
union select '3','WI','SJM8494T','1122650525','01-Jan-2014','','WI-03'

insert into temp_corpcard
select '1','HA','DBS','XXXX XXXX XXXX 7724','Corporate Visa','Faith Koh','Koh Tongning Faith','1-Aug-2017','S$',10000,'HA-01','01-Jan-2014'
union select '2','HA','DBS','XXXX XXXX XXXX 7716','Corporate Visa','Bill Wu','Bill Wu','1-Aug-2017','S$',30000,'HA-02','01-Jan-2014'
union select '3','HA','DBS','XXXX XXXX XXXX 3201','Corporate Visa','Guido Wenzel','Guido Wenzel','1-Dec-2018','S$',30000,'HA-09','01-Jan-2014'
union select '4','HA','DBS','XXXX XXXX XXXX 3219','Corporate Visa','Elene Lim','Lim Yuling','1-Dec-2018','S$',5000,'HA-08','01-Jan-2014'
union select '5','HA','DBS','XXXX XXXX XXXX 1932','Corporate Visa','Peter Syrek','Peter Syrek','1-Dec-2018','S$',20000,'HA-04','01-Jan-2014'
union select '6','HA','DBS','XXXX XXXX XXXX 4381','Corporate Visa','Steel Upton','Earl Douglas Steel Upton','1-Apr-2019','S$',30000,'HA-11','01-Jan-2014'
union select '7','HA','DBS','XXXX XXXX XXXX 4480','Corporate Visa','Oliver Degen','Oliver Degen','1-May-2019','S$',20000,'HA-10','01-Jan-2014'
union select '8','HA','DBS','XXXX XXXX XXXX 4688','Corporate Visa','Lee Noble','Lee Paul Noble','1-Jun-2019','S$',20000,'HA-04','01-Jan-2014'
union select '9','WI','HSBC','XXXX XXXX XXXX 4744','Corporate Visa','Widarno','Widarno','1-Oct-2014','S$',15000,'WI-01','01-Jan-2014'
