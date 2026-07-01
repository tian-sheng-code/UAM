Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class ExportDataDB
#Region "Private Functions"

#End Region

#Region "Public Functions"

    Public Shared Function GetUserSystemAccessReport(ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As DataSet 'ok
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""
        Dim i As Integer = 0

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try


            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            ' strSQL = strSQL & "SELECT ROW_NUMBER() OVER (PARTITION BY Company,Dept_Description,System_Code  ORDER BY User_ID ) No   ,*"
            'strSQL = strSQL & ", Company + Dept_Description + System_Code as  Groups "
            strSQL = strSQL & "SELECT System_Description as [Application Name], Report.Company as [Employee Company], Report.Dept_Description as [Employee Department],  "
            strSQL = strSQL & "       Report.User_ID as [Employee ID], Report.Emp_Name as [Employee Name], Report.Designation, "
            strSQL = strSQL & "       SUBSTRING( "
            strSQL = strSQL & "       ( "
            strSQL = strSQL & "         select ',' + c.Description AS [text()] "
            strSQL = strSQL & "         from ExternalApp_UserRole b "
            strSQL = strSQL & "         LEFT JOIN ExternalApp_User d on d.System_Code = b.System_Code and b.User_ID = d.User_ID "
            strSQL = strSQL & "          LEFT JOIN ExternalApp_Master_UserRole c on c.System_Code = b.System_Code and c.Code = b.UserRole_Code  "
            strSQL = strSQL & "               WHERE Report.System_Code = b.System_Code And Report.User_ID = d.Emp_ID "
            strSQL = strSQL & "         For XML PATH ('') "
            strSQL = strSQL & "         ) , 2,1000) as [Role] , "
            strSQL = strSQL & "        ReportingTo_Name as [Reporting To], Active_Date as [Active Date], Deactive_Date as [Deactive Date] "
            strSQL = strSQL & "FROM("
            strSQL = strSQL & "SELECT DISTINCT  EH.Company_Code, "
            strSQL = strSQL & "				EH.Emp_ID User_ID, "
            strSQL = strSQL & "				EH.Emp_Name , "
            strSQL = strSQL & "       EH.System_Code, "
            strSQL = strSQL & "       MS.System_Description  , "
            strSQL = strSQL & "       EH.Dept_Code , "
            strSQL = strSQL & "				D.Dept_Description, "
            strSQL = strSQL & "				EH.Designation, "
            strSQL = strSQL & "				PT.Description  PositionTypeDesc, "
            strSQL = strSQL & "				ER.Emp_Name ReportingTo_Name, "
            strSQL = strSQL & "				Short_Name Company, "
            strSQL = strSQL & "				Active_Date,  "
            strSQL = strSQL & "				Deactive_Date = CASE WHEN Deactive_Date < Active_Date THEN null ELSE Deactive_Date END "
            strSQL = strSQL & "FROM ( "
            strSQL = strSQL & "					SELECT DISTINCT EE.Email,EH.*,System_Code,Request_Type "
            strSQL = strSQL & "         FROM "
            strSQL = strSQL & "         Employee_Head EH "
            strSQL = strSQL & "						JOIN Employee_Email EE ON EH.Emp_ID = EE.Emp_ID  AND EE.Company_Code = EH.Company_Code AND EE.[Primary] ='Y' "
            strSQL = strSQL & "						JOIN History_Head RH  ON RH.Company_Code = EH.Company_Code AND "
            strSQL = strSQL & "							 (	RH.User_ID =EH.Emp_ID  OR "
            strSQL = strSQL & "								RH.User_ID =EE.Email OR "
            strSQL = strSQL & "               RH.User_ID = EH.AD_Acct "
            strSQL = strSQL & "							)  "
            strSQL = strSQL & "				)EH  	 "
            strSQL = strSQL & "JOIN Employee_Head ER ON ER.Emp_ID  =EH.Reporting_To AND EH.Company_Code = ER.Company_Code "
            strSQL = strSQL & "JOIN OrgStruct_Dept D ON EH.Dept_Code =D.Dept_Code AND EH.Company_Code = D.Company_Code "
            strSQL = strSQL & "JOIN OrgStruct_Head H ON H.OrgStruct_Code = D.OrgStruct_Code  and H.OrgStruct_Code = EH.OrgStruct_Code AND EH.Company_Code = H.Company_Code "
            strSQL = strSQL & "JOIN Master_System MS ON MS.System_Code = EH.System_Code AND EH.Company_Code = MS.Company_Code  and MS.Status = 'A' "
            strSQL = strSQL & "	JOIN SYS_PositionType PT ON EH.Position_Type = PT.Code AND   EH.Company_Code = PT.Company_Code "
            strSQL = strSQL & "	LEFT JOIN ("
            strSQL = strSQL & "		SELECT EH.Emp_ID , System_Code , Active_Date = MAX (CASE WHEN RH.Creation_Date >= Effective_Date THEN RH.Creation_Date ELSE Effective_Date END ), RH.Company_Code "
            strSQL = strSQL & "	FROM	History_Head RH "
            strSQL = strSQL & "			JOIN ( "
            strSQL = strSQL & "					SELECT EE.Email,EH.* "
            strSQL = strSQL & "					FROM Employee_Head EH "
            strSQL = strSQL & "						JOIN Employee_Email EE ON EH.Emp_ID = EE.Emp_ID  AND EE.Company_Code = EH.Company_Code AND EE.[Primary] ='Y' "
            strSQL = strSQL & "					)EH  ON RH.Company_Code = EH.Company_Code "
            strSQL = strSQL & "							AND (	RH.User_ID =EH.Emp_ID  OR "
            strSQL = strSQL & "								RH.User_ID =EH.Email OR "
            strSQL = strSQL & "RH.User_ID = EH.AD_Acct "
            strSQL = strSQL & "							) "
            strSQL = strSQL & "			JOIN OrgStruct_Dept D ON EH.Dept_Code =D.Dept_Code  AND RH.Company_Code = D.Company_Code "
            strSQL = strSQL & "	WHERE	Request_Type IN ('N','R') "
            strSQL = strSQL & "			AND (RH.System_Code =  @system_code OR   @system_code is null) "
            strSQL = strSQL & "			AND (EH.Dept_Code =  @department_code OR  @department_code is null) "
            strSQL = strSQL & "			AND (EH.Emp_ID =  @emp_id OR  @emp_id is null) "
            strSQL = strSQL & "			AND (D.OrgStruct_Code =  @orgstruct_code OR  @orgstruct_code is null ) "
            strSQL = strSQL & "		GROUP BY EH.Emp_ID,System_Code , RH.Company_Code"
            strSQL = strSQL & "	)NR ON EH.Emp_ID = NR.Emp_ID "
            strSQL = strSQL & "			AND EH.System_Code = NR.System_Code "
            strSQL = strSQL & "			AND EH.Company_Code = NR.Company_Code "
            strSQL = strSQL & "	LEFT JOIN ( "
            strSQL = strSQL & "		SELECT EH.Emp_ID , System_Code  , Deactive_Date = MAX (CASE WHEN RH.Creation_Date >= Effective_Date THEN RH.Creation_Date ELSE Effective_Date END), RH.Company_Code "
            strSQL = strSQL & "	FROM	History_Head RH "
            strSQL = strSQL & "				JOIN ( "
            strSQL = strSQL & "					SELECT EE.Email,EH.* "
            strSQL = strSQL & "					FROM Employee_Head EH "
            strSQL = strSQL & "						JOIN Employee_Email EE ON EH.Emp_ID = EE.Emp_ID  AND EE.Company_Code = EH.Company_Code AND EE.[Primary] ='Y' "
            strSQL = strSQL & "					)EH  ON RH.Company_Code = EH.Company_Code "
            strSQL = strSQL & "							AND (	RH.User_ID =EH.Emp_ID  OR "
            strSQL = strSQL & "								RH.User_ID =EH.Email OR "
            strSQL = strSQL & "    RH.User_ID = EH.AD_Acct "
            strSQL = strSQL & "							) "
            strSQL = strSQL & "			JOIN OrgStruct_Dept D ON EH.Dept_Code =D.Dept_Code  AND RH.Company_Code = D.Company_Code "
            strSQL = strSQL & "		WHERE	Request_Type IN ('D','S') "
            strSQL = strSQL & "				AND (RH.System_Code =  @system_code OR   @system_code is null) "
            strSQL = strSQL & "			AND (EH.Dept_Code =  @department_code OR  @department_code is null) "
            strSQL = strSQL & "			AND (EH.Emp_ID =  @emp_id OR  @emp_id is null) "
            strSQL = strSQL & "				AND (D.OrgStruct_Code =  @orgstruct_code OR  @orgstruct_code is null ) "
            strSQL = strSQL & "		GROUP BY EH.Emp_ID,System_Code , RH.Company_Code "
            strSQL = strSQL & "	)DS ON EH.Emp_ID = DS.Emp_ID "
            strSQL = strSQL & "			AND EH.System_Code = DS.System_Code	"
            strSQL = strSQL & "		AND EH.Company_Code = DS.Company_Code	"
            strSQL = strSQL & "		WHERE Request_Type IN ('N','R','D','S')	 "
            strSQL = strSQL & "				AND (EH.System_Code =  @system_code OR   @system_code is null) "
            strSQL = strSQL & "				AND (EH.Dept_Code =  @department_code OR  @department_code is null) "
            strSQL = strSQL & "				AND (EH.emp_id =  @emp_id OR  @emp_id is null) "
            strSQL = strSQL & "				AND (D.OrgStruct_Code =  @orgstruct_code OR  @orgstruct_code is null) "
            strSQL = strSQL & "		) as Report "
            strSQL = strSQL & "		WHERE (	Report.User_ID IN (SELECT Emp_ID  FROM Employee_Head WHERE Reporting_To = @current_user OR HOD_ID  = @current_user OR Emp_ID = @current_user) "
            strSQL = strSQL & "				OR Report.System_Code IN (SELECT System_Code FROM Master_System WHERE Approver1_By =  @current_user ) "
            strSQL = strSQL & "				OR 1 IN (SELECT 1 FROM User_Group WHERE Group_Code IN ('TOPMGMT','ALLMODULES','LIMITEDADMIN') AND User_ID = @current_user ) "
            strSQL = strSQL & "			)	 "

            strSQL = strSQL & "		ORDER BY 1,2,3,4 "

            '------------------------------------------------------------------------------------------------



            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@system_code", IIf(rStrSystemCode = "", DBNull.Value, rStrSystemCode))
            sqlCmd.Parameters.AddWithValue("@department_code", IIf(rStrDepartmentCode = "", DBNull.Value, rStrDepartmentCode))
            sqlCmd.Parameters.AddWithValue("@emp_id", IIf(rStrEmployeeID = "", DBNull.Value, rStrEmployeeID))
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode))
            sqlCmd.Parameters.AddWithValue("@current_user", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)


        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUsers"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis
    End Function

    Public Shared Function GetUserSystemAccessReportData(ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSeparatorType As String) As DataSet
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim blnAdmin As Boolean = (From obj In UserManager.GetUserGroups(GeneralManager.GetCurrentUserID, New MessageObject, "") Where obj.Group_Code = "ALLMODULES" Or obj.Group_Code = "LIMITEDADMIN").Any()

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try


            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
        Select 
          COALESCE(c.System_Description, a.System_Code) as [Application Name],           
	        b.Emp_ID as [Employee ID], 
	        b.Emp_Name as [Employee Name], 
	        b.Designation, 
          d.Emp_Name as [Reporting To],
          e.Short_Name as [Employee Company], 
	        COALESCE(f.Dept_Description, b.Dept_Code, '') as [Employee Department],
	        ISNULL(a.Login_User_ID, a.User_ID)  as [User ID],
	        SUBSTRING((
		        STUFF((select @SeparatorType +' ' + mur.Description AS [text()]
		        from ExternalApp_UserRole ur
			        JOIN ExternalApp_Master_UserRole mur on ur.Company_Code = mur.Company_Code and mur.Code = ur.UserRole_Code  and mur.System_Code = ur.System_Code
		        WHERE ur.Company_code = a.Company_Code and a.System_Code = ur.System_Code And a.User_ID = ur.User_ID
		        For XML PATH (''), TYPE).value('.', 'VARCHAR(MAX)'),1,0,'') 
	        ) , @SeparatorWidth,10000) as [Role] </string>.Value

            If blnAdmin Then
                strSQL &= <string>
          ,(Select Top 1 LastUpdated_Date From Request_Head 
            Where Emp_ID = a.Emp_ID And System_Code = a.System_Code
              And Request_Type = 'N' And Request_Status= 'F' order by 1)as [Activate Date],
          Case When a.Status = 'I' Then isnull((Select Top 1 LastUpdated_Date From Request_Head 
            Where Emp_ID = a.Emp_ID And System_Code = a.System_Code
              And Request_Type in ('D','S') And Request_Status= 'F' order by 1 desc),a.LastUpdated_Date) Else null End as [Deactivate Date] 
                 </string>.Value
            End If

            strSQL &= <string>
	        From ExternalApp_User a
	        join Employee_Head b on a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID
	        left join Master_System c on a.Company_Code = c.Company_Code and a.System_Code = c.System_Code 
	        left join Employee_Head d on a.Company_Code = d.Company_Code and b.Reporting_To = d.Emp_ID
	        left join OrgStruct_Head e on a.Company_Code = e.Company_Code and b.OrgStruct_Code = e.OrgStruct_Code
	        left join OrgStruct_Dept f on a.Company_Code = f.Company_Code and b.Dept_Code = f.Dept_Code and f.OrgStruct_Code = e.OrgStruct_Code
        Where a.Company_Code = @company_code 
          And (a.Status = @status Or @status = '')
          And (a.System_Code = @system_code or @system_code is null)
          And (b.Dept_Code = @department_code or @department_code is null)
          And (b.OrgStruct_Code = @orgstruct_code or @orgstruct_code is null)
          And (a.Emp_ID = @emp_id or @emp_id is null)
          And (
            a.Emp_ID in (select Emp_ID FROM Employee_Head WHERE Company_Code = @company_code and Reporting_To = @current_user OR HOD_ID = @current_user OR Emp_ID = @current_user)
            OR a.System_Code IN (select System_Code FROM Master_System WHERE Approver1_By =  @current_user)
            OR @current_user IN (select User_ID FROM User_Group WHERE Group_Code IN ('TOPMGMT','ALLMODULES','LIMITEDADMIN','HRGROUP') and cast(getdate() as date) between cast(isnull(Active_From,'1-jan-1900') as date) and cast(isnull(Active_Until,'31-Dec-2099') as date))
          )
          and c.Status = 'A' 
      --- get default RCS,Travel first time request 
      Union 
        Select 
         COALESCE(c.System_Description, a.System_Code) as [Application Name], 
         b.Emp_ID as [Employee ID], 	
         b.Emp_Name as [Employee Name], 
         b.Designation, 
         d.Emp_Name as [Reporting To],
         e.Short_Name as [Employee Company], 
         COALESCE(f.Dept_Description, b.Dept_Code, '') as [Employee Department],
         u.User_ID as [User ID],
         ISNULL(SUBSTRING((
	        STUFF((Select @SeparatorType + ' ' + mur.Description AS [text()]
	        From ExternalApp_UserRole ur
		        JOIN ExternalApp_Master_UserRole mur on ur.Company_Code = mur.Company_Code and mur.Code = ur.UserRole_Code  and a.System_Code = mur.System_Code
	        Where ur.Company_code = a.Company_Code and a.System_Code = ur.System_Code And u.User_ID = ur.User_ID
	        For XML PATH (''), TYPE).value('.', 'VARCHAR(MAX)'),1,0,'')
         ) , @SeparatorWidth,10000),'') as Role 
         </string>.Value

            If blnAdmin Then
                strSQL &= <string>
        ,a.LastUpdated_Date as [Activate Date],
        (Select LastUpdated_Date From ExternalApp_User as ex Where USER_ID=u.User_ID  AND System_Code =a.System_Code And Status='I') as [Deactivate Date]
                </string>.Value
            End If

            strSQL &= <string> 
        From Request_Head  a	
        Join Employee_Head b on a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID
        Left Join User_Head u on a.Company_Code = u.Company_Code and a.Emp_ID = u.Emp_ID 
        Left Join Master_System c on a.Company_Code = c.Company_Code and a.System_Code = c.System_Code
        Left Join Employee_Head d on a.Company_Code = d.Company_Code and b.Reporting_To = d.Emp_ID
        Left Join OrgStruct_Head e on a.Company_Code = e.Company_Code and b.OrgStruct_Code = e.OrgStruct_Code
        Left Join OrgStruct_Dept f on a.Company_Code = f.Company_Code and b.Dept_Code = f.Dept_Code and f.OrgStruct_Code = e.OrgStruct_Code
        Where a.Company_Code = @company_code 
          And (a.Status = @status Or @status = '')
          And (a.System_Code In (Select System_Code From OrgStruct_DefaultSys Where System_Code=a.System_Code and OrgStruct_Code=e.OrgStruct_Code))
          And (a.System_Code = @system_code  Or @system_code = '')  
          And (b.OrgStruct_Code = @orgstruct_code  Or @orgstruct_code = '')  
          And (b.Dept_Code = @department_code  Or @department_code = '')
          And a.Request_Type ='N' And a.Request_Status = 'F'
          And (a.Emp_ID = @emp_id or @emp_id = '')
          And (
           a.Emp_ID in (select Emp_ID FROM Employee_Head WHERE Company_Code = @company_code  and Reporting_To = @current_user  OR HOD_ID = @current_user )
           OR a.System_Code IN (select System_Code FROM Master_System WHERE Approver1_By =  @current_user )
           OR @current_user  IN (select User_ID FROM User_Group WHERE Group_Code IN ('TOPMGMT','ALLMODULES','LIMITEDADMIN','REQUESTERCMN') and cast(getdate() as date) between cast(isnull(Active_From,'1-jan-1900') as date) and cast(isnull(Active_Until,'31-Dec-2099') as date))
          )
          And (Select COUNT(Emp_ID) From ExternalApp_User Where System_Code = a.System_Code  And Emp_ID = a.Emp_ID )  = 0

        Order By [Application Name], [Employee ID]

      </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.CommandTimeout = 120
            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status", rStrStatus)
            sqlCmd.Parameters.AddWithValue("@system_code", IIf(rStrSystemCode = "", DBNull.Value, rStrSystemCode))
            sqlCmd.Parameters.AddWithValue("@department_code", IIf(rStrDepartmentCode = "", DBNull.Value, rStrDepartmentCode))
            sqlCmd.Parameters.AddWithValue("@emp_id", IIf(rStrEmployeeID = "", DBNull.Value, rStrEmployeeID))
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode))
            sqlCmd.Parameters.AddWithValue("@current_user", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@SeparatorType", rStrSeparatorType)
            sqlCmd.Parameters.AddWithValue("@SeparatorWidth", rStrSeparatorType.Length + 2)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)


        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUsers"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis
    End Function

    Public Shared Function GetBankTokenReportData(ByVal rStrBank As String, ByVal rStrEntityGroupCode As String, ByVal rStrEntityCode As String, ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As DataSet
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""
        Dim i As Integer = 0

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try


            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>

       select DISTINCT a.Company_Code,a.BankToken_SysNo, a.BankToken_RefNo, e.Emp_ID, f.Emp_Name, a.IsPassword,
	          g.Description as Group_ID, k.OrgStruct_Description as OrgStruct_Desc, i.Description as Bank_Desc, j.Description as Location_Desc,
	          l.Description as AccessRight_Desc,
	          (select top 1  Status_Date from Handover_Item_Detail_History hh where hh.Handover_SysNo = c.Handover_SysNo and hh.Item_SysNo = c.Item_SysNo and hh.HandoverItemDetail_Status = 'I' order by Creation_Date  desc) Issue_date, 
	          m.Description HandoverDetail_Status, (select top 1  Status_Date from Handover_Item_Detail_History hh where hh.Handover_SysNo = c.Handover_SysNo and hh.Item_SysNo = c.Item_SysNo and hh.HandoverItemDetail_Status in ('D','L','R')  order by Creation_Date  desc) Status_Date,
          e.Request_RefNo, d.Handover_RefNo 

           from Item_BankToken_Head a
          LEFT JOIN Item_BankToken_Detail b on b.Company_Code = a.Company_Code and b.BankToken_SysNo = a.BankToken_SysNo
          JOIN Handover_Item_Detail c ON c.Company_Code = a.Company_Code and a.BankToken_SysNo = c.Item_SysNo and c.HandoverItemDetail_Status = 'I'
          LEFT JOIN Handover_Item_Head d ON d.Company_Code = c.Company_Code and d.Handover_SysNo = c.Handover_SysNo and d.Status = 'A'
          LEFT JOIN Request_Item_Head e on e.Company_Code = d.Company_Code and e.Request_SysNo = d.Request_SysNo
          LEFT JOIN Employee_Head f on f.Company_Code = e.Company_Code and f.Emp_ID = e.Emp_ID 
          LEFT JOIN Master_BankTokenEntityGroup g on g.Company_Code = a.Company_Code and g.Code = a.EntityGroup_Code 
          LEFT JOIN Master_BankTokenEntityGroupDetail h on h.Company_Code = b.Company_Code and h.EntityGroup_Code = a.EntityGroup_Code and h.GroupDetail_SysNo = b.GroupDetail_SysNo 
          LEFT JOIN Master_BankTokenBank i on i.Company_Code = h.Company_Code and i.Code = h.Bank_Code 
          LEFT JOIN Master_BankTokenBankLocation j on j.Company_Code = h.Company_Code and j.Code = h.Location_Code 
          LEFT JOIN OrgStruct_Head k on k.Company_Code = h.Company_Code and k.OrgStruct_Code = h.OrgStruct_Code 
          LEFT JOIN SYS_BankTokenAccessRight l on l.Company_Code = b.Company_Code and l.Code = b.AccessRight_Code and l.Culture_Code = 'en-US'
          LEFT JOIN SYS_HandoverItemDetailStatus m on m.Company_Code = c.Company_Code and m.Code = c.HandoverItemDetail_Status and m.Culture_Code = 'en-US' 
          WHERE 	(h.Bank_Code = @bank_code OR @bank_code is null)
		          AND	(a.EntityGroup_Code = @entitygroup_code  OR @entitygroup_code is null)
		          AND (h.OrgStruct_Code = @entity_code OR @entity_code is null)
		          AND (f.emp_id =  @emp_id OR  @emp_id is null) 
          and h.Status = 'A'
      </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@bank_code", IIf(rStrBank = "", DBNull.Value, rStrBank))
            sqlCmd.Parameters.AddWithValue("@entitygroup_code", IIf(rStrEntityGroupCode = "", DBNull.Value, rStrEntityGroupCode))
            sqlCmd.Parameters.AddWithValue("@entity_code", IIf(rStrEntityCode = "", DBNull.Value, rStrEntityCode))
            sqlCmd.Parameters.AddWithValue("@emp_id", IIf(rStrEmployeeID = "", DBNull.Value, rStrEmployeeID))
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUsers"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis
    End Function

    Public Shared Function GetEmployeeData(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                        ByVal rStrPseudoID As String, ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByVal rStrStatus As String,
                                        ByVal rStrReportingTo As String, ByVal rStrHODID As String, ByVal rStrJoinedDateFrom As String,
                                        ByVal rStrJoinedDateTo As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""

        Dim objHRGroup As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHR, rObjMessage)


        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = 0
            '------------------------------------------------------------------------------------------------
            'Own Department : employee list under own department and employee itself
            strSQL = <string>
        SELECT DISTINCT a.Emp_ID as [Employee ID],a.Emp_Name as [Employee Name], a.Alias_Name as [Alias Name],a.BankAccount_Name as [Bank Account Name], 
                        a.Joined_Date as [Joined Date],c.OrgStruct_Description as Company, d.Dept_Description as Department, g.Description as [UAM Access],a.Designation AS Position,
                        e.Emp_Name as [Supervisor Name],
              </string>.Value()


            If (GeneralManager.ReportingTo_Secondary = "Y") AndAlso GeneralManager.CheckColumnExists(GeneralManager.GetConnectionString, "Employee_Head", "Reporting_To_Sec") Then
                strSQL = strSQL +
                <string>
                    e1.Emp_Name as [Supervisor 2 Name],
                </string>.Value()
            End If

            strSQL = strSQL +
                <string> f.Emp_Name as [HOD Name], a.Emp_Group as [Group], a.Ext_Number as Ext,a.DID_Number as DID, a.Phone_Number as [Mobile Phone], <%= IIf(GeneralManager.GetEmployeeLocationMaster(), "i.Description as Location,", "a.Location as Location,") %> a.AD_Acct as [AD Account], 
                        <%= IIf(GeneralManager.GetBuildingAccessCardVisibility(), "a.Building_Access_Card as [Building Access Card],a.AccessCardHandover_Date as [Access Card Handover Date],", " ") %>
                    <%= IIf(GeneralManager.GetEmployeeCardVisibility(), "a.Employee_Card as [Employee Card], a.EmployeeCardHandover_Date as [Employee Card Handover Date],", " ") %>  
                        a.Remarks,a.Status,a.OfficialLast_Date as [Official Last Date],a.PhysicalLast_Date as [Physical Last Date] , isnull(j.Description,'') as [Required Email], 
                <%= IIf(GeneralManager.GetEmployeeBankAccountNo() = GeneralManager.GetYesCode And objHRGroup IsNot Nothing, "  isnull(Cast(a.BankAccount_No as varchar),'')  as [Bank Account No],", " ") %>
                    <%= IIf(GeneralManager.GetEmployeeBankAccountBankCode() = GeneralManager.GetYesCode And objHRGroup IsNot Nothing, "k.Description as [Bank Name], k.ACHBank_Code as [ACH Bank Code],", " ") %>
                    <%= IIf(GeneralManager.GetEmployeeBankAccountBranchCode() = GeneralManager.GetYesCode And objHRGroup IsNot Nothing, "l.Branch_Description as [Branch Name], l.ACHBranch_Code as [ACH Branch Code],", " ") %>  

                        STUFF((SELECT ';' + Email as [text()] FROM Employee_Email em WHERE a.emp_id = em.emp_id FOR XML PATH('')),1,1,'') as Email
        FROM   Employee_Head as a 
                LEFT JOIN SYS_EmployeeHeadStatus AS b ON a.Company_Code = b.Company_Code AND a.Status = b.Code AND b.Culture_Code = @culture_code 
                LEFT JOIN OrgStruct_Head AS c         ON a.Company_Code = c.Company_Code AND a.OrgStruct_Code = c.OrgStruct_Code
                LEFT JOIN OrgStruct_Dept AS d         ON a.Company_Code = d.Company_Code AND a.OrgStruct_Code = d.OrgStruct_Code AND a.Dept_Code = d.Dept_Code  
                LEFT JOIN Employee_Head AS e              ON a.Company_Code = e.Company_Code AND a.Reporting_To = e.Emp_ID 
                  </string>.Value()

            If (GeneralManager.ReportingTo_Secondary = "Y") AndAlso GeneralManager.CheckColumnExists(GeneralManager.GetConnectionString, "Employee_Head", "Reporting_To_Sec") Then
                strSQL = strSQL +
                <string>
                    LEFT JOIN Employee_Head AS e1 ON a.Company_Code = e1.Company_Code AND a.Reporting_To_Sec = e1.Emp_ID 
                </string>.Value()
            End If


            strSQL = strSQL +
                <string>
                Left Join Employee_Head AS f              ON a.Company_Code = f.Company_Code And a.HOD_ID = f.Emp_ID
                Left JOIN SYS_PositionType AS g       ON a.Company_Code = g.Company_Code AND a.Position_type = g.Code AND g.Culture_Code=@culture_code
                LEFT JOIN Master_EmployeeLocation as i ON i.Company_Code = a.Company_Code AND i.Location_ID = a.Location_Code 
                LEFT JOIN SYS_YesNo as j on a.Required_Email = j.Code and j.Culture_Code=@culture_code 
                 				LEFT JOIN Master_Branch as k on a.BankAccount_BankCode = k.Bank_Code and a.BankAccount_BranchCode = k.Branch_Code and k.Is_Active = 1
				LEFT JOIN Master_BankBranch as l on l.ACHBranch_Code = a.BankAccount_ACHBranchCode and l.Bank_code = a.BankAccount_BankCode and l.Branch_Code = a.BankAccount_BranchCode and l.Status = 'A' 
        WHERE  (a.Company_Code = @company_code) 
                AND (a.Emp_ID       like @emp_id) 
                AND (a.Emp_Name     like @emp_name) 
                AND (a.Pseudo_ID    like @pseudo_id) 
                AND CONVERT(varchar,a.Joined_Date,112) BETWEEN convert(varchar,cast(ISNULL(@joined_date_from,'1-Jan-1990') as DATE),112) AND convert(varchar,cast(ISNULL(@joined_date_to,'31-Dec-2099') as DATE),112)
                AND (a.OrgStruct_Code   = @orgstruct_code OR @orgstruct_code is null)  
                AND (a.Dept_code   = @Dept_code OR @Dept_code is null)  
                AND (a.Status       = @status OR @status is null)  
                AND ((a.Reporting_To = @reporting_to or @reporting_to is null) AND (a.HOD_ID =@hod_id or @hod_id is null))             

          UNION
          --Own Department : combine with transfer employee which has 'P' status 

          SELECT a.Emp_ID as [Employee ID],a.Emp_Name as [Employee Name], a.Alias_Name as [Alias Name],a.BankAccount_Name as [Bank Account Name],
                 a.Joined_Date as [Joined Date],c.OrgStruct_Description as Company, d.Dept_Description as Department, g.Description as [UAM Access],a.Designation As Position,
                 e.Emp_Name as [Supervisor Name],
                    </string>.Value()

            If (GeneralManager.ReportingTo_Secondary = "Y") AndAlso GeneralManager.CheckColumnExists(GeneralManager.GetConnectionString, "Employee_Head", "Reporting_To_Sec") Then
                strSQL = strSQL +
                <string>
                    e1.Emp_Name as [Supervisor 2 Name],
                </string>.Value()
            End If

            strSQL = strSQL +
                <string>
                f.Emp_Name as [HOD Name], a.Emp_Group as [Group], a.Ext_Number as Ext,a.DID_Number as DID, a.Phone_Number as [Mobile Phone], <%= IIf(GeneralManager.GetEmployeeLocationMaster(), "i.Description as Location,", "a.Location as Location,") %> a.AD_Acct as [AD Account], 
                 <%= IIf(GeneralManager.GetBuildingAccessCardVisibility(), "a.Building_Access_Card as [Building Access Card],a.AccessCardHandover_Date as [Access Card Handover Date],", " ") %>
                    <%= IIf(GeneralManager.GetEmployeeCardVisibility(), "a.Employee_Card as [Employee Card], a.EmployeeCardHandover_Date as [Employee Card Handover Date],", " ") %>  
                 a.Remarks,a.Status,a.OfficialLast_Date as [Official Last Date],a.PhysicalLast_Date as [Physical Last Date],isnull(j.Description,'') as [Required Email],
                 <%= IIf(GeneralManager.GetEmployeeBankAccountNo() = GeneralManager.GetYesCode And objHRGroup IsNot Nothing, "isnull(Cast(a.BankAccount_No as varchar),'') as [Bank Account No],", " ") %>
                    <%= IIf(GeneralManager.GetEmployeeBankAccountBankCode() = GeneralManager.GetYesCode And objHRGroup IsNot Nothing, "k.Description as [Bank Name], k.ACHBank_Code as [ACH Bank Code],", " ") %>
                    <%= IIf(GeneralManager.GetEmployeeBankAccountBranchCode() = GeneralManager.GetYesCode And objHRGroup IsNot Nothing, "l.Branch_Description as [Branch Name], l.ACHBranch_Code as [Branch Code],", " ") %>  
                STUFF((SELECT ',' + Email as [text()] FROM Employee_Email em WHERE a.emp_id = em.emp_id FOR XML PATH('')),1,1,'') as Email
          FROM   Employee_Head as a 
                INNER JOIN Employee_TransferHistory h  ON a.Company_Code = h.Company_Code AND h.Emp_ID = a.Emp_ID AND h.Status = @transfer_pendingstatus 
                LEFT  JOIN SYS_EmployeeHeadStatus as b ON a.Company_Code = b.Company_Code AND a.Status = b.Code   AND b.Culture_Code = @culture_code 
                LEFT  JOIN OrgStruct_Head as c         ON a.Company_Code = c.Company_Code AND a.OrgStruct_Code = c.OrgStruct_Code  
                LEFT  JOIN OrgStruct_Dept AS d         ON a.Company_Code = d.Company_Code AND a.OrgStruct_Code = d.OrgStruct_Code AND a.Dept_Code = d.Dept_Code  
                LEFT  JOIN Employee_Head AS e              ON a.Company_Code = e.Company_Code AND a.Reporting_To = e.Emp_ID
                    </string>.Value()

            If (GeneralManager.ReportingTo_Secondary = "Y") AndAlso GeneralManager.CheckColumnExists(GeneralManager.GetConnectionString, "Employee_Head", "Reporting_To_Sec") Then
                strSQL = strSQL +
                <string>
                    LEFT JOIN Employee_Head AS e1 ON a.Company_Code = e1.Company_Code AND a.Reporting_To_Sec = e1.Emp_ID 
                </string>.Value()
            End If


            strSQL = strSQL +
                <string>
                    LEFT  JOIN Employee_Head AS f              ON a.Company_Code = f.Company_Code AND a.HOD_ID = f.Emp_ID
                LEFT  JOIN SYS_PositionType AS g       ON a.Company_Code = g.Company_Code AND a.Position_type = g.Code AND g.Culture_Code=@culture_code
              LEFT JOIN Master_EmployeeLocation as i ON i.Company_Code = a.Company_Code AND i.Location_ID = a.Location_Code 
                 LEFT JOIN SYS_YesNo as j on a.Required_Email = j.Code and j.Culture_Code=@culture_code 
                 				LEFT JOIN Master_Branch as k on a.BankAccount_BankCode = k.Bank_Code and a.BankAccount_BranchCode = k.Branch_Code and k.Is_Active = 1
				LEFT JOIN Master_BankBranch as l on l.ACHBranch_Code = a.BankAccount_ACHBranchCode and l.Bank_code = a.BankAccount_BankCode and l.Branch_Code = a.BankAccount_BranchCode and l.Status = 'A' 
          WHERE  (a.Company_Code = @company_code)  
                AND (a.Emp_ID       like @emp_id)  
                AND (a.Emp_Name     like @emp_name)  
                AND (a.Pseudo_ID    like @pseudo_id)  
                AND CONVERT(varchar,a.Joined_Date,112) BETWEEN convert(varchar,cast(ISNULL(@joined_date_from,'1-Jan-1990') as DATE),112) AND convert(varchar,cast(ISNULL(@joined_date_to,'31-Dec-2099') as DATE),112)
               AND (a.OrgStruct_Code   = @orgstruct_code OR @orgstruct_code is null)  
                AND (a.Dept_Code   = @Dept_Code OR @Dept_Code is null)  
                AND (a.Status       = @status or @status is null)  
                AND ((h.Reporting_To = @reporting_to or @reporting_to is null) AND (h.HOD_ID =@hod_id or @hod_id is null)) 
          Order By a.Emp_ID
          </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", "%" & rStrEmployeeID & "%")
            sqlCmd.Parameters.AddWithValue("@emp_name", "%" & rStrEmployeeName & "%")
            sqlCmd.Parameters.AddWithValue("@pseudo_id", "%" & rStrPseudoID & "%")
            sqlCmd.Parameters.AddWithValue("@joined_date_from", IIf(rStrJoinedDateFrom = "", DBNull.Value, GeneralManager.GetFormattedDate(rStrJoinedDateFrom)))
            sqlCmd.Parameters.AddWithValue("@joined_date_to", IIf(rStrJoinedDateTo = "", DBNull.Value, GeneralManager.GetFormattedDate(rStrJoinedDateTo)))
            sqlCmd.Parameters.AddWithValue("@orgstruct_code", IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode))
            sqlCmd.Parameters.AddWithValue("@Dept_Code", IIf(rStrDeptCode = "", DBNull.Value, rStrDeptCode))
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            sqlCmd.Parameters.AddWithValue("@hod_id", IIf(rStrHODID = "", DBNull.Value, rStrHODID))
            sqlCmd.Parameters.AddWithValue("@reporting_to", IIf(rStrReportingTo = "", DBNull.Value, rStrReportingTo))
            sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@transfer_pendingstatus", GeneralManager.GetStatusPending)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

            'dtsThis.Tables(0).Columns.Add("BankAccountNo")
            'dtsThis.Tables(0).Columns.Add("BankAccountNoWithSpace", GetType(String))
            'For Each row As DataRow In dtsThis.Tables(0).Rows
            '  row.Item("BankAccountNo") = "=CHAR(048)&" + row.Item("Bank Account No").ToString()
            '  row.Item("BankAccountNoWithSpace") = "=CHAR(048)&" + row.Item("Bank Account No").ToString()
            'Next

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployees"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function
    Public Shared Function GetEmployeeBankData(ByVal rStrCompanyCode As String,
                                      ByVal rStrEmployeeID As String,
                                      ByVal rStrEmployeeName As String,
                                      ByVal rStrStatus As String,
                                      ByVal rStrJoinedDateFrom As String,
                                      ByVal rStrJoinedDateTo As String,
                                      ByVal rStrBankAccountStatus As String,
                                      ByVal rStrBankAccountName As String,
                                      ByVal rStrBankAccountBranch As String,
                                      ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""


        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = 0
            '------------------------------------------------------------------------------------------------
            'Own Department : employee list under own department and employee itself
            strSQL = <string>
        SELECT DISTINCT a.Emp_ID as [Employee ID]
                        ,a.Emp_Name as [Employee Name]
                        ,a.Joined_Date as [Joined Date]
                        ,a.Status
                        ,a.BankAccount_Status as [Bank Account Status]
                        ,a.BankAccount_Name as [Bank Account Name]
                        ,mb.Bank_Short_Name As [Bank Name]
                        ,mbb.ACHBranch_Code as [ACH Branch Code]
                        ,mbb.Branch_Description as [Branch Name]
                        ,a.BankAccount_BranchCode as [Branch Code]
                        ,mbb.Swift_Code As [Swift Code]
                        ,a.BankAccount_No as [Bank Account No]
        FROM   Employee_Head as a 
                Left Join Master_Bank mb on mb.Bank_Code = a.BankAccount_BankCode 
                Left Join Master_BankBranch mbb On mbb.Bank_Code = a.BankAccount_BankCode And mbb.Branch_Code = a.BankAccount_BranchCode And mbb.ACHBranch_Code = a.BankAccount_ACHBranchCode 
        WHERE  (a.Company_Code = @company_code) 
                AND (a.Emp_ID       like @emp_id) 
                AND (a.Emp_Name     like @emp_name) 
                AND CONVERT(varchar,a.Joined_Date,112) BETWEEN convert(varchar,cast(ISNULL(@joined_date_from,'1-Jan-1990') as DATE),112) AND convert(varchar,cast(ISNULL(@joined_date_to,'31-Dec-2099') as DATE),112)    
                AND (a.Status       = @status OR @status is null)  
                And (a.BankAccount_Status = @BankAccount_Status Or @BankAccount_Status Is null) 
                And (mb.Bank_Short_Name Like @Bank_Short_Name Or @Bank_Short_Name Is null) 
                And (mbb.Branch_Description Like @Branch_Description Or @Branch_Description Is null)        

          UNION
          --Own Department : combine with transfer employee which has 'P' status 
          SELECT DISTINCT a.Emp_ID as [Employee ID]
                        ,a.Emp_Name as [Employee Name]
                        ,a.Joined_Date as [Joined Date]
                        ,a.Status
                        ,a.BankAccount_Status as [Bank Account Status]
                        ,a.BankAccount_Name as [Bank Account Name]
                        ,mb.Bank_Short_Name As [Bank Name]
                        ,mbb.ACHBranch_Code as [ACH Branch Code]
                        ,mbb.Branch_Description as [Branch Name]
                        ,a.BankAccount_BranchCode as [Branch Code]
                        ,mbb.Swift_Code As [Swift Code]
                        ,a.BankAccount_No as [Bank Account No]
          FROM   Employee_Head as a 
                INNER JOIN Employee_TransferHistory h  ON a.Company_Code = h.Company_Code AND h.Emp_ID = a.Emp_ID AND h.Status = @transfer_pendingstatus 
                Left Join Master_Bank mb on mb.Bank_Code = a.BankAccount_BankCode 
                Left Join Master_BankBranch mbb On mbb.Bank_Code = a.BankAccount_BankCode And mbb.Branch_Code = a.BankAccount_BranchCode And mbb.ACHBranch_Code = a.BankAccount_ACHBranchCode 
          WHERE  (a.Company_Code = @company_code)  
                AND (a.Emp_ID       like @emp_id) 
                AND (a.Emp_Name     like @emp_name) 
                AND CONVERT(varchar,a.Joined_Date,112) BETWEEN convert(varchar,cast(ISNULL(@joined_date_from,'1-Jan-1990') as DATE),112) AND convert(varchar,cast(ISNULL(@joined_date_to,'31-Dec-2099') as DATE),112)    
                AND (a.Status       = @status OR @status is null)  
                And (a.BankAccount_Status = @BankAccount_Status Or @BankAccount_Status Is null) 
                And (mb.Bank_Short_Name Like @Bank_Short_Name Or @Bank_Short_Name Is null) 
                And (mbb.Branch_Description Like @Branch_Description Or @Branch_Description Is null)    
          Order By a.Emp_ID
          </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", "%" & rStrEmployeeID & "%")
            sqlCmd.Parameters.AddWithValue("@emp_name", "%" & rStrEmployeeName & "%")
            sqlCmd.Parameters.AddWithValue("@joined_date_from", IIf(rStrJoinedDateFrom = "", DBNull.Value, GeneralManager.GetFormattedDate(rStrJoinedDateFrom)))
            sqlCmd.Parameters.AddWithValue("@joined_date_to", IIf(rStrJoinedDateTo = "", DBNull.Value, GeneralManager.GetFormattedDate(rStrJoinedDateTo)))
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@transfer_pendingstatus", GeneralManager.GetStatusPending)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlCmd.Parameters.AddWithValue("@BankAccount_Status", IIf(String.IsNullOrEmpty(rStrBankAccountStatus), DBNull.Value, rStrBankAccountStatus))
            sqlCmd.Parameters.AddWithValue("@Bank_Short_Name", IIf(String.IsNullOrEmpty(rStrBankAccountName), DBNull.Value, "%" & rStrBankAccountName & "%"))
            sqlCmd.Parameters.AddWithValue("@Branch_Description", IIf(String.IsNullOrEmpty(rStrBankAccountBranch), DBNull.Value, "%" & rStrBankAccountBranch & "%"))
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

            'dtsThis.Tables(0).Columns.Add("BankAccountNo")
            'dtsThis.Tables(0).Columns.Add("BankAccountNoWithSpace", GetType(String))
            'For Each row As DataRow In dtsThis.Tables(0).Rows
            '  row.Item("BankAccountNo") = "=CHAR(048)&" + row.Item("Bank Account No").ToString()
            '  row.Item("BankAccountNoWithSpace") = "=CHAR(048)&" + row.Item("Bank Account No").ToString()
            'Next

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingEmployees"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function


    Public Shared Function GetEmployeeBankTokenReportData(ByVal rStrBank As String, ByVal rStrEntityGroupCode As String, ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As DataSet
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""
        Dim i As Integer = 0

        Dim blnViewAll As Boolean = (From obj As User In UserManager.GetUserGroups(GeneralManager.GetCurrentUserID, rObjMessage, "") Where {GeneralManager.GetGroupItemProviderCS, GeneralManager.GetGroupItemReviewerCS, GeneralManager.GetGroupAllModules}.Contains(obj.Group_Code)).Any()

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try


            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>

       select DISTINCT a.Company_Code,a.BankToken_SysNo, a.BankToken_RefNo, e.Emp_ID, f.Emp_Name, a.IsPassword,
	          g.Description as Group_ID, k.OrgStruct_Description as OrgStruct_Desc, i.Description as Bank_Desc, j.Description as Location_Desc,
	          l.Description as AccessRight_Desc,
	          (select top 1  Status_Date from Handover_Item_Detail_History hh where hh.Handover_SysNo = c.Handover_SysNo and hh.Item_SysNo = c.Item_SysNo and hh.HandoverItemDetail_Status = 'I' order by Creation_Date  desc) Issue_date, 
	          m.Description HandoverDetail_Status, (select top 1  Status_Date from Handover_Item_Detail_History hh where hh.Handover_SysNo = c.Handover_SysNo and hh.Item_SysNo = c.Item_SysNo and hh.HandoverItemDetail_Status in ('D','L','R')  order by Creation_Date  desc) Status_Date,
          e.Request_RefNo, d.Handover_RefNo 

           from Item_BankToken_Head a
          LEFT JOIN Item_BankToken_Detail b on b.Company_Code = a.Company_Code and b.BankToken_SysNo = a.BankToken_SysNo
          JOIN Handover_Item_Detail c ON c.Company_Code = a.Company_Code and a.BankToken_SysNo = c.Item_SysNo and c.HandoverItemDetail_Status = 'I'
          LEFT JOIN Handover_Item_Head d ON d.Company_Code = c.Company_Code and d.Handover_SysNo = c.Handover_SysNo and d.Status = 'A'
          LEFT JOIN Request_Item_Head e on e.Company_Code = d.Company_Code and e.Request_SysNo = d.Request_SysNo
          LEFT JOIN Employee_Head f on f.Company_Code = e.Company_Code and f.Emp_ID = e.Emp_ID 
          LEFT JOIN Master_BankTokenEntityGroup g on g.Company_Code = a.Company_Code and g.Code = a.EntityGroup_Code 
          LEFT JOIN Master_BankTokenEntityGroupDetail h on h.Company_Code = b.Company_Code and h.EntityGroup_Code = a.EntityGroup_Code and h.GroupDetail_SysNo = b.GroupDetail_SysNo 
          LEFT JOIN Master_BankTokenBank i on i.Company_Code = h.Company_Code and i.Code = h.Bank_Code 
          LEFT JOIN Master_BankTokenBankLocation j on j.Company_Code = h.Company_Code and j.Code = h.Location_Code 
          LEFT JOIN OrgStruct_Head k on k.Company_Code = h.Company_Code and k.OrgStruct_Code = h.OrgStruct_Code 
          LEFT JOIN SYS_BankTokenAccessRight l on l.Company_Code = b.Company_Code and l.Code = b.AccessRight_Code and l.Culture_Code = 'en-US'
          LEFT JOIN SYS_HandoverItemDetailStatus m on m.Company_Code = c.Company_Code and m.Code = c.HandoverItemDetail_Status and m.Culture_Code = 'en-US' 
          WHERE (h.Bank_Code = @bank_code OR @bank_code is null)
		          AND	(a.EntityGroup_Code = @entitygroup_code  OR @entitygroup_code is null)
              and h.Status = 'A'
      </string>.Value()
            If blnViewAll Then
                strSQL &= "  AND (f.emp_id =  @emp_id OR  @emp_id is null) "
            Else
                If Not String.IsNullOrEmpty(rStrEmployeeID) Then
                    strSQL &= "  AND (f.emp_id =  @emp_id) "
                Else
                    strSQL &= "  AND (f.Reporting_To =  @user_id OR f.HOD_ID = @user_id ) "
                End If
            End If

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@bank_code", IIf(rStrBank = "", DBNull.Value, rStrBank))
            sqlCmd.Parameters.AddWithValue("@entitygroup_code", IIf(rStrEntityGroupCode = "", DBNull.Value, rStrEntityGroupCode))
            sqlCmd.Parameters.AddWithValue("@emp_id", IIf(rStrEmployeeID = "", DBNull.Value, rStrEmployeeID))
            sqlCmd.Parameters.AddWithValue("@user_id", GeneralManager.GetCurrentUserID)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUsers"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis
    End Function

    Public Shared Function GetOutstandingRequestbyDays(ByVal rStrConn As String, ByVal rIntDays As Integer, ByRef rObjMessage As MessageObject) As List(Of Approval)

        Dim lsApproval As New List(Of Approval)
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConn)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
            select 'S' as [Type], r.Request_ID, r.Request_ID as Request_RefNo,  r.Emp_ID,Convert(date,r.Creation_Date) as Creation_Date, Convert(date,DATEADD(DAY, 30, r.Creation_Date)) as ExpiryDate, e.Email,f.File_Content,f.File_Name,f.Content_Type from Request_Head r
left join Employee_Email e on (e.Emp_ID = r.Request_By and e.[Primary] = 'Y')
left join Request_Form f on f.Request_ID = r.Request_ID
where Request_Status in ('C','D','N','P','S','T','V')
and r.Status = 'A'
AND DATEDIFF(D,r.Creation_Date,GETDATE()) > @outstanding_days
union all
select 'I' as [Type], r.Request_SysNo as Request_ID,r.Request_RefNo,  r.Emp_ID,Convert(date,r.Creation_Date) as Creation_Date, Convert(date,DATEADD(DAY, 30, r.Creation_Date)) as ExpiryDate,e.Email, f.File_Content,f.File_Name,f.Content_Type from Request_Item_Head r
left join Employee_Email e on (e.Emp_ID = r.Request_By and e.[Primary] = 'Y')
left join Request_Form f on f.Request_ID = r.Request_SysNo
where Request_Status in ('C','D','N','P','S','T','V')
and r.Status = 'A'
AND DATEDIFF(D,r.Creation_Date,GETDATE()) > @outstanding_days





      </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@outstanding_days", rIntDays)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim objApproval = New Approval()

                objApproval.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Type"))
                objApproval.Request_By = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                objApproval.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_ID"))
                objApproval.Request_Sys_No = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
                objApproval.File_Name = sqlReader.GetString(sqlReader.GetOrdinal("File_Name"))
                objApproval.File_Content = sqlReader.GetSqlBytes(sqlReader.GetOrdinal("File_Content")).Buffer
                objApproval.Content_Type = sqlReader.GetString(sqlReader.GetOrdinal("Content_Type"))
                objApproval.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                objApproval.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                objApproval.Action_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("ExpiryDate")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())

                lsApproval.Add(objApproval)

            End While
            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GetOutstandingRequestbyDays"
            rObjMessage.MsgType = "E"
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lsApproval

    End Function



    Public Shared Function GetOutstandingRequestReport2(ByVal rStrConn As String, ByVal rIntDays As Integer, ByRef rObjMessage As MessageObject) As DataSet
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""
        Dim i As Integer = 0

        conSQL = New SqlConnection(rStrConn)
        conSQL.Open()

        Try


            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
                         select u.email as Requester_Email, u2.User_Name as PendingActionBy, 
	 CASE
		WHEN [Action Required]='Item Provider IT' THEN 

		     (SELECT STUFF((SELECT DISTINCT ';' + ISNULL(u.Email,'')
                 FROM User_Head u 
				 left join user_group g on g.User_ID = u.User_ID
                  LEFT JOIN User_ItemProvider p	ON p.User_ID=p.User_ID 
		        WHERE u.Status='A' 
				AND p.ItemProvider_Code = 'ITHD'
				and g.Group_Code = 'ITEMPROVDRIT'
		        FOR XML PATH('')),1,1,''))
		
		WHEN [Action Required]='Item Provider Admin' THEN 

				     (SELECT STUFF((SELECT DISTINCT ';' + ISNULL(u.Email,'')
                 FROM User_Head u 
				 left join user_group g on g.User_ID = u.User_ID
                  LEFT JOIN User_ItemProvider p	ON p.User_ID=p.User_ID 
		        WHERE u.Status='A' 
				AND p.ItemProvider_Code = 'HRADM'
				and g.Group_Code = 'ITEMPROVDRHR'
		        FOR XML PATH('')),1,1,''))

		WHEN [Action Required]='Item Provider Cor.Sec' THEN 

				     (SELECT STUFF((SELECT DISTINCT ';' + ISNULL(u.Email,'')
                 FROM User_Head u 
				 left join user_group g on g.User_ID = u.User_ID
                  LEFT JOIN User_ItemProvider p	ON p.User_ID=p.User_ID 
		        WHERE u.Status='A' 
				AND p.ItemProvider_Code = 'CORSEC'
				and g.Group_Code = 'ITEMPROVDRCS'
		        FOR XML PATH('')),1,1,''))

		ELSE u2.Email
	END as PendingActionByEmail,  
	 a.* from
	 (
      --Approval Sheet
        SELECT Request_By, Request_Date AS [Request Date],[Days],Emp_ID AS [Employee ID],Emp_Name AS [Employee Name],Requester_Name AS [Requester Name],
               Request_Status_Desc AS [Currect Status],ActionRequired_By AS [Action Required],Request_Category AS [Request],
               Request_Detail AS [Request Detail],Request_RefNo AS [Request Ref No]
        FROM 
        (   --System
            SELECT a.Company_Code,'System' Request_Category, a.Request_ID AS Request_RefNo, a.Request_ID AS Request_SysNo, REPLACE(CONVERT(NVARCHAR, a.Creation_Date, 106), ' ', '-') as Request_Date, 
            DATEDIFF(d, a.Creation_Date,GETDATE()) as [Days],a.Emp_ID, b.Emp_Name, a.Request_Type, c.Description AS Request_Type_Desc,
            d.System_Description AS Request_Detail, a.Request_Status, e.Description AS Request_Status_Desc, d.System_code, d.Navigate_URL, 
            a.User_Type, a.OnBehalf_By, a.Request_By,ISNULL(ISNULL(ISNULL(f.Emp_Name, g.User_Name), h.Emp_Name),i.User_Name) AS Requester_Name,
            (SELECT TOP 1 Action_Date 
             FROM Request_Action 
             WHERE Request_ID=a.Request_ID 
             ORDER BY Action_Date DESC) AS LastAction_On,
            (SELECT TOP 1 ISNULL(ISNULL(y.Emp_ID,z.Emp_ID),'')
             FROM Request_Action x 
	            LEFT JOIN Employee_Head y ON x.Action_By=y.Emp_ID 
	            LEFT JOIN User_Head z ON x.Action_By=z.User_ID 
             WHERE Request_ID=a.Request_ID 
             ORDER BY Action_Date DESC) AS LastAction_By,
            (SELECT TOP 1 CASE Next_Status 
               WHEN 'P' THEN --pending HOD approval
               (SELECT ISNULL(y.Emp_ID,'') FROM Employee_Head x 
		            LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
                WHERE x.Emp_ID=a.Request_By)
               WHEN 'C' THEN  --pending account approval
                (SELECT ISNULL(y.Emp_ID,z.Emp_ID) 
                FROM Master_System x 
		            LEFT JOIN Employee_Head y ON x.Approver2_By=y.Emp_ID 
		            LEFT JOIN User_Head z	  ON x.Approver2_By=z.User_ID 
                WHERE System_Code=a.System_Code) 
               WHEN 'V' THEN  --pending account provision
                (SELECT ISNULL(y.Emp_ID,z.Emp_ID) 
                 FROM Master_System x 
		            LEFT JOIN Employee_Head y ON x.Approver1_By=y.Emp_ID 
		            LEFT JOIN User_Head z     ON x.Approver1_By=z.User_ID 
                 WHERE System_Code=a.System_Code) 
             END FROM Request_Action WHERE Request_ID=a.Request_ID ORDER BY Action_Date DESC) AS ActionRequired_By
            FROM Request_Head a
             LEFT JOIN Employee_Head b     ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
             LEFT JOIN SYS_RequestType c   ON a.Company_Code = c.Company_Code AND a.Request_Type = c.Code AND c.Culture_Code = @culture_code 
             LEFT JOIN Master_System d     ON a.Company_Code = d.Company_Code AND d.System_Code = a.System_Code 
             LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code AND e.Culture_Code = @culture_code
             LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
             LEFT JOIN User_Head g		     ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
             LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
             LEFT JOIN User_Head i		     ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 
            WHERE a.Company_Code = @company_code 
                  AND a.Status = @status_active
                  AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_account_approval,@request_status_pending_account_provision,@request_draft)
				  AND DATEDIFF(D,a.Creation_Date,GETDATE()) > @outstanding_days

           UNION 
           --Item
           SELECT  a.Company_Code,'Item' Request_Category,  a.Request_RefNo, a.Request_SysNo, REPLACE(CONVERT(NVARCHAR, a.Creation_Date, 106), ' ', '-') as Request_Date, 
                  DATEDIFF(d, a.Creation_Date,GETDATE()) as [Days],a.Emp_ID, b.Emp_Name, 'N' AS Request_Type, 
            (SELECT description FROM SYS_RequestType WHERE Code='N' and Culture_Code='en-US') AS Request_Type_Desc,
             ISNULL((SELECT STUFF((SELECT DISTINCT ',' + y.Description 
		            FROM	Request_Item_Detail RID 
		              LEFT JOIN Item_Head As y			ON RID.Company_Code = y.Company_Code AND RID.Item_Code = y.Code
		              LEFT JOIN Master_ItemCategory As x  ON RID.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code
		              LEFT JOIN SYS_ItemProvider as z     ON RID.Company_Code = z.Company_Code AND z.Code = x.ItemProvider_Code AND z.Culture_Code = @culture_code 
		            WHERE a.Request_SysNo = RID.Request_SysNo	AND RID.Company_Code = a.Company_Code 
                FOR XML PATH ('')), 1, 1, '')),'')  AS Request_Detail , 
          a.Request_Status, e.Description as Request_Status_Desc, 'ITEM', 'RequestItemEntry.aspx', 
          'I' User_Type, a.OnBehalf_By, a.Request_By,ISNULL(ISNULL(ISNULL(f.Emp_Name, g.User_Name), h.Emp_Name),i.User_Name) AS Requester_Name,
          (SELECT TOP 1 Action_Date 
           FROM Request_Action 
           WHERE Request_ID=a.Request_SysNo 
           ORDER BY Action_Date DESC) AS LastAction_On,
          (SELECT TOP 1 ISNULL(y.Emp_Name,'') 
           FROM Request_Action x 
           LEFT JOIN Employee_Head y ON x.Action_By=y.Emp_ID 
           WHERE Request_ID=a.Request_SysNo AND Action_By != 'SYSTEM'
           ORDER BY Action_Date DESC) AS LastAction_By,
          (SELECT TOP 1 CASE Next_Status 
           WHEN 'P' THEN 
             (SELECT ISNULL(ISNULL(y.Emp_ID,z.Emp_ID),'')
              FROM Employee_Head x 
		        LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
		        LEFT JOIN User_Head z     ON x.HOD_ID=z.User_ID 
	          WHERE x.Emp_ID=a.Request_By)
           WHEN 'D' THEN  --Pending Item Review

             (SELECT STUFF((SELECT DISTINCT ',' + Item_Provider 
                FROM (
			          SELECT (CASE Provider_Code 
			            WHEN 'ITHD' THEN 'Item Provider IT'
			            WHEN 'HRADM' THEN 'Item Provider Admin'
			            WHEN 'CORSEC' THEN 'Item Provider Cor.Sec'
			            END) AS Item_Provider
			          FROM Request_Item_Remark 
			          WHERE Reviewed_Status='P' AND Request_SysNo=a.Request_SysNo 
		          ) AS q FOR XML PATH('')),1,1,''))
	        WHEN 'S' THEN --Pending Corp.Sec Approval
		        'Item Provider Corp. Sec.'
	        WHEN 'T' THEN --Pending Top Management
		        (SELECT STUFF((SELECT DISTINCT ',' + ISNULL(y.Emp_ID,z.Emp_ID)
                 FROM Request_Item_Detail u 
                  LEFT JOIN Item_Head v				 ON u.Item_Code=v.Code 
                  			  OUTER APPLY 
            (select top 1 * from ItemApprovalMgt_Detail 
             where ItemApprovalMgt_Code = v.ItemApprovalMgt_Code
             And Company_Code = v.Company_Code
             And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') or  
             isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') = '') 
             order by Creation_Date desc 
             ) As w
                  LEFT JOIN Employee_Head y			 ON w.User_ID=y.Emp_ID
                  LEFT JOIN User_Head z				 ON w.User_ID=z.Emp_ID 
		        WHERE z.Status=@status_active AND u.Request_SysNo=a.Request_SysNo 
		        FOR XML PATH('')),1,1,''))
            END 
          FROM Request_Action WHERE Request_ID=a.Request_SysNo ORDER BY Action_Date DESC) AS ActionRequired_By    
          FROM Request_Item_Head a 
           LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
           LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code and e.Culture_Code = @culture_code  
           LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
           LEFT JOIN User_Head g		     ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
           LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
           LEFT JOIN User_Head i		     ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 

          WHERE a.Company_Code = @company_code 
                AND a.Status = @status_active 
                AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_itemreviewer,@request_status_pending_corpsec_approval,@request_status_pending_topmgt_approval,@request_draft)
        ) as Result
       WHERE DATEDIFF(D,Request_Date,GETDATE()) > @outstanding_days 
	  ) a
	   left join User_Head u on u.Emp_ID = a.Request_By
	   left join User_Head u2 on u2.Emp_ID = a.[Action Required]
                     </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()




            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_HOD", GeneralManager.GetRequestStatusPendingHODApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_account_approval", GeneralManager.GetRequestStatusPendingAccountApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_account_provision", GeneralManager.GetRequestStatusPendingApplicationOwnerApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_itemreviewer", GeneralManager.GetRequestStatusPendingItemProviderReview)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_corpsec_approval", GeneralManager.GetRequestStatusPendingCorpSecApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_topmgt_approval", GeneralManager.GetRequestStatusPendingTopManagementApproval)
            sqlCmd.Parameters.AddWithValue("@request_draft", "N")
            sqlCmd.Parameters.AddWithValue("@outstanding_days", rIntDays)

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOutstandingRequestReport"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis
    End Function



    Public Shared Function GetOutstandingRequestReport(ByVal rStrConn As String, ByVal rIntDays As Integer, ByRef rObjMessage As MessageObject) As DataSet
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""
        Dim i As Integer = 0

        conSQL = New SqlConnection(rStrConn)
        conSQL.Open()

        Try


            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            '        strSQL = <string>
            '               --Summary sheet
            '    SELECT q.No, q.Request_Category as [Request Category], q.ActionRequired_By as [Action Required],COUNT(q.ActionRequired_By) AS Total FROM (
            '    --IT/Admin/Corp.Sec.Item
            '        SELECT * FROM 
            '        (
            '       SELECT 1 as No, 'IT/Admin/Corp.Sec.Item' as Request_Category, 	
            '        (SELECT TOP 1 Action_Date 
            '           FROM Request_Action 
            '           WHERE Request_ID=a.Request_SysNo 
            '           ORDER BY Action_Date DESC) AS LastAction_On,
            '        (SELECT TOP 1 CASE Next_Status 
            '           WHEN 'P' THEN 
            '	         (SELECT ISNULL(ISNULL(y.Emp_Name,z.User_Name),'')
            '	          FROM Employee_Head x 
            '		        LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
            '		        LEFT JOIN User_Head z     ON x.HOD_ID=z.User_ID 
            '	          WHERE x.Emp_ID=a.Request_By)
            '           WHEN 'D' THEN  --Pending Item Review
            '	         (SELECT STUFF((SELECT DISTINCT ',' + Item_Provider 
            '	          FROM (
            '			        SELECT (CASE Provider_Code 
            '			          WHEN 'ITHD' THEN 'Item Provider IT'
            '			          WHEN 'HRADM' THEN 'Item Provider Admin'
            '			          WHEN 'CORSEC' THEN 'Item Provider Cor.Sec'
            '			          END) AS Item_Provider
            '			        FROM Request_Item_Remark 
            '			        WHERE Reviewed_Status='P' AND Request_SysNo=a.Request_SysNo 
            '		        ) AS q FOR XML PATH('')),1,1,''))
            '	        WHEN 'S' THEN --Pending Corp.Sec Approval
            '		        'Item Provider Corp. Sec.'
            '	        WHEN 'T' THEN --Pending Top Management
            '		        (SELECT STUFF((SELECT DISTINCT ',' + ISNULL(y.Emp_Name,z.User_Name)
            '		         FROM Request_Item_Detail u 
            '		          LEFT JOIN Item_Head v				 ON u.Item_Code=v.Code 
            '		          			  OUTER APPLY 
            '        (select top 1 * from ItemApprovalMgt_Detail 
            '         where ItemApprovalMgt_Code = v.ItemApprovalMgt_Code
            '         And Company_Code = v.Company_Code
            '         And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') or  
            '         isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') = '') 
            '         order by Creation_Date desc 
            '         ) As w
            '		          LEFT JOIN Employee_Head y			 ON w.User_ID=y.Emp_ID
            '		          LEFT JOIN User_Head z				 ON w.User_ID=z.Emp_ID 
            '		        WHERE z.Status=@status_active AND u.Request_SysNo=a.Request_SysNo 
            '		        FOR XML PATH('')),1,1,''))
            '	        END 
            '          FROM Request_Action WHERE Request_ID=a.Request_SysNo ORDER BY Action_Date DESC) AS ActionRequired_By

            '       FROM Request_Item_Head a 
            '        LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
            '        LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code and e.Culture_Code = @culture_code  
            '        LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
            '        LEFT JOIN User_Head g		   ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
            '        LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
            '        LEFT JOIN User_Head i		   ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 

            '       WHERE a.Company_Code = @company_code AND a.Status = @status_active 
            '         AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_itemreviewer,@request_status_pending_corpsec_approval,@request_status_pending_topmgt_approval)
            '         AND a.Request_Category = 'C'
            '       ) as r1
            '      WHERE DATEDIFF(D,r1.LastAction_On,GETDATE()) > @outstanding_days  
            '     UNION ALL	  
            '     --Bank Token
            '     SELECT * FROM
            '     (
            '        SELECT 2 as No, 'Bank Token' as Request_Category, 
            '       (SELECT TOP 1 Action_Date 
            '          FROM Request_Action 
            '          WHERE Request_ID=a.Request_SysNo 
            '          ORDER BY Action_Date DESC) AS LastAction_On,
            '       (SELECT TOP 1 CASE Next_Status 
            '          WHEN 'P' THEN 
            '         (SELECT ISNULL(ISNULL(y.Emp_Name,z.User_Name),'')
            '          FROM Employee_Head x 
            '	        LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
            '	        LEFT JOIN User_Head z     ON x.HOD_ID=z.User_ID 
            '          WHERE x.Emp_ID=a.Request_By)
            '          WHEN 'D' THEN  --Pending Item Review
            '         (SELECT STUFF((SELECT DISTINCT ',' + Item_Provider 
            '          FROM (
            '		        SELECT (CASE Provider_Code 
            '		          WHEN 'ITHD' THEN 'Item Provider IT'
            '		          WHEN 'HRADM' THEN 'Item Provider Admin'
            '		          WHEN 'CORSEC' THEN 'Item Provider Cor.Sec'
            '		          END) AS Item_Provider
            '		        FROM Request_Item_Remark 
            '		        WHERE Reviewed_Status='P' AND Request_SysNo=a.Request_SysNo 
            '	        ) AS q FOR XML PATH('')),1,1,''))
            '        WHEN 'S' THEN --Pending Corp.Sec Approval
            '	        'Item Provider Corp. Sec.'
            '        WHEN 'T' THEN --Pending Top Management
            '	        (SELECT STUFF((SELECT DISTINCT ',' + ISNULL(y.Emp_Name,z.User_Name)
            '	         FROM Request_Item_Detail u 
            '	          LEFT JOIN Item_Head v				 ON u.Item_Code=v.Code 
            '	          			  OUTER APPLY 
            '        (select top 1 * from ItemApprovalMgt_Detail 
            '         where ItemApprovalMgt_Code = v.ItemApprovalMgt_Code
            '         And Company_Code = v.Company_Code
            '         And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') or  
            '         isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') = '') 
            '         order by Creation_Date desc 
            '         ) As w
            '	          LEFT JOIN Employee_Head y			 ON w.User_ID=y.Emp_ID
            '	          LEFT JOIN User_Head z				 ON w.User_ID=z.Emp_ID 
            '	        WHERE z.Status=@status_active AND u.Request_SysNo=a.Request_SysNo 
            '	        FOR XML PATH('')),1,1,''))
            '        END 
            '         FROM Request_Action WHERE Request_ID=a.Request_SysNo ORDER BY Action_Date DESC) AS ActionRequired_By
            '      FROM Request_Item_Head a 
            '       LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
            '       LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code and e.Culture_Code = @culture_code  
            '       LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
            '       LEFT JOIN User_Head g		   ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
            '       LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
            '       LEFT JOIN User_Head i		   ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 	 
            '      WHERE a.Company_Code = @company_code AND a.Status = @status_active 
            '        AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_itemreviewer,@request_status_pending_corpsec_approval,@request_status_pending_topmgt_approval)
            '        AND a.Request_Category = 'B'
            '     ) as r2
            '       WHERE DATEDIFF(D,r2.LastAction_On,GETDATE()) > @outstanding_days 
            '     UNION ALL
            '      --System
            '     SELECT * FROM
            '     (
            '       SELECT 3 as No, 'System' as Request_Category,
            '       (SELECT TOP 1 Action_Date 
            '        FROM Request_Action 
            '        WHERE Request_ID=a.Request_ID 
            '        ORDER BY Action_Date DESC) AS LastAction_On, 	  
            '       (SELECT TOP 1 CASE Next_Status 
            '          WHEN 'P' THEN --pending HOD approval
            '          (SELECT ISNULL(y.Emp_Name,'') FROM Employee_Head x 
            '	        LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
            '        WHERE x.Emp_ID=a.Request_By)
            '          WHEN 'C' THEN  --pending account approval
            '        (SELECT ISNULL(y.Emp_Name,z.User_Name) 
            '        FROM Master_System x 
            '	        LEFT JOIN Employee_Head y ON x.Approver2_By=y.Emp_ID 
            '	        LEFT JOIN User_Head z	  ON x.Approver2_By=z.User_ID 
            '        WHERE System_Code=a.System_Code) 
            '          WHEN 'V' THEN  --pending account provision
            '        (SELECT ISNULL(y.Emp_Name,z.User_Name) 
            '         FROM Master_System x 
            '	        LEFT JOIN Employee_Head y ON x.Approver1_By=y.Emp_ID 
            '	        LEFT JOIN User_Head z     ON x.Approver1_By=z.User_ID 
            '         WHERE System_Code=a.System_Code) 
            '        END FROM Request_Action WHERE Request_ID=a.Request_ID ORDER BY Action_Date DESC) AS ActionRequired_By

            '       FROM Request_Head a
            '        LEFT JOIN Employee_Head b     ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
            '        LEFT JOIN SYS_RequestType c   ON a.Company_Code = c.Company_Code AND a.Request_Type = c.Code AND c.Culture_Code = @culture_code 
            '        LEFT JOIN Master_System d     ON a.Company_Code = d.Company_Code AND d.System_Code = a.System_Code 
            '        LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code AND e.Culture_Code = @culture_code
            '        LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
            '        LEFT JOIN User_Head g		   ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
            '        LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
            '        LEFT JOIN User_Head i		   ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 
            '       WHERE a.Company_Code = @company_code 
            '          AND a.Status = @status_active
            '          AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_account_approval,@request_status_pending_account_provision)
            '             AND ((d.Navigate_URL != @external_app_url and d.Navigate_URL not like ('%CorpPass%')) OR (d.Navigate_URL = @external_app_url AND DATEDIFF(D,a.Effective_Date,GETDATE()) > @outstanding_days) OR (d.Navigate_URL like ('%CorpPass%') AND DATEDIFF(D,a.Effective_Date,GETDATE()) > @outstanding_days))
            '      ) as r3
            '        WHERE DATEDIFF(D,r3.LastAction_On,GETDATE()) > @outstanding_days  
            '     UNION ALL
            '      --Handover
            '     SELECT * FROM 
            '     (
            '      SELECT 4 as No,'Handover' as Request_Category, 
            '        (SELECT TOP 1 LastUpdated_Date FROM Handover_Item_Detail_History WHERE Handover_SysNo=f.Handover_SysNo AND Sequence=g.Sequence) AS LastAction_On,
            '        (SELECT TOP 1 CASE ItemProvider_Code  
            '        WHEN 'ITHD' THEN 'Item Provider IT'   
            '        WHEN 'HRADM' THEN 'Item Provider Admin'
            '        WHEN 'CORSEC' THEN 'Item Provider Corp.Sec.'	
            '       END FROM Handover_Item_Head WHERE Handover_SysNo=g.Handover_SysNo) AS ActionRequired_By
            '      FROM 
            '       Handover_Item_Head f 
            '        LEFT JOIN Handover_Item_Detail g ON f.Handover_SysNo=g.Handover_SysNo 
            '        LEFt JOIN Request_Item_Head h ON h.Request_SysNo = f.Request_SysNo 
            '        LEFT JOIN Employee_Head i	   ON h.Company_Code = i.Company_Code AND h.Emp_ID = i.Emp_ID 
            '        LEFT JOIN SYS_HandoverItemDetailStatus j ON g.Company_Code = j.Company_Code AND g.HandoverItemDetail_Status = j.Code and j.Culture_Code = @culture_code  
            '        LEFT JOIN Employee_Head k     ON h.Company_Code = k.Company_Code AND h.OnBehalf_By = k.Emp_ID 
            '        LEFT JOIN User_Head l		   ON h.Company_Code = l.Company_Code AND h.OnBehalf_By = l.User_ID 
            '        LEFT JOIN Employee_Head m	   ON h.Company_Code = m.Company_Code AND h.Request_By = m.Emp_ID 
            '        LEFT JOIN User_Head n		   ON h.Company_Code = n.Company_Code AND h.Request_By = n.User_ID 
            '      WHERE h.Company_Code = @company_code AND h.Status = @status_active 
            '        AND f.Status IN (@status_active) AND g.HandoverItemDetail_Status IN (@handoverdetail_status_purchasing,@handoverdetail_status_pending_collection,@handoverdetail_status_processing)
            '       ) as r4 
            '         WHERE DATEDIFF(D,r4.LastAction_On,GETDATE()) > @outstanding_days 
            '    ) as q
            '    GROUP BY q.ActionRequired_By,q.Request_Category,q.No
            '    HAVING COUNT(q.ActionRequired_By) > 0
            '    ORDER BY q.No                  
            '  ;
            '  --Approval Sheet
            '    SELECT Request_Date AS [Request Date],[Days],Emp_ID AS [Employee ID],Emp_Name AS [Employee Name],Requester_Name AS [Requester Name],
            '           Request_Status_Desc AS [Currect Status],ActionRequired_By AS [Action Required],Request_Category AS [Request],
            '           Request_Detail AS [Request Detail],Request_RefNo AS [Request Ref No]
            '    FROM 
            '    (   --System
            '        SELECT a.Company_Code,'System' Request_Category, a.Request_ID AS Request_RefNo, a.Request_ID AS Request_SysNo, REPLACE(CONVERT(NVARCHAR, a.Creation_Date, 106), ' ', '-') as Request_Date, 
            '        DATEDIFF(d, a.Creation_Date,GETDATE()) as [Days],a.Emp_ID, b.Emp_Name, a.Request_Type, c.Description AS Request_Type_Desc,
            '        d.System_Description AS Request_Detail, a.Request_Status, e.Description AS Request_Status_Desc, d.System_code, d.Navigate_URL, 
            '        a.User_Type, a.OnBehalf_By, a.Request_By,ISNULL(ISNULL(ISNULL(f.Emp_Name, g.User_Name), h.Emp_Name),i.User_Name) AS Requester_Name,
            '        (SELECT TOP 1 Action_Date 
            '         FROM Request_Action 
            '         WHERE Request_ID=a.Request_ID 
            '         ORDER BY Action_Date DESC) AS LastAction_On,
            '        (SELECT TOP 1 ISNULL(ISNULL(y.Emp_Name,z.User_Name),'')
            '         FROM Request_Action x 
            '         LEFT JOIN Employee_Head y ON x.Action_By=y.Emp_ID 
            '         LEFT JOIN User_Head z ON x.Action_By=z.User_ID 
            '         WHERE Request_ID=a.Request_ID 
            '         ORDER BY Action_Date DESC) AS LastAction_By,
            '        (SELECT TOP 1 CASE Next_Status 
            '           WHEN 'P' THEN --pending HOD approval
            '           (SELECT ISNULL(y.Emp_Name,'') FROM Employee_Head x 
            '          LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
            '            WHERE x.Emp_ID=a.Request_By)
            '           WHEN 'C' THEN  --pending account approval
            '            (SELECT ISNULL(y.Emp_Name,z.User_Name) 
            '            FROM Master_System x 
            '          LEFT JOIN Employee_Head y ON x.Approver2_By=y.Emp_ID 
            '          LEFT JOIN User_Head z	  ON x.Approver2_By=z.User_ID 
            '            WHERE System_Code=a.System_Code) 
            '           WHEN 'V' THEN  --pending account provision
            '            (SELECT ISNULL(y.Emp_Name,z.User_Name) 
            '             FROM Master_System x 
            '          LEFT JOIN Employee_Head y ON x.Approver1_By=y.Emp_ID 
            '          LEFT JOIN User_Head z     ON x.Approver1_By=z.User_ID 
            '             WHERE System_Code=a.System_Code) 
            '         END FROM Request_Action WHERE Request_ID=a.Request_ID ORDER BY Action_Date DESC) AS ActionRequired_By
            '        FROM Request_Head a
            '         LEFT JOIN Employee_Head b     ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
            '         LEFT JOIN SYS_RequestType c   ON a.Company_Code = c.Company_Code AND a.Request_Type = c.Code AND c.Culture_Code = @culture_code 
            '         LEFT JOIN Master_System d     ON a.Company_Code = d.Company_Code AND d.System_Code = a.System_Code 
            '         LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code AND e.Culture_Code = @culture_code
            '         LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
            '         LEFT JOIN User_Head g		     ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
            '         LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
            '         LEFT JOIN User_Head i		     ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 
            '        WHERE a.Company_Code = @company_code 
            '              AND a.Status = @status_active
            '              AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_account_approval,@request_status_pending_account_provision)
            '              AND ((d.Navigate_URL != @external_app_url and d.Navigate_URL not like ('%CorpPass%')) OR (d.Navigate_URL = @external_app_url AND DATEDIFF(D,a.Effective_Date,GETDATE()) > @outstanding_days) OR (d.Navigate_URL like ('%CorpPass%') AND DATEDIFF(D,a.Effective_Date,GETDATE()) > @outstanding_days))
            '       UNION 
            '       --Item
            '       SELECT a.Company_Code,'Item' Request_Category,  a.Request_RefNo, a.Request_SysNo, REPLACE(CONVERT(NVARCHAR, a.Creation_Date, 106), ' ', '-') as Request_Date, 
            '              DATEDIFF(d, a.Creation_Date,GETDATE()) as [Days],a.Emp_ID, b.Emp_Name, 'N' AS Request_Type, 
            '        (SELECT description FROM SYS_RequestType WHERE Code='N' and Culture_Code='en-US') AS Request_Type_Desc,
            '         ISNULL((SELECT STUFF((SELECT DISTINCT ',' + y.Description 
            '          FROM	Request_Item_Detail RID 
            '            LEFT JOIN Item_Head As y			ON RID.Company_Code = y.Company_Code AND RID.Item_Code = y.Code
            '            LEFT JOIN Master_ItemCategory As x  ON RID.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code
            '            LEFT JOIN SYS_ItemProvider as z     ON RID.Company_Code = z.Company_Code AND z.Code = x.ItemProvider_Code AND z.Culture_Code = @culture_code 
            '          WHERE a.Request_SysNo = RID.Request_SysNo	AND RID.Company_Code = a.Company_Code 
            '            FOR XML PATH ('')), 1, 1, '')),'')  AS Request_Detail , 
            '      a.Request_Status, e.Description as Request_Status_Desc, 'ITEM', 'RequestItemEntry.aspx', 
            '      'I' User_Type, a.OnBehalf_By, a.Request_By,ISNULL(ISNULL(ISNULL(f.Emp_Name, g.User_Name), h.Emp_Name),i.User_Name) AS Requester_Name,
            '      (SELECT TOP 1 Action_Date 
            '       FROM Request_Action 
            '       WHERE Request_ID=a.Request_SysNo 
            '       ORDER BY Action_Date DESC) AS LastAction_On,
            '      (SELECT TOP 1 ISNULL(y.Emp_Name,'') 
            '       FROM Request_Action x 
            '       LEFT JOIN Employee_Head y ON x.Action_By=y.Emp_ID 
            '       WHERE Request_ID=a.Request_SysNo AND Action_By != 'SYSTEM'
            '       ORDER BY Action_Date DESC) AS LastAction_By,
            '      (SELECT TOP 1 CASE Next_Status 
            '       WHEN 'P' THEN 
            '         (SELECT ISNULL(ISNULL(y.Emp_Name,z.User_Name),'')
            '          FROM Employee_Head x 
            '      LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
            '      LEFT JOIN User_Head z     ON x.HOD_ID=z.User_ID 
            '       WHERE x.Emp_ID=a.Request_By)
            '       WHEN 'D' THEN  --Pending Item Review
            '         (SELECT STUFF((SELECT DISTINCT ',' + Item_Provider 
            '            FROM (
            '         SELECT (CASE Provider_Code 
            '           WHEN 'ITHD' THEN 'Item Provider IT'
            '           WHEN 'HRADM' THEN 'Item Provider Admin'
            '           WHEN 'CORSEC' THEN 'Item Provider Cor.Sec'
            '           END) AS Item_Provider
            '         FROM Request_Item_Remark 
            '         WHERE Reviewed_Status='P' AND Request_SysNo=a.Request_SysNo 
            '        ) AS q FOR XML PATH('')),1,1,''))
            '     WHEN 'S' THEN --Pending Corp.Sec Approval
            '      'Item Provider Corp. Sec.'
            '     WHEN 'T' THEN --Pending Top Management
            '      (SELECT STUFF((SELECT DISTINCT ',' + ISNULL(y.Emp_Name,z.User_Name)
            '             FROM Request_Item_Detail u 
            '              LEFT JOIN Item_Head v				 ON u.Item_Code=v.Code 
            '              			  OUTER APPLY 
            '        (select top 1 * from ItemApprovalMgt_Detail 
            '         where ItemApprovalMgt_Code = v.ItemApprovalMgt_Code
            '         And Company_Code = v.Company_Code
            '         And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') or  
            '         isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') = '') 
            '         order by Creation_Date desc 
            '         ) As w
            '              LEFT JOIN Employee_Head y			 ON w.User_ID=y.Emp_ID
            '              LEFT JOIN User_Head z				 ON w.User_ID=z.Emp_ID 
            '      WHERE z.Status=@status_active AND u.Request_SysNo=a.Request_SysNo 
            '      FOR XML PATH('')),1,1,''))
            '        END 
            '      FROM Request_Action WHERE Request_ID=a.Request_SysNo ORDER BY Action_Date DESC) AS ActionRequired_By    
            '      FROM Request_Item_Head a 
            '       LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
            '       LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code and e.Culture_Code = @culture_code  
            '       LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
            '       LEFT JOIN User_Head g		     ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
            '       LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
            '       LEFT JOIN User_Head i		     ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 

            '      WHERE a.Company_Code = @company_code 
            '            AND a.Status = @status_active 
            '            AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_itemreviewer,@request_status_pending_corpsec_approval,@request_status_pending_topmgt_approval)
            '    ) as Result
            '   WHERE DATEDIFF(D,LastAction_On,GETDATE()) > @outstanding_days 
            '   ORDER BY Request_Category,Request_Date
            '; 
            '--Handover Sheet
            '    SELECT Request_Date AS [Request Date],[Days],Emp_ID AS [Employee ID],Emp_Name AS [Employee Name],Requester_Name AS [Requester Name],[Handover_Status_Desc] AS [Current Status],
            '           ActionRequired_By AS [Action Required],Item_Detail AS [Item Description],Request_RefNo AS [Request Ref No]
            '    FROM (
            '     SELECT h.Company_Code, 'Handover' Request_Category, f.Handover_SysNo, h.Request_RefNo, h.Request_SysNo, 
            '           f.Handover_RefNo, REPLACE(CONVERT(NVARCHAR, f.Creation_Date, 106), ' ', '-') as Request_Date,DATEDIFF(d, f.Creation_Date,GETDATE()) as [Days], h.Emp_ID, i.Emp_Name, 'N' AS Request_Type, 
            '            g.HandoverItemDetail_Status, j.Description as Handover_Status_Desc, 
            '            h.OnBehalf_By, h.Request_By,ISNULL(ISNULL(ISNULL(k.Emp_Name, l.User_Name), m.Emp_Name),n.User_Name) AS Requester_Name,
            '           (SELECT TOP 1 LastUpdated_Date FROM Handover_Item_Detail_History WHERE Handover_SysNo=f.Handover_SysNo AND Sequence=g.Sequence) AS LastAction_On,
            '           (SELECT TOP 1 ISNULL(ISNULL(y.Emp_Name,z.User_Name) ,'')
            '            FROM Handover_Item_Detail_History x 
            '             LEFT JOIN Employee_Head y ON x.LastUpdated_By=y.Emp_ID 
            '             LEFT JOIN User_Head z ON x.LastUpdated_By=z.User_ID 
            '            WHERE Handover_SysNo=f.Handover_SysNo AND Sequence=g.Sequence AND HandoverItemDetail_Status=g.HandoverItemDetail_Status) AS LastAction_By,
            '           (SELECT TOP 1 CASE ItemProvider_Code  
            '           WHEN 'ITHD' THEN 'Item Provider IT'   
            '           WHEN 'HRADM' THEN 'Item Provider Admin'
            '           WHEN 'CORSEC' THEN 'Item Provider Corp.Sec.'	
            '          END FROM Handover_Item_Head WHERE Handover_SysNo=g.Handover_SysNo) AS ActionRequired_By,
            '           (SELECT TOP 1 case when item_code = 'MISC' and cast(Item_Remark as varchar) != '' then  Item_Description + ' (' + Item_Remark + ')' when item_code = 'MISC' and cast(Item_Info as varchar) != '' then  Item_Description + ' (' + Item_Info + ')' else Item_Description end as Item_Description FROM Handover_Item_Detail_History WHERE Handover_SysNo=f.Handover_SysNo AND Sequence=g.Sequence ORDER BY Creation_Date DESC) AS Item_Detail 
            '     FROM 
            '      Handover_Item_Head f 
            '       LEFT JOIN Handover_Item_Detail g ON f.Handover_SysNo=g.Handover_SysNo 
            '       LEFt JOIN Request_Item_Head h    ON h.Request_SysNo = f.Request_SysNo 
            '       LEFT JOIN Employee_Head i	      ON h.Company_Code = i.Company_Code AND h.Emp_ID = i.Emp_ID 
            '       LEFT JOIN SYS_HandoverItemDetailStatus j ON g.Company_Code = j.Company_Code AND g.HandoverItemDetail_Status = j.Code and j.Culture_Code = @culture_code  
            '       LEFT JOIN Employee_Head k        ON h.Company_Code = k.Company_Code AND h.OnBehalf_By = k.Emp_ID 
            '       LEFT JOIN User_Head l		        ON h.Company_Code = l.Company_Code AND h.OnBehalf_By = l.User_ID 
            '       LEFT JOIN Employee_Head m	      ON h.Company_Code = m.Company_Code AND h.Request_By = m.Emp_ID 
            '       LEFT JOIN User_Head n		        ON h.Company_Code = n.Company_Code AND h.Request_By = n.User_ID 
            '     WHERE h.Company_Code = @company_code 
            '            AND h.Status = @status_active 
            '           AND f.Status IN (@status_active)
            '            AND g.HandoverItemDetail_Status IN (@handoverdetail_status_purchasing,@handoverdetail_status_pending_collection,@handoverdetail_status_processing)
            '    ) AS results 
            '      WHERE DATEDIFF(D,LastAction_On,GETDATE()) > @outstanding_days 
            '      ORDER BY Request_Date
            '           </string>.Value()

            strSQL = <string>

                         --Summary sheet

