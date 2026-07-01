Imports System.DirectoryServices
Imports System.IO
Imports System.Net.NetworkInformation
Imports NPOI.SS.UserModel

Public Class ADServerManager

#Region "Public Function"

    Public Shared Function GetADServers(ByRef rObjMessage As MessageObject) As List(Of ADServer)

        '-----------------------------------------------------------------------------------------
        '---  1. This section return AD Server list.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim lstAD As List(Of ADServer) = New List(Of ADServer)

        Try

            rObjMessage = New MessageObject()
            lstAD = ADServerDB.GetServers(rObjMessage)
            Return lstAD

        Catch ex As Exception
            Return lstAD
            Throw
        End Try

    End Function

    Public Shared Function GetADUsersList(ByRef rObjMessage As MessageObject) As List(Of SystemUser)

        Dim ls_AD_Acct As New List(Of SystemUser)()
        rObjMessage = New MessageObject()

        Try

            ' Retrieve AD server list
            Dim lstAD = GetADServers(rObjMessage)
            For Each objAD In lstAD

                Try

                    Dim objRootEntry As New DirectoryEntry(objAD.AD_Server, objAD.AD_User, GeneralManager.PasswordDecryption(objAD.AD_Password))
                    Dim objADSearch As New DirectorySearcher(objRootEntry)
                    Dim lsresult As SearchResultCollection = Nothing

                    objADSearch.Filter = "(&(objectCategory=user)(objectClass=person))"
                    objADSearch.SearchScope = SearchScope.Subtree

                    objADSearch.PropertiesToLoad.Add("samaccountname")
                    objADSearch.PropertiesToLoad.Add("lastLogon")
                    objADSearch.PropertiesToLoad.Add("lastLogonTimestamp")
                    objADSearch.PropertiesToLoad.Add("userAccountControl")
                    objADSearch.PropertiesToLoad.Add("mail")
                    objADSearch.PropertiesToLoad.Add("description")
                    objADSearch.PageSize = 1000

                    Try
                        lsresult = objADSearch.FindAll()
                    Catch ex As Exception

                        ls_AD_Acct.Add(New SystemUser With {
                           .AD_Server = objAD.AD_Server,
                           .Remark = ex.Message
                       })

                        Continue For

                    End Try

                    If (lsresult IsNot Nothing) Then

                        For Each result As SearchResult In lsresult

                            Dim AdUser As New SystemUser
                            Dim isActive As Boolean = True
                            Dim lastLoginDate As DateTime = DateTime.MinValue
                            Dim lastLogonDate As DateTime = DateTime.MinValue
                            Dim lastLogonTimestampDate As DateTime = DateTime.MinValue
                            Dim remark As String = Nothing
                            Dim Email As String = Nothing
                            Dim EmpId As String = Nothing

                            Dim userName As String = If(result.Properties.Contains("samaccountname"), result.Properties("samaccountname")(0).ToString(), String.Empty)
                            AdUser.AD_Acct = userName
                            AdUser.AD_Server = objAD.AD_Server

                            Try

                                If result.Properties.Contains("lastLogon") AndAlso result.Properties("lastLogon")(0) IsNot Nothing Then
                                    Try
                                        Dim lastLogon As Long = CLng(result.Properties("lastLogon")(0))
                                        If lastLogon > 0 Then
                                            lastLogonDate = DateTime.FromFileTimeUtc(lastLogon)
                                        End If
                                    Catch ex As Exception
                                    End Try
                                End If

                                If result.Properties.Contains("lastLogonTimestamp") AndAlso result.Properties("lastLogonTimestamp")(0) IsNot Nothing Then
                                    Try
                                        Dim lastLogonTimestamp As Long = CLng(result.Properties("lastLogonTimestamp")(0))
                                        If lastLogonTimestamp > 0 Then
                                            lastLogonTimestampDate = DateTime.FromFileTimeUtc(lastLogonTimestamp)
                                        End If
                                    Catch ex As Exception
                                    End Try
                                End If

                                If lastLogonDate > lastLogonTimestampDate Then
                                    lastLoginDate = lastLogonDate
                                    AdUser.AD_LastLogon = lastLoginDate
                                Else
                                    If lastLogonTimestampDate > DateTime.MinValue Then
                                        lastLoginDate = lastLogonTimestampDate
                                        AdUser.AD_LastLogon = lastLoginDate
                                    End If
                                End If

                                If result.Properties.Contains("userAccountControl") Then
                                    Dim userAccountControl As Integer = CInt(result.Properties("userAccountControl")(0))
                                    isActive = (userAccountControl And 2) = 0
                                    AdUser.AD_Status = If(isActive, "Active", "Inactive")
                                End If

                                If result.Properties.Contains("description") Then
                                    EmpId = result.Properties("description")(0).ToString()
                                    AdUser.EmpID = EmpId
                                End If

                                If result.Properties.Contains("mail") Then

                                    Try
                                        Dim mailAddress As New System.Net.Mail.MailAddress(result.Properties("mail")(0).ToString())
                                        Email = result.Properties("mail")(0).ToString()
                                        AdUser.Email = Email
                                    Catch ex As FormatException
                                    End Try

                                End If

                            Catch ex As Exception
                                AdUser.Remark = ex.Message
                            End Try

                            ls_AD_Acct.Add(AdUser)

                        Next
                    End If


                Catch ex As Exception
                    GeneralManager.Log($"GetADUsersList : [" + objAD.AD_Server + "] {ex.ToString()}")
                End Try

            Next

            ls_AD_Acct = ls_AD_Acct.OrderBy(Function(ls) ls.AD_Acct).ThenBy(Function(ls) ls.AD_Server).ToList()

        Catch ex As Exception
            GeneralManager.Log($"GetADUsersList {ex.ToString()}")
        End Try

        Return ls_AD_Acct


    End Function
    Public Shared Sub GenADUserList(ByRef rObjMessage As MessageObject, ByVal isEmail As Boolean, ByVal EmailAddress As String)

        Dim strInstance = "UAM_UAT"
        Dim strConn_UAT = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstance), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstance), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstance), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstance)))

        Try

            If (isEmail) Then

                Dim dt_excel = EmployeeDB.GetADUserList(strConn_UAT, Nothing)
                If (dt_excel IsNot Nothing) Then
                    GeneralManager.GenerateExcel_byDt(dt_excel, "ADUserList", EmailAddress)
                End If
            Else

                Dim ls_EmpStatus = GeneralManager.getFullUAMEmployeeList()
                ls_EmpStatus = ls_EmpStatus.OrderBy(Function(ls) ls.EmpID).ToList()

                Dim lstAD As New List(Of ADServer)
                rObjMessage = New MessageObject()


                Dim ls_AD_Acct = GetADUsersList(rObjMessage)

                For Each adUser In ls_AD_Acct

                    Dim matchingRecord As SystemUser = Nothing

                    If Not String.IsNullOrEmpty(adUser.EmpID) Then
                        Dim empId = adUser.EmpID.ToLower().Trim()
                        matchingRecord = ls_EmpStatus.FirstOrDefault(Function(emp) _
                        Not String.IsNullOrWhiteSpace(emp.EmpID) AndAlso
                        emp.EmpID.Trim().Equals(empId, StringComparison.OrdinalIgnoreCase))

                        If matchingRecord IsNot Nothing Then
                            adUser.Remark = "EmpID Matched"
                        End If
                    End If

                    If matchingRecord Is Nothing AndAlso Not String.IsNullOrEmpty(adUser.Email) Then
                        matchingRecord = ls_EmpStatus.FirstOrDefault(Function(emp) _
                        emp.Email IsNot Nothing AndAlso
                        adUser.Email IsNot Nothing AndAlso
                        Not String.IsNullOrWhiteSpace(emp.Email) AndAlso
                        emp.Email.Trim().Equals(adUser.Email.Trim(), StringComparison.OrdinalIgnoreCase))

                        If matchingRecord IsNot Nothing Then
                            adUser.Remark = "Email Matched"
                        End If
                    End If

                    If matchingRecord Is Nothing AndAlso Not String.IsNullOrEmpty(adUser.AD_Acct) Then
                        Dim adUserAcct = adUser.AD_Acct.ToLower().Trim()
                        matchingRecord = ls_EmpStatus.FirstOrDefault(Function(emp) _
                        emp.AD_Acct IsNot Nothing AndAlso
                        Not String.IsNullOrWhiteSpace(emp.AD_Acct) AndAlso
                        emp.AD_Acct.Split("\"c).Last().Trim().Equals(adUserAcct, StringComparison.OrdinalIgnoreCase))

                        If matchingRecord IsNot Nothing Then
                            adUser.Remark = "AD Account Matched"
                        End If
                    End If

                    If matchingRecord IsNot Nothing Then

                        adUser.UserID = matchingRecord.EmpID + "||" + matchingRecord.Email + "||" + matchingRecord.AD_Acct + "||" + matchingRecord.EmpStatus

                    End If

                Next


                'db storage

                Dim dt = GeneralManager.CreateDataTable(ls_AD_Acct)

                If (dt IsNot Nothing) Then
                    If Not dt.Columns.Contains("LastUpdatedDate") Then
                        dt.Columns.Add("LastUpdatedDate", GetType(DateTime))
                    End If

                    For Each row As DataRow In dt.Rows
                        row("LastUpdatedDate") = DateTime.Now
                    Next


                    UserDB.Bulk_Insert(strConn_UAT, dt, "ADUserList")

                End If


            End If


        Catch ex As Exception
            GeneralManager.Log($"[" + GeneralManager.GetUAMSiteName + "] GenADUserList {ex.ToString()}")
        End Try

    End Sub


    Public Shared Function ValidateADUser(ByVal rStrUserAccount As String, ByRef rObjMessage As MessageObject) As Boolean

        '---------------------------------------------------------------------------------------
        '---  1. This section validate AD account.                                           ---
        '---------------------------------------------------------------------------------------

        Dim lstUser As New List(Of User)
        Dim objUserDetail As User = New User()
        Dim strFilter As String
        Dim blnResult As Boolean = False
        Dim lstAD As New List(Of ADServer)

        rObjMessage = New MessageObject()
        Try
            If GeneralManager.GetADMandatory <> "1" Then
                Return True
            End If

            lstAD = GetADServers(rObjMessage)

            For Each objAD In lstAD

                Dim objRootEntry As New DirectoryEntry(objAD.AD_Server, objAD.AD_User, GeneralManager.PasswordDecryption(objAD.AD_Password))
                Dim objADSearch As New DirectorySearcher(objRootEntry)
                Dim lstAllUsers As New List(Of String)


                ' *********************************************
                ' Connect to AD
                ' *********************************************

                Try
                    strFilter = "(&(!(userAccountControl:1.2.840.113556.1.4.803:=2))(objectCategory=user)(objectClass=person)"
                    If rStrUserAccount <> "" Then strFilter = strFilter & "(samaccountname=" & rStrUserAccount.Trim & ")"
                    strFilter = strFilter & ")"
                    objADSearch.Filter = strFilter
                    objADSearch.SearchScope = SearchScope.Subtree
                    objADSearch.PropertiesToLoad.Add("samaccountname")
                    'objADSearch.Sort.Direction = SortDirection.Ascending
                    'objADSearch.Sort.PropertyName = "samaccountname"
                    objADSearch.PageSize = 1000
                Catch ex As Exception
                    'Messagebox.Show(ex.Message)
                End Try

                Dim strUserName As String = ""

                ' *********************************************
                ' Loop through all account names in AD, and add them to combobox on load.
                ' *********************************************
                For Each result As SearchResult In objADSearch.FindAll()
                    blnResult = True
                    Exit For
                Next

                If blnResult Then Exit For

            Next 'AD Loop

        Catch ex As Exception
            rObjMessage.MsgCode = ex.Message
            rObjMessage.MsgCode = "GettingADUser"
            rObjMessage.MsgType = "E"

        End Try

        Return blnResult

    End Function

    Public Shared Function ValidateADEmail(ByVal rStrUserAccount As String, ByVal rStrEmail As String, ByRef rObjMessage As MessageObject) As Boolean
        Dim lstUser As New List(Of User)
        Dim objUserDetail As User = New User()
        Dim strFilter As String
        Dim blnResult As Boolean = False
        Dim lstAD As New List(Of ADServer)

        rObjMessage = New MessageObject()
        Try
            lstAD = GetADServers(rObjMessage)

            For Each objAD In lstAD
                Dim objRootEntry As New DirectoryEntry(objAD.AD_Server, objAD.AD_User, GeneralManager.PasswordDecryption(objAD.AD_Password))
                Dim objADSearch As New DirectorySearcher(objRootEntry)

                strFilter = "(&(!(userAccountControl:1.2.840.113556.1.4.803:=2))(objectCategory=user)(objectClass=person)"
                If rStrUserAccount <> "" AndAlso rStrEmail <> "" Then
                    strFilter &= "(&(samaccountname=" & rStrUserAccount.Trim & ")(mail=" & rStrEmail.Trim & "))"
                ElseIf rStrUserAccount <> "" Then
                    strFilter &= "(samaccountname=" & rStrUserAccount.Trim & ")"
                ElseIf rStrEmail <> "" Then
                    strFilter &= "(mail=" & rStrEmail.Trim & ")"
                End If
                strFilter &= ")"

                objADSearch.Filter = strFilter
                objADSearch.SearchScope = SearchScope.Subtree
                objADSearch.PropertiesToLoad.Add("samaccountname")

                Dim strUserName As String = ""

                ' Loop through all account names or emails in AD to find the user
                For Each result As SearchResult In objADSearch.FindAll()
                    blnResult = True
                    Exit For
                Next

                If blnResult Then Exit For
            Next 'AD Loop

        Catch ex As Exception
            rObjMessage.MsgCode = ex.Message
            rObjMessage.MsgCode = "GettingADUser"
            rObjMessage.MsgType = "E"
        End Try

        Return blnResult
    End Function


    Public Shared Function GetADUser(ByVal rStrUserAccount As String, ByVal rObjMessage As MessageObject) As User
        Dim objUserDetail As User = Nothing
        Dim strFilter As String
        Dim lstAD As New List(Of ADServer)

        Dim rStrUserAccName As String = ""
        Dim strFirstName As String = ""
        Dim strLastName As String = ""
        Dim strAccountName As String = ""
        Dim strEmail As String = ""
        Dim strDepartment As String = ""
        Dim strJobTitle As String = ""
        Dim strContactNo As String = ""
        Dim strEmployeeID As String = ""
        Dim strDescription As String = ""
        Dim strOtherEmployeeID As String = ""
        Dim blnFound As Boolean = False

        rObjMessage = New MessageObject()
        Try

            lstAD = GetADServers(rObjMessage)

            For Each objAD In lstAD

                Dim objRootEntry As New DirectoryEntry(objAD.AD_Server, objAD.AD_User, GeneralManager.PasswordDecryption(objAD.AD_Password))
                Dim objADSearch As New DirectorySearcher(objRootEntry)

                ' *********************************************
                ' Connect to AD
                ' *********************************************
                Try
                    strFilter = "(&(!(userAccountControl:1.2.840.113556.1.4.803:=2))(objectCategory=user)(objectClass=person)"
                    'If rStrEmployeeID <> "" Then strFilter = strFilter & "(|(Description=*" & rStrEmployeeID & ")(EmployeeID=*" & rStrEmployeeID & "))"
                    If rStrUserAccount <> "" Then strFilter = strFilter & "(samaccountname=*" & rStrUserAccount & "*)"
                    strFilter = strFilter & ")"
                    objADSearch.Filter = strFilter
                    objADSearch.SearchScope = SearchScope.Subtree
                    objADSearch.PropertiesToLoad.Add("samaccountname")
                    'objADSearch.Sort.Direction = SortDirection.Ascending
                    'objADSearch.Sort.PropertyName = "samaccountname"
                    objADSearch.PageSize = 1000
                Catch ex As Exception
                    'Messagebox.Show(ex.Message)
                End Try

                For Each result As SearchResult In objADSearch.FindAll()
                    blnFound = True
                    Exit For
                Next

                ' *********************************************
                ' Add their name/surname to a string.
                ' *********************************************
                If blnFound Then
                    Dim objResult As SearchResult = objADSearch.FindOne()
                    Try
                        rStrUserAccName = CStr(objResult.Properties("samaccountname")(0))
                    Catch ex As Exception
                        rStrUserAccName = ""
                    End Try
                    Try
                        strFirstName = CStr(objResult.Properties("givenName")(0))
                    Catch ex As Exception
                        strFirstName = ""
                    End Try
                    Try
                        If objResult.Properties("sn") IsNot Nothing Then
                            strLastName = " " & objResult.Properties("sn")(0).ToString()
                        Else
                            strLastName = " "
                        End If
                    Catch ex As Exception
                        strLastName = ""
                    End Try

                    Try
                        If objResult.Properties("title") IsNot Nothing Then
                            strJobTitle = "" & objResult.Properties("title")(0).ToString()
                        End If
                    Catch ex As Exception
                        strJobTitle = ""
                    End Try

                    Try
                        If objResult.Properties("Description") IsNot Nothing Then
                            strDescription = "" & objResult.Properties("Description")(0).ToString()
                        End If
                    Catch ex As Exception
                        strDescription = ""
                    End Try

                    Try
                        If objResult.Properties("EmployeeID") IsNot Nothing Then
                            strOtherEmployeeID = "" & objResult.Properties("EmployeeID")(0).ToString()
                        End If
                    Catch ex As Exception
                        strOtherEmployeeID = ""
                    End Try

                    Try
                        If objResult.Properties("mail") IsNot Nothing Then
                            strEmail = "" & objResult.Properties("mail")(0).ToString()
                        End If
                    Catch ex As Exception
                        strEmail = ""
                    End Try

                    Try
                        If objResult.Properties("telephoneNumber") IsNot Nothing Then
                            strContactNo = "" & objResult.Properties("telephoneNumber")(0).ToString()
                        End If
                    Catch ex As Exception
                        strContactNo = ""
                    End Try

                    Try
                        If objResult.Properties("department") IsNot Nothing Then
                            strDepartment = "" & objResult.Properties("department")(0).ToString()
                        End If
                    Catch ex As Exception
                        strDepartment = ""
                    End Try

                    objUserDetail = New User()
                    objUserDetail.User_Name = strFirstName & " " & strLastName
                    objUserDetail.Email = strEmail
                    objUserDetail.Status_Desc = rStrUserAccName
                    objUserDetail.Employee_ID = strDescription
                    objUserDetail.Group_Code = strOtherEmployeeID
                    objUserDetail.Group_Desc = strDepartment
                    objUserDetail.Section_ID = strContactNo
                    objUserDetail.Section_Desc = strJobTitle
                    Exit For
                End If
            Next

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingADUser"
            rObjMessage.MsgType = "E"
            'Throw
        End Try

        Return objUserDetail

    End Function

#End Region

End Class
