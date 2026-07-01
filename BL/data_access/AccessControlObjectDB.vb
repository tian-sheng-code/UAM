Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Linq


Public Class AccessControlObjectDB

#Region "Private Functions"

  Private Shared Function GetControlObjectsTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                            ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "Code"
        Return "a.Code"
      Case "Code DESC"
        Return "a.Code Desc"

      Case "Status"
        Return "a.Status"
      Case "Status DESC"
        Return "a.Status Desc"

      Case "Status_Desc"
        Return "Status_Desc"
      Case "Status_Desc DESC"
        Return "Status_Desc Desc"

      Case "Description DESC"
        Return "a.Description Desc"

      Case Else
        Return "a.Description"

    End Select

  End Function

  Private Shared Function GetUserAccessListTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                            ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "UserGroup_Name"
        Return "UserGroup_Name"
      Case "UserGroup_Name DESC"
        Return "UserGroup_Name Desc"

      Case "UserGroup_Type_Desc"
        Return "UserGroup_Type_Desc"
      Case "UserGroup_Type_Desc DESC"
        Return "UserGroup_Type_Desc Desc"

      Case "UserGroup_ID"
        Return "UserGroup_ID"
      Case "UserGroup_ID DESC"
        Return "UserGroup_ID Desc"

      Case Else
        Return "UserGroup_Type_Desc, UserGroup_Name"

    End Select

  End Function

#End Region

