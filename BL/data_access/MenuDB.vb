Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class MenuDB

#Region "Public Functions"

  Public Shared Function GetPopulateMenus(ByVal rStrCompanyCode As String, ByVal rStrParentID As String, ByRef rObjMessage As MessageObject) As List(Of Menu)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds sub menu information.                                      ---
    '-----------------------------------------------------------------------------------------

    Dim objMenu As Menu
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstMenu As List(Of Menu) = New List(Of Menu)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   Menu_Head "
      strSQL = strSQL & "Where  Company_Code = @company_code and "
      strSQL = strSQL & "       Parent_ID    = @parent_id and "
      strSQL = strSQL & "       Status = 'A' and "
      strSQL = strSQL & "       Culture_Code = @culture_code "
      strSQL = strSQL & "Order  By Sequence "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@parent_id", rStrParentID)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMenu = New Menu
        objMenu.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMenu.Menu_ID = sqlReader.GetString(sqlReader.GetOrdinal("Menu_ID"))
        objMenu.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objMenu.Parent_ID = sqlReader.GetString(sqlReader.GetOrdinal("Parent_ID"))
        objMenu.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        objMenu.Target = sqlReader.GetString(sqlReader.GetOrdinal("Target"))
        objMenu.Navigate_URL = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
        objMenu.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objMenu.Culture_Code = sqlReader.GetString(sqlReader.GetOrdinal("Culture_Code"))
        lstMenu.Add(objMenu)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      GeneralManager.CustomMessage("Error in Getting Pupulated Sub Menu", "E")
      rObjMessage.MsgCode = "GettingPopulatedSubMenu"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstMenu

  End Function

  Public Shared Function GetMenusByUser(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As List(Of Menu)
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds sub menu information.                                       ---
    '-----------------------------------------------------------------------------------------

    Dim objMenu As Menu
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstMenu As List(Of Menu) = New List(Of Menu)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = <string>
                  SELECT DISTINCT a.Menu_ID, a.Description, a.Parent_ID, a.Navigate_Url, a.Target, a.Sequence, a.Culture_Code
                  FROM Menu_Head AS a 
                    JOIN User_AccessControl c ON a.Company_Code = c.Company_Code AND a.Menu_ID = c.Object_ID
                    JOIN User_Group d ON a.Company_Code = d.Company_Code AND c.UserGroup_ID = d.Group_Code
                    JOIN Master_UserGroup e ON a.Company_Code = e.Company_Code AND d.Group_Code = e.Code
                  WHERE a.Company_Code = @company_code
                    AND c.UserGroup_Type = 'G'
                    AND d.User_ID = @user_id
                    AND CONVERT(VARCHAR, GETDATE(), 112) BETWEEN CONVERT(VARCHAR, ISNULL(c.Active_From, '1-Jan-1990'), 112) AND CONVERT(VARCHAR, ISNULL(c.Active_Until, '31-Dec-2099'), 112)
                    AND CONVERT(VARCHAR, GETDATE(), 112) BETWEEN CONVERT(VARCHAR, ISNULL(d.Active_From, '1-Jan-1990'), 112) AND CONVERT(VARCHAR, ISNULL(d.Active_Until, '31-Dec-2099'), 112)
                    AND a.Status = @active AND e.Status = @active 
                    AND a.Culture_Code=@culture_code
                  UNION
                  SELECT DISTINCT a.Menu_ID, a.Description, a.Parent_ID, a.Navigate_Url, a.Target, a.Sequence,a.Culture_Code
                  FROM Menu_Head AS a 
                    JOIN User_AccessControl c ON a.Company_Code = c.Company_Code AND a.Menu_ID = c.Object_ID
                  WHERE a.Company_Code = @company_code
                    AND c.UserGroup_Type = 'U'
                    AND c.UserGroup_ID = @user_id
                    AND CONVERT(VARCHAR, GETDATE(), 112) BETWEEN CONVERT(VARCHAR, ISNULL(c.Active_From, '1-Jan-1990'), 112) AND CONVERT(VARCHAR, ISNULL(c.Active_Until, '31-Dec-2099'), 112)
                    AND a.Status = @active
                    AND a.Culture_Code=@culture_code
      </string>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlCmd.Parameters.AddWithValue("@active", GeneralManager.GetStatusActive())
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMenu = New Menu
        objMenu.Menu_ID = sqlReader.GetString(sqlReader.GetOrdinal("Menu_ID"))
        objMenu.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objMenu.Parent_ID = sqlReader.GetString(sqlReader.GetOrdinal("Parent_ID"))
        objMenu.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        objMenu.Target = sqlReader.GetString(sqlReader.GetOrdinal("Target"))
        objMenu.Navigate_URL = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
        objMenu.Culture_Code = sqlReader.GetString(sqlReader.GetOrdinal("Culture_Code"))
        lstMenu.Add(objMenu)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMenusByUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstMenu
  End Function

  Public Shared Function GetMenus(ByVal rStrCompanyCode As String, ByVal rStrParentID As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrSort As String = "") As List(Of Menu)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds sub menu information.                                       ---
    '-----------------------------------------------------------------------------------------

    Dim objMenu As Menu
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstMenu As List(Of Menu) = New List(Of Menu)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.*, b.Description as Status_Desc "
      strSQL = strSQL & "From   Menu_Head as a "
      strSQL = strSQL & "         Left Join SYS_MasterStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "Where  a.Company_Code = @company_code and "
      strSQL = strSQL & "       a.Parent_ID    = @parent_id and "
      strSQL = strSQL & "       Culture_Code = @culture_code "

      If rStrSort <> "" Or rStrSort <> String.Empty Then
        strSQL = strSQL & "Order  By " & rStrSort
      Else
        strSQL = strSQL & "Order  By a.Sequence "
      End If
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@parent_id", rStrParentID)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMenu = New Menu
        objMenu.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMenu.Menu_ID = sqlReader.GetString(sqlReader.GetOrdinal("Menu_ID"))
        objMenu.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objMenu.Parent_ID = sqlReader.GetString(sqlReader.GetOrdinal("Parent_ID"))
        objMenu.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        objMenu.Target = sqlReader.GetString(sqlReader.GetOrdinal("Target"))
        objMenu.Navigate_URL = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
        objMenu.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
          objMenu.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        Else
          objMenu.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
        End If
        objMenu.Culture_Code = sqlReader.GetString(sqlReader.GetOrdinal("Culture_Code"))
        objMenu.Section_ID = MenuManager.GetMenuObjectProperty().Section_ID

        lstMenu.Add(objMenu)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingSubMenus"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstMenu

  End Function

  Public Shared Function GetMenu(ByVal rStrCompanyCode As String, ByVal rStrMenuID As String, ByRef rObjMessage As MessageObject) As Menu
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds menu information.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMenu As Menu = Nothing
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
      strSQL = strSQL & "Select a.*, "
      strSQL = strSQL & "       b.description as Parent_Desc "
      strSQL = strSQL & "From   Menu_Head as a "
      strSQL = strSQL & "         Left Join Menu_Head as b on a.Parent_ID = b.Menu_ID and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "Where  a.Company_Code = @company_code and a.Menu_ID = @menu_id and "
      strSQL = strSQL & "       Culture_Code = @culture_code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@menu_id", rStrMenuID)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMenu = New Menu
        objMenu.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMenu.Menu_ID = sqlReader.GetString(sqlReader.GetOrdinal("Menu_ID"))
        objMenu.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))

        objMenu.Parent_ID = ""
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Parent_ID")).Equals(DBNull.Value) = False) Then
          objMenu.Parent_ID = sqlReader.GetString(sqlReader.GetOrdinal("Parent_ID"))
        End If
        objMenu.Parent_Desc = ""
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Parent_Desc")).Equals(DBNull.Value) = False) Then
          objMenu.Parent_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Parent_Desc"))
        End If

        objMenu.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        objMenu.Target = sqlReader.GetString(sqlReader.GetOrdinal("Target"))

        objMenu.Navigate_URL = ""
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_URL")).Equals(DBNull.Value) = False) Then
          objMenu.Navigate_URL = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
        End If

        objMenu.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objMenu.Culture_Code = sqlReader.GetString(sqlReader.GetOrdinal("Culture_Code"))
        objMenu.Section_ID = MenuManager.GetMenuObjectProperty().Section_ID
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMenu"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objMenu
  End Function

  Public Shared Function GetMenuCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rStrMenuID As String, ByRef rObjMessage As MessageObject) As Menu

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds menu audit information.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim objMenu As Menu = Nothing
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
      strSQL = strSQL & "From   Menu_Head as a "
      strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "
      strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
      strSQL = strSQL & "Where  a.Company_Code = @company_code and a.Menu_ID = @menu_id and "
      strSQL = strSQL & "       Culture_Code = @culture_code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@menu_id", rStrMenuID)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMenu = New Menu()
        objMenu.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objMenu.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
        objMenu.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objMenu.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
          objMenu.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        Else
          objMenu.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
        End If

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
          objMenu.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        Else
          objMenu.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
        End If
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMenuCreationLastUpdated"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objMenu

  End Function

  Public Shared Sub InsertUpdateMenu(ByVal rObjMenu As Menu, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates menu record.                                     ---
    '-----------------------------------------------------------------------------------------
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand

    Dim conSQLLocked As SqlConnection
    Dim sqlCmdLocked As SqlCommand
    Dim sqlReaderLocked As SqlDataReader

    Dim strSQL As String = ""

    Dim strPrefix As String = ""
    Dim lngLastReadyNumber As Long = 0
    Dim strSuffix As String = ""
    Dim strFormat As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)


    Try
      '--------------------------------------------------------------------------------------------------
      '--- Begin Generate New ID
      '--------------------------------------------------------------------------------------------------

      If (GeneralManager.GetIsAutoNumberMenuHeadConfig And rObjMenu.Action = "INSERT") Then

        sqlCmdLocked = New SqlCommand()
        sqlCmdLocked.Connection = conSQLLocked
        sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
        sqlCmdLocked.Transaction = trnSQLLocked

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update SYS_AutoNumberMenuHead "
        strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
        strSQL = strSQL & "Where  Company_Code    = @company_code "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjMenu.Company_Code)
        sqlCmdLocked.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Select * "
        strSQL = strSQL & "From   SYS_AutoNumberMenuHead "
        strSQL = strSQL & "Where  Company_Code = @company_code "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjMenu.Company_Code)

        If trnSQLLocked Is Nothing Then
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
        Else
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
        End If

        While sqlReaderLocked.Read()

          strPrefix = ""
          If (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Prefix")).Equals(DBNull.Value) = False) Then
            strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
          End If
          lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
          strSuffix = ""
          If (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Suffix")).Equals(DBNull.Value) = False) Then
            strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
          End If
          strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
        End While
        sqlReaderLocked.Close()

        rObjMenu.Menu_ID = MenuManager.GetAutoMenuID(strPrefix, lngLastReadyNumber, strSuffix, strFormat)

      End If

      '--------------------------------------------------------------------------------------------------
      '--- End Generate New ID
      '--------------------------------------------------------------------------------------------------

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjMenu.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Menu_Head ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Menu_ID, "
        strSQL = strSQL & "  Description, "
        strSQL = strSQL & "  Parent_ID, "
        strSQL = strSQL & "  Sequence, "
        strSQL = strSQL & "  Target, "
        strSQL = strSQL & "  Navigate_Url, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date,"
        strSQL = strSQL & "  Culture_Code) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @menu_id, "
        strSQL = strSQL & "  @description, "
        strSQL = strSQL & "  @parent_id, "
        strSQL = strSQL & "  @sequence, "
        strSQL = strSQL & "  @target, "
        strSQL = strSQL & "  @navigate_url, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @culture_code "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update Menu_Head "
        strSQL = strSQL & "Set    Description      = @description, "
        strSQL = strSQL & "       Parent_ID        = @parent_id, "
        strSQL = strSQL & "       Sequence         = @sequence, "
        strSQL = strSQL & "       Target           = @target, "
        strSQL = strSQL & "       Navigate_Url     = @navigate_url, "
        strSQL = strSQL & "       Status           = @status, "
        strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date = getdate() "
        strSQL = strSQL & "Where  Company_Code     = @company_code and "
        strSQL = strSQL & "       Menu_ID          = @menu_id and "
        strSQL = strSQL & "       Culture_Code = @culture_code "

        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMenu.Company_Code)
      sqlCmd.Parameters.AddWithValue("@menu_id", rObjMenu.Menu_ID)
      sqlCmd.Parameters.AddWithValue("@description", rObjMenu.Description)
      sqlCmd.Parameters.AddWithValue("@parent_id", rObjMenu.Parent_ID)
      If rObjMenu.Sequence >= 0 Then
        sqlCmd.Parameters.AddWithValue("@sequence", rObjMenu.Sequence)
      Else
        sqlCmd.Parameters.AddWithValue("@sequence", System.DBNull.Value)
      End If
      sqlCmd.Parameters.AddWithValue("@target", rObjMenu.Target)
      sqlCmd.Parameters.AddWithValue("@navigate_url", rObjMenu.Navigate_URL)
      sqlCmd.Parameters.AddWithValue("@status", rObjMenu.Status)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjMenu.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjMenu.LastUpdated_By)
      sqlCmd.Parameters.AddWithValue("@culture_code", rObjMenu.Culture_Code)

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

      If (GeneralManager.GetIsAutoNumberMenuHeadConfig And rObjMenu.Action = "INSERT") Then
        trnSQLLocked.Commit()
      End If

    Catch ex As SqlException
      trnSQL.Rollback()
      trnSQLLocked.Rollback()

      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordMenu"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingMenu"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number

      Throw
    Finally

      trnSQLLocked.Dispose()
      conSQLLocked.Close()
      conSQLLocked.Dispose()
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()

    End Try

    rObjMessage.ReturnKey = rObjMenu.Menu_ID

  End Sub

  Public Shared Sub DeleteMenu(ByVal rObjMenu As Menu, ByRef rObjMessage As MessageObject)
    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes menu record.                                             ---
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
      strSQL = strSQL & "Delete From Menu_Head "
      strSQL = strSQL & "Where  Company_Code = @company_code and Menu_ID = @menu_id and "
      strSQL = strSQL & "       Culture_Code = @culture_code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMenu.Company_Code)
      sqlCmd.Parameters.AddWithValue("@menu_id", rObjMenu.Menu_ID)
      sqlCmd.Parameters.AddWithValue("@culture_code", rObjMenu.Culture_Code)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingMenu"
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
