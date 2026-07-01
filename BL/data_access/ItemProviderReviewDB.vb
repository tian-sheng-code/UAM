Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Web

Public Class ItemProviderReviewDB


  Private Shared Function GetReviewItemTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------
    Select Case LCase(rStrSort)
      Case "request_refno"
        Return "RI.Request_RefNo"
      Case "request_refno desc"
        Return "RI.Request_RefNo Desc"
      Case "employee_id"
        Return "E.Emp_ID"
      Case "employee_id desc"
        Return "E.Emp_ID Desc"
      Case "request_by"
        Return "RI.request_by"
      Case "request_by desc"
        Return "RI.request_by Desc"
      Case "employee_name"
        Return "E.Emp_Name"
      Case "employee_name desc"
        Return "E.Emp_Name Desc"
      Case "reportingto_name"
        Return "ER.Emp_Name"
      Case "reportingto_name desc"
        Return "ER.Emp_Name Desc"
      Case "hod_name"
        Return "EH.Emp_Name"
      Case "hod_name desc"
        Return "EH.Emp_Name Desc"
      Case Else
        Return "RI.Request_RefNo DESC "
    End Select
  End Function

#Region "Public Functions"

  Public Shared Function CheckReviewItemRequired(ByVal rStrCompanyCode As String, ByVal rStrItemProviderCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As String
    Dim objRequestItem As RequestItem = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim strReviewItemRequired As String = ""
    Dim strRequestBy As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & " SELECT ReviewItemRequired,RH.Request_By, RH.OnBehalf_By "
      strSQL = strSQL & " FROM ItemProviderReview_Detail IPD "
      strSQL = strSQL & "   JOIN Master_ItemCategory IC ON IPD.ItemProvider_Code = IC.ItemProvider_Code AND IPD.Company_Code = IC.Company_Code "
      strSQL = strSQL & "	  JOIN Item_Head IH ON IH.ItemCategory_Code = IC.Code AND IPD.Company_Code = IH.Company_Code  "
      strSQL = strSQL & "	  JOIN Request_Item_Detail RD ON RD.Item_Code = IH.Code AND IPD.Company_Code = RD.Company_Code  "
      strSQL = strSQL & "	  JOIN Request_Item_Head RH ON RD.Request_SysNo=RH.Request_SysNo AND IPD.Company_Code = RH.Company_Code   "
      strSQL = strSQL & " WHERE (IPD.Company_Code       = @company_code) AND  "
      strSQL = strSQL & "     (IPD.ItemProvider_Code    = @ItemProvider_Code) AND "
      strSQL = strSQL & "     (IC.ItemRequest_Filter    = @Common_Item) AND"
      strSQL = strSQL & "     (RH.Request_SysNo         = @requestSysNo) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@ItemProvider_Code", SqlDbType.VarChar).Value = rStrItemProviderCode
      sqlCmd.Parameters.Add("@requestSysNo", SqlDbType.VarChar).Value = rStrRequestSysNo
      sqlCmd.Parameters.Add("@Common_Item", SqlDbType.VarChar).Value = GeneralManager.GetItemFilterCommon
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        strReviewItemRequired = sqlReader.GetString(sqlReader.GetOrdinal("ReviewItemRequired"))
        strRequestBy = sqlReader.GetString(sqlReader.GetOrdinal("Request_By"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OnBehalf_By")).Equals(DBNull.Value)) Then
          If sqlReader.GetString(sqlReader.GetOrdinal("OnBehalf_By")) <> "" Then
            strRequestBy = sqlReader.GetString(sqlReader.GetOrdinal("OnBehalf_By"))
          End If

        End If
      End While
      sqlReader.Close()


      If rStrItemProviderCode = GeneralManager.GetItemProviderITCode Then
        If UserManager.GetUserGroup(strRequestBy, GeneralManager.GetGroupItemReviewerIT, rObjMessage) IsNot Nothing Then strReviewItemRequired = ""
      ElseIf rStrItemProviderCode = GeneralManager.GetItemProviderHRCode Then
        If UserManager.GetUserGroup(strRequestBy, GeneralManager.GetGroupItemReviewerHR, rObjMessage) IsNot Nothing Or UserManager.GetUserGroup(strRequestBy, GeneralManager.GetGroupRequesterHR, rObjMessage) IsNot Nothing Then strReviewItemRequired = ""
      ElseIf rStrItemProviderCode = GeneralManager.GetItemProviderCorporateSecretaryCode Then
        If UserManager.GetUserGroup(strRequestBy, GeneralManager.GetGroupItemReviewerCS, rObjMessage) IsNot Nothing Or UserManager.GetUserGroup(strRequestBy, GeneralManager.GetGroupRequesterCS, rObjMessage) IsNot Nothing Then strReviewItemRequired = ""
      End If

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingReviewItemRequired"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try
    Return strReviewItemRequired

  End Function

  Public Shared Function GetItemProviderReviewList(ByVal rObjRequestItem As RequestItem, ByVal rStrUserID As String, ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)
    Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
    Dim objRequestItem As RequestItem = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim strReviewItemRequired As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = <string>
                 SELECT DISTINCT RIR.Company_Code CompanyCode,RI.Request_RefNo RequestRefNo, RI.Request_SysNo RequestSysNo  
                       ,Request_By, ERB.Emp_Name Request_ByName  
                       ,OnBehalf_By, EBB.Emp_Name OnBehalf_ByName  
                       ,E.Emp_ID EmployeeID, E.Emp_Name EmployeeName  
                       ,ER.Emp_ID ReportingToID, ER.Emp_Name ReportingToName  
                       ,EH.Emp_ID HODID, EH.Emp_Name HODName  
                       ,RD.ItemProvider_Code
                       ,ISNULL((SELECT STUFF( (SELECT   ',' + ISNULL(y.Description,'') 
	                                            FROM	Request_Item_Detail RID 
			                                           JOIN Item_Head As y			On RID.Company_Code = y.Company_Code AND RID.Item_Code = y.Code
			                                           JOIN Master_ItemCategory As x  On RID.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code
	                                            WHERE RID.Request_SysNo = RI.Request_SysNo 
			                                          AND RI.Company_Code = RI.Company_Code  
			                                          AND		x.ItemProvider_Code IN 
						                                           (SELECT ItemProvider_Code FROM User_ItemProvider 
						                                            WHERE Company_Code  = RI.Company_Code 
						                                            AND User_ID         =  UIP.User_ID AND ItemProvider_Code = RIR.Provider_Code	)  
	                                            FOR XML PATH ('')
	                                          ), 1, 1, '')),'')  AS Item 
              FROM Request_Item_Head  RI  
   	              JOIN Request_Item_Remark RIR			ON RI.Request_SysNo = RIR.Request_SysNo AND RI.Company_Code = RIR.Company_Code  
   	              JOIN Employee_Head E					ON RI.Emp_ID = E.Emp_ID AND RI.Company_Code = E.Company_Code 
   	              LEFT JOIN Employee_Head ER					ON ER.Emp_ID = E.Reporting_To AND RI.Company_Code = ER.Company_Code 
   	              LEFT JOIN Employee_Head EH					ON EH.Emp_ID = E.HOD_ID	 AND RI.Company_Code = EH.Company_Code 
   	              LEFT JOIN Employee_Head ERB					ON ERB.Emp_ID = RI.Request_By	 AND RI.Company_Code = ERB.Company_Code 
   	              LEFT JOIN Employee_Head EBB					ON EBB.Emp_ID = RI.OnBehalf_By	 AND RI.Company_Code = EBB.Company_Code 
   	              JOIN User_ItemProvider UIP				ON UIP.ItemProvider_Code = RIR.Provider_Code AND RI.Company_Code = UIP.Company_Code  
   	              LEFT JOIN SYS_ItemProviderReviewStatus RS	ON RS.code = RIR.Reviewed_Status AND RI.Company_Code = RS.Company_Code and RS.Culture_Code = @culture_code      
   	              LEFT JOIN ItemProviderReview_Detail  RD		ON RD.ItemProvider_Code = RIR.Provider_Code		AND RI.Company_Code = RD.Company_Code	 
              WHERE	(RD.ReviewItemRequired  =     @ReviewItemRequired)  
	              AND (RI.company_code        =     @CompanyCode)  
	              AND (RI.Emp_ID              LIKE  @EmpID           OR @EmpID IS NULL) 
	              AND (E.Emp_Name             LIKE  @EmpName         OR @EmpName IS NULL)	 
	              AND (ER.Emp_Name            LIKE  @ReportingToName OR @ReportingToName IS NULL)	 
	              AND (RI.Request_RefNo       LIKE  @RequestRefNo    OR @RequestRefNo IS NULL)	 
	              AND (RIR.Reviewed_Status    =     @ReviewedStatus  OR @ReviewedStatus IS NULL)	  
	              AND (RIR.Provider_Code      =     @ProviderCode    OR @ProviderCode IS NULL)	 
                AND (RI.Request_Status      =     @PendingItemProviderReviewStatus)
                  AND	 (UIP.User_ID            =    @UserID)  
               </string>.Value()

      strSQL = strSQL & "Order by  " & GetReviewItemTableSortBy(rStrSort)
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@CompanyCode", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
      sqlCmd.Parameters.Add("@ReviewItemRequired", SqlDbType.VarChar).Value = GeneralManager.GetYesCode
      sqlCmd.Parameters.Add("@PendingItemProviderReviewStatus", SqlDbType.VarChar).Value = GeneralManager.GetRequestStatusPendingItemProviderReview
      sqlCmd.Parameters.Add("@EmpID", SqlDbType.VarChar).Value = IIf(rObjRequestItem.Employee_ID = "", DBNull.Value, "%" & rObjRequestItem.Employee_ID & "%")
      sqlCmd.Parameters.Add("@EmpName", SqlDbType.VarChar).Value = IIf(rObjRequestItem.Employee_Name = "", DBNull.Value, "%" & rObjRequestItem.Employee_Name & "%")
      sqlCmd.Parameters.Add("@ReportingToName", SqlDbType.VarChar).Value = IIf(rObjRequestItem.ReportingTo_Name = "", DBNull.Value, "%" & rObjRequestItem.ReportingTo_Name & "%")
      sqlCmd.Parameters.Add("@RequestRefNo", SqlDbType.VarChar).Value = IIf(rObjRequestItem.Request_RefNo = "", DBNull.Value, "%" & rObjRequestItem.Request_RefNo & "%")
      sqlCmd.Parameters.Add("@ReviewedStatus", SqlDbType.VarChar).Value = IIf(rObjRequestItem.Provider_Review_Status = "", DBNull.Value, rObjRequestItem.Provider_Review_Status)
      sqlCmd.Parameters.Add("@ProviderCode", SqlDbType.VarChar).Value = IIf(rObjRequestItem.Provider_Code = "", DBNull.Value, rObjRequestItem.Provider_Code)
      sqlCmd.Parameters.Add("@UserID", SqlDbType.VarChar).Value = rStrUserID
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        If HttpUtility.HtmlDecode(sqlReader.GetString(sqlReader.GetOrdinal("Item"))) = "" Then Continue While
        objRequestItem = New RequestItem()

        objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("CompanyCode"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("RequestSysNo")).Equals(DBNull.Value)) Then
          objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("RequestSysNo"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("RequestRefNo")).Equals(DBNull.Value)) Then
          objRequestItem.Request_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("RequestRefNo"))
        End If
        objRequestItem.Request_By = sqlReader.GetString(sqlReader.GetOrdinal("Request_By"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_ByName")).Equals(DBNull.Value)) Then
          objRequestItem.Request_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Request_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OnBehalf_By")).Equals(DBNull.Value)) Then
          objRequestItem.OnBehalf_By = sqlReader.GetString(sqlReader.GetOrdinal("OnBehalf_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OnBehalf_ByName")).Equals(DBNull.Value)) Then
          objRequestItem.OnBehalf_ByName = sqlReader.GetString(sqlReader.GetOrdinal("OnBehalf_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item")).Equals(DBNull.Value)) Then
          objRequestItem.Item_Desc = HttpUtility.HtmlDecode(sqlReader.GetString(sqlReader.GetOrdinal("Item")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmployeeID")).Equals(DBNull.Value)) Then
          objRequestItem.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("EmployeeID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmployeeName")).Equals(DBNull.Value)) Then
          objRequestItem.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("EmployeeName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ReportingToID")).Equals(DBNull.Value)) Then
          objRequestItem.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("ReportingToID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ReportingToName")).Equals(DBNull.Value)) Then
          objRequestItem.ReportingTo_Name = sqlReader.GetString(sqlReader.GetOrdinal("ReportingToName"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODID")).Equals(DBNull.Value)) Then
          objRequestItem.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HODID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODName")).Equals(DBNull.Value)) Then
          objRequestItem.HOD_Name = sqlReader.GetString(sqlReader.GetOrdinal("HODName"))
        End If
        lstRequestItems.Add(objRequestItem)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingReviewItem"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try
    Return lstRequestItems

  End Function

  Public Shared Function GetItemProviderList(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrCultureCode As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)
    Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
    Dim objRequestItem As RequestItem = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim strReviewItemRequired As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & " select a.Company_Code , a.Request_SysNo, a.Provider_Code, b.Description as Provider_Desc, "
      strSQL = strSQL & "        a.Reviewed_Status, c.Description as Reviewed_Status_Desc, a.Reviewed_Comment, "
      strSQL = strSQL & "        a.Reviewed_By, d.User_Name as Reviewed_By_Name, a.Reviewed_Date "
      strSQL = strSQL & " FROM Request_Item_Remark a"
      strSQL = strSQL & " LEFT JOIN SYS_ItemProvider b on a.Company_Code = b.Company_Code and a.Provider_Code = b.Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & " LEFT JOIN SYS_ItemProviderReviewStatus c on a.Company_Code = c.Company_Code and a.Reviewed_Status = c.Code and c.Culture_Code = @culture_code "
      strSQL = strSQL & " LEFT JOIN User_Head as d on a.Company_Code = d.Company_Code and a.Reviewed_By = d.User_ID "
      strSQL = strSQL & " WHERE a.Company_Code = @company_code"
      strSQL = strSQL & " and  a.Request_SysNo = @request_sysno"
      strSQL = strSQL & " and (Reviewed_By <> @reviewed_by_system or Reviewed_By is null )"
      'strSQL = strSQL & " and ((Reviewed_Status <> @reviewed_status and Reviewed_By <> @reviewed_by_system) or Reviewed_By is null) "
      strSQL = strSQL & " order by b.Sequence "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@reviewed_status", SqlDbType.VarChar).Value = GeneralManager.GetItemProviderReviewStatusReviewed
      sqlCmd.Parameters.Add("@reviewed_by_system", SqlDbType.VarChar).Value = "SYSTEM"
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
      sqlCmd.Parameters.AddWithValue("@culture_code", rStrCultureCode)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRequestItem = New RequestItem()
        objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
          objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Provider_Code")).Equals(DBNull.Value)) Then
          objRequestItem.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("Provider_Code"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Provider_Desc")).Equals(DBNull.Value)) Then
          objRequestItem.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Provider_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_Status")).Equals(DBNull.Value)) Then
          objRequestItem.Provider_Review_Status = sqlReader.GetString(sqlReader.GetOrdinal("Reviewed_Status"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_Status_Desc")).Equals(DBNull.Value)) Then
          objRequestItem.Provider_Review_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Reviewed_Status_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_Comment")).Equals(DBNull.Value)) Then
          objRequestItem.Provider_Comment = sqlReader.GetString(sqlReader.GetOrdinal("Reviewed_Comment"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_By")).Equals(DBNull.Value)) Then
          objRequestItem.Provider_Review_By = sqlReader.GetString(sqlReader.GetOrdinal("Reviewed_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_By_Name")).Equals(DBNull.Value)) Then
          objRequestItem.Provider_Review_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Reviewed_By_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_Date")).Equals(DBNull.Value)) Then
          objRequestItem.Provider_Review_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Reviewed_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        lstRequestItems.Add(objRequestItem)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingReviewItem"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try
    Return lstRequestItems

  End Function

  Public Shared Function GetItemReviewer(ByVal rStrCompanyCode As String, ByVal rStrItemProviderCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As User
    Dim objReviewer As User = Nothing
    Dim objRequestItem As RequestItem = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim strReviewItemRequired As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & " SELECT a.Reviewed_By,IsNull(b.User_Name,'') as User_Name,IsNull(b.Company_Code,'') as Company_Code,IsNull(b.Password,'') as Password, "
      strSQL = strSQL & " IsNull(b.Email,'') as Email,IsNull(b.Emp_ID,'') as Emp_ID,IsNull(b.Status,'') as Status,IsNull(b.Active_From,'') as Active_From,IsNull(b.Active_Until,'') as Active_Until "
      strSQL = strSQL & " FROM Request_Item_Remark a"
      strSQL = strSQL & " LEFT JOIN User_Head as b on a.Company_Code = b.Company_Code and a.Reviewed_By = b.User_ID "
      strSQL = strSQL & " WHERE a.Company_Code = @company_code"
      strSQL = strSQL & " AND  a.Request_SysNo = @request_sysno"
      strSQL = strSQL & " AND  a.Provider_Code = @provider_code"
      strSQL = strSQL & " AND  a.Reviewed_Status = @reviewed_status"
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
      sqlCmd.Parameters.Add("@provider_code", SqlDbType.VarChar).Value = rStrItemProviderCode
      sqlCmd.Parameters.Add("@reviewed_status", SqlDbType.VarChar).Value = GeneralManager.GetItemProviderReviewStatusReviewed
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        Dim reviewer As String = sqlReader.GetString(sqlReader.GetOrdinal("Reviewed_By"))
        objReviewer = New User(sqlReader.GetString(sqlReader.GetOrdinal("Reviewed_By")))
        If reviewer = GeneralManager.GetSystemDesc Then
          objReviewer.User_Name = "N.A."
        Else
          objReviewer.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
          objReviewer.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
          objReviewer.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
          objReviewer.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
          objReviewer.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
          objReviewer.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
          objReviewer.Active_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")), GeneralManager.GetDateTimeEntryFormatConfig)
          objReviewer.Active_Until = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        
      End If

      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingReviewer"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try
    Return objReviewer

  End Function

#End Region

End Class