#Region "Public Functions"
  Public Shared Function GetControlObjects(ByVal rStrCompanyCode As String, _
                                                       ByVal rStrObjectID As String, _
                                                       ByVal rStrObjectDesc As String, _
                                                       ByVal rStrStatusCode As String, _
                                                       ByVal rStrSort As String, _
                                                       ByRef rObjMessage As MessageObject) As DataSet

    Dim dtsObjects As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      strSQL = ""
      strSQL = strSQL & "SELECT a.* "
      strSQL = strSQL & "       ,b.Description as Status_Desc "
      strSQL = strSQL & "FROM SYS_AccessControlObject a "
      strSQL = strSQL & "       left join Sys_ItemHeadStatus b on a.Code = b.Code and b.Status = 'A' "
      strSQL = strSQL & "WHERE (a.Code = @objcode					        or @objcode is null) and "
      strSQL = strSQL & "		   (a.Description like @objdescription or @objdescription is null) and "
      strSQL = strSQL & "       b.Culture_Code = @culture_code "
      ' strSQL = strSQL & "		  and (a.Status = @objstatus				      or @objstatus is null) "
      strSQL = strSQL & "ORDER By " & AccessControlObjectDB.GetControlObjectsTableSortBy(rStrSort) & " "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@objcode", IIf(rStrObjectID = "", DBNull.Value, rStrObjectID))
      sqlCmd.Parameters.AddWithValue("@objdescription", IIf(rStrObjectDesc = "", DBNull.Value, "%" & Trim(rStrObjectDesc) & "%"))
      sqlCmd.Parameters.AddWithValue("@objstatus", IIf(rStrStatusCode = "", DBNull.Value, rStrStatusCode))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsObjects)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingControlObjects"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsObjects

  End Function

  Public Shared Function GetUserAccessList(ByVal rStrCompanyCode As String, _
                                                       ByVal rStrUserGroupType As String, _
                                                       ByVal rStrUserGroupName As String, _
                                                       ByVal rStrSort As String, _
                                                       ByRef rObjMessage As MessageObject) As DataSet

    Dim dtsObjects As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      strSQL = ""
      strSQL = strSQL & "SELECT distinct UserGroup_Type, c.Description as UserGroup_Type_Desc, UserGroup_ID, b.Description as UserGroup_Name   "
      strSQL = strSQL & "FROM User_AccessControl a "
      strSQL = strSQL & "INNER JOIN Master_UserGroup as b on a.Company_Code = b.Company_Code and a.UserGroup_ID = b.Code "
      strSQL = strSQL & "LEFT JOIN SYS_AccessControlUserGroupType c on a.UserGroup_Type = c.Code and c.Culture_Code = @culture_code "
      strSQL = strSQL & "WHERE  a.UserGroup_Type = 'G' and (a.UserGroup_Type like @usergroup_type or @usergroup_type is null) "
      strSQL = strSQL & "       and b.Description like @description "
      strSQL = strSQL & "UNION "
      strSQL = strSQL & "select distinct UserGroup_Type, c.Description as GroupType_Desc, UserGroup_ID, b.User_Name "
      strSQL = strSQL & "FROM User_AccessControl a "
      strSQL = strSQL & "Inner Join User_Head as b on a.Company_Code = b.Company_Code and a.UserGroup_ID = b.User_ID "
      strSQL = strSQL & "Left Join SYS_AccessControlUserGroupType c on a.UserGroup_Type = c.Code and c.Culture_Code = @culture_code "
      strSQL = strSQL & "WHERE  a.UserGroup_Type = 'U' and (a.UserGroup_Type like @usergroup_type or @usergroup_type is null) "
      strSQL = strSQL & "       and b.User_Name like @description "
      strSQL = strSQL & "ORDER By " & AccessControlObjectDB.GetUserAccessListTableSortBy(rStrSort) & " "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@usergroup_type", IIf(rStrUserGroupType = "", DBNull.Value, rStrUserGroupType))
      sqlCmd.Parameters.AddWithValue("@description", "%" & Trim(rStrUserGroupName) & "%")
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            Using AppMonLogging.StepWithProfiler("AccessControl", "GetUserAccessList", rStrUserGroupName, strSQL)
                sqlAdapter = New SqlDataAdapter(sqlCmd)
                sqlAdapter.Fill(dtsObjects)
            End Using



        Catch ex As SqlException
      rObjMessage.MsgCode = "GettingControlObjects"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsObjects

  End Function


    Public Shared Function GetUserAccess(ByVal rStrCompanyCode As String, _
                                       ByVal rStrUserGroupType As String, _
                                       ByVal rStrUserGroupID As String, _
                                       ByRef rObjMessage As MessageObject) As User

    Dim dtsObjects As DataSet = New DataSet
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim objUser As User = New User
    Dim sqlReader As SqlDataReader

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      strSQL = ""
      strSQL = strSQL & "SELECT distinct a.Company_Code, UserGroup_Type, c.Description as UserGroup_Type_Desc, UserGroup_ID, b.Description as UserGroup_Name   "
      strSQL = strSQL & "FROM User_AccessControl a "
      strSQL = strSQL & "INNER JOIN Master_UserGroup as b on a.Company_Code = b.Company_Code and a.UserGroup_ID = b.Code "
      strSQL = strSQL & "LEFT JOIN SYS_AccessControlUserGroupType c on a.UserGroup_Type = c.Code "
      strSQL = strSQL & "WHERE  a.UserGroup_Type = 'G' and (a.UserGroup_Type = @usergroup_type ) "
      strSQL = strSQL & "       and a.UserGroup_ID like @usergroup_id "
      strSQL = strSQL & "       and c.Culture_Code = @culture_code "
      strSQL = strSQL & "UNION "
      strSQL = strSQL & "select distinct a.Company_Code, UserGroup_Type, c.Description as GroupType_Desc, UserGroup_ID, b.User_Name "
      strSQL = strSQL & "FROM User_AccessControl a "
      strSQL = strSQL & "INNER JOIN User_Head as b on a.Company_Code = b.Company_Code and a.UserGroup_ID = b.User_ID "
      strSQL = strSQL & "LEFT JOIN SYS_AccessControlUserGroupType c on a.UserGroup_Type = c.Code "
      strSQL = strSQL & "WHERE  a.UserGroup_Type = 'U' and (a.UserGroup_Type = @usergroup_type ) "
      strSQL = strSQL & "       and a.UserGroup_ID like @usergroup_id "
      strSQL = strSQL & "       and c.Culture_Code = @culture_code "
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@usergroup_type", rStrUserGroupType)
      sqlCmd.Parameters.AddWithValue("@usergroup_id", "%" & Trim(rStrUserGroupID) & "%")
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            Using AppMonLogging.StepWithProfiler("AccessControl", "GetUserAccess", rStrUserGroupType, strSQL)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            End Using


            While sqlReader.Read()
        objUser = New User()
        objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objUser.UserGroup_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_ID"))
        objUser.UserGroup_Type = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type"))
        objUser.UserGroup_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Name"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("UserGroup_Type_Desc")).Equals(DBNull.Value)) Then
          objUser.UserGroup_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type"))
        Else
          objUser.UserGroup_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type_Desc"))
        End If
        objUser.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      End While

      sqlReader.Close()
    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingControlObjects"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objUser

  End Function


  Public Shared Function GetDetailControlObjectList(ByVal rStrCompanyCode As String, _
                                                    ByVal rStrUserGroupID As String, _
                                                    ByVal rStrUserGroupType As String, _
                                                    ByVal rStrObjectLinkCode As String, _
                                                    ByVal rStrStatusCode As String, _
                                                    ByVal rStrSort As String, _
                                                    ByRef rObjMessage As MessageObject) As List(Of User)
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user/group access level records.                           ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstUser As List(Of User) = New List(Of User)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    'ApexAuditDB.WriteAudit(conSQL) 'SW 22.02.2012

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      strSQL = ""
      strSQL = strSQL & "SELECT a.Code, a.Description, a.Sequence, IsNull(f.Access_Value, 'N') as Access_Value  "
      strSQL = strSQL & "FROM SYS_AccessControlObject a "
      strSQL = strSQL & "       INNER JOIN AccessControlObject_Link g on g.Code = a.Code        and g.Link_Code = @linkcode "
      strSQL = strSQL & "       LEFT JOIN User_AccessControl f        on f.Object_ID = a.Code   and f.UserGroup_ID = @usergroupid and f.UserGroup_type = @usergrouptype and f.Company_Code = g.Company_Code "
      strSQL = strSQL & "WHERE g.Company_Code = @companycode "
      strSQL = strSQL & "ORDER By a.Sequence, a.Description "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@objstatus", IIf(rStrStatusCode = "", DBNull.Value, rStrStatusCode))
      sqlCmd.Parameters.AddWithValue("@linkcode", IIf(rStrObjectLinkCode = "", DBNull.Value, rStrObjectLinkCode))
      sqlCmd.Parameters.AddWithValue("@usergroupid", rStrUserGroupID)
      sqlCmd.Parameters.AddWithValue("@usergrouptype", rStrUserGroupType)
      sqlCmd.Parameters.AddWithValue("@companycode", rStrCompanyCode)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUser = New User()
        objUser.Object_ID = sqlReader.GetString(sqlReader.GetOrdinal("Code"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then
          objUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        Else
          objUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Access_Value")).Equals(DBNull.Value)) Then
          objUser.Access_Value = "N"
        Else
          objUser.Access_Value = sqlReader.GetString(sqlReader.GetOrdinal("Access_Value"))
        End If
        lstUser.Add(objUser)
      End While

      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingControlObjects"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstUser

  End Function

  Public Shared Function GetHeaderControlObjectList(ByVal rStrCompanyCode As String, _
                                                      ByVal rStrUserGroupID As String, _
                                                      ByVal rStrUserGroupType As String, _
                                                      ByVal rStrMenuID As String, _
                                                      ByVal rStrStatusCode As String, _
                                                      ByVal rStrSort As String, _
                                                      ByRef rObjMessage As MessageObject) As List(Of User)
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user/group access level records.                           ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstUser As List(Of User) = New List(Of User)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    'ApexAuditDB.WriteAudit(conSQL) 'SW 22.02.2012

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      strSQL = ""
      strSQL = strSQL & "SELECT DISTINCT a.Code, a.Description, a.Sequence, IsNull(f.Access_Value, 'N') as Access_Value   "
      strSQL = strSQL & "FROM SYS_AccessControlObject a "
      strSQL = strSQL & "       LEFT JOIN Menu_AccessControlObject c  on c.AccessControlObject_Code = a.Code "
      strSQL = strSQL & "       LEFT JOIN Menu_Head d                 on d.Company_Code = c.Company_Code      and d.Menu_ID = c.Menu_ID and d.Culture_Code = @culture_code "
      strSQL = strSQL & "       LEFT JOIN User_AccessControl f        on d.Company_Code = f.Company_Code      and f.Object_ID = a.Code    and f.UserGroup_ID = @usergroupid and f.UserGroup_Type = @usergrouptype "
      strSQL = strSQL & "WHERE    d.Menu_ID = @menuid "
      strSQL = strSQL & "		  and d.Status = @objstatus "
      strSQL = strSQL & "     and a.Code not in (Select g.Code from AccessControlObject_Link g where g.Company_Code = @companycode) "
      strSQL = strSQL & "     and d.Company_Code = @companycode "
      strSQL = strSQL & "ORDER By a.Sequence, a.Description "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@objstatus", IIf(rStrStatusCode = "", DBNull.Value, rStrStatusCode))
      sqlCmd.Parameters.AddWithValue("@menuid", IIf(rStrMenuID = "", DBNull.Value, rStrMenuID))
      sqlCmd.Parameters.AddWithValue("@usergroupid", rStrUserGroupID)
      sqlCmd.Parameters.AddWithValue("@usergrouptype", rStrUserGroupType)
      sqlCmd.Parameters.AddWithValue("@companycode", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUser = New User()
        objUser.Object_ID = sqlReader.GetString(sqlReader.GetOrdinal("Code"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then
          objUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        Else
          objUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Access_Value")).Equals(DBNull.Value)) Then
          objUser.Access_Value = "N"
        Else
          objUser.Access_Value = sqlReader.GetString(sqlReader.GetOrdinal("Access_Value"))
        End If

        lstUser.Add(objUser)
      End While

      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingControlObjects"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstUser

  End Function

  Public Shared Function GetControlObjectList(ByVal rStrCompanyCode As String, _
                                               ByVal rStrObjectID As String, _
                                               ByVal rStrObjectDesc As String, _
                                               ByVal rStrMenuID As String, _
                                               ByVal rStrStatusCode As String, _
                                               ByVal rStrUserGroupID As String, _
                                               ByVal rStrUserGroupType As String, _
                                               ByRef rObjMessage As MessageObject) As List(Of User)
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user/group access level records.                           ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstUser As List(Of User) = New List(Of User)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    'ApexAuditDB.WriteAudit(conSQL) 'SW 22.02.2012

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      strSQL = ""
      strSQL = strSQL & "SELECT DISTINCT d.Menu_ID as Code, d.Description, d.Sequence, IsNull(f.Access_Value, 'N') as Access_Value   "
      strSQL = strSQL & "FROM Menu_Head d "
      strSQL = strSQL & "       LEFT JOIN User_AccessControl f  on f.Company_Code = d.Company_Code and f.Object_ID = d.Menu_ID  and f.UserGroup_ID = @usergroupid and f.UserGroup_Type = @usergrouptype "
      strSQL = strSQL & "WHERE    (d.Parent_ID = @menuid) "
      strSQL = strSQL & "		  and (d.Status = @objstatus) "
      strSQL = strSQL & "     and d.Company_Code = @companycode "
      strSQL = strSQL & "     and d.Culture_Code = @culture_code "
      strSQL = strSQL & "ORDER By d.Sequence "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@objstatus", IIf(rStrStatusCode = "", DBNull.Value, rStrStatusCode))
      sqlCmd.Parameters.AddWithValue("@menuid", IIf(rStrMenuID = "", DBNull.Value, rStrMenuID))
      sqlCmd.Parameters.AddWithValue("@usergroupid", rStrUserGroupID)
      sqlCmd.Parameters.AddWithValue("@usergrouptype", rStrUserGroupType)
      sqlCmd.Parameters.AddWithValue("@companycode", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUser = New User()
        objUser.Object_ID = sqlReader.GetString(sqlReader.GetOrdinal("Code"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then
          objUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        Else
          objUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Access_Value")).Equals(DBNull.Value)) Then
          objUser.Access_Value = "N"
        Else
          objUser.Access_Value = sqlReader.GetString(sqlReader.GetOrdinal("Access_Value"))
        End If
        lstUser.Add(objUser)
      End While

      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingControlObjects"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstUser

  End Function

  Public Shared Function GetParentControlObjectList(ByVal rStrCompanyCode As String, _
                                                     ByVal rStrUserGroupID As String, _
                                                     ByVal rStrUserGroupType As String, _
                                                     ByRef rObjMessage As MessageObject) As List(Of User)
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user/group access level records.                           ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstUser As List(Of User) = New List(Of User)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    'ApexAuditDB.WriteAudit(conSQL) 'SW 22.02.2012

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      strSQL = ""
      strSQL = strSQL & "SELECT DISTINCT e.Menu_ID, e.Description, e.Sequence, IsNull(f.Access_Value, 'N') as Access_Value   "
      strSQL = strSQL & "FROM  Menu_Head d  "
      strSQL = strSQL & "       INNER JOIN Menu_Head e          on e.Menu_ID = d.Parent_ID and e.Company_Code = d.Company_Code and e.Culture_Code=@Culture_Code "
      strSQL = strSQL & "       LEFT JOIN User_AccessControl f  on f.Object_ID = e.Menu_ID and f.Company_Code = e.Company_Code and f.UserGroup_ID = @usergroupid and f.UserGroup_Type = @usergrouptype "
      strSQL = strSQL & "WHERE    d.Company_Code = @companycode  "
      strSQL = strSQL & "     and  e.Status =  @objstatus "
      strSQL = strSQL & "ORDER By e.Sequence "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@companycode", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@usergroupid", rStrUserGroupID)
      sqlCmd.Parameters.AddWithValue("@usergrouptype", rStrUserGroupType)
      sqlCmd.Parameters.AddWithValue("@objstatus", GeneralManager.GetStatusActive)
      sqlCmd.Parameters.AddWithValue("@Culture_Code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUser = New User()
        objUser.Object_ID = sqlReader.GetString(sqlReader.GetOrdinal("Menu_ID"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then
          objUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Menu_ID"))
        Else
          objUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Access_Value")).Equals(DBNull.Value)) Then
          objUser.Access_Value = "N"
        Else
          objUser.Access_Value = sqlReader.GetString(sqlReader.GetOrdinal("Access_Value"))
        End If
        lstUser.Add(objUser)
      End While

      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingControlObjects"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstUser

  End Function

  Public Shared Function GetAccessDateDetails(ByVal rStrCompanyCode As String, _
                                               ByVal rStrUserGroupID As String, _
                                               ByVal rStrUserGroupType As String, _
                                               ByRef rObjMessage As MessageObject) As User
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user/group access level records.                           ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    'ApexAuditDB.WriteAudit(conSQL) 'SW 22.02.2012

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      strSQL = ""
      strSQL = strSQL & "SELECT MAX(Active_From) as Active_From, MIN(Active_Until) as Active_Until "
      strSQL = strSQL & "FROM  User_AccessControl  "
      strSQL = strSQL & "WHERE    UserGroup_ID    = @usergroupid "
      strSQL = strSQL & "     and UserGroup_Type  = @usergrouptype"
      strSQL = strSQL & "		  and Company_Code    = @companycode "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@companycode", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@usergroupid", rStrUserGroupID)
      sqlCmd.Parameters.AddWithValue("@usergrouptype", rStrUserGroupType)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUser = New User()
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Active_From")).Equals(DBNull.Value)) Then
          objUser.Active_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Active_Until")).Equals(DBNull.Value)) Then
          objUser.Active_Until = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
      End While

      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingControlObjects"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objUser

  End Function

  Public Shared Function GetControlObjectListByUserGroup(ByVal rStrCompanyCode As String, _
                                                       ByVal rStrUserGroupID As String, _
                                                       ByVal rStrUserGroupType As String, _
                                                       ByVal rStrAccessValue As String, _
                                                       ByRef rObjMessage As MessageObject) As List(Of String)
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user/group access level records.                           ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstAccessObjects As List(Of String) = New List(Of String)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      strSQL = ""
      strSQL = strSQL & "SELECT *   "
      strSQL = strSQL & "FROM   User_AccessControl "
      strSQL = strSQL & "WHERE  Company_Code = @company_code "
      strSQL = strSQL & "       and UserGroup_ID = @usergroup_id "
      strSQL = strSQL & "       and UserGroup_Type = @usergroup_type "
      strSQL = strSQL & "       and Access_Value = @access_value "
      strSQL = strSQL & "ORDER By Object_ID "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@usergroup_id", rStrUserGroupID)
      sqlCmd.Parameters.AddWithValue("@usergroup_type", rStrUserGroupType)
      sqlCmd.Parameters.AddWithValue("@access_value", rStrAccessValue)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        lstAccessObjects.Add(sqlReader.GetString(sqlReader.GetOrdinal("Object_ID")))
      End While

      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GetControlObjectListByUserGroup"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstAccessObjects

  End Function

  Public Shared Function GetUserAccessControlList(ByVal rStrCompanyCode As String, _
                                                     ByVal rStrUserGroupID As String, _
                                                     ByVal rStrUserGroupType As String, _
                                                     ByRef rObjMessage As MessageObject) As List(Of User)

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstUser As List(Of User) = New List(Of User)
    Dim strSQL As String = ""
    Dim objUser As User

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      strSQL = <string>

        select a.Menu_ID as Object_ID, a.Description, a.Parent_ID, isnull(c.Access_Value, '') as Access_Value, c.Active_From, c.Active_Until, isnull(a.Sequence,0) as sequence
        from Menu_Head a
	        left join User_AccessControl c on a.Company_Code = c.Company_Code and a.Menu_ID = c.Object_ID and c.UserGroup_ID = @usergroup_id and c.UserGroup_Type = @usergroup_type
        where a.Status='A' and a.Company_Code = @company_code and a.Culture_Code = @culture_code

        union select a.Code, a.Description, b.Link_Code, isnull(c.Access_Value, '') as Access_Value, c.Active_From, c.Active_Until, isnull(a.Sequence,0)
        from SYS_AccessControlObject a 
	        join AccessControlObject_Link b on a.Code=b.Code
	        left join User_AccessControl c on a.Code = c.Object_ID and c.UserGroup_ID = @usergroup_id and c.UserGroup_Type = @usergroup_type and c.Company_Code = @company_code

        union select a.Code, a.Description, b.Menu_ID, isnull(c.Access_Value, '') as Access_Value, c.Active_From, c.Active_Until, isnull(a.Sequence,0)
        from SYS_AccessControlObject a
	        join Menu_AccessControlObject b on a.Code=b.AccessControlObject_Code
	        left join User_AccessControl c on a.Code = c.Object_ID and c.UserGroup_ID = @usergroup_id and c.UserGroup_Type = @usergroup_type and c.Company_Code = @company_code

      </string>.Value()

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@usergroup_id", rStrUserGroupID)
      sqlCmd.Parameters.AddWithValue("@usergroup_type", rStrUserGroupType)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUser = New User()

        objUser.Object_ID = sqlReader.GetString(sqlReader.GetOrdinal("Object_ID"))
        objUser.Parent_ID = sqlReader.GetString(sqlReader.GetOrdinal("Parent_ID"))
        objUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objUser.Access_Value = sqlReader.GetString(sqlReader.GetOrdinal("Access_Value"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then
          objUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then
          objUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        objUser.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence")).ToString()
        objUser.UserGroup_ID = rStrUserGroupID
        objUser.UserGroup_Type = rStrUserGroupType
        objUser.Company_Code = rStrCompanyCode

        lstUser.Add(objUser)
      End While

      sqlReader.Close()

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingUserAccessControlList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstUser

  End Function

  Public Shared Function UpdateUserAccessControlList(ByVal rStrCompanyCode As String, ByVal rStrUserGroupID As String, ByVal rStrUserGroupType As String, ByVal rStrActiveFrom As String, ByVal rStrActiveUntil As String, ByVal rLstUser As List(Of User)) As MessageObject
    Dim objMessage As MessageObject = New MessageObject()

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString())
    conSQL.Open()
    Dim trnSQL As SqlTransaction = conSQL.BeginTransaction()

    Try

      Dim lstCurrent As List(Of User) = GetUserAccessControlList(rStrCompanyCode, rStrUserGroupID, rStrUserGroupType, objMessage)
      Dim arrCurrent As String() = (From itm As User In lstCurrent Where itm.Access_Value = GeneralManager.GetYesCode() Select itm.Object_ID).Distinct().ToArray()

      Dim arrSelected As String() = (From itm As User In rLstUser Where itm.Access_Value = GeneralManager.GetYesCode() Select itm.Object_ID).Distinct().ToArray()

      Dim strSelected As String = String.Join(",", arrSelected.Except(arrCurrent).ToArray())
      Dim strRemoved As String = String.Join(",", arrCurrent.Except(arrSelected).ToArray())

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@usergroup_id", rStrUserGroupID)
      sqlCmd.Parameters.AddWithValue("@usergroup_type", rStrUserGroupType)
      sqlCmd.Parameters.AddWithValue("@active_from", IIf(rStrActiveFrom = "", DBNull.Value, rStrActiveFrom))
      sqlCmd.Parameters.AddWithValue("@active_until", IIf(rStrActiveUntil = "", DBNull.Value, rStrActiveUntil))
      sqlCmd.Parameters.AddWithValue("@created_by", GeneralManager.GetCurrentUserID())
      sqlCmd.Parameters.AddWithValue("@yes", GeneralManager.GetYesCode)
      sqlCmd.Parameters.AddWithValue("@no", GeneralManager.GetNoCode)
      sqlCmd.Parameters.AddWithValue("@object_id", "")

      sqlCmd.CommandText = <string>
            insert into User_AccessControl(
              Company_Code, UserGroup_ID, UserGroup_Type, Object_ID, Access_Value, 
              Active_From, Active_Until, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
            select @company_code, @usergroup_id, @usergroup_type, Menu_ID, @yes,
              @active_from, @active_until, @created_by, GETDATE(), @created_by, GETDATE()
            from Menu_Head 
            where Company_Code = @company_code and charindex(',' + Menu_ID + ',', ',' + @object_id + ',') > 0
            union 
            select @company_code, @usergroup_id, @usergroup_type, Code, @yes,
              @active_from, @active_until, @created_by, GETDATE(), @created_by, GETDATE()
            from SYS_AccessControlObject
            where charindex(',' + Code + ',', ',' + @object_id + ',') > 0
      </string>.Value()
      sqlCmd.Parameters("@object_id").Value = strSelected
      sqlCmd.ExecuteNonQuery()

      sqlCmd.CommandText = <string>
            delete User_AccessControl
            where Company_Code = @company_code
              and UserGroup_ID = @userGroup_ID
              and UserGroup_Type = @usergroup_type
              and CharIndex(',' + Object_ID + ',', ',' + @object_id + ',') > 0
      </string>.Value()
      sqlCmd.Parameters("@object_id").Value = strRemoved
      sqlCmd.ExecuteNonQuery()


      trnSQL.Commit()

    Catch ex As Exception
      trnSQL.Rollback()
      objMessage.MsgCode = "UpdatingUserAccessControlList"
      objMessage.MsgType = "E"
      objMessage.MsgBody = ex.Message

    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objMessage
  End Function
#End Region

End Class
