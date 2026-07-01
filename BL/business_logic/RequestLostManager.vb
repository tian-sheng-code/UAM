Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Linq

Public Class RequestLostManager
#Region "Private Methods (RequestLost)"

    Private Shared Function CacheSettingRequestLost(ByVal rStrSection As String) As String
        Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection
    End Function

#End Region


#Region "Public Methods (RequestLost)"
    Public Shared Function GetAutoSysNo(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String
        Return Trim(rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix)
    End Function

    Public Shared Function GetRequestLost(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As RequestLost
        Dim objRequestLost As RequestLost = Nothing
        Dim lstRequestLost As List(Of RequestLost) = New List(Of RequestLost)
        Dim lstFilter As Dictionary(Of String, String) = New Dictionary(Of String, String)

        Try
            rObjMessage = New MessageObject()
            If Not String.IsNullOrEmpty(rStrCode) Then lstFilter.Add("Lost_SysNo", rStrCode)

            lstRequestLost = RequestLostDB.GetRequestLostList(GeneralManager.GetCurrentCompanyCode, lstFilter, rObjMessage, "")

            If lstRequestLost.Count = 0 Then
                rObjMessage.MsgCode = "NoDataIsRetrieved"
            Else
                objRequestLost = lstRequestLost.Item(0)
            End If
            Return objRequestLost
        Catch ex As Exception
            Return objRequestLost
        End Try
    End Function

    Public Shared Function GetRequestLostList(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrItemCode As String,
                                              ByVal rStrItemDesc As String, ByVal rStrStatusCode As String, ByVal rStrItemProvider As String,
                                              ByVal rStrReportingToID As String, ByVal rStrHODID As String, ByVal rStrRequestBy As String,
                                              ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RequestLost)
        Dim lstRequestLost As List(Of RequestLost) = New List(Of RequestLost)
        Dim lstFilter As Dictionary(Of String, String) = New Dictionary(Of String, String)
        Try
            rObjMessage = New MessageObject()

            If Not String.IsNullOrEmpty(rStrEmployeeID) Then lstFilter.Add("Emp_ID", rStrEmployeeID)
            If Not String.IsNullOrEmpty(rStrEmployeeName) Then lstFilter.Add("Emp_Name", rStrEmployeeName)
            If Not String.IsNullOrEmpty(rStrItemCode) Then lstFilter.Add("Item_Code", rStrItemCode)
            If Not String.IsNullOrEmpty(rStrItemDesc) Then lstFilter.Add("Item_Desc", rStrItemDesc)
            If Not String.IsNullOrEmpty(rStrStatusCode) Then lstFilter.Add("ItemStatus", rStrStatusCode)
            If Not String.IsNullOrEmpty(rStrStatus) Then lstFilter.Add("Status", rStrStatus)
            If Not String.IsNullOrEmpty(rStrItemProvider) Then lstFilter.Add("ItemProvider_Code", rStrItemProvider)
            If Not String.IsNullOrEmpty(rStrReportingToID) Then lstFilter.Add("Reporting_To", rStrReportingToID)
            If Not String.IsNullOrEmpty(rStrHODID) Then lstFilter.Add("HOD_ID", rStrHODID)
            If Not String.IsNullOrEmpty(rStrRequestBy) Then lstFilter.Add("Created_By", rStrRequestBy)

            lstRequestLost = RequestLostDB.GetRequestLostList(GeneralManager.GetCurrentCompanyCode, lstFilter, rObjMessage, rStrSort)


            Dim objGroupBTNPayroll As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTNonePayroll, rObjMessage)
            Dim objGroupBTPayroll As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTPayroll, rObjMessage)



            For Each obj As RequestLost In lstRequestLost.ToList
                If (obj.Item_Code = "BTOKEN") Then
                    Dim BankTokenRequestType = ItemBankTokenManager.GetRequestItemBankTokenType(obj.Request_SysNo, rObjMessage)

                    If (BankTokenRequestType = "Non-Payroll" And objGroupBTNPayroll Is Nothing And objGroupBTPayroll IsNot Nothing) Then
                        lstRequestLost.Remove(obj)
                    ElseIf (BankTokenRequestType = "Payroll" And objGroupBTNPayroll IsNot Nothing And objGroupBTPayroll Is Nothing) Then
                        lstRequestLost.Remove(obj)
                    End If
                End If
            Next

            Return lstRequestLost
        Catch ex As Exception
            Return lstRequestLost
        End Try
    End Function

    Public Shared Function InsertUpdateRequestLost(ByVal rObjRequestLost As RequestLost) As MessageObject
        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Try
            objMessage = New MessageObject()
            If rObjRequestLost.Created_By = "" Then rObjRequestLost.Created_By = GeneralManager.GetCurrentUserID
            rObjRequestLost.LastUpdated_By = GeneralManager.GetCurrentUserID
            Call RequestLostDB.InsertUpdateRequestLost(rObjRequestLost, objMessage)
            CacheManager.RemoveCache(RequestLostManager.CacheSettingRequestLost(RequestLostManager.GetRequestLostObjectProperty().Section_ID))
            '--- release lock
            If (rObjRequestLost.Action = "UPDATE") Then
                objLocking = New Locking()
                objLocking.Company_Code = rObjRequestLost.Company_Code
                objLocking.Section_ID = rObjRequestLost.Section_ID
                objLocking.Record_ID = rObjRequestLost.Lost_SysNo
                Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
            End If
            '--- end of releasing lock
            Return objMessage
        Catch ex As Exception
            Return objMessage
        End Try
    End Function

    Public Shared Function DeleteRequestLost(ByVal rObjRequestLost As RequestLost) As MessageObject
        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Try
            objMessage = New MessageObject()
            Call RequestLostDB.DeleteRequestLost(rObjRequestLost, objMessage)
            CacheManager.RemoveCache(RequestLostManager.CacheSettingRequestLost(RequestLostManager.GetRequestLostObjectProperty().Section_ID))
            '--- release lock
            objLocking = New Locking()
            objLocking.Company_Code = rObjRequestLost.Company_Code
            objLocking.Section_ID = rObjRequestLost.Section_ID
            objLocking.Record_ID = rObjRequestLost.Lost_SysNo
            Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
            '--- end of releasing lock
            Return objMessage
        Catch ex As Exception
            Return objMessage
        End Try
    End Function

    Public Shared Function GetRequestLostObjectProperty() As RequestLost
        Dim obj As RequestLost = New RequestLost
        obj.Section_ID = "REQUESTLOST"
        Return obj
    End Function

