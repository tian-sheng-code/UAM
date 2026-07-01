Use UAM_Set2

--variables
DECLARE @Company_Code varchar(6)
SELECT @Company_Code = 'C001'

--<comment this section for additional records>
--TRUNCATE TABLE Request_Item_Head
--TRUNCATE TABLE Request_Item_Detail
--TRUNCATE TABLE Request_Item_Remark
--TRUNCATE TABLE Handover_Item_Head
--TRUNCATE TABLE Handover_Item_Detail

UPDATE Sys_AutoNumberRequestItemHead
SET LastReadyNumber = 1
WHERE Company_Code = @Company_Code

UPDATE SYS_AutoNumberHandoverItemHead
SET LastReadyNumber = 1
WHERE Company_Code = @Company_Code
--</comment this section for additional records>


--temp tables
DECLARE temp CURSOR FOR SELECT * FROM temp_handover WHERE Item_Provider = 'CORSECTOKEN'

--temp fields
DECLARE	@No varchar(10), 
	@Ref_No varchar(20),
	@Item_Provider varchar(20),
	@Emp_ID varchar(12),
	@Request_Date datetime,
	@Handover_Date datetime,
	@Status_Date datetime,
	@Item_Description nvarchar(50),
	@Item_SN varchar(10),
	@Item_Remark nvarchar(max),
	@Status varchar(10),
	@Status_Remark nvarchar(max),
	@BankTokenGroup nvarchar(20)

--variables
DECLARE @Request_SysNo varchar(12),
	@Handover_SysNo varchar(12),
	@Item_Code varchar(12),
	@Item_Info nvarchar(max),
	@Counter int,
	@Sequence int,
	@Qty int,
	@Prefix varchar(2)

SELECT @Counter = LastReadyNumber 
FROM Sys_AutoNumberRequestItemHead
WHERE Company_Code = @Company_Code

OPEN temp
FETCH NEXT FROM temp INTO @No, @Ref_No, @Item_Provider, @Emp_ID, @Request_Date, @Handover_Date, @Status_Date, @Item_Description, @Item_SN, @Item_Remark, @Status, @Status_Remark

