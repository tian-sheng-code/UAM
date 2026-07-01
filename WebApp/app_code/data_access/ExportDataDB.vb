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
      strSQL = strSQL & "		WHERE (	Report.User_ID IN (SELECT Emp_ID  FROM Employee_Head WHERE Reporting_To = @current_user OR HOD_ID  = @current_user ) "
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

  Public Shared Function GetUserSystemAccessReportData(ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As DataSet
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

        select 
          coalesce(c.System_Description, a.System_Code) as [Application Name], 
          e.Short_Name as [Employee Company], 
	        coalesce(f.Dept_Description, b.Dept_Code, '') as [Employee Department],
	        b.Emp_ID as [Employee ID], 
	        b.Emp_Name as [Employee Name], 
	        b.Designation, 
	        a.User_ID as [User ID],
	        SUBSTRING((
		        STUFF((select ', ' + mur.Description AS [text()]
		        from ExternalApp_UserRole ur
			        JOIN ExternalApp_Master_UserRole mur on ur.Company_Code = mur.Company_Code and mur.Code = ur.UserRole_Code  and mur.System_Code = ur.System_Code
		        WHERE ur.Company_code = a.Company_Code and a.System_Code = ur.System_Code And a.User_ID = ur.User_ID
		        For XML PATH (''), TYPE).value('.', 'VARCHAR(MAX)'),1,0,'') 
	        ) , 3,10000) as [Role],
          d.Emp_Name as [Reporting To]
	        from ExternalApp_User a
	        join Employee_Head b on a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID
	        left join Master_System c on a.Company_Code = c.Company_Code and a.System_Code = c.System_Code 
	        left join Employee_Head d on a.Company_Code = d.Company_Code and b.Reporting_To = d.Emp_ID
	        left join OrgStruct_Head e on a.Company_Code = e.Company_Code and b.OrgStruct_Code = e.OrgStruct_Code
	        left join OrgStruct_Dept f on a.Company_Code = f.Company_Code and b.Dept_Code = f.Dept_Code and f.OrgStruct_Code = e.OrgStruct_Code
        where a.Company_Code = @company_code and a.Status = 'A'
          and (a.System_Code = @system_code or @system_code is null)
          and (b.Dept_Code = @department_code or @department_code is null)
          and (b.OrgStruct_Code = @orgstruct_code or @orgstruct_code is null)
          and (a.Emp_ID = @emp_id or @emp_id is null)
          and (
            a.Emp_ID in (select Emp_ID FROM Employee_Head WHERE Company_Code = @company_code and Reporting_To = @current_user OR HOD_ID = @current_user)
            OR a.System_Code IN (select System_Code FROM Master_System WHERE Approver1_By =  @current_user)
            OR @current_user IN (select User_ID FROM User_Group WHERE Group_Code IN ('TOPMGMT','ALLMODULES','LIMITEDADMIN','HRGROUP') and cast(getdate() as date) between cast(isnull(Active_From,'1-jan-1900') as date) and cast(isnull(Active_Until,'31-Dec-2099') as date))
          )
          and c.Status = 'A' 
        order by [Application Name], [Employee ID]

      </string>.Value()

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", IIf(rStrSystemCode = "", DBNull.Value, rStrSystemCode))
      sqlCmd.Parameters.AddWithValue("@department_code", IIf(rStrDepartmentCode = "", DBNull.Value, rStrDepartmentCode))
      sqlCmd.Parameters.AddWithValue("@emp_id", IIf(rStrEmployeeID = "", DBNull.Value, rStrEmployeeID))
      sqlCmd.Parameters.AddWithValue("@orgstruct_code", IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode))
      sqlCmd.Parameters.AddWithValue("@current_user", GeneralManager.GetCurrentUserID)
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
	          (select Status_Date from Handover_Item_Detail_History hh where hh.Handover_SysNo = c.Handover_SysNo and hh.Item_SysNo = c.Item_SysNo and hh.HandoverItemDetail_Status = 'I') Issue_date, 
	          m.Description HandoverDetail_Status, (select Status_Date from Handover_Item_Detail_History hh where hh.Handover_SysNo = c.Handover_SysNo and hh.Item_SysNo = c.Item_SysNo and hh.HandoverItemDetail_Status in ('D','L','R')) Status_Date,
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

#End Region
End Class
