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

    Public Shared Function GetHandoverItem(ByVal rStrHandoverSysNo As String, ByRef rObjMessage As MessageObject, Optional rStrRequestSysNo As String = "") As HandoverItem

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Handover Item record.                               ---
        '-----------------------------------------------------------------------------------------

        Dim objHandoverItem As HandoverItem = Nothing
        Try

            rObjMessage = New MessageObject()

            If Not String.IsNullOrEmpty(rStrHandoverSysNo) Then
                objHandoverItem = HandoverItemDB.GetHandoverItem(GeneralManager.GetCurrentCompanyCode, rStrHandoverSysNo, rObjMessage)
            Else
                objHandoverItem = New HandoverItem()
                If Not String.IsNullOrEmpty(rStrRequestSysNo) Then
                    Dim objRequest As RequestItem = RequestItemManager.GetRequestItem(rStrRequestSysNo, rObjMessage)
                    objHandoverItem.Request_SysNo = objRequest.Request_SysNo
                    objHandoverItem.Request_RefNo = objRequest.Request_RefNo
                    objHandoverItem.Employee_ID = objRequest.Employee_ID
                    objHandoverItem.ItemProvider_Code = objRequest.ItemProvider_Code
                End If
            End If

            If objHandoverItem Is Nothing Then
                rObjMessage.MsgCode = "NoDataIsRetrieved"
            End If

            Return objHandoverItem

        Catch ex As SqlException
            Return objHandoverItem
            Throw
        End Try

    End Function

    Public Shared Function GetHandoverItems(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                            ByVal rStrReportingToName As String, ByVal rStrHODName As String,
                                            ByVal rStrHandoverRefNo As String, ByVal rStrRequestRefNo As String, ByVal rStrItemProvider As String,
                                            ByVal rStrDateFrom As String, ByVal rStrDateTo As String,
                                            ByVal rStrStatus As String, ByVal rStrItemStatus As String, ByVal rStrUserID As String,
                                            ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of HandoverItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Handover Item Records                               ---
        '-----------------------------------------------------------------------------------------
        Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
        Dim objSystemAccess As SystemAccess = Nothing
        Try

            rObjMessage = New MessageObject()

            lstHandoverItems = HandoverItemDB.GetHandoverItems(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrReportingToName, rStrHODName, rStrHandoverRefNo, rStrRequestRefNo, rStrItemProvider, rStrDateFrom, rStrDateTo, rStrStatus, rStrItemStatus, rStrUserID, rStrSort, rObjMessage)



            'Dim objGroupItemProviderCS As User = UserManager.GetUserGroup(rStrUserID, GeneralManager.GetGroupItemProviderCS, rObjMessage)

            'If (objGroupItemProviderCS IsNot Nothing) Then
            '    'only apply to CS group, payroll and nonpayroll see each list
            '    Dim objGroupBTNPayroll As User = UserManager.GetUserGroup(rStrUserID, GeneralManager.GetGroupBTNonePayroll, rObjMessage)
            '    Dim objGroupBTPayroll As User = UserManager.GetUserGroup(rStrUserID, GeneralManager.GetGroupBTPayroll, rObjMessage)

            '    For Each objHandoverItem As HandoverItem In lstHandoverItems.ToList
            '        If (objHandoverItem.Item_Code = "BTOKEN") Then
            '            Dim BankTokenRequestType = ItemBankTokenManager.GetRequestItemBankTokenType(objHandoverItem.Request_SysNo, rObjMessage)

            '            If (BankTokenRequestType = "Non-Payroll" And objGroupBTNPayroll Is Nothing And objGroupBTPayroll IsNot Nothing) Then
            '                lstHandoverItems.Remove(objHandoverItem)
            '            ElseIf (BankTokenRequestType = "Payroll" And objGroupBTNPayroll IsNot Nothing And objGroupBTPayroll Is Nothing) Then
            '                lstHandoverItems.Remove(objHandoverItem)
            '            End If
            '        End If
            '    Next



            'End If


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

    Public Shared Function GetItemTable(ByVal rLstHandoverItem As List(Of HandoverItem), ByVal rStrLanguage As String, Optional ByVal rLstItemStatus As List(Of String) = Nothing) As String
        Dim strHeader As String = ""

        If rStrLanguage.ToLower() = "en-us" Then
            strHeader = "<table border='1' bordercolor='BLACK' width='850px' cellpadding='4' cellspacing='0'> <tr style ='background-color:#f4d028;' > <th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "ItemDescription", GeneralManager.GetENLanguage) + "</th><th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "ItemRemarks", GeneralManager.GetENLanguage) + "</th><th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "ItemInfo", GeneralManager.GetENLanguage) + "</th><th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "Qty", GeneralManager.GetENLanguage) + "</th><th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "Status", GeneralManager.GetENLanguage) + "</th><th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "_Date", GeneralManager.GetENLanguage) + "</th><th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "StatusRemark", GeneralManager.GetENLanguage) + "</th></tr>"
        Else
            strHeader = "<table border='1' bordercolor='BLACK' width='850px' cellpadding='4' cellspacing='0'> <tr style ='background-color:#f4d028;' > <th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "ItemDescription", GeneralManager.GetCultureCode) + "</th><th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "ItemRemarks", GeneralManager.GetCultureCode) + "</th><th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "ItemInfo", GeneralManager.GetCultureCode) + "</th><th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "Qty", GeneralManager.GetCultureCode) + "</th><th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "Status", GeneralManager.GetCultureCode) + "</th><th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "_Date", GeneralManager.GetCultureCode) + "</th><th>" +
                                    GeneralManager.GetGlobalResourceObject("Caption", "StatusRemark", GeneralManager.GetCultureCode) + "</th></tr>"

        End If


        Dim dtHandoverItemDetailStatus As DataTable = MasterManager.GetMasterListActive("SYSHANDOVERITEMDETAILSTATUS", String.Empty).Tables(0)
        Dim strTable As String = strHeader
        Dim blnProcItemApproval As Boolean = rLstHandoverItem.Where(Function(k) k.Proc_RequiredApproval = True).Any()

        For Each objHandoverItem As HandoverItem In rLstHandoverItem
            If Not objHandoverItem.Send_Email Then Continue For

            Dim strStatusEN As String = (From row In dtHandoverItemDetailStatus.AsEnumerable() Where row.Field(Of String)("Code") = objHandoverItem.ItemDetail_Status And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
            Dim strStatusOT As String = (From row In dtHandoverItemDetailStatus.AsEnumerable() Where row.Field(Of String)("Code") = objHandoverItem.ItemDetail_Status And row.Field(Of String)("Culture_Code") = GeneralManager.GetCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()

            strTable = strTable + "<tr><td><Item_Description></td><td><Item_Remarks></td><td><Item_Info></td><td><Qty></td><td><Status></td><td><Date></td><td><Status_Remark></td></tr>"
            If rStrLanguage.ToLower() = "en-us" Then
                strTable = strTable.Replace("<Item_Description>", objHandoverItem.Item_Description)
                strTable = strTable.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
                strTable = strTable.Replace("<Item_Info>", Replace(objHandoverItem.Item_Info, " , ", " <br /> "))
                strTable = strTable.Replace("<Qty>", objHandoverItem.Quantity)
                strTable = strTable.Replace("<Status>", strStatusEN)
                strTable = strTable.Replace("<Date>", objHandoverItem.Status_Date)
                strTable = strTable.Replace("<Status_Remark>", objHandoverItem.Status_Remark)
            Else
                strTable = strTable.Replace("<Item_Description>", objHandoverItem.Item_Description)
                strTable = strTable.Replace("<Item_Remarks>", objHandoverItem.Item_Remark)
                strTable = strTable.Replace("<Item_Info>", Replace(GeneralManager.GetLocalizedItemInfo(objHandoverItem.Item_Info, GeneralManager.GetCultureCode), " , ", " <br /> "))
                strTable = strTable.Replace("<Qty>", objHandoverItem.Quantity)
                strTable = strTable.Replace("<Status>", strStatusOT)
                strTable = strTable.Replace("<Date>", objHandoverItem.Status_Date)
                strTable = strTable.Replace("<Status_Remark>", objHandoverItem.Status_Remark)
            End If
        Next

        strTable = strTable + "</table>"

        Return strTable
    End Function
    Public Shared Function SendEmailInsertUpdateHandoverItem(ByVal rObjHandoverItem As HandoverItem, ByRef rObjMessage As MessageObject, Optional ByVal rStrEmailPrefix As String = "") As MessageObject
        Dim strEmailFrom As String = ""
        Dim lstHandoverItemDetail As List(Of HandoverItem)

        Dim strDetailHeader_En As String = ""
        Dim strDetailHeader_Ot As String = ""

        Dim strHandoverItemDetail As String = ""
        Dim strHandoverItemDetailOT As String = ""

        Dim strEmailRecepient1 As String = ""
        Dim strEmailSubject1 As String = ""
        Dim strEmailMessage1 As String = ""
        Dim strEmailCC1 As String = ""
        Dim blnFlag1 As Boolean = False

        'Dim strHandoverItemDetail2 As String = ""
        'Dim strHandoverItemDetail2OT As String = ""
        Dim strEmailRecepient2 As String = ""
        Dim strEmailSubject2 As String = ""
        Dim strEmailMessage2 As String = ""
        Dim strEmailCC2 As String = ""
        Dim blnFlag2 As Boolean = False

        'Dim strHandoverItemDetail3 As String = ""
        'Dim strHandoverItemDetail3OT As String = ""
        Dim strEmailRecepient3 As String = ""
        Dim strEmailSubject3 As String = ""
        Dim strEmailMessage3 As String = ""
        Dim strEmailCC3 As String = ""
        Dim blnFlag3 As Boolean = False

        'Dim strHandoverItemDetail4 As String = ""
        'Dim strHandoverItemDetail4OT As String = ""
        Dim strEmailRecepient4 As String = ""
        Dim strEmailSubject4 As String = ""
        Dim strEmailMessage4 As String = ""
        Dim strEmailCC4 As String = ""
        Dim blnFlag4 As Boolean = False

        'Dim strHandoverItemDetail5 As String = ""
        'Dim strHandoverItemDetail5OT As String = ""
        Dim strEmailRecepient5 As String = ""
        Dim strEmailSubject5 As String = ""
        Dim strEmailMessage5 As String = ""
        Dim strEmailCC5 As String = ""
        Dim blnFlag5 As Boolean = False

        ''purchasing
        'Dim strHandoverItemDetail6 As String = ""
        'Dim strHandoverItemDetail6OT As String = ""
        Dim strEmailRecepient6 As String = ""
        Dim strEmailSubject6 As String = ""
        Dim strEmailMessage6 As String = ""
        Dim strEmailCC6 As String = ""
        Dim blnFlag6 As Boolean = False

        Dim strEmailRecepient7 As String = ""
        Dim strEmailSubject7 As String = ""
        Dim strEmailMessage7 As String = ""
        Dim strEmailCC7 As String = ""
        Dim blnFlag7 As Boolean = False

        Dim strEmailRecepient8 As String = ""
        Dim strEmailSubject8 As String = ""
        Dim strEmailMessage8 As String = ""
        Dim strEmailCC8 As String = ""
        Dim blnFlag8 As Boolean = False
        Dim blnFlag9 As Boolean = False

        Dim objApprovalForm As Approval = New Approval

        strEmailFrom = GeneralManager.GetEmailAddress

        Try
            Dim objRequest As RequestItem = Nothing
            objRequest = RequestItemManager.GetRequestItem(rObjHandoverItem.Request_SysNo, rObjMessage)

            Dim objEmp As Employee = Nothing
            objEmp = EmployeeManager.GetEmployee(rObjHandoverItem.Employee_ID, rObjMessage)
            If rObjMessage.MsgCode <> "" Then Return rObjMessage

            '--Handover item detail
            lstHandoverItemDetail = rObjHandoverItem.HandoverItem_Detail

            Dim strEmailRequester_By As String = ""
            Dim strEmailOnBehalf_By As String = ""
            Dim strEmailRequester_ByName As String = ""
            Dim strEmailHOD As String = ""

            Dim dtItemProvider As DataTable = MasterManager.GetMasterListActive("SYSITEMPROVIDER", String.Empty).Tables(0)
            Dim strItemProviderDescEN As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjHandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
            Dim strItemProviderDescOT As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjHandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetUserCulture Select row.Field(Of String)("Description")).SingleOrDefault()

            If objRequest IsNot Nothing Then
                If Not String.IsNullOrEmpty(objRequest.Request_By) Then
                    Dim objRequester As Employee = EmployeeManager.GetEmployee(objRequest.Request_By, rObjMessage)
                    'TOCHECK: 2017.12.27 Fixing on Employee email
                    ' strEmailRequester_By = objRequester.Employee_Email
                    strEmailRequester_By = EmployeeManager.GetEmployeeEmailRecipients(objRequester.Employee_ID, rObjMessage)
                    strEmailRequester_ByName = objRequester.Employee_Name
                End If
                If Not String.IsNullOrEmpty(objRequest.OnBehalf_By) Then
                    Dim objEmpOnBehalf As Employee = EmployeeManager.GetEmployee(objRequest.OnBehalf_By, rObjMessage)
                    If objEmpOnBehalf IsNot Nothing Then
                        'TOCHECK: 2017.12.27 Fixing on Employee email
                        'strEmailOnBehalf_By = objEmpOnBehalf.Employee_Email
                        strEmailOnBehalf_By = EmployeeManager.GetEmployeeEmailRecipients(objEmpOnBehalf.Employee_ID, rObjMessage)
                    Else
                        Dim objUserOnBehalf As User = UserManager.GetUser(objRequest.OnBehalf_By, rObjMessage)
                        If objUserOnBehalf IsNot Nothing Then
                            If objUserOnBehalf.Status = GeneralManager.GetStatusActive Then strEmailOnBehalf_By = objUserOnBehalf.Email
                        End If
                    End If
                End If
            End If
            If objEmp IsNot Nothing Then
                'TOCHECK: 2017.12.27 Fixing on Employee email
                If Not String.IsNullOrEmpty(objEmp.HOD_ID) Then
                    'strEmailHOD = EmployeeManager.GetEmployee(objEmp.HOD_ID, rObjMessage).Employee_Email
                    strEmailHOD = EmployeeManager.GetEmployeeEmailRecipients(objEmp.HOD_ID, rObjMessage)
                End If

            End If

            'strDetailHeader_En = "<table border='1' bordercolor='BLACK' width='850px' cellpadding='4' cellspacing='0'> <tr style ='background-color:#f4d028;' > <th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "ItemDescription", GeneralManager.GetENLanguage) + "</th><th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "ItemRemarks", GeneralManager.GetENLanguage) + "</th><th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "ItemInfo", GeneralManager.GetENLanguage) + "</th><th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "Qty", GeneralManager.GetENLanguage) + "</th><th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "Status", GeneralManager.GetENLanguage) + "</th><th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "_Date", GeneralManager.GetENLanguage) + "</th><th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "StatusRemark", GeneralManager.GetENLanguage) + "</th></tr>"

            'strDetailHeader_Ot = "<table border='1' bordercolor='BLACK' width='850px' cellpadding='4' cellspacing='0'> <tr style ='background-color:#f4d028;' > <th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "ItemDescription", GeneralManager.GetCultureCode) + "</th><th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "ItemRemarks", GeneralManager.GetCultureCode) + "</th><th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "ItemInfo", GeneralManager.GetCultureCode) + "</th><th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "Qty", GeneralManager.GetCultureCode) + "</th><th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "Status", GeneralManager.GetCultureCode) + "</th><th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "_Date", GeneralManager.GetCultureCode) + "</th><th>" + _
            '                        GeneralManager.GetGlobalResourceObject("Caption", "StatusRemark", GeneralManager.GetCultureCode) + "</th></tr>"


            '----------------------------------------
            'email to employee - Acknowledgement of Handover Item
            '----------------------------------------

            strEmailRecepient1 = ""

            Dim lstEmp1 As List(Of Employee)
            lstEmp1 = EmployeeManager.GetEmployeeEmails(rObjHandoverItem.Employee_ID, rObjMessage, "")
            If lstEmp1.Count > 0 Then
                If strEmailRecepient1 = "" Then
                    strEmailRecepient1 = lstEmp1.Item(0).Email.Trim
                Else
                    strEmailRecepient1 = strEmailRecepient1 & ";" & lstEmp1.Item(0).Email.Trim
                End If
            End If
            '2017.11.07 Fix send employee email only to primary email
            'For Each objEmpEmail1 As Employee In lstEmp1
            '  strEmailRecepient1 = strEmailRecepient1 & objEmpEmail1.Email & ";"
            'Next

            strEmailCC1 = ""
            'strEmailCC1 = strEmailRequester_By.Replace(",", ";") & ";" & strEmailOnBehalf_By.Replace(",", ";") & ";"

            If Not String.IsNullOrEmpty(strEmailRequester_By) Then strEmailCC1 = strEmailCC1 & ";" & strEmailRequester_By.Replace(",", ";") & ";"
            If Not String.IsNullOrEmpty(strEmailOnBehalf_By) Then strEmailCC1 = strEmailCC1 & ";" & strEmailOnBehalf_By.Replace(",", ";") & ";"
            If Not String.IsNullOrEmpty(strEmailHOD) Then strEmailCC1 = strEmailCC1 & ";" & strEmailHOD.Replace(",", ";") & ";"

            If rObjHandoverItem.ItemProvider_Code = GeneralManager.GetItemProviderITCode Then
                strEmailCC1 = strEmailCC1 & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, rObjMessage)
            ElseIf rObjHandoverItem.ItemProvider_Code = GeneralManager.GetItemProviderHRCode Then
                strEmailCC1 = strEmailCC1 & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderHR, rObjMessage)
            ElseIf rObjHandoverItem.ItemProvider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode Then
                strEmailCC1 = strEmailCC1 & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderCS, rObjMessage, rObjHandoverItem.Request_SysNo)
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


            'strHandoverItemDetail1 = ""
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

            'strHandoverItemDetail2 = ""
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


            'If rObjHandoverItem.Action = "UPDATE" Then
            strEmailSubject3 = strEmailSubject3.Replace("<Employee_ID>", rObjHandoverItem.Employee_ID)
            strEmailSubject3 = strEmailSubject3.Replace("<Employee_Name>", objEmp.Employee_Name)

            strEmailMessage3 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationToHRMessage")

            strEmailMessage3 = strEmailMessage3.Replace("<Employee_Name>", objEmp.Employee_Name)
            strEmailMessage3 = strEmailMessage3.Replace("<Handover_RefNo>", rObjHandoverItem.Handover_RefNo)
            strEmailMessage3 = strEmailMessage3.Replace("<Request_RefNo>", rObjHandoverItem.Request_RefNo)
            strEmailMessage3 = strEmailMessage3.Replace("<ItemProvider_desc>", strItemProviderDescEN)
            strEmailMessage3 = strEmailMessage3.Replace("<ItemProvider_desc2>", strItemProviderDescOT)

            'lstHandoverItemDetail = Nothing
            'lstHandoverItemDetail = HandoverItemDB.GetHandoverItemDetails_History(rObjHandoverItem.Company_Code, rObjHandoverItem.Handover_SysNo, rObjMessage)

            'strHandoverItemDetail3 = ""
            'strHandoverItemDetail3 = strHandoverItemDetail3 + "<table border='1' bordercolor='BLACK' width='850px'> <tr style ='background-color:#f4d028;' > <th>Item Description</th><th>Item Remarks</th><th>Item Info</th><th>Qty</th><th>Status</th><th>Date</th><th>Status Remark</th></tr>"
            blnFlag3 = False
            'End If

            '----------------------------------------
            'email to employee - Cancel handover
            '----------------------------------------

            strEmailRecepient4 = ""


            If objRequest IsNot Nothing Then
                If Not String.IsNullOrEmpty(strEmailRequester_By) Then strEmailRecepient4 = strEmailRecepient4 & ";" & strEmailRequester_By.Replace(",", ";") & ";"
                If Not String.IsNullOrEmpty(strEmailOnBehalf_By) Then strEmailRecepient4 = strEmailRecepient4 & ";" & strEmailOnBehalf_By.Replace(",", ";") & ";"
                If Not String.IsNullOrEmpty(strEmailHOD) Then strEmailCC4 = strEmailCC4 & ";" & strEmailHOD.Replace(",", ";") & ";"
            End If

            strEmailSubject4 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationCancelSubject")
            strEmailMessage4 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationCancelMessage")

            strEmailSubject4 = strEmailSubject4.Replace("<Employee_ID>", rObjHandoverItem.Employee_ID)
            strEmailSubject4 = strEmailSubject4.Replace("<Employee_Name>", objEmp.Employee_Name)

            strEmailMessage4 = strEmailMessage4.Replace("<Requester>", strEmailRequester_ByName)
            strEmailMessage4 = strEmailMessage4.Replace("<Employee_Name>", objEmp.Employee_Name)
            strEmailMessage4 = strEmailMessage4.Replace("<Handover_RefNo>", rObjHandoverItem.Handover_RefNo)
            strEmailMessage4 = strEmailMessage4.Replace("<Request_RefNo>", rObjHandoverItem.Request_RefNo)
            strEmailMessage4 = strEmailMessage4.Replace("<ItemProvider_desc>", strItemProviderDescEN)
            strEmailMessage4 = strEmailMessage4.Replace("<ItemProvider_desc2>", strItemProviderDescOT)

            'strHandoverItemDetail4 = ""
            'strHandoverItemDetail4 = strHandoverItemDetail4 + "<table border='1' bordercolor='BLACK' width='850px'> <tr style ='background-color:#f4d028;' > <th>Item Description</th><th>Item Remarks</th><th>Item Info</th><th>Qty</th><th>Status</th><th>Date</th><th>Status Remark</th></tr>"
            blnFlag4 = False



            '----------------------------------------
            'email to employee - Processing
            '----------------------------------------

            strEmailRecepient5 = strEmailRecepient1
            If objRequest IsNot Nothing Then
                If Not String.IsNullOrEmpty(strEmailRequester_By) Then strEmailRecepient5 = strEmailRecepient5 & ";" & strEmailRequester_By.Replace(",", ";") & ";"
                If Not String.IsNullOrEmpty(strEmailOnBehalf_By) Then strEmailRecepient5 = strEmailRecepient5 & ";" & strEmailOnBehalf_By.Replace(",", ";") & ";"
                If Not String.IsNullOrEmpty(strEmailHOD) Then strEmailCC5 = strEmailCC5 & ";" & strEmailHOD.Replace(",", ";") & ";"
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

            'strHandoverItemDetail5 = ""
            'strHandoverItemDetail5 = strHandoverItemDetail5 + "<table border='1' bordercolor='BLACK' width='850px'> <tr style ='background-color:#f4d028;' > <th>Item Description</th><th>Item Remarks</th><th>Item Info</th><th>Qty</th><th>Status</th><th>Date</th><th>Status Remark</th></tr>"
            blnFlag5 = False


            '----------------------------------------
            'email to employee - Purchasing
            '----------------------------------------

            strEmailRecepient6 = strEmailRecepient1
            If objRequest IsNot Nothing Then
                If Not String.IsNullOrEmpty(strEmailRequester_By) Then strEmailRecepient6 = strEmailRecepient6 & ";" & strEmailRequester_By.Replace(",", ";") & ";"
                If Not String.IsNullOrEmpty(strEmailOnBehalf_By) Then strEmailRecepient6 = strEmailRecepient6 & ";" & strEmailOnBehalf_By.Replace(",", ";") & ";"
                If Not String.IsNullOrEmpty(strEmailHOD) Then strEmailCC6 = strEmailCC6 & ";" & strEmailHOD.Replace(",", ";") & ";"
            End If

            strEmailSubject6 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationPurchasingSubject")
            strEmailMessage6 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemNotificationPurchasingMessage")

            strEmailSubject6 = strEmailSubject6.Replace("<Employee_ID>", rObjHandoverItem.Employee_ID)
            strEmailSubject6 = strEmailSubject6.Replace("<Employee_Name>", objEmp.Employee_Name)
            strEmailSubject6 = strEmailSubject6.Replace("<ItemProvider_desc>", rObjHandoverItem.ItemProvider_Desc)

            strEmailMessage6 = strEmailMessage6.Replace("<Employee_Name>", objEmp.Employee_Name)
            strEmailMessage6 = strEmailMessage6.Replace("<Handover_RefNo>", rObjHandoverItem.Handover_RefNo)
            strEmailMessage6 = strEmailMessage6.Replace("<Request_RefNo>", rObjHandoverItem.Request_RefNo)
            strEmailMessage6 = strEmailMessage6.Replace("<ItemProvider_desc>", strItemProviderDescEN)
            strEmailMessage6 = strEmailMessage6.Replace("<ItemProvider_desc2>", strItemProviderDescOT)

            'strHandoverItemDetail6 = ""
            blnFlag6 = False

            '--------------------------------------------------
            'email to IT Provider and Reviewer - Pending Cancel
            '--------------------------------------------------
            Dim lstITProviders As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupItemProviderIT, rObjMessage, "", GeneralManager.GetStatusActive)
            Dim lstITProviderEmail As List(Of String) = (From obj In lstITProviders Select obj.Email).ToList()
            If lstITProviderEmail.Count > 0 Then strEmailRecepient7 = String.Join(";", lstITProviderEmail)

            Dim lstITReviewers As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupItemReviewerIT, rObjMessage, "", GeneralManager.GetStatusActive)
            Dim lstITReviewerEmail As List(Of String) = (From obj In lstITReviewers Select obj.Email).ToList()
            If lstITReviewerEmail.Count > 0 Then strEmailCC7 = String.Join(";", lstITReviewerEmail)

            strEmailSubject7 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPendingCancelSubject")
            strEmailMessage7 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPendingCancelMessage")

            strEmailSubject7 = strEmailSubject7.Replace("<Employee_ID>", rObjHandoverItem.Employee_ID)
            strEmailSubject7 = strEmailSubject7.Replace("<Employee_Name>", objEmp.Employee_Name)
            strEmailSubject7 = strEmailSubject7.Replace("<ItemProvider_desc>", rObjHandoverItem.ItemProvider_Desc)

            strEmailMessage7 = strEmailMessage7.Replace("<Employee_Name>", objEmp.Employee_Name)
            strEmailMessage7 = strEmailMessage7.Replace("<Handover_RefNo>", rObjHandoverItem.Handover_RefNo)
            strEmailMessage7 = strEmailMessage7.Replace("<Request_RefNo>", rObjHandoverItem.Request_RefNo)
            strEmailMessage7 = strEmailMessage7.Replace("<ItemProvider_desc>", strItemProviderDescEN)
            strEmailMessage7 = strEmailMessage7.Replace("<ItemProvider_desc2>", strItemProviderDescOT)

            '--------------------------------------------------
            'email to IT Provider and Reviewer - Delete
            '--------------------------------------------------
            strEmailSubject8 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRApprovalDeleteSubject")
            strEmailMessage8 = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRApprovalDeleteMessage")

            strEmailSubject8 = strEmailSubject8.Replace("<Employee_ID>", rObjHandoverItem.Employee_ID)
            strEmailSubject8 = strEmailSubject8.Replace("<Employee_Name>", objEmp.Employee_Name)
            strEmailSubject8 = strEmailSubject8.Replace("<ItemProvider_desc>", rObjHandoverItem.ItemProvider_Desc)

            strEmailMessage8 = strEmailMessage8.Replace("<Employee_Name>", objEmp.Employee_Name)
            strEmailMessage8 = strEmailMessage8.Replace("<Handover_RefNo>", rObjHandoverItem.Handover_RefNo)
            strEmailMessage8 = strEmailMessage8.Replace("<Request_RefNo>", rObjHandoverItem.Request_RefNo)
            strEmailMessage8 = strEmailMessage8.Replace("<ItemProvider_desc>", strItemProviderDescEN)
            strEmailMessage8 = strEmailMessage8.Replace("<ItemProvider_desc2>", strItemProviderDescOT)

            ''''''''''''''''''''''''''''''''

            Dim dtHandoverItemDetailStatus As DataTable = MasterManager.GetMasterListActive("SYSHANDOVERITEMDETAILSTATUS", String.Empty).Tables(0)
            'Dim strItemProviderDescEN As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjHandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()


            For Each objHandoverItem As HandoverItem In lstHandoverItemDetail
                If Not objHandoverItem.Send_Email Then Continue For

                Dim strStatusEN As String = (From row In dtHandoverItemDetailStatus.AsEnumerable() Where row.Field(Of String)("Code") = objHandoverItem.ItemDetail_Status And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
                Dim strStatusOT As String = (From row In dtHandoverItemDetailStatus.AsEnumerable() Where row.Field(Of String)("Code") = objHandoverItem.ItemDetail_Status And row.Field(Of String)("Culture_Code") = GeneralManager.GetCultureCode Select row.Field(Of String)("Description")).SingleOrDefault()

                'If objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPendingCollection And
                '   objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusProcessing And
                '   objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPurchasing And
                '   objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPendingCancel And
                '   objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusCancel And
                '   objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPendingPRReview And
                '   objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPendingPRApproval Then
                '  blnFlag1 = True
                'End If

                If rObjHandoverItem.Status = GeneralManager.GetHandoverItemStatusActive Then
                    Select Case objHandoverItem.ItemDetail_Status
                        Case GeneralManager.GetHandoverItemDetailStatusDamaged, GeneralManager.GetHandoverItemDetailStatusLost
                            blnFlag3 = True
                        Case GeneralManager.GetHandoverItemDetailStatusPendingCollection
                            blnFlag2 = True
                        Case GeneralManager.GetHandoverItemDetailStatusCancel
                            blnFlag4 = True
                        Case GeneralManager.GetHandoverItemDetailStatusProcessing
                            blnFlag5 = True
                        Case GeneralManager.GetHandoverItemDetailStatusPurchasing
                            blnFlag6 = True
                        Case GeneralManager.GetHandoverItemDetailStatusPendingCancel
                            blnFlag7 = True
                        Case Else
                            blnFlag1 = True
                    End Select
                Else
                    Select Case objHandoverItem.ItemDetail_Status
                        Case GeneralManager.GetHandoverItemDetailStatusPendingPRReview
                            blnFlag8 = True
                        Case GeneralManager.GetHandoverItemDetailStatusPendingPRApproval
                            blnFlag9 = True
                        Case Else
                            blnFlag1 = True
                    End Select
                End If
            Next

            'retrieve Request pdf
            objApprovalForm = Nothing
            objApprovalForm = ApprovalManager.GetRequestForm(rObjHandoverItem.Request_SysNo, rObjMessage)

            strHandoverItemDetail = GetItemTable(lstHandoverItemDetail, GeneralManager.GetENLanguage)
            strHandoverItemDetailOT = GetItemTable(lstHandoverItemDetail, GeneralManager.GetUserCulture)
            '--------  
            If strEmailRecepient1 <> "" And blnFlag1 Then
                strEmailMessage1 = strEmailMessage1.Replace("<HandoverItem_Detail>", strHandoverItemDetail)
                strEmailMessage1 = strEmailMessage1.Replace("<HandoverItem_Detail2>", strHandoverItemDetailOT)

                If rObjHandoverItem.ItemProvider_Code = GeneralManager.GetItemProviderITCode Then
                    strEmailMessage1 = strEmailMessage1.Replace("<BR>Handover By", "<BR>*Handover By")
                    strEmailMessage1 = strEmailMessage1.Replace("<BR>Item Provider", "<BR>*Item Provider")
                    strEmailMessage1 = strEmailMessage1.Replace("<BR><BR>Best Regards", "<BR><BR>Please contact your respective *Handover Personnel or *Item Provider within 7 days if you have any concern on the item(s), else it is deemed item(s) is in order.<BR><BR>Best Regards")
                End If

                If objApprovalForm IsNot Nothing Then

                    rObjMessage = GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient1, "",
                                                           strEmailCC1, strEmailSubject1, strEmailMessage1,
                                                           objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                           GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo, rStrEmailPrefix)
                Else
                    rObjMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient1, "",
                                             strEmailCC1, strEmailSubject1, strEmailMessage1,
                                             GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo, rStrEmailPrefix)
                End If
            End If
            '--------
            If strEmailRecepient2 <> "" And blnFlag2 Then
                strEmailMessage2 = strEmailMessage2.Replace("<HandoverItem_Detail>", strHandoverItemDetail)
                strEmailMessage2 = strEmailMessage2.Replace("<HandoverItem_Detail2>", strHandoverItemDetailOT)
                If objApprovalForm IsNot Nothing Then
                    rObjMessage = GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient2, "",
                                                           strEmailCC2, strEmailSubject2, strEmailMessage2,
                                                           objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                           GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo, rStrEmailPrefix)
                Else
                    rObjMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient2, "",
                                             strEmailCC2, strEmailSubject2, strEmailMessage2,
                                             GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo, rStrEmailPrefix)
                End If
            End If

            '--------   
            If strEmailRecepient3 <> "" And blnFlag3 Then
                strEmailMessage3 = strEmailMessage3.Replace("<HandoverItem_Detail>", strHandoverItemDetail)
                strEmailMessage3 = strEmailMessage3.Replace("<HandoverItem_Detail2>", strHandoverItemDetailOT)
                rObjMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient3, "", strEmailCC3, strEmailSubject3, strEmailMessage3, GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo)
            End If
            '--------   
            If strEmailRecepient4 <> "" And blnFlag4 Then
                strEmailMessage4 = strEmailMessage4.Replace("<HandoverItem_Detail>", strHandoverItemDetail)
                strEmailMessage4 = strEmailMessage4.Replace("<HandoverItem_Detail2>", strHandoverItemDetailOT)
                If objApprovalForm IsNot Nothing Then
                    rObjMessage = GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient4, "",
                                                           strEmailCC4, strEmailSubject4, strEmailMessage4,
                                                           objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                           GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo, rStrEmailPrefix)
                Else
                    rObjMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient4, "",
                                             strEmailCC4, strEmailSubject4, strEmailMessage4,
                                             GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo, rStrEmailPrefix)
                End If
            End If
            '--------   
            If strEmailRecepient5 <> "" And blnFlag5 Then
                strEmailMessage5 = strEmailMessage5.Replace("<HandoverItem_Detail>", strHandoverItemDetail)
                strEmailMessage5 = strEmailMessage5.Replace("<HandoverItem_Detail2>", strHandoverItemDetailOT)
                If objApprovalForm IsNot Nothing Then
                    rObjMessage = GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient5, "",
                                                                         strEmailCC5, strEmailSubject5, strEmailMessage5,
                                                                         objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                                         GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo, rStrEmailPrefix)
                Else
                    rObjMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient5, "",
                                                           strEmailCC5, strEmailSubject5, strEmailMessage5,
                                                           GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo, rStrEmailPrefix)
                End If
            End If

            '--------   
            If strEmailRecepient6 <> "" And blnFlag6 Then
                strEmailMessage6 = strEmailMessage6.Replace("<HandoverItem_Detail>", strHandoverItemDetail)
                strEmailMessage6 = strEmailMessage6.Replace("<HandoverItem_Detail2>", strHandoverItemDetailOT)
                If objApprovalForm IsNot Nothing Then
                    rObjMessage = GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient6, "",
                                                                         strEmailCC6, strEmailSubject6, strEmailMessage6,
                                                                         objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                                         GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo, rStrEmailPrefix)
                Else
                    rObjMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient6, "",
                                                           strEmailCC6, strEmailSubject6, strEmailMessage6,
                                                           GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo, rStrEmailPrefix)
                End If
            End If
            '--------   
            If strEmailRecepient7 <> "" And blnFlag7 Then
                strEmailMessage7 = strEmailMessage7.Replace("<HandoverItem_Detail>", strHandoverItemDetail)
                strEmailMessage7 = strEmailMessage7.Replace("<HandoverItem_Detail2>", strHandoverItemDetailOT)
                rObjMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient7, "",
                                                         strEmailCC7, strEmailSubject7, strEmailMessage7,
                                                         GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo, rStrEmailPrefix)
            End If
            If blnFlag8 Then
                If lstITReviewerEmail.Count > 0 Then strEmailRecepient8 = String.Join(";", lstITReviewerEmail)
                strEmailMessage8 = strEmailMessage8.Replace("<Approver>", "IT Reviewer")
            ElseIf blnFlag9 Then
                Dim lstITHOD As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupITHOD, rObjMessage, "", GeneralManager.GetStatusActive)
                Dim lstITHODEmail As List(Of String) = (From obj In lstITHOD Select obj.Email).ToList()
                strEmailRecepient8 = String.Join(";", lstITHODEmail)
                strEmailMessage8 = strEmailMessage8.Replace("<Approver>", "IT HOD")
            End If
            If blnFlag8 Or blnFlag9 Then
                strEmailMessage8 = strEmailMessage8.Replace("<HandoverItem_Detail>", strHandoverItemDetail)
                strEmailMessage8 = strEmailMessage8.Replace("<HandoverItem_Detail2>", strHandoverItemDetailOT)
                rObjMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient8, "",
                              strEmailCC8, strEmailSubject8, strEmailMessage8,
                              GeneralManager.GetTransTypeHandover, rObjHandoverItem.Handover_RefNo, rStrEmailPrefix)

            End If
            '--------  
            Return rObjMessage

        Catch ex As Exception
            rObjMessage.MsgCode = "SendingEmail"
            rObjMessage.MsgType = "E"
            Return rObjMessage
            Throw
        End Try
    End Function

    Public Shared Function InsertUpdateHandoverItem(ByVal rObjHandoverItem As HandoverItem) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Handover insertion / updating.                          ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim lstRequestBankToken As List(Of RequestItem) = New List(Of RequestItem)
        Dim intPrint As Integer = 0

        Try

            objMessage = New MessageObject()
            rObjHandoverItem.Company_Code = GeneralManager.GetCurrentCompanyCode
            rObjHandoverItem.Created_By = GeneralManager.GetCurrentUserID
            rObjHandoverItem.LastUpdated_By = GeneralManager.GetCurrentUserID

            'Logic for only procurement item 
            For Each objDetail In rObjHandoverItem.HandoverItem_Detail
                If Not objDetail.Proc_RequiredApproval Then Continue For

                Select Case objDetail.ItemDetail_Status
                    Case GeneralManager.GetHandoverItemDetailStatusPurchasing
                        Dim blnNewPR As Boolean = True 'there is no PRNo for the first time
                        'new 
                        If Not String.IsNullOrEmpty(objDetail.Proc_PRNo) Then
                            Dim strProcessFlag As String = PRManager.GetPRProcessFlag(objDetail.Proc_PRNo, objMessage)
                            blnNewPR = {GeneralManager.GetDraftPRStatus, GeneralManager.GetCancelledProcessedPRStatus}.Contains(strProcessFlag)
                        End If
                        If blnNewPR Then
                            objDetail.Proc_NewPR = True
                        Else
                            objMessage = PRManager.UpdateRePurchasePR(objDetail.Proc_PRNo, objDetail.Proc_ItemID)
                        End If
                        objDetail.Proc_RequiredApproval = False

                    Case GeneralManager.GetHandoverItemDetailStatusPendingCancel, GeneralManager.GetHandoverItemDetailStatusCancel
                        If Not String.IsNullOrEmpty(objDetail.Proc_ItemID) And
                           Not String.IsNullOrEmpty(objDetail.Proc_PRNo) Then
                            If objDetail.Proc_ProcessFlag = GeneralManager.GetDraftPRStatus Then
                                objMessage = PRManager.CancelPR(objDetail.Proc_PRNo, objDetail.Proc_CancelReason)
                            Else
                                objMessage = PRManager.CancellationRequest(objDetail.Proc_PRNo, objDetail.Proc_CancelReason)
                            End If
                        End If
                        objDetail.Proc_RequiredApproval = False

                End Select
            Next
            'call only one time for new purchasing items
            If rObjHandoverItem.HandoverItem_Detail.Where(Function(k) k.Proc_NewPR = True).Any() Then
                PRManager.InsertNewPR(rObjHandoverItem, objMessage)
            End If

            If objMessage.MsgType <> "" Then Return objMessage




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

            If Not rObjHandoverItem.ContainsApprovalItem Then
                SendEmailInsertUpdateHandoverItem(rObjHandoverItem, objMessage)
            End If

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

    Public Shared Function UpdateHandoverEmailKey(ByVal rObjHandoverItem As HandoverItem) As MessageObject

        Dim objMessage As MessageObject = New MessageObject()

        Try

            HandoverItemDB.UpdateHandoverEmailKey(rObjHandoverItem, objMessage)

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

    Public Shared Function GetHandoverItemDetails(ByVal rStrHandoverSysNo As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject, ByVal rstrSort As String) As List(Of HandoverItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Handover Item Detail records                        ---
        '-----------------------------------------------------------------------------------------
        Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
        'Dim dtsDataSet As New DataSet

        Try

            rObjMessage = New MessageObject()

            lstHandoverItems = HandoverItemDB.GetHandoverItemDetails(GeneralManager.GetCurrentCompanyCode, rStrHandoverSysNo, rStrRequestSysNo, rObjMessage, rstrSort)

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

    Public Shared Function CheckRequestItemIsHandover(ByVal rStrRequestSysNo As String, ByVal rStrItemCode As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs delete Handover Item Detail records.                    ---
        '-----------------------------------------------------------------------------------------

        Try

            CheckRequestItemIsHandover = HandoverItemDB.CheckRequestItemIsHandover(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemCode, rObjMessage)

        Catch ex As SqlException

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

    Public Shared Function GetHandoverDetailsByRequestItem(ByVal rStrRequestSysNo As String, ByVal rStrItemCode As String, ByRef rObjMessage As MessageObject) As HandoverItem

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs get Handover Item record.                               ---
        '-----------------------------------------------------------------------------------------

        Dim objHandoverItem As HandoverItem = New HandoverItem()
        Try

            rObjMessage = New MessageObject()

            objHandoverItem = HandoverItemDB.GetHandoverDetailsByRequestItem(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemCode, rObjMessage)

            Return objHandoverItem

        Catch ex As SqlException
            Return objHandoverItem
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

    Public Shared Function GetHandoverItemDetailsByEmployeeID(ByVal rStrEmployeeID As String,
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
