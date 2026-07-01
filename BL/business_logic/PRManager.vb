Imports ProcurementLocalITService.LPSWebService

Public Class PRManager

#Region "Public Methods (Procurement Web Services)"
    Public Shared Function GetGroupList(ByRef rObjMessage As MessageObject) As DataTable

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds group list.                                                ---
        '-----------------------------------------------------------------------------------------
        Dim dt As New DataTable
        Try

            rObjMessage = New MessageObject()

            Dim client As New ProcurementLocalITService.LPSWebService
            dt = client.GetGroupList()

            Return dt

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingProcGroupList"
            rObjMessage.MsgType = "E"
            Return dt
        End Try

    End Function
    Public Shared Function GetCategoryList(ByRef rObjMessage As MessageObject) As DataTable

        '----------------------------------------------------------------------------------------
        '---  1. This section binds category list.                                            ---
        '----------------------------------------------------------------------------------------
        Dim dt As New DataTable

        Try

            rObjMessage = New MessageObject()

            Dim client As New ProcurementLocalITService.LPSWebService
            dt = client.GetCategoryList()

            Return dt

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingProcCategoryList"
            rObjMessage.MsgType = "E"
            Return dt
        End Try

    End Function
    'Public Shared Function GetSubCategoryList(ByVal rStrCategoryID As String, ByRef rObjMessage As MessageObject) As DataTable

    '  '-----------------------------------------------------------------------------------------
    '  '---  1. This section binds sub category list.                                         ---
    '  '-----------------------------------------------------------------------------------------
    '  Dim dt As New DataTable

    '  Try

    '    rObjMessage = New MessageObject()

    '    Dim client As New ProcurementLocalITService.LPSWebService
    '    dt = client.GetSubCategoryList(rStrCategoryID)

    '    Return dt

    '  Catch ex As Exception
    '    rObjMessage.MsgCode = "GettingProcSubCategoryList"
    '    rObjMessage.MsgType = "E"
    '    Return dt
    '  End Try

    'End Function
    Public Shared Function GetItems(ByVal rStrItemCode As String, ByVal rStrItemName As String,
                                    ByVal rStrGroupName As String, ByVal rStrCategoryID As String,
                                    ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ProcurementItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds procurement item list.                                     ---
        '-----------------------------------------------------------------------------------------
        Dim lst As List(Of ProcurementItem) = New List(Of ProcurementItem)
        Try

            rObjMessage = New MessageObject()

            Dim client As New ProcurementLocalITService.LPSWebService

            Dim dtItem As DataTable = client.GetItemData(rStrItemCode, rStrItemName, rStrGroupName, rStrCategoryID)

            For Each r As DataRow In dtItem.Rows
                Dim obj As New ProcurementItem
                obj.Item_ID = r("Item_ID")
                obj.Item_Code = r("Item_Code")
                obj.Item_Name = r("Item_Name")
                obj.UOM_Code = r("UOM_Code")
                lst.Add(obj)
            Next

            Return lst

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingProcItems"
            rObjMessage.MsgType = "E"
            Return lst
        End Try

    End Function
    Public Shared Function GetStatusTrackList(ByVal rStrPRNo As String, ByRef rObjMessage As MessageObject) As DataTable

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds status track list of PR.                                   ---
        '-----------------------------------------------------------------------------------------
        Dim dt As New DataTable
        Try

            rObjMessage = New MessageObject()

            Dim client As New ProcurementLocalITService.LPSWebService
            dt = client.GetStatusTrackList(rStrPRNo)

            Return dt

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingProcStatusTrackList"
            rObjMessage.MsgType = "E"
            Return dt
        End Try

    End Function
    Public Shared Function GetPRProcessFlag(ByVal rStrPRNo As String, ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section check whether PR status.                                         ---
        '---  D is draft                                                                       ---
        '---  DC is cancelled non-processed PR                                                 ---
        '---  C is cancelled processed PR                                                      ---
        '-----------------------------------------------------------------------------------------
        Dim strValue As String = ""
        Try

            rObjMessage = New MessageObject()

            Dim client As New ProcurementLocalITService.LPSWebService
            strValue = client.CheckPRProcessFlag(rStrPRNo)

        Catch ex As Exception
            rObjMessage.MsgCode = "CheckPRProcessFlag"
            rObjMessage.MsgType = "E"
        End Try

        Return UCase(strValue)

    End Function
    Public Shared Function CancelPR(ByVal rStrPRNo As String, ByVal rStrReason As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section cancel PR if the PR status is still Draft.                       ---
        '-----------------------------------------------------------------------------------------
        Dim objMessage As New MessageObject
        Try

            Dim client As New ProcurementLocalITService.LPSWebService
            Dim ds As DataSet = client.CancelPR(rStrPRNo, rStrReason)

            If ds.Tables.Contains("Result") Then
                If ds.Tables(0).Rows.Count > 0 Then
                    If ds.Tables(0).Rows(0)("Error_Code") IsNot DBNull.Value Then objMessage.MsgCode = ds.Tables(0).Rows(0)("Error_Code")
                    If ds.Tables(0).Rows(0)("Error_Message") IsNot DBNull.Value Then objMessage.MsgType = ds.Tables(0).Rows(0)("Error_Message")
                End If
            End If

            Return objMessage

        Catch ex As Exception
            objMessage.MsgCode = "CancelPR"
            objMessage.MsgType = "E"
            Return objMessage
        End Try

    End Function
    Public Shared Function CancellationRequest(ByVal rStrPRNo As String, ByVal rStrReason As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section send the request if the PR status is processed.                  ---
        '-----------------------------------------------------------------------------------------
        Dim objMessage As New MessageObject
        Try

            Dim client As New ProcurementLocalITService.LPSWebService
            Dim ds As DataSet = client.CancellationRequest(rStrPRNo, rStrReason)

            If ds.Tables.Contains("Result") Then
                If ds.Tables(0).Rows.Count > 0 Then
                    If ds.Tables(0).Rows(0)("Error_Code") IsNot DBNull.Value Then objMessage.MsgCode = ds.Tables(0).Rows(0)("Error_Code")
                    If ds.Tables(0).Rows(0)("Error_Message") IsNot DBNull.Value Then objMessage.MsgType = ds.Tables(0).Rows(0)("Error_Message")
                End If
            End If

            Return objMessage

        Catch ex As Exception
            objMessage.MsgCode = "CancellationRequest"
            objMessage.MsgType = "E"
            Return objMessage
        End Try

    End Function
    Public Shared Function InsertNewPR(ByRef rObjHandoverItem As HandoverItem, ByRef rObjMessage As MessageObject) As Boolean
        '-------------------------------------------------------------------------------------
        '---  1. This section calls InsertNewPR() webservice.                              ---
        '-------------------------------------------------------------------------------------
        Dim blnInsertOk As Boolean = True
        Dim intInsertCount As Integer = 0

        Dim dt As New DataTable
        dt.Columns.Add(New DataColumn("Sequence"))
        dt.Columns.Add(New DataColumn("Item_ID"))
        dt.Columns.Add(New DataColumn("Item_PRNo"))

        Dim ds As New DataSet
        For Each item In rObjHandoverItem.HandoverItem_Detail
            If Not item.Proc_RequiredApproval And Not item.Proc_NewPR Then Continue For

            Dim dr As DataRow = dt.NewRow()
            Dim data As String() = New String() {item.Sequence, item.Proc_ItemID, item.Proc_PRNo}
            dr.ItemArray = data
            dt.Rows.Add(dr)
        Next
        ds.Tables.Add(dt)

        Try

            'insert PR into local purchase system
            Dim client As New ProcurementLocalITService.LPSWebService

            Dim strRemarks As String = ""
            Dim objEmp As Employee = EmployeeManager.GetEmployee(rObjHandoverItem.Employee_ID, rObjMessage)
            If objEmp IsNot Nothing Then
                strRemarks = String.Format("{0} ({1}) from {2}", objEmp.Employee_Name, objEmp.Employee_ID, objEmp.Department_Desc)
            End If
            strRemarks &= IIf(Not String.IsNullOrEmpty(rObjHandoverItem.ItemRequired_Date), String.Format(" Item Required Date: {0}", rObjHandoverItem.ItemRequired_Date), String.Empty)

            Dim strItemProviderName As String = ""
            Dim objUser As User = GetITItemProvider(rObjHandoverItem, rObjMessage)
            If objUser IsNot Nothing Then strItemProviderName = objUser.User_Name

            Dim rds As DataSet = client.InsertNewPR(rObjHandoverItem.Request_RefNo, rObjHandoverItem.Handover_SysNo,
                                                    GeneralManager.GetProcCustomerID(rObjHandoverItem.Employee_ID), strRemarks, ds)


            'update returned PRNo back in UAM
            If rds IsNot Nothing Then
                If rds.Tables.Count > 0 Then
                    For Each row As DataRow In rds.Tables(0).Rows
                        Dim obj = rObjHandoverItem.HandoverItem_Detail.Where(Function(k) k.Proc_ItemID = row.Item("Item_ID")).FirstOrDefault()
                        If obj Is Nothing Then
                            blnInsertOk = False
                            Exit For
                        Else
                            If String.IsNullOrEmpty(row.Item("Item_PRNo")) Then
                                blnInsertOk = False
                                Exit For
                            Else
                                obj.Proc_PRNo = row.Item("Item_PRNo")
                            End If
                        End If
                    Next
                Else
                    blnInsertOk = False
                End If
            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "InsertingProcNewPR"
            rObjMessage.MsgType = "E"
            Return blnInsertOk
        End Try

        Return blnInsertOk

    End Function
    Public Shared Function UpdateRePurchasePR(ByVal rStrPRNo As String, ByVal rStrItemID As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section update non-process PR for re-purchase case.                      ---
        '-----------------------------------------------------------------------------------------
        Dim objMessage As New MessageObject

        Try

            Dim client As New ProcurementLocalITService.LPSWebService
            Dim ds As DataSet = client.UpdateRepurchasedPR(rStrPRNo, rStrItemID)

            If ds.Tables.Contains("Result") Then
                If ds.Tables(0).Rows.Count > 0 Then
                    If ds.Tables(0).Rows(0)("Error_Code") IsNot DBNull.Value Then objMessage.MsgCode = ds.Tables(0).Rows(0)("Error_Code")
                    If ds.Tables(0).Rows(0)("Error_Message") IsNot DBNull.Value Then objMessage.MsgType = ds.Tables(0).Rows(0)("Error_Message")
                End If
            End If

            Return objMessage

        Catch ex As Exception
            objMessage.MsgCode = "UpdateRePurchasePR"
            objMessage.MsgType = "E"
            Return objMessage
        End Try

    End Function
#End Region
#Region "Public Functions"

    Public Shared Function GetPRApprovals(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                        ByVal rStrSupervisor As String, ByVal rStrHOD As String,
                                        ByVal rStrRequestRefNo As String,
                                        ByVal rStrFromDate As String, ByVal rStrToDate As String,
                                        ByVal rStrItemProvider As String, ByRef rObjMessage As MessageObject,
                                        ByVal rStrSort As String) As List(Of Approval)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds PR Approval Browse.                                        ---
        '-----------------------------------------------------------------------------------------
        Dim lstApproval As List(Of Approval) = New List(Of Approval)
        Dim lstFilter As New Dictionary(Of String, String)
        Try

            rObjMessage = New MessageObject()

            Dim objUser As User = UserManager.GetUser(GeneralManager.GetCurrentUserID, rObjMessage)
            Dim objGrps As List(Of User) = UserManager.GetUserGroups(GeneralManager.GetCurrentUserID, rObjMessage, "")
            Dim blnITReviewer As Boolean = objGrps.Any(Function(a) a.Group_Code = GeneralManager.GetGroupItemReviewerIT)
            Dim blnITHOD As Boolean = objGrps.Any(Function(b) b.Group_Code = GeneralManager.GetGroupITHOD)

            lstFilter.Add("EmployeeID", rStrEmployeeID)
            lstFilter.Add("EmployeeName", rStrEmployeeName)
            lstFilter.Add("SupervisorName", rStrSupervisor)
            lstFilter.Add("HODName", rStrHOD)
            lstFilter.Add("RequestRefNo", rStrRequestRefNo)
            lstFilter.Add("FromDate", rStrFromDate)
            lstFilter.Add("ToDate", rStrToDate)
            lstFilter.Add("ItemProvider", rStrItemProvider)
            lstFilter.Add("IsITReviewer", blnITReviewer)
            lstFilter.Add("IsITHOD", blnITHOD)

            lstFilter.Add("UserCulture", GeneralManager.GetUserCulture)
            lstFilter.Add("Sort", rStrSort)

            lstApproval = PRDB.GetPRApprovals(lstFilter, rObjMessage)
            Return lstApproval

        Catch ex As Exception
            Return lstApproval
            Throw
        End Try

    End Function

    Public Shared Function GetApprovalActions(ByVal rStrHandoverSysNo As String, ByVal rStrJSONItemList As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Server browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstApproval As List(Of Approval) = New List(Of Approval)
        Try

            rObjMessage = New MessageObject()

            lstApproval = PRDB.GetApprovalActions(GeneralManager.GetCurrentCompanyCode, rStrHandoverSysNo, rStrJSONItemList, rStrConnString, rObjMessage, rStrSort)

            Dim objApprovalInfo As New ApprovalInfo

            Dim obj As Approval = lstApproval.Where(Function(k) k.Action_Code = GeneralManager.GetApprovalActionRequestSubmitted).FirstOrDefault()
            If obj IsNot Nothing Then
                Dim objRequester As New ApprovalInfo.Approver
                objRequester.Status = "Submitted"
                objRequester.By = obj.Action_ByName
                objRequester.ApproveDate = obj.Action_Date
                objRequester.Remark = obj.Action_Remarks
                objApprovalInfo.Requester = objRequester
            End If


            Return lstApproval

        Catch ex As Exception
            Return lstApproval
            Throw
        End Try

    End Function

    'Public Shared Function GetApprovalInfo(ByVal rObjHandoverItem As HandoverItem, ByVal rStrCultureCode As String, ByRef rObjMessage As MessageObject) As Dictionary(Of String, String)
    '  If rObjHandoverItem Is Nothing Then Return Nothing

    '  Dim strITHODID As String = "-"
    '  Dim strITHODName As String = "-"
    '  Dim strITHODDelegateName As String = "-"
    '  Dim strITHODDate As String = "-"
    '  Dim strITHODRemark As String = "-"
    '  Dim strITHODStatus As String = "-"
    '  Dim strTopManagementID As String = "-"
    '  Dim strTopManagementName As String = "-"
    '  Dim strTopManagementDelegateeName As String = "-"
    '  Dim strTopManagementDate As String = "-"
    '  Dim strTopManagementRemark As String = "-"
    '  Dim strITProviderID As String = ""
    '  Dim strITProviderName As String = ""
    '  Dim strITProviderDate As String = ""
    '  Dim strITProviderRemark As String = ""
    '  Dim strITProviderStatus As String = ""
    '  Dim strRequesterHOD As String = ""
    '  Dim strRequesterHODName As String = ""
    '  Dim strITReviewerID As String = ""
    '  Dim strITReviewerName As String = ""
    '  Dim strITReviewDate As String = ""
    '  Dim strITReviewerRemark As String = ""
    '  Dim strITReviewerStatus As String = ""

    '  Dim dict As New Dictionary(Of String, String)

    '  Dim lstApprovalAction As List(Of Approval) = GetApprovalActions(rObjHandoverItem.Handover_SysNo, GeneralManager.GetConnectionString, rObjMessage, "")
    '  For Each objAction In lstApprovalAction
    '    Select Case objAction.Action_Code
    '      Case GeneralManager.GetApprovalActionRequestSubmitted
    '        strITProviderID = objAction.Action_By
    '        strITProviderName = objAction.Action_ByName
    '        strITProviderDate = objAction.Action_Date
    '        strITProviderRemark = objAction.Action_Remarks
    '        strITProviderStatus = GeneralManager.GetGlobalResourceObject("Caption", "Submitted", rStrCultureCode)
    '      Case GeneralManager.GetApprovalActionITReviewerApproved, GeneralManager.GetApprovalActionITReviewerRejected
    '        strITReviewerID = objAction.Action_By
    '        strITReviewerName = objAction.Action_ByName
    '        strITReviewDate = objAction.Action_Date
    '        strITReviewerRemark = objAction.Action_Remarks
    '        strITReviewerStatus = IIf(objAction.Action_Code = GeneralManager.GetApprovalActionITReviewerApproved, GeneralManager.GetGlobalResourceObject("Caption", "Done", rStrCultureCode), GeneralManager.GetGlobalResourceObject("Caption", "Rejected", rStrCultureCode))
    '      Case GeneralManager.GetApprovalActionITHODApproved, GeneralManager.GetApprovalActionITHODRejected
    '        strITHODID = objAction.Action_By
    '        strITHODName = objAction.Action_ByName
    '        strITHODDate = objAction.Action_Date
    '        strITHODRemark = objAction.Action_Remarks
    '        strITHODStatus = IIf(objAction.Action_Code = GeneralManager.GetApprovalActionITHODApproved, GeneralManager.GetGlobalResourceObject("Caption", "Approved", rStrCultureCode), GeneralManager.GetGlobalResourceObject("Caption", "Rejected", rStrCultureCode))
    '    End Select
    '  Next

    '  dict.Add("ITProviderID", strITProviderID)
    '  dict.Add("ITProviderName", strITProviderName)
    '  dict.Add("ITProviderDate", strITProviderDate)
    '  dict.Add("ITProviderRemark", strITProviderRemark)
    '  dict.Add("ITProviderStatus", strITProviderStatus)
    '  dict.Add("ITReviewerID", strITReviewerID)
    '  dict.Add("ITReviewerName", strITReviewerName)
    '  dict.Add("ITReviewerDate", strITReviewDate)
    '  dict.Add("ITReviewerRemark", strITReviewerRemark)
    '  dict.Add("ITReviewerStatus", strITReviewerStatus)
    '  dict.Add("ITHODID", strITHODID)
    '  dict.Add("ITHODName", strITHODName)
    '  dict.Add("ITHODDate", strITHODDate)
    '  dict.Add("ITHODRemark", strITHODRemark)
    '  dict.Add("ITHODStatus", strITHODStatus)

    '  Return dict

    'End Function

    Public Shared Function GetITItemProvider(ByVal rObjHandover As HandoverItem, ByRef rObjMessage As MessageObject) As User
        If rObjHandover Is Nothing Then Return Nothing
        Dim objUser As User = Nothing
        Dim strJSONItemList As String = String.Empty

        Dim lstApprovalAction As List(Of Approval) = GetApprovalActions(rObjHandover.Handover_SysNo, strJSONItemList, GeneralManager.GetConnectionString, rObjMessage, "")
        Dim objApproval As Approval = lstApprovalAction.Where(Function(k) k.Action_Code = GeneralManager.GetApprovalActionRequestSubmitted).FirstOrDefault()
        If objApproval IsNot Nothing Then
            objUser = UserManager.GetUser(objApproval.Action_By, rObjMessage)
        End If

        Return objUser

    End Function

    Public Shared Function GetITItemReviewer(ByVal rObjHandover As HandoverItem, ByRef rObjMessage As MessageObject) As User
        If rObjHandover Is Nothing Then Return Nothing
        Dim objUser As User = Nothing
        Dim strJSONItemList As String = String.Empty

        Dim lstApprovalAction As List(Of Approval) = GetApprovalActions(rObjHandover.Handover_SysNo, strJSONItemList, GeneralManager.GetConnectionString, rObjMessage, "")
        Dim objApproval As Approval = lstApprovalAction.Where(Function(k) k.Action_Code = GeneralManager.GetApprovalActionITReviewerApproved).FirstOrDefault()
        If objApproval IsNot Nothing Then
            objUser = UserManager.GetUser(objApproval.Action_By, rObjMessage)
        End If

        Return objUser

    End Function

    Public Shared Function InsertApprovalAction(ByVal rObjApprovalAction As Approval, ByVal rObjHandoverItem As HandoverItem) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section call insert handover approval action.                            ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = New MessageObject
        Dim strEmailCode As String = ""

        Try

            objMessage = New MessageObject()

            Select Case rObjApprovalAction.Action_Code
                Case GeneralManager.GetApprovalActionRequestSubmitted
                    rObjApprovalAction.Previous_Status = GeneralManager.GetHandoverItemDetailStatusProcessing
                    rObjApprovalAction.Next_Status = GeneralManager.GetHandoverItemDetailStatusPendingPRReview

                Case GeneralManager.GetApprovalActionITReviewerApproved
                    rObjApprovalAction.Previous_Status = GeneralManager.GetHandoverItemDetailStatusPendingPRReview
                    'rObjApprovalAction.Next_Status = GeneralManager.GetHandoverItemDetailStatusPendingPRApproval
                    rObjApprovalAction.Next_Status = GeneralManager.GetHandoverItemDetailStatusPurchasing

                Case GeneralManager.GetApprovalActionITReviewerRejected
                    rObjApprovalAction.Previous_Status = GeneralManager.GetHandoverItemDetailStatusPendingPRReview
                    rObjApprovalAction.Next_Status = GeneralManager.GetApprovalStatusRejected

                    'Case GeneralManager.GetApprovalActionITHODApproved
                    '  rObjApprovalAction.Previous_Status = GeneralManager.GetHandoverItemDetailStatusPendingPRApproval
                    '  rObjApprovalAction.Next_Status = GeneralManager.GetHandoverItemDetailStatusPurchasing

                    'Case GeneralManager.GetApprovalActionITHODRejected
                    '  rObjApprovalAction.Previous_Status = GeneralManager.GetHandoverItemDetailStatusPendingPRApproval
                    '  rObjApprovalAction.Next_Status = GeneralManager.GetApprovalStatusRejected

            End Select

            PRDB.InsertApprovalAction(rObjApprovalAction, GeneralManager.GetConnectionString, objMessage)

            If objMessage.MsgType = "" Then
                Select Case rObjApprovalAction.Action_Code
                    Case GeneralManager.GetApprovalActionRequestSubmitted
                        SendEmailToITReviewer(rObjHandoverItem, GeneralManager.GetCurrentUserID)

                    Case GeneralManager.GetApprovalActionITReviewerApproved
                        'SendEmailToITHOD(rObjHandoverItem, GeneralManager.GetCurrentUserID)
                        SendEmailToITProvider(rObjHandoverItem, GeneralManager.GetCurrentUserID, rObjApprovalAction.Action_Code)

                    Case GeneralManager.GetApprovalActionITReviewerRejected
                        SendEmailToITProvider(rObjHandoverItem, GeneralManager.GetCurrentUserID, rObjApprovalAction.Action_Code)

                        'Case GeneralManager.GetApprovalActionITHODApproved
                        '  SendEmailToITProvider(rObjHandoverItem, GeneralManager.GetCurrentUserID, rObjApprovalAction.Action_Code)

                        'Case GeneralManager.GetApprovalActionITHODRejected
                        '  SendEmailToITProvider(rObjHandoverItem, GeneralManager.GetCurrentUserID, rObjApprovalAction.Action_Code)
                End Select

            End If
            Return objMessage

        Catch ex As Exception
            Return objMessage
            'Throw
        End Try

    End Function

#End Region

#Region "Email"
    Public Shared Function SendEmailToITReviewer(ByVal rObjHandoverItem As HandoverItem, ByVal rStrITProviderID As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs send procurement item approval email to IT reviewer.    ---
        '-----------------------------------------------------------------------------------------
        If rObjHandoverItem Is Nothing Then Return Nothing

        Dim objMessage As MessageObject = Nothing
        'Dim objHODUser As User
        Dim strEmailFrom As String
        Dim lstRecipient As New List(Of String)
        Dim lstCC As New List(Of String)
        Dim strEmailSubject As String
        Dim strEmailMessage As String
        Dim strEmailRecipient As String = ""
        Dim strEmailCC As String = ""
        Dim strApproverName As String = ""
        Dim strDomainURL As String = ""
        Dim strEmpID As String = ""
        Dim strRequestRefNo As String = ""
        Try
            objMessage = New MessageObject()

            Dim objEmp As Employee = EmployeeManager.GetEmployee(rObjHandoverItem.Employee_ID, objMessage)
            Dim objITProvider As Employee = EmployeeManager.GetEmployee(rStrITProviderID, objMessage)

            strEmailFrom = GeneralManager.GetEmailAddress

            '--- Get the recipient
            Dim lstITReviewers As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupItemReviewerIT, objMessage, "", GeneralManager.GetStatusActive)
            lstRecipient.AddRange((From obj In lstITReviewers Select obj.Email).ToList())
            strEmailRecipient = String.Join(";", lstRecipient)

            '--- Get CC
            For Each objReviewer In lstITReviewers
                Dim lstApproval As List(Of Approval) = ApprovalManager.GetActiveDelegations(objReviewer.Employee_ID, objMessage)
                For Each obj As Approval In lstApproval
                    Dim objUser As User = UserManager.GetUser(obj.Delegatee_ID, objMessage)
                    lstCC.Add(objUser.Email.Trim)
                Next
            Next
            If lstCC.Count > 0 Then strEmailCC = String.Join(";", lstCC)

            '--- Get the subject
            strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRReviewSubject")
            '--- Get the content 
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRReviewMessage")

            strDomainURL = GeneralManager.GetAbsoluteUrl("~/PRApprovalBrowse.aspx")

            'Replace the following with actual values
            strEmailSubject = strEmailSubject.Replace("<Employee_ID>", objEmp.Employee_ID)
            strEmailSubject = strEmailSubject.Replace("<Employee_Name>", objEmp.Employee_Name)

            Dim dtItemProvider As DataTable = MasterManager.GetMasterListActive("SYSITEMPROVIDER", String.Empty).Tables(0)
            Dim strItemProviderDescEN As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjHandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
            Dim strItemProviderDescOT As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjHandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetUserCulture Select row.Field(Of String)("Description")).SingleOrDefault()
            Dim lstItemStatus As List(Of String) = {GeneralManager.GetHandoverItemDetailStatusPendingPRReview, GeneralManager.GetHandoverItemDetailStatusPendingPRApproval}.ToList()
            Dim strJSONItemList As String = rObjHandoverItem.ConvertToJSON()

            strEmailMessage = strEmailMessage.Replace("<Handover_RefNo>", rObjHandoverItem.Handover_RefNo)
            strEmailMessage = strEmailMessage.Replace("<Request_RefNo>", rObjHandoverItem.Request_RefNo)
            strEmailMessage = strEmailMessage.Replace("<ItemProvider_desc>", strItemProviderDescEN)
            strEmailMessage = strEmailMessage.Replace("<ItemProvider_desc2>", strItemProviderDescOT)
            strEmailMessage = strEmailMessage.Replace("<Employee_Name>", objEmp.Employee_Name)
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
            strEmailMessage = strEmailMessage.Replace("<EPS>", String.Empty)
            strEmailMessage = strEmailMessage.Replace("<HandoverItem_Detail>", HandoverItemManager.GetItemTable(rObjHandoverItem.HandoverItem_Detail, GeneralManager.GetENLanguage, lstItemStatus))
            strEmailMessage = strEmailMessage.Replace("<HandoverItem_Detail2>", HandoverItemManager.GetItemTable(rObjHandoverItem.HandoverItem_Detail, GeneralManager.GetUserCulture, lstItemStatus))
            strEmailMessage = strEmailMessage.Replace("<Approval_Detail>", GetApprovalInfo(rObjHandoverItem.Handover_SysNo, GeneralManager.GetUserCulture, "<BR>", "ITProvider", strJSONItemList, objMessage))
            Dim objApproval As Approval = Nothing
            'objApproval = GetRequestForm(rStrRequestSysNo, objMessage)
            'If objApproval IsNot Nothing Then
            'GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type, GeneralManager.GetTransTypeRequest, strRequestRefNo)
            'Else
            GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, strRequestRefNo)
            'End If
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function SendEmailToITHOD(ByVal rObjHandoverItem As HandoverItem, ByVal rStrITProviderID As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs send procurement item approval email to IT reviewer.    ---
        '-----------------------------------------------------------------------------------------
        If rObjHandoverItem Is Nothing Then Return Nothing

        Dim objMessage As MessageObject = Nothing
        'Dim objHODUser As User
        Dim strEmailFrom As String
        Dim lstRecipient As New List(Of String)
        Dim lstCC As New List(Of String)
        Dim strEmailSubject As String
        Dim strEmailMessage As String
        Dim strEmailRecipient As String = ""
        Dim strEmailCC As String = ""
        Dim strApproverName As String = ""
        Dim strDomainURL As String = ""
        Dim strEmpID As String = ""
        Dim strRequestRefNo As String = ""
        Try
            objMessage = New MessageObject()

            Dim objEmp As Employee = EmployeeManager.GetEmployee(rObjHandoverItem.Employee_ID, objMessage)
            Dim objITProvider As Employee = EmployeeManager.GetEmployee(rStrITProviderID, objMessage)

            strEmailFrom = GeneralManager.GetEmailAddress

            '--- Get the recipient
            Dim lstITHOD As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupITHOD, objMessage, "", GeneralManager.GetStatusActive)
            lstRecipient.AddRange((From obj In lstITHOD Select obj.Email).ToList())
            strEmailRecipient = String.Join(";", lstRecipient)

            '--- Get CC
            For Each objHOD In lstITHOD
                Dim lstApproval As List(Of Approval) = ApprovalManager.GetActiveDelegations(objHOD.Employee_ID, objMessage)
                For Each obj As Approval In lstApproval
                    Dim objUser As User = UserManager.GetUser(obj.Delegatee_ID, objMessage)
                    lstCC.Add(objUser.Email.Trim)
                Next
            Next
            If lstCC.Count > 0 Then strEmailCC = String.Join(";", lstCC)

            '--- Get the subject
            strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRApprovalSubject")


            strDomainURL = GeneralManager.GetAbsoluteUrl("~/PRApprovalBrowse.aspx")

            'Replace the following with actual values
            strEmailSubject = strEmailSubject.Replace("<Employee_ID>", objEmp.Employee_ID)
            strEmailSubject = strEmailSubject.Replace("<Employee_Name>", objEmp.Employee_Name)

            '--- Get the content 
            If GeneralManager.GetApplyEPS Then
                strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRApprovalMessage_EPS")
                Dim objUAMRequest As New UAMRequestParameter
                With objUAMRequest
                    .EmpID = rObjHandoverItem.Employee_ID
                    .EmpName = rObjHandoverItem.Employee_Name
                    .HandoverItem = rObjHandoverItem
                End With
                EPSManager.SetEPSEmailLink(strEmailMessage, "", strEmailSubject, objUAMRequest, objMessage)
            Else
                strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRApprovalMessage")
            End If

            Dim dtItemProvider As DataTable = MasterManager.GetMasterListActive("SYSITEMPROVIDER", String.Empty).Tables(0)
            Dim strItemProviderDescEN As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjHandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
            Dim strItemProviderDescOT As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjHandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetUserCulture Select row.Field(Of String)("Description")).SingleOrDefault()
            Dim lstItemStatus As List(Of String) = {GeneralManager.GetHandoverItemDetailStatusPendingPRReview, GeneralManager.GetHandoverItemDetailStatusPendingPRApproval, GeneralManager.GetHandoverItemDetailStatusPurchasing}.ToList()
            Dim strJSONItemList As String = rObjHandoverItem.ConvertToJSON()

            strEmailMessage = strEmailMessage.Replace("<Handover_RefNo>", rObjHandoverItem.Handover_RefNo)
            strEmailMessage = strEmailMessage.Replace("<Request_RefNo>", rObjHandoverItem.Request_RefNo)
            strEmailMessage = strEmailMessage.Replace("<ItemProvider_desc>", strItemProviderDescEN)
            strEmailMessage = strEmailMessage.Replace("<ItemProvider_desc2>", strItemProviderDescOT)
            strEmailMessage = strEmailMessage.Replace("<Employee_Name>", objEmp.Employee_Name)
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
            'strEmailMessage = strEmailMessage.Replace("<EPS>", String.Empty)
            strEmailMessage = strEmailMessage.Replace("<HandoverItem_Detail>", HandoverItemManager.GetItemTable(rObjHandoverItem.HandoverItem_Detail, GeneralManager.GetENLanguage, lstItemStatus))
            strEmailMessage = strEmailMessage.Replace("<HandoverItem_Detail2>", HandoverItemManager.GetItemTable(rObjHandoverItem.HandoverItem_Detail, GeneralManager.GetUserCulture, lstItemStatus))
            strEmailMessage = strEmailMessage.Replace("<Approval_Detail>", GetApprovalInfo(rObjHandoverItem.Handover_SysNo, GeneralManager.GetUserCulture, "<BR>", "ITProvider,ITReviewer", strJSONItemList, objMessage))

            Dim objApproval As Approval = Nothing
            'objApproval = GetRequestForm(rStrRequestSysNo, objMessage)
            'If objApproval IsNot Nothing Then
            'GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type, GeneralManager.GetTransTypeRequest, strRequestRefNo)
            'Else
            GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, strRequestRefNo)
            'End If
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function SendEmailToITProvider(ByVal rObjHandoverItem As HandoverItem, ByVal rStrITProviderID As String, ByVal rStrActionCode As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs sending email to IT Provider.                           ---
        '-----------------------------------------------------------------------------------------
        If rObjHandoverItem Is Nothing Then Return Nothing

        Dim objMessage As MessageObject = Nothing
        'Dim objHODUser As User
        Dim strEmailFrom As String
        Dim lstRecipient As New List(Of String)
        Dim lstCC As New List(Of String)
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Dim strEmailRecipient As String = ""
        Dim strEmailCC As String = ""
        Dim strApproverName As String = ""
        Dim strDomainURL As String = ""
        Dim strEmpID As String = ""
        Dim strRequestRefNo As String = ""
        Dim strApprovalInfo As String = ""
        Try
            objMessage = New MessageObject()

            Dim objEmp As Employee = EmployeeManager.GetEmployee(rObjHandoverItem.Employee_ID, objMessage)
            'Dim objITProvider As Employee = EmployeeManager.GetEmployee(rStrITProviderID, objMessage)
            Dim objITProviderUser As User = UserManager.GetUser(rStrITProviderID, objMessage)

            strEmailFrom = GeneralManager.GetEmailAddress
            'TOCHECK: 2017.12.27 Fixing on Employee email
            'strEmailRecipient = objITProvider.Employee_Email
            strEmailRecipient = EmployeeManager.GetEmployeeEmailRecipients(objITProviderUser.Employee_ID, objMessage)

            '--- Get the recipient
            Dim lstITProviders As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupItemProviderIT, objMessage, "", GeneralManager.GetStatusActive)
            lstCC.AddRange((From obj In lstITProviders Select obj.Email).ToList())
            If lstCC.Count > 0 Then strEmailCC = String.Join(";", lstCC)

            '--- Get CC
            'For Each objReviewer In lstITReviewers
            '  Dim lstApproval As List(Of Approval) = ApprovalManager.GetActiveDelegations(objReviewer.Employee_ID, objMessage)
            '  For Each obj As Approval In lstApproval
            '    Dim objUser As User = UserManager.GetUser(obj.Delegatee_ID, objMessage)
            '    lstCC.Add(objUser.Email.Trim)
            '  Next
            'Next
            'If lstCC.Count > 0 Then strEmailCC = String.Join(";", lstCC)
            Dim blnRejected As Boolean = False
            Dim lstItemStatus As New List(Of String)
            Dim strJSONItemList As String = rObjHandoverItem.ConvertToJSON()
            Select Case rStrActionCode
                Case GeneralManager.GetApprovalActionITReviewerApproved
                    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRReviewApprovedSubject")
                    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRReviewApprovedMessage")
                    strApprovalInfo = GetApprovalInfo(rObjHandoverItem.Handover_SysNo, GeneralManager.GetUserCulture, "<BR>", "ITProvider,ITReviewer", strJSONItemList, objMessage)

                Case GeneralManager.GetApprovalActionITReviewerRejected
                    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRReviewRejectedSubject")
                    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRReviewRejectedMessage")
                    strApprovalInfo = GetApprovalInfo(rObjHandoverItem.Handover_SysNo, GeneralManager.GetUserCulture, "<BR>", "ITProvider,ITReviewer", strJSONItemList, objMessage)
                    blnRejected = True

                    'Case GeneralManager.GetApprovalActionITHODApproved
                    '  strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRApprovalApprovedSubject")
                    '  strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRApprovalApprovedMessage")
                    '  strApprovalInfo = GetApprovalInfo(rObjHandoverItem.Handover_SysNo, GeneralManager.GetUserCulture, "<BR>", "All", strJSONItemList, objMessage)

                    'Case GeneralManager.GetApprovalActionITHODRejected
                    '  strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRApprovalRejectedSubject")
                    '  strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailHandoverItemPRApprovalRejectedMessage")
                    '  strApprovalInfo = GetApprovalInfo(rObjHandoverItem.Handover_SysNo, GeneralManager.GetUserCulture, "<BR>", "All", strJSONItemList, objMessage)
                    '  blnRejected = True

            End Select

            strDomainURL = GeneralManager.GetAbsoluteUrl("~/PRApprovalBrowse.aspx")

            'Replace the following with actual values
            strEmailSubject = strEmailSubject.Replace("<Employee_ID>", objEmp.Employee_ID)
            strEmailSubject = strEmailSubject.Replace("<Employee_Name>", objEmp.Employee_Name)

            Dim dtItemProvider As DataTable = MasterManager.GetMasterListActive("SYSITEMPROVIDER", String.Empty).Tables(0)
            Dim strItemProviderDescEN As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjHandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
            Dim strItemProviderDescOT As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjHandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetUserCulture Select row.Field(Of String)("Description")).SingleOrDefault()
            If blnRejected Then
                lstItemStatus = {GeneralManager.GetHandoverItemDetailStatusProcessing}.ToList()
            Else
                lstItemStatus = {GeneralManager.GetHandoverItemDetailStatusPendingPRReview, GeneralManager.GetHandoverItemDetailStatusPendingPRApproval}.ToList()
            End If
            strEmailMessage = strEmailMessage.Replace("<Handover_RefNo>", rObjHandoverItem.Handover_RefNo)
            strEmailMessage = strEmailMessage.Replace("<Request_RefNo>", rObjHandoverItem.Request_RefNo)
            strEmailMessage = strEmailMessage.Replace("<ItemProvider_desc>", strItemProviderDescEN)
            strEmailMessage = strEmailMessage.Replace("<ItemProvider_desc2>", strItemProviderDescOT)
            strEmailMessage = strEmailMessage.Replace("<Employee_Name>", objEmp.Employee_Name)
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
            strEmailMessage = strEmailMessage.Replace("<EPS>", String.Empty)
            strEmailMessage = strEmailMessage.Replace("<HandoverItem_Detail>", HandoverItemManager.GetItemTable(rObjHandoverItem.HandoverItem_Detail, GeneralManager.GetENLanguage, lstItemStatus))
            strEmailMessage = strEmailMessage.Replace("<HandoverItem_Detail2>", HandoverItemManager.GetItemTable(rObjHandoverItem.HandoverItem_Detail, GeneralManager.GetUserCulture, lstItemStatus))
            strEmailMessage = strEmailMessage.Replace("<Approval_Detail>", strApprovalInfo)

            Dim objApproval As Approval = Nothing
            'objApproval = GetRequestForm(rStrRequestSysNo, objMessage)
            'If objApproval IsNot Nothing Then
            'GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type, GeneralManager.GetTransTypeRequest, strRequestRefNo)
            'Else
            GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, strRequestRefNo)
            'End If
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function GetApprovalInfo(ByVal rStrHandoverSysNo As String, ByVal rStrCultureCode As String, ByVal rStrSeparator As String, ByVal rStrPerson As String, ByVal rStrJSONItemList As String, ByVal rObjMessage As MessageObject) As String
        Dim strITHODID As String = "-"
        Dim strITHODName As String = "-"
        Dim strITHODDate As String = "-"
        Dim strITHODRemark As String = "-"
        Dim strITHODStatus As String = "-"
        Dim strITProviderID As String = "-"
        Dim strITProviderName As String = "-"
        Dim strITProviderDate As String = "-"
        Dim strITProviderRemark As String = "-"
        Dim strITProviderStatus As String = "-"
        Dim strITReviewerID As String = "-"
        Dim strITReviewerName As String = "-"
        Dim strITReviewDate As String = "-"
        Dim strITReviewerRemark As String = "-"
        Dim strITReviewerStatus As String = "-"

        Dim strITProviderInfo As String = ""
        Dim strITReviewerInfo As String = ""
        Dim strITHODInfo As String = ""

        Dim dict As New Dictionary(Of String, String)

        Dim lstApprovalAction As List(Of Approval) = GetApprovalActions(rStrHandoverSysNo, rStrJSONItemList, GeneralManager.GetConnectionString, rObjMessage, "")
        For Each objAction In lstApprovalAction
            Select Case objAction.Action_Code
                Case GeneralManager.GetApprovalActionRequestSubmitted
                    strITProviderID = objAction.Action_By
                    strITProviderName = objAction.Action_ByName
                    strITProviderDate = objAction.Action_Date
                    strITProviderRemark = objAction.Action_Remarks
                    strITProviderStatus = GeneralManager.GetGlobalResourceObject("Caption", "Submitted", rStrCultureCode)
                Case GeneralManager.GetApprovalActionITReviewerApproved, GeneralManager.GetApprovalActionITReviewerRejected
                    strITReviewerID = objAction.Action_By
                    strITReviewerName = objAction.Action_ByName
                    strITReviewDate = objAction.Action_Date
                    strITReviewerRemark = objAction.Action_Remarks
                    strITReviewerStatus = IIf(objAction.Action_Code = GeneralManager.GetApprovalActionITReviewerApproved, GeneralManager.GetGlobalResourceObject("Caption", "Done", rStrCultureCode), GeneralManager.GetGlobalResourceObject("Caption", "Rejected", rStrCultureCode))
                Case GeneralManager.GetApprovalActionITHODApproved, GeneralManager.GetApprovalActionITHODRejected
                    strITHODID = objAction.Action_By
                    strITHODName = objAction.Action_ByName
                    strITHODDate = objAction.Action_Date
                    strITHODRemark = objAction.Action_Remarks
                    strITHODStatus = IIf(objAction.Action_Code = GeneralManager.GetApprovalActionITHODApproved, GeneralManager.GetGlobalResourceObject("Caption", "Approved", rStrCultureCode), GeneralManager.GetGlobalResourceObject("Caption", "Rejected", rStrCultureCode))
            End Select
        Next

        Dim strApprovalInfo As String = rStrSeparator & GeneralManager.GetGlobalResourceObject("Report", "ApprovalInformation") & rStrSeparator
        Dim lblStatus As String = GeneralManager.GetGlobalResourceObject("Report", "Status")
        Dim lblBy As String = GeneralManager.GetGlobalResourceObject("Report", "By")
        Dim lblDate As String = GeneralManager.GetGlobalResourceObject("Report", "aDate")
        Dim lblRemark As String = GeneralManager.GetGlobalResourceObject("Report", "Remarks")

        strITProviderInfo = GeneralManager.GetGlobalResourceObject("Report", "ITProvider")
        strITProviderInfo = strITProviderInfo & rStrSeparator & lblStatus & ":" & strITProviderStatus
        strITProviderInfo = strITProviderInfo & rStrSeparator & lblBy & ":" & strITProviderName
        strITProviderInfo = strITProviderInfo & rStrSeparator & lblDate & ":" & strITProviderDate
        strITProviderInfo = strITProviderInfo & rStrSeparator & rStrSeparator

        strITReviewerInfo = GeneralManager.GetGlobalResourceObject("Report", "ITReviewer")
        strITReviewerInfo = strITReviewerInfo & rStrSeparator & lblStatus & ":" & strITReviewerStatus
        strITReviewerInfo = strITReviewerInfo & rStrSeparator & lblBy & ":" & strITReviewerName
        strITReviewerInfo = strITReviewerInfo & rStrSeparator & lblDate & ":" & strITReviewDate
        strITReviewerInfo = strITReviewerInfo & rStrSeparator & lblRemark & ":" & strITReviewerRemark
        strITReviewerInfo = strITReviewerInfo & rStrSeparator & rStrSeparator

        strITHODInfo = GeneralManager.GetGlobalResourceObject("Report", "ITHOD")
        strITHODInfo = strITHODInfo & rStrSeparator & lblStatus & ":" & strITHODStatus
        strITHODInfo = strITHODInfo & rStrSeparator & lblBy & ":" & strITHODName
        strITHODInfo = strITHODInfo & rStrSeparator & lblDate & ":" & strITHODDate
        strITHODInfo = strITHODInfo & rStrSeparator & lblRemark & ":" & strITHODRemark
        strITHODInfo = strITHODInfo & rStrSeparator & rStrSeparator

        Dim persons As String() = rStrPerson.Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries)
        For Each p In persons
            Select Case p.ToUpper()
                Case "ITPROVIDER"
                    strApprovalInfo = strApprovalInfo & strITProviderInfo
                Case "ITREVIEWER"
                    strApprovalInfo = strApprovalInfo & strITReviewerInfo
                Case "ITHOD"
                    strApprovalInfo = strApprovalInfo & strITHODInfo
                Case "ALL"
                    strApprovalInfo = strITProviderInfo & strITReviewerInfo & strITHODInfo
                    Exit For
            End Select
        Next

        Return strApprovalInfo

    End Function

#End Region
End Class