SELECT 
  ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS [No],
  q.Request_Category as [Request Category], 
  q.ActionRequired_By as [Action Required], 
  COUNT(q.ActionRequired_By) AS Total 
FROM 
  (
    --IT/Admin/Corp.Sec.Item
    SELECT 
      * 
    FROM 
      (
        SELECT 
          1 as No, 
          'IT/Admin/Corp.Sec.Item' as Request_Category, 
          (
            SELECT 
              TOP 1 Action_Date 
            FROM 
              Request_Action 
            WHERE 
              Request_ID = a.Request_SysNo 
            ORDER BY 
              Action_Date DESC
          ) AS LastAction_On, 
          (
            SELECT 
              TOP 1 CASE Next_Status WHEN 'P' THEN (
                SELECT 
                  ISNULL(
                    ISNULL(y.Emp_Name, z.User_Name), 
                    ''
                  ) 
                FROM 
                  Employee_Head x 
                  LEFT JOIN Employee_Head y ON x.HOD_ID = y.Emp_ID 
                  LEFT JOIN User_Head z ON x.HOD_ID = z.User_ID 
                WHERE 
                  x.Emp_ID = a.Request_By
              ) WHEN 'D' THEN --Pending Item Review
              (
                SELECT 
                  STUFF(
                    (
                      SELECT 
                        DISTINCT ',' + Item_Provider 
                      FROM 
                        (
                          SELECT 
                            (
                              CASE Provider_Code WHEN 'ITHD' THEN 'Item Provider IT' WHEN 'HRADM' THEN 'Item Provider Admin' WHEN 'CORSEC' THEN (
                                case when bk.Type = 'Payroll' then 'Item Provider Corp.Sec.' else 'Item Provider Treasury' end
                              ) END
                            ) AS Item_Provider 
                          FROM 
                            Request_Item_Remark 
                          WHERE 
                            Reviewed_Status = 'P' 
                            AND Request_SysNo = a.Request_SysNo
                        ) AS q FOR XML PATH('')
                    ), 
                    1, 
                    1, 
                    ''
                  )
              ) WHEN 'S' THEN --Pending Corp.Sec Approval
              (
                case when bk.Type = 'Payroll' then 'Item Provider Corp.Sec.' else 'Item Provider Treasury' end
              ) WHEN 'T' THEN --Pending Top Management
              (
                SELECT 
                  STUFF(
                    (
                      SELECT 
                        DISTINCT ',' + ISNULL(y.Emp_Name, z.User_Name) 
                      FROM 
                        Request_Item_Detail u 
                        LEFT JOIN Item_Head v ON u.Item_Code = v.Code OUTER APPLY (
                          select 
                            top 1 * 
                          from 
                            ItemApprovalMgt_Detail 
                          where 
                            ItemApprovalMgt_Code = v.ItemApprovalMgt_Code 
                            And Company_Code = v.Company_Code 
                            And (
                              isnull([Type], '') = isnull(
                                (
                                  select 
                                    top 1 [Type] 
                                  from 
                                    Request_Item_BankToken 
                                  where 
                                    Request_SysNo = a.Request_SysNo 
                                  order by 
                                    type desc
                                ), 
                                ''
                              ) 
                              or isnull(
                                (
                                  Select 
                                    top 1 [Type] 
                                  from 
                                    Request_Item_BankToken 
                                  where 
                                    Request_SysNo = a.Request_SysNo 
                                  order by 
                                    type desc
                                ), 
                                ''
                              ) = ''
                            ) 
                          order by 
                            Creation_Date desc
                        ) As w 
                        LEFT JOIN Employee_Head y ON w.User_ID = y.Emp_ID 
                        LEFT JOIN User_Head z ON w.User_ID = z.Emp_ID 
                      WHERE 
                        z.Status = @status_active 
                        AND u.Request_SysNo = a.Request_SysNo FOR XML PATH('')
                    ), 
                    1, 
                    1, 
                    ''
                  )
              ) END 
            FROM 
              Request_Action 
            WHERE 
              Request_ID = a.Request_SysNo 
            ORDER BY 
              Action_Date DESC
          ) AS ActionRequired_By 
        FROM 
          Request_Item_Head a 
          LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code 
          AND a.Emp_ID = b.Emp_ID 
          LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code 
          AND a.Request_Status = e.Code 
          and e.Culture_Code = @culture_code 
          LEFT JOIN Employee_Head f ON a.Company_Code = f.Company_Code 
          AND a.OnBehalf_By = f.Emp_ID 
          LEFT JOIN User_Head g ON a.Company_Code = g.Company_Code 
          AND a.OnBehalf_By = g.User_ID 
          LEFT JOIN Employee_Head h ON a.Company_Code = h.Company_Code 
          AND a.Request_By = h.Emp_ID 
          LEFT JOIN User_Head i ON a.Company_Code = i.Company_Code 
          AND a.Request_By = i.User_ID 
          LEFT JOIN Request_Item_BankToken bk ON bk.Company_Code = a.Company_Code 
          AND a.Request_SysNo = bk.Request_SysNo 
        WHERE 
          a.Company_Code = @company_code 
          AND a.Status = @status_active 
          AND b.Status not in ('I') 
          AND a.Request_Status IN (
            @request_status_pending_HOD, @request_status_pending_itemreviewer, 
            @request_status_pending_corpsec_approval, 
            @request_status_pending_topmgt_approval
          ) 
          AND a.Request_Category = 'C'
      ) as r1 
    WHERE 
      DATEDIFF(
        D, 
        r1.LastAction_On, 
        GETDATE()
      ) > @outstanding_days 
    UNION ALL 
      --Bank Token
    SELECT 
      distinct * 
    FROM 
      (
        SELECT 
          2 as No, 
          'Bank Token' as Request_Category, 
          (
            SELECT 
              TOP 1 Action_Date 
            FROM 
              Request_Action 
            WHERE 
              Request_ID = a.Request_SysNo 
            ORDER BY 
              Action_Date DESC
          ) AS LastAction_On, 
          (
            SELECT 
              TOP 1 CASE Next_Status WHEN 'P' THEN (
                SELECT 
                  ISNULL(
                    ISNULL(y.Emp_Name, z.User_Name), 
                    ''
                  ) 
                FROM 
                  Employee_Head x 
                  LEFT JOIN Employee_Head y ON x.HOD_ID = y.Emp_ID 
                  LEFT JOIN User_Head z ON x.HOD_ID = z.User_ID 
                WHERE 
                  x.Emp_ID = a.Request_By
              ) WHEN 'D' THEN --Pending Item Review
              (
                SELECT 
                  STUFF(
                    (
                      SELECT 
                        DISTINCT ',' + Item_Provider 
                      FROM 
                        (
                          SELECT 
                            (
                              CASE Provider_Code WHEN 'ITHD' THEN 'Item Provider IT' WHEN 'HRADM' THEN 'Item Provider Admin' WHEN 'CORSEC' THEN 'Item Provider Cor.Sec' END
                            ) AS Item_Provider 
                          FROM 
                            Request_Item_Remark 
                          WHERE 
                            Reviewed_Status = 'P' 
                            AND Request_SysNo = a.Request_SysNo
                        ) AS q FOR XML PATH('')
                    ), 
                    1, 
                    1, 
                    ''
                  )
              ) WHEN 'S' THEN --Pending Corp.Sec Approval
              (
                case when bk.Type = 'Payroll' then 'Item Provider Corp.Sec.' else 'Item Provider Treasury' end
              ) WHEN 'T' THEN --Pending Top Management
              (
                SELECT 
                  STUFF(
                    (
                      SELECT 
                        DISTINCT ',' + ISNULL(y.Emp_Name, z.User_Name) 
                      FROM 
                        Request_Item_Detail u 
                        LEFT JOIN Item_Head v ON u.Item_Code = v.Code OUTER APPLY (
                          select 
                            top 1 * 
                          from 
                            ItemApprovalMgt_Detail 
                          where 
                            ItemApprovalMgt_Code = v.ItemApprovalMgt_Code 
                            And Company_Code = v.Company_Code 
                            And (
                              isnull([Type], '') = isnull(
                                (
                                  select 
                                    top 1 [Type] 
                                  from 
                                    Request_Item_BankToken 
                                  where 
                                    Request_SysNo = a.Request_SysNo 
                                  order by 
                                    type desc
                                ), 
                                ''
                              ) 
                              or isnull(
                                (
                                  Select 
                                    top 1 [Type] 
                                  from 
                                    Request_Item_BankToken 
                                  where 
                                    Request_SysNo = a.Request_SysNo 
                                  order by 
                                    type desc
                                ), 
                                ''
                              ) = ''
                            ) 
                          order by 
                            Creation_Date desc
                        ) As w 
                        LEFT JOIN Employee_Head y ON w.User_ID = y.Emp_ID 
                        LEFT JOIN User_Head z ON w.User_ID = z.Emp_ID 
                      WHERE 
                        z.Status = @status_active 
                        AND u.Request_SysNo = a.Request_SysNo FOR XML PATH('')
                    ), 
                    1, 
                    1, 
                    ''
                  )
              ) END 
            FROM 
              Request_Action 
            WHERE 
              Request_ID = a.Request_SysNo 
            ORDER BY 
              Action_Date DESC
          ) AS ActionRequired_By 
        FROM 
          Request_Item_Head a 
          LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code 
          AND a.Emp_ID = b.Emp_ID 
          LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code 
          AND a.Request_Status = e.Code 
          and e.Culture_Code = @culture_code 
          LEFT JOIN Employee_Head f ON a.Company_Code = f.Company_Code 
          AND a.OnBehalf_By = f.Emp_ID 
          LEFT JOIN User_Head g ON a.Company_Code = g.Company_Code 
          AND a.OnBehalf_By = g.User_ID 
          LEFT JOIN Employee_Head h ON a.Company_Code = h.Company_Code 
          AND a.Request_By = h.Emp_ID 
          LEFT JOIN User_Head i ON a.Company_Code = i.Company_Code 
          AND a.Request_By = i.User_ID 
          LEFT JOIN Request_Item_BankToken bk ON bk.Company_Code = a.Company_Code 
          AND a.Request_SysNo = bk.Request_SysNo 
        WHERE 
          a.Company_Code = @company_code 
          AND a.Status = @status_active 
          AND b.Status not in ('I') 
          AND a.Request_Status IN (
            @request_status_pending_HOD, @request_status_pending_itemreviewer, 
            @request_status_pending_corpsec_approval, 
            @request_status_pending_topmgt_approval
          ) 
          AND a.Request_Category = 'B'
      ) as r2 
    WHERE 
      DATEDIFF(
        D, 
        r2.LastAction_On, 
        GETDATE()
      ) > @outstanding_days 
    UNION ALL 
      --System
    SELECT 
      * 
    FROM 
      (
        SELECT 
          3 as No, 
          'System' as Request_Category, 
          (
            SELECT 
              TOP 1 Action_Date 
            FROM 
              Request_Action 
            WHERE 
              Request_ID = a.Request_ID 
            ORDER BY 
              Action_Date DESC
          ) AS LastAction_On, 
          (
            SELECT 
              TOP 1 CASE Next_Status WHEN 'P' THEN --pending HOD approval
              (
                SELECT 
                  ISNULL(y.Emp_Name, '') 
                FROM 
                  Employee_Head x 
                  LEFT JOIN Employee_Head y ON x.HOD_ID = y.Emp_ID 
                WHERE 
                  x.Emp_ID = a.Request_By
              ) WHEN 'C' THEN --pending account approval
              (
                SELECT 
                  ISNULL(y.Emp_Name, z.User_Name) 
                FROM 
                  Master_System x 
                  LEFT JOIN Employee_Head y ON x.Approver2_By = y.Emp_ID 
                  LEFT JOIN User_Head z ON x.Approver2_By = z.User_ID 
                WHERE 
                  System_Code = a.System_Code
              ) WHEN 'V' THEN --pending account provision
              (
                SELECT 
                  ISNULL(y.Emp_Name, z.User_Name) 
                FROM 
                  Master_System x 
                  LEFT JOIN Employee_Head y ON x.Approver1_By = y.Emp_ID 
                  LEFT JOIN User_Head z ON x.Approver1_By = z.User_ID 
                WHERE 
                  System_Code = a.System_Code
              ) END 
            FROM 
              Request_Action 
            WHERE 
              Request_ID = a.Request_ID 
            ORDER BY 
              Action_Date DESC
          ) AS ActionRequired_By 
        FROM 
          Request_Head a 
          LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code 
          AND a.Emp_ID = b.Emp_ID 
          LEFT JOIN SYS_RequestType c ON a.Company_Code = c.Company_Code 
          AND a.Request_Type = c.Code 
          AND c.Culture_Code = @culture_code 
          LEFT JOIN Master_System d ON a.Company_Code = d.Company_Code 
          AND d.System_Code = a.System_Code 
          LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code 
          AND a.Request_Status = e.Code 
          AND e.Culture_Code = @culture_code 
          LEFT JOIN Employee_Head f ON a.Company_Code = f.Company_Code 
          AND a.OnBehalf_By = f.Emp_ID 
          LEFT JOIN User_Head g ON a.Company_Code = g.Company_Code 
          AND a.OnBehalf_By = g.User_ID 
          LEFT JOIN Employee_Head h ON a.Company_Code = h.Company_Code 
          AND a.Request_By = h.Emp_ID 
          LEFT JOIN User_Head i ON a.Company_Code = i.Company_Code 
          AND a.Request_By = i.User_ID 
        WHERE 
          a.Company_Code = @company_code 
          AND a.Status = @status_active 
          AND b.Status not in ('I') 
          AND a.Request_Status IN (
            @request_status_pending_HOD, @request_status_pending_account_approval, 
            @request_status_pending_account_provision
          ) 
          AND (
            (
              d.Navigate_URL != @external_app_url 
              and d.Navigate_URL not like ('%CorpPass%')
            ) 
            OR (
              d.Navigate_URL = @external_app_url 
              AND DATEDIFF(
                D, 
                a.Effective_Date, 
                GETDATE()
              ) > @outstanding_days
            ) 
            OR (
              d.Navigate_URL like ('%CorpPass%') 
              AND DATEDIFF(
                D, 
                a.Effective_Date, 
                GETDATE()
              ) > @outstanding_days
            )
          )
      ) as r3 
    WHERE 
      DATEDIFF(
        D, 
        r3.LastAction_On, 
        GETDATE()
      ) > @outstanding_days 
    UNION ALL 
      --Handover
    SELECT 
      distinct * 
    FROM 
      (
        SELECT 
          4 as No, 
          'Handover' as Request_Category, 
          (
            isnull(
              (
                SELECT 
                  TOP 1 LastUpdated_Date 
                FROM 
                  Handover_Item_Detail_History 
                WHERE 
                  Handover_SysNo = f.Handover_SysNo 
                  AND Sequence = g.Sequence
              ), 
              h.LastUpdated_Date
            )
          ) AS LastAction_On, 
          (
            SELECT 
              CASE mic.ItemProvider_Code WHEN 'ITHD' THEN 'Item Provider IT' WHEN 'HRADM' THEN 'Item Provider Admin' --WHEN 'CORSEC' THEN  'Item Provider Corp.Sec.'
              WHEN 'CORSEC' THEN (
                case when bk.Type = 'Payroll' then 'Item Provider Corp.Sec.' else 'Item Provider Treasury' end
              ) end
          ) AS ActionRequired_By 
        FROM 
          Request_Item_Head h 
          LEFT JOIN Handover_Item_Head f ON h.Request_SysNo = f.Request_SysNo 
          LEFT JOIN Handover_Item_Detail g ON f.Handover_SysNo = g.Handover_SysNo 
          LEFT JOIN Employee_Head i ON h.Company_Code = i.Company_Code 
          AND h.Emp_ID = i.Emp_ID 
          LEFT JOIN SYS_HandoverItemDetailStatus j ON g.Company_Code = j.Company_Code 
          AND g.HandoverItemDetail_Status = j.Code 
          and j.Culture_Code = @culture_code 
          LEFT JOIN Employee_Head k ON h.Company_Code = k.Company_Code 
          AND h.OnBehalf_By = k.Emp_ID 
          LEFT JOIN User_Head l ON h.Company_Code = l.Company_Code 
          AND h.OnBehalf_By = l.User_ID 
          LEFT JOIN Employee_Head m ON h.Company_Code = m.Company_Code 
          AND h.Request_By = m.Emp_ID 
          LEFT JOIN User_Head n ON h.Company_Code = n.Company_Code 
          AND h.Request_By = n.User_ID 
          LEFT JOIN Request_Item_BankToken bk ON bk.Company_Code = n.Company_Code 
          AND h.Request_SysNo = bk.Request_SysNo 
          left join Request_Item_Detail rd on h.Request_SysNo = rd.Request_SysNo 
          left join Item_Head ih on ih.Code = rd.Item_Code 
          left join Master_ItemCategory mic on mic.Code = ih.ItemCategory_Code 
        WHERE 
          h.Company_Code = @company_code 
          AND i.Status not in ('I') 
          AND (h.Status = @status_active) 
          AND (
            isnull(f.Status, @status_active)= @status_active
          ) 
          and (
            (
              g.HandoverItemDetail_Status IN (
                @handoverdetail_status_purchasing, 
                @handoverdetail_status_pending_collection, 
                @handoverdetail_status_processing
              )
            ) 
            or (
              isnull(g.HandoverItemDetail_Status, '') = '' 
              and h.Request_Status in ('H')
            )
          )
      ) as r4 
    WHERE 
      DATEDIFF(
        D, 
        r4.LastAction_On, 
        GETDATE()
      ) > @outstanding_days
  ) as q 
