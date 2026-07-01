Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class FPSDB
  Inherits BaseUserDB

#Region "Private Functions"

  Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "user_id"
        Return "a.UserID"
      Case "user_id desc"
        Return "a.UserID DESC"
      Case "user_name"
        Return "a.DisplayName"
      Case "user_name desc"
        Return "a.DisplayName DESC"
      Case "email"
        Return "a.EmailAddress"
      Case "email desc"
        Return "a.EmailAddress DESC"
      Case "status"
        Return "a.Status"
      Case "status desc"
        Return "a.Status DESC"
      Case "department"
        Return "a.Department"
      Case "department desc"
        Return "a.Department DESC"
      Case Else
        Return "a.DisplayName"
    End Select

  End Function

#End Region

#Region "Public Functions"

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrDepartment As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of FPS) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind servers records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objFPS As FPS
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstFPS As List(Of FPS) = New List(Of FPS)
        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
        If GeneralManager.GetFilterData = 1 Then
            lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", "", rObjMessage, "")
        End If

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   UserAccount" & rStrSourceTableType & " as a "
            strSQL = strSQL & "Where  (a.UserID = @user_id or @user_id is null) and "
            strSQL = strSQL & "       (a.DisplayName like @user_name or @user_name is null) and "
            strSQL = strSQL & "       (a.EmailAddress like @email or @email is null) and "
            strSQL = strSQL & "       (a.Department like @department or @department is null) and "

            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                strSQL = strSQL & "  (a.Emp_ID in ( "
                For i = 0 To lstEmployeeMaster.Count - 1
                    If i <> 0 Then
                        strSQL = strSQL & ","
                    End If
                    strSQL = strSQL & " @emp_id" & i.ToString & " "
                Next
                strSQL = strSQL & "   )) and "
            End If

            strSQL = strSQL & "       (a.Status = @status or @status is null) "
            strSQL = strSQL & "Order  By " & FPSDB.GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
            sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
            sqlCmd.Parameters.AddWithValue("@email", IIf(rStrEmail = "", DBNull.Value, "%" & rStrEmail & "%"))
            sqlCmd.Parameters.AddWithValue("@department", IIf(rStrDepartment = "", DBNull.Value, "%" & rStrDepartment & "%"))
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))

            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                For i = 0 To lstEmployeeMaster.Count - 1
                    sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
                Next
            End If

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objFPS = New FPS()
                objFPS.System_Code = rStrSystemCode
                objFPS.System_Description = objSystemAccess.System_Description
                objFPS.System_CompanyName = objSystemAccess.System_CompanyName
                objFPS.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DisplayName")).Equals(DBNull.Value)) Then
                    objFPS.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("DisplayName"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Department")).Equals(DBNull.Value)) Then
                    objFPS.Department = sqlReader.GetString(sqlReader.GetOrdinal("Department"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmailAddress")).Equals(DBNull.Value)) Then
                    objFPS.Email = sqlReader.GetString(sqlReader.GetOrdinal("EmailAddress"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objFPS.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objFPS.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Vessel")).Equals(DBNull.Value)) Then
                    objFPS.Vessel = sqlReader.GetInt32(sqlReader.GetOrdinal("Vessel"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Shipment_Supplier")).Equals(DBNull.Value)) Then
                    objFPS.Shipment_Supplier = sqlReader.GetInt32(sqlReader.GetOrdinal("Shipment_Supplier"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Shipment_Import_Export")).Equals(DBNull.Value)) Then
                    objFPS.Shipment_Import_Export = sqlReader.GetInt32(sqlReader.GetOrdinal("Shipment_Import_Export"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Provisional_Invoice")).Equals(DBNull.Value)) Then
                    objFPS.Provisional_Invoice = sqlReader.GetInt32(sqlReader.GetOrdinal("Provisional_Invoice"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Final_Invoice")).Equals(DBNull.Value)) Then
                    objFPS.Final_Invoice = sqlReader.GetInt32(sqlReader.GetOrdinal("Final_Invoice"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("TR_Details")).Equals(DBNull.Value)) Then
                    objFPS.TR_Details = sqlReader.GetInt32(sqlReader.GetOrdinal("TR_Details"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("TR_Redemption")).Equals(DBNull.Value)) Then
                    objFPS.TR_Redemption = sqlReader.GetInt32(sqlReader.GetOrdinal("TR_Redemption"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Export_Settlement")).Equals(DBNull.Value)) Then
                    objFPS.Export_Settlement = sqlReader.GetInt32(sqlReader.GetOrdinal("Export_Settlement"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Broker_Settlement")).Equals(DBNull.Value)) Then
                    objFPS.Broker_Settlement = sqlReader.GetInt32(sqlReader.GetOrdinal("Broker_Settlement"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reverse_TR")).Equals(DBNull.Value)) Then
                    objFPS.Reverse_TR = sqlReader.GetInt32(sqlReader.GetOrdinal("Reverse_TR"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Master")).Equals(DBNull.Value)) Then
                    objFPS.Bank_Master = sqlReader.GetInt32(sqlReader.GetOrdinal("Bank_Master"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("GoldHill")).Equals(DBNull.Value)) Then
                    objFPS.Gold_Hill = sqlReader.GetInt32(sqlReader.GetOrdinal("GoldHill"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserAccount")).Equals(DBNull.Value)) Then
                    objFPS.User_Account = sqlReader.GetInt32(sqlReader.GetOrdinal("UserAccount"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Shipment_Report")).Equals(DBNull.Value)) Then
                    objFPS.Shipment_Schedule = sqlReader.GetInt32(sqlReader.GetOrdinal("Shipment_Report"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Shipment_Report_3_Columns")).Equals(DBNull.Value)) Then
                    objFPS.Shipment_Schedule_3_Columns = sqlReader.GetInt32(sqlReader.GetOrdinal("Shipment_Report_3_Columns"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Outstanding_Receivable_Report")).Equals(DBNull.Value)) Then
                    objFPS.Outstanding_Receivable_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Outstanding_Receivable_Report"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Outstanding_Payable_Report")).Equals(DBNull.Value)) Then
                    objFPS.Outstanding_Payable_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Outstanding_Payable_Report"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ICOF_Position_Report")).Equals(DBNull.Value)) Then
                    objFPS.ICOF_Position_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("ICOF_Position_Report"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Loan_Position_Report")).Equals(DBNull.Value)) Then
                    objFPS.Loan_Position_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Loan_Position_Report"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Monthly_Shipment_PL")).Equals(DBNull.Value)) Then
                    objFPS.Monthly_Shipment_PL = sqlReader.GetInt32(sqlReader.GetOrdinal("Monthly_Shipment_PL"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Daily_Transaction_Report")).Equals(DBNull.Value)) Then
                    objFPS.Daily_Transaction_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Daily_Transaction_Report"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Purchases_Report")).Equals(DBNull.Value)) Then
                    objFPS.Purchases_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Purchases_Report"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Monthly_Export_Report")).Equals(DBNull.Value)) Then
                    objFPS.Monthly_Export_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Monthly_Export_Report"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LC_Nego_Bank_Report")).Equals(DBNull.Value)) Then
                    objFPS.LC_Nego_Bank_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("LC_Nego_Bank_Report"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ClaimBill_Edit")).Equals(DBNull.Value)) Then
                    objFPS.Claim_Bill_Edit = sqlReader.GetInt32(sqlReader.GetOrdinal("ClaimBill_Edit"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ClaimBill_Verify")).Equals(DBNull.Value)) Then
                    objFPS.Claim_Bill_Verify = sqlReader.GetInt32(sqlReader.GetOrdinal("ClaimBill_Verify"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Budgeted_Freight_Report")).Equals(DBNull.Value)) Then
                    objFPS.Budgeted_Freight_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Budgeted_Freight_Report"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Insurance_Report")).Equals(DBNull.Value)) Then
                    objFPS.Insurance_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Insurance_Report"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Short_Weight_Claim_Report")).Equals(DBNull.Value)) Then
                    objFPS.Short_Weight_Claim_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Short_Weight_Claim_Report"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Import_Supplier")).Equals(DBNull.Value)) Then
                    objFPS.Import_Supplier = sqlReader.GetInt32(sqlReader.GetOrdinal("Import_Supplier"))
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objFPS.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objFPS.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If
                If objSystemAccess.System_Description.Contains("Other") = False Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("SFinance")).Equals(DBNull.Value)) Then
                        objFPS.SIKOF_Receipt = sqlReader.GetInt32(sqlReader.GetOrdinal("SFinance"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Master_Data")).Equals(DBNull.Value)) Then
                        objFPS.Master_Data = sqlReader.GetInt32(sqlReader.GetOrdinal("Master_Data"))
                    End If
                End If
                lstFPS.Add(objFPS)
            End While
            sqlReader.Close()
            Dim objMaster As Master
            For i = 0 To lstFPS.Count - 1
                objFPS = lstFPS(i)
                objMaster = MasterManager.GetSYS_UserHeadStatus(objFPS.Status_User, rObjMessage)
                objFPS.Status_User_Desc = objMaster.Description
            Next

            If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
                'Dim objApproval As Approval
                For i = 0 To lstFPS.Count - 1
                    objFPS = lstFPS(i)
                    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objFPS.User_ID, rObjMessage)
                    'objFPS.Approval_Status = objApproval.Status
                    'objFPS.Approval_Status_Desc = objApproval.Status_Desc
                    'objFPS.Approver1_Remark = ""
                    'If objApproval.Approver1_Remark <> "" Then
                    '  objFPS.Approver1_Remark = objFPS.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
                    'End If
                    'If objApproval.Approver2_Remark <> "" Then
                    '  objFPS.Approver1_Remark = objFPS.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
                    'End If
                    objFPS.Source_Table_Type = GeneralManager.GetTemporaryTable
                Next
            End If
        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUsers"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstFPS

    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As FPS 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objFPS As FPS = New FPS()
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader

    Dim strSQL As String = ""
    Dim i As Integer = 0
    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   UserAccount" & rStrSourceTableType & " "
      strSQL = strSQL & "Where  (UserID = @user_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objFPS = New FPS()
        objFPS.System_Code = rStrSystemCode
        objFPS.System_Description = objSystemAccess.System_Description
        objFPS.System_CompanyName = objSystemAccess.System_CompanyName
        objFPS.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserID"))
        objFPS.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password")).Trim
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DisplayName")).Equals(DBNull.Value)) Then
          objFPS.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("DisplayName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Department")).Equals(DBNull.Value)) Then
          objFPS.Department = sqlReader.GetString(sqlReader.GetOrdinal("Department"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmailAddress")).Equals(DBNull.Value)) Then
          objFPS.Email = sqlReader.GetString(sqlReader.GetOrdinal("EmailAddress"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
          objFPS.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
          objFPS.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Vessel")).Equals(DBNull.Value)) Then
          objFPS.Vessel = sqlReader.GetInt32(sqlReader.GetOrdinal("Vessel"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Shipment_Supplier")).Equals(DBNull.Value)) Then
          objFPS.Shipment_Supplier = sqlReader.GetInt32(sqlReader.GetOrdinal("Shipment_Supplier"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Shipment_Import_Export")).Equals(DBNull.Value)) Then
          objFPS.Shipment_Import_Export = sqlReader.GetInt32(sqlReader.GetOrdinal("Shipment_Import_Export"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Provisional_Invoice")).Equals(DBNull.Value)) Then
          objFPS.Provisional_Invoice = sqlReader.GetInt32(sqlReader.GetOrdinal("Provisional_Invoice"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Final_Invoice")).Equals(DBNull.Value)) Then
          objFPS.Final_Invoice = sqlReader.GetInt32(sqlReader.GetOrdinal("Final_Invoice"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("TR_Details")).Equals(DBNull.Value)) Then
          objFPS.TR_Details = sqlReader.GetInt32(sqlReader.GetOrdinal("TR_Details"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("TR_Redemption")).Equals(DBNull.Value)) Then
          objFPS.TR_Redemption = sqlReader.GetInt32(sqlReader.GetOrdinal("TR_Redemption"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Export_Settlement")).Equals(DBNull.Value)) Then
          objFPS.Export_Settlement = sqlReader.GetInt32(sqlReader.GetOrdinal("Export_Settlement"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Broker_Settlement")).Equals(DBNull.Value)) Then
          objFPS.Broker_Settlement = sqlReader.GetInt32(sqlReader.GetOrdinal("Broker_Settlement"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reverse_TR")).Equals(DBNull.Value)) Then
          objFPS.Reverse_TR = sqlReader.GetInt32(sqlReader.GetOrdinal("Reverse_TR"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Master")).Equals(DBNull.Value)) Then
          objFPS.Bank_Master = sqlReader.GetInt32(sqlReader.GetOrdinal("Bank_Master"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("GoldHill")).Equals(DBNull.Value)) Then
          objFPS.Gold_Hill = sqlReader.GetInt32(sqlReader.GetOrdinal("GoldHill"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserAccount")).Equals(DBNull.Value)) Then
          objFPS.User_Account = sqlReader.GetInt32(sqlReader.GetOrdinal("UserAccount"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Shipment_Report")).Equals(DBNull.Value)) Then
          objFPS.Shipment_Schedule = sqlReader.GetInt32(sqlReader.GetOrdinal("Shipment_Report"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Shipment_Report_3_Columns")).Equals(DBNull.Value)) Then
          objFPS.Shipment_Schedule_3_Columns = sqlReader.GetInt32(sqlReader.GetOrdinal("Shipment_Report_3_Columns"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Outstanding_Receivable_Report")).Equals(DBNull.Value)) Then
          objFPS.Outstanding_Receivable_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Outstanding_Receivable_Report"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Outstanding_Payable_Report")).Equals(DBNull.Value)) Then
          objFPS.Outstanding_Payable_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Outstanding_Payable_Report"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ICOF_Position_Report")).Equals(DBNull.Value)) Then
          objFPS.ICOF_Position_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("ICOF_Position_Report"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Loan_Position_Report")).Equals(DBNull.Value)) Then
          objFPS.Loan_Position_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Loan_Position_Report"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Monthly_Shipment_PL")).Equals(DBNull.Value)) Then
          objFPS.Monthly_Shipment_PL = sqlReader.GetInt32(sqlReader.GetOrdinal("Monthly_Shipment_PL"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Daily_Transaction_Report")).Equals(DBNull.Value)) Then
          objFPS.Daily_Transaction_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Daily_Transaction_Report"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Purchases_Report")).Equals(DBNull.Value)) Then
          objFPS.Purchases_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Purchases_Report"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Monthly_Export_Report")).Equals(DBNull.Value)) Then
          objFPS.Monthly_Export_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Monthly_Export_Report"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LC_Nego_Bank_Report")).Equals(DBNull.Value)) Then
          objFPS.LC_Nego_Bank_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("LC_Nego_Bank_Report"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ClaimBill_Edit")).Equals(DBNull.Value)) Then
          objFPS.Claim_Bill_Edit = sqlReader.GetInt32(sqlReader.GetOrdinal("ClaimBill_Edit"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ClaimBill_Verify")).Equals(DBNull.Value)) Then
          objFPS.Claim_Bill_Verify = sqlReader.GetInt32(sqlReader.GetOrdinal("ClaimBill_Verify"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Budgeted_Freight_Report")).Equals(DBNull.Value)) Then
          objFPS.Budgeted_Freight_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Budgeted_Freight_Report"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Insurance_Report")).Equals(DBNull.Value)) Then
          objFPS.Insurance_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Insurance_Report"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Short_Weight_Claim_Report")).Equals(DBNull.Value)) Then
          objFPS.Short_Weight_Claim_Report = sqlReader.GetInt32(sqlReader.GetOrdinal("Short_Weight_Claim_Report"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Import_Supplier")).Equals(DBNull.Value)) Then
          objFPS.Import_Supplier = sqlReader.GetInt32(sqlReader.GetOrdinal("Import_Supplier"))
        End If
        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objFPS.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objFPS.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
        If objSystemAccess.System_Description.Contains("Other") = False Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("SFinance")).Equals(DBNull.Value)) Then
            objFPS.SIKOF_Receipt = sqlReader.GetInt32(sqlReader.GetOrdinal("SFinance"))
          End If
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Master_Data")).Equals(DBNull.Value)) Then
            objFPS.Master_Data = sqlReader.GetInt32(sqlReader.GetOrdinal("Master_Data"))
          End If
        End If
      End While
      sqlReader.Close()

      ApprovalManager.FillApprovalStatus(objFPS, rStrSourceTableType, rObjMessage)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objFPS

  End Function

  Public Shared Sub InsertUpdateUser(ByVal rObjFPS As FPS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjFPS.System_Code, rObjMessage)
    rObjFPS.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = 0 'GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjFPS.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into UserAccount" & rObjFPS.Source_Table_Type & " ( "
        strSQL = strSQL & "  UserID, "
        strSQL = strSQL & "  Password, "
        strSQL = strSQL & "  Department, "
        strSQL = strSQL & "  Vessel, "
        strSQL = strSQL & "  Shipment_Supplier, "
        strSQL = strSQL & "  Shipment_Import_Export, "
        strSQL = strSQL & "  Provisional_Invoice, "
        strSQL = strSQL & "  Final_Invoice, "
        strSQL = strSQL & "  TR_Details, "
        strSQL = strSQL & "  TR_Redemption, "
        strSQL = strSQL & "  Export_Settlement, "
        strSQL = strSQL & "  Broker_Settlement, "
        strSQL = strSQL & "  Reverse_TR, "
        strSQL = strSQL & "  Bank_Master, "
        strSQL = strSQL & "  Shipment_Report, "
        strSQL = strSQL & "  Shipment_Report_3_Columns, "
        strSQL = strSQL & "  Outstanding_Receivable_Report, "
        strSQL = strSQL & "  Outstanding_Payable_Report, "
        strSQL = strSQL & "  ICOF_Position_Report, "
        strSQL = strSQL & "  Loan_Position_Report, "
        strSQL = strSQL & "  Monthly_Shipment_PL, "
        strSQL = strSQL & "  Daily_Transaction_Report, "
        strSQL = strSQL & "  Purchases_Report, "
        strSQL = strSQL & "  Monthly_Export_Report, "
        strSQL = strSQL & "  LC_Nego_Bank_Report, "
        strSQL = strSQL & "  GoldHill, "
        strSQL = strSQL & "  UserAccount, "
        strSQL = strSQL & "  ClaimBill_Edit, "
        strSQL = strSQL & "  ClaimBill_Verify, "
        strSQL = strSQL & "  Budgeted_Freight_Report, "
        strSQL = strSQL & "  Insurance_Report, "
        strSQL = strSQL & "  Short_Weight_Claim_Report, "
        strSQL = strSQL & "  Import_Supplier, "
        If objSystemAccess.System_Description.Contains("Other") = False Then
          strSQL = strSQL & "  SFinance, "
          strSQL = strSQL & "  Master_Data, "
        End If
        If rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   Effective_Date, "
        End If
        strSQL = strSQL & "  EmailAddress, "
        strSQL = strSQL & "  Emp_ID, "
        strSQL = strSQL & "  DisplayName, "
        strSQL = strSQL & "  Status) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @password, "
        strSQL = strSQL & "  @department, "
        strSQL = strSQL & "  @vessel, "
        strSQL = strSQL & "  @shipment_supplier, "
        strSQL = strSQL & "  @shipment_import_export, "
        strSQL = strSQL & "  @provisional_invoice, "
        strSQL = strSQL & "  @final_invoice, "
        strSQL = strSQL & "  @tr_details, "
        strSQL = strSQL & "  @tr_redemption, "
        strSQL = strSQL & "  @export_settlement, "
        strSQL = strSQL & "  @broker_settlement, "
        strSQL = strSQL & "  @reverse_tr, "
        strSQL = strSQL & "  @bank_master, "
        strSQL = strSQL & "  @shipment_report, "
        strSQL = strSQL & "  @shipment_report_3_columns, "
        strSQL = strSQL & "  @outstanding_receivable_report, "
        strSQL = strSQL & "  @outstanding_payable_report, "
        strSQL = strSQL & "  @icof_position_report, "
        strSQL = strSQL & "  @loan_position_report, "
        strSQL = strSQL & "  @monthly_shipment_pl, "
        strSQL = strSQL & "  @daily_transaction_report, "
        strSQL = strSQL & "  @purchases_report, "
        strSQL = strSQL & "  @monthly_export_report, "
        strSQL = strSQL & "  @lc_nego_bank_report, "
        strSQL = strSQL & "  @gold_hill, "
        strSQL = strSQL & "  @user_account, "
        strSQL = strSQL & "  @claim_bill_edit, "
        strSQL = strSQL & "  @claim_bill_verify, "
        strSQL = strSQL & "  @budgeted_freight_report, "
        strSQL = strSQL & "  @insurance_report, "
        strSQL = strSQL & "  @short_weight_claim_report, "
        strSQL = strSQL & "  @import_supplier, "
        If objSystemAccess.System_Description.Contains("Other") = False Then
          strSQL = strSQL & "  @sfinance, "
          strSQL = strSQL & "  @master_data, "
        End If
        If rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @Effective_Date,"
        End If
        strSQL = strSQL & "  @email_address, "
        strSQL = strSQL & "  @emp_id, "
        strSQL = strSQL & "  @display_name, "
        strSQL = strSQL & "  @status "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update   UserAccount" & rObjFPS.Source_Table_Type & " "
        strSQL = strSQL & "Set      UserID                        = @user_id, "
        'strSQL = strSQL & "         Password                      = @password, "
        strSQL = strSQL & "         Department                    = @department, "
        strSQL = strSQL & "         Vessel                        = @vessel, "
        strSQL = strSQL & "         Shipment_Supplier             = @shipment_supplier, "
        strSQL = strSQL & "         Shipment_Import_Export        = @shipment_import_export, "
        strSQL = strSQL & "         Provisional_Invoice           = @provisional_invoice, "
        strSQL = strSQL & "         Final_Invoice                 = @final_invoice, "
        strSQL = strSQL & "         TR_Details                    = @tr_details, "
        strSQL = strSQL & "         TR_Redemption                 = @tr_redemption, "
        strSQL = strSQL & "         Export_Settlement             = @export_settlement, "
        strSQL = strSQL & "         Broker_Settlement             = @broker_settlement, "
        strSQL = strSQL & "         Reverse_TR                    = @reverse_tr, "
        strSQL = strSQL & "         Bank_Master                   = @bank_master, "
        strSQL = strSQL & "         Shipment_Report               = @shipment_report, "
        strSQL = strSQL & "         Shipment_Report_3_Columns     = @shipment_report_3_columns, "
        strSQL = strSQL & "         Outstanding_Receivable_Report = @outstanding_receivable_report, "
        strSQL = strSQL & "         Outstanding_Payable_Report    = @outstanding_payable_report, "
        strSQL = strSQL & "         ICOF_Position_Report          = @icof_position_report, "
        strSQL = strSQL & "         Loan_Position_Report          = @loan_position_report, "
        strSQL = strSQL & "         Monthly_Shipment_PL           = @monthly_shipment_pl, "
        strSQL = strSQL & "         Daily_Transaction_Report      = @daily_transaction_report, "
        strSQL = strSQL & "         Purchases_Report              = @purchases_report, "
        strSQL = strSQL & "         Monthly_Export_Report         = @monthly_export_report, "
        strSQL = strSQL & "         LC_Nego_Bank_Report           = @lc_nego_bank_report, "
        strSQL = strSQL & "         GoldHill                      = @gold_hill, "
        strSQL = strSQL & "         UserAccount                   = @user_account, "
        strSQL = strSQL & "         ClaimBill_Edit                = @claim_bill_edit, "
        strSQL = strSQL & "         ClaimBill_Verify              = @claim_bill_verify, "
        strSQL = strSQL & "         Budgeted_Freight_Report       = @budgeted_freight_report, "
        strSQL = strSQL & "         Insurance_Report              = @insurance_report, "
        strSQL = strSQL & "         Short_Weight_Claim_Report     = @short_weight_claim_report, "
        strSQL = strSQL & "         Import_Supplier               = @import_supplier, "
        If objSystemAccess.System_Description.Contains("Other") = False Then
          strSQL = strSQL & "         SFinance                    = @sfinance, "
          strSQL = strSQL & "         Master_Data                 = @master_data, "
        End If
        If rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "       Effective_Date                = @Effective_Date, "
        End If
        strSQL = strSQL & "         EmailAddress                  = @email_address, "
        strSQL = strSQL & "         Emp_ID                        = @emp_id, "
        strSQL = strSQL & "         DisplayName                   = @display_name, "
        strSQL = strSQL & "         Status                        = @status "
        strSQL = strSQL & "Where    UserID                        = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjFPS.User_ID)
      sqlCmd.Parameters.AddWithValue("@password", rObjFPS.Password)
      sqlCmd.Parameters.AddWithValue("@department", rObjFPS.Department)
      sqlCmd.Parameters.AddWithValue("@vessel", rObjFPS.Vessel)
      sqlCmd.Parameters.AddWithValue("@shipment_supplier", rObjFPS.Shipment_Supplier)
      sqlCmd.Parameters.AddWithValue("@shipment_import_export", rObjFPS.Shipment_Import_Export)
      sqlCmd.Parameters.AddWithValue("@provisional_invoice", rObjFPS.Provisional_Invoice)
      sqlCmd.Parameters.AddWithValue("@final_invoice", rObjFPS.Final_Invoice)
      sqlCmd.Parameters.AddWithValue("@tr_details", rObjFPS.TR_Details)
      sqlCmd.Parameters.AddWithValue("@tr_redemption", rObjFPS.TR_Redemption)
      sqlCmd.Parameters.AddWithValue("@export_settlement", rObjFPS.Export_Settlement)
      sqlCmd.Parameters.AddWithValue("@broker_settlement", rObjFPS.Broker_Settlement)
      sqlCmd.Parameters.AddWithValue("@reverse_tr", rObjFPS.Reverse_TR)
      sqlCmd.Parameters.AddWithValue("@bank_master", rObjFPS.Bank_Master)
      sqlCmd.Parameters.AddWithValue("@shipment_report", rObjFPS.Shipment_Schedule)
      sqlCmd.Parameters.AddWithValue("@shipment_report_3_columns", rObjFPS.Shipment_Schedule_3_Columns)
      sqlCmd.Parameters.AddWithValue("@outstanding_receivable_report", rObjFPS.Outstanding_Receivable_Report)
      sqlCmd.Parameters.AddWithValue("@outstanding_payable_report", rObjFPS.Outstanding_Payable_Report)
      sqlCmd.Parameters.AddWithValue("@icof_position_report", rObjFPS.ICOF_Position_Report)
      sqlCmd.Parameters.AddWithValue("@loan_position_report", rObjFPS.Loan_Position_Report)
      sqlCmd.Parameters.AddWithValue("@monthly_shipment_pl", rObjFPS.Monthly_Shipment_PL)
      sqlCmd.Parameters.AddWithValue("@daily_transaction_report", rObjFPS.Daily_Transaction_Report)
      sqlCmd.Parameters.AddWithValue("@purchases_report", rObjFPS.Purchases_Report)
      sqlCmd.Parameters.AddWithValue("@monthly_export_report", rObjFPS.Monthly_Export_Report)
      sqlCmd.Parameters.AddWithValue("@lc_nego_bank_report", rObjFPS.LC_Nego_Bank_Report)
      sqlCmd.Parameters.AddWithValue("@gold_hill", rObjFPS.Gold_Hill)
      sqlCmd.Parameters.AddWithValue("@user_account", rObjFPS.User_Account)
      sqlCmd.Parameters.AddWithValue("@claim_bill_edit", rObjFPS.Claim_Bill_Edit)
      sqlCmd.Parameters.AddWithValue("@claim_bill_verify", rObjFPS.Claim_Bill_Verify)
      sqlCmd.Parameters.AddWithValue("@budgeted_freight_report", rObjFPS.Budgeted_Freight_Report)
      sqlCmd.Parameters.AddWithValue("@insurance_report", rObjFPS.Insurance_Report)
      sqlCmd.Parameters.AddWithValue("@short_weight_claim_report", rObjFPS.Short_Weight_Claim_Report)
      sqlCmd.Parameters.AddWithValue("@import_supplier", rObjFPS.Import_Supplier)
      If objSystemAccess.System_Description.Contains("Other") = False Then
        sqlCmd.Parameters.AddWithValue("@sfinance", rObjFPS.SIKOF_Receipt)
        sqlCmd.Parameters.AddWithValue("@master_data", rObjFPS.Master_Data)
      End If
      sqlCmd.Parameters.AddWithValue("@email_address", rObjFPS.Email)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjFPS.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@display_name", rObjFPS.User_Name)
      sqlCmd.Parameters.AddWithValue("@status", rObjFPS.Status_User)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjFPS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjFPS.Effective_Date & " " & rObjFPS.Effective_Time))

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

      BaseUserManager.InsertUpdateApplicationUser(rObjFPS)

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordUser"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingUser"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Catch exMsg As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "InsertingUpdatingUser"
      rObjMessage.MsgType = "E"
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub UpdateEffectiveDate(ByVal rObjFPS As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    Dim strConnString As String = rStrConnString
    If String.IsNullOrEmpty(strConnString) Then strConnString = GeneralManager.GetConnectionString

    objSystemAccess = SystemAccessManager.GetServer(rObjFPS.System_Code, strConnString, rObjMessage)
    rObjFPS.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = 0 'GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL
      strSQL = ""
      strSQL = strSQL & "Update   UserAccount" & rObjFPS.Source_Table_Type & " "
      strSQL = strSQL & "Set   Effective_Date                = @Effective_Date    "
      strSQL = strSQL & "Where    Emp_ID                        = @emp_id "
      '------------------------------------------------------------------------------------------------ 
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjFPS.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjFPS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjFPS.Effective_Date & " " & rObjFPS.Effective_Time))

      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "UpdateEffectiveDate"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "UpdateEffectiveDate"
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

  Public Shared Sub UpdateUserPassword(ByVal rObjFPS As FPS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjFPS.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update


      strSQL = ""
      strSQL = strSQL & "Update UserAccount "
      strSQL = strSQL & "Set    Password       = @password "
      strSQL = strSQL & "Where  UserID         = @user_id "


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@password", rObjFPS.Password)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjFPS.User_ID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdatingUserPassword"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteUser(ByVal rObjFPS As FPS, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjFPS.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        '------------------------------------------------------------------------------------------------
        '--- Delete from temporary table
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Delete UserAccount" & rObjFPS.Source_Table_Type & " "
        strSQL = strSQL & "Where  UserID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjFPS.User_ID)
        sqlCmd.ExecuteNonQuery()

      Else
        '------------------------------------------------------------------------------------------------
        '--- delete from Actual Table (Insert to Temp Table with inactive status)
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = "if exists(select top 1 1 from UserAccount" & GeneralManager.GetTemporaryTable & " where UserID = @user_id) "
        strSQL = strSQL & "Delete from UserAccount" & GeneralManager.GetTemporaryTable & " where UserID = @user_id "
        strSQL = strSQL & "Insert Into UserAccount" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "  UserID, "
        strSQL = strSQL & "  Password, "
        strSQL = strSQL & "  Department, "
        strSQL = strSQL & "  Emp_ID, "
        strSQL = strSQL & "  Vessel, "
        strSQL = strSQL & "  Shipment_Supplier, "
        strSQL = strSQL & "  Shipment_Import_Export, "
        strSQL = strSQL & "  Provisional_Invoice, "
        strSQL = strSQL & "  Final_Invoice, "
        strSQL = strSQL & "  TR_Details, "
        strSQL = strSQL & "  TR_Redemption, "
        strSQL = strSQL & "  Export_Settlement, "
        strSQL = strSQL & "  Broker_Settlement, "
        strSQL = strSQL & "  Reverse_TR, "
        strSQL = strSQL & "  Bank_Master, "
        strSQL = strSQL & "  Shipment_Report, "
        strSQL = strSQL & "  Shipment_Report_3_Columns, "
        strSQL = strSQL & "  Outstanding_Receivable_Report, "
        strSQL = strSQL & "  Outstanding_Payable_Report, "
        strSQL = strSQL & "  ICOF_Position_Report, "
        strSQL = strSQL & "  Loan_Position_Report, "
        strSQL = strSQL & "  Monthly_Shipment_PL, "
        strSQL = strSQL & "  Daily_Transaction_Report, "
        strSQL = strSQL & "  Purchases_Report, "
        strSQL = strSQL & "  Monthly_Export_Report, "
        strSQL = strSQL & "  LC_Nego_Bank_Report, "
        strSQL = strSQL & "  GoldHill, "
        strSQL = strSQL & "  UserAccount, "
        strSQL = strSQL & "  ClaimBill_Edit, "
        strSQL = strSQL & "  ClaimBill_Verify, "
        strSQL = strSQL & "  Budgeted_Freight_Report, "
        strSQL = strSQL & "  Insurance_Report, "
        strSQL = strSQL & "  Short_Weight_Claim_Report, "
        strSQL = strSQL & "  Import_Supplier, "
        If objSystemAccess.System_Description.Contains("Other") = False Then
          strSQL = strSQL & "  SFinance, "
          strSQL = strSQL & "  Master_Data , "
        End If
        'If rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   Effective_Date, "
        'End If
        strSQL = strSQL & "  EmailAddress, "
        strSQL = strSQL & "  DisplayName, "
        strSQL = strSQL & "  Status) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @password, "
        strSQL = strSQL & "  @department, "
        strSQL = strSQL & "  @emp_id, "
        strSQL = strSQL & "  @vessel, "
        strSQL = strSQL & "  @shipment_supplier, "
        strSQL = strSQL & "  @shipment_import_export, "
        strSQL = strSQL & "  @provisional_invoice, "
        strSQL = strSQL & "  @final_invoice, "
        strSQL = strSQL & "  @tr_details, "
        strSQL = strSQL & "  @tr_redemption, "
        strSQL = strSQL & "  @export_settlement, "
        strSQL = strSQL & "  @broker_settlement, "
        strSQL = strSQL & "  @reverse_tr, "
        strSQL = strSQL & "  @bank_master, "
        strSQL = strSQL & "  @shipment_report, "
        strSQL = strSQL & "  @shipment_report_3_columns, "
        strSQL = strSQL & "  @outstanding_receivable_report, "
        strSQL = strSQL & "  @outstanding_payable_report, "
        strSQL = strSQL & "  @icof_position_report, "
        strSQL = strSQL & "  @loan_position_report, "
        strSQL = strSQL & "  @monthly_shipment_pl, "
        strSQL = strSQL & "  @daily_transaction_report, "
        strSQL = strSQL & "  @purchases_report, "
        strSQL = strSQL & "  @monthly_export_report, "
        strSQL = strSQL & "  @lc_nego_bank_report, "
        strSQL = strSQL & "  @gold_hill, "
        strSQL = strSQL & "  @user_account, "
        strSQL = strSQL & "  @claim_bill_edit, "
        strSQL = strSQL & "  @claim_bill_verify, "
        strSQL = strSQL & "  @budgeted_freight_report, "
        strSQL = strSQL & "  @insurance_report, "
        strSQL = strSQL & "  @short_weight_claim_report, "
        strSQL = strSQL & "  @import_supplier, "
        If objSystemAccess.System_Description.Contains("Other") = False Then
          strSQL = strSQL & "  @sfinance, "
          strSQL = strSQL & "  @master_data, "
        End If
        'If rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   @Effective_Date,"
        'End If
        strSQL = strSQL & "  @email_address, "
        strSQL = strSQL & "  @display_name, "
        strSQL = strSQL & "  @status "
        strSQL = strSQL & ") "

        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjFPS.User_ID)
        sqlCmd.Parameters.AddWithValue("@password", rObjFPS.Password)
        sqlCmd.Parameters.AddWithValue("@department", rObjFPS.Department)
        sqlCmd.Parameters.AddWithValue("@emp_id", rObjFPS.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@vessel", rObjFPS.Vessel)
        sqlCmd.Parameters.AddWithValue("@shipment_supplier", rObjFPS.Shipment_Supplier)
        sqlCmd.Parameters.AddWithValue("@shipment_import_export", rObjFPS.Shipment_Import_Export)
        sqlCmd.Parameters.AddWithValue("@provisional_invoice", rObjFPS.Provisional_Invoice)
        sqlCmd.Parameters.AddWithValue("@final_invoice", rObjFPS.Final_Invoice)
        sqlCmd.Parameters.AddWithValue("@tr_details", rObjFPS.TR_Details)
        sqlCmd.Parameters.AddWithValue("@tr_redemption", rObjFPS.TR_Redemption)
        sqlCmd.Parameters.AddWithValue("@export_settlement", rObjFPS.Export_Settlement)
        sqlCmd.Parameters.AddWithValue("@broker_settlement", rObjFPS.Broker_Settlement)
        sqlCmd.Parameters.AddWithValue("@reverse_tr", rObjFPS.Reverse_TR)
        sqlCmd.Parameters.AddWithValue("@bank_master", rObjFPS.Bank_Master)
        sqlCmd.Parameters.AddWithValue("@shipment_report", rObjFPS.Shipment_Schedule)
        sqlCmd.Parameters.AddWithValue("@shipment_report_3_columns", rObjFPS.Shipment_Schedule_3_Columns)
        sqlCmd.Parameters.AddWithValue("@outstanding_receivable_report", rObjFPS.Outstanding_Receivable_Report)
        sqlCmd.Parameters.AddWithValue("@outstanding_payable_report", rObjFPS.Outstanding_Payable_Report)
        sqlCmd.Parameters.AddWithValue("@icof_position_report", rObjFPS.ICOF_Position_Report)
        sqlCmd.Parameters.AddWithValue("@loan_position_report", rObjFPS.Loan_Position_Report)
        sqlCmd.Parameters.AddWithValue("@monthly_shipment_pl", rObjFPS.Monthly_Shipment_PL)
        sqlCmd.Parameters.AddWithValue("@daily_transaction_report", rObjFPS.Daily_Transaction_Report)
        sqlCmd.Parameters.AddWithValue("@purchases_report", rObjFPS.Purchases_Report)
        sqlCmd.Parameters.AddWithValue("@monthly_export_report", rObjFPS.Monthly_Export_Report)
        sqlCmd.Parameters.AddWithValue("@lc_nego_bank_report", rObjFPS.LC_Nego_Bank_Report)
        sqlCmd.Parameters.AddWithValue("@gold_hill", rObjFPS.Gold_Hill)
        sqlCmd.Parameters.AddWithValue("@user_account", rObjFPS.User_Account)
        sqlCmd.Parameters.AddWithValue("@claim_bill_edit", rObjFPS.Claim_Bill_Edit)
        sqlCmd.Parameters.AddWithValue("@claim_bill_verify", rObjFPS.Claim_Bill_Verify)
        sqlCmd.Parameters.AddWithValue("@budgeted_freight_report", rObjFPS.Budgeted_Freight_Report)
        sqlCmd.Parameters.AddWithValue("@insurance_report", rObjFPS.Insurance_Report)
        sqlCmd.Parameters.AddWithValue("@short_weight_claim_report", rObjFPS.Short_Weight_Claim_Report)
        sqlCmd.Parameters.AddWithValue("@import_supplier", rObjFPS.Import_Supplier)
        If objSystemAccess.System_Description.Contains("Other") = False Then
          sqlCmd.Parameters.AddWithValue("@sfinance", rObjFPS.SIKOF_Receipt)
          sqlCmd.Parameters.AddWithValue("@master_data", rObjFPS.Master_Data)
        End If
        sqlCmd.Parameters.AddWithValue("@email_address", rObjFPS.Email)
        sqlCmd.Parameters.AddWithValue("@display_name", rObjFPS.User_Name)
        sqlCmd.Parameters.AddWithValue("@status", rObjFPS.Status_User)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjFPS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjFPS.Effective_Date & " " & rObjFPS.Effective_Time))
        sqlCmd.ExecuteNonQuery()

       
      End If

      trnSQL.Commit()

      If rObjFPS.Source_Table_Type <> GeneralManager.GetTemporaryTable Then

      End If

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub UpdateUserStatus(ByVal rObjFPS As FPS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjFPS.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL


      '------------------------------------------------------------------------------------------------
      '--- Delete User Head
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Update UserAccount "
      strSQL = strSQL & "set    Status     = @status "
      strSQL = strSQL & "Where  UserID     = @user_id "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@status", rObjFPS.Status_User)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjFPS.User_ID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdatingUserStatus"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Function GetAccessType(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list information.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   AccessType order by AccessID desc"
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL

      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMasterList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function

  Public Shared Function GetUserListByReportingTo(ByVal rStrSystemCode As String, ByVal rStrRequesterID As String, ByRef rObjMessage As MessageObject) As DataSet 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records based on Requester.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim dtsThis As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim strSQL As String = ""
    Dim strEmployeeChecking As String = ""
    Dim i As Integer = 0
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    lstEmployee = EmployeeManager.GetEmployees("", "", "", "", "", "", "A", rStrRequesterID, "", "", "", rObjMessage, "")
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      If lstEmployee.Count > 0 Then
        For i = 0 To lstEmployee.Count - 1
          If strEmployeeChecking = "" Then
            strEmployeeChecking = "Where Emp_ID in ( "
          Else
            strEmployeeChecking = strEmployeeChecking & " , "
          End If
          strEmployeeChecking = strEmployeeChecking & " @emp_id" & i
        Next
        strEmployeeChecking = strEmployeeChecking & " )"
      End If

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select DisplayName + '(' + Emp_ID + ')' as Description, UserID as Code "
      strSQL = strSQL & "From   UserAccount as a "
      strSQL = strSQL & strEmployeeChecking & " "
      strSQL = strSQL & "Order  By " & FPSDB.GetUserTableSortBy("") & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      If lstEmployee.Count > 0 Then
        For i = 0 To lstEmployee.Count - 1
          sqlCmd.Parameters.AddWithValue("@emp_id" & i, lstEmployee(i).Employee_ID)
        Next
      End If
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