#End Region

#Region "Public Methods (Notification)"
    Public Shared Function SendEmailSubmitRequestLost(ByVal rObjRequestLost As RequestLost) As MessageObject
        Dim objMessage As MessageObject = New MessageObject()
        Dim strItemProvider As String = "Item Provider"

        '--- Get the from
        Dim strEmailFrom As String = GeneralManager.GetEmailAddress

        '--- Get the subject
        Dim strEmailSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailLostItemReportSubmitSubject")

        '--- Get the content of the Email template.
        Dim strEmailMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailLostItemReportSubmitMessage")
        Dim strReportingTo As String = ""

        ''--- Get the recepient
        Dim strEmailRecipient As String = String.Empty
        Dim objItem As Item

        objItem = ItemManager.GetItemCategoryByItem(rObjRequestLost.Item_Code, objMessage)
        If objItem Is Nothing Then Return objMessage

        If objItem.ItemProvider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode Then

            Dim BankTokenRequestType = ItemBankTokenManager.GetRequestItemBankTokenType(rObjRequestLost.Request_SysNo, objMessage)
            strItemProvider = "Bank Token Administrator"

            If (BankTokenRequestType = "Payroll") Then
                strEmailRecipient = strEmailRecipient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupBTPayroll, objMessage, rObjRequestLost.Request_SysNo)
            Else
                strEmailRecipient = strEmailRecipient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupBTNonePayroll, objMessage, rObjRequestLost.Request_SysNo)
            End If

        ElseIf objItem.ItemProvider_Code = GeneralManager.GetItemProviderITCode Then
            strItemProvider = Resources.Caption.IT
            strEmailRecipient = strEmailRecipient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
        ElseIf objItem.ItemProvider_Code = GeneralManager.GetItemProviderHRCode Then
            strItemProvider = Resources.Caption.Admin
            strEmailRecipient = strEmailRecipient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, objMessage)
        End If

        '--- Get current user and CC
        Dim objCurrentUser As User = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
        Dim strEmailCC As String = objCurrentUser.Email
        Dim objEmployee As Employee
        If rObjRequestLost.Emp_ID <> "" Then
            objEmployee = EmployeeManager.GetEmployee(rObjRequestLost.Emp_ID, objMessage)
            If objEmployee IsNot Nothing Then
                strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailRecipients(objEmployee.ReportingTo_ID, objMessage) &
                  ";" & EmployeeManager.GetEmployeeEmailRecipients(objEmployee.HOD_ID, objMessage) &
                  ";" & EmployeeManager.GetEmployeeEmailRecipients(objEmployee.Employee_ID, objMessage)
            End If
        End If

        Dim strDomainURL As String = GeneralManager.GetAbsoluteUrl("~/AcknowledgementLost.aspx")

        Dim strStatusEN As String = ""
        Dim strStatusOT As String = ""
        Dim dtLostItemStatus As DataTable = MasterManager.GetMasterListActive("SYSREQUESTLOSTHEADITEMSTATUS", String.Empty).Tables(0)
        If dtLostItemStatus IsNot Nothing Then
            strStatusEN = (From row In dtLostItemStatus.AsEnumerable() Where row.Field(Of String)("Code") = rObjRequestLost.ItemStatus_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
            strStatusOT = (From row In dtLostItemStatus.AsEnumerable() Where row.Field(Of String)("Code") = rObjRequestLost.ItemStatus_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()
        End If

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjRequestLost.Emp_ID)
        strEmailSubject = strEmailSubject.Replace("<EmployeeName>", rObjRequestLost.Emp_Name)
        strEmailSubject = strEmailSubject.Replace("<ItemStatus>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), strStatusEN, strStatusOT))

        strEmailMessage = strEmailMessage.Replace("<ItemStatus>", strStatusEN)
        strEmailMessage = strEmailMessage.Replace("<ItemStatus2>", strStatusOT)
        strEmailMessage = strEmailMessage.Replace("<ItemProvider>", strItemProvider)
        strEmailMessage = strEmailMessage.Replace("<EmployeeID>", rObjRequestLost.Emp_ID)
        strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjRequestLost.Emp_Name)
        strEmailMessage = strEmailMessage.Replace("<Item>", rObjRequestLost.Item_Desc & IIf(Not String.IsNullOrEmpty(rObjRequestLost.Item_Detail), "<br/>", String.Empty) & rObjRequestLost.Item_Detail)
        strEmailMessage = strEmailMessage.Replace("<Item2>", rObjRequestLost.Item_Desc & IIf(Not String.IsNullOrEmpty(rObjRequestLost.Item_Detail), "<br/>", String.Empty) & GeneralManager.GetLocalizedItemInfo(rObjRequestLost.Item_Detail, GeneralManager.GetCultureCode))
        strEmailMessage = strEmailMessage.Replace("<Date>", rObjRequestLost.ItemStatus_Date)
        strEmailMessage = strEmailMessage.Replace("<Remarks>", rObjRequestLost.ItemStatus_Remarks)
        strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

        If strEmailRecipient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeLostItem, rObjRequestLost.Emp_ID)

        Return objMessage
    End Function

    Public Shared Function SendEmailAcknowledgeRequestLost(ByVal rObjRequestLost As RequestLost) As MessageObject
        Dim objMessage As MessageObject = New MessageObject()

        '--- Get the from
        Dim strEmailFrom As String = GeneralManager.GetEmailAddress

        '--- Get the subject
        Dim strEmailSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailLostItemReportAcknowledgeSubject")

        '--- Get the content of the Email template.
        Dim strEmailMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailLostItemReportAcknowledgeMessage")
        Dim strReportingTo As String = ""

        ''--- Get the recepient
        Dim strEmailRecipient As String = String.Empty
        Dim objRequester As Employee
        objRequester = EmployeeManager.GetEmployee(rObjRequestLost.Created_By, objMessage)
        'TOCHECK: 2017.12.27 Fixing on Employee email
        If objRequester IsNot Nothing Then
            'strEmailRecipient = objRequester.Employee_Email
            strEmailRecipient = EmployeeManager.GetEmployeeEmailRecipients(objRequester.Employee_ID, objMessage)
        Else
            Dim objUser As New User
            objUser = UserManager.GetUser(rObjRequestLost.Created_By, objMessage)
            If objUser IsNot Nothing Then
                objRequester = New Employee
                objRequester.Employee_Name = objUser.User_Name
                strEmailRecipient = objUser.Email
            End If

        End If

        '--- Get current user and CC
        Dim objCurrentUser As User = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
        Dim strEmailCC As String = objCurrentUser.Email
        Dim objEmployee As Employee
        If rObjRequestLost.Emp_ID <> "" Then
            objEmployee = EmployeeManager.GetEmployee(rObjRequestLost.Emp_ID, objMessage)
            If objEmployee IsNot Nothing Then
                strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailRecipients(objEmployee.ReportingTo_ID, objMessage) & ";" & EmployeeManager.GetEmployeeEmailRecipients(objEmployee.HOD_ID, objMessage)
            End If
        End If

        Dim objItem As Item
        objItem = ItemManager.GetItemCategoryByItem(rObjRequestLost.Item_Code, objMessage)
        If objItem Is Nothing Then Return objMessage

        If objItem.ItemProvider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode Then
            strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, objMessage)
        ElseIf objItem.ItemProvider_Code = GeneralManager.GetItemProviderITCode Then
            strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)
        ElseIf objItem.ItemProvider_Code = GeneralManager.GetItemProviderHRCode Then
            strEmailCC = strEmailCC & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, objMessage, rObjRequestLost.Request_SysNo)
        End If

        Dim strDomainURL As String = GeneralManager.GetAbsoluteUrl("~/AcknowledgementLost.aspx")

        Dim strStatusEN As String = ""
        Dim strStatusOT As String = ""
        Dim dtLostItemStatus As DataTable = MasterManager.GetMasterListActive("SYSREQUESTLOSTHEADITEMSTATUS", String.Empty).Tables(0)
        If dtLostItemStatus IsNot Nothing Then
            strStatusEN = (From row In dtLostItemStatus.AsEnumerable() Where row.Field(Of String)("Code") = rObjRequestLost.ItemStatus_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
            strStatusOT = (From row In dtLostItemStatus.AsEnumerable() Where row.Field(Of String)("Code") = rObjRequestLost.ItemStatus_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()
        End If

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjRequestLost.Emp_ID)
        strEmailSubject = strEmailSubject.Replace("<EmployeeName>", rObjRequestLost.Emp_Name)
        strEmailSubject = strEmailSubject.Replace("<ItemStatus>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), strStatusEN, strStatusOT))
        strEmailSubject = strEmailSubject.Replace("<Status>", IIf(rObjRequestLost.Status = GeneralManager.GetRequestLostStatusCancel, GeneralManager.GetGlobalResourceObject("Caption", "Cancelled", GeneralManager.GetCultureCode), GeneralManager.GetGlobalResourceObject("Caption", "Acknowledged", GeneralManager.GetCultureCode)))

        strEmailMessage = strEmailMessage.Replace("<EmployeeID>", rObjRequestLost.Emp_ID)
        strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjRequestLost.Emp_Name)
        strEmailMessage = strEmailMessage.Replace("<Requester>", objRequester.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<ItemStatus>", strStatusEN)
        strEmailMessage = strEmailMessage.Replace("<ItemStatus2>", strStatusOT)
        strEmailMessage = strEmailMessage.Replace("<Item>", rObjRequestLost.Item_Desc & IIf(Not String.IsNullOrEmpty(rObjRequestLost.Item_Detail), "<br/>", String.Empty) & GeneralManager.GetLocalizedItemInfo(rObjRequestLost.Item_Detail, GeneralManager.GetENLanguage))
        strEmailMessage = strEmailMessage.Replace("<Item2>", rObjRequestLost.Item_Desc & IIf(Not String.IsNullOrEmpty(rObjRequestLost.Item_Detail), "<br/>", String.Empty) & GeneralManager.GetLocalizedItemInfo(rObjRequestLost.Item_Detail, GeneralManager.GetCultureCode))
        strEmailMessage = strEmailMessage.Replace("<Date>", rObjRequestLost.ItemStatus_Date)
        strEmailMessage = strEmailMessage.Replace("<Remarks>", rObjRequestLost.ItemStatus_Remarks)
        strEmailMessage = strEmailMessage.Replace("<Status>", IIf(rObjRequestLost.Status = GeneralManager.GetRequestLostStatusCancel, GeneralManager.GetGlobalResourceObject("Caption", "Cancelled", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Acknowledged", GeneralManager.GetENLanguage)))
        strEmailMessage = strEmailMessage.Replace("<Status2>", IIf(rObjRequestLost.Status = GeneralManager.GetRequestLostStatusCancel, GeneralManager.GetGlobalResourceObject("Caption", "Cancelled", GeneralManager.GetCultureCode), GeneralManager.GetGlobalResourceObject("Caption", "Acknowledged", GeneralManager.GetCultureCode)))
        strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

        If strEmailRecipient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeLostItem, rObjRequestLost.Emp_ID)

        Return objMessage
    End Function

#End Region
End Class