WHILE @@FETCH_STATUS = 0   
BEGIN	
	--assign vars
	IF @Item_Provider = 'IT' SELECT @Item_Provider = 'IT Helpdesk'
	IF @Item_Provider = 'CORSECTOKEN' SELECT @Item_Provider = 'Corporate Secretary'
	select @BankTokenGroup = null
	SELECT @Item_Provider = Code
	FROM SYS_ItemProvider
	WHERE Company_Code = @Company_Code
		AND Description = @Item_Provider

	SELECT @Item_Code = Code
	FROM Item_Head
	WHERE Company_Code = @Company_Code
		AND Description = @Item_Description
	
	SELECT @Status = Code
	FROM SYS_HandoverItemDetailStatus
	WHERE Company_Code = @Company_Code
		AND Description = @Status

	SELECT @Status = ISNULL(@Status, '')

	SELECT @Request_SysNo = NULL
		
	SELECT @Request_SysNo = Request_SysNo
	FROM Request_Item_Head 
	WHERE Emp_ID = @Emp_ID 
		AND Effective_Date = @Request_Date
	
	IF @Request_SysNo IS NULL 
	BEGIN		
		SELECT @Request_SysNo = 'REQ-' + RIGHT('000000' + CAST(@Counter as VARCHAR(10)), 6)
		SELECT @Counter = @Counter + 1
	
		--add request item head
		INSERT INTO Request_Item_Head
		SELECT @Company_Code, @Request_SysNo, @Request_SysNo, @Emp_ID, @Emp_ID, @Request_Date, CASE @Status WHEN '' THEN 'A' ELSE 'F' END, 'ADMIN', @Request_Date, 'ADMIN', @Request_Date

		--request item remark
		INSERT INTO Request_Item_Remark
		SELECT @Company_Code, @Request_SysNo, Code, '', 'V', '', 'ADMIN', @Request_Date
		FROM SYS_ItemProvider	
	END

	SELECT @Prefix = LEFT(@Item_Provider,2)
	SELECT @Handover_SysNo = REPLACE(@Request_SysNo, 'REQ-', 'HO' + @Prefix + '-')

	IF @Status <> '' AND NOT EXISTS(SELECT TOP 1 1 FROM Handover_Item_Head WHERE Handover_SysNo = @Handover_SysNo)
	BEGIN
		IF @Ref_No = '' SELECT @Ref_No = @Handover_SysNo

		--handover item head
		INSERT INTO Handover_Item_Head
		SELECT @Company_Code, @Handover_SysNo, @Ref_No, @Request_SysNo, @Item_Provider, 'A', 'ADMIN', @Handover_Date, 'ADMIN', @Status_Date, null, null

	END

	--specific item
	BEGIN
		SELECT @Item_Info = ''

		IF @Item_SN <> ''
		BEGIN
			print @Item_Code + '/' + @Item_SN
			IF @Item_Code = 'DEPTMPHONE' BEGIN
				--get mobile phone info
				SELECT @Item_Info = 'Code: ' + a.Item_Code + ' <br /> Brand: ' + b.Description + ' <br /> Model: ' + a.Model + ' <br /> Company: ' + c.Short_Name + ' <br /> Provider: ' + d.Description + ' <br /> IMEI#: ' + a.IMEI_Number + ' <br /> Serial No: ' + a.Serial_Number + ' <br /> PIN#: ' + PIN_Number
				FROM Item_MobilePhone_Head a
					JOIN Master_ItemMobilePhone b ON a.Company_Code = b.Company_Code AND a.Brand_Code = b.Code
					JOIN OrgStruct_Head c ON a.Company_Code = c.Company_Code AND a.OwnedCompany_Code = c.OrgStruct_Code
					JOIN Master_ItemMobileProvider d ON a.Company_Code = d.Company_Code AND a.ItemMobileProvider_Code = d.Code
				WHERE a.Company_Code = @Company_Code
					AND a.MobilePhone_SysNo = @Item_SN
			END
			ELSE IF @Item_Code = 'DEPTMPLAN' BEGIN
				--get mobile plan info
				SELECT @Item_Info = 'Code: ' + a.Item_Code + ' <br /> Account No: ' + a.Account_Number + ' <br /> Phone No: ' + a.Phone_Number + ' <br /> Company: ' + c.Short_Name + ' <br /> Provider: ' + d.Description
				FROM Item_MobilePlan_Head a
					JOIN OrgStruct_Head c ON a.Company_Code = c.Company_Code AND a.OwnedCompany_Code = c.OrgStruct_Code
					JOIN Master_ItemMobileProvider d ON a.Company_Code = d.Company_Code AND a.ItemMobileProvider_Code = d.Code
				WHERE a.Company_Code = @Company_Code
					AND a.MobilePlan_SysNo = @Item_SN
			END
			ELSE IF @Item_Code = 'CARD' BEGIN
				--get card info
				SELECT @Item_Info = 'Code: ' + a.Item_Code + ' <br /> Company: ' + c.Short_Name + ' <br /> Bank: ' + a.Bank + ' <br /> Cardholder Name: ' + a.CardHolder_Name + ' <br /> Card Type: ' + a.Card_Type + ' <br /> Card No: ' + 'XXXX XXXX XXXX X' + RIGHT(a.Card_No, 3) + ' <br /> Expiry Date: ' + left(DATENAME(month, a.Expiry_Date),3) + '-' + DATENAME(year, a.Expiry_Date) 
				FROM Item_CorporateCard_Head a
					JOIN OrgStruct_Head c ON a.Company_Code = c.Company_Code AND a.OwnedCompany_Code = c.OrgStruct_Code
				WHERE a.Company_Code = @Company_Code
					AND a.CorporateCard_SysNo = @Item_SN
			END
			ELSE IF @Item_Code = 'CARPARK' BEGIN
				--get carpark info
				SELECT @Item_Info = 'Code: ' + a.Item_Code + ' <br /> IU#: ' + a.IU_Code + ' <br /> Car Plate#: ' + a.CarPlate_No + ' <br /> Company: ' + c.Short_Name
				FROM Item_CarPark_Head a
					JOIN OrgStruct_Head c ON a.Company_Code = c.Company_Code AND a.OwnedCompany_Code = c.OrgStruct_Code
				WHERE a.Company_Code = @Company_Code
					AND a.CarPark_SysNo = @Item_SN
			END
			ELSE IF @Item_Code = 'BTOKEN' BEGIN
				--get carpark info
				SELECT @Item_Info = 'Bank: ' + c.Description + ' - ' + c.Location + ' <br /> Company Group: ' + b.Description  + ' <br /> Serial No: ' + a.Serial_Number , @BankTokenGroup = a.EntityGroup_Code
				from Item_BankToken_Head a
				LEFT JOIN Master_BankTokenEntityGroup b on a.EntityGroup_Code = b.Code 
				LEFT JOIN Master_BankTokenBank c on b.Bank_Code = c.Code 
				WHERE a.Company_Code = @Company_Code
					AND a.BankToken_SysNo = @Item_SN
					
				INSERT INTO Request_Item_BankToken
				SELECT distinct @Company_Code, @Request_SysNo, a.EntityGroup_Code, b.Entity_Code, b.AccessRight_Code, 'I', 1, '', @Item_SN, 'BTOKEN'
				FROM Item_BankToken_Head a
				LEFT JOIN Item_BankToken_Detail b on a.BankToken_SysNo = b.BankToken_SysNo 	
				WHERE a.Company_Code = @Company_Code
					AND a.BankToken_SysNo = @Item_SN		
					
			END
			print @Item_Info
		END
	END
	
	--request item detail
	BEGIN
		SELECT @Qty = 0
		SELECT @Qty = Quantity
		FROM Request_Item_Detail
		WHERE Company_Code = @Company_Code
			AND Item_Code = @Item_Code
			AND Request_SysNo = @Request_SysNo
	
		IF @Qty = 0 
		BEGIN
			INSERT INTO Request_Item_Detail
			SELECT @Company_Code, @Request_SysNo, @Item_Code, 1, 'Q', CASE @Status WHEN '' THEN 'A' ELSE 'F' END, @Item_Remark
		END
		ELSE
		BEGIN		
			UPDATE Request_Item_Detail
			SET Quantity = Quantity + 1
			WHERE Company_Code = @Company_Code
				AND Item_Code = @Item_Code
				AND Request_SysNo = @Request_SysNo
		END
	END

	--handover item detail
	IF @Status <> ''
	BEGIN
		SELECT @Sequence = MAX(Sequence)
		FROM Handover_Item_Detail
		WHERE Company_Code = @Company_Code
			AND Handover_SysNo = @Handover_SysNo

		SELECT @Sequence = ISNULL(@Sequence, 0) + 1

		print @Handover_SysNo + '/' + Cast(@Sequence AS VARCHAR(10))
	
		INSERT INTO Handover_Item_Detail
		SELECT @Company_Code, @Handover_SysNo, @Sequence, @Item_Code, @Item_Description, @Item_Remark, 1, @Status, @Status_Date, @Status_Remark, @Item_SN, @Item_Info, NULL, @BankTokenGroup
	END

	FETCH NEXT FROM temp INTO @No, @Ref_No, @Item_Provider, @Emp_ID, @Request_Date, @Handover_Date, @Status_Date, @Item_Description, @Item_SN, @Item_Remark, @Status, @Status_Remark
END   

CLOSE temp
DEALLOCATE temp

UPDATE Sys_AutoNumberRequestItemHead
SET LastReadyNumber = @Counter
WHERE Company_Code = @Company_Code

UPDATE SYS_AutoNumberHandoverItemHead
SET LastReadyNumber = @Counter
WHERE Company_Code = @Company_Code