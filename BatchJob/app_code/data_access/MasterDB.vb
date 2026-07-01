Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class MasterDB

#Region "Private Functions"

  Private Shared Function GetMasterTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "Code"
        Return "a.Code"
      Case "Code DESC"
        Return "a.Code Desc"
      Case "Description DESC"
        Return "a.Description Desc"
      Case "Status_Desc"
        Return "b.Description"
      Case "Status_Desc DESC"
        Return "b.Description Desc"
      Case "Sequence"
        Return "a.Sequence"
      Case "Sequence DESC"
        Return "a.Sequence Desc"
      Case Else 'Description
        Return "a.Description"
    End Select

  End Function

  Private Shared Function InsertUpdateStandard(ByVal rObjMaster As Master) As String

    Dim strSQL As String = ""

    If (rObjMaster.Action = "INSERT") Then 'INSERT
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Insert Into " & MasterManager.GetMasterObjectProperty(rObjMaster.Source_Table).SQL_Table & " ( "
      strSQL = strSQL & "  Company_Code, "
      strSQL = strSQL & "  Code, "
      strSQL = strSQL & "  Description, "
      strSQL = strSQL & "  Description_Local, "
      strSQL = strSQL & IIf(rObjMaster.Common1_TextBox_Flag = "Y", " " & rObjMaster.Common1_TextBox_Field & ", ", "")
      strSQL = strSQL & IIf(rObjMaster.Common1_DropDown_Code_Flag = "Y", " " & rObjMaster.Common1_DropDown_Code_Field & ", ", "")
      strSQL = strSQL & IIf(rObjMaster.Common1_DateTime_Flag = "Y", " " & rObjMaster.Common1_DateTime_Field & ", ", "")
      strSQL = strSQL & IIf(rObjMaster.Common2_TextBox_Flag = "Y", " " & rObjMaster.Common2_TextBox_Field & ", ", "")
      strSQL = strSQL & IIf(rObjMaster.Common2_DropDown_Code_Flag = "Y", " " & rObjMaster.Common2_DropDown_Code_Field & ", ", "")
      strSQL = strSQL & IIf(rObjMaster.Common2_DateTime_Flag = "Y", " " & rObjMaster.Common2_DateTime_Field & ", ", "")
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
      strSQL = strSQL & IIf(rObjMaster.Common1_TextBox_Flag = "Y", " @Common1_textbox, ", "")
      strSQL = strSQL & IIf(rObjMaster.Common1_DropDown_Code_Flag = "Y", " @Common1_dropdown_code, ", "")
      strSQL = strSQL & IIf(rObjMaster.Common1_DateTime_Flag = "Y", " @Common1_datetime, ", "")
      strSQL = strSQL & IIf(rObjMaster.Common2_TextBox_Flag = "Y", " @Common2_textbox, ", "")
      strSQL = strSQL & IIf(rObjMaster.Common2_DropDown_Code_Flag = "Y", " @Common2_dropdown_code, ", "")
      strSQL = strSQL & IIf(rObjMaster.Common2_DateTime_Flag = "Y", " @Common2_datetime, ", "")
      strSQL = strSQL & "  ( Select IsNull(Max(Sequence) + 1, 1) "
      strSQL = strSQL & "    From   " & MasterManager.GetMasterObjectProperty(rObjMaster.Source_Table).SQL_Table & " "
      strSQL = strSQL & "    Where  Company_Code = @company_code "
      strSQL = strSQL & "  ), "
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
      strSQL = strSQL & "Update " & MasterManager.GetMasterObjectProperty(rObjMaster.Source_Table).SQL_Table & " "
      strSQL = strSQL & "Set    Description       = @description, "
      strSQL = strSQL & "       Description_Local = @description_local, "
      strSQL = strSQL & IIf(rObjMaster.Common1_TextBox_Flag = "Y", " " & rObjMaster.Common1_TextBox_Field & " = @Common1_textbox, ", "")
      strSQL = strSQL & IIf(rObjMaster.Common1_DropDown_Code_Flag = "Y", " " & rObjMaster.Common1_DropDown_Code_Field & " = @Common1_dropdown_code, ", "")
      strSQL = strSQL & IIf(rObjMaster.Common1_DateTime_Flag = "Y", " " & rObjMaster.Common1_DateTime_Field & " = @Common1_datetime, ", "")
      strSQL = strSQL & IIf(rObjMaster.Common2_TextBox_Flag = "Y", " " & rObjMaster.Common2_TextBox_Field & " = @Common2_textbox, ", "")
      strSQL = strSQL & IIf(rObjMaster.Common2_DropDown_Code_Flag = "Y", " " & rObjMaster.Common2_DropDown_Code_Field & " = @Common2_dropdown_code, ", "")
      strSQL = strSQL & IIf(rObjMaster.Common2_DateTime_Flag = "Y", " " & rObjMaster.Common2_DateTime_Field & " = @Common2_datetime, ", "")
      strSQL = strSQL & "       Sequence          = @sequence, "
      strSQL = strSQL & "       Status            = @status, "
      strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
      strSQL = strSQL & "       LastUpdated_Date  = getdate() "
      strSQL = strSQL & "Where  Company_Code      = @company_code and "
      strSQL = strSQL & "       Code              = @code "
      '------------------------------------------------------------------------------------------------
    End If

    Return strSQL

  End Function

#End Region

#Region "Public Functions"

  Public Shared Function GetMasters(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Master) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As Master
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstMaster As List(Of Master) = New List(Of Master)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.Company_Code, a.Code, a.Description, a.Sequence, "
      strSQL = strSQL & "       a.Status, b.Description as xStatusDesc "
      strSQL = strSQL & "From   " & MasterManager.GetMasterObjectProperty(rStrSourceTable).SQL_Table & " as a "
      strSQL = strSQL & "         Left Join SYS_MasterStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Code like @code) and "
      strSQL = strSQL & "       (a.Description like @description) and "
      strSQL = strSQL & "       (a.Status = @status or @status is null) "
      strSQL = strSQL & "Order  By " & MasterDB.GetMasterTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", "%" & rStrCode & "%")
      sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMaster = New Master(HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Code"))))
        objMaster.Description = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Description")))
        objMaster.Company_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Company_Code")))
        objMaster.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        objMaster.Status = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Status")))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
          objMaster.Status_Desc = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Status")))
        Else
          objMaster.Status_Desc = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc")))
        End If

        objMaster.Source_Table = rStrSourceTable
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

  Public Shared Function GetMaster(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As Master

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As Master = Nothing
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
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   " & MasterManager.GetMasterObjectProperty(rStrSourceTable).SQL_Table & " "
      strSQL = strSQL & "Where  (Company_Code = @company_code) and "
      strSQL = strSQL & "       (Code = @code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMaster = New Master(sqlReader.GetString(sqlReader.GetOrdinal("Code")))
        '--- Standard
        objMaster.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objMaster.Description_Local = sqlReader.GetString(sqlReader.GetOrdinal("Description_Local"))
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        objMaster.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objMaster.Section_ID = MasterManager.GetMasterObjectProperty(rStrSourceTable).Section_ID
        objMaster.Source_Table = rStrSourceTable
        '--- Exceptional Starts Here
        If (MasterManager.GetMasterObjectProperty(rStrSourceTable).Common1_TextBox_Flag = "Y") Then
          objMaster.Common1_TextBox = sqlReader.GetString(sqlReader.GetOrdinal(MasterManager.GetMasterObjectProperty(rStrSourceTable).Common1_TextBox_Field))
        End If
        If (MasterManager.GetMasterObjectProperty(rStrSourceTable).Common1_DropDown_Code_Flag = "Y") Then
          objMaster.Common1_DropDown_Code = sqlReader.GetString(sqlReader.GetOrdinal(MasterManager.GetMasterObjectProperty(rStrSourceTable).Common1_DropDown_Code_Field))
        End If
        If (MasterManager.GetMasterObjectProperty(rStrSourceTable).Common1_DateTime_Flag = "Y") Then
          If (sqlReader.GetValue(sqlReader.GetOrdinal(MasterManager.GetMasterObjectProperty(rStrSourceTable).Common1_DateTime_Field)).Equals(DBNull.Value)) Then
            objMaster.Common1_DateTime = ""
          Else
            objMaster.Common1_DateTime = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal(MasterManager.GetMasterObjectProperty(rStrSourceTable).Common1_DateTime_Field)), GeneralManager.GetDateTimeFullFormatConfig)
          End If
        End If
        If (MasterManager.GetMasterObjectProperty(rStrSourceTable).Common2_TextBox_Flag = "Y") Then
          objMaster.Common2_TextBox = sqlReader.GetString(sqlReader.GetOrdinal(MasterManager.GetMasterObjectProperty(rStrSourceTable).Common2_TextBox_Field))
        End If
        If (MasterManager.GetMasterObjectProperty(rStrSourceTable).Common2_DropDown_Code_Flag = "Y") Then
          objMaster.Common2_DropDown_Code = sqlReader.GetString(sqlReader.GetOrdinal(MasterManager.GetMasterObjectProperty(rStrSourceTable).Common2_DropDown_Code_Field))
        End If
        If (MasterManager.GetMasterObjectProperty(rStrSourceTable).Common2_DateTime_Flag = "Y") Then
          If (sqlReader.GetValue(sqlReader.GetOrdinal(MasterManager.GetMasterObjectProperty(rStrSourceTable).Common2_DateTime_Field)).Equals(DBNull.Value)) Then
            objMaster.Common2_DateTime = ""
          Else
            objMaster.Common2_DateTime = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal(MasterManager.GetMasterObjectProperty(rStrSourceTable).Common2_DateTime_Field)), GeneralManager.GetDateTimeFullFormatConfig)
          End If
        End If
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

  Public Shared Function GetMasterCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As Master

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master audit information.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As Master = Nothing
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
      strSQL = strSQL & "From   " & MasterManager.GetMasterObjectProperty(rStrSourceTable).SQL_Table & " as a "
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
        objMaster = New Master()
        objMaster.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objMaster.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
        objMaster.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objMaster.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))
        objMaster.Source_Table = rStrSourceTable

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

  Public Shared Sub InsertUpdateMaster(ByVal rObjMaster As Master, ByRef rObjMessage As MessageObject)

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

      sqlCmd.CommandText = MasterDB.InsertUpdateStandard(rObjMaster)

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.Code)
      sqlCmd.Parameters.AddWithValue("@description", rObjMaster.Description)
      sqlCmd.Parameters.AddWithValue("@description_local", rObjMaster.Description_Local)
      sqlCmd.Parameters.AddWithValue("@Common1_textbox", rObjMaster.Common1_TextBox)
      sqlCmd.Parameters.AddWithValue("@Common1_textbox_field", rObjMaster.Common1_TextBox_Field)
      sqlCmd.Parameters.AddWithValue("@Common1_dropdown_code", rObjMaster.Common1_DropDown_Code)
      sqlCmd.Parameters.AddWithValue("@Common1_dropdown_field", rObjMaster.Common1_DropDown_Code_Field)
      sqlCmd.Parameters.AddWithValue("@Common1_datetime", IIf(rObjMaster.Common1_DateTime = "", DBNull.Value, rObjMaster.Common1_DateTime))
      sqlCmd.Parameters.AddWithValue("@Common1_datetime_field", rObjMaster.Common1_DateTime_Field)
      sqlCmd.Parameters.AddWithValue("@Common2_textbox", rObjMaster.Common2_TextBox)
      sqlCmd.Parameters.AddWithValue("@Common2_textbox_field", rObjMaster.Common2_TextBox_Field)
      sqlCmd.Parameters.AddWithValue("@Common2_dropdown_code", rObjMaster.Common2_DropDown_Code)
      sqlCmd.Parameters.AddWithValue("@Common2_dropdown_field", rObjMaster.Common2_DropDown_Code_Field)
      sqlCmd.Parameters.AddWithValue("@Common2_datetime", IIf(rObjMaster.Common2_DateTime = "", DBNull.Value, rObjMaster.Common2_DateTime))
      sqlCmd.Parameters.AddWithValue("@Common2_datetime_field", rObjMaster.Common2_DateTime_Field)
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

  Public Shared Sub DeleteMaster(ByVal rObjMaster As Master, ByRef rObjMessage As MessageObject)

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

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete From " & MasterManager.GetMasterObjectProperty(rObjMaster.Source_Table).SQL_Table & " "
      strSQL = strSQL & "Where  Company_Code = @company_code and "
      strSQL = strSQL & "       Code         = @code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.Code)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingMaster"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Function GetMasterList(ByVal rStrCompanyCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list information.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   " & MasterManager.GetMasterObjectProperty(rStrSourceTable).SQL_Table & " "
      strSQL = strSQL & "Where  Company_Code = @company_code "
      strSQL = strSQL & "Order  By Sequence "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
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

  Public Shared Function GetMasterListActive(ByVal rStrCompanyCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list information.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   " & MasterManager.GetMasterObjectProperty(rStrSourceTable).SQL_Table & " "
      strSQL = strSQL & "Where  Company_Code = @company_code "
      strSQL = strSQL & "       AND Status = 'A' "
      strSQL = strSQL & "Order  By Description "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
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

  Public Shared Function GetMasterListByParameter(ByVal rStrCompanyCode As String, ByVal rStrSourceTable As String, ByVal rStrStatus As String, ByVal rStrParameterField As String, ByVal rStrParameterValue As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list information by parameter                      
    '-----------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   " & MasterManager.GetMasterObjectProperty(rStrSourceTable).SQL_Table & " "
      strSQL = strSQL & "Where  Company_Code = @company_code and "
      strSQL = strSQL & "       (" & rStrParameterField & " = @parameter or @parameter is null) and "
      strSQL = strSQL & "       (Status = @status or @status is null) "
      strSQL = strSQL & "Order  By Sequence "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@parameter", IIf(rStrParameterValue = "", DBNull.Value, rStrParameterValue))
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMasterListByParameter"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function

  Public Shared Function GetSYS_AccessControlList(ByVal rStrCompanyCode As String, ByVal rStrObjectDesc As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list information.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select Code, Description "
      strSQL = strSQL & "From   SYS_AccessControlObject "
      strSQL = strSQL & "Where  Description like @object_desc "
      strSQL = strSQL & "Union "
      strSQL = strSQL & "Select Menu_ID as Code, 'Menu - ' + Description as Description "
      strSQL = strSQL & "From   Menu_Head "
      strSQL = strSQL & "Where  'Menu - ' + Description like @object_desc and "
      strSQL = strSQL & "       Company_Code = @company_code "
      If rStrSort <> "" Or rStrSort <> String.Empty Then
        strSQL = strSQL & "Order  By " & rStrSort
      End If
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@object_desc", "%" & rStrObjectDesc & "%")

      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingSysAccessControlList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function

  Public Shared Function GetSYS_UserHeadStatus(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Master

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As Master = Nothing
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
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   SYS_UserHeadStatus "
      strSQL = strSQL & "Where  (Company_Code = @company_code) and "
      strSQL = strSQL & "       (Code = @code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMaster = New Master(sqlReader.GetString(sqlReader.GetOrdinal("Code")))
        '--- Standard
        objMaster.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objMaster.Description_Local = sqlReader.GetString(sqlReader.GetOrdinal("Description_Local"))
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))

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

#End Region

End Class
