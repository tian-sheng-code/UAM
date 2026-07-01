Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class OrgStructManager


#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Private Methods"

  Private Shared Function CacheSettingOrgStruct(ByVal rStrSection As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set OrgStruct Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------

    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

  End Function

#End Region

#Region "Public Methods"

  Public Shared Function GetOrgStructs(ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of OrgStruct)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstOrgStruct As List(Of OrgStruct) = New List(Of OrgStruct)

    Try

      rObjMessage = New MessageObject()
      lstOrgStruct = OrgStructDB.GetOrgStructs(GeneralManager.GetCurrentCompanyCode, rStrCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstOrgStruct

    Catch ex As Exception
      Return lstOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function GetSYS_OrgStructHeadStatus(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a OrgStruct record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = Nothing

    Try

      rObjMessage = New MessageObject()
      objOrgStruct = OrgStructDB.GetSYS_OrgStructHeadStatus(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return objOrgStruct

    Catch ex As Exception
      Return objOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function GetOrgStruct(ByVal rStrCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a OrgStruct record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = Nothing

    Try

      rObjMessage = New MessageObject()
      objOrgStruct = OrgStructDB.GetOrgStruct(GeneralManager.GetCurrentCompanyCode, rStrCode, rStrConnString, rObjMessage)
      Return objOrgStruct

    Catch ex As Exception
      Return objOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function GetOrgStruct(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As OrgStruct
    Dim objOrgStruct As OrgStruct = Nothing

    Try
      objOrgStruct = GetOrgStruct(rStrCode, GeneralManager.GetConnectionString, rObjMessage)
      Return objOrgStruct
    Catch ex As Exception
      Return objOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function GetOrgStructByName(ByVal rStrName As String, ByRef rObjMessage As MessageObject) As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a OrgStruct record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = Nothing

    Try

      rObjMessage = New MessageObject()
      objOrgStruct = GetOrgStructByName(rStrName, GeneralManager.GetConnectionString, rObjMessage)
      Return objOrgStruct

    Catch ex As Exception
      Return objOrgStruct
      Throw
    End Try

  End Function

    Public Shared Function GetOrgStructByName(ByVal rStrName As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As OrgStruct

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a OrgStruct record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct = Nothing

        Try

            rObjMessage = New MessageObject()
            objOrgStruct = OrgStructDB.GetOrgStructByName(GeneralManager.GetCurrentCompanyCode, rStrName, rStrConnString, rObjMessage)
            Return objOrgStruct

        Catch ex As Exception
            Return objOrgStruct
            Throw
        End Try

    End Function

    Public Shared Function GetOrgStructByDesc(ByVal rStrName As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As OrgStruct

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a OrgStruct record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objOrgStruct As OrgStruct = Nothing

        Try

            rObjMessage = New MessageObject()
            objOrgStruct = OrgStructDB.GetOrgStructByDesc(GeneralManager.GetCurrentCompanyCode, rStrName, rStrConnString, rObjMessage)
            Return objOrgStruct

        Catch ex As Exception
            Return objOrgStruct
            Throw
        End Try

    End Function

    Public Shared Function GetOrgStructObjectProperty() As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of OrgStruct property.               ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = New OrgStruct()
    objOrgStruct.Section_ID = "ORGSTRUCTHEAD"

    Return objOrgStruct

  End Function

  Public Shared Function GetOrgStructCreationLastUpdated(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets OrgStruct audit information.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = Nothing

    Try

      rObjMessage = New MessageObject()
      objOrgStruct = OrgStructDB.GetOrgStructCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      objOrgStruct.Creation_Date = Format(Convert.ToDateTime(objOrgStruct.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objOrgStruct.LastUpdated_Date = Format(Convert.ToDateTime(objOrgStruct.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

      Return objOrgStruct

    Catch ex As Exception
      Return objOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateOrgStruct(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      'rObjOrgStruct.OrgStruct_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjOrgStruct.OrgStruct_Code), rObjOrgStruct.OrgStruct_Code)
      rObjOrgStruct.Created_By = GeneralManager.GetCurrentUserID
      rObjOrgStruct.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call OrgStructDB.InsertUpdateOrgStruct(rObjOrgStruct, objMessage)
      CacheManager.RemoveCache(OrgStructManager.CacheSettingOrgStruct(OrgStructManager.GetOrgStructObjectProperty().Section_ID))
      '--- release lock
      If (rObjOrgStruct.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjOrgStruct.Company_Code
        objLocking.Section_ID = OrgStructManager.GetOrgStructObjectProperty().Section_ID
        objLocking.Record_ID = rObjOrgStruct.OrgStruct_Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteOrgStruct(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call OrgStructDB.DeleteOrgStruct(rObjOrgStruct, objMessage)
      CacheManager.RemoveCache(OrgStructManager.CacheSettingOrgStruct(OrgStructManager.GetOrgStructObjectProperty().Section_ID))
      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjOrgStruct.Company_Code
      objLocking.Section_ID = OrgStructManager.GetOrgStructObjectProperty().Section_ID
      objLocking.Record_ID = rObjOrgStruct.OrgStruct_Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetOrgStructList() As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------



    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = OrgStructDB.GetOrgStructList(GeneralManager.GetCurrentCompanyCode, objMessage)
    Return dtsThis

  End Function


  Public Shared Function GetOrgStructListWithFilter(ByVal IsEmployeeCompany As Boolean, ByVal IsBankTokenCompany As Boolean, ByVal IsLocalOperationCompany As Boolean, ByVal rStrBankCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------



    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = OrgStructDB.GetOrgStructListWithFilter(GeneralManager.GetCurrentCompanyCode, IsEmployeeCompany, IsBankTokenCompany, IsLocalOperationCompany, rStrBankCode, objMessage)
    Return dtsThis

  End Function


  Public Shared Function GetOrgStructByHODList() As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------



    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing
    Dim objEmployee As Employee = New Employee
    Dim strUserID As String = GeneralManager.GetCurrentUserID

    objMessage = New MessageObject()

    If UserManager.GetUserGroup(strUserID, GeneralManager.GetGroupAllModules, objMessage) IsNot Nothing Then
      dtsThis = OrgStructDB.GetOrgStructList(GeneralManager.GetCurrentCompanyCode, objMessage)
    ElseIf UserManager.GetUserGroup(strUserID, GeneralManager.GetGroupLimitedAdmin, objMessage) IsNot Nothing Then
      dtsThis = OrgStructDB.GetOrgStructList(GeneralManager.GetCurrentCompanyCode, objMessage)
    ElseIf UserManager.GetUserGroup(strUserID, GeneralManager.GetGroupTopManagement, objMessage) IsNot Nothing Then
      dtsThis = OrgStructDB.GetOrgStructList(GeneralManager.GetCurrentCompanyCode, objMessage)
    Else
      objEmployee = EmployeeManager.GetEmployeeInformation(strUserID, objMessage)
      If objEmployee.PositionType_Code = GeneralManager.GetPositionHOD Then
        dtsThis = OrgStructDB.GetOrgStructL(GeneralManager.GetCurrentCompanyCode, objEmployee.OrgStruct_Code, objMessage)
      End If
    End If


    Return dtsThis

  End Function

  Public Shared Function GetSYS_OrgStructHeadStatusList() As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim strCacheList As String = OrgStructManager.CacheSettingOrgStruct(OrgStructManager.GetOrgStructObjectProperty().Section_ID)

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    If CacheManager.HasKey(strCacheList) Then
      Return CType(CacheManager.GetCache(strCacheList), DataSet)
    Else
      dtsThis = OrgStructDB.GetSYS_OrgStructHeadStatusList(GeneralManager.GetCurrentCompanyCode, objMessage)
      CacheManager.AddCache(strCacheList, dtsThis, GeneralManager.GetDropDownTimeSpanMinuteConfig)
      Return dtsThis
    End If

  End Function

  Public Shared Function IsOrgStructInUsed(ByVal rStrOrgStructCode As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a SystemAccess record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim blnResult As Boolean = True
    Try

      rObjMessage = New MessageObject()
      blnResult = OrgStructDB.IsOrgStructInUsed(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rObjMessage)
      Return blnResult

    Catch ex As Exception
      Return blnResult
      Throw
    End Try

  End Function

#End Region

#Region "Public Methods (Department)"

  Public Shared Function GetOrgStructDeptList(ByVal rStrOrgStructCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------



    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = OrgStructDB.GetOrgStructDeptList(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetOrgStructDepts(ByVal rStrOrgStructCode As String, ByVal rStrOrgStructName As String, ByVal rStrDepartmentName As String, ByVal rStrStatus As String, ByVal rStrSystemCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of OrgStruct)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstOrgStruct As List(Of OrgStruct) = New List(Of OrgStruct)

    Try

      rObjMessage = New MessageObject()
      lstOrgStruct = OrgStructDB.GetOrgStructDepts(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrOrgStructName, rStrDepartmentName, rStrSystemCode, rStrStatus, rStrConnString, rObjMessage, rStrSort)
      Return lstOrgStruct

    Catch ex As Exception
      Return lstOrgStruct
      Throw
    End Try

  End Function


  Public Shared Function GetOrgStructDepts(ByVal rStrOrgStructCode As String, ByVal rStrOrgStructName As String, ByVal rStrDepartmentName As String, ByVal rStrStatus As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of OrgStruct)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstOrgStruct As List(Of OrgStruct) = New List(Of OrgStruct)

    Try

      rObjMessage = New MessageObject()
      lstOrgStruct = GetOrgStructDepts(rStrOrgStructCode, rStrOrgStructName, rStrDepartmentName, rStrStatus, rStrSystemCode, GeneralManager.GetConnectionString, rObjMessage, rStrSort)
      Return lstOrgStruct

    Catch ex As Exception
      Return lstOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function GetOrgStructDept(ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByRef rObjMessage As MessageObject) As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a OrgStruct record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = Nothing

    Try

      rObjMessage = New MessageObject()
      objOrgStruct = OrgStructDB.GetOrgStructDept(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrDeptCode, rObjMessage)
      Return objOrgStruct

    Catch ex As Exception
      Return objOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateOrgStructDept(ByVal rObjOrgStruct As OrgStruct, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      'rObjOrgStruct.OrgStruct_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjOrgStruct.OrgStruct_Code), rObjOrgStruct.OrgStruct_Code)
      rObjOrgStruct.Created_By = GeneralManager.GetCurrentUserID
      rObjOrgStruct.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call OrgStructDB.InsertUpdateOrgStructDept(rObjOrgStruct, rStrConnString, objMessage)
      CacheManager.RemoveCache(OrgStructManager.CacheSettingOrgStruct(OrgStructManager.GetOrgStructObjectProperty().Section_ID))

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateOrgStructDept(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      objMessage = InsertUpdateOrgStructDept(rObjOrgStruct, GeneralManager.GetConnectionString)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetHTMLDepartmentUpdateRow(ByVal rStrAction As String, ByVal rStrValue As String, ByVal rStrBackColor As String) As String
    Return "<tr valign=top style ='background-color: " & rStrBackColor & ";'><td width=150>" & rStrAction & "</td><td width=550>" & rStrValue & "</td></tr>"
  End Function

  Public Shared Function GetHTMLDepartmentUpdateList(ByVal rStrOrgStructName As String, ByVal rDsDepartmentUpdate As DataSet) As String
    Dim strHtml As String = ""
    Dim strBackColor1 As String = "#fde783"
    Dim strBackColor2 As String = "white"
    Dim lstChanges As List(Of String) = Nothing

    If rDsDepartmentUpdate Is Nothing Then Return strHtml.ToString()
    If rDsDepartmentUpdate.Tables.Count = 0 Then Return strHtml.ToString()
    If rDsDepartmentUpdate.Tables(0) Is Nothing Then Return strHtml.ToString()
    If rDsDepartmentUpdate.Tables(0).Rows.Count = 0 Then Return strHtml.ToString()

    Dim dtList As DataTable = rDsDepartmentUpdate.Tables(0)

    strHtml = strHtml & "<br><br><b><u>Department Update</u></b><br>"

    strHtml = strHtml & "<br> Company: " & rStrOrgStructName & " <br><br>"
    strHtml = strHtml & "<table border='1' bordercolor='BLACK' cellpadding='4' cellspacing='0'>"

    strHtml = strHtml & "<tr style ='background-color:#f4d028;' ><th width=150 > Action </th><th width=550 > Details </th></tr>"

    For Each drRow As DataRow In dtList.Rows()
      strHtml = strHtml & GetHTMLDepartmentUpdateRow(drRow("Action"), drRow("Detail"), strBackColor2)

    Next

    strHtml = strHtml & "</table>"


    Return strHtml
  End Function

  Public Shared Function SendEmailDepartmentUpdateNotification(ByVal rStrOrgStructCode As String, ByVal rDsDepartmentUpdate As DataSet) As MessageObject
    Dim strEmailFrom As String = ""
    Dim strEmailRecipient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailMessageHR As String = ""
    Dim strDomainURL As String = ""
        Dim strEmailCC As String = ""
        Dim blnRecipientHROnly As Boolean = False
    Dim objCurrentUser As User = Nothing
    Dim objMessage As MessageObject = New MessageObject

    Dim objOrgStruct As OrgStruct = OrgStructManager.GetOrgStruct(rStrOrgStructCode, objMessage)
    Dim strOrgStructName As String = rStrOrgStructCode
    If objOrgStruct IsNot Nothing Then strOrgStructName = objOrgStruct.OrgStruct_Desc
    '--- Get the from
    strEmailFrom = GeneralManager.GetEmailAddress

    '--- Get the subject
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailDepartmentUpdateSubject")

    '--- Get the content of the Email template.
    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailDepartmentUpdateMessage")


    objCurrentUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
    Dim lstRecipient As List(Of OrgStruct) = GetOrgStructDeptNotifications(rStrOrgStructCode, objMessage, "")
    strEmailRecipient = ""
    For Each strRecipient In lstRecipient
      strEmailRecipient = strEmailRecipient & ";" & strRecipient.Emp_Email
    Next

    'Replace the following with actual values
    strEmailSubject = strEmailSubject.Replace("<CompanyName>", strOrgStructName)


    strEmailMessage = strEmailMessage.Replace("<CompanyName>", strOrgStructName)
    strEmailMessage = strEmailMessage.Replace("<DepartmentUpdateDetail>", GetHTMLDepartmentUpdateList(strOrgStructName, rDsDepartmentUpdate))

    If strEmailRecipient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecipient.Substring(1), "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeCompany, rStrOrgStructCode)
    'End If

    Return objMessage
  End Function

  Public Shared Function GetNotificationRecipient() As String
    'Dim strRecipientEmailID As String = GeneralManager.GetDepartmentUpdateEmailRecipients()
    'Dim arrRecipientEmailID As String() = strRecipientEmailID.Split(",")
    'Dim strRecipientEmail As String = ""
    'Dim objMessage As MessageObject = New MessageObject
    'For Each strEmpID In arrRecipientEmailID
    '  Dim lstEmployeeEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(strEmpID, objMessage, "")
    '  If lstEmployeeEmail.Count > 0 Then
    '    strRecipientEmail = strRecipientEmail & ";" & lstEmployeeEmail.Item(0).Email
    '  End If
    'Next
    'Return strRecipientEmail.Substring(1)
    Return GeneralManager.GetDepartmentUpdateEmailRecipients()
  End Function

  Public Shared Function DeleteOrgStructDept(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call OrgStructDB.DeleteOrgStructDept(rObjOrgStruct, objMessage)
      CacheManager.RemoveCache(OrgStructManager.CacheSettingOrgStruct(OrgStructManager.GetOrgStructObjectProperty().Section_ID))

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteOrgStructDepts(ByVal rStrOrgStructCode As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call OrgStructDB.DeleteOrgStructDepts(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, objMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function IsDepartmentInUsed(ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a SystemAccess record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim blnResult As Boolean = True
    Try

      rObjMessage = New MessageObject()
      blnResult = OrgStructDB.IsDepartmentInUsed(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrDeptCode, rObjMessage)
      Return blnResult

    Catch ex As Exception
      Return blnResult
      Throw
    End Try

  End Function

  Public Shared Function GetOrgStructDeptByHODList(ByVal rStrOrgStructCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------



    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing
    Dim strUserID As String = GeneralManager.GetCurrentUserID
    Dim objEmployee As Employee = New Employee

    objMessage = New MessageObject()

    If UserManager.GetUserGroup(strUserID, GeneralManager.GetGroupAllModules, objMessage) IsNot Nothing Then
      dtsThis = OrgStructDB.GetOrgStructDeptList(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, objMessage)
    ElseIf UserManager.GetUserGroup(strUserID, GeneralManager.GetGroupLimitedAdmin, objMessage) IsNot Nothing Then
      dtsThis = OrgStructDB.GetOrgStructDeptList(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, objMessage)
    ElseIf UserManager.GetUserGroup(strUserID, GeneralManager.GetGroupTopManagement, objMessage) IsNot Nothing Then
      dtsThis = OrgStructDB.GetOrgStructDeptList(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, objMessage)
    Else
      objEmployee = EmployeeManager.GetEmployeeInformation(strUserID, objMessage)
      If objEmployee.PositionType_Code = GeneralManager.GetPositionHOD Then
        dtsThis = OrgStructDB.GetOrgStructDeptL(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, objEmployee.Department_Code, objMessage)
      End If
    End If

    Return dtsThis

  End Function


    Public Shared Function GetDeptList(Optional ByVal rStrOrgStruct_Code As String = Nothing) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds OrgStruct list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------



        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        dtsThis = OrgStructDB.GetDeptList(GeneralManager.GetCurrentCompanyCode, objMessage, rStrOrgStruct_Code)
        Return dtsThis

    End Function

#End Region

#Region "Public Methods (Default System)"

    Public Shared Function GetDefaultSystemList() As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------



    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = OrgStructDB.GetDefaultSystemList(GeneralManager.GetCurrentCompanyCode, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetOrgStructDefaultSystems(ByVal rStrOrgStructCode As String, ByVal rStrOrgStructName As String, ByVal rStrDepartmentName As String, ByVal rStrStatus As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of OrgStruct)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstOrgStruct As List(Of OrgStruct) = New List(Of OrgStruct)

    Try

      rObjMessage = New MessageObject()
      lstOrgStruct = OrgStructDB.GetOrgStructDefaultSystems(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrOrgStructName, rStrDepartmentName, rStrStatus, rObjMessage, rStrSort)
      Return lstOrgStruct

    Catch ex As Exception
      Return lstOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function GetOrgStructDefaultSystem(ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByRef rObjMessage As MessageObject) As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a OrgStruct record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = Nothing

    Try

      rObjMessage = New MessageObject()
      objOrgStruct = OrgStructDB.GetOrgStructDefaultSystem(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrDeptCode, rObjMessage)
      Return objOrgStruct

    Catch ex As Exception
      Return objOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateOrgStructDefaultSystem(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      'rObjOrgStruct.OrgStruct_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjOrgStruct.OrgStruct_Code), rObjOrgStruct.OrgStruct_Code)
      rObjOrgStruct.Created_By = GeneralManager.GetCurrentUserID
      rObjOrgStruct.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call OrgStructDB.InsertUpdateOrgStructDefaultSystem(rObjOrgStruct, objMessage)
      CacheManager.RemoveCache(OrgStructManager.CacheSettingOrgStruct(OrgStructManager.GetOrgStructObjectProperty().Section_ID))

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteOrgStructDefaultSystem(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call OrgStructDB.DeleteOrgStructDefaultSystem(rObjOrgStruct, objMessage)
      CacheManager.RemoveCache(OrgStructManager.CacheSettingOrgStruct(OrgStructManager.GetOrgStructObjectProperty().Section_ID))

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteOrgStructDefaultSystems(ByVal rStrOrgStructCode As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call OrgStructDB.DeleteOrgStructDefaultSystems(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, objMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


#End Region

#Region "Public Methods (Dept Email Notification)"

  Public Shared Function GetOrgStructDeptNotifications(ByVal rStrOrgStructCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of OrgStruct)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstOrgStruct As List(Of OrgStruct) = New List(Of OrgStruct)

    Try

      rObjMessage = New MessageObject()
      lstOrgStruct = OrgStructDB.GetOrgStructDeptNotifications(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rObjMessage, rStrSort)
      Return lstOrgStruct

    Catch ex As Exception
      Return lstOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function GetOrgStructDeptNotification(ByVal rStrOrgStructCode As String, ByVal rStrEmail As String, ByRef rObjMessage As MessageObject) As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a OrgStruct record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = Nothing

    Try

      rObjMessage = New MessageObject()
      objOrgStruct = OrgStructDB.GetOrgStructDeptNotification(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrEmail, rObjMessage)
      Return objOrgStruct

    Catch ex As Exception
      Return objOrgStruct
      Throw
    End Try

  End Function



  Public Shared Function InsertUpdateOrgStructDeptNotification(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct insertion/updating.                              ---
    '---  2.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      'rObjOrgStruct.OrgStruct_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjOrgStruct.OrgStruct_Code), rObjOrgStruct.OrgStruct_Code)
      rObjOrgStruct.Created_By = GeneralManager.GetCurrentUserID
      rObjOrgStruct.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call OrgStructDB.InsertUpdateOrgStructDeptNotification(rObjOrgStruct, objMessage)
      CacheManager.RemoveCache(OrgStructManager.CacheSettingOrgStruct(OrgStructManager.GetOrgStructObjectProperty().Section_ID))

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteOrgStructDeptNotification(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call OrgStructDB.DeleteOrgStructDeptNotification(rObjOrgStruct, objMessage)
      CacheManager.RemoveCache(OrgStructManager.CacheSettingOrgStruct(OrgStructManager.GetOrgStructObjectProperty().Section_ID))

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteOrgStructDeptNotifications(ByVal rStrOrgStructCode As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call OrgStructDB.DeleteOrgStructDeptNotifications(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, objMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


#End Region

End Class
