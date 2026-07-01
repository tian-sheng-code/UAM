Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class ExitClearanceDetailDB

#Region "Private Functions"

  Private Shared Function GetMasterExitClearanceSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------
    Select Case LCase(rStrSort)
      Case "code"
        Return "a.Code"
      Case "code desc"
        Return "a.Code Desc"
      Case "description"
        Return "a.Description"
      Case "description desc"
        Return "a.Description Desc"
      Case "status_desc"
        Return "a.Description"
      Case "status_desc desc"
        Return "a.Description Desc"
      Case "exitclearancechecklist_handlerdesc"
        Return "a.Description"
      Case "exitclearancechecklist_handlerdesc desc"
        Return "a.Description Desc"
      Case "sequence"
        Return "a.Sequence"
      Case "sequence desc"
        Return "a.Sequence Desc"
      Case Else
        Return "a.Description"
    End Select

  End Function

#End Region

#Region "Public Functions (Exit Clearance Detail)"

  Public Shared Function GetExitClearanceDetails(ByVal rStrCompanyCode As String, ByVal rStrExitClearanceSysNo As String, ByVal rStrExitClearancehandlercode As String, ByRef rObjMessage As MessageObject) As List(Of ExitClearanceDetail)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Exit Clearance                                           ---
    '-----------------------------------------------------------------------------------------
    Dim lstExitClearanceDetail As List(Of ExitClearanceDetail) = New List(Of ExitClearanceDetail)
    Dim objExitClearanceDetail As ExitClearanceDetail = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.*, Description, Description_Local, ExitClearanceHandler_Code, Mandatory, Sequence "
      strSQL = strSQL & "From   ExitClearance_Detail a "
      strSQL = strSQL & "LEFT JOIN Master_ExitClearanceChecklist b ON a.company_code = b.company_code and a.ExitClearanceChecklist_Code = b.code "
      strSQL = strSQL & "Where  (a.Company_Code   = @company_code) and "
      strSQL = strSQL & "       (a.ExitClearance_SysNo  = @exitclearance_sysno) and "
      strSQL = strSQL & "       (b.ExitClearanceHandler_Code  = @exitclearancehandler_Code) "
      strSQL = strSQL & "Order BY b.Sequence "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = rStrExitClearanceSysNo
      sqlCmd.Parameters.Add("@exitclearancehandler_Code", SqlDbType.VarChar).Value = rStrExitClearancehandlercode

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objExitClearanceDetail = New ExitClearanceDetail()
        objExitClearanceDetail.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objExitClearanceDetail.ExitClearance_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_SysNo"))
        objExitClearanceDetail.ExitClearanceCheckList_Code = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceChecklist_Code"))
        objExitClearanceDetail.ExitClearanceCheckList_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objExitClearanceDetail.ExitClearanceCheckList_Value = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceChecklist_Value"))
        objExitClearanceDetail.ExitClearanceHandler_Code = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceHandler_Code"))
        objExitClearanceDetail.Mandatory = sqlReader.GetString(sqlReader.GetOrdinal("Mandatory"))
        objExitClearanceDetail.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        lstExitClearanceDetail.Add(objExitClearanceDetail)

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingExitClearanceDetail"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstExitClearanceDetail

  End Function

  Public Shared Function GetExitClearanceChecklistDetails(ByVal rStrCompanyCode As String, ByVal rStrExitClearanceSysNo As String, ByVal rStrCultureCode As String, ByRef rObjMessage As MessageObject) As List(Of ExitClearanceDetail)

    '----------------------------------------------------------------------------------------------
    '---  1. This section binds a Exit Clearance Checklist and handler code description (ei ei) ---
    '----------------------------------------------------------------------------------------------
    Dim lstExitClearanceDetail As List(Of ExitClearanceDetail) = New List(Of ExitClearanceDetail)
    Dim objExitClearanceDetail As ExitClearanceDetail = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      'strSQL = ""
      'strSQL = strSQL & "SELECT a.*, b.Description as Checklist_Description, b.Description_Local as Checklist_Description_Local, b.ExitClearanceHandler_Code, Mandatory, b.Sequence, "
      'strSQL = strSQL & "       c.Code as CheckList_Handler_Code, c.Description as Checklist_Handler_Description, c.Description_Local as CheckList_Handler_Description_Local "
      'strSQL = strSQL & "FROM   ExitClearance_Detail a "
      'strSQL = strSQL & "       LEFT JOIN Master_ExitClearanceChecklist b ON a.company_code = b.company_code AND a.ExitClearanceChecklist_Code = b.code "
      'strSQL = strSQL & "       RIGHT JOIN SYS_ExitClearanceHandler c ON c.company_code = b.company_code AND c.Code = b.ExitClearanceHandler_Code "
      'strSQL = strSQL & "WHERE  (a.Company_Code   = @company_code) AND "
      'strSQL = strSQL & "       (a.ExitClearance_SysNo  = @exitclearance_sysno) "
      'strSQL = strSQL & "ORDER BY c.sequence,b.Sequence "
      strSQL = ""
      strSQL = strSQL & "SELECT isnull(b.Description,'') as Checklist_Description, isnull(b.Description_Local,'') as Checklist_Description_Local, a.Code as ExitClearanceHandler_Code, isnull(b.Mandatory,'N') as Mandatory, isnull(b.Sequence,0) as Sequence, "
      strSQL = strSQL & "       a.Company_Code, a.Code as CheckList_Handler_Code, a.Description as Checklist_Handler_Description, a.Description_Local as CheckList_Handler_Description_Local, "
      strSQL = strSQL & "       isnull(c.ExitClearance_SysNo,'') as ExitClearance_SysNo, isnull(b.Code,'') as ExitClearanceChecklist_Code, isnull(c.ExitClearanceChecklist_Value,'') as ExitClearanceChecklist_Value "
      strSQL = strSQL & "FROM   SYS_ExitClearanceHandler a "
      strSQL = strSQL & "       LEFT JOIN Master_ExitClearanceChecklist b ON a.company_code = b.company_code AND b.ExitClearanceHandler_Code = a.Code AND b.Status='A' "
      strSQL = strSQL & "       LEFT JOIN ExitClearance_Detail c ON a.Company_Code = c.Company_Code AND c.ExitClearanceChecklist_Code = b.code AND isnull(c.ExitClearance_SysNo,'') = @exitclearance_sysno "
      strSQL = strSQL & "WHERE  (a.Company_Code   = @company_code) and "
      strSQL = strSQL & "       a.Culture_Code = @culture_code "
      strSQL = strSQL & "ORDER BY a.sequence,b.Sequence"
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = rStrExitClearanceSysNo
      sqlCmd.Parameters.AddWithValue("@culture_code", rStrCultureCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objExitClearanceDetail = New ExitClearanceDetail()
        objExitClearanceDetail.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objExitClearanceDetail.ExitClearance_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_SysNo"))
        objExitClearanceDetail.ExitClearanceCheckList_Code = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceChecklist_Code"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Checklist_Description")).Equals(DBNull.Value)) Then
          objExitClearanceDetail.ExitClearanceCheckList_Desc = ""
        Else
          objExitClearanceDetail.ExitClearanceCheckList_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Checklist_Description"))
        End If
        objExitClearanceDetail.ExitClearanceCheckList_Value = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceChecklist_Value"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("ExitClearanceHandler_Code")).Equals(DBNull.Value)) Then
          objExitClearanceDetail.ExitClearanceHandler_Code = ""
        Else
          objExitClearanceDetail.ExitClearanceHandler_Code = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceHandler_Code"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Mandatory")).Equals(DBNull.Value)) Then
          objExitClearanceDetail.Mandatory = ""
        Else
          objExitClearanceDetail.Mandatory = sqlReader.GetString(sqlReader.GetOrdinal("Mandatory"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Sequence")).Equals(DBNull.Value)) Then
          objExitClearanceDetail.Sequence = 100
        Else
          objExitClearanceDetail.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Checklist_Handler_Code")).Equals(DBNull.Value)) Then
          objExitClearanceDetail.ExitClearanceCheckList_HandlerCode = ""
        Else
          objExitClearanceDetail.ExitClearanceCheckList_HandlerCode = sqlReader.GetString(sqlReader.GetOrdinal("Checklist_Handler_Code"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Checklist_Handler_Description")).Equals(DBNull.Value)) Then
          objExitClearanceDetail.ExitClearanceCheckList_HandlerDesc = ""
        Else
          objExitClearanceDetail.ExitClearanceCheckList_HandlerDesc = sqlReader.GetString(sqlReader.GetOrdinal("Checklist_Handler_Description"))
        End If

        lstExitClearanceDetail.Add(objExitClearanceDetail)

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingExitClearanceChecklistDetail"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstExitClearanceDetail

  End Function

  Public Shared Sub UpdateExitClearanceDetail(ByVal rObjExitClearanceDetail As ExitClearanceDetail, ByVal rConSQL As SqlConnection, ByVal rTrnSQL As SqlTransaction, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section update                                ---
    '-----------------------------------------------------------------------------------------

    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    
    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = rConSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = rTrnSQL

      strSQL = ""
      strSQL = strSQL & "Update ExitClearance_Detail  "
      strSQL = strSQL & "Set    ExitClearanceChecklist_Value = @value "
      strSQL = strSQL & "Where  Company_Code              = @company_code and "
      strSQL = strSQL & "       ExitClearance_SysNo       = @exitclearance_sysno and "
      strSQL = strSQL & "       ExitClearanceChecklist_Code = @exitclearancechecklist_code "

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjExitClearanceDetail.Company_Code
      sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = rObjExitClearanceDetail.ExitClearance_SysNo
      sqlCmd.Parameters.Add("@exitclearancechecklist_code", SqlDbType.VarChar).Value = rObjExitClearanceDetail.ExitClearanceCheckList_Code
      sqlCmd.Parameters.AddWithValue("@value", rObjExitClearanceDetail.ExitClearanceCheckList_Value)

      sqlCmd.ExecuteNonQuery()
    Catch ex As SqlException
      rObjMessage.MsgCode = "UpdatingExitClearanceDetail"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
    End Try
    rObjMessage.ReturnKey = rObjExitClearanceDetail.ExitClearance_SysNo
  End Sub

  Public Shared Function GetExitClearanceDetailKeepEmailDistributionList(ByVal rStrCompanyCode As String, ByVal rStrExitClearanceSysNo As String, ByRef rObjMessage As MessageObject) As ExitClearanceDetail

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Exit Clearance                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objExitClearanceDetail As ExitClearanceDetail = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.*, Description, Description_Local, ExitClearanceHandler_Code, Mandatory, Sequence "
      strSQL = strSQL & "From   ExitClearance_Detail a "
      strSQL = strSQL & "LEFT JOIN Master_ExitClearanceChecklist b ON a.company_code = b.company_code and a.ExitClearanceChecklist_Code = b.code "
      strSQL = strSQL & "Where  (a.Company_Code   = @company_code) and "
      strSQL = strSQL & "       (a.ExitClearance_SysNo  = @exitclearance_sysno) and "
      strSQL = strSQL & "       (b.Description  = @exitclearance_keepemaildistributionlist) "
      strSQL = strSQL & "Order BY b.Sequence "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = rStrExitClearanceSysNo
      sqlCmd.Parameters.Add("@exitclearance_keepemaildistributionlist", SqlDbType.VarChar).Value = GeneralManager.GetExitClearanceKeepEmailInDistributionListCode

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objExitClearanceDetail = New ExitClearanceDetail()
        objExitClearanceDetail.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objExitClearanceDetail.ExitClearance_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_SysNo"))
        objExitClearanceDetail.ExitClearanceCheckList_Code = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceChecklist_Code"))
        objExitClearanceDetail.ExitClearanceCheckList_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objExitClearanceDetail.ExitClearanceCheckList_Value = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceChecklist_Value"))
        objExitClearanceDetail.ExitClearanceHandler_Code = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceHandler_Code"))
        objExitClearanceDetail.Mandatory = sqlReader.GetString(sqlReader.GetOrdinal("Mandatory"))
        objExitClearanceDetail.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingExitClearanceDetail"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objExitClearanceDetail

  End Function

#End Region

#Region "Public Functions (Master Exit Clearance)"

  Public Shared Function GetMasterExitClearances(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrHandler As String, ByVal rStrStatus As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ExitClearanceDetail)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As ExitClearanceDetail
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstMaster As List(Of ExitClearanceDetail) = New List(Of ExitClearanceDetail)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.Company_Code, a.Code, a.Description, a.Sequence, "
      strSQL = strSQL & "       a.Status, b.Description as xStatusDesc, a.ExitClearanceHandler_Code, c.Description as xExitClearanceHandlerDesc  "
      strSQL = strSQL & "From   Master_ExitClearanceChecklist as a "
      strSQL = strSQL & "         Left Join SYS_MasterStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join SYS_ExitClearanceHandler as c on c.Code = a.ExitClearanceHandler_Code and a.Company_Code = b.Company_Code and c.Culture_Code = @culture_code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Code like @code) and "
      strSQL = strSQL & "       (a.Description like @description) and "
      strSQL = strSQL & "       (a.ExitClearanceHandler_Code = @handler_description or (@handler_description is null AND a.ExitClearanceHandler_Code IN ( "
      strSQL = strSQL & "   SELECT	DISTINCT A.Code "
      strSQL = strSQL & "   FROM	SYS_EXITCLEARANCEHANDLER A"
      strSQL = strSQL & "     JOIN  User_ItemProvider B ON A.ItemProvider_Code = B.ItemProvider_Code "
      strSQL = strSQL & "   WHERE	A.Status=@ActiveStatus "
      strSQL = strSQL & "     AND A.Company_Code=@company_code "
      strSQL = strSQL & "     AND User_ID =@UserID "
      strSQL = strSQL & "     AND A.Culture_Code = @culture_code "
      strSQL = strSQL & "   UNION  "
      strSQL = strSQL & "   SELECT	A.Code "
      strSQL = strSQL & "   FROM	SYS_EXITCLEARANCEHANDLER A "
      strSQL = strSQL & "   WHERE	Code =@ExitClearanceHandlerHR AND A.Company_Code=@company_code "
      strSQL = strSQL & "     AND (SELECT COUNT(*) FROM User_Group WHERE Group_Code = @HRGroup AND User_ID  =@UserID)>0 "
      strSQL = strSQL & "     AND A.Culture_Code = @culture_code "
      strSQL = strSQL & "   UNION  "
      strSQL = strSQL & "   SELECT	A.Code "
      strSQL = strSQL & "   FROM	SYS_EXITCLEARANCEHANDLER A "
      strSQL = strSQL & "   WHERE	Code =@ExitClearanceHandlerSupervisor AND A.Company_Code=@company_code "
      strSQL = strSQL & "     AND (SELECT COUNT(*) FROM User_Group WHERE Group_Code = @AllModules AND User_ID  =@UserID)>0 "
      strSQL = strSQL & "     AND A.Culture_Code = @culture_code "
      strSQL = strSQL & "      ) ) ) "
      strSQL = strSQL & "     AND   (a.Status = @status or @status is null) "
      strSQL = strSQL & "Order  By " & ExitClearanceDetailDB.GetMasterExitClearanceSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", "%" & rStrCode & "%")
      sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
      sqlCmd.Parameters.AddWithValue("@handler_description", IIf(rStrHandler = "", DBNull.Value, rStrHandler))
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      sqlCmd.Parameters.AddWithValue("@UserID", rStrUserID)
      sqlCmd.Parameters.AddWithValue("@ActiveStatus", GeneralManager.GetStatusActive)
      sqlCmd.Parameters.AddWithValue("@AllModules", GeneralManager.GetGroupAllModules)
      sqlCmd.Parameters.AddWithValue("@HRGroup", GeneralManager.GetGroupHR)
      sqlCmd.Parameters.AddWithValue("@ExitClearanceHandlerSupervisor", GeneralManager.GetExitClearanceHandlerSupervisor)
      sqlCmd.Parameters.AddWithValue("@ExitClearanceHandlerHR", GeneralManager.GetExitClearanceHandlerHR)

      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMaster = New ExitClearanceDetail()
        objMaster.ExitClearanceCheckList_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objMaster.ExitClearanceCheckList_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        objMaster.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
          objMaster.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        Else
          objMaster.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
        End If
        objMaster.ExitClearanceCheckList_HandlerCode = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceHandler_Code"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("xExitClearanceHandlerDesc")).Equals(DBNull.Value)) Then
          objMaster.ExitClearanceCheckList_HandlerDesc = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceHandler_Code"))
        Else
          objMaster.ExitClearanceCheckList_HandlerDesc = sqlReader.GetString(sqlReader.GetOrdinal("xExitClearanceHandlerDesc"))
        End If

        lstMaster.Add(objMaster)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMasters"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstMaster

  End Function

  Public Shared Function GetMasterExitClearance(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As ExitClearanceDetail

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As ExitClearanceDetail = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.* "
      strSQL = strSQL & "From   Master_ExitClearanceChecklist a "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Code = @code) and "
      strSQL = strSQL & "       a.ExitClearanceHandler_Code IN ( "
      strSQL = strSQL & "         SELECT	DISTINCT A.Code "
      strSQL = strSQL & "         FROM	SYS_EXITCLEARANCEHANDLER A"
      strSQL = strSQL & "         JOIN  User_ItemProvider B ON A.ItemProvider_Code = B.ItemProvider_Code "
      strSQL = strSQL & "         WHERE	A.Status= @StatusActive "
      strSQL = strSQL & "           AND A.Company_Code=@company_code "
      strSQL = strSQL & "           AND User_ID =@UserID "
      strSQL = strSQL & "           AND A.Culture_Code = @culture_code "
      strSQL = strSQL & "           UNION  "
      strSQL = strSQL & "         SELECT	A.Code "
      strSQL = strSQL & "         FROM	SYS_EXITCLEARANCEHANDLER A "
      strSQL = strSQL & "         WHERE	Code =@ExitClearanceHandlerSupervisor AND A.Company_Code=@company_code "
      strSQL = strSQL & "             AND (SELECT COUNT(*) FROM User_Group WHERE Group_Code = @GroupAllModules AND User_ID  =@UserID)>0 "
      strSQL = strSQL & "         AND A.Culture_Code = @culture_code )"
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlCmd.Parameters.AddWithValue("@StatusActive", GeneralManager.GetStatusActive)
      sqlCmd.Parameters.AddWithValue("@ExitClearanceHandlerSupervisor", GeneralManager.GetExitClearanceHandlerSupervisor)
      sqlCmd.Parameters.AddWithValue("@GroupAllModules", GeneralManager.GetGroupAllModules)
      sqlCmd.Parameters.AddWithValue("@UserID", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMaster = New ExitClearanceDetail()
        '--- Standard
        objMaster.ExitClearanceCheckList_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objMaster.ExitClearanceCheckList_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objMaster.ExitClearanceCheckList_DescLocal = sqlReader.GetString(sqlReader.GetOrdinal("Description_Local"))
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        objMaster.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ExitClearanceHandler_Code")).Equals(DBNull.Value)) Then
          objMaster.ExitClearanceHandler_Code = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceHandler_Code"))
        End If
        objMaster.Mandatory = sqlReader.GetString(sqlReader.GetOrdinal("Mandatory"))

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMaster"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objMaster

  End Function

  Public Shared Function GetMasterExitClearanceCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As ExitClearanceDetail

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master audit information.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As ExitClearanceDetail = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.Created_By,     b.User_Name as xCreation_By_Name,    a.Creation_Date, "
      strSQL = strSQL & "       a.LastUpdated_By, c.User_Name as xLastUpdated_By_Name, a.LastUpdated_Date "
      strSQL = strSQL & "From   Master_ExitClearanceChecklist as a "
      strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "
      strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Code = @code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMaster = New ExitClearanceDetail()
        objMaster.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objMaster.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
        objMaster.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objMaster.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))


        If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
          objMaster.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        Else
          objMaster.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
        End If

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
          objMaster.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        Else
          objMaster.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
        End If

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMasterCreationLastUpdated"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objMaster

  End Function

  Public Shared Sub InsertUpdateMasterExitClearance(ByVal rObjMaster As ExitClearanceDetail, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates master record.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If rObjMaster.Status = GeneralManager.GetStatusActive Then
        '------------------------------------------------------------------------------------------------
        If (rObjMaster.Action = "INSERT") Then
          'INSERT to ExitClearance_Detail
          strSQL = ""
          strSQL = strSQL & " INSERT INTO ExitClearance_Detail (	"
          strSQL = strSQL & "    Company_Code,"
          strSQL = strSQL & "    ExitClearance_SysNo ,"
          strSQL = strSQL & "    ExitClearanceChecklist_Code ,"
          strSQL = strSQL & "    ExitClearanceChecklist_Value  )"
          strSQL = strSQL & " SELECT DISTINCT @Company_Code ,A.ExitClearance_SysNo ,@code, 'N'"
          strSQL = strSQL & " FROM ExitClearance_Detail A  "
          strSQL = strSQL & "   JOIN ExitClearance_Remark C ON A.ExitClearance_SysNo =C.ExitClearance_SysNo "
          strSQL = strSQL & "   JOIN dbo.Master_ExitClearanceChecklist B ON C.ExitClearanceHandler_Code  =B.ExitClearanceHandler_Code and B.Code =A.ExitClearanceChecklist_Code "
          strSQL = strSQL & "     AND C.Status  ='N'"
          strSQL = strSQL & " AND C.ExitClearanceHandler_Code = @ExitClearanceHandler_Code"

          sqlCmd.CommandText = strSQL

          sqlCmd.Parameters.Clear()
          sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
          sqlCmd.Parameters.AddWithValue("@code", rObjMaster.ExitClearanceCheckList_Code)
          sqlCmd.Parameters.AddWithValue("@exitclearancehandler_code", rObjMaster.ExitClearanceCheckList_HandlerCode)

          sqlCmd.ExecuteNonQuery()
        End If
        '------------------------------------------------------------------------------------------------
      Else
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & " DELETE FROM ExitClearance_Detail "
        strSQL = strSQL & " WHERE "
        strSQL = strSQL & "       ExitClearanceChecklist_Code = (   "
        strSQL = strSQL & "         SELECT DISTINCT ExitClearanceChecklist_Code  "
        strSQL = strSQL & "         FROM ExitClearance_Detail A   "
        strSQL = strSQL & "         JOIN ExitClearance_Remark C ON A.ExitClearance_SysNo =C.ExitClearance_SysNo  "
        strSQL = strSQL & "         JOIN dbo.Master_ExitClearanceChecklist B ON C.ExitClearanceHandler_Code  =B.ExitClearanceHandler_Code "
        strSQL = strSQL & "                                                     and B.Code =A.ExitClearanceChecklist_Code   "
        strSQL = strSQL & "         WHERE A.Company_Code = @company_code AND C.Status  ='N' AND ExitClearanceChecklist_Code =@code )"

        '------------------------------------------------------------------------------------------------

        sqlCmd.CommandText = strSQL

        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
        sqlCmd.Parameters.AddWithValue("@code", rObjMaster.ExitClearanceCheckList_Code)
        sqlCmd.Parameters.AddWithValue("@exitclearancehandler_code", rObjMaster.ExitClearanceCheckList_HandlerCode)

        sqlCmd.ExecuteNonQuery()
      End If
      

      If (rObjMaster.Action = "INSERT") Then 'INSERT

        '------------------------------------------------------------------------------------------------
        'INSERT to Master_ExitClearanceChecklist
        strSQL = ""
        strSQL = strSQL & "Insert Into Master_ExitClearanceChecklist ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Code, "
        strSQL = strSQL & "  Description, "
        strSQL = strSQL & "  Description_Local, "
        strSQL = strSQL & "  ExitClearanceHandler_Code, "
        strSQL = strSQL & "  Mandatory, "
        strSQL = strSQL & "  Sequence, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @code, "
        strSQL = strSQL & "  @description, "
        strSQL = strSQL & "  @description_local, "
        strSQL = strSQL & "  @exitclearancehandler_code, "
        strSQL = strSQL & "  @mandatory, "
        strSQL = strSQL & "  ( Select IsNull(Max(Sequence) + 1, 1) "
        strSQL = strSQL & "    From   Master_ExitClearanceChecklist "
        strSQL = strSQL & "    Where  Company_Code = @company_code), "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "

        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update Master_ExitClearanceChecklist "
        strSQL = strSQL & "Set    Description                 = @description, "
        strSQL = strSQL & "       Description_Local           = @description_local, "
        strSQL = strSQL & "       ExitClearanceHandler_Code   = @exitclearancehandler_code, "
        strSQL = strSQL & "       Mandatory                   = @mandatory, "
        strSQL = strSQL & "       Sequence                    = @sequence, "
        strSQL = strSQL & "       Status                      = @status, "
        strSQL = strSQL & "       LastUpdated_By              = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date            = getdate() "
        strSQL = strSQL & "Where  Company_Code                = @company_code and "
        strSQL = strSQL & "       Code                        = @code "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.ExitClearanceCheckList_Code)
      sqlCmd.Parameters.AddWithValue("@description", rObjMaster.ExitClearanceCheckList_Desc)
      sqlCmd.Parameters.AddWithValue("@description_local", rObjMaster.ExitClearanceCheckList_DescLocal)
      sqlCmd.Parameters.AddWithValue("@exitclearancehandler_code", rObjMaster.ExitClearanceCheckList_HandlerCode)
      sqlCmd.Parameters.AddWithValue("@mandatory", rObjMaster.Mandatory)

      sqlCmd.Parameters.AddWithValue("@status", rObjMaster.Status)
      sqlCmd.Parameters.AddWithValue("@sequence", rObjMaster.Sequence)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjMaster.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjMaster.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()


    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordMaster"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingMaster"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteMasterExitClearance(ByVal rObjMaster As ExitClearanceDetail, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      'check if record is in use
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & " select top 1 1  "
      strSQL = strSQL & " from ExitClearance_Remark a "
      strSQL = strSQL & " join ExitClearance_Detail b on a.ExitClearance_SysNo = b.ExitClearance_SysNo and a.company_code = b.company_code "
      strSQL = strSQL & " where a.Status = 'Y' and a.company_Code=@company_code and b.ExitClearanceCheckList_Code = @code  "
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.ExitClearanceCheckList_Code)
      Dim objRet As Object = sqlCmd.ExecuteScalar()
      If Not objRet Is Nothing Then
        Throw New Exception("Data is in use")
      End If
      '------------------------------------------------------------------------------------------------


      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & " DELETE FROM ExitClearance_Detail "
      strSQL = strSQL & " WHERE "
      strSQL = strSQL & "       ExitClearanceChecklist_Code = (   "
      strSQL = strSQL & "         SELECT DISTINCT ExitClearanceChecklist_Code  "
      strSQL = strSQL & "         FROM ExitClearance_Detail A   "
      strSQL = strSQL & "         JOIN ExitClearance_Remark C ON A.ExitClearance_SysNo =C.ExitClearance_SysNo  "
      strSQL = strSQL & "         JOIN dbo.Master_ExitClearanceChecklist B ON C.ExitClearanceHandler_Code  =B.ExitClearanceHandler_Code "
      strSQL = strSQL & "                                                     and B.Code =A.ExitClearanceChecklist_Code   "
      strSQL = strSQL & "         WHERE A.Company_Code = @company_code AND C.Status  ='N' AND ExitClearanceChecklist_Code =@code )"

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.ExitClearanceCheckList_Code)
      sqlCmd.ExecuteNonQuery()

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete From Master_ExitClearanceChecklist "
      strSQL = strSQL & "Where  Company_Code = @company_code and "
      strSQL = strSQL & "       Code         = @code "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.ExitClearanceCheckList_Code)
      sqlCmd.ExecuteNonQuery()
      '------------------------------------------------------------------------------------------------

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingMaster"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Catch ex1 As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingMasterExitClearance"
      rObjMessage.MsgType = "E"
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub
   
  Public Shared Function GetUserHandlerProviderList(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds User's Item Handler records.                              ---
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

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & " SELECT	DISTINCT A.Code, A.Description  "
      strSQL = strSQL & " FROM	SYS_EXITCLEARANCEHANDLER A"
      strSQL = strSQL & "     JOIN  User_ItemProvider B ON A.ItemProvider_Code = B.ItemProvider_Code "
      strSQL = strSQL & " WHERE	A.Status=@ActiveStatus "
      strSQL = strSQL & "     AND A.Company_Code=@CompanyCode "
      strSQL = strSQL & "     AND User_ID =@UserID "
      strSQL = strSQL & "     AND A.Culture_Code = @culture_code "
      strSQL = strSQL & " UNION  "
      strSQL = strSQL & " SELECT	A.Code, A.Description  "
      strSQL = strSQL & " FROM	SYS_EXITCLEARANCEHANDLER A "
      strSQL = strSQL & " WHERE	Code =@ExitClearanceHandlerHR AND A.Company_Code=@CompanyCode "
      strSQL = strSQL & "     AND  (SELECT COUNT(*) FROM User_Group WHERE Group_Code = @HRGroup AND User_ID  =@UserID)>0 "
      strSQL = strSQL & "     AND A.Culture_Code = @culture_code "
      strSQL = strSQL & " UNION  "
      strSQL = strSQL & " SELECT	A.Code, A.Description  "
      strSQL = strSQL & " FROM	SYS_EXITCLEARANCEHANDLER A "
      strSQL = strSQL & " WHERE	Code =@ExitClearanceHandlerSupervisor AND A.Company_Code=@CompanyCode "
      strSQL = strSQL & "     AND  (SELECT COUNT(*) FROM User_Group WHERE Group_Code = @AllModules AND User_ID  =@UserID)>0 "
      strSQL = strSQL & "     AND A.Culture_Code = @culture_code "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@CompanyCode", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@UserID", rStrUserID)
      sqlCmd.Parameters.AddWithValue("@ActiveStatus", GeneralManager.GetStatusActive)
      sqlCmd.Parameters.AddWithValue("@ExitClearanceHandlerSupervisor", GeneralManager.GetExitClearanceHandlerSupervisor)
      sqlCmd.Parameters.AddWithValue("@ExitClearanceHandlerHR", GeneralManager.GetExitClearanceHandlerHR)
      sqlCmd.Parameters.AddWithValue("@AllModules", GeneralManager.GetGroupAllModules)
      sqlCmd.Parameters.AddWithValue("@HRGroup", GeneralManager.GetGroupHR)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)


    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUserList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function


  Public Shared Function IsExitClearanceChecklistUsed(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Boolean

    Dim objMaster As ExitClearanceDetail = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim blnFlag As Boolean = False

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------

      strSQL = ""
      strSQL = strSQL & " SELECT A.ExitClearance_SysNo "
      strSQL = strSQL & " FROM ExitClearance_Detail A "
      strSQL = strSQL & "   JOIN ExitClearance_Remark C ON A.ExitClearance_SysNo =C.ExitClearance_SysNo "
      strSQL = strSQL & "   JOIN  dbo.Master_ExitClearanceChecklist B ON C.ExitClearanceHandler_Code  =B.ExitClearanceHandler_Code and B.Code =A.ExitClearanceChecklist_Code "
      strSQL = strSQL & " WHERE ExitClearanceChecklist_Code = @code  "
      strSQL = strSQL & "      AND C.Status  ='Y' "
      strSQL = strSQL & "      AND A.Company_Code =@company_code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        blnFlag = True

      Else
        blnFlag = False
      End If
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMaster"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return blnFlag

  End Function

#End Region

End Class
