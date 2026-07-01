Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Linq

Public Class HandoverItemManager

#Region "Constructors"

  Private Sub New()

  End Sub

#End Region

#Region "Public Functions (Handover Item Head)"

  Public Shared Function GetAutoHandoverItemID(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return Trim(rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix)

  End Function

  Public Shared Function GetHandoverItem(ByVal rStrHandoverSysNo As String, ByRef rObjMessage As MessageObject) As HandoverItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Handover Item record.                               ---
    '-----------------------------------------------------------------------------------------

    Dim objHandoverItem As HandoverItem = Nothing
    Try

      rObjMessage = New MessageObject()

      objHandoverItem = HandoverItemDB.GetHandoverItem(GeneralManager.GetCurrentCompanyCode, rStrHandoverSysNo, rObjMessage)

      If objHandoverItem Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If

      Return objHandoverItem

    Catch ex As SqlException
      Return objHandoverItem
      Throw
    End Try

  End Function

  Public Shared Function GetHandoverItems(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, _
                                          ByVal rStrReportingToName As String, ByVal rStrHODName As String, _
                                          ByVal rStrHandoverRefNo As String, ByVal rStrRequestRefNo As String, ByVal rStrItemProvider As String, _
                                          ByVal rStrDateFrom As String, ByVal rStrDateTo As String, _
                                          ByVal rStrStatus As String, ByVal rStrItemStatus As String, ByVal rStrUserID As String, _
                                          ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of HandoverItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Handover Item Records                               ---
    '-----------------------------------------------------------------------------------------
    Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
    Dim objSystemAccess As SystemAccess = Nothing
    Try

      rObjMessage = New MessageObject()

      lstHandoverItems = HandoverItemDB.GetHandoverItems(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrReportingToName, rStrHODName, rStrHandoverRefNo, rStrRequestRefNo, rStrItemProvider, rStrDateFrom, rStrDateTo, rStrStatus, rStrItemStatus, rStrUserID, rStrSort, rObjMessage)

      If lstHandoverItems Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If
      Return lstHandoverItems

    Catch ex As SqlException
      Return lstHandoverItems
      Throw
    End Try

  End Function

  Public Shared Function GetHandoverList(ByVal rStrItemSysNo As String, ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As DataSet
    Try
      Return HandoverItemDB.GetHandoverList(GeneralManager.GetCurrentCompanyCode, rStrItemSysNo, rStrSort, rObjMessage)

    Catch ex As Exception

    End Try

    Return Nothing
  End Function

  Public Shared Function GetHandoverItemObjectProperty() As HandoverItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of HandoverItem property.         ---
    '-----------------------------------------------------------------------------------------

    Dim objHandoverItem As HandoverItem = New HandoverItem()
    objHandoverItem.Section_ID = "HANDOVERITEMHEAD"

    Return objHandoverItem

  End Function

  Public Shared Function GetHandoverItemCreationLastUpdated(ByVal rStrHandoverSysNo As String, ByRef rObjMessage As MessageObject) As HandoverItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets HandoverItem audit information.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objHandoverItem As HandoverItem = Nothing

    Try

      rObjMessage = New MessageObject()
      objHandoverItem = HandoverItemDB.GetHandoverItemCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrHandoverSysNo, rObjMessage)
      objHandoverItem.Creation_Date = Format(Convert.ToDateTime(objHandoverItem.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objHandoverItem.LastUpdated_Date = Format(Convert.ToDateTime(objHandoverItem.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

      Return objHandoverItem

    Catch ex As Exception
      Return objHandoverItem
      Throw
    End Try

  End Function

  Public Shared Function SendEmailInsertUpdateHandoverItem(ByVal rObjHandoverItem As HandoverItem, ByRef rObjMessage As MessageObject) As MessageObject
    Dim strEmailFrom As String = ""
    Dim lstHandoverItemDetail As List(Of HandoverItem)

    Dim strDetailHeader_En As String = ""
    Dim strDetailHeader_Ot As String = ""

    Dim strHandoverItemDetail1 As String = ""
    Dim strHandoverItemDetail1OT As String = ""
    Dim strEmailRecepient1 As String = ""
    Dim strEmailSubject1 As String = ""
    Dim strEmailMessage1 As String = ""
    Dim strEmailCC1 As String = ""
    Dim blnFlag1 As Boolean = False

    Dim strHandoverItemDetail2 As String = ""
    Dim strHandoverItemDetail2OT As String = ""
    Dim strEmailRecepient2 As String = ""
    Dim strEmailSubject2 As String = ""
    Dim strEmailMessage2 As String = ""
    Dim strEmailCC2 As String = ""
    Dim blnFlag2 As Boolean = False

    Dim strHandoverItemDetail3 As String = ""
    Dim strHandoverItemDetail3OT As String = ""
    Dim strEmailRecepient3 As String = ""
    Dim strEmailSubject3 As String = ""
    Dim strEmailMessage3 As String = ""
    Dim strEmailCC3 As String = ""
    Dim blnFlag3 As Boolean = False

    Dim strHandoverItemDetail4 As String = ""
    Dim strHandoverItemDetail4OT As String = ""
    Dim strEmailRecepient4 As String = ""
    Dim strEmailSubject4 As String = ""
    Dim strEmailMessage4 As String = ""
    Dim strEmailCC4 As String = ""
    Dim blnFlag4 As Boolean = False

    Dim strHandoverItemDetail5 As String = ""
    Dim strHandoverItemDetail5OT As String = ""
    Dim strEmailRecepient5 As String = ""
    Dim strEmailSubject5 As String = ""
    Dim strEmailMessage5 As String = ""
    Dim strEmailCC5 As String = ""
    Dim blnFlag5 As Boolean = False

    Dim objApprovalForm As Approval = New Approval

    strEmailFrom = GeneralManager.GetEmailAddress

    Dim objRequest As RequestItem = Nothing
    objRequest = RequestItemManager.GetRequestItem(rObjHandoverItem.Request_SysNo, rObjMessage)

    Dim objEmp As Employee = Nothing
    objEmp = EmployeeManager.GetEmployee(rObjHandoverItem.Employee_ID, rObjMessage)
    If rObjMessage.MsgCode <> "" Then Return rObjMessage

    '--Handover item detail
    lstHandoverItemDetail = rObjHandoverItem.HandoverItem_Detail

    Dim strEmailRequester_By As String = ""
    Dim strEmailOnBehalf_By As String = ""
    Dim strEmailHOD As String = ""

    Dim dtItemProvider As DataTable = MasterManager.GetMasterListActive("SYSITEMPROVIDER").Tables(0)
    Dim strItemProviderDescEN As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjHandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
    Dim strItemProviderDescOT As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjHandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetUserCulture Select row.Field(Of String)("Description")).SingleOrDefault()

    If objRequest IsNot Nothing Then
      If Not String.IsNullOrEmpty(objRequest.Request_By) Then strEmailRequester_By = EmployeeManager.GetEmployee(objRequest.Request_By, rObjMessage).Email
      If Not String.IsNullOrEmpty(objRequest.OnBehalf_By) Then strEmailOnBehalf_By = EmployeeManager.GetEmployee(objRequest.OnBehalf_By, rObjMessage).Email
    End If
    If objEmp IsNot Nothing Then
      If Not String.IsNullOrEmpty(objEmp.HOD_ID) Then strEmailHOD = EmployeeManager.GetEmployee(objEmp.HOD_ID, rObjMessage).Email
    End If

    strDetailHeader_En = "<table border='1' bordercolor='BLACK' width='850px' cellpadding='4' cellspacing='0'> <tr style ='background-color:#f4d028;' > <th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "ItemDescription", GeneralManager.GetENLanguage) + "</th><th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "ItemRemarks", GeneralManager.GetENLanguage) + "</th><th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "ItemInfo", GeneralManager.GetENLanguage) + "</th><th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "Qty", GeneralManager.GetENLanguage) + "</th><th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "Status", GeneralManager.GetENLanguage) + "</th><th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "Date", GeneralManager.GetENLanguage) + "</th><th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "StatusRemark", GeneralManager.GetENLanguage) + "</th></tr>"

    strDetailHeader_Ot = "<table border='1' bordercolor='BLACK' width='850px' cellpadding='4' cellspacing='0'> <tr style ='background-color:#f4d028;' > <th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "ItemDescription", GeneralManager.GetCultureCode) + "</th><th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "ItemRemarks", GeneralManager.GetCultureCode) + "</th><th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "ItemInfo", GeneralManager.GetCultureCode) + "</th><th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "Qty", GeneralManager.GetCultureCode) + "</th><th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "Status", GeneralManager.GetCultureCode) + "</th><th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "Date", GeneralManager.GetCultureCode) + "</th><th>" + _
                            GeneralManager.GetGlobalResourceObject("Caption", "StatusRemark", GeneralManager.GetCultureCode) + "</th></tr>"


    '----------------------------------------
    'email to employee - Acknowledgement of Handover Item
    '----------------------------------------

    strEmailRecepient1 = ""

    Dim lstEmp1 As List(Of Employee)
    lstEmp1 = EmployeeManager.GetEmployeeEmails(rObjHandoverItem.Employee_ID, rObjMessage, "")
    For Each objEmpEmail1 As Employee In lstEmp1
      strEmailRecepient1 = strEmailRecepient1 & objEmpEmail1.Email & ";"
    Next

    strEmailCC1 = ""
    'strEmailCC1 = strEmailRequester_By.Replace(",", ";") & ";" & strEmailOnBehalf_By.Replace(",", ";") & ";"

    If Not String.IsNullOrEmpty(strEmailRequester_By) Then strEmailCC1 = strEmailCC1 & strEmailRequester_By.Replace(",", ";") & ";"
    If Not String.IsNullOrEmpty(strEmailOnBehalf_By) Then strEmailCC1 = strEmailCC1 & strEmailOnBehalf_By.Replace(",", ";") & ";"
    If Not String.IsNullOrEmpty(strEmailHOD) Then strEmailCC1 = strEmailCC1 & strEmailHOD.Replace(",", ";") & ";"

    If rObjHandoverItem.ItemProvider_Code = GeneralManager.GetItemProviderITCode Then
      strEmailCC1 = strEmailCC1 & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, rObjMessage)
    ElseIf rObjHandoverItem.ItemProvider_Code = GeneralManager.GetItemProviderHRCode Then
      strEmailCC1 = strEmailCC1 & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, rObjMessage)
    ElseIf rObjHandoverItem.ItemProvider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode Then
      strEmailCC1 = strEmailCC1 & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, rObjMessage)
    End If


    Dim objCurrentUser1 As User = Nothing
    objCurrentUser1 = UserManager.GetUser(GeneralManager.GetCurrentUserID, rObjMessage)

    strEmailSubject1 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationSubject")

    If rObjHandoverItem.Action = "INSERT" Then
      strEmailSubject1 = strEmailSubject1.Replace("<Transaction_Type>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Creation", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Creation", GeneralManager.GetCultureCode)))
    Else
      If rObjHandoverItem.Status = GeneralManager.GetHandoverItemStatusInactive Then
        strEmailSubject1 = strEmailSubject1.Replace("<Transaction_Type>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Deletion", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Deletion", GeneralManager.GetCultureCode)))
      Else
        strEmailSubject1 = strEmailSubject1.Replace("<Transaction_Type>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Update", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Update", GeneralManager.GetCultureCode)))
      End If
    End If
    strEmailSubject1 = strEmailSubject1.Replace("<Employee_ID>", rObjHandoverItem.Employee_ID)
    strEmailSubject1 = strEmailSubject1.Replace("<Employee_Name>", objEmp.Employee_Name)

    strEmailMessage1 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationMessage")
    If rObjHandoverItem.Action = "INSERT" Then
      strEmailMessage1 = strEmailMessage1.Replace("<Transaction_Type>", GeneralManager.GetGlobalResourceObject("Caption", "Creation", GeneralManager.GetENLanguage))
      strEmailMessage1 = strEmailMessage1.Replace("<Transaction_Type2>", GeneralManager.GetGlobalResourceObject("Caption", "Creation", GeneralManager.GetCultureCode))
    Else
      If rObjHandoverItem.Status = GeneralManager.GetHandoverItemStatusInactive Then
        strEmailMessage1 = strEmailMessage1.Replace("<Transaction_Type>", GeneralManager.GetGlobalResourceObject("Caption", "Deletion", GeneralManager.GetENLanguage))
        strEmailMessage1 = strEmailMessage1.Replace("<Transaction_Type2>", GeneralManager.GetGlobalResourceObject("Caption", "Deletion", GeneralManager.GetCultureCode))
      Else
        strEmailMessage1 = strEmailMessage1.Replace("<Transaction_Type>", GeneralManager.GetGlobalResourceObject("Caption", "Update", GeneralManager.GetENLanguage))
        strEmailMessage1 = strEmailMessage1.Replace("<Transaction_Type2>", GeneralManager.GetGlobalResourceObject("Caption", "Update", GeneralManager.GetCultureCode))
      End If
    End If

    strEmailMessage1 = strEmailMessage1.Replace("<Employee_Name>", objEmp.Employee_Name)
    strEmailMessage1 = strEmailMessage1.Replace("<Handover_RefNo>", rObjHandoverItem.Handover_RefNo)
    strEmailMessage1 = strEmailMessage1.Replace("<Request_RefNo>", rObjHandoverItem.Request_RefNo)
    strEmailMessage1 = strEmailMessage1.Replace("<LastUpdated_By_Name>", objCurrentUser1.User_Name)
    strEmailMessage1 = strEmailMessage1.Replace("<LastUpdated_Date>", rObjHandoverItem.LastUpdated_Date)
    strEmailMessage1 = strEmailMessage1.Replace("<ItemProvider_desc>", strItemProviderDescEN)
    strEmailMessage1 = strEmailMessage1.Replace("<ItemProvider_desc2>", strItemProviderDescOT)


    strHandoverItemDetail1 = ""
    'strHandoverItemDetail1 = strHandoverItemDetail1 + "<table border='1' bordercolor='BLACK' width='850px'> <tr style ='background-color:#f4d028;' > <th>Item Description</th><th>Item Remarks</th><th>Item Info</th><th>Qty</th><th>Status</th><th>Date</th><th>Status Remark</th></tr>"
    blnFlag1 = False

    '----------------------------------------
    'email to employee - Pending for Collection
    '----------------------------------------

    strEmailRecepient2 = strEmailRecepient1
    strEmailSubject2 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationPendingCollectionSubject")
    strEmailMessage2 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationPendingCollectionMessage")

    strEmailSubject2 = strEmailSubject2.Replace("<Employee_ID>", rObjHandoverItem.Employee_ID)
    strEmailSubject2 = strEmailSubject2.Replace("<Employee_Name>", objEmp.Employee_Name)

    strEmailMessage2 = strEmailMessage2.Replace("<Employee_Name>", objEmp.Employee_Name)
    strEmailMessage2 = strEmailMessage2.Replace("<Handover_RefNo>", rObjHandoverItem.Handover_RefNo)
    strEmailMessage2 = strEmailMessage2.Replace("<Request_RefNo>", rObjHandoverItem.Request_RefNo)
    strEmailMessage2 = strEmailMessage2.Replace("<ItemProvider_desc>", strItemProviderDescEN)
    strEmailMessage2 = strEmailMessage2.Replace("<ItemProvider_desc2>", strItemProviderDescOT)

    strHandoverItemDetail2 = ""
    'strHandoverItemDetail2 = strHandoverItemDetail2 + "<table border='1' bordercolor='BLACK' width='850px'> <tr style ='background-color:#f4d028;' > <th>Item Description</th><th>Item Remarks</th><th>Item Info</th><th>Qty</th><th>Status</th><th>Date</th><th>Status Remark</th></tr>"
    blnFlag2 = False

    '----------------------------------------
    'email to HR if item was damaged or lost
    '----------------------------------------
    strEmailRecepient3 = ""

    strEmailRecepient3 = ""
    strEmailRecepient3 = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, rObjMessage)

    strEmailCC3 = ""
    strEmailSubject3 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationToHRSubject")


    If rObjHandoverItem.Action = "UPDATE" Then
      strEmailSubject3 = strEmailSubject3.Replace("<Employee_ID>", rObjHandoverItem.Employee_ID)
      strEmailSubject3 = strEmailSubject3.Replace("<Employee_Name>", objEmp.Employee_Name)

      strEmailMessage3 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationToHRMessage")

      strEmailMessage3 = strEmailMessage3.Replace("<Employee_Name>", objEmp.Employee_Name)
      strEmailMessage3 = strEmailMessage3.Replace("<Handover_RefNo>", rObjHandoverItem.Handover_RefNo)
      strEmailMessage3 = strEmailMessage3.Replace("<Request_RefNo>", rObjHandoverItem.Request_RefNo)
      strEmailMessage3 = strEmailMessage3.Replace("<ItemProvider_desc>", strItemProviderDescEN)
      strEmailMessage3 = strEmailMessage3.Replace("<ItemProvider_desc2>", strItemProviderDescOT)

      lstHandoverItemDetail = Nothing
      lstHandoverItemDetail = HandoverItemDB.GetHandoverItemDetails_History(rObjHandoverItem.Company_Code, rObjHandoverItem.Handover_SysNo, rObjMessage)

      strHandoverItemDetail3 = ""
      'strHandoverItemDetail3 = strHandoverItemDetail3 + "<table border='1' bordercolor='BLACK' width='850px'> <tr style ='background-color:#f4d028;' > <th>Item Description</th><th>Item Remarks</th><th>Item Info</th><th>Qty</th><th>Status</th><th>Date</th><th>Status Remark</th></tr>"
      blnFlag3 = False
    End If

    '----------------------------------------
    'email to employee - Cancel handover
    '----------------------------------------

    strEmailRecepient4 = ""


    If objRequest IsNot Nothing Then
      If Not String.IsNullOrEmpty(strEmailRequester_By) Then strEmailRecepient4 = strEmailRecepient4 & strEmailRequester_By.Replace(",", ";") & ";"
      If Not String.IsNullOrEmpty(strEmailOnBehalf_By) Then strEmailRecepient4 = strEmailRecepient4 & strEmailOnBehalf_By.Replace(",", ";") & ";"
      If Not String.IsNullOrEmpty(strEmailHOD) Then strEmailCC4 = strEmailCC4 & strEmailHOD.Replace(",", ";") & ";"
    End If

    strEmailSubject4 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationCancelSubject")
    strEmailMessage4 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationCancelMessage")

    strEmailSubject4 = strEmailSubject4.Replace("<Employee_ID>", rObjHandoverItem.Employee_ID)
    strEmailSubject4 = strEmailSubject4.Replace("<Employee_Name>", objEmp.Employee_Name)

    strEmailMessage4 = strEmailMessage4.Replace("<Employee_Name>", objEmp.Employee_Name)
    strEmailMessage4 = strEmailMessage4.Replace("<Handover_RefNo>", rObjHandoverItem.Handover_RefNo)
    strEmailMessage4 = strEmailMessage4.Replace("<Request_RefNo>", rObjHandoverItem.Request_RefNo)
    strEmailMessage4 = strEmailMessage4.Replace("<ItemProvider_desc>", strItemProviderDescEN)
    strEmailMessage4 = strEmailMessage4.Replace("<ItemProvider_desc2>", strItemProviderDescOT)

    strHandoverItemDetail4 = ""
    'strHandoverItemDetail4 = strHandoverItemDetail4 + "<table border='1' bordercolor='BLACK' width='850px'> <tr style ='background-color:#f4d028;' > <th>Item Description</th><th>Item Remarks</th><th>Item Info</th><th>Qty</th><th>Status</th><th>Date</th><th>Status Remark</th></tr>"
    blnFlag4 = False



    '----------------------------------------
    'email to employee - Processing
    '----------------------------------------

    strEmailRecepient5 = strEmailRecepient1
    If objRequest IsNot Nothing Then
      If Not String.IsNullOrEmpty(strEmailRequester_By) Then strEmailRecepient5 = strEmailRecepient5 & strEmailRequester_By.Replace(",", ";") & ";"
      If Not String.IsNullOrEmpty(strEmailOnBehalf_By) Then strEmailRecepient5 = strEmailRecepient5 & strEmailOnBehalf_By.Replace(",", ";") & ";"
      If Not String.IsNullOrEmpty(strEmailHOD) Then strEmailCC5 = strEmailCC5 & strEmailHOD.Replace(",", ";") & ";"
    End If

    strEmailSubject5 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationProcessingSubject")
    strEmailMessage5 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationProcessingMessage")

    strEmailSubject5 = strEmailSubject5.Replace("<Employee_ID>", rObjHandoverItem.Employee_ID)
    strEmailSubject5 = strEmailSubject5.Replace("<Employee_Name>", objEmp.Employee_Name)
    strEmailSubject5 = strEmailSubject5.Replace("<ItemProvider_desc>", rObjHandoverItem.ItemProvider_Desc)

    strEmailMessage5 = strEmailMessage5.Replace("<Employee_Name>", objEmp.Employee_Name)
    strEmailMessage5 = strEmailMessage5.Replace("<Handover_RefNo>", rObjHandoverItem.Handover_RefNo)
    strEmailMessage5 = strEmailMessage5.Replace("<Request_RefNo>", rObjHandoverItem.Request_RefNo)
    strEmailMessage5 = strEmailMessage5.Replace("<ItemProvider_desc>", strItemProviderDescEN)
    strEmailMessage5 = strEmailMessage5.Replace("<ItemProvider_desc2>", strItemProviderDescOT)

    strHandoverItemDetail5 = ""
    'strHandoverItemDetail5 = strHandoverItemDetail5 + "<table border='1' bordercolor='BLACK' width='850px'> <tr style ='background-color:#f4d028;' > <th>Item Description</th><th>Item Remarks</th><th>Item Info</th><th>Qty</th><th>Status</th><th>Date</th><th>Status Remark</th></tr>"
    blnFlag5 = False

    Dim dtHandoverItemDetailStatus As DataTable = MasterManager.GetMasterListActive("SYSHANDOVERITEMDETAILSTATUS").Tables(0)
    'Dim strItemProviderDescEN As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjHandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()


    For Each objHandoverItem As HandoverItem In lstHandoverItemDetail

      Dim strStatusEN As String = (From row In dtHandoverItemDetailStatus.AsEnumerable() Where row.Field(Of String)("Code") = objHandoverItem.ItemDetail_Status And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
      Dim strStatusOT As String = (From row In dtHandoverItemDetailStatus.AsEnumerable() Where row.Field(Of String)("Code") = objHandoverItem.ItemDetail_Status And row.Field(Of String)("Culture_Code") = GeneralManager.GetCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()

      If objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPendingCollection And _
         objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusProcessing And _
         objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusCancel Then
        strHandoverItemDetail1 = strHandoverItemDetail1 + "<tr><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Status></td><td><Date></td><td><Status_Remark></td></tr>"
        strHandoverItemDetail1 = strHandoverItemDetail1.Replace("<Item_Description>", objHandoverItem.Item_Description)
        strHandoverItemDetail1 = strHandoverItemDetail1.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
        strHandoverItemDetail1 = strHandoverItemDetail1.Replace("<Item_Info>", Replace(objHandoverItem.Item_Info, " , ", " <br /> "))
        strHandoverItemDetail1 = strHandoverItemDetail1.Replace("<Qty>", objHandoverItem.Quantity)
        strHandoverItemDetail1 = strHandoverItemDetail1.Replace("<Status>", strStatusEN)
        strHandoverItemDetail1 = strHandoverItemDetail1.Replace("<Date>", objHandoverItem.Status_Date)
        strHandoverItemDetail1 = strHandoverItemDetail1.Replace("<Status_Remark>", objHandoverItem.Status_Remark)

        strHandoverItemDetail1OT = strHandoverItemDetail1OT + "<tr><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Status></td><td><Date></td><td><Status_Remark></td></tr>"
        strHandoverItemDetail1OT = strHandoverItemDetail1OT.Replace("<Item_Description>", objHandoverItem.Item_Description)
        strHandoverItemDetail1OT = strHandoverItemDetail1OT.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
        strHandoverItemDetail1OT = strHandoverItemDetail1OT.Replace("<Item_Info>", Replace(GeneralManager.GetLocalizedItemInfo(objHandoverItem.Item_Info, GeneralManager.GetCultureCode), " , ", " <br /> "))
        strHandoverItemDetail1OT = strHandoverItemDetail1OT.Replace("<Qty>", objHandoverItem.Quantity)
        strHandoverItemDetail1OT = strHandoverItemDetail1OT.Replace("<Status>", strStatusOT)
        strHandoverItemDetail1OT = strHandoverItemDetail1OT.Replace("<Date>", objHandoverItem.Status_Date)
        strHandoverItemDetail1OT = strHandoverItemDetail1OT.Replace("<Status_Remark>", objHandoverItem.Status_Remark)
        blnFlag1 = True
      End If

      If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPendingCollection Then
        strHandoverItemDetail2 = strHandoverItemDetail2 + "<tr><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Status></td><td><Date></td><td><Status_Remark></td></tr>"
        strHandoverItemDetail2 = strHandoverItemDetail2.Replace("<Item_Description>", objHandoverItem.Item_Description)
        strHandoverItemDetail2 = strHandoverItemDetail2.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
        strHandoverItemDetail2 = strHandoverItemDetail2.Replace("<Item_Info>", Replace(objHandoverItem.Item_Info, " , ", " <br /> "))
        strHandoverItemDetail2 = strHandoverItemDetail2.Replace("<Qty>", objHandoverItem.Quantity)
        strHandoverItemDetail2 = strHandoverItemDetail2.Replace("<Status>", strStatusEN)
        strHandoverItemDetail2 = strHandoverItemDetail2.Replace("<Date>", objHandoverItem.Status_Date)
        strHandoverItemDetail2 = strHandoverItemDetail2.Replace("<Status_Remark>", objHandoverItem.Status_Remark)

        strHandoverItemDetail2OT = strHandoverItemDetail2OT + "<tr><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Status></td><td><Date></td><td><Status_Remark></td></tr>"
        strHandoverItemDetail2OT = strHandoverItemDetail2OT.Replace("<Item_Description>", objHandoverItem.Item_Description)
        strHandoverItemDetail2OT = strHandoverItemDetail2OT.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
        strHandoverItemDetail2OT = strHandoverItemDetail2OT.Replace("<Item_Info>", Replace(GeneralManager.GetLocalizedItemInfo(objHandoverItem.Item_Info, GeneralManager.GetCultureCode), " , ", " <br /> "))
        strHandoverItemDetail2OT = strHandoverItemDetail2OT.Replace("<Qty>", objHandoverItem.Quantity)
        strHandoverItemDetail2OT = strHandoverItemDetail2OT.Replace("<Status>", strStatusOT)
        strHandoverItemDetail2OT = strHandoverItemDetail2OT.Replace("<Date>", objHandoverItem.Status_Date)
        strHandoverItemDetail2OT = strHandoverItemDetail2OT.Replace("<Status_Remark>", objHandoverItem.Status_Remark)
        blnFlag2 = True
      End If

      If rObjHandoverItem.Action = "UPDATE" Then
        If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusDamaged Or _
        objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusLost Then
          strHandoverItemDetail3 = strHandoverItemDetail3 + "<tr><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Status></td><td><Date></td><td><Status_Remark></td></tr>"
          strHandoverItemDetail3 = strHandoverItemDetail3.Replace("<Item_Description>", objHandoverItem.Item_Description)
          strHandoverItemDetail3 = strHandoverItemDetail3.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
          strHandoverItemDetail3 = strHandoverItemDetail3.Replace("<Item_Info>", Replace(objHandoverItem.Item_Info, " , ", " <br /> "))
          strHandoverItemDetail3 = strHandoverItemDetail3.Replace("<Qty>", objHandoverItem.Quantity)
          strHandoverItemDetail3 = strHandoverItemDetail3.Replace("<Status>", strStatusEN)
          strHandoverItemDetail3 = strHandoverItemDetail3.Replace("<Date>", objHandoverItem.Status_Date)
          strHandoverItemDetail3 = strHandoverItemDetail3.Replace("<Status_Remark>", objHandoverItem.Status_Remark)

          strHandoverItemDetail3OT = strHandoverItemDetail3OT + "<tr><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Status></td><td><Date></td><td><Status_Remark></td></tr>"
          strHandoverItemDetail3OT = strHandoverItemDetail3OT.Replace("<Item_Description>", objHandoverItem.Item_Description)
          strHandoverItemDetail3OT = strHandoverItemDetail3OT.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
          strHandoverItemDetail3OT = strHandoverItemDetail3OT.Replace("<Item_Info>", Replace(GeneralManager.GetLocalizedItemInfo(objHandoverItem.Item_Info, GeneralManager.GetCultureCode), " , ", " <br /> "))
          strHandoverItemDetail3OT = strHandoverItemDetail3OT.Replace("<Qty>", objHandoverItem.Quantity)
          strHandoverItemDetail3OT = strHandoverItemDetail3OT.Replace("<Status>", strStatusOT)
          strHandoverItemDetail3OT = strHandoverItemDetail3OT.Replace("<Date>", objHandoverItem.Status_Date)
          strHandoverItemDetail3OT = strHandoverItemDetail3OT.Replace("<Status_Remark>", objHandoverItem.Status_Remark)
          blnFlag3 = True
        End If
      End If

      If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusCancel Then
        strHandoverItemDetail4 = strHandoverItemDetail4 + "<tr><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Status></td><td><Date></td><td><Status_Remark></td></tr>"
        strHandoverItemDetail4 = strHandoverItemDetail4.Replace("<Item_Description>", objHandoverItem.Item_Description)
        strHandoverItemDetail4 = strHandoverItemDetail4.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
        strHandoverItemDetail4 = strHandoverItemDetail4.Replace("<Item_Info>", Replace(objHandoverItem.Item_Info, " , ", " <br /> "))
        strHandoverItemDetail4 = strHandoverItemDetail4.Replace("<Qty>", objHandoverItem.Quantity)
        strHandoverItemDetail4 = strHandoverItemDetail4.Replace("<Status>", strStatusEN)
        strHandoverItemDetail4 = strHandoverItemDetail4.Replace("<Date>", objHandoverItem.Status_Date)
        strHandoverItemDetail4 = strHandoverItemDetail4.Replace("<Status_Remark>", objHandoverItem.Status_Remark)

        strHandoverItemDetail4OT = strHandoverItemDetail4OT + "<tr><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Status></td><td><Date></td><td><Status_Remark></td></tr>"
        strHandoverItemDetail4OT = strHandoverItemDetail4OT.Replace("<Item_Description>", objHandoverItem.Item_Description)
        strHandoverItemDetail4OT = strHandoverItemDetail4OT.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
        strHandoverItemDetail4OT = strHandoverItemDetail4OT.Replace("<Item_Info>", Replace(GeneralManager.GetLocalizedItemInfo(objHandoverItem.Item_Info, GeneralManager.GetCultureCode), " , ", " <br /> "))
        strHandoverItemDetail4OT = strHandoverItemDetail4OT.Replace("<Qty>", objHandoverItem.Quantity)
        strHandoverItemDetail4OT = strHandoverItemDetail4OT.Replace("<Status>", strStatusOT)
        strHandoverItemDetail4OT = strHandoverItemDetail4OT.Replace("<Date>", objHandoverItem.Status_Date)
        strHandoverItemDetail4OT = strHandoverItemDetail4OT.Replace("<Status_Remark>", objHandoverItem.Status_Remark)
        blnFlag4 = True
      End If

      If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusProcessing Then
        strHandoverItemDetail5 = strHandoverItemDetail5 + "<tr><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Status></td><td><Date></td><td><Status_Remark></td></tr>"
        strHandoverItemDetail5 = strHandoverItemDetail5.Replace("<Item_Description>", objHandoverItem.Item_Description)
        strHandoverItemDetail5 = strHandoverItemDetail5.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
        strHandoverItemDetail5 = strHandoverItemDetail5.Replace("<Item_Info>", Replace(objHandoverItem.Item_Info, " , ", " <br /> "))
        strHandoverItemDetail5 = strHandoverItemDetail5.Replace("<Qty>", objHandoverItem.Quantity)
        strHandoverItemDetail5 = strHandoverItemDetail5.Replace("<Status>", strStatusEN)
        strHandoverItemDetail5 = strHandoverItemDetail5.Replace("<Date>", objHandoverItem.Status_Date)
        strHandoverItemDetail5 = strHandoverItemDetail5.Replace("<Status_Remark>", objHandoverItem.Status_Remark)

        strHandoverItemDetail5OT = strHandoverItemDetail5OT + "<tr><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Status></td><td><Date></td><td><Status_Remark></td></tr>"
        strHandoverItemDetail5OT = strHandoverItemDetail5OT.Replace("<Item_Description>", objHandoverItem.Item_Description)
        strHandoverItemDetail5OT = strHandoverItemDetail5OT.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
        strHandoverItemDetail5OT = strHandoverItemDetail5OT.Replace("<Item_Info>", Replace(GeneralManager.GetLocalizedItemInfo(objHandoverItem.Item_Info, GeneralManager.GetCultureCode), " , ", " <br /> "))
        strHandoverItemDetail5OT = strHandoverItemDetail5OT.Replace("<Qty>", objHandoverItem.Quantity)
        strHandoverItemDetail5OT = strHandoverItemDetail5OT.Replace("<Status>", strStatusOT)
        strHandoverItemDetail5OT = strHandoverItemDetail5OT.Replace("<Date>", objHandoverItem.Status_Date)
        strHandoverItemDetail5OT = strHandoverItemDetail5OT.Replace("<Status_Remark>", objHandoverItem.Status_Remark)
        blnFlag5 = True
      End If

    Next
    strHandoverItemDetail1 = strHandoverItemDetail1 + "</table>"
    strHandoverItemDetail1OT = strHandoverItemDetail1OT + "</table>"
    strHandoverItemDetail2 = strHandoverItemDetail2 + "</table>"
    strHandoverItemDetail2OT = strHandoverItemDetail2OT + "</table>"
    strHandoverItemDetail3 = strHandoverItemDetail3 + "</table>"
    strHandoverItemDetail3OT = strHandoverItemDetail3OT + "</table>"
    strHandoverItemDetail4 = strHandoverItemDetail4 + "</table>"
    strHandoverItemDetail4OT = strHandoverItemDetail4OT + "</table>"
    strHandoverItemDetail5 = strHandoverItemDetail5 + "</table>"
    strHandoverItemDetail5OT = strHandoverItemDetail5OT + "</table>"

    'retrieve Request pdf
    objApprovalForm = Nothing
    objApprovalForm = ApprovalManager.GetRequestForm(rObjHandoverItem.Request_SysNo, rObjMessage)

    '--------  
    strEmailMessage1 = strEmailMessage1.Replace("<HandoverItem_Detail>", strDetailHeader_En & strHandoverItemDetail1)
    strEmailMessage1 = strEmailMessage1.Replace("<HandoverItem_Detail2>", strDetailHeader_Ot & strHandoverItemDetail1OT)
    If strEmailRecepient1 <> "" And blnFlag1 Then
      If objApprovalForm IsNot Nothing Then
        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient1, "", strEmailCC1, strEmailSubject1, strEmailMessage1, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo)
      Else
        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient1, "", strEmailCC1, strEmailSubject1, strEmailMessage1, GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo)
      End If
    End If
    '--------
    strEmailMessage2 = strEmailMessage2.Replace("<HandoverItem_Detail>", strDetailHeader_En & strHandoverItemDetail2)
    strEmailMessage2 = strEmailMessage2.Replace("<HandoverItem_Detail2>", strDetailHeader_Ot & strHandoverItemDetail2OT)
    If strEmailRecepient2 <> "" And blnFlag2 Then
      If objApprovalForm IsNot Nothing Then
        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient2, "", strEmailCC2, strEmailSubject2, strEmailMessage2, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo)
      Else
        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient2, "", strEmailCC2, strEmailSubject2, strEmailMessage2, GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo)
      End If
    End If

    '--------   
    strEmailMessage3 = strEmailMessage3.Replace("<HandoverItem_Detail>", strDetailHeader_En & strHandoverItemDetail3)
    strEmailMessage3 = strEmailMessage3.Replace("<HandoverItem_Detail2>", strDetailHeader_Ot & strHandoverItemDetail3OT)
    If strEmailRecepient3 <> "" And blnFlag3 Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient3, "", strEmailCC3, strEmailSubject3, strEmailMessage3, GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo)
    '--------   
    strEmailMessage4 = strEmailMessage4.Replace("<HandoverItem_Detail>", strDetailHeader_En & strHandoverItemDetail4)
    strEmailMessage4 = strEmailMessage4.Replace("<HandoverItem_Detail2>", strDetailHeader_Ot & strHandoverItemDetail4OT)
    If strEmailRecepient4 <> "" And blnFlag4 Then
      If objApprovalForm IsNot Nothing Then
        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient4, "", strEmailCC4, strEmailSubject4, strEmailMessage4, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo)
      Else
        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient4, "", strEmailCC4, strEmailSubject4, strEmailMessage4, GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo)
      End If
    End If
    '--------   
    strEmailMessage5 = strEmailMessage5.Replace("<HandoverItem_Detail>", strDetailHeader_En & strHandoverItemDetail5)
    strEmailMessage5 = strEmailMessage5.Replace("<HandoverItem_Detail2>", strDetailHeader_Ot & strHandoverItemDetail5OT)
    If strEmailRecepient5 <> "" And blnFlag5 Then
      If objApprovalForm IsNot Nothing Then
        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient5, "", strEmailCC5, strEmailSubject5, strEmailMessage5, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo)
      Else
        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient5, "", strEmailCC5, strEmailSubject5, strEmailMessage5, GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo)
      End If
    End If

    Return rObjMessage


  End Function

  Public Shared Function InsertUpdateHandoverItem(ByVal rObjHandoverItem As HandoverItem) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Handover insertion / updating.                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objMessage2 As MessageObject = Nothing
    Dim lstRequestBankToken As List(Of RequestItem) = New List(Of RequestItem)
    Dim intPrint As Integer = 0

    Try

      objMessage = New MessageObject()
      objMessage2 = New MessageObject()
      rObjHandoverItem.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjHandoverItem.Created_By = GeneralManager.GetCurrentUserID
      rObjHandoverItem.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call HandoverItemDB.InsertUpdateHandoverItem(rObjHandoverItem, objMessage)
      intPrint = objMessage.MsgNumber
      '--- release lock
      If (rObjHandoverItem.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjHandoverItem.Company_Code
        objLocking.Section_ID = rObjHandoverItem.Section_ID
        objLocking.Record_ID = rObjHandoverItem.Handover_SysNo
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      SendEmailInsertUpdateHandoverItem(rObjHandoverItem, objMessage)

      'insert to Item bank token detail
      ItemBankTokenDB.InsertUpdateItemBankTokenDetailByHandoverSysNo(rObjHandoverItem.Handover_SysNo, objMessage)
      'End of insert to Item bank token detail


      objMessage.ReturnKey = rObjHandoverItem.Handover_SysNo
      objMessage.MsgNumber = intPrint
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateHandoverPurchaseFormStatus(ByVal rStrHandoverSysNo As String, ByVal rBlnStatus As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Handover Status updating.                               ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call HandoverItemDB.UpdateHandoverPurchaseFormStatus(GeneralManager.GetCurrentCompanyCode(), rStrHandoverSysNo, rBlnStatus, objMessage)

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode()
      objLocking.Section_ID = GetHandoverItemObjectProperty.Section_ID
      objLocking.Record_ID = rStrHandoverSysNo
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      'Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateHandoverItemStatus(ByVal rObjHandoverItem As HandoverItem) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Handover Status updating.                               ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjHandoverItem.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call HandoverItemDB.UpdateHandoverItemStatus(rObjHandoverItem, objMessage)

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjHandoverItem.Company_Code
      objLocking.Section_ID = rObjHandoverItem.Section_ID
      objLocking.Record_ID = rObjHandoverItem.Handover_SysNo
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      SendEmailInsertUpdateHandoverItem(rObjHandoverItem, objMessage)

      'delete Item bank token detail
      ItemBankTokenDB.DeleteItemBankTokenDetailByHandoverSysNo(rObjHandoverItem.Handover_SysNo, objMessage)
      'End of delete Item bank token detail

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

#End Region

#Region "Public Functions (Handover Item Detail)"

  Public Shared Function GetHandoverItemDetail(ByVal rStrHandoverSysNo As String, ByVal rIntSequence As Integer, ByRef rObjMessage As MessageObject) As HandoverItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Handover Item Detail record.                        ---
    '-----------------------------------------------------------------------------------------
    Dim objHandoverItem As HandoverItem = Nothing

    Try

      rObjMessage = New MessageObject()

      objHandoverItem = HandoverItemDB.GetHandoverItemDetail(GeneralManager.GetCurrentCompanyCode, rStrHandoverSysNo, rIntSequence, rObjMessage)

      Return objHandoverItem

    Catch ex As SqlException
      Return objHandoverItem
      Throw
    End Try

  End Function

  Public Shared Function GetHandoverItemDetails(ByVal rStrHandoverSysNo As String, ByRef rObjMessage As MessageObject, ByVal rstrSort As String) As List(Of HandoverItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Handover Item Detail records                        ---
    '-----------------------------------------------------------------------------------------
    Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
    'Dim dtsDataSet As New DataSet

    Try

      rObjMessage = New MessageObject()

      lstHandoverItems = HandoverItemDB.GetHandoverItemDetails(GeneralManager.GetCurrentCompanyCode, rStrHandoverSysNo, rObjMessage, rstrSort)

      Return lstHandoverItems

    Catch ex As SqlException
      Return lstHandoverItems
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateHandoverItemDetail(ByVal rObjHandoverItem As HandoverItem) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Handover Item Detail insertion / updating.              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjHandoverItem.Company_Code = GeneralManager.GetCurrentCompanyCode

      Call HandoverItemDB.InsertUpdateHandoverItemDetail(rObjHandoverItem, objMessage)

      objMessage.ReturnKey = rObjHandoverItem.Item_Code
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteHandoverItemDetails(ByVal rStrHandoverSysNo As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs delete Handover Item Detail records.                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call HandoverItemDB.DeleteHandoverItemDetails(GeneralManager.GetCurrentCompanyCode, rStrHandoverSysNo, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function CheckItemUsedInHandover(ByVal rStrItemSysNo As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs delete Handover Item Detail records.                    ---
    '-----------------------------------------------------------------------------------------

    Try

      CheckItemUsedInHandover = HandoverItemDB.CheckItemUsedInHandover(GeneralManager.GetCurrentCompanyCode, rStrItemSysNo, rObjMessage)

    Catch ex As SqlException

      Throw
    End Try

  End Function

  Public Shared Function GetHandoverItemDetail_MobilePhone(ByVal rStrSeq As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As HandoverItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Handover Item record.                               ---
    '-----------------------------------------------------------------------------------------

    Dim objHandoverItem As HandoverItem = New HandoverItem()
    Try

      rObjMessage = New MessageObject()

      objHandoverItem = HandoverItemDB.GetHandoverItemDetail_MobilePhone(rStrSeq, GeneralManager.GetCurrentCompanyCode, rStrEmpID, rObjMessage)

      Return objHandoverItem

    Catch ex As SqlException
      Return objHandoverItem
      Throw
    End Try

  End Function

  Public Shared Function GetHandoverItemDetailsByEmployeeID(ByVal rStrEmployeeID As String, _
                                              ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HandoverItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Handover Item Detail records                        ---
    '-----------------------------------------------------------------------------------------
    Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
    'Dim dtsDataSet As New DataSet

    Try

      rObjMessage = New MessageObject()

      lstHandoverItems = HandoverItemDB.GetHandoverItemDetailsByEmployeeID(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rObjMessage, rStrSort)

      Return lstHandoverItems

    Catch ex As SqlException
      Return lstHandoverItems
      Throw
    End Try

  End Function

  Public Shared Function UpdateHandoverDetailStatus(ByVal rStrItemSysNo As String, ByVal rStrStatus As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Handover Status updating.                               ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call HandoverItemDB.UpdateHandoverDetailStatus(GeneralManager.GetCurrentCompanyCode(), rStrItemSysNo, rStrStatus, objMessage)

      Return objMessage

    Catch ex As SqlException
      'Return objMessage
      Throw
    End Try

  End Function
#End Region

End Class
