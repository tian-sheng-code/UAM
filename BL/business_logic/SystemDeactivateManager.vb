Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Web

Public Class SystemDeactivateManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods"

  Private Shared Function CacheSettingSystemDeactivate(ByVal rStrSection As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set OrgStruct Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------

    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

  End Function

  Public Shared Function GetSystemDeactivateObjectProperty() As SystemDeactivate

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Employee property.               ---
    '-----------------------------------------------------------------------------------------

    Dim obj As SystemDeactivate = New SystemDeactivate()
    obj.Section_ID = "SYSTEMDEACTIVATE"

    Return obj

  End Function

  Public Shared Function GetAutoSystemDeactivateCode(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix

  End Function

  Public Shared Function GetSystemDeactivate(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As SystemDeactivate

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item                                                       ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemDeactivate As SystemDeactivate = Nothing

    Try

      rObjMessage = New MessageObject()
      objSystemDeactivate = SystemDeactivateDB.GetSystemDeactivate(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rObjMessage)

      If objSystemDeactivate Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If

    Catch ex As Exception
    End Try

    Return objSystemDeactivate
  End Function


    Public Shared Function GetSystemDeactivates(ByVal rStrSystemCode As String, ByVal rStrSystemDescription As String, ByVal rStrSystemTemplate As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemDeactivate)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstSystemDeactivate As List(Of SystemDeactivate) = New List(Of SystemDeactivate)

    Try

      rObjMessage = New MessageObject()
      lstSystemDeactivate = GetSystemDeactivates(GeneralManager.GetConnectionString, rStrSystemCode, rStrSystemDescription, rStrSystemTemplate, rStrStatus, rObjMessage, rStrSort)

    Catch ex As Exception
    End Try

    Return lstSystemDeactivate

  End Function

  Public Shared Function GetSystemDeactivates(ByVal rStrConnString As String, ByVal rStrSystemCode As String, ByVal rStrSystemDescription As String, ByVal rStrSystemTemplate As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemDeactivate)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstSystemDeactivate As List(Of SystemDeactivate) = New List(Of SystemDeactivate)

    Try

      rObjMessage = New MessageObject()
      lstSystemDeactivate = SystemDeactivateDB.GetSystemDeactivates(rStrConnString, GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrSystemDescription, rStrSystemTemplate, rStrStatus, rObjMessage, rStrSort)

    Catch ex As Exception
    End Try

    Return lstSystemDeactivate

  End Function

  Public Shared Function InsertUpdateSystemDeactivate(ByVal rObjSystemDeactivate As SystemDeactivate) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjSystemDeactivate.Created_By = GeneralManager.GetCurrentUserID
      rObjSystemDeactivate.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call SystemDeactivateDB.InsertUpdateSystemDeactivate(rObjSystemDeactivate, objMessage)

      CacheManager.RemoveCache(SystemDeactivateManager.CacheSettingSystemDeactivate(SystemDeactivateManager.GetSystemDeactivateObjectProperty().Section_ID))
      '--- release lock
      If (rObjSystemDeactivate.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjSystemDeactivate.Company_Code
        objLocking.Section_ID = rObjSystemDeactivate.Section_ID
        objLocking.Record_ID = rObjSystemDeactivate.System_Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

    Catch ex As SqlException
    End Try

    Return objMessage
  End Function

  Public Shared Function DeleteSystemDeactivate(ByVal rObjSystemDeactivate As SystemDeactivate) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call SystemDeactivateDB.DeleteSystemDeactivate(rObjSystemDeactivate, objMessage)
      CacheManager.RemoveCache(SystemDeactivateManager.CacheSettingSystemDeactivate(SystemDeactivateManager.GetSystemDeactivateObjectProperty().Section_ID))

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjSystemDeactivate.Company_Code
      objLocking.Section_ID = rObjSystemDeactivate.Section_ID
      objLocking.Record_ID = rObjSystemDeactivate.System_Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

    Catch ex As Exception
    End Try

    Return objMessage

  End Function

#End Region

#Region "account deactivation"

  Public Shared Sub DeactivateEmployeeSystemAccount(ByVal rStrEmpID As String, ByVal rBlnKeepEmailInDistributionList As Boolean)

    Dim objEmployee As Employee = EmployeeManager.GetEmployee(rStrEmpID, Nothing)
    If objEmployee Is Nothing Then objEmployee = New Employee()

    Dim lstSystem As List(Of SystemDeactivate) = GetSystemDeactivates("", "", "", GeneralManager.GetStatusActive, Nothing, "")
    Dim lstResult As New List(Of String)
    Dim blnHasError As Boolean = False
    Dim strEmailMsg As String = "<table border='1'>" _
                                & "<tr style='valign:top'><td>Employee ID</td><td>" & HttpUtility.HtmlEncode(objEmployee.Employee_ID) & "</td></tr>" _
                                & "<tr style='valign:top'><td>Employee Name</td><td>" & HttpUtility.HtmlEncode(objEmployee.Employee_Name) & "</td></tr>" _
                                & "<tr style='valign:top'><td>Company</td><td>" & HttpUtility.HtmlEncode(objEmployee.OrgStruct_Short_Name) & "</td></tr>" _
                                & "<tr style='valign:top'><td>Join Date</td><td>" & HttpUtility.HtmlEncode(objEmployee.Joined_Date) & "</td></tr>" _
                                & "<tr style='valign:top'><td>Last Day of Service</td><td>" & objEmployee.OfficialLast_Date & "</td></tr>" _
                                & "</table>"

    strEmailMsg &= "<br><table border='1'>" _
      & "<tr style='valign:top; font-weight:bold;'><td>No</td><td>Application Name / IT Services</td><td>Status</td></tr>"
    
    For i As Integer = 0 To lstSystem.Count - 1
      Dim objSystem As SystemDeactivate = lstSystem(i)
      Dim objMessage As MessageObject = New MessageObject()
            SystemDeactivateDB.DeactivateEmployeeSystemAccount(objSystem, rStrEmpID, "", rBlnKeepEmailInDistributionList, objMessage)
            If objMessage.MsgType = "E" Then blnHasError = True
      lstResult.Add(objSystem.System_Description & ": " & objMessage.MsgBody)

      strEmailMsg &= "<tr style='valign:top'><td>" & (i + 1) & "</td><td>" _
        & HttpUtility.HtmlEncode(objSystem.System_Description) & "</td><td>" _
        & HttpUtility.HtmlEncode(objMessage.MsgBody).Replace(vbNewLine, "<BR>") & "</td></tr>"
    Next

    strEmailMsg &= "</table>"

    Dim strMessage As String = "-- System Deactivation for " & rStrEmpID & " --" & vbNewLine & String.Join(vbNewLine, lstResult)
    GeneralManager.Log(strMessage)

        'If blnHasError Then
        Dim strSubject As String = GeneralManager.GetCompanyGroup() & " System Deactivation " & IIf(blnHasError, "Error ", "") & "for " & rStrEmpID

        Dim rObjMessage = New MessageObject()
        Dim strRecipients As String = ""

        Dim lstUser As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupITADMIN, rObjMessage, "", GeneralManager.GetStatusActive)
        For i = 0 To lstUser.Count - 1
            If strRecipients = "" Then
                strRecipients = lstUser(i).Email
            Else
                strRecipients = strRecipients & ";" & lstUser(i).Email
            End If
        Next

        If strRecipients <> "" Then
            GeneralManager.SendEmail(GeneralManager.GetEmailAddress, strRecipients, "", "", strSubject, strEmailMsg, "X", rStrEmpID)
        End If

        'End If
    End Sub

    Public Shared Sub DeactivateEmployeeSystemAccount_NoneUAM()

        Try

            Dim lstUserDeactivate As List(Of UserDeactivate) = SystemDeactivateDB.getExternalApp_ExternalUserDeactivation(GeneralManager.GetConnectionString)

            If Not (lstUserDeactivate.Count > 0) Then
                Return
            End If

            Dim lstSystem As List(Of SystemDeactivate) = GetSystemDeactivates("", "", "", GeneralManager.GetStatusActive, Nothing, "")

            Dim ls_ExternalApp_NoneUAMEmployee As List(Of String) = GeneralManager.getExternalApp_NoneUAMEmployee.Split("|").ToList()

            If (ls_ExternalApp_NoneUAMEmployee.Count > 0) Then
                lstSystem = lstSystem.Where(Function(x) ls_ExternalApp_NoneUAMEmployee.Contains(x.System_Code)).ToList()
            End If


            For Each objuser In lstUserDeactivate

                objuser.Status = "S"

                Dim lstResult As New List(Of String)
                Dim blnHasError As Boolean = False
                Dim strEmailMsg As String = "<table border='1'>" _
                                            & "<tr style='valign:top'><td>Employee ID</td><td>" & HttpUtility.HtmlEncode(objuser.Emp_ID) & "</td></tr>" _
                                            & "<tr style='valign:top'><td>Employee Name</td><td>" & HttpUtility.HtmlEncode(objuser.Emp_Name) & "</td></tr>" _
                                            & "<tr style='valign:top'><td>Employee Email</td><td>" & HttpUtility.HtmlEncode(objuser.Emp_Email) & "</td></tr>" _
                                            & "</table>"

                strEmailMsg &= "<br><table border='1'>" _
                  & "<tr style='valign:top; font-weight:bold;'><td>No</td><td>Application Name / IT Services</td><td>Status</td></tr>"

                For i As Integer = 0 To lstSystem.Count - 1
                    Dim objSystem As SystemDeactivate = lstSystem(i)
                    Dim objMessage As MessageObject = New MessageObject()
                    SystemDeactivateDB.DeactivateEmployeeSystemAccount(objSystem, objuser.Emp_ID, objuser.Emp_Email, False, objMessage)
                    If objMessage.MsgType = "E" Then
                        objuser.Status = "F"
                        objuser.Remark = objuser.Remark + "[" + objSystem.System_Description & ": " & objMessage.MsgBody + "] "
                        blnHasError = True
                    End If
                    lstResult.Add(objSystem.System_Description & ": " & objMessage.MsgBody)

                    strEmailMsg &= "<tr style='valign:top'><td>" & (i + 1) & "</td><td>" _
                      & HttpUtility.HtmlEncode(objSystem.System_Description) & "</td><td>" _
                      & HttpUtility.HtmlEncode(objMessage.MsgBody).Replace(vbNewLine, "<BR>") & "</td></tr>"
                Next

                strEmailMsg &= "</table>"

                Dim ls As New List(Of UserDeactivate)
                ls.Add(objuser)
                SystemDeactivateDB.InsertUpdateExternalApp_ExternalUserDeactivation(ls, Nothing)

                Dim strMessage As String = "-- System Deactivation for " & objuser.Emp_ID & " --" & vbNewLine & String.Join(vbNewLine, lstResult)

                'If blnHasError Then
                Dim strSubject As String = GeneralManager.GetCompanyGroup() & " System Deactivation " & IIf(blnHasError, "Error ", "") & "for " & objuser.Emp_ID

                Dim rObjMessage = New MessageObject()
                Dim strRecipients As String = GeneralManager.getExternalApp_NoneUAMEmployee_EmailRecipient

                If strRecipients <> "" Then
                    GeneralManager.SendEmail(GeneralManager.getExternalApp_NoneUAMEmployee_EmailSender, strRecipients, "", "", strSubject, strEmailMsg, "DeactivateEmployee", objuser.Emp_ID)
                End If

            Next

        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "DeactivateEmployeeSystemAccount_NoneUAM", ex.ToString())
        End Try



    End Sub
#End Region

End Class
