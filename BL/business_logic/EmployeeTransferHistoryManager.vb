Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class EmployeeTransferHistoryManager

#Region "Constructors"

    Private Sub New()
    End Sub

#End Region

#Region "Public Methods"

    Public Shared Function GetEmployeeTransferHistoryObjectProperty() As Employee

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs configuration/setting of Employee property.               ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployee As Employee = New Employee()
        objEmployee.Section_ID = "EMPLOYEETRANSFERHISTORY"

        Return objEmployee

    End Function

    Public Shared Function GetEmployeeTransferHistoryPendingStatus(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As EmployeeTransferHistory

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Employee Transfer History record.                        ---
        '-----------------------------------------------------------------------------------------
        Dim objEmployeeTransferHistory As EmployeeTransferHistory = Nothing

        Try

            rObjMessage = New MessageObject()
            objEmployeeTransferHistory = GetEmployeeTransferHistoryPendingStatus(rStrCode, GeneralManager.GetConnectionString, rObjMessage)
            Return objEmployeeTransferHistory

        Catch ex As Exception
            Return objEmployeeTransferHistory
            Throw
        End Try
    End Function

    Public Shared Function GetEmployeeTransferHistoryPendingStatus(ByVal rStrCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As EmployeeTransferHistory

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Employee Transfer History record.                        ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployeeTransferHistory As EmployeeTransferHistory = Nothing

        Try

            rObjMessage = New MessageObject()
            objEmployeeTransferHistory = EmployeeTransferHistoryDB.GetEmployeeTransferHistoryPendingStatus(GeneralManager.GetCurrentCompanyCode, rStrCode, rStrConnString, rObjMessage)
            Return objEmployeeTransferHistory

        Catch ex As Exception
            Return objEmployeeTransferHistory
            Throw
        End Try

    End Function

    Public Shared Function ExecuteTransferDepartment(ByVal rIntDaysBefore As Integer, Optional ByVal rstrNow As String = "") As MessageObject

        '-------------------------------------------------------------------------------------------------------------------------
        '---  1. This section executes the transfer department scheduler where the commencement day is before rIntDaysBefore.  ---
        '-------------------------------------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim objEmployee As Employee = Nothing
        Dim objEmployeeTransferHistory As EmployeeTransferHistory = Nothing
        Dim objSystemAccess As SystemAccess = New SystemAccess()
        Dim objPendingSystemAccess As SystemAccess = New SystemAccess()

        Dim lstEmployeeTransferHistory As List(Of EmployeeTransferHistory) = Nothing

        Dim blnSuccess As Boolean = True
        Dim i, j, k, m As Integer
        Dim intUpdateFail As Integer = 0

        Dim strEffectiveDate As String
        Dim strEffectiveTime As String

        Dim objTelpExt As TelephoneNumber = New TelephoneNumber()

        Try

            objMessage = New MessageObject()

            '--- Getting the employee list who affected to transfer 
            lstEmployeeTransferHistory = EmployeeTransferHistoryDB.GetEmployeeTransferHistoryAll(GeneralManager.GetCurrentCompanyCode, rIntDaysBefore, objMessage, rstrNow)
            For i = 0 To lstEmployeeTransferHistory.Count - 1

                '--- Create the transfer history object
                objEmployeeTransferHistory = lstEmployeeTransferHistory(i)
                '--- Create the employee object
                objEmployee = EmployeeManager.GetEmployee(objEmployeeTransferHistory.Employee_ID, objMessage)

                '-- 1. Delete pending user request & approval if the system is not in default group
                Dim lstUserTemp As List(Of SystemAccess) = SystemAccessManager.GetSystemUsers("E", "", "", objEmployee.Employee_ID, "", "", GeneralManager.GetTemporaryTable, objMessage, "")
                For k = 0 To lstUserTemp.Count - 1
                    objPendingSystemAccess = lstUserTemp(k)


                    '--- 2.1 Delete any pending user request  
                    'strEffectiveDate = rstrNow
                    'strEffectiveTime = DateTime.Now.ToString(GeneralManager.GetTimeEntryFormatConfig)
                    'objMessage = SystemAccessManager.UpdateSystemAccess(objPendingSystemAccess, strEffectiveDate, strEffectiveTime)


                    '--- 2.2 Delete any approval request
                    objMessage = ApprovalManager.DeleteApproval(objPendingSystemAccess.System_Code, objEmployee.Employee_ID)
                    'objMessage = ApprovalManager.DeleteApproval(objPendingSystemAccess.System_Code, objPendingSystemAccess.User_ID_Value)
                    If (objMessage.MsgCode <> "") Then
                        SendSystemAccessFailEmail(objPendingSystemAccess, objEmployeeTransferHistory)
                    End If
                Next


                '--- 2. Deactivate all system access
                SystemAccessManager.DeactivateAccess(objEmployeeTransferHistory.Employee_ID, objMessage)

                '--- 3. Delete request item (status Review, Pending HOD, Pending top Mngt, Rejected) "
                Dim lstRequestItem As List(Of RequestItem) = RequestItemManager.GetRequestItems(objEmployee.Employee_ID, "", "", "", "", "", "", "", "", "", "", "", False, "", objMessage)
                Dim objRequestItem As RequestItem = Nothing
                For m = 0 To lstRequestItem.Count - 1
                    If lstRequestItem(m).Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview _
                          Or lstRequestItem(m).Request_Status = GeneralManager.GetRequestStatusNew _
                      Or lstRequestItem(m).Request_Status = GeneralManager.GetRequestStatusPendingHODApproval _
                      Or lstRequestItem(m).Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval _
                      Or lstRequestItem(m).Request_Status = GeneralManager.GetRequestStatusRejected Then
                        objRequestItem = New RequestItem
                        objRequestItem = RequestItemManager.GetRequestItem(lstRequestItem(m).Request_SysNo, objMessage)
                        objRequestItem.Request_Status = GeneralManager.GetRequestStatusCancelled

                        objMessage = RequestItemManager.UpdateRequestStatus(objRequestItem, True)
                        If (objMessage.MsgCode <> "") Then
                            SendItemRequestFailEmail(objRequestItem, objEmployeeTransferHistory)
                        End If
                        'objMessage = ApprovalManager.DeleteApprovalItems(lstRequestItem(m).Request_SysNo)
                    End If
                Next



                ''--- 4. Insert Requst Item to Revoke Businness App & Share folder
                'lstRequestItem = Nothing
                'lstRequestItem = RequestItemManager.GetRequestItemDetailsByItemForm(objEmployee.Employee_ID, GeneralManager.GetItemFormNonPhysical, objMessage, "")
                'Dim objRequesItem As RequestItem = New RequestItem()
                'Dim objRequesItemRemarks As RequestItem = New RequestItem()
                'Dim strRequestSysNo As String = ""
                'Dim lstHistory As List(Of RequestItem) = New List(Of RequestItem)
                'If lstRequestItem.Count > 0 Then
                '    objRequesItem.Action = "INSERT"
                '    objRequesItem.Company_Code = GeneralManager.GetCurrentCompanyCode
                '    objRequesItem.Request_By = objEmployee.ReportingTo_ID
                '    objRequesItem.Employee_ID = objEmployee.Employee_ID
                '    objRequesItem.Status = GeneralManager.GetStatusActive
                '    objRequesItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
                '    objRequesItem.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                '    objRequesItem.Created_By = GeneralManager.GetSystemDesc
                '    objRequesItem.LastUpdated_By = GeneralManager.GetSystemDesc
                '    objMessage = RequestItemManager.InsertUpdateRequestItem(objRequesItem)
                '    strRequestSysNo = objMessage.ReturnKey


                '    For Each objRequesItemDetail As RequestItem In lstRequestItem
                '        lstHistory = New List(Of RequestItem)
                '        lstHistory = RequestItemManager.GetRequestItemDetailHistorys(objRequesItem.Employee_ID, objRequesItemDetail.Item_Code, objMessage, "")

                '        If lstHistory.Count > 0 Then
                '            objRequesItemDetail.Action = "INSERT"
                '            objRequesItemDetail.Request_SysNo = strRequestSysNo
                '            objRequesItemDetail.RequestItemAction_Code = GeneralManager.GetRequestItemActionRevoke
                '            objRequesItemDetail.RequestItemDetail_Status = GeneralManager.GetRequestItemDetailStatusActive
                '            RequestItemManager.InsertUpdateRequestItemDetail(objRequesItemDetail)
                '        End If
                '    Next

                '    objRequesItemRemarks.Request_SysNo = strRequestSysNo
                '    objRequesItemRemarks.Action = "INSERT"
                '    objRequesItemRemarks.Provider_Code = GeneralManager.GetItemProviderITCode
                '    objRequesItemRemarks.Remark = "This item request is auto approved - Transfer of Department"
                '    objRequesItemRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                '    objRequesItemRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
                '    objRequesItemRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                '    RequestItemManager.InsertUpdateRequestItemRemark(objRequesItemRemarks)


                '    objRequesItemRemarks.Request_SysNo = strRequestSysNo
                '    objRequesItemRemarks.Action = "INSERT"
                '    objRequesItemRemarks.Provider_Code = GeneralManager.GetItemProviderHRCode
                '    objRequesItemRemarks.Remark = "This item request is auto approved - Transfer of Department"
                '    objRequesItemRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                '    objRequesItemRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
                '    objRequesItemRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                '    RequestItemManager.InsertUpdateRequestItemRemark(objRequesItemRemarks)


                '    objRequesItemRemarks.Request_SysNo = strRequestSysNo
                '    objRequesItemRemarks.Action = "INSERT"
                '    objRequesItemRemarks.Provider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode
                '    objRequesItemRemarks.Remark = "This item request is auto approved - Transfer of Department"
                '    objRequesItemRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                '    objRequesItemRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
                '    objRequesItemRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                '    RequestItemManager.InsertUpdateRequestItemRemark(objRequesItemRemarks)
                'End If



                ''--- 5. send email to Item Provider
                'Dim strEmailFrom As String = ""
                'Dim strEmailRecepient As String = ""
                'Dim strEmailSubject As String = ""
                'Dim strEmailMessage As String = ""
                'Dim objMaster As Master
                'Dim strSystemPath As String = ""
                'Dim objApprovalForm As Approval = New Approval

                'If strRequestSysNo <> "" Then

                '    objRequesItem = RequestItemManager.GetRequestItem(strRequestSysNo, objMessage)


                '    Dim objApprovalAction As Approval
                '    objApprovalAction = New Approval
                '    objApprovalAction.Request_ID = strRequestSysNo
                '    objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
                '    objApprovalAction.Action_Remarks = ""
                '    objApprovalAction.Action_By = GeneralManager.GetSystemDesc
                '    objApprovalAction.Action_Description = GeneralManager.GetSystemDesc
                '    objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusNew
                '    objApprovalAction.Next_Status = GeneralManager.GetRequestStatusPendingHandover
                '    objApprovalAction.Action_Description = GeneralManager.GetAutoCreated  'Resources.Caption.AutoCreatedRequest
                '    objMessage = ApprovalManager.InsertRequestAction(objApprovalAction)

                '    ReportManager.SaveItemApprovalForm(strRequestSysNo)

                '    'dont need to send for auto assign

                '    'strEmailFrom = GeneralManager.GetEmailAddress
                '    ''--- Get the recepient
                '    'strEmailRecepient = ""
                '    'strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage)



                '    ''--- Get the subject
                '    'strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderSubject")
                '    ''--- Get the content of the Email template.
                '    'strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemRequestItemProviderMessage")

                '    'objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderITCode, "SYSITEMPROVIDER", objMessage)
                '    ''Replace the following with actual values

                '    'strSystemPath = GeneralManager.GetAbsoluteUrl("~/RequestItemEntry.aspx") & "?id=" & objRequesItem.Request_SysNo & "&eid=" & objEmployee.Employee_ID

                '    'strEmailSubject = strEmailSubject.Replace("<UserID>", objEmployee.Employee_ID)
                '    'strEmailSubject = strEmailSubject.Replace("<UserName>", objEmployee.Employee_Name)
                '    'strEmailMessage = strEmailMessage.Replace("<Requester>", GeneralManager.GetSystemDesc)
                '    'strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", objMaster.Description)
                '    'strEmailMessage = strEmailMessage.Replace("<UserID>", objEmployee.Employee_ID)
                '    'strEmailMessage = strEmailMessage.Replace("<UserName>", objEmployee.Employee_Name)
                '    'strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", objRequesItem.Request_RefNo)
                '    'strEmailMessage = strEmailMessage.Replace("<domain>", strSystemPath)
                '    'strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "ItemRequestAutoApproved", GeneralManager.GetENLanguage))
                '    'strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "ItemRequestAutoApproved", GeneralManager.GetCultureCode))

                '    'objApprovalForm = Nothing
                '    'objApprovalForm = ApprovalManager.GetRequestForm(objRequesItem.Request_SysNo, objMessage)
                '    'If objApprovalForm IsNot Nothing Then
                '    '    GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeEmployee, objEmployee.Employee_ID)
                '    'Else
                '    '    GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, objEmployee.Employee_ID)
                '    'End If



                'End If

                '--- 6. Update employee with new department info
                'If (intUpdateFail = 0) Then

                If objEmployee.Ext_Number <> objEmployeeTransferHistory.Ext_Number Then
                    If objEmployee.Ext_Number IsNot Nothing And objEmployee.Ext_Number <> "" Then
                        objTelpExt.Ext_No = objEmployee.Ext_Number
                        objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusAvailable
                        TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
                    End If
                    If objEmployeeTransferHistory.Ext_Number IsNot Nothing And objEmployeeTransferHistory.Ext_Number <> "" Then
                        objTelpExt.Ext_No = objEmployeeTransferHistory.Ext_Number
                        objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusIssued
                        TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
                    End If
                End If


                objEmployee.Action = "UPDATE"
                objEmployee.Department_Code = objEmployeeTransferHistory.Department_Code
                objEmployee.ReportingTo_ID = objEmployeeTransferHistory.ReportingTo_ID

                If Not (String.IsNullOrEmpty(objEmployee.ReportingToSec_ID)) Then
                    objEmployee.ReportingToSec_ID = objEmployeeTransferHistory.ReportingTo_ID
                End If

                objEmployee.HOD_ID = objEmployeeTransferHistory.HOD_ID
                objEmployee.Designation = objEmployeeTransferHistory.Designation
                objEmployee.PositionType_Code = objEmployeeTransferHistory.PositionType_Code
                objEmployee.Ext_Number = objEmployeeTransferHistory.Ext_Number
                objEmployee.DID_Number = objEmployeeTransferHistory.DID_Number

                If GeneralManager.GetEmployeeLocationMaster Then
                    objEmployee.Location_Code = objEmployeeTransferHistory.Location
                    Dim loc = EmployeeLocationManager.GetEmployeeLocation(objEmployeeTransferHistory.Location, Nothing)
                    If (loc IsNot Nothing) Then
                        objEmployee.Location = loc.Description
                    End If

                Else
                    objEmployee.Location = objEmployeeTransferHistory.Location
                End If


                objEmployee.Status = GeneralManager.GetStatusActive
                objMessage = EmployeeManager.InsertUpdateEmployee(objEmployee, "Transfer Department")

                '--- 7. RegrantDefaultSys
                SystemAccessManager.grantDefaultSys(False, objEmployee)

                '--- 8. Update the status in TransferHistory
                If (objMessage.MsgCode = "") Then
                    objEmployeeTransferHistory.Status = GeneralManager.GetStatusActive
                    objEmployeeTransferHistory.Action = "UPDATE"
                    objMessage = EmployeeTransferHistoryManager.InsertUpdateEmployeeTransferHistory(objEmployeeTransferHistory)
                End If
                'Else
                'Console.WriteLine("Error in updating Employee Transfer Hisotry for " + objEmployee.Employee_Name)
                'End If
            Next
        Catch ex As Exception
            Throw
        End Try

        Return objMessage
    End Function

    Public Shared Function InsertUpdateEmployeeTransferHistory(ByVal rObjEmployeeTransferHistory As EmployeeTransferHistory) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs insert/update employee transfer history.                                          ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim objTelpExt As TelephoneNumber = New TelephoneNumber()
        Dim objExisting As EmployeeTransferHistory = New EmployeeTransferHistory()
        Try
            rObjEmployeeTransferHistory.Created_By = GeneralManager.GetCurrentUserID
            rObjEmployeeTransferHistory.LastUpdated_By = GeneralManager.GetCurrentUserID
            objMessage = New MessageObject()

            objExisting = GetEmployeeTransferHistoryPendingStatus(rObjEmployeeTransferHistory.Employee_ID, objMessage)

            Call EmployeeTransferHistoryDB.InsertUpdateEmployeeTransferHistory(rObjEmployeeTransferHistory, GeneralManager.GetConnectionString, objMessage)

            If objExisting Is Nothing Then
                objTelpExt.Ext_No = rObjEmployeeTransferHistory.Ext_Number
                objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusIssued
                TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
            ElseIf objExisting.Ext_Number = "" Then
                objTelpExt.Ext_No = rObjEmployeeTransferHistory.Ext_Number
                objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusIssued
                TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
            ElseIf objExisting.Ext_Number <> rObjEmployeeTransferHistory.Ext_Number Then
                objTelpExt.Ext_No = rObjEmployeeTransferHistory.Ext_Number
                objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusIssued
                TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)

                objTelpExt.Ext_No = objExisting.Ext_Number
                objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusAvailable
                TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt)
            End If


            '--- release lock
            Dim objLocking As Locking = Nothing
            If (rObjEmployeeTransferHistory.Action = "UPDATE") Then
                objLocking = New Locking()
                objLocking.Company_Code = rObjEmployeeTransferHistory.Company_Code
                objLocking.Section_ID = rObjEmployeeTransferHistory.Section_ID
                objLocking.Record_ID = rObjEmployeeTransferHistory.Employee_ID
                Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
            End If
            '--- end of releasing lock
            objMessage.ReturnKey = rObjEmployeeTransferHistory.Employee_ID
            Return objMessage
        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteEmployeeTransferHistory(ByVal rObjEmployeeTransferHistory As EmployeeTransferHistory, ByVal rStrConnString As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs delete employee transfer history.                       ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim objTelpExt As TelephoneNumber = New TelephoneNumber()
        Try
            objMessage = New MessageObject()
            Call EmployeeTransferHistoryDB.DeleteEmployeeTransferHistory(rObjEmployeeTransferHistory, rStrConnString, objMessage)

            objTelpExt.Ext_No = rObjEmployeeTransferHistory.Ext_Number
            objTelpExt.Status = GeneralManager.GetTelephoneExtensionStatusAvailable
            TelephoneNumberManager.UpdateTelephoneNumberStatus(objTelpExt, rStrConnString)

            '--- release lock
            Dim objLocking As Locking = Nothing
            objLocking = New Locking()
            objLocking.Company_Code = rObjEmployeeTransferHistory.Company_Code
            objLocking.Section_ID = rObjEmployeeTransferHistory.Section_ID
            objLocking.Record_ID = rObjEmployeeTransferHistory.Employee_ID
            Call LockingManager.DeleteLockingRegardlessUser(objLocking, rStrConnString, objMessage)

            '--- end of releasing lock
            objMessage.ReturnKey = rObjEmployeeTransferHistory.Employee_ID
            Return objMessage
        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteEmployeeTransferHistory(ByVal rObjEmployeeTransferHistory As EmployeeTransferHistory) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs delete employee transfer history.                                          ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim objTelpExt As TelephoneNumber = New TelephoneNumber()
        Try
            objMessage = New MessageObject()
            objMessage = DeleteEmployeeTransferHistory(rObjEmployeeTransferHistory, GeneralManager.GetConnectionString)

            Return objMessage
        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function CompareTransferEmployee(ByVal rObjEmployee As Employee, ByVal rObjEmployee2 As Employee) As List(Of String)
        Return GeneralManager.CompareObject(rObjEmployee, rObjEmployee2,
              "Department_Desc", "PositionType_Desc",
               "Designation", "Ext_Number", "DID_Number", "ReportingTo_Name", "HOD_Name", "Location")
    End Function

    Public Shared Function GetRowColor(ByVal rLstFields As List(Of String), ByVal rStrField As String, ByVal rStrBackColor As String, ByVal rStrBackColor2 As String) As String
        Return IIf(rLstFields.Contains(rStrField), rStrBackColor, rStrBackColor2)
    End Function

    Public Shared Function GetHTMLTransferEmployeeRow(ByVal rStrLabel As String, ByVal rStrOldValue As String, ByVal rStrNewValue As String, ByVal rStrBackColor As String, Optional ByVal blnShowPrev As Boolean = True) As String
        If blnShowPrev Then Return "<tr valign=top style ='background-color: " & rStrBackColor & ";'><td width=150>" & rStrLabel & "</td><td width=250>" & rStrOldValue & "</td><td width=250>" & rStrNewValue & "</td></tr>"
        Return "<tr valign=top style ='background-color: " & rStrBackColor & ";'><td width=150>" & rStrLabel & "</td><td width=250>" & rStrNewValue & "</td></tr>"
    End Function

    Public Shared Function GetHTMLTransferEmployeeDetail(ByVal rObjEmployeeTransfer As Employee, ByVal rObjEmployeeOld As Employee, ByVal rStrCultureCode As String, Optional ByVal blnShowPrev As Boolean = True) As String
        Dim strHtml As String = ""
        Dim strBackColor1 As String = "#fde783"
        Dim strBackColor2 As String = "white"
        Dim lstChanges As List(Of String) = Nothing

        If rObjEmployeeTransfer Is Nothing Then Return strHtml.ToString()

        lstChanges = CompareTransferEmployee(rObjEmployeeTransfer, rObjEmployeeOld)

        strHtml = strHtml & "<table border='1' bordercolor='BLACK' cellpadding='4' cellspacing='0'>"
        If blnShowPrev Then
            strHtml = strHtml & "<tr style ='background-color:#f4d028;' ><th width=150 ></th> <th width=250>" & GeneralManager.GetGlobalResourceObject("Caption", "CurrentDepartment", rStrCultureCode) & "</th> <th width=250>" & GeneralManager.GetGlobalResourceObject("Caption", "NewDepartment", rStrCultureCode) & "</th></tr>"
        Else
            'strHtml = strHtml & "<tr style ='background-color:#f4d028;' ><th width=150 >Field</th> <th width=250>After</th></tr>"
        End If

        strHtml = strHtml & GetHTMLTransferEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Department", rStrCultureCode), rObjEmployeeOld.Department_Desc, rObjEmployeeTransfer.Department_Desc, GetRowColor(lstChanges, "Department_Desc", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLTransferEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "PositionType", rStrCultureCode), rObjEmployeeOld.PositionType_Desc, rObjEmployeeTransfer.PositionType_Desc, GetRowColor(lstChanges, "PositionType_Desc", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLTransferEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Position", rStrCultureCode), rObjEmployeeOld.Designation, rObjEmployeeTransfer.Designation, GetRowColor(lstChanges, "Designation", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLTransferEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Ext", rStrCultureCode), rObjEmployeeOld.Ext_Number, rObjEmployeeTransfer.Ext_Number, GetRowColor(lstChanges, "Ext_Number", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLTransferEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "DID", rStrCultureCode), rObjEmployeeOld.DID_Number, rObjEmployeeTransfer.DID_Number, GetRowColor(lstChanges, "DID_Number", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLTransferEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "ReportingTo", rStrCultureCode), rObjEmployeeOld.ReportingTo_Name, rObjEmployeeTransfer.ReportingTo_Name, GetRowColor(lstChanges, "ReportingTo_Name", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLTransferEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "HOD", rStrCultureCode), rObjEmployeeOld.HOD_Name, rObjEmployeeTransfer.HOD_Name, GetRowColor(lstChanges, "HOD_Name", strBackColor1, strBackColor2), blnShowPrev)
        strHtml = strHtml & GetHTMLTransferEmployeeRow(GeneralManager.GetGlobalResourceObject("Caption", "Location", rStrCultureCode), rObjEmployeeOld.Location, rObjEmployeeTransfer.Location, GetRowColor(lstChanges, "Location", strBackColor1, strBackColor2), blnShowPrev)

        strHtml = strHtml & "</table>"
        Return strHtml
    End Function


    Public Shared Function SendEmailTransferDepartmentNotification(ByVal rObjEmployeeTransfer As EmployeeTransferHistory, ByVal rObjEmployee As Employee) As MessageObject
        Dim strEmailFrom As String = ""
        Dim strEmailRecipient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Dim strDomainURL As String = ""
        Dim strEmailCC As String = ""
        Dim strEmailItemProvider As String = ""
        Dim i As Integer

        Dim objCurrentUser As User = Nothing
        Dim objMessage As MessageObject = New MessageObject
        Dim strEmailNotification As String = GeneralManager.GetYesCode
        Dim objOrgStruct As OrgStruct = OrgStructManager.GetOrgStruct(rObjEmployee.OrgStruct_Code, objMessage)
        If objOrgStruct IsNot Nothing Then
            strEmailNotification = objOrgStruct.Email_Notification
        End If

        Dim objEmployeeTransfer As Employee = New Employee(rObjEmployeeTransfer)

        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress

        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeTransferDeptSubject")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeTransferDeptMessage")

        strEmailCC = EmployeeManager.getExitClearanceReceipientList(strEmailCC, rObjEmployee, objMessage)


        '-- Recepient New Supervisor and HOD 
        If rObjEmployeeTransfer.ReportingTo_ID <> "" Then
            Dim objUserEmail As User
            Dim lstEmail As List(Of Employee)
            '--- Get recipient from User_Head
            objUserEmail = UserManager.GetUser(rObjEmployeeTransfer.ReportingTo_ID, objMessage)
            If objUserEmail Is Nothing Then
                '--- if not exists, get it from Employee_Head
                lstEmail = EmployeeManager.GetEmployeeEmails(rObjEmployeeTransfer.ReportingTo_ID, objMessage, "")
                If lstEmail.Count > 0 Then
                    If strEmailRecipient = "" Then
                        strEmailRecipient = lstEmail.Item(0).Email.Trim
                    Else
                        strEmailRecipient = strEmailRecipient & ";" & lstEmail.Item(0).Email.Trim
                    End If
                End If
                '2017.11.07 Fix send employee email only to primary email
                'For i = 0 To lstEmail.Count - 1
                '  If lstEmail(i).Email.Trim <> "" Then
                '    If strEmailRecipient = "" Then
                '      strEmailRecipient = lstEmail(i).Email.Trim
                '    Else
                '      strEmailRecipient = strEmailRecipient & ";" & lstEmail(i).Email.Trim
                '    End If
                '  End If
                'Next
            Else
                If strEmailRecipient = "" Then
                    strEmailRecipient = objUserEmail.Email.Trim
                Else
                    strEmailRecipient = strEmailRecipient & ";" & objUserEmail.Email.Trim
                End If
            End If
            '--- CC New HOD
            If rObjEmployeeTransfer.ReportingTo_ID <> rObjEmployeeTransfer.HOD_ID Then
                '--- Get recipient from User_Head
                objUserEmail = UserManager.GetUser(rObjEmployeeTransfer.HOD_ID, objMessage)
                If objUserEmail Is Nothing Then
                    '--- if not exists, get it from Employee_Head
                    lstEmail = EmployeeManager.GetEmployeeEmails(rObjEmployeeTransfer.HOD_ID, objMessage, "")
                    If lstEmail.Count > 0 Then
                        If strEmailCC = "" Then
                            strEmailCC = lstEmail.Item(0).Email.Trim
                        Else
                            strEmailCC = strEmailCC & ";" & lstEmail.Item(0).Email.Trim
                        End If
                    End If
                    '2017.11.07 Fix send employee email only to primary email
                    'For i = 0 To lstEmail.Count - 1
                    '  If lstEmail(i).Email.Trim <> "" Then
                    '    If strEmailCC = "" Then
                    '      strEmailCC = lstEmail(i).Email.Trim
                    '    Else
                    '      strEmailCC = strEmailCC & ";" & lstEmail(i).Email.Trim
                    '    End If
                    '  End If
                    'Next
                Else
                    If strEmailCC = "" Then
                        strEmailCC = objUserEmail.Email.Trim
                    Else
                        strEmailCC = strEmailCC & ";" & objUserEmail.Email.Trim
                    End If
                End If
            End If

            Dim lstDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(rObjEmployeeTransfer.ReportingTo_ID, objMessage)
            For i = 0 To lstDelegatee.Count - 1
                objUserEmail = UserManager.GetUser(lstDelegatee(i).Delegatee_ID, objMessage)
                If objUserEmail.Email.Trim <> "" Then
                    If strEmailCC = "" Then
                        strEmailCC = objUserEmail.Email.Trim
                    Else
                        strEmailCC = strEmailCC & ";" & objUserEmail.Email.Trim
                    End If
                End If
            Next
        End If

        'cc to user
        objCurrentUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
        If objCurrentUser.Email.Trim <> "" Then
            If strEmailCC = "" Then
                strEmailCC = objCurrentUser.Email.Trim
            Else
                strEmailCC = strEmailCC & ";" & objCurrentUser.Email.Trim
            End If
        End If

        'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("EmployeeEntry.aspx", "login.aspx")
        strDomainURL = GeneralManager.GetAbsoluteUrl("~/EmployeeEntry.aspx") & "?id=" & rObjEmployee.Employee_ID

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
        strEmailSubject = strEmailSubject.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
        If rObjEmployeeTransfer.Action = "INSERT" Then
            strEmailMessage = strEmailMessage.Replace("<TransactionType>", GeneralManager.GetGlobalResourceObject("Message", "NewTransferDept", GeneralManager.GetENLanguage))
            strEmailMessage = strEmailMessage.Replace("<TransactionType2>", GeneralManager.GetGlobalResourceObject("Message", "NewTransferDept", GeneralManager.GetCultureCode))
        ElseIf rObjEmployeeTransfer.Action = "UPDATE" Then
            strEmailMessage = strEmailMessage.Replace("<TransactionType>", GeneralManager.GetGlobalResourceObject("Message", "UpdateTransferDept", GeneralManager.GetENLanguage))
            strEmailMessage = strEmailMessage.Replace("<TransactionType2>", GeneralManager.GetGlobalResourceObject("Message", "UpdateTransferDept", GeneralManager.GetCultureCode))
        Else
            strEmailMessage = strEmailMessage.Replace("<TransactionType>", GeneralManager.GetGlobalResourceObject("Message", "DeleteTransferDept", GeneralManager.GetENLanguage))
            strEmailMessage = strEmailMessage.Replace("<TransactionType2>", GeneralManager.GetGlobalResourceObject("Message", "DeleteTransferDept", GeneralManager.GetCultureCode))
        End If

        strEmailMessage = strEmailMessage.Replace("<EmployeeID>", rObjEmployee.Employee_ID)
        strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<EmployeeCommencementDate>", rObjEmployeeTransfer.Commencement_Date)
        strEmailMessage = strEmailMessage.Replace("<EmployeeTransferDetail>", GetHTMLTransferEmployeeDetail(objEmployeeTransfer, rObjEmployee, GeneralManager.GetENLanguage, True))
        strEmailMessage = strEmailMessage.Replace("<EmployeeTransferDetail2>", GetHTMLTransferEmployeeDetail(objEmployeeTransfer, rObjEmployee, GeneralManager.GetCultureCode, True))
        strEmailMessage = strEmailMessage.Replace("<EmployeeOldDepartment>", rObjEmployee.Department_Desc)
        strEmailMessage = strEmailMessage.Replace("<EmployeeNewDepartment>", rObjEmployeeTransfer.Department_Desc)
        strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)

        Dim lstEmployeeEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(rObjEmployee.Employee_ID, objMessage, "")
        Dim strEmployeeEmail As String = String.Empty
        For i = 0 To lstEmployeeEmail.Count - 1
            If strEmployeeEmail = "" Then
                strEmployeeEmail = lstEmployeeEmail(i).Email
            Else
                strEmployeeEmail = strEmployeeEmail & "; " & lstEmployeeEmail(i).Email
            End If
        Next

        If strEmployeeEmail <> "" Then
            If strEmailCC = "" Then
                strEmailCC = strEmployeeEmail
            Else
                strEmailCC = strEmailCC & ";" & strEmployeeEmail.Trim
            End If
        End If
        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

        If strEmailRecipient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)
        'If strEmailItemProvider <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailItemProvider, "", "", strEmailSubject, strEmailMessage)

        'Notify the staff
        If rObjEmployeeTransfer.Action <> "DELETE" Then
            strEmailRecipient = ""
            strEmailCC = ""
            If strEmployeeEmail <> "" Then
                If strEmailRecipient = "" Then
                    strEmailRecipient = strEmployeeEmail
                Else
                    strEmailRecipient = strEmailRecipient & ";" & strEmployeeEmail.Trim
                End If
            End If

            '--- Get the content of the Email template.
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEmployeeTransferonStaffReminder")
            strEmailMessage = strEmailMessage.Replace("<EmployeeName>", rObjEmployee.Employee_Name)
            strEmailMessage = strEmailMessage.Replace("<EmployeeCommencementDate>", rObjEmployeeTransfer.Commencement_Date)
            strEmailMessage = strEmailMessage.Replace("<CurrentUserID>", objCurrentUser.User_Name)

            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

            If strEmailRecipient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, rObjEmployee.Employee_ID)
        End If
        '--- end of Email 

        Return objMessage
    End Function

    Public Shared Function SendSystemAccessFailEmail(ByVal rObjSystemAccess As SystemAccess, ByVal rObjTransferHistory As EmployeeTransferHistory) As MessageObject

        '----(ei ei)
        Dim strEmailFrom As String = ""
        Dim strEmailRecepient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Dim strDomainURL As String = ""
        Dim strEmailCC As String = ""
        'Dim i As Integer

        Dim objMessage As MessageObject = New MessageObject
        strEmailFrom = GeneralManager.GetEmailAddress

        '--- Prepare recepient list of LimitedAdmin  
        If strEmailRecepient = "" Then
            strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
        Else
            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
        End If

        '--- Get the subject
        strEmailSubject = Resources.Message.EmailSystemRequestUpdateFailSubject
        strEmailSubject = strEmailSubject.Replace("<system_description>", rObjSystemAccess.System_Description)

        '--- Get the content      
        Dim objEmployee As Employee = EmployeeManager.GetEmployee(IIf(String.IsNullOrEmpty(rObjSystemAccess.Employee_ID), rObjTransferHistory.Employee_ID, rObjSystemAccess.Employee_ID), objMessage)
        strEmailMessage = Resources.Message.EmailSystemRequestUpdateFailMessage
        strEmailMessage = strEmailMessage.Replace("<system_code>", rObjSystemAccess.System_Code)
        strEmailMessage = strEmailMessage.Replace("<system_description>", rObjSystemAccess.System_Description)
        strEmailMessage = strEmailMessage.Replace("<orgstruct_desc>", rObjSystemAccess.OrgStruct_Desc)
        strEmailMessage = strEmailMessage.Replace("<company_name>", rObjSystemAccess.System_CompanyName)
        strEmailMessage = strEmailMessage.Replace("<emp_id>", objEmployee.Employee_ID)
        strEmailMessage = strEmailMessage.Replace("<emp_name>", objEmployee.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<emp_dept_desc>", objEmployee.Department_Desc)
        strEmailMessage = strEmailMessage.Replace("<emp_designation>", objEmployee.Designation)
        strEmailMessage = strEmailMessage.Replace("<transfer_dept>", rObjTransferHistory.Department_Desc)
        strEmailMessage = strEmailMessage.Replace("<transfer_designation>", rObjTransferHistory.Designation)

        If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, objEmployee.Employee_ID)

        Return objMessage
    End Function

    Public Shared Function SendItemRequestFailEmail(ByVal rObjRequestItem As RequestItem, ByVal rObjTransferHistory As EmployeeTransferHistory) As MessageObject

        '----(ei ei)
        Dim strEmailFrom As String = ""
        Dim strEmailRecepient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Dim strDomainURL As String = ""
        Dim strEmailCC As String = ""
        'Dim i As Integer

        Dim objMessage As MessageObject = New MessageObject
        strEmailFrom = GeneralManager.GetEmailAddress

        '--- Prepare recepient list of LimitedAdmin  
        If strEmailRecepient = "" Then
            strEmailRecepient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
        Else
            strEmailRecepient = strEmailRecepient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage)
        End If


        '--- Get the subject
        strEmailSubject = Resources.Message.EmailItemRequestDeleteFailSubject
        strEmailSubject = strEmailSubject.Replace("<ref_no>", rObjRequestItem.Request_RefNo)

        '--- Get the content      
        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjTransferHistory.Employee_ID, objMessage)
        strEmailMessage = Resources.Message.EmailItemRequestDeleteFailMessage
        strEmailMessage = strEmailMessage.Replace("<ref_no>", rObjRequestItem.Request_RefNo)
        strEmailMessage = strEmailMessage.Replace("<it_status>", rObjRequestItem.IT_Status_Desc)
        strEmailMessage = strEmailMessage.Replace("<admin_status>", rObjRequestItem.Admin_Status_Desc)
        strEmailMessage = strEmailMessage.Replace("<corpsec_status>", rObjRequestItem.CorpSec_Status_Desc)
        strEmailMessage = strEmailMessage.Replace("<emp_id>", objEmployee.Employee_ID)
        strEmailMessage = strEmailMessage.Replace("<emp_name>", objEmployee.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<emp_dept_desc>", objEmployee.Department_Desc)
        strEmailMessage = strEmailMessage.Replace("<emp_designation>", objEmployee.Designation)
        strEmailMessage = strEmailMessage.Replace("<transfer_dept>", rObjTransferHistory.Department_Desc)
        strEmailMessage = strEmailMessage.Replace("<transfer_designation>", rObjTransferHistory.Designation)

        If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeEmployee, objEmployee.Employee_ID)

        Return objMessage
    End Function

#End Region

End Class
