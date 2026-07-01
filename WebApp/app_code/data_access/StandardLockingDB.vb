Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class StandardLockingDB

#Region "Private Functions"

  Private Shared Function GetLockingTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "Section_ID"
        Return "a.Section_ID"
      Case "Section_ID DESC"
        Return "a.Section_ID Desc"
      Case "Record_ID"
        Return "a.Record_ID "
      Case "Record_ID DESC"
        Return "a.Record_ID DESC"
      Case "User_ID"
        Return "a.User_ID "
      Case "User_ID DESC"
        Return "a.User_ID DESC"
      Case "User_Name"
        Return "b.User_Name "
      Case "User_Name DESC"
        Return "b.User_Name DESC"
      Case "Locked_Date DESC"
        Return "a.Locked_Date DESC"
      Case Else 'Locked_Date
        Return "a.Locked_Date"
    End Select

  End Function

#End Region

#Region "Public Functions"

  Public Shared Function GetLockings(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Locking) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds locking records.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstLocking As List(Of Locking) = New List(Of Locking)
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
      strSQL = strSQL & "Select a.Company_Code, a.Section_ID, a.Record_ID, "
      strSQL = strSQL & "       a.User_ID, a.Locked_Date, b.User_Name, c.Description as xSectionDesc "
      strSQL = strSQL & "From   Locking as a "
      strSQL = strSQL & "         Left Join User_Head as b on a.User_ID = b.User_ID "
      strSQL = strSQL & "         Left Join SYS_AccessControlSection as c on a.Section_ID = c.Code and c.Culture_Code = @culture_code "
      strSQL = strSQL & "Where  (a.Company_Code =  @company_code) and "
      strSQL = strSQL & "       (a.Section_ID like @section_id) and "
      strSQL = strSQL & "       (a.Record_ID  like @record_id) and "
      strSQL = strSQL & "       (a.User_ID    like @user_id) and "
      strSQL = strSQL & "       (b.User_Name  like @user_name) "
      strSQL = strSQL & "Order  By " & StandardLockingDB.GetLockingTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@section_id", "%" & rStrSectionID & "%")
      sqlCmd.Parameters.AddWithValue("@record_id", "%" & rStrRecordID & "%")
      sqlCmd.Parameters.AddWithValue("@user_id", "%" & rStrUserID & "%")
      sqlCmd.Parameters.AddWithValue("@user_name", "%" & rStrUserName & "%")
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objLocking = New Locking()
        objLocking.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objLocking.Section_ID = sqlReader.GetString(sqlReader.GetOrdinal("Section_ID"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xSectionDesc")).Equals(DBNull.Value)) Then
          objLocking.Section_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Section_ID"))
        Else
          objLocking.Section_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xSectionDesc"))
        End If

        objLocking.Record_ID = sqlReader.GetString(sqlReader.GetOrdinal("Record_ID"))
        objLocking.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        objLocking.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
        objLocking.Locked_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Locked_Date"))
        lstLocking.Add(objLocking)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingLocks"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstLocking

  End Function

  Public Shared Function GetLocking(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByRef rObjMessage As MessageObject) As Locking

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns locked-record information.                                ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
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
      strSQL = strSQL & "Select a.Company_Code, a.Section_ID, a.Record_ID, "
      strSQL = strSQL & "       a.User_ID, a.Locked_Date, b.User_Name "
      strSQL = strSQL & "From   Locking as a Left Join "
      strSQL = strSQL & "         User_Head as b on a.User_ID = b.User_ID "
      strSQL = strSQL & "Where  a.Company_Code = @company_code and "
      strSQL = strSQL & "       a.Section_ID   = @section_id and "
      strSQL = strSQL & "       a.Record_ID    = @record_id "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@section_id", rStrSectionID)
      sqlCmd.Parameters.AddWithValue("@record_id", rStrRecordID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objLocking = New Locking()
        objLocking.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objLocking.Section_ID = sqlReader.GetString(sqlReader.GetOrdinal("Section_ID"))
        objLocking.Record_ID = sqlReader.GetString(sqlReader.GetOrdinal("Record_ID"))
        objLocking.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("User_Name")).Equals(DBNull.Value)) Then
          objLocking.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        Else
          objLocking.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
        End If
        objLocking.Locked_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Locked_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        'objLocking.Locked_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Locked_Date"))
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingLock"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objLocking

  End Function

  Public Shared Sub InsertUpdateLocking(ByVal rStrSystemCode As String, ByVal rObjLocking As Locking, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section insert/update locked-record information.                         ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      Select Case rObjLocking.Action
        Case "INSERT"
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "Insert Into Locking ( "
          'strSQL = strSQL & "  Unikey, "
          strSQL = strSQL & "  Company_Code, "
          strSQL = strSQL & "  Section_ID, "
          strSQL = strSQL & "  Record_ID, "
          strSQL = strSQL & "  User_ID, "
          strSQL = strSQL & "  Locked_Date) "
          strSQL = strSQL & "Values ( "
          'strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From Locking), "
          strSQL = strSQL & "  @company_code, "
          strSQL = strSQL & "  @section_id, "
          strSQL = strSQL & "  @record_id, "
          strSQL = strSQL & "  @user_id, "
          strSQL = strSQL & "  GetDate() "
          strSQL = strSQL & ") "
          '------------------------------------------------------------------------------------------------
        Case "UPDATE"
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "Update Locking "
          strSQL = strSQL & "Set    Locked_Date   = DateAdd(ss, @extension_second, Locked_Date) "
          strSQL = strSQL & "Where  Company_Code  = @company_code and "
          strSQL = strSQL & "       Section_ID    = @section_id and "
          strSQL = strSQL & "       Record_ID     = @record_id and "
          strSQL = strSQL & "       User_ID       = @user_id "
          '------------------------------------------------------------------------------------------------
        Case "REACTIVATE"
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "Update Locking "
          strSQL = strSQL & "Set    Locked_Date   = GetDate() "
          strSQL = strSQL & "Where  Company_Code  = @company_code and "
          strSQL = strSQL & "       Section_ID    = @section_id and "
          strSQL = strSQL & "       Record_ID     = @record_id and "
          strSQL = strSQL & "       User_ID       = @user_id "
          '------------------------------------------------------------------------------------------------
      End Select

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjLocking.Company_Code)
      sqlCmd.Parameters.AddWithValue("@section_id", rObjLocking.Section_ID)
      sqlCmd.Parameters.AddWithValue("@record_id", rObjLocking.Record_ID)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjLocking.User_ID)
      sqlCmd.Parameters.AddWithValue("@extension_second", rObjLocking.Extension_Second)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "InsertingUpdatingLock"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteLockingRegardlessUser(ByVal rStrSystemCode As String, ByVal rObjLocking As Locking, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section delete/release locked-record information regardless user.        ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete From Locking "
      strSQL = strSQL & "Where  Company_Code  = @company_code and "
      strSQL = strSQL & "       Section_ID    = @section_id and "
      strSQL = strSQL & "       Record_ID     = @record_id "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjLocking.Company_Code)
      sqlCmd.Parameters.AddWithValue("@section_id", rObjLocking.Section_ID)
      sqlCmd.Parameters.AddWithValue("@record_id", rObjLocking.Record_ID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingLock"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteLockingSpecificUser(ByVal rStrSystemCode As String, ByVal rObjLocking As Locking, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section delete/release locked-record information on specific user.       ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete From Locking "
      strSQL = strSQL & "Where  Company_Code  = @company_code and "
      strSQL = strSQL & "       Section_ID    = @section_id and "
      strSQL = strSQL & "       Record_ID     = @record_id and "
      strSQL = strSQL & "       User_ID       = @user_id "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjLocking.Company_Code)
      sqlCmd.Parameters.AddWithValue("@section_id", rObjLocking.Section_ID)
      sqlCmd.Parameters.AddWithValue("@record_id", rObjLocking.Record_ID)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjLocking.User_ID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeleteLockSpecificUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteExpiredLockings(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section delete all locks that have expired.                              ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete From Locking "
      strSQL = strSQL & "Where  Locked_Date < "
      strSQL = strSQL & "DATEADD(second, -@lock_period, getdate())"
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@lock_period", GeneralManager.GetLockPeriodSecondConfig)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeleteExpiredLock"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

#End Region

End Class