GROUP BY 
  q.ActionRequired_By, 
  q.Request_Category, 
  q.No 
HAVING 
  COUNT(q.ActionRequired_By) > 0 
ORDER BY 
  q.No

            
      ;
      --Approval Sheet
	  

			        SELECT distinct Request_Date AS [Request Date],[Days],Emp_ID AS [Employee ID],Emp_Name AS [Employee Name],Requester_Name AS [Requester Name],
               Request_Status_Desc AS [Current Status],ActionRequired_By AS [Action Required],Request_Category AS [Request],
               Request_Detail AS [Request Detail],Request_RefNo AS [Request Ref No]
        FROM 
        (   --System
            SELECT a.Company_Code,'System' Request_Category, a.Request_ID AS Request_RefNo, a.Request_ID AS Request_SysNo, REPLACE(CONVERT(NVARCHAR, a.Creation_Date, 106), ' ', '-') as Request_Date, 
            DATEDIFF(d, a.Creation_Date,GETDATE()) as [Days],a.Emp_ID, b.Emp_Name, a.Request_Type, c.Description AS Request_Type_Desc,
            d.System_Description AS Request_Detail, a.Request_Status, e.Description AS Request_Status_Desc, d.System_code, d.Navigate_URL, 
            a.User_Type, a.OnBehalf_By, a.Request_By,ISNULL(ISNULL(ISNULL(f.Emp_Name, g.User_Name), h.Emp_Name),i.User_Name) AS Requester_Name,
            (SELECT TOP 1 Action_Date 
             FROM Request_Action 
             WHERE Request_ID=a.Request_ID 
             ORDER BY Action_Date DESC) AS LastAction_On,
            (SELECT TOP 1 ISNULL(ISNULL(y.Emp_Name,z.User_Name),'')
             FROM Request_Action x 
	            LEFT JOIN Employee_Head y ON x.Action_By=y.Emp_ID 
	            LEFT JOIN User_Head z ON x.Action_By=z.User_ID 
             WHERE Request_ID=a.Request_ID 
             ORDER BY Action_Date DESC) AS LastAction_By,
            (SELECT TOP 1 CASE Next_Status 
               WHEN 'P' THEN --pending HOD approval
               (SELECT ISNULL(y.Emp_Name,'') FROM Employee_Head x 
		            LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
                WHERE x.Emp_ID=a.Request_By)
               WHEN 'C' THEN  --pending account approval
                (SELECT ISNULL(y.Emp_Name,z.User_Name) 
                FROM Master_System x 
		            LEFT JOIN Employee_Head y ON x.Approver2_By=y.Emp_ID 
		            LEFT JOIN User_Head z	  ON x.Approver2_By=z.User_ID 
                WHERE System_Code=a.System_Code) 
               WHEN 'V' THEN  --pending account provision
                (SELECT ISNULL(y.Emp_Name,z.User_Name) 
                 FROM Master_System x 
		            LEFT JOIN Employee_Head y ON x.Approver1_By=y.Emp_ID 
		            LEFT JOIN User_Head z     ON x.Approver1_By=z.User_ID 
                 WHERE System_Code=a.System_Code) 
             END FROM Request_Action WHERE Request_ID=a.Request_ID ORDER BY Action_Date DESC) AS ActionRequired_By
            FROM Request_Head a
             LEFT JOIN Employee_Head b     ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
             LEFT JOIN SYS_RequestType c   ON a.Company_Code = c.Company_Code AND a.Request_Type = c.Code AND c.Culture_Code = @culture_code 
             LEFT JOIN Master_System d     ON a.Company_Code = d.Company_Code AND d.System_Code = a.System_Code 
             LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code AND e.Culture_Code = @culture_code
             LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
             LEFT JOIN User_Head g		     ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
             LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
             LEFT JOIN User_Head i		     ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 
            WHERE a.Company_Code = @company_code 
                  AND a.Status = @status_active
				  AND b.Status not in ('I')
                  AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_account_approval,@request_status_pending_account_provision)
                  AND ((d.Navigate_URL != @external_app_url and d.Navigate_URL not like ('%CorpPass%')) OR (d.Navigate_URL = @external_app_url AND DATEDIFF(D,a.Effective_Date,GETDATE()) > @outstanding_days) OR (d.Navigate_URL like ('%CorpPass%') AND DATEDIFF(D,a.Effective_Date,GETDATE()) > @outstanding_days))
           UNION 
           --Item
           SELECT a.Company_Code,'Item' Request_Category,  a.Request_RefNo, a.Request_SysNo, REPLACE(CONVERT(NVARCHAR, a.Creation_Date, 106), ' ', '-') as Request_Date, 
                  DATEDIFF(d, a.Creation_Date,GETDATE()) as [Days],a.Emp_ID, b.Emp_Name, 'N' AS Request_Type, 
            (SELECT description FROM SYS_RequestType WHERE Code='N' and Culture_Code='en-US') AS Request_Type_Desc,
             ISNULL((SELECT STUFF((SELECT DISTINCT ',' + y.Description 
		            FROM	Request_Item_Detail RID 
		              LEFT JOIN Item_Head As y			ON RID.Company_Code = y.Company_Code AND RID.Item_Code = y.Code
		              LEFT JOIN Master_ItemCategory As x  ON RID.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code
		              LEFT JOIN SYS_ItemProvider as z     ON RID.Company_Code = z.Company_Code AND z.Code = x.ItemProvider_Code AND z.Culture_Code = @culture_code 
		            WHERE a.Request_SysNo = RID.Request_SysNo	AND RID.Company_Code = a.Company_Code 
                FOR XML PATH ('')), 1, 1, '')),'')  AS Request_Detail , 
          a.Request_Status, 
		  (select case when e.Code = @request_status_pending_corpsec_approval and bk.Type = 'Non-Payroll' then 'Pending Treasury Approval' else e.Description end) as Request_Status_Desc, 	
		  'ITEM', 'RequestItemEntry.aspx', 
          'I' User_Type, a.OnBehalf_By, a.Request_By,ISNULL(ISNULL(ISNULL(f.Emp_Name, g.User_Name), h.Emp_Name),i.User_Name) AS Requester_Name,
          (SELECT TOP 1 Action_Date 
           FROM Request_Action 
           WHERE Request_ID=a.Request_SysNo 
           ORDER BY Action_Date DESC) AS LastAction_On,
          (SELECT TOP 1 ISNULL(y.Emp_Name,'') 
           FROM Request_Action x 
           LEFT JOIN Employee_Head y ON x.Action_By=y.Emp_ID 
           WHERE Request_ID=a.Request_SysNo AND Action_By != 'SYSTEM'
           ORDER BY Action_Date DESC) AS LastAction_By,
          (SELECT TOP 1 CASE Next_Status 
           WHEN 'P' THEN 
             (SELECT ISNULL(ISNULL(y.Emp_Name,z.User_Name),'')
              FROM Employee_Head x 
		        LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
		        LEFT JOIN User_Head z     ON x.HOD_ID=z.User_ID 
	          WHERE x.Emp_ID=a.Request_By)
           WHEN 'D' THEN  --Pending Item Review
             (SELECT STUFF((SELECT DISTINCT ',' + Item_Provider 
                FROM (
			          SELECT (CASE Provider_Code 
			            WHEN 'ITHD' THEN 'Item Provider IT'
			            WHEN 'HRADM' THEN 'Item Provider Admin'
			            WHEN 'CORSEC' THEN  (case when bk.Type = 'Payroll' then 'Item Provider Corp.Sec.' else 'Treasury' end)	
			            END) AS Item_Provider
			          FROM Request_Item_Remark 
			          WHERE Reviewed_Status='P' AND Request_SysNo=a.Request_SysNo 
		          ) AS q FOR XML PATH('')),1,1,''))
	        WHEN 'S' THEN --Pending Corp.Sec Approval
		        (case when bk.Type = 'Payroll' then 'Item Provider Corp.Sec.' else 'Item Provider Treasury' end)	
	        WHEN 'T' THEN --Pending Top Management
		        (SELECT STUFF((SELECT DISTINCT ',' + ISNULL(y.Emp_Name,z.User_Name)
                 FROM Request_Item_Detail u 
                  LEFT JOIN Item_Head v				 ON u.Item_Code=v.Code 
                  			  OUTER APPLY 
            (select top 1 * from ItemApprovalMgt_Detail 
             where ItemApprovalMgt_Code = v.ItemApprovalMgt_Code
             And Company_Code = v.Company_Code
             And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') or  
             isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') = '') 
             order by Creation_Date desc 
             ) As w
                  LEFT JOIN Employee_Head y			 ON w.User_ID=y.Emp_ID
                  LEFT JOIN User_Head z				 ON w.User_ID=z.Emp_ID 
		        WHERE z.Status=@status_active AND u.Request_SysNo=a.Request_SysNo 
		        FOR XML PATH('')),1,1,''))
            END 
          FROM Request_Action WHERE Request_ID=a.Request_SysNo ORDER BY Action_Date DESC) AS ActionRequired_By    
          FROM Request_Item_Head a 
           LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
           LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code and e.Culture_Code = @culture_code  
           LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
           LEFT JOIN User_Head g		     ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
           LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
           LEFT JOIN User_Head i		     ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 
		   LEFT JOIN Request_Item_BankToken bk		   ON bk.Company_Code = a.Company_Code AND a.Request_SysNo = bk.Request_SysNo

		
          WHERE a.Company_Code = @company_code 
                AND a.Status = @status_active 
				AND b.Status not in ('I')
                AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_itemreviewer,@request_status_pending_corpsec_approval,@request_status_pending_topmgt_approval)
        ) as Result
       WHERE DATEDIFF(D,LastAction_On,GETDATE()) > @outstanding_days 
       ORDER BY Request_Category,Request_Date
    ; 
    --Handover Sheet
  SELECT distinct Request_Date AS [Request Date],[Days],Emp_ID AS [Employee ID],Emp_Name AS [Employee Name],Requester_Name AS [Requester Name],[Handover_Status_Desc] AS [Current Status],
               ActionRequired_By AS [Action Required],Item_Detail AS [Item Description],Request_RefNo AS [Request Ref No]
        FROM (
	        SELECT  h.Company_Code, 'Handover' Request_Category, f.Handover_SysNo, h.Request_RefNo, h.Request_SysNo, 
		             f.Handover_RefNo, REPLACE(CONVERT(NVARCHAR, h.Creation_Date, 106), ' ', '-') as Request_Date,DATEDIFF(d, h.Creation_Date,GETDATE()) as [Days], h.Emp_ID, i.Emp_Name, 'N' AS Request_Type, 
	               isnull(g.HandoverItemDetail_Status,h.Request_Status) as HandoverItemDetail_Status, 
				   isnull(j.Description,rs.Description) as Handover_Status_Desc, 
	               h.OnBehalf_By, h.Request_By,ISNULL(ISNULL(ISNULL(k.Emp_Name, l.User_Name), m.Emp_Name),n.User_Name) AS Requester_Name,
	               isnull((SELECT TOP 1 LastUpdated_Date FROM Handover_Item_Detail_History WHERE Handover_SysNo=f.Handover_SysNo AND Sequence=g.Sequence),h.LastUpdated_Date) AS LastAction_On,
	              (SELECT TOP 1 ISNULL(ISNULL(y.Emp_Name,z.User_Name) ,'')
	               FROM Handover_Item_Detail_History x 
		               LEFT JOIN Employee_Head y ON x.LastUpdated_By=y.Emp_ID 
		               LEFT JOIN User_Head z ON x.LastUpdated_By=z.User_ID 
	               WHERE Handover_SysNo=f.Handover_SysNo AND Sequence=g.Sequence AND HandoverItemDetail_Status=g.HandoverItemDetail_Status) AS LastAction_By,
	              (SELECT  CASE mic.ItemProvider_Code
			            WHEN 'ITHD' THEN 'Item Provider IT'   
			            WHEN 'HRADM' THEN 'Item Provider Admin'
						--WHEN 'CORSEC' THEN  'Item Provider Corp.Sec.'
						WHEN 'CORSEC' THEN  (case when bk.Type = 'Payroll' then 'Item Provider Corp.Sec.' else 'Item Provider Treasury' end) end) AS ActionRequired_By,
	              isnull((SELECT TOP 1 case when item_code = 'MISC' and cast(Item_Remark as varchar) != '' then  Item_Description + ' (' + Item_Remark + ')' when item_code = 'MISC' and cast(Item_Info as varchar) != '' then  Item_Description + ' (' + Item_Info + ')' else Item_Description end as Item_Description FROM Handover_Item_Detail_History WHERE Handover_SysNo=f.Handover_SysNo AND Sequence=g.Sequence ORDER BY Creation_Date DESC),ih.Description) AS Item_Detail 
	        FROM Request_Item_Head h
	             left join Handover_Item_Head f ON h.Request_SysNo = f.Request_SysNo 
		         LEFT JOIN Handover_Item_Detail g ON f.Handover_SysNo=g.Handover_SysNo 
		         LEFT JOIN Employee_Head i	      ON h.Company_Code = i.Company_Code AND h.Emp_ID = i.Emp_ID 
		         LEFT JOIN SYS_HandoverItemDetailStatus j ON g.Company_Code = j.Company_Code AND g.HandoverItemDetail_Status = j.Code and j.Culture_Code = @culture_code  
		         LEFT JOIN Employee_Head k        ON h.Company_Code = k.Company_Code AND h.OnBehalf_By = k.Emp_ID 
		         LEFT JOIN User_Head l		        ON h.Company_Code = l.Company_Code AND h.OnBehalf_By = l.User_ID 
		         LEFT JOIN Employee_Head m	      ON h.Company_Code = m.Company_Code AND h.Request_By = m.Emp_ID 
		         LEFT JOIN User_Head n		        ON h.Company_Code = n.Company_Code AND h.Request_By = n.User_ID 
	        	LEFT JOIN Request_Item_BankToken bk		   ON bk.Company_Code = n.Company_Code AND h.Request_SysNo = bk.Request_SysNo
				LEFT JOIN SYS_RequestStatus rs  ON  h.Request_Status = rs.Code and rs.Culture_Code = @culture_code  
				left join Request_Item_Detail rd on h.Request_SysNo = rd.Request_SysNo
				left join Item_Head ih on ih.Code = rd.Item_Code
				left join Master_ItemCategory mic on mic.Code = ih.ItemCategory_Code
			WHERE h.Company_Code = @company_code 
			AND i.Status not in ('I')
			AND (h.Status = @status_active)
			AND (isnull(f.Status,@status_active)= @status_active)
			and (
					(g.HandoverItemDetail_Status IN (@handoverdetail_status_purchasing,@handoverdetail_status_pending_collection,@handoverdetail_status_processing))
					or
					(isnull(g.HandoverItemDetail_Status,'') = '' and h.Request_Status in ('H'))
				)
        ) AS results 
          WHERE DATEDIFF(D,LastAction_On,GETDATE()) > @outstanding_days 
          ORDER BY [Request Date]     

                     </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_HOD", GeneralManager.GetRequestStatusPendingHODApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_account_approval", GeneralManager.GetRequestStatusPendingAccountApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_account_provision", GeneralManager.GetRequestStatusPendingApplicationOwnerApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_itemreviewer", GeneralManager.GetRequestStatusPendingItemProviderReview)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_corpsec_approval", GeneralManager.GetRequestStatusPendingCorpSecApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_topmgt_approval", GeneralManager.GetRequestStatusPendingTopManagementApproval)
            sqlCmd.Parameters.AddWithValue("@outstanding_days", rIntDays)
            sqlCmd.Parameters.AddWithValue("@handoverdetail_status_purchasing", GeneralManager.GetHandoverItemDetailStatusPurchasing)
            sqlCmd.Parameters.AddWithValue("@handoverdetail_status_pending_collection", GeneralManager.GetHandoverItemDetailStatusPendingCollection)
            sqlCmd.Parameters.AddWithValue("@handoverdetail_status_processing", GeneralManager.GetHandoverItemDetailStatusProcessing)
            sqlCmd.Parameters.AddWithValue("@external_app_url", "ExternalUserBrowse.aspx")

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOutstandingRequestReport"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis
    End Function

    Public Shared Function GetOutstandingExitClearanceReport(ByVal rStrConn As String, ByRef rObjMessage As MessageObject) As DataSet
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""
        Dim i As Integer = 0

        conSQL = New SqlConnection(rStrConn)
        conSQL.Open()

        Try


            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
        SELECT * FROM (
	        SELECT a.Emp_ID AS [Employee ID] , b.Emp_Name AS [Employee Name],REPLACE(CONVERT(NVARCHAR, a.LastPhysicalday_Date, 106), ' ', '-')  AS [Physical Last Date], REPLACE(CONVERT(NVARCHAR, a.LastOfficialday_Date, 106), ' ', '-')  AS [Official Last Date], c.Emp_Name AS Supervisor, d.Emp_Name AS HOD, 
		           (Select ISNULL(status,'Y') From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ExitClearanceHandler_Code = @SupervisorCode) AS [Supervisor Status],
		           (Select ISNULL(status,'Y') From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ExitClearanceHandler_Code = @ITCode) AS [IT Status], 
                   [Corp.sec Status] = CASE WHEN (Select count(ExitClearance_SysNo) From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ISNULL(status,'Y') = 'N' and ExitClearanceHandler_Code like @CorpsecCode) > 0 THEN 'N' ELSE 'Y' END,
		           (Select ISNULL(status,'Y') From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ExitClearanceHandler_Code = @AdminCode) AS [Admin Status],
		           (Select ISNULL(status,'Y') From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ExitClearanceHandler_Code = @HRCode) AS [HR Status] 
	        FROM   ExitClearance_Head AS a 
			         LEFT JOIN Employee_Head AS b on a.Company_Code = b.Company_Code and b.Emp_ID = a.Emp_ID 
			         LEFT JOIN Employee_Head AS c on c.Company_Code = b.Company_Code and b.Reporting_To = c.Emp_ID 
			         LEFT JOIN Employee_Head AS d on d.Company_Code = b.Company_Code and b.HOD_ID = d.Emp_ID 
			         LEFT JOIN SYS_ExitClearanceHeadStatus AS e on e.Company_Code = a.Company_Code and a.Status = e.Code and e.Culture_Code = @culture_code 
			         LEFT JOIN OrgStruct_Head AS f on f.Company_Code = b.Company_Code and b.OrgStruct_Code = f.OrgStruct_Code 
			         LEFT JOIN OrgStruct_Dept AS g on g.Company_Code = b.Company_Code and b.OrgStruct_Code = g.OrgStruct_Code and b.Dept_Code = g.Dept_Code 
	        WHERE a.Company_Code = @company_code AND 
                DATEDIFF(DAY,a.LastPhysicalday_Date,GETDATE()) > 0 AND
                a.Status= @status_active
        ) AS q
        WHERE q.[Supervisor Status]=@no_code OR q.[IT Status]=@no_code OR q.[Corp.sec Status]=@no_code OR q.[Admin Status]=@no_code OR q.[HR Status]=@no_code		   
        ORDER BY q.[Physical Last Date] 
        </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlCmd.Parameters.AddWithValue("@no_code", GeneralManager.GetNoCode)
            sqlCmd.Parameters.Add("@SupervisorCode", SqlDbType.VarChar).Value = GeneralManager.GetExitClearanceHandlerSupervisor
            sqlCmd.Parameters.Add("@ITCode", SqlDbType.VarChar).Value = GeneralManager.GetItemProviderITCode
            'sqlCmd.Parameters.Add("@CorpsecCode", SqlDbType.VarChar).Value = GeneralManager.GetItemProviderCorporateSecretaryCode
            sqlCmd.Parameters.AddWithValue("@CorpsecCode", "%" & GeneralManager.GetItemProviderCorporateSecretaryCode & "%")
            sqlCmd.Parameters.Add("@AdminCode", SqlDbType.VarChar).Value = GeneralManager.GetExitClearanceHandlerAdmin
            sqlCmd.Parameters.Add("@HRCode", SqlDbType.VarChar).Value = GeneralManager.GetExitClearanceHandlerHR

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

            For Each row As DataRow In dtsThis.Tables(0).Rows
                If row.Item("Supervisor Status") = "Y" Then
                    row.Item("Supervisor Status") = GeneralManager.GetExitClearanceClearStatus
                ElseIf row.Item("Supervisor Status") = "N" Then
                    row.Item("Supervisor Status") = GeneralManager.GetExitClearancePendingStatus
                End If
                If row.Item("IT Status") = "Y" Then
                    row.Item("IT Status") = GeneralManager.GetExitClearanceClearStatus
                ElseIf row.Item("IT Status") = "N" Then
                    row.Item("IT Status") = GeneralManager.GetExitClearancePendingStatus
                End If
                If row.Item("Corp.sec Status") = "Y" Then
                    row.Item("Corp.sec Status") = GeneralManager.GetExitClearanceClearStatus
                ElseIf row.Item("Corp.sec Status") = "N" Then
                    row.Item("Corp.sec Status") = GeneralManager.GetExitClearancePendingStatus
                End If
                If row.Item("Admin Status") = "Y" Then
                    row.Item("Admin Status") = GeneralManager.GetExitClearanceClearStatus
                ElseIf row.Item("Admin Status") = "N" Then
                    row.Item("Admin Status") = GeneralManager.GetExitClearancePendingStatus
                End If
                If row.Item("HR Status") = "Y" Then
                    row.Item("HR Status") = GeneralManager.GetExitClearanceClearStatus
                ElseIf row.Item("HR Status") = "N" Then
                    row.Item("HR Status") = GeneralManager.GetExitClearancePendingStatus
                End If
            Next

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOutstandingExitClearanceReport"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis
    End Function

    Public Shared Function GetMobileItemReport(ByVal rStrConn As String, ByVal rIntDays As Integer, ByRef rObjMessage As MessageObject) As DataSet
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""
        Dim i As Integer = 0

        conSQL = New SqlConnection(rStrConn)
        conSQL.Open()

        Try


            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
                   --Summary sheet
        SELECT q.No, q.Request_Category as [Request Category], q.ActionRequired_By as [Action Required],COUNT(q.ActionRequired_By) AS Total FROM (
        --IT/Admin/Corp.Sec.Item
            SELECT * FROM 
            (
			        SELECT 1 as No, 'IT/Admin/Corp.Sec.Item' as Request_Category, 	
				        (SELECT TOP 1 Action_Date 
				           FROM Request_Action 
				           WHERE Request_ID=a.Request_SysNo 
				           ORDER BY Action_Date DESC) AS LastAction_On,
				        (SELECT TOP 1 CASE Next_Status 
				           WHEN 'P' THEN 
					         (SELECT ISNULL(ISNULL(y.Emp_Name,z.User_Name),'')
					          FROM Employee_Head x 
						        LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
						        LEFT JOIN User_Head z     ON x.HOD_ID=z.User_ID 
					          WHERE x.Emp_ID=a.Request_By)
				           WHEN 'D' THEN  --Pending Item Review
					         (SELECT STUFF((SELECT DISTINCT ',' + Item_Provider 
					          FROM (
							        SELECT (CASE Provider_Code 
							          WHEN 'ITHD' THEN 'Item Provider IT'
							          WHEN 'HRADM' THEN 'Item Provider Admin'
							          WHEN 'CORSEC' THEN 'Item Provider Cor.Sec'
							          END) AS Item_Provider
							        FROM Request_Item_Remark 
							        WHERE Reviewed_Status='P' AND Request_SysNo=a.Request_SysNo 
						        ) AS q FOR XML PATH('')),1,1,''))
					        WHEN 'S' THEN --Pending Corp.Sec Approval
						        'Item Provider Corp. Sec.'
					        WHEN 'T' THEN --Pending Top Management
						        (SELECT STUFF((SELECT DISTINCT ',' + ISNULL(y.Emp_Name,z.User_Name)
						         FROM Request_Item_Detail u 
						          LEFT JOIN Item_Head v				 ON u.Item_Code=v.Code 
						          			  OUTER APPLY 
            (select top 1 * from ItemApprovalMgt_Detail 
             where ItemApprovalMgt_Code = v.ItemApprovalMgt_Code
             And Company_Code = v.Company_Code
             And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') or  
             isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') = '') 
             order by Creation_Date desc 
             ) As w
						          LEFT JOIN Employee_Head y			 ON w.User_ID=y.Emp_ID
						          LEFT JOIN User_Head z				 ON w.User_ID=z.Emp_ID 
						        WHERE z.Status=@status_active AND u.Request_SysNo=a.Request_SysNo 
						        FOR XML PATH('')),1,1,''))
					        END 
				          FROM Request_Action WHERE Request_ID=a.Request_SysNo ORDER BY Action_Date DESC) AS ActionRequired_By

			        FROM Request_Item_Head a 
			         LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
			         LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code and e.Culture_Code = @culture_code  
			         LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
			         LEFT JOIN User_Head g		   ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
			         LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
			         LEFT JOIN User_Head i		   ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 

			        WHERE a.Company_Code = @company_code AND a.Status = @status_active 
			          AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_itemreviewer,@request_status_pending_corpsec_approval,@request_status_pending_topmgt_approval)
			          AND a.Request_Category = 'C'
	          ) as r1
		        WHERE DATEDIFF(D,r1.LastAction_On,GETDATE()) > @outstanding_days  
         UNION ALL	  
         --Bank Token
	        SELECT * FROM
	        (
		          SELECT 2 as No, 'Bank Token' as Request_Category, 
			        (SELECT TOP 1 Action_Date 
			           FROM Request_Action 
			           WHERE Request_ID=a.Request_SysNo 
			           ORDER BY Action_Date DESC) AS LastAction_On,
			        (SELECT TOP 1 CASE Next_Status 
			           WHEN 'P' THEN 
				         (SELECT ISNULL(ISNULL(y.Emp_Name,z.User_Name),'')
				          FROM Employee_Head x 
					        LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
					        LEFT JOIN User_Head z     ON x.HOD_ID=z.User_ID 
				          WHERE x.Emp_ID=a.Request_By)
			           WHEN 'D' THEN  --Pending Item Review
				         (SELECT STUFF((SELECT DISTINCT ',' + Item_Provider 
				          FROM (
						        SELECT (CASE Provider_Code 
						          WHEN 'ITHD' THEN 'Item Provider IT'
						          WHEN 'HRADM' THEN 'Item Provider Admin'
						          WHEN 'CORSEC' THEN 'Item Provider Cor.Sec'
						          END) AS Item_Provider
						        FROM Request_Item_Remark 
						        WHERE Reviewed_Status='P' AND Request_SysNo=a.Request_SysNo 
					        ) AS q FOR XML PATH('')),1,1,''))
				        WHEN 'S' THEN --Pending Corp.Sec Approval
					        'Item Provider Corp. Sec.'
				        WHEN 'T' THEN --Pending Top Management
					        (SELECT STUFF((SELECT DISTINCT ',' + ISNULL(y.Emp_Name,z.User_Name)
					         FROM Request_Item_Detail u 
					          LEFT JOIN Item_Head v				 ON u.Item_Code=v.Code 
					          			  OUTER APPLY 
            (select top 1 * from ItemApprovalMgt_Detail 
             where ItemApprovalMgt_Code = v.ItemApprovalMgt_Code
             And Company_Code = v.Company_Code
             And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') or  
             isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') = '') 
             order by Creation_Date desc 
             ) As w
					          LEFT JOIN Employee_Head y			 ON w.User_ID=y.Emp_ID
					          LEFT JOIN User_Head z				 ON w.User_ID=z.Emp_ID 
					        WHERE z.Status=@status_active AND u.Request_SysNo=a.Request_SysNo 
					        FOR XML PATH('')),1,1,''))
				        END 
			          FROM Request_Action WHERE Request_ID=a.Request_SysNo ORDER BY Action_Date DESC) AS ActionRequired_By
		        FROM Request_Item_Head a 
		         LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
		         LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code and e.Culture_Code = @culture_code  
		         LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
		         LEFT JOIN User_Head g		   ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
		         LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
		         LEFT JOIN User_Head i		   ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 	 
		        WHERE a.Company_Code = @company_code AND a.Status = @status_active 
		          AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_itemreviewer,@request_status_pending_corpsec_approval,@request_status_pending_topmgt_approval)
		          AND a.Request_Category = 'B'
	        ) as r2
	          WHERE DATEDIFF(D,r2.LastAction_On,GETDATE()) > @outstanding_days 
         UNION ALL
          --System
	        SELECT * FROM
	        (
		         SELECT 3 as No, 'System' as Request_Category,
			        (SELECT TOP 1 Action_Date 
			         FROM Request_Action 
			         WHERE Request_ID=a.Request_ID 
			         ORDER BY Action_Date DESC) AS LastAction_On, 	  
			        (SELECT TOP 1 CASE Next_Status 
			           WHEN 'P' THEN --pending HOD approval
			           (SELECT ISNULL(y.Emp_Name,'') FROM Employee_Head x 
					        LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
				        WHERE x.Emp_ID=a.Request_By)
			           WHEN 'C' THEN  --pending account approval
				        (SELECT ISNULL(y.Emp_Name,z.User_Name) 
				        FROM Master_System x 
					        LEFT JOIN Employee_Head y ON x.Approver2_By=y.Emp_ID 
					        LEFT JOIN User_Head z	  ON x.Approver2_By=z.User_ID 
				        WHERE System_Code=a.System_Code) 
			           WHEN 'V' THEN  --pending account provision
				        (SELECT ISNULL(y.Emp_Name,z.User_Name) 
				         FROM Master_System x 
					        LEFT JOIN Employee_Head y ON x.Approver1_By=y.Emp_ID 
					        LEFT JOIN User_Head z     ON x.Approver1_By=z.User_ID 
				         WHERE System_Code=a.System_Code) 
			         END FROM Request_Action WHERE Request_ID=a.Request_ID ORDER BY Action_Date DESC) AS ActionRequired_By

			        FROM Request_Head a
			         LEFT JOIN Employee_Head b     ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
			         LEFT JOIN SYS_RequestType c   ON a.Company_Code = c.Company_Code AND a.Request_Type = c.Code AND c.Culture_Code = @culture_code 
			         LEFT JOIN Master_System d     ON a.Company_Code = d.Company_Code AND d.System_Code = a.System_Code 
			         LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code AND e.Culture_Code = @culture_code
			         LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
			         LEFT JOIN User_Head g		   ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
			         LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
			         LEFT JOIN User_Head i		   ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 
			        WHERE a.Company_Code = @company_code 
			           AND a.Status = @status_active
			           AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_account_approval,@request_status_pending_account_provision)
                 AND ((d.Navigate_URL != @external_app_url and d.Navigate_URL not like ('%CorpPass%')) OR (d.Navigate_URL = @external_app_url AND DATEDIFF(D,a.Effective_Date,GETDATE()) > @outstanding_days) OR (d.Navigate_URL like ('%CorpPass%') AND DATEDIFF(D,a.Effective_Date,GETDATE()) > @outstanding_days))
	         ) as r3
	           WHERE DATEDIFF(D,r3.LastAction_On,GETDATE()) > @outstanding_days  
         UNION ALL
          --Handover
	        SELECT * FROM 
	        (
		        SELECT 4 as No,'Handover' as Request_Category, 
		          (SELECT TOP 1 LastUpdated_Date FROM Handover_Item_Detail_History WHERE Handover_SysNo=f.Handover_SysNo AND Sequence=g.Sequence) AS LastAction_On,
		          (SELECT TOP 1 CASE ItemProvider_Code  
				        WHEN 'ITHD' THEN 'Item Provider IT'   
				        WHEN 'HRADM' THEN 'Item Provider Admin'
				        WHEN 'CORSEC' THEN 'Item Provider Corp.Sec.'	
			        END FROM Handover_Item_Head WHERE Handover_SysNo=g.Handover_SysNo) AS ActionRequired_By
		        FROM 
		         Handover_Item_Head f 
			         LEFT JOIN Handover_Item_Detail g ON f.Handover_SysNo=g.Handover_SysNo 
			         LEFt JOIN Request_Item_Head h ON h.Request_SysNo = f.Request_SysNo 
			         LEFT JOIN Employee_Head i	   ON h.Company_Code = i.Company_Code AND h.Emp_ID = i.Emp_ID 
			         LEFT JOIN SYS_HandoverItemDetailStatus j ON g.Company_Code = j.Company_Code AND g.HandoverItemDetail_Status = j.Code and j.Culture_Code = @culture_code  
			         LEFT JOIN Employee_Head k     ON h.Company_Code = k.Company_Code AND h.OnBehalf_By = k.Emp_ID 
			         LEFT JOIN User_Head l		   ON h.Company_Code = l.Company_Code AND h.OnBehalf_By = l.User_ID 
			         LEFT JOIN Employee_Head m	   ON h.Company_Code = m.Company_Code AND h.Request_By = m.Emp_ID 
			         LEFT JOIN User_Head n		   ON h.Company_Code = n.Company_Code AND h.Request_By = n.User_ID 
		        WHERE h.Company_Code = @company_code AND h.Status = @status_active 
		          AND f.Status IN (@status_active) AND g.HandoverItemDetail_Status IN (@handoverdetail_status_purchasing,@handoverdetail_status_pending_collection,@handoverdetail_status_processing)
           ) as r4 
             WHERE DATEDIFF(D,r4.LastAction_On,GETDATE()) > @outstanding_days 
        ) as q
        GROUP BY q.ActionRequired_By,q.Request_Category,q.No
        HAVING COUNT(q.ActionRequired_By) > 0
        ORDER BY q.No                  
      ;
      --Approval Sheet
        SELECT Request_Date AS [Request Date],[Days],Emp_ID AS [Employee ID],Emp_Name AS [Employee Name],Requester_Name AS [Requester Name],
               Request_Status_Desc AS [Currect Status],ActionRequired_By AS [Action Required],Request_Category AS [Request],
               Request_Detail AS [Request Detail],Request_RefNo AS [Request Ref No]
        FROM 
        (   --System
            SELECT a.Company_Code,'System' Request_Category, a.Request_ID AS Request_RefNo, a.Request_ID AS Request_SysNo, REPLACE(CONVERT(NVARCHAR, a.Creation_Date, 106), ' ', '-') as Request_Date, 
            DATEDIFF(d, a.Creation_Date,GETDATE()) as [Days],a.Emp_ID, b.Emp_Name, a.Request_Type, c.Description AS Request_Type_Desc,
            d.System_Description AS Request_Detail, a.Request_Status, e.Description AS Request_Status_Desc, d.System_code, d.Navigate_URL, 
            a.User_Type, a.OnBehalf_By, a.Request_By,ISNULL(ISNULL(ISNULL(f.Emp_Name, g.User_Name), h.Emp_Name),i.User_Name) AS Requester_Name,
            (SELECT TOP 1 Action_Date 
             FROM Request_Action 
             WHERE Request_ID=a.Request_ID 
             ORDER BY Action_Date DESC) AS LastAction_On,
            (SELECT TOP 1 ISNULL(ISNULL(y.Emp_Name,z.User_Name),'')
             FROM Request_Action x 
	            LEFT JOIN Employee_Head y ON x.Action_By=y.Emp_ID 
	            LEFT JOIN User_Head z ON x.Action_By=z.User_ID 
             WHERE Request_ID=a.Request_ID 
             ORDER BY Action_Date DESC) AS LastAction_By,
            (SELECT TOP 1 CASE Next_Status 
               WHEN 'P' THEN --pending HOD approval
               (SELECT ISNULL(y.Emp_Name,'') FROM Employee_Head x 
		            LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
                WHERE x.Emp_ID=a.Request_By)
               WHEN 'C' THEN  --pending account approval
                (SELECT ISNULL(y.Emp_Name,z.User_Name) 
                FROM Master_System x 
		            LEFT JOIN Employee_Head y ON x.Approver2_By=y.Emp_ID 
		            LEFT JOIN User_Head z	  ON x.Approver2_By=z.User_ID 
                WHERE System_Code=a.System_Code) 
               WHEN 'V' THEN  --pending account provision
                (SELECT ISNULL(y.Emp_Name,z.User_Name) 
                 FROM Master_System x 
		            LEFT JOIN Employee_Head y ON x.Approver1_By=y.Emp_ID 
		            LEFT JOIN User_Head z     ON x.Approver1_By=z.User_ID 
                 WHERE System_Code=a.System_Code) 
             END FROM Request_Action WHERE Request_ID=a.Request_ID ORDER BY Action_Date DESC) AS ActionRequired_By
            FROM Request_Head a
             LEFT JOIN Employee_Head b     ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
             LEFT JOIN SYS_RequestType c   ON a.Company_Code = c.Company_Code AND a.Request_Type = c.Code AND c.Culture_Code = @culture_code 
             LEFT JOIN Master_System d     ON a.Company_Code = d.Company_Code AND d.System_Code = a.System_Code 
             LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code AND e.Culture_Code = @culture_code
             LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
             LEFT JOIN User_Head g		     ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
             LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
             LEFT JOIN User_Head i		     ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 
            WHERE a.Company_Code = @company_code 
                  AND a.Status = @status_active
                  AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_account_approval,@request_status_pending_account_provision)
                  AND ((d.Navigate_URL != @external_app_url and d.Navigate_URL not like ('%CorpPass%')) OR (d.Navigate_URL = @external_app_url AND DATEDIFF(D,a.Effective_Date,GETDATE()) > @outstanding_days) OR (d.Navigate_URL like ('%CorpPass%') AND DATEDIFF(D,a.Effective_Date,GETDATE()) > @outstanding_days))
           UNION 
           --Item
           SELECT a.Company_Code,'Item' Request_Category,  a.Request_RefNo, a.Request_SysNo, REPLACE(CONVERT(NVARCHAR, a.Creation_Date, 106), ' ', '-') as Request_Date, 
                  DATEDIFF(d, a.Creation_Date,GETDATE()) as [Days],a.Emp_ID, b.Emp_Name, 'N' AS Request_Type, 
            (SELECT description FROM SYS_RequestType WHERE Code='N' and Culture_Code='en-US') AS Request_Type_Desc,
             ISNULL((SELECT STUFF((SELECT DISTINCT ',' + y.Description 
		            FROM	Request_Item_Detail RID 
		              LEFT JOIN Item_Head As y			ON RID.Company_Code = y.Company_Code AND RID.Item_Code = y.Code
		              LEFT JOIN Master_ItemCategory As x  ON RID.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code
		              LEFT JOIN SYS_ItemProvider as z     ON RID.Company_Code = z.Company_Code AND z.Code = x.ItemProvider_Code AND z.Culture_Code = @culture_code 
		            WHERE a.Request_SysNo = RID.Request_SysNo	AND RID.Company_Code = a.Company_Code 
                FOR XML PATH ('')), 1, 1, '')),'')  AS Request_Detail , 
          a.Request_Status, e.Description as Request_Status_Desc, 'ITEM', 'RequestItemEntry.aspx', 
          'I' User_Type, a.OnBehalf_By, a.Request_By,ISNULL(ISNULL(ISNULL(f.Emp_Name, g.User_Name), h.Emp_Name),i.User_Name) AS Requester_Name,
          (SELECT TOP 1 Action_Date 
           FROM Request_Action 
           WHERE Request_ID=a.Request_SysNo 
           ORDER BY Action_Date DESC) AS LastAction_On,
          (SELECT TOP 1 ISNULL(y.Emp_Name,'') 
           FROM Request_Action x 
           LEFT JOIN Employee_Head y ON x.Action_By=y.Emp_ID 
           WHERE Request_ID=a.Request_SysNo AND Action_By != 'SYSTEM'
           ORDER BY Action_Date DESC) AS LastAction_By,
          (SELECT TOP 1 CASE Next_Status 
           WHEN 'P' THEN 
             (SELECT ISNULL(ISNULL(y.Emp_Name,z.User_Name),'')
              FROM Employee_Head x 
		        LEFT JOIN Employee_Head y ON x.HOD_ID=y.Emp_ID 
		        LEFT JOIN User_Head z     ON x.HOD_ID=z.User_ID 
	          WHERE x.Emp_ID=a.Request_By)
           WHEN 'D' THEN  --Pending Item Review
             (SELECT STUFF((SELECT DISTINCT ',' + Item_Provider 
                FROM (
			          SELECT (CASE Provider_Code 
			            WHEN 'ITHD' THEN 'Item Provider IT'
			            WHEN 'HRADM' THEN 'Item Provider Admin'
			            WHEN 'CORSEC' THEN 'Item Provider Cor.Sec'
			            END) AS Item_Provider
			          FROM Request_Item_Remark 
			          WHERE Reviewed_Status='P' AND Request_SysNo=a.Request_SysNo 
		          ) AS q FOR XML PATH('')),1,1,''))
	        WHEN 'S' THEN --Pending Corp.Sec Approval
		        'Item Provider Corp. Sec.'
	        WHEN 'T' THEN --Pending Top Management
		        (SELECT STUFF((SELECT DISTINCT ',' + ISNULL(y.Emp_Name,z.User_Name)
                 FROM Request_Item_Detail u 
                  LEFT JOIN Item_Head v				 ON u.Item_Code=v.Code 
                  			  OUTER APPLY 
            (select top 1 * from ItemApprovalMgt_Detail 
             where ItemApprovalMgt_Code = v.ItemApprovalMgt_Code
             And Company_Code = v.Company_Code
             And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') or  
             isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo  order by type desc),'') = '') 
             order by Creation_Date desc 
             ) As w
                  LEFT JOIN Employee_Head y			 ON w.User_ID=y.Emp_ID
                  LEFT JOIN User_Head z				 ON w.User_ID=z.Emp_ID 
		        WHERE z.Status=@status_active AND u.Request_SysNo=a.Request_SysNo 
		        FOR XML PATH('')),1,1,''))
            END 
          FROM Request_Action WHERE Request_ID=a.Request_SysNo ORDER BY Action_Date DESC) AS ActionRequired_By    
          FROM Request_Item_Head a 
           LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID 
           LEFT JOIN SYS_RequestStatus e ON a.Company_Code = e.Company_Code AND a.Request_Status = e.Code and e.Culture_Code = @culture_code  
           LEFT JOIN Employee_Head f     ON a.Company_Code = f.Company_Code AND a.OnBehalf_By = f.Emp_ID 
           LEFT JOIN User_Head g		     ON a.Company_Code = g.Company_Code AND a.OnBehalf_By = g.User_ID 
           LEFT JOIN Employee_Head h	   ON a.Company_Code = h.Company_Code AND a.Request_By = h.Emp_ID 
           LEFT JOIN User_Head i		     ON a.Company_Code = i.Company_Code AND a.Request_By = i.User_ID 

          WHERE a.Company_Code = @company_code 
                AND a.Status = @status_active 
                AND a.Request_Status IN (@request_status_pending_HOD,@request_status_pending_itemreviewer,@request_status_pending_corpsec_approval,@request_status_pending_topmgt_approval)
        ) as Result
       WHERE DATEDIFF(D,LastAction_On,GETDATE()) > @outstanding_days 
       ORDER BY Request_Category,Request_Date
    ; 
    --Handover Sheet
        SELECT Request_Date AS [Request Date],[Days],Emp_ID AS [Employee ID],Emp_Name AS [Employee Name],Requester_Name AS [Requester Name],[Handover_Status_Desc] AS [Current Status],
               ActionRequired_By AS [Action Required],Item_Detail AS [Item Description],Request_RefNo AS [Request Ref No]
        FROM (
	        SELECT h.Company_Code, 'Handover' Request_Category, f.Handover_SysNo, h.Request_RefNo, h.Request_SysNo, 
		             f.Handover_RefNo, REPLACE(CONVERT(NVARCHAR, f.Creation_Date, 106), ' ', '-') as Request_Date,DATEDIFF(d, f.Creation_Date,GETDATE()) as [Days], h.Emp_ID, i.Emp_Name, 'N' AS Request_Type, 
	               g.HandoverItemDetail_Status, j.Description as Handover_Status_Desc, 
	               h.OnBehalf_By, h.Request_By,ISNULL(ISNULL(ISNULL(k.Emp_Name, l.User_Name), m.Emp_Name),n.User_Name) AS Requester_Name,
	              (SELECT TOP 1 LastUpdated_Date FROM Handover_Item_Detail_History WHERE Handover_SysNo=f.Handover_SysNo AND Sequence=g.Sequence) AS LastAction_On,
	              (SELECT TOP 1 ISNULL(ISNULL(y.Emp_Name,z.User_Name) ,'')
	               FROM Handover_Item_Detail_History x 
		               LEFT JOIN Employee_Head y ON x.LastUpdated_By=y.Emp_ID 
		               LEFT JOIN User_Head z ON x.LastUpdated_By=z.User_ID 
	               WHERE Handover_SysNo=f.Handover_SysNo AND Sequence=g.Sequence AND HandoverItemDetail_Status=g.HandoverItemDetail_Status) AS LastAction_By,
	              (SELECT TOP 1 CASE ItemProvider_Code  
			            WHEN 'ITHD' THEN 'Item Provider IT'   
			            WHEN 'HRADM' THEN 'Item Provider Admin'
			            WHEN 'CORSEC' THEN 'Item Provider Corp.Sec.'	
		            END FROM Handover_Item_Head WHERE Handover_SysNo=g.Handover_SysNo) AS ActionRequired_By,
	              (SELECT TOP 1 case when item_code = 'MISC' and cast(Item_Remark as varchar) != '' then  Item_Description + ' (' + Item_Remark + ')' when item_code = 'MISC' and cast(Item_Info as varchar) != '' then  Item_Description + ' (' + Item_Info + ')' else Item_Description end as Item_Description FROM Handover_Item_Detail_History WHERE Handover_SysNo=f.Handover_SysNo AND Sequence=g.Sequence ORDER BY Creation_Date DESC) AS Item_Detail 
	        FROM 
	         Handover_Item_Head f 
		         LEFT JOIN Handover_Item_Detail g ON f.Handover_SysNo=g.Handover_SysNo 
		         LEFt JOIN Request_Item_Head h    ON h.Request_SysNo = f.Request_SysNo 
		         LEFT JOIN Employee_Head i	      ON h.Company_Code = i.Company_Code AND h.Emp_ID = i.Emp_ID 
		         LEFT JOIN SYS_HandoverItemDetailStatus j ON g.Company_Code = j.Company_Code AND g.HandoverItemDetail_Status = j.Code and j.Culture_Code = @culture_code  
		         LEFT JOIN Employee_Head k        ON h.Company_Code = k.Company_Code AND h.OnBehalf_By = k.Emp_ID 
		         LEFT JOIN User_Head l		        ON h.Company_Code = l.Company_Code AND h.OnBehalf_By = l.User_ID 
		         LEFT JOIN Employee_Head m	      ON h.Company_Code = m.Company_Code AND h.Request_By = m.Emp_ID 
		         LEFT JOIN User_Head n		        ON h.Company_Code = n.Company_Code AND h.Request_By = n.User_ID 
	        WHERE h.Company_Code = @company_code 
                AND h.Status = @status_active 
	              AND f.Status IN (@status_active)
                AND g.HandoverItemDetail_Status IN (@handoverdetail_status_purchasing,@handoverdetail_status_pending_collection,@handoverdetail_status_processing)
        ) AS results 
          WHERE DATEDIFF(D,LastAction_On,GETDATE()) > @outstanding_days 
          ORDER BY Request_Date
               </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_HOD", GeneralManager.GetRequestStatusPendingHODApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_account_approval", GeneralManager.GetRequestStatusPendingAccountApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_account_provision", GeneralManager.GetRequestStatusPendingApplicationOwnerApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_itemreviewer", GeneralManager.GetRequestStatusPendingItemProviderReview)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_corpsec_approval", GeneralManager.GetRequestStatusPendingCorpSecApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pending_topmgt_approval", GeneralManager.GetRequestStatusPendingTopManagementApproval)
            sqlCmd.Parameters.AddWithValue("@outstanding_days", rIntDays)
            sqlCmd.Parameters.AddWithValue("@handoverdetail_status_purchasing", GeneralManager.GetHandoverItemDetailStatusPurchasing)
            sqlCmd.Parameters.AddWithValue("@handoverdetail_status_pending_collection", GeneralManager.GetHandoverItemDetailStatusPendingCollection)
            sqlCmd.Parameters.AddWithValue("@handoverdetail_status_processing", GeneralManager.GetHandoverItemDetailStatusProcessing)
            sqlCmd.Parameters.AddWithValue("@external_app_url", "ExternalUserBrowse.aspx")

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOutstandingRequestReport"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis
    End Function

    Public Shared Function AgeingRpt_HandoverItem(ByVal rStrConnString As String, ByVal strItemProvideCode As String, ByVal strDateFormat As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim lsSystemUser As New List(Of SystemUser)

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <String>

            DECLARE @dbname SYSNAME;
            DECLARE @fixedname NVARCHAR(MAX);

              CREATE TABLE #Temp
              (
                  UAM_Instance NVARCHAR(MAX),
                  Request_SysNo NVARCHAR(MAX),
                  Request_RefNo NVARCHAR(MAX),
                  Emp_ID NVARCHAR(MAX),
                  Emp_Name NVARCHAR(MAX),
                  Item_Code NVARCHAR(MAX),
                  Item_Description NVARCHAR(MAX),
                  Item_Form NVARCHAR(MAX),
                  Submitted_By NVARCHAR(MAX),
                  Submitted_Date datetime,
                  Submitted_Type NVARCHAR(MAX),
                  Reviewed_By NVARCHAR(MAX),
                  Reviewed_Date datetime,
                  Reviewed_Status NVARCHAR(MAX),
                  HODApproval_By NVARCHAR(MAX),
                  HODApproval_Date datetime,
                  HODApproval_Status NVARCHAR(MAX),
                  TopMgmtApproval_By NVARCHAR(MAX),
                  TopMgmtApproval_Date datetime,
                  TopMgmtApproval_Status NVARCHAR(MAX),
                  Handover_RefNo NVARCHAR(MAX),
                  Handover_SysNo NVARCHAR(MAX),
                  Item_Status NVARCHAR(MAX),
                  Handovered_By NVARCHAR(MAX),
                  Handover_Date datetime,
                  RequestCompleted_By NVARCHAR(MAX),
                  RequestCompleted_Date datetime
              );


               DECLARE dbCursor CURSOR FOR

               SELECT name 
                   FROM master.sys.databases
                   WHERE DATABASEPROPERTYEX(name, 'Status') = 'ONLINE'
                 AND name LIKE 'UAM_%'
                 AND name NOT IN ('UAM_source', 'uam_europe','UAM_IT','UAM_Vietnam');

                          OPEN dbCursor;
                          FETCH NEXT FROM dbCursor INTO @dbname;

                          WHILE @@FETCH_STATUS = 0   
                          BEGIN   

                                 SELECT @fixedname = REPLACE(QUOTENAME(@dbname),'''','''''');  
  
                                 DECLARE @sql NVARCHAR(MAX);
                                  SET @sql = 'USE ' + @fixedname + ';

													        WITH RankedActions AS (
													        SELECT 
														        ra.Request_ID,
														        ra.Description,
														        ra.Action_By,
														        ra.Action_Date,
														        ra.Type,
														        u_action.User_Name,
														        t2.Description AS Action_Type_Description,
														        ROW_NUMBER() OVER (
															        PARTITION BY 
																        ra.Request_ID,
																        ra.[Type]
															        ORDER BY ra.Action_Date DESC
														        ) AS rn
													        FROM 
														        (select Request_ID,Action_Date,Action_By,Description,
															        CASE 
																				        WHEN Description IN (''RQSM'', ''AUCR'') THEN ''REQ''
																				        WHEN Description IN (''IPHRAP'', ''IPHRRJ'', ''IPITAP'', ''IPITRJ'') THEN ''ITRV''
																				        WHEN Description IN (''HODAP'', ''HODRJ'') THEN ''HOD''
																				        WHEN Description IN (''HODTMAP'', ''TMAP'', ''TMRJ'') THEN ''TOP''
																				        WHEN Description IN (''HACC'', ''HACP'', ''RQCP'') THEN ''HDV''
																				        ELSE ''''
																			        END as [Type]
															        from Request_Action)ra
													        LEFT JOIN User_Head u_action ON u_action.User_ID = ra.Action_By
													        LEFT JOIN SYS_RequestAction t2 ON ra.Description = t2.Code AND t2.Culture_Code = ''en-US''
												        )
                                                          INSERT INTO #Temp										  
                                                          SELECT DISTINCT 
                                                              ''' + @fixedname + ''' AS UAM_Instance, 
																			        rih.Request_SysNo, 
																			        rih.Request_RefNo, 
																			        rih.Emp_ID, 
																			        emp.Emp_Name,
																			        rid.Item_Code,
																			        ih.Description AS [Item_Description],
																			        sif.Description AS [Item_Form],
																			       -- Submitted_By
															MAX(ISNULL(CASE WHEN ra.Type = ''REQ'' AND ra.rn = 1 
																			 THEN u_action.User_Name + '' ('' + ra.Action_By + '')'' ELSE NULL END, '''')) AS Submitted_By,
															-- Submitted_Date
															MAX(ISNULL(CASE WHEN ra.Type = ''REQ'' AND ra.rn = 1
																			 THEN ra.Action_Date ELSE NULL END, NULL)) AS Submitted_Date,
															-- Submitted_Type
															MAX(ISNULL(CASE WHEN ra.Type = ''REQ'' AND ra.rn = 1
																			 THEN ra.Action_Type_Description ELSE NULL END, '''')) AS Submitted_Type,
															-- Reviewed_By
															MAX(ISNULL(CASE WHEN ra.Type = ''ITRV'' AND ra.rn = 1 
																			 THEN u_action.User_Name + '' ('' + ra.Action_By + '')'' ELSE NULL END, '''')) AS Reviewed_By,
															-- Reviewed_Date
															MAX(ISNULL(CASE WHEN ra.Type = ''ITRV'' AND ra.rn = 1
																			 THEN ra.Action_Date ELSE NULL END, NULL)) AS Reviewed_Date,
															-- Reviewed_Status
															MAX(ISNULL(CASE WHEN ra.Type = ''ITRV'' AND ra.rn = 1
																			 THEN ra.Action_Type_Description ELSE NULL END, '''')) AS Reviewed_Status,
															-- HODApproval_By
															MAX(ISNULL(CASE WHEN ra.Type = ''HOD'' AND ra.rn = 1 
																			 THEN u_action.User_Name + '' ('' + ra.Action_By + '')'' ELSE NULL END, '''')) AS HODApproval_By,
															-- HODApproval_Date
															MAX(ISNULL(CASE WHEN ra.Type = ''HOD'' AND ra.rn = 1
																			 THEN ra.Action_Date ELSE NULL END, NULL)) AS HODApproval_Date,
															-- HODApproval_Status
															MAX(ISNULL(CASE WHEN ra.Type = ''HOD'' AND ra.rn = 1
																			 THEN ra.Action_Type_Description ELSE NULL END, '''')) AS HODApproval_Status,
															-- TopMgmtApproval_By
															MAX(ISNULL(CASE WHEN ra.Type = ''TOP'' AND ra.rn = 1
																			 THEN u_action.User_Name + '' ('' + ra.Action_By + '')'' ELSE NULL END, '''')) AS TopMgmtApproval_By,
															-- TopMgmtApproval_Date
															MAX(ISNULL(CASE WHEN ra.Type = ''TOP'' AND ra.rn = 1
																			 THEN ra.Action_Date ELSE NULL END, NULL)) AS TopMgmtApproval_Date,
															-- TopMgmtApproval_Status
															MAX(ISNULL(CASE WHEN ra.Type = ''TOP'' AND ra.rn = 1
																			 THEN ra.Action_Type_Description ELSE NULL END, '''')) AS TopMgmtApproval_Status,
															hd.Handover_RefNo,
															hd.Handover_SysNo, 
																			        s1.Description AS [Item_Status], 
																			        u_handover.User_Name + '' ('' + hdh.LastUpdated_By + '')'' AS [Handovered_By],
																			          hdh.Status_Date AS Handover_Date,
																			        COALESCE(
																				        CASE 
																					        WHEN sif.Description = ''Non-Physical'' THEN 
																						        MAX(ISNULL(
																							        CASE 
																								        WHEN ra.Type = ''HDV'' AND ra.rn = 1
																									        THEN u_action.User_Name + '' ('' + ra.Action_By + '')'' 
																								        ELSE ''''
																							        END, 
																							        ''''
																						        ))
																					        ELSE 
																						        (u_handover.User_Name + '' ('' + hdh.LastUpdated_By + '')'')
																				        END, 
																				        ''''
																			        ) AS RequestCompleted_By,
																			        COALESCE(
																						CASE 
																							WHEN sif.Description = ''Non-Physical'' THEN 
																								MAX(ISNULL(
																									CASE 
																										WHEN ra.Type = ''HDV'' AND ra.rn = 1
																											THEN ra.Action_Date
																										ELSE NULL
																									END, 
																									NULL
																								))
																							ELSE 
																								hdh.Status_Date
																						END, 
																						NULL
																					) AS RequestCompleted_Date
																		        FROM 
																			        Request_Item_Head rih
																		        LEFT JOIN Request_Item_Detail rid ON rid.Request_SysNo = rih.Request_SysNo 
																		        LEFT JOIN Employee_Head emp ON emp.Emp_ID = rih.Emp_ID
																		        LEFT JOIN RankedActions ra ON ra.Request_ID = rih.Request_SysNo
																		        LEFT JOIN SYS_RequestAction t2 ON ra.Description = t2.Code AND t2.Culture_Code = ''en-US''
																		        LEFT JOIN User_Head u_action ON u_action.User_ID = ra.Action_By
																		        LEFT JOIN Item_Head ih ON ih.company_code = rid.company_code AND rid.item_code = ih.code 
																		        LEFT JOIN master_itemcategory ic ON ic.company_code = ih.company_code AND ih.itemcategory_code = ic.code 
																		        OUTER APPLY (
																			        SELECT 
																				        hih.Handover_RefNo,
																				        hid.HandoverItemDetail_Status,
																				        hid.Handover_SysNo,
																				        hid.Sequence
																			        FROM 
																				        Handover_Item_Head hih
																			        JOIN 
																				        Handover_Item_Detail hid ON hih.Handover_SysNo = hid.Handover_SysNo
																			        WHERE 
																				        rid.Request_SysNo = hih.Request_SysNo 
																				        AND rid.Item_Code = hid.Item_Code
																		        ) hd
																		        OUTER APPLY (
																			        SELECT 
																				        hdh.LastUpdated_By,
																				        hdh.Status_Date
																			        FROM (
																				        SELECT 
																					        hdh.Handover_SysNo,
																					        hdh.Item_Code,
																					        hdh.LastUpdated_By,
																					        hdh.Status_Date,
																					        ROW_NUMBER() OVER (
																						        PARTITION BY hdh.Handover_SysNo, hdh.Item_Code, hdh.Sequence 
																						        ORDER BY hdh.Status_Date DESC
																					        ) AS rn
																				        FROM 
																					        Handover_Item_Detail_History hdh
																				        WHERE 
																					        hdh.Handover_SysNo = hd.Handover_SysNo
																					        AND hdh.Item_Code = rid.Item_Code
																					        AND hdh.Sequence = hd.Sequence
																					        AND hdh.HandoverItemDetail_Status = ''I''
																			        ) AS hdh
																			        WHERE 
																				        hdh.rn = 1
																		        ) hdh
																		        LEFT JOIN User_Head u_handover ON u_handover.User_ID = hdh.LastUpdated_By 
																		        LEFT JOIN SYS_HandoverItemDetailStatus s1 ON s1.Code = hd.HandoverItemDetail_Status AND s1.Culture_Code= ''en-US'' 
																		        LEFT JOIN SYS_ItemForm sif ON sif.Code = ic.ItemForm_Code AND sif.Culture_Code = ''en-US'' 
																		        WHERE 
																			        ic.ItemProvider_Code = @ItemProvideCode
																			        AND rih.Status = ''A''
																			        AND rih.Request_Status IN (''F'', ''H'')
																			        AND rih.Creation_Date >= DATEFROMPARTS(YEAR(GETDATE()) - 1, 1, 1)
																		        GROUP BY 
																			        rih.Request_SysNo, 
																			        rih.Request_RefNo, 
																			        rih.Emp_ID, 
																			        emp.Emp_Name,
																			        rid.Item_Code, 
																			        ih.Description, 
																			        sif.Description, 
																			        hd.Handover_RefNo,
																			        hd.Handover_SysNo, 
																			        s1.Description, 
																			        u_handover.User_Name, 
																			        hdh.LastUpdated_By, 
																			        hdh.Status_Date
																		        ORDER BY 
																			        rih.Request_SysNo DESC, hd.Handover_SysNo;';

                                  EXEC sp_executesql @sql, N'@ItemProvideCode nvarchar(max)', @ItemProvideCode = @ItemProvideCode;
        

                                 FETCH NEXT FROM dbCursor INTO @dbname;
                          END;   

                          CLOSE dbCursor;
                          DEALLOCATE dbCursor;


                            SELECT 
					            Request_SysNo, 
					            (CASE WHEN UAM_Instance = '[UAM_Set1]' THEN '[UAM_SG]' ELSE UAM_Instance END) + ' ' + Request_RefNo AS Request_RefNo,
					            ISNULL(Emp_ID, '') AS Emp_ID,
					            ISNULL(Emp_Name, '') AS Emp_Name,
					            ISNULL(Item_Code, '') AS Item_Code,
					            ISNULL(Item_Description, '') AS Item_Description,
					            ISNULL(Item_Form, '') AS Item_Form,
					            ISNULL(Submitted_By, '') AS Submitted_By,
					            ISNULL(FORMAT(Submitted_Date, @dateFormat), '') AS Submitted_Date,
					            ISNULL(Submitted_Type, '') AS Submitted_Type,
					            ISNULL(Reviewed_By, '') AS Reviewed_By,
					            ISNULL(FORMAT(Reviewed_Date, @dateFormat), '') AS Reviewed_Date,
					            ISNULL(Reviewed_Status, '') AS Reviewed_Status,
					            ISNULL(HODApproval_By, '') AS HODApproval_By,
					            ISNULL(FORMAT(HODApproval_Date, @dateFormat), '') AS HODApproval_Date,
					            ISNULL(HODApproval_Status, '') AS HODApproval_Status,
					            ISNULL(TopMgmtApproval_By, '') AS TopMgmtApproval_By,
					            ISNULL(FORMAT(TopMgmtApproval_Date, @dateFormat), '') AS TopMgmtApproval_Date,
					            ISNULL(TopMgmtApproval_Status, '') AS TopMgmtApproval_Status,
					            ISNULL(Handover_RefNo, '') AS Handover_RefNo,
					            ISNULL(Handover_SysNo, '') AS Handover_SysNo,
					            ISNULL(Item_Status, '') AS Item_Status,
					            ISNULL(Handovered_By, '') AS Handovered_By,
					            ISNULL(FORMAT(Handover_Date, @dateFormat), '') AS Handover_Date,
					            ISNULL(RequestCompleted_By, '') AS RequestCompleted_By,
					            ISNULL(FORMAT(RequestCompleted_Date, @dateFormat), '') AS RequestCompleted_Date
				            FROM #Temp 
				            ORDER BY Request_RefNo DESC;


                            DROP TABLE #Temp;

                     </String>.Value()

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@ItemProvideCode", strItemProvideCode)
            sqlCmd.Parameters.AddWithValue("@dateFormat", strDateFormat)

            Using sqlAdapter As New SqlDataAdapter(sqlCmd)
                sqlAdapter.Fill(dtsThis)
            End Using



        Catch ex As SqlException
            rObjMessage.MsgCode = "AgeingRpt_HandoverItem"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function AgeingRpt_ReturnItem(ByVal rStrConnString As String, ByVal strItemProvideCode As String, ByVal strDateFormat As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim lsSystemUser As New List(Of SystemUser)

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <String>

                             DECLARE @dbname SYSNAME;
  DECLARE @fixedname NVARCHAR(MAX);
  DECLARE @sql NVARCHAR(MAX);

CREATE TABLE #Temp (
    UAM_Instance NVARCHAR(MAX),
    Request_SysNo NVARCHAR(50),
    Request_RefNo NVARCHAR(50),
    Emp_ID NVARCHAR(50),
    Emp_Name NVARCHAR(100),
    Item_Code NVARCHAR(50),
    Item_Description NVARCHAR(255),
    Item_Form NVARCHAR(255),
    Submitted_By NVARCHAR(255),
    Submitted_Date datetime,
    Submitted_Type NVARCHAR(50),
    Reviewed_By NVARCHAR(255),
    Reviewed_Date datetime,
    Reviewed_Status NVARCHAR(255),
    HODApproval_By NVARCHAR(255),
    HODApproval_Date datetime,
    HODApproval_Status NVARCHAR(50),
    TopMgmtApproval_By NVARCHAR(255),
    TopMgmtApproval_Date datetime,
    TopMgmtApproval_Status NVARCHAR(50),
    Handover_RefNo NVARCHAR(50),
    Handover_SysNo NVARCHAR(50),
    Item_Status NVARCHAR(50),
    Issued_By NVARCHAR(255),
    Issued_Date datetime,
    Returned_By NVARCHAR(255),
    Returned_Date datetime
);


   DECLARE dbCursor CURSOR FOR
       SELECT name 
       FROM master.sys.databases
       WHERE DATABASEPROPERTYEX(name, 'Status') = 'ONLINE'
         AND name LIKE 'UAM_%'
         AND name NOT IN ('UAM_source', 'uam_europe','UAM_IT','UAM_Vietnam');

		  OPEN dbCursor;
                  FETCH NEXT FROM dbCursor INTO @dbname;

                  WHILE @@FETCH_STATUS = 0   
                  BEGIN   
					  SELECT @fixedname = REPLACE(QUOTENAME(@dbname),'''','''''');  


					   IF @fixedname IS NULL
					 
						BEGIN
							FETCH NEXT FROM dbCursor INTO @dbname;
							CONTINUE;
						END

				

					  SET @sql = '
USE ' + '{fixedname}' + ';' + '
WITH RankedActions AS (
    SELECT 
        ra.Request_ID,
        ra.Description,
        ra.Action_By,
        ra.Action_Date,
		ra.Type,
        u_action.User_Name,
        t2.Description AS Action_Type_Description,
        ROW_NUMBER() OVER (
            PARTITION BY 
                ra.Request_ID,
                ra.[Type]
            ORDER BY ra.Action_Date DESC
        ) AS rn
    FROM 
        (select Request_ID,Action_Date,Action_By,Description,
			CASE 
								WHEN Description IN (''RQSM'', ''AUCR'') THEN ''REQ''
								WHEN Description IN (''IPHRAP'', ''IPHRRJ'', ''IPITAP'', ''IPITRJ'') THEN ''ITRV''
								WHEN Description IN (''HODAP'', ''HODRJ'') THEN ''HOD''
								WHEN Description IN (''HODTMAP'', ''TMAP'', ''TMRJ'') THEN ''TOP''
								WHEN Description IN (''HACC'', ''HACP'', ''RQCP'') THEN ''HDV''
								ELSE ''''
							END as [Type]
			from Request_Action)ra
    LEFT JOIN User_Head u_action ON u_action.User_ID = ra.Action_By
    LEFT JOIN SYS_RequestAction t2 ON ra.Description = t2.Code AND t2.Culture_Code = ''en-US''
)
  INSERT INTO #Temp										  
                                                  SELECT DISTINCT 
                                                      ''{fixedname}'' AS UAM_Instance, 
    rih.Request_SysNo, 
    rih.Request_RefNo, 
    rih.Emp_ID, 
    emp.Emp_Name, 
    hdh.Item_Code, 
    ih.Description AS [Item_Description], 
    sif.Description AS [Item_Form], 
    MAX(CASE WHEN ra.Type = ''REQ'' AND ra.rn = 1  THEN CONCAT(u_action.User_Name, '' ('', ra.Action_By, '')'') ELSE NULL END) AS Submitted_By, 
    MAX(CASE WHEN ra.Type = ''REQ'' AND ra.rn = 1  THEN ra.Action_Date ELSE NULL END) AS Submitted_Date, 
    MAX(CASE WHEN ra.Type = ''REQ'' AND ra.rn = 1  THEN t2.Description ELSE NULL END) AS Submitted_Type, 
    MAX(CASE WHEN ra.Type = ''ITRV'' AND ra.rn = 1  THEN CONCAT(u_action.User_Name, '' ('', ra.Action_By, '')'') ELSE NULL END) AS Reviewed_By, 
    MAX(CASE WHEN ra.Type = ''ITRV'' AND ra.rn = 1 THEN ra.Action_Date ELSE NULL END) AS Reviewed_Date, 
    MAX(CASE WHEN ra.Type = ''ITRV'' AND ra.rn = 1 THEN t2.Description ELSE NULL END) AS Reviewed_Status, 
    MAX(CASE WHEN ra.Type = ''HOD'' AND ra.rn = 1 THEN CONCAT(u_action.User_Name, '' ('', ra.Action_By, '')'') ELSE NULL END) AS HODApproval_By, 
    MAX(CASE WHEN ra.Type = ''HOD'' AND ra.rn = 1 THEN ra.Action_Date ELSE NULL END) AS HODApproval_Date, 
    MAX(CASE WHEN ra.Type = ''HOD'' AND ra.rn = 1 THEN t2.Description ELSE NULL END) AS HODApproval_Status, 
    MAX(CASE WHEN ra.Type = ''TOP'' AND ra.rn = 1 THEN CONCAT(u_action.User_Name, '' ('', ra.Action_By, '')'') ELSE NULL END) AS TopMgmtApproval_By, 
    MAX(CASE WHEN ra.Type = ''TOP'' AND ra.rn = 1  THEN ra.Action_Date ELSE NULL END) AS TopMgmtApproval_Date, 
    MAX(CASE WHEN ra.Type = ''TOP'' AND ra.rn = 1  THEN t2.Description ELSE NULL END) AS TopMgmtApproval_Status, 
    hih.Handover_RefNo, 
    hdh.Handover_SysNo, 
    hdh.HandoverItemDetail_Status AS [Item_Status], 
    CONCAT(u_Issued.User_Name, '' ('', hdi.LastUpdated_By, '')'') AS [Issued_By], 
    hdi.Status_Date AS Issued_Date, 
    CONCAT(u_handover.User_Name, '' ('', hdh.LastUpdated_By, '')'') AS [Returned_By], 
    hdh.Status_Date AS Returned_Date
FROM 
    (SELECT hdh.Handover_SysNo, hdh.Item_Code, hdh.Sequence, ''Returned'' AS HandoverItemDetail_Status, 
            hdh.LastUpdated_By, hdh.Status_Date 
     FROM (SELECT hdh.Handover_SysNo, hdh.Item_Code, hdh.Sequence, hdh.LastUpdated_By, hdh.Status_Date, 
                  ROW_NUMBER() OVER (PARTITION BY hdh.Handover_SysNo, hdh.Item_Code, hdh.Sequence ORDER BY hdh.Status_Date DESC) AS rn 
           FROM Handover_Item_Detail_History hdh 
           WHERE hdh.HandoverItemDetail_Status = ''R'') hdh 
     WHERE hdh.rn = 1) hdh 
OUTER APPLY 
    (SELECT hdi.Handover_SysNo, hdi.Item_Code, hdi.Sequence, ''Issued'' AS HandoverItemDetail_Status, 
            hdi.LastUpdated_By, hdi.Status_Date 
     FROM (SELECT hdi.Handover_SysNo, hdi.Item_Code, hdi.Sequence, hdi.LastUpdated_By, hdi.Status_Date, 
                  ROW_NUMBER() OVER (PARTITION BY hdi.Handover_SysNo, hdi.Item_Code, hdi.Sequence ORDER BY hdi.Status_Date DESC) AS rn 
           FROM Handover_Item_Detail_History hdi 
           WHERE hdi.HandoverItemDetail_Status = ''I'' 
             AND hdi.Handover_SysNo = hdh.Handover_SysNo 
             AND hdi.Item_Code = hdh.Item_Code 
             AND hdi.Sequence = hdh.Sequence) hdi 
     WHERE hdi.rn = 1) hdi 
LEFT JOIN Handover_Item_Head hih ON hih.Handover_SysNo = hdh.Handover_SysNo 
LEFT JOIN Request_Item_Head rih ON rih.Request_SysNo = hih.Request_SysNo 
LEFT JOIN Employee_Head emp ON emp.Emp_ID = rih.Emp_ID 
LEFT JOIN RankedActions ra ON ra.Request_ID = rih.Request_SysNo
LEFT JOIN SYS_RequestAction t2 ON ra.Description = t2.Code AND t2.Culture_Code = ''en-US'' 
LEFT JOIN User_Head u_action ON u_action.User_ID = ra.Action_By 
LEFT JOIN Item_Head ih ON ih.Company_Code = hih.Company_Code AND hdh.Item_Code = ih.Code 
LEFT JOIN Master_ItemCategory ic ON ic.Company_Code = ih.Company_Code AND ih.ItemCategory_Code = ic.Code 
LEFT JOIN User_Head u_handover ON u_handover.User_ID = hdh.LastUpdated_By 
LEFT JOIN User_Head u_Issued ON u_Issued.User_ID = hdi.LastUpdated_By 
LEFT JOIN SYS_ItemForm sif ON sif.Code = ic.ItemForm_Code AND sif.Culture_Code = ''en-US'' 
WHERE hdh.Status_Date > DATEFROMPARTS(YEAR(GETDATE()) - 1, 1, 1) 
  AND ic.ItemProvider_Code = @ItemProvideCode
GROUP BY 
    rih.Request_SysNo, rih.Request_RefNo, rih.Emp_ID, emp.Emp_Name, 
    hdh.Item_Code, ih.Description, sif.Description, hih.Handover_RefNo, 
    hdh.Handover_SysNo, hdh.HandoverItemDetail_Status, u_handover.User_Name, 
    hdh.LastUpdated_By, hdh.Status_Date, u_Issued.User_Name, hdi.LastUpdated_By, 
    hdi.Status_Date;';
					  
					
					  SET @sql = REPLACE(@sql, '{fixedname}', @fixedname);

					  EXEC sp_executesql @sql, N'@ItemProvideCode nvarchar(max)', @ItemProvideCode = @ItemProvideCode;
  

				  FETCH NEXT FROM dbCursor INTO @dbname;
                  END;   

                  CLOSE dbCursor;
                  DEALLOCATE dbCursor;


	                  SELECT 
						Request_SysNo,
						(CASE WHEN UAM_Instance = '[UAM_Set1]' THEN '[UAM_SG]' ELSE UAM_Instance END) + ' ' + Request_RefNo AS Request_RefNo,
						ISNULL(Emp_ID, '') AS Emp_ID,
						ISNULL(Emp_Name, '') AS Emp_Name,
						ISNULL(Item_Code, '') AS Item_Code,
						ISNULL(Item_Description, '') AS Item_Description,
						ISNULL(Item_Form, '') AS Item_Form,
						ISNULL(Submitted_By, '') AS Submitted_By,
						ISNULL(FORMAT(Submitted_Date, @dateFormat), '') AS Submitted_Date,
						ISNULL(Submitted_Type, '') AS Submitted_Type,
						ISNULL(Reviewed_By, '') AS Reviewed_By,
						ISNULL(FORMAT(Reviewed_Date, @dateFormat), '') AS Reviewed_Date,
						ISNULL(Reviewed_Status, '') AS Reviewed_Status,
						ISNULL(HODApproval_By, '') AS HODApproval_By,
						ISNULL(FORMAT(HODApproval_Date, @dateFormat), '') AS HODApproval_Date,
						ISNULL(HODApproval_Status, '') AS HODApproval_Status,
						ISNULL(TopMgmtApproval_By, '') AS TopMgmtApproval_By,
						ISNULL(FORMAT(TopMgmtApproval_Date, @dateFormat), '') AS TopMgmtApproval_Date,
						ISNULL(TopMgmtApproval_Status, '') AS TopMgmtApproval_Status,
						ISNULL(Handover_RefNo, '') AS Handover_RefNo,
						ISNULL(Handover_SysNo, '') AS Handover_SysNo,
						ISNULL(Item_Status, '') AS Item_Status,
						ISNULL(Issued_By, '') AS Issued_By,
						ISNULL(FORMAT(Issued_Date, @dateFormat), '') AS Issued_Date,
						ISNULL(Returned_By, '') AS Returned_By,
						ISNULL(FORMAT(Returned_Date, @dateFormat), '') AS Returned_Date
					FROM #Temp;

	                DROP TABLE #Temp;
                     </String>.Value()

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@ItemProvideCode", strItemProvideCode)
            sqlCmd.Parameters.AddWithValue("@dateFormat", strDateFormat)

            Using sqlAdapter As New SqlDataAdapter(sqlCmd)
                sqlAdapter.Fill(dtsThis)
            End Using



        Catch ex As SqlException
            rObjMessage.MsgCode = "AgeingRpt_ReturnItem"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function
#End Region
End Class
