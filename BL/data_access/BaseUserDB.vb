Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class BaseUserDB

#Region "Public Functions (Application User)"

    Public Shared Sub DeleteApplicationUser(ByVal rObjAppUser As External, ByRef rObjMessage As MessageObject)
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

            strSQL = <string>
          delete ExternalApp_UserRole where User_ID = @user_id and Company_Code = @company_code and System_Code = @system_code
          delete ExternalApp_User where User_ID = @user_id and Company_Code = @company_code and System_Code = @system_code
      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rObjAppUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@company_code", rObjAppUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@system_code", rObjAppUser.System_Code)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As Exception
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeleteApplicationUser"
            rObjMessage.MsgType = "E"

        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try
    End Sub

    Public Shared Sub ClearApplicationUser(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject)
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

            strSQL = <string>
          delete ExternalApp_UserRole where Company_Code = @company_code and System_Code = @system_code
          delete ExternalApp_User where Company_Code = @company_code and System_Code = @system_code
      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As Exception
            trnSQL.Rollback()
            rObjMessage.MsgCode = "ClearApplicationUser"
            rObjMessage.MsgType = "E"

        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try
    End Sub

    Public Shared Sub InsertUpdateApplicationUser(ByVal rObjAppUser As External, ByRef rObjMessage As MessageObject)

        'this is to store current application user info

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = 0 ' GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            strSQL = <string>
                Delete ExternalApp_User WHERE Company_Code = @company_code AND System_Code = @system_code AND Emp_ID = @emp_id 

        	    Insert Into ExternalApp_User ( 
                    Company_Code, 
                    System_Code, 
                    User_ID, 
                    Login_User_ID,
                    User_Name, 
                    Emp_ID, 
                    Email, 
                    Attributes,
                    Status, 
                    Active_From,
                    Active_Until,
                    Created_By, 
                    Creation_Date, 
                    LastUpdated_By, 
        	        LastUpdated_Date) 
                Values (
        	        @company_code, 
        	        @system_code, 
                    @user_id, 
                    @login_user_id,
        	        @user_name, 
        	        @emp_id, 
        	        @email, 
                    @attributes,
        	        @status,
                    @active_from,
                    @active_until,
        	        @created_by, 
                    getdate(),
        	        @lastupdated_by, 
        	        getdate()) 
                     </string>.Value()


            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjAppUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@system_code", rObjAppUser.System_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjAppUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@login_user_id", rObjAppUser.User_Login_ID)
            sqlCmd.Parameters.AddWithValue("@user_name", rObjAppUser.User_Name)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjAppUser.Employee_ID)
            sqlCmd.Parameters.AddWithValue("@email", IIf(String.IsNullOrEmpty(rObjAppUser.Email), DBNull.Value, rObjAppUser.Email))
            sqlCmd.Parameters.AddWithValue("@attributes", rObjAppUser.Attributes)
            sqlCmd.Parameters.AddWithValue("@status", rObjAppUser.Status_User)
            sqlCmd.Parameters.AddWithValue("@active_from", IIf(String.IsNullOrEmpty(rObjAppUser.Active_From), DBNull.Value, rObjAppUser.Active_From))
            sqlCmd.Parameters.AddWithValue("@active_until", IIf(String.IsNullOrEmpty(rObjAppUser.Active_Until), DBNull.Value, rObjAppUser.Active_Until))
            sqlCmd.Parameters.AddWithValue("@created_by", rObjAppUser.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjAppUser.LastUpdated_By)

            sqlCmd.CommandText = strSQL
            sqlCmd.ExecuteNonQuery()

            If Not rObjAppUser.Roles Is Nothing Then
                strSQL = "delete ExternalApp_UserRole where Company_Code = @company_code and System_Code = @system_code and User_ID = @user_id "

                sqlCmd.CommandText = strSQL
                sqlCmd.ExecuteNonQuery()

                For i As Integer = 0 To rObjAppUser.Roles.Count - 1
                    If rObjAppUser.System_ID <> "External" Then
                        strSQL = <string> 

                        if exists(select top 1 1 from ExternalApp_Master_UserRole where Company_Code = @company_code and System_Code = @system_code and Code = @userrole_code<%= i %>)
                          update ExternalApp_Master_UserRole set Description = @userrole_desc<%= i %>, Status = 'A' where Company_Code = @company_code and System_Code = @system_code and Code = @userrole_code<%= i %>
                        else
                          insert into ExternalApp_Master_UserRole (Company_Code, System_Code, Code, Description, Description_Local, Sequence, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
                          values (@company_code, @system_code, @userrole_code<%= i %>, @userrole_desc<%= i %>, @userrole_desc<%= i %>, 999, 'A', @created_by, getdate(), @lastupdated_by, getdate())        

                        </string>.Value()
                    End If

                    Dim objRole As External.Role = rObjAppUser.Roles(i)

                    sqlCmd.Parameters.AddWithValue("@userrole_code" & i, objRole.Role_Code)
                    ' Ensure that Role_Desc does not exceed 100 characters
                    Dim roleDesc As String = If(objRole.Role_Desc.Length > 100, objRole.Role_Desc.Substring(0, 100), objRole.Role_Desc)

                    sqlCmd.Parameters.AddWithValue("@userrole_desc" & i, roleDesc)
                    'sqlCmd.Parameters.AddWithValue("@userrole_desc" & i, objRole.Role_Desc)
                    sqlCmd.Parameters.AddWithValue("@active_from" & i, IIf(String.IsNullOrEmpty(objRole.Active_From), DBNull.Value, objRole.Active_From))
                    sqlCmd.Parameters.AddWithValue("@active_until" & i, IIf(String.IsNullOrEmpty(objRole.Active_Until), DBNull.Value, objRole.Active_Until))

                    sqlCmd.CommandText = strSQL
                    sqlCmd.ExecuteNonQuery()

                    strSQL = <string>
                        delete ExternalApp_UserRole where Company_Code = @company_code and System_Code = @system_code and User_ID = @user_id and UserRole_Code = @userrole_code<%= i %>

                        insert into ExternalApp_UserRole (
                          Company_Code, System_Code, User_ID, UserRole_Code, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date, Active_From, Active_Until
                        ) values (
                          @company_code, @system_code, @user_id, @userrole_code<%= i %>,@created_by, getdate(), @lastupdated_by, getdate(), @active_from<%= i %>, @active_until<%= i %>
                        )

                    </string>.Value()

                    sqlCmd.CommandText = strSQL
                    sqlCmd.ExecuteNonQuery()

                Next
            End If


            trnSQL.Commit()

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
        Catch ex1 As Exception
            rObjMessage.MsgCode = "InsertUpdateExternalUser"
            rObjMessage.MsgType = "E"
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub InsertUpdateRequestUser(ByVal rObjExternal As External, ByRef rObjMessage As MessageObject)

        'this is to store user info for particular request

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
          Delete Request_User where Company_Code = @company_code and Request_ID = @request_id

        	Insert Into Request_User ( 
            Company_Code, 
            Request_ID, 
            User_ID, 
            User_Name, 
            Email, 
            Status, 
            Attributes,
            Active_From,
            Active_Until
          ) Values (
        	  @company_code, 
        	  @request_id, 
            @user_id, 
        	  @user_name, 
        	  @email, 
        	  @status,
            @attributes,
            @active_from,
            @active_until
          ) 
      </string>.Value()

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjExternal.Company_Code)
            sqlCmd.Parameters.AddWithValue("@system_code", rObjExternal.System_Code)
            sqlCmd.Parameters.AddWithValue("@request_id", rObjExternal.Request_ID)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjExternal.User_ID)
            sqlCmd.Parameters.AddWithValue("@user_name", rObjExternal.User_Name)
            sqlCmd.Parameters.AddWithValue("@email", rObjExternal.Email)
            sqlCmd.Parameters.AddWithValue("@status", rObjExternal.Status_User)
            sqlCmd.Parameters.AddWithValue("@attributes", rObjExternal.Attributes)
            sqlCmd.Parameters.AddWithValue("@active_from", IIf(String.IsNullOrEmpty(rObjExternal.Active_From), DBNull.Value, rObjExternal.Active_From))
            sqlCmd.Parameters.AddWithValue("@active_until", IIf(String.IsNullOrEmpty(rObjExternal.Active_Until), DBNull.Value, rObjExternal.Active_Until))
            sqlCmd.Parameters.AddWithValue("@created_by", rObjExternal.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjExternal.LastUpdated_By)

            If Not rObjExternal.Roles Is Nothing Then
                strSQL &= "delete Request_UserRole where Company_Code = @company_code and Request_ID = @request_id "

                For i As Integer = 0 To rObjExternal.Roles.Count - 1
                    If rObjExternal.System_ID <> "EXTERNAL" Then
                        strSQL &= <string> 

            if exists(select top 1 1 from ExternalApp_Master_UserRole where Company_Code = @company_code and System_Code = @system_code and Code = @userrole_code<%= i %>)
              update ExternalApp_Master_UserRole set Description = @userrole_desc<%= i %>, Status = 'A' where Company_Code = @company_code and System_Code = @system_code and Code = @userrole_code<%= i %>
            else
              insert into ExternalApp_Master_UserRole (Company_Code, System_Code, Code, Description, Description_Local, Sequence, Status, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date)
              values (@company_code, @system_code, @userrole_code<%= i %>, @userrole_desc<%= i %>, @userrole_desc<%= i %>, 999, 'A', @created_by, getdate(), @lastupdated_by, getdate())        

            </string>.Value()
                    End If

                    strSQL &= <string> 

            insert into Request_UserRole (
              Company_Code, Request_ID, UserRole_Code, UserRole_Desc, Active_From, Active_Until
            ) values (
              @company_code, @request_id, @userrole_code<%= i %>, @userrole_desc<%= i %>, @active_from<%= i %>, @active_until<%= i %>
            )

          </string>.Value()

                    Dim objRole As External.Role = rObjExternal.Roles(i)
                    sqlCmd.Parameters.AddWithValue("@userrole_code" & i, objRole.Role_Code)

                    ' Ensure that Role_Desc does not exceed 100 characters
                    Dim roleDesc As String = If(objRole.Role_Desc.Length > 100, objRole.Role_Desc.Substring(0, 100), objRole.Role_Desc)

                    sqlCmd.Parameters.AddWithValue("@userrole_desc" & i, roleDesc)

                    'sqlCmd.Parameters.AddWithValue("@userrole_desc" & i, objRole.Role_Desc)
                    sqlCmd.Parameters.AddWithValue("@active_from" & i, IIf(String.IsNullOrEmpty(objRole.Active_From), DBNull.Value, objRole.Active_From))
                    sqlCmd.Parameters.AddWithValue("@active_until" & i, IIf(String.IsNullOrEmpty(objRole.Active_Until), DBNull.Value, objRole.Active_Until))
                Next
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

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
        Catch ex1 As Exception
            rObjMessage.MsgCode = "InsertUpdateExternalUser"
            rObjMessage.MsgType = "E"
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub DeleteRequestUser(ByVal rObjExternal As External, ByRef rObjMessage As MessageObject)

        'this is to store user info for particular request

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
          Delete Request_User where Company_Code = @company_code and Request_ID = @request_id

      </string>.Value()

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjExternal.Company_Code)
            sqlCmd.Parameters.AddWithValue("@request_id", rObjExternal.Request_ID)



            sqlCmd.CommandText = strSQL
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordUser"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "DeleteRequestUser"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
            Throw
        Catch ex1 As Exception
            rObjMessage.MsgCode = "DeleteRequestUser"
            rObjMessage.MsgType = "E"
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Function get_EAS_RequestUser_Inactive() As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                      ---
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


            strSQL = <string>
                select e.Emp_ID from Employee_Head e
                left join Request_User r on r.User_ID = e.Emp_ID and r.Request_ID = 'EAS_' + e.Emp_ID
                where e.Status = 'I'
                and ISNULL(r.User_ID,'') = ''

              </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException

        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis


    End Function

    Public Shared Function get_EAS_RequestUser_Active() As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                      ---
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


            strSQL = <string>
                select e.Emp_ID from Request_User r
                left join Employee_Head e on e.Emp_ID = r.User_ID
                where r.Request_ID like 'EAS_%'
                and e.Status not in ('I')
                and ISNULL(e.Emp_ID,'') not in ('')

              </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException

        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis


    End Function
#End Region


End Class
