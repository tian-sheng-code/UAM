Imports Microsoft.VisualBasic
Imports CrystalDecisions.Shared
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data
Imports CrystalDecisions.Web
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Web

Public Class ReportManager

  Public Shared Function GenerateReport(ByVal rCryViewer As CrystalReportViewer, ByVal rStrReportID As String, ByVal rLstParameters As Dictionary(Of String, String), Optional ByVal rObjRequest As HttpRequest = Nothing) As ReportDocument

    Dim cryRpt As ReportDocument = New ReportDocument()

    If rLstParameters Is Nothing Then rLstParameters = New Dictionary(Of String, String)()

    'add all parameter into dictionary
    If Not rObjRequest Is Nothing Then
      For Each strKey As String In rObjRequest.QueryString.AllKeys
        rLstParameters.Add(strKey, rObjRequest.QueryString(strKey))
      Next
    End If

    Dim objMessage = New MessageObject()
    Dim objUser As User = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
    Dim objServer As HttpServerUtility = HttpContext.Current.Server
    Dim strRequestID As String = ""

    Select Case rStrReportID

      Case "HISTORY_REPORT"
        cryRpt.Load(objServer.MapPath("reports\HistoryReport.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
        cryRpt.SetParameterValue("Para_UserID", rLstParameters("para1"))
        cryRpt.SetParameterValue("Para_SystemDesc", rLstParameters("para2"))
        cryRpt.SetParameterValue("Para_CompanyName", rLstParameters("para3"))
        cryRpt.SetParameterValue("Para_DateFrom", rLstParameters("para4"))
        cryRpt.SetParameterValue("Para_DateTo", rLstParameters("para5"))
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

      Case "CLEARANCE_REPORT"
        cryRpt.Load(objServer.MapPath("reports\ClearanceReport.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", "'" & GeneralManager.GetCurrentCompanyCode & "'")
        cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
        cryRpt.SetParameterValue("Para_SystemCode", "'" & rLstParameters("para2").Replace(",", "','") & "'")
        cryRpt.SetParameterValue("Para_EffectiveDate", rLstParameters("para3"))
        cryRpt.SetParameterValue("Para_EmployeeID", rLstParameters("para4"))
        cryRpt.SetParameterValue("Para_EmployeeName", rLstParameters("para5"))
        If rLstParameters.ContainsKey("Request_ID") Then strRequestID = rLstParameters("Request_ID")

      Case "IFUND_APPROVALFORM", "ACMS_APPROVALFORM", "CFS_APPROVALFORM", "CMS_APPROVALFORM", _
        "EXTERNAL_APPROVALFORM", "FPS_APPROVALFORM", "HDP_APPROVALFORM", "HDPT_APPROVALFORM", _
        "ICP_APPROVALFORM", "RCS_APPROVALFORM", "RMI_APPROVALFORM", "STANDARD_APPROVALFORM", _
        "ICTS_APPROVALFORM", "EPS_APPROVALFORM", "STANDARD2_APPROVALFORM"

        cryRpt.Load(objServer.MapPath("~\reports\" & rStrReportID.Replace("_", "") & ".rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
        cryRpt.SetParameterValue("Para_UserID", rLstParameters("para1"))
        cryRpt.SetParameterValue("Para_RequestID", rLstParameters("para2"))
        cryRpt.SetParameterValue("Para_OldRequestID", rLstParameters("para3"))
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
        strRequestID = rLstParameters("para2")

        Dim strHODApprovalBy As String = ""
        Dim strTopManagementApprovalBy As String = ""
        Dim strHODID As String = "-"
        Dim strHODName As String = "-"
        Dim strHODDate As String = "-"
        Dim strHODRemark As String = "-"
        Dim strTopManagementID As String = "-"
        Dim strTopManagementName As String = "-"
        Dim strTopManagementDate As String = "-"
        Dim strTopManagementRemark As String = "-"

        Dim strSpvName As String = ""

        Dim objRequest As SystemAccess = SystemAccessManager.GetRequest(strRequestID, objMessage)
        If objRequest IsNot Nothing Then
          Dim objEmployeeSpv As Employee = EmployeeManager.GetEmployee(objRequest.Employee_ID, objMessage)
          If objEmployeeSpv IsNot Nothing Then
            If (objRequest.Request_By <> objRequest.OnBehalf_By And objRequest.OnBehalf_By <> "") Then
              strSpvName = objEmployeeSpv.ReportingTo_Name
            End If
          End If
        End If

        'If rStrReportID = "HDPT_APPROVALFORM" And Not rLstParameters("para1").StartsWith("T") Then rLstParameters("para1") = "T" + rLstParameters("para1")


        Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("System", strRequestID, objMessage)
        Dim lstApprovalAction As List(Of Approval) = ApprovalManager.GetRequestActions(strRequestID, objMessage, "")
        Dim objApprovalAction As Approval
        For Each objApprovalAction In lstApprovalAction
          If objRequest.Request_Status = GeneralManager.GetRequestStatusNew Or objRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
            Exit For
          End If
          If objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
            If objApprovalAction.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
              strHODID = objApprovalAction.Action_By
              strHODName = objApprovalAction.Action_ByName
              strHODDate = objApprovalAction.Action_Date
              strHODRemark = objApprovalAction.Action_Remarks
              strTopManagementID = objApprovalAction.Action_By
              strTopManagementName = objApprovalAction.Action_ByName
              strTopManagementDate = objApprovalAction.Action_Date
              strTopManagementRemark = objApprovalAction.Action_Remarks
              Exit For
            Else
              strHODID = objApprovalAction.Action_By
              strHODName = objApprovalAction.Action_ByName
              strHODDate = objApprovalAction.Action_Date
              strHODRemark = objApprovalAction.Action_Remarks
              Exit For
            End If
          ElseIf objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval And strHODID = "-" Then
            strTopManagementID = objApprovalAction.Action_By
            strTopManagementName = objApprovalAction.Action_ByName
            strTopManagementDate = objApprovalAction.Action_Date
            strTopManagementRemark = objApprovalAction.Action_Remarks
          End If
        Next

        If objApproval.Status = GeneralManager.GetRequestStatusPendingEffectiveDate Or objApproval.Status = GeneralManager.GetRequestStatusCompleted Then
          If strHODName = "-" Then
            strHODName = "N.A."
            strHODDate = "N.A."
            strHODRemark = "N.A."
          End If
          If strTopManagementName = "-" Then
            strTopManagementName = "N.A."
            strTopManagementDate = "N.A."
            strTopManagementRemark = "N.A."
          End If
        End If
        Dim objEmployee As Employee = EmployeeManager.GetEmployee(objRequest.Employee_ID, objMessage)
        If objEmployee.HOD_ID = objRequest.Request_By Then
          objEmployee = EmployeeManager.GetEmployee(objRequest.Request_By, objMessage)
        ElseIf (objRequest.Request_By = objRequest.OnBehalf_By Or objRequest.OnBehalf_By = "") Then
          objEmployee = EmployeeManager.GetEmployee(objRequest.Request_By, objMessage)
        End If
        strHODApprovalBy = objEmployee.HOD_Name
        If strHODID <> "-" Then
          If objEmployee.HOD_ID <> strHODID Then
            strHODName = objEmployee.HOD_Name & " (via " & strHODName & ")"
          End If
        End If
        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(objRequest.System_Code, objMessage)
        Dim objTopManagement As User = UserManager.GetUser(objSystemAccess.Approver1_By, objMessage)
        If strTopManagementID <> "-" Then
          If objSystemAccess.Approver1_By <> strTopManagementID Then
            strTopManagementName = objTopManagement.User_Name & " (via " & strTopManagementName & ")"
          End If
        End If
        strTopManagementApprovalBy = objTopManagement.User_Name

        cryRpt.SetParameterValue("Para_ApprovalStatus", objApproval.Status)
        cryRpt.SetParameterValue("Para_HODName", strHODName)
        cryRpt.SetParameterValue("Para_HODDate", strHODDate)
        cryRpt.SetParameterValue("Para_HODRemark", strHODRemark)
        cryRpt.SetParameterValue("Para_Approver1Name", strTopManagementName)
        cryRpt.SetParameterValue("Para_Approver1Date", strTopManagementDate)
        cryRpt.SetParameterValue("Para_Approver1Remark", strTopManagementRemark)
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)


        Dim strApprovalInfo As String = "[nextline]"
        Dim lstFlow As List(Of Approval) = ApprovalManager.GetRequestStatusFlowWithDetails("SYSTEM", strRequestID, GeneralManager.GetCultureCode)

        Dim objRequestSystem As SystemAccess = SystemAccessManager.GetRequest(strRequestID, objMessage)
        Dim dtRequestStatus As DataTable = MasterManager.GetMasterListActive("SYSREQUESTSTATUSSEQUENCE").Tables(0)

        For Each objFlow In lstFlow

          If objFlow.Status = GeneralManager.GetRequestStatusCompleted Then Continue For
          If objFlow.Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then Continue For

          If GeneralManager.GetCultureCode.ToLower() <> GeneralManager.GetENLanguage.ToLower() Then
            If dtRequestStatus IsNot Nothing Then strApprovalInfo = strApprovalInfo & (From row In dtRequestStatus.AsEnumerable() Where row.Field(Of String)("Code") = objFlow.Status And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage And row.Field(Of String)("Category") = "SYSTEM" Select row.Field(Of String)("Description")).SingleOrDefault() & "/"
          End If
          strApprovalInfo = strApprovalInfo & objFlow.Status_Desc
          If objFlow.Status = GeneralManager.GetRequestStatusPendingHODApproval And strHODApprovalBy <> "" Then
            strApprovalInfo = strApprovalInfo & " (" & strHODApprovalBy & ")"
          ElseIf objFlow.Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval And strTopManagementApprovalBy <> "" Then
            strApprovalInfo = strApprovalInfo & " (" & strTopManagementApprovalBy & ")"
          End If
          ' strApprovalInfo = strApprovalInfo & "</u></b>"
          If objFlow.Action_By <> "" Then
            strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Status") & ": " & objFlow.Next_Status
          Else
            strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Status") & ": " & objFlow.Previous_Status
          End If
          If objFlow.Status = GeneralManager.GetRequestStatusPendingHODApproval Then
            strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "By") & ": " & strHODName
            strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Remarks") & ": " & objFlow.Action_Remarks
          ElseIf objFlow.Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
            strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "By") & ": " & strTopManagementName
            strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Remarks") & ": " & objFlow.Action_Remarks
            'ElseIf objFlow.Status = GeneralManager.GetRequestStatusNew And strSpvName <> "" And strSpvName <> objFlow.Action_ByName Then
            'strApprovalInfo = strApprovalInfo & "[nextline]" & "By: " & IIf(objFlow.Action_ByName = "", "-", strSpvName & "(via " & objFlow.Action_ByName & ")")
          Else
            strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "By") & ": " & IIf(objFlow.Action_ByName = "", "-", objFlow.Action_ByName)
          End If
          strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Date") & ": " & IIf(objFlow.Action_Date = "", "-", objFlow.Action_Date)

          If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Then Exit For
          strApprovalInfo = strApprovalInfo & "[nextline][nextline]"
        Next
        cryRpt.SetParameterValue("Para_ApprovalInfo", strApprovalInfo)


      Case "EMPLOYEEITEMLIST_REPORT"
        cryRpt.Load(objServer.MapPath("reports\EmployeeItemListReport.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
        cryRpt.SetParameterValue("Para_EmployeeID", rLstParameters("para1"))
        cryRpt.SetParameterValue("Para_EmployeeName", rLstParameters("para2"))
        cryRpt.SetParameterValue("Para_ActiveStatus", GeneralManager.GetRequestItemStatusActive)
        cryRpt.SetParameterValue("Para_InactiveStatus", GeneralManager.GetHandoverItemStatusInactive)
        cryRpt.SetParameterValue("Para_FulfilledStatus", GeneralManager.GetHandoverItemStatusFulfilled)
        cryRpt.SetParameterValue("Para_ItemDetailActiveStatus", GeneralManager.GetRequestItemDetailStatusActive)
        cryRpt.SetParameterValue("Para_ItemDetailPartialStatus", GeneralManager.GetRequestItemDetailStatusPartial)
        cryRpt.SetParameterValue("Para_NonPhysicalForm", GeneralManager.GetItemFormNonPhysical)
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

      Case "EMPLOYEESYSTEMLIST_REPORT"
        cryRpt.Load(objServer.MapPath("reports\EmployeeSystemListReport.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
        cryRpt.SetParameterValue("Para_EmployeeID", rLstParameters("para1"))
        cryRpt.SetParameterValue("Para_SystemCode", rLstParameters("para2"))
        cryRpt.SetParameterValue("Para_EmployeeName", rLstParameters("para3"))

      Case "EMPLOYEEINFO_REPORT"
        cryRpt.Load(objServer.MapPath("reports\EmployeeInfoReport.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
        cryRpt.SetParameterValue("Para_EmployeeID", rLstParameters("para1"))
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

        Dim objConnInfoSub As New ConnectionInfo

        With objConnInfoSub
          .ServerName = GeneralManager.GetDBServer
          .DatabaseName = GeneralManager.GetDBDatabase
          .UserID = GeneralManager.GetDBCRUserID
          .Password = GeneralManager.PasswordDecryption(GeneralManager.GetDBCRPassword)
          .IntegratedSecurity = False
        End With
        For Each subReport As ReportDocument In cryRpt.Subreports
          For Each crTable As Table In subReport.Database.Tables
            Dim crTableLoginInfo As TableLogOnInfo = crTable.LogOnInfo
            crTableLoginInfo = crTable.LogOnInfo
            crTableLoginInfo.ConnectionInfo = objConnInfoSub
            crTable.ApplyLogOnInfo(crTableLoginInfo)
          Next
        Next

      Case "REQUESTITEM_FORM"
        strRequestID = rLstParameters("para1")

        Dim objItemRequestStatus As RequestItem = Nothing
        objItemRequestStatus = RequestItemManager.GetRequestItem(strRequestID, objMessage)
        If objItemRequestStatus.Request_Category = GeneralManager.GetRequestBankToken Then
          'cryRpt.Load(objServer.MapPath("~\reports\ItemBankTokenRequestForm.rpt"))
          cryRpt.Load(objServer.MapPath("~\reports\ItemRequestForm.rpt"))
        Else
          cryRpt.Load(objServer.MapPath("~\reports\ItemRequestForm.rpt"))
        End If

        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
        cryRpt.SetParameterValue("Para_ActiveStatus", GeneralManager.GetRequestItemStatusActive)
        cryRpt.SetParameterValue("Para_InactiveStatus", GeneralManager.GetHandoverItemStatusInactive)
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
        cryRpt.SetParameterValue("Para_ExistingItemStatus", GeneralManager.GetRequestItemBankTokenStatusNoChange)
        cryRpt.SetParameterValue("Para_IssuedHandoverStatus", GeneralManager.GetHandoverItemDetailStatusIssued)

        cryRpt.SetParameterValue("Para_RequestSysNo", strRequestID)

        Dim strProvider As String = rLstParameters("para2")
        If strProvider = "ALL" Then
          strProvider = "'" & GeneralManager.GetItemProviderITCode & "'" & "," & "'" & GeneralManager.GetItemProviderHRCode & "'" & "," & "'" & GeneralManager.GetItemProviderCorporateSecretaryCode & "'"
        Else
          strProvider = "'" & strProvider & "'"
        End If
        cryRpt.SetParameterValue("Para_ItemProvider", strProvider)
        cryRpt.SetParameterValue("Para_ItemRequest", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage.ToLower(), " ", String.Empty) & GeneralManager.GetGlobalResourceObject("Report", "ItemRequest").ToUpper())

        Dim strHODApprovalBy As String = ""
        Dim strTopManagementApprovalBy As String = ""

        Dim strHODID As String = "-"
        Dim strHODName As String = "-"
        Dim strHODDate As String = "-"
        Dim strHODRemark As String = "-"
        Dim strTopManagementID As String = "-"
        Dim strTopManagementName As String = "-"
        Dim strTopManagementDate As String = "-"
        Dim strTopManagementRemark As String = "-"



        Dim strSpvName As String = ""

        If objItemRequestStatus.Request_By <> objItemRequestStatus.OnBehalf_By And objItemRequestStatus.OnBehalf_By <> "" Then
          Dim objRequestItemBy As User = UserManager.GetUser(objItemRequestStatus.Request_By, objMessage)
          If objRequestItemBy IsNot Nothing Then
            If (objItemRequestStatus.Request_By <> objItemRequestStatus.OnBehalf_By And objItemRequestStatus.OnBehalf_By <> "") Then
              strSpvName = objRequestItemBy.User_Name
            End If
          End If
        End If


        Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("Item", strRequestID, objMessage)
        Dim lstApprovalAction As List(Of Approval) = ApprovalManager.GetRequestActions(strRequestID, objMessage, "")
        Dim objApprovalAction As Approval
        Dim blnShowTopManagement As Boolean = False
        blnShowTopManagement = RequestItemManager.CheckRequiredTopManagementApproval(strRequestID, objMessage)
        For Each objApprovalAction In lstApprovalAction
          If objItemRequestStatus.Request_Status = GeneralManager.GetRequestStatusNew Or objItemRequestStatus.Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview Or objItemRequestStatus.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
            Exit For
          End If
          If objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
            If objApprovalAction.Next_Status = GeneralManager.GetRequestStatusPendingHandover And blnShowTopManagement = True Then
              strHODID = objApprovalAction.Action_By
              strHODName = objApprovalAction.Action_ByName
              strHODDate = objApprovalAction.Action_Date
              strHODRemark = objApprovalAction.Action_Remarks
              strTopManagementID = objApprovalAction.Action_By
              strTopManagementName = objApprovalAction.Action_ByName
              strTopManagementDate = objApprovalAction.Action_Date
              strTopManagementRemark = objApprovalAction.Action_Remarks
              Exit For
            Else
              strHODID = objApprovalAction.Action_By
              strHODName = objApprovalAction.Action_ByName
              strHODDate = objApprovalAction.Action_Date
              strHODRemark = objApprovalAction.Action_Remarks
              Exit For
            End If
          ElseIf (objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Or objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval) And strHODID = "-" Then
            strTopManagementID = objApprovalAction.Action_By
            strTopManagementName = objApprovalAction.Action_ByName
            strTopManagementDate = objApprovalAction.Action_Date
            strTopManagementRemark = objApprovalAction.Action_Remarks
          End If
        Next

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(objApproval.Emp_ID, objMessage)
        If objEmployee.HOD_ID = objItemRequestStatus.Request_By Then
          objEmployee = EmployeeManager.GetEmployee(objItemRequestStatus.Request_By, objMessage)
        End If
        strHODApprovalBy = objEmployee.HOD_Name
        If strHODID <> "-" Then
          If objEmployee.HOD_ID <> strHODID Then
            strHODName = objEmployee.HOD_Name & " (via " & strHODName & ")"
          End If
        End If

        Dim blnFound As Boolean = False
        Dim lstUser As List(Of User) = ApprovalManager.GetTopManagementApprovers(objMessage)

        If lstUser.Count > 0 Then
          For Each objUser In lstUser
            strTopManagementApprovalBy = lstUser(0).User_Name
          Next
        End If
        If strTopManagementID <> "-" And objItemRequestStatus.Request_Category <> GeneralManager.GetRequestCategoryBankToken Then
          If lstUser.Count > 0 Then
            For Each objUser In lstUser
              If objUser.User_ID = strTopManagementID Then
                blnFound = True
              End If
            Next
            If blnFound = False Then
              strTopManagementName = lstUser(0).User_Name & " (via " & strTopManagementName & ")"
            End If
          End If

        End If


        If objApproval.Status = GeneralManager.GetRequestStatusPendingHandover Or objApproval.Status = GeneralManager.GetRequestStatusCompleted Then
          If strHODName = "-" Then
            strHODName = "N.A."
            strHODDate = "N.A."
            strHODRemark = "N.A."
          End If
          If strTopManagementName = "-" Then
            strTopManagementName = "N.A."
            strTopManagementDate = "N.A."
            strTopManagementRemark = "N.A."
          End If
        End If

        If blnShowTopManagement = False And strTopManagementName = "-" Then
          strTopManagementName = "N.A."
          strTopManagementDate = "N.A."
          strTopManagementRemark = "N.A."
        End If

        cryRpt.SetParameterValue("Para_ApprovalStatus", objApproval.Status)
        cryRpt.SetParameterValue("Para_HODName", strHODName)
        cryRpt.SetParameterValue("Para_HODDate", strHODDate)
        cryRpt.SetParameterValue("Para_HODRemark", strHODRemark)
        cryRpt.SetParameterValue("Para_TopManagementName", strTopManagementName)
        cryRpt.SetParameterValue("Para_TopManagementDate", strTopManagementDate)
        cryRpt.SetParameterValue("Para_TopManagementRemark", strTopManagementRemark)


        Dim strApprovalInfo As String = "[nextline]"
        Dim lstFlow As List(Of Approval)
        If objItemRequestStatus.Request_Category = GeneralManager.GetRequestBankToken Then
          lstFlow = ApprovalManager.GetRequestStatusFlowWithDetails("ITEM_" & GeneralManager.GetRequestBankToken, strRequestID, GeneralManager.GetCultureCode)

        Else
          lstFlow = ApprovalManager.GetRequestStatusFlowWithDetails("ITEM", strRequestID, GeneralManager.GetCultureCode)

        End If

        Dim lstItemProvider As List(Of RequestItem) = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(strRequestID, objMessage)
        lstItemProvider = ItemProviderReviewManager.GetItemProviderList(strRequestID, GeneralManager.GetCultureCode, objMessage)

        Dim dtRequestStatus As DataTable = MasterManager.GetMasterListActive("SYSREQUESTSTATUSSEQUENCE").Tables(0)
        Dim strCategoryCode As String = IIf(objRequestItem.Request_Category = GeneralManager.GetRequestCategoryBankToken, "ITEM_B", "ITEM")

        For Each objFlow In lstFlow
          If objFlow.Status = GeneralManager.GetRequestStatusCompleted Then Continue For
          If objFlow.Status = GeneralManager.GetRequestStatusPendingHandover Then Continue For
          If objFlow.Status = GeneralManager.GetRequestStatusPendingItemProviderReview Then
            For Each objItemProvider In lstItemProvider
              If GeneralManager.GetCultureCode.ToLower() <> GeneralManager.GetENLanguage.ToLower() Then
                Select Case objItemProvider.ItemProvider_Code
                  Case GeneralManager.GetItemProviderITCode
                    strApprovalInfo = strApprovalInfo & "IT Review/"
                  Case GeneralManager.GetItemProviderHRCode
                    strApprovalInfo = strApprovalInfo & "Admin Review/"
                End Select
              End If
              strApprovalInfo = strApprovalInfo & objItemProvider.ItemProvider_Desc & " " & GeneralManager.GetGlobalResourceObject("Caption", "Review") & ""

              If objItemProvider.Provider_Review_By <> "" Then
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Status") & ": " & GeneralManager.GetGlobalResourceObject("Caption", "Review") & objItemProvider.Provider_Review_Status_Desc
              Else
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Status") & ": " & objFlow.Previous_Status
              End If
              strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "By") & ": " & IIf(objItemProvider.Provider_Review_By_Name = "", "-", objItemProvider.Provider_Review_By_Name)
              strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Date") & ": " & IIf(objItemProvider.Provider_Review_Date = "", "-", objItemProvider.Provider_Review_Date)

              If objItemProvider.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending Then
                '--- hide rejection remark by item provider
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Remarks") & ": - "
              Else
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Remarks") & ": " & IIf(objItemProvider.Provider_Comment = "", "-", objItemProvider.Provider_Comment)
              End If
              strApprovalInfo = strApprovalInfo & "[nextline][nextline]"
            Next
          Else
            If GeneralManager.GetCultureCode.ToLower() <> GeneralManager.GetENLanguage.ToLower() Then
              If dtRequestStatus IsNot Nothing Then strApprovalInfo = strApprovalInfo & (From row In dtRequestStatus.AsEnumerable() Where row.Field(Of String)("Code") = objFlow.Status And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage And row.Field(Of String)("Category") = strCategoryCode Select row.Field(Of String)("Description")).SingleOrDefault() & "/"
            End If
            strApprovalInfo = strApprovalInfo & objFlow.Status_Desc
            If objFlow.Status = GeneralManager.GetRequestStatusPendingHODApproval And strHODApprovalBy <> "" Then
              strApprovalInfo = strApprovalInfo & " (" & strHODApprovalBy & ")"
            ElseIf objFlow.Status = GeneralManager.GetRequestStatusPendingTopManagementApproval And strTopManagementApprovalBy <> "" Then
              strApprovalInfo = strApprovalInfo & " (" & strTopManagementApprovalBy & ")"
            End If
            ' strApprovalInfo = strApprovalInfo & "</u></b>"
            If objFlow.Action_By <> "" Then
              strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Status") & ": " & objFlow.Next_Status
            Else
              strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Status") & ": " & objFlow.Previous_Status
            End If
            If objFlow.Status = GeneralManager.GetRequestStatusPendingHODApproval Then
              strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "By") & ": " & strHODName
              strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Remarks") & ": " & objFlow.Action_Remarks
            ElseIf objFlow.Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Or objFlow.Status = GeneralManager.GetRequestStatusPendingCorpSecApproval Then
              strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "By") & ": " & strTopManagementName
              strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Remarks") & ": " & objFlow.Action_Remarks
              'ElseIf objFlow.Status = GeneralManager.GetRequestStatusNew And strSpvName <> "" And strSpvName <> objFlow.Action_ByName Then
              'strApprovalInfo = strApprovalInfo & "[nextline]" & "By: " & IIf(objFlow.Action_ByName = "", "-", strSpvName & "(via " & objFlow.Action_ByName & ")")
            Else
              strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "By") & ": " & IIf(objFlow.Action_ByName = "", "-", objFlow.Action_ByName)
            End If
            strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Date") & ": " & IIf(objFlow.Action_Date = "", "-", objFlow.Action_Date)
            strApprovalInfo = strApprovalInfo & "[nextline][nextline]"
            If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Then Exit For
          End If
        Next
        cryRpt.SetParameterValue("Para_ApprovalInfo", strApprovalInfo)

      Case "HANDOVERITEM_FORM"
        cryRpt.Load(objServer.MapPath("reports\ItemHandoverForm.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Para_HandoverSysNo", rLstParameters("para1"))
        cryRpt.SetParameterValue("Para_ItemCategoryCode_MPHONE", rLstParameters("para2"))
        cryRpt.SetParameterValue("Para_ItemProviderCode_CORSEC", rLstParameters("para3"))
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

      Case "PURCHASE_FORM"
        cryRpt.Load(objServer.MapPath("reports\PurchaseForm.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Para_HandoverSysNo", rLstParameters("para1"))
        cryRpt.SetParameterValue("Para_PreparedBy", objUser.User_Name)
        cryRpt.SetParameterValue("Para_VerifiedBy", "Kong Chong Hin") 'hardcode!
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

      Case "ISSUEDITEM_REPORT"
        cryRpt.Load(objServer.MapPath("reports\RptIssuedItem.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("inactive_status", rLstParameters("para1"))
        cryRpt.SetParameterValue("issued_status", rLstParameters("para2"))
        cryRpt.SetParameterValue("item_category", rLstParameters("para3"))
        cryRpt.SetParameterValue("item_code", rLstParameters("para4"))
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

      Case "USERSYSTEMACCESS_REPORT"
        'cryRpt.Load(objServer.MapPath("reports\RptUserSystemAccess.rpt"))
        cryRpt.Load(objServer.MapPath("reports\" & IIf(rLstParameters("Para_Group") = "1", "RptUserListBySystem.rpt", "RptUserListByEmployee.rpt")))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        'cryRpt.SetParameterValue("Para_application", rLstParameters("Para_application"))
        'cryRpt.SetParameterValue("Para_department", rLstParameters("Para_department"))
        'cryRpt.SetParameterValue("Para_emp_id", rLstParameters("Para_emp_id"))
        'cryRpt.SetParameterValue("Para_OrgStruct", rLstParameters("Para_OrgStruct"))
        cryRpt.SetParameterValue("Para_Current_User", GeneralManager.GetCurrentUserID)
        cryRpt.SetParameterValue("Para_DeptCode", rLstParameters("Para_department"))
        cryRpt.SetParameterValue("Para_EmpID", rLstParameters("Para_emp_id"))
        cryRpt.SetParameterValue("Para_OrgStructCode", rLstParameters("Para_OrgStruct"))
        cryRpt.SetParameterValue("Para_SystemCode", rLstParameters("Para_application"))

      Case "EXITCLEARANCEFORM"
        cryRpt.Load(objServer.MapPath("reports\EmployeeExitClearanceForm.rpt"))
        cryRpt.SetParameterValue("para_ecsysno", rLstParameters("para1"))
        cryRpt.SetParameterValue("Para_InActiveStatus", rLstParameters("stat"))
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

      Case "MOBILEPLAN_LIST"
        cryRpt.Load(objServer.MapPath("reports\MobilePlanList.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
        cryRpt.SetParameterValue("Para_MobilePlanIssued", GeneralManager.GetHandoverItemDetailStatusIssued)
        cryRpt.SetParameterValue("Para_MobilePlanActiveStatus", GeneralManager.GetHandoverItemStatusActive)
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

      Case "CARPARK_LIST"
        cryRpt.Load(objServer.MapPath("reports\CarParkList.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
        cryRpt.SetParameterValue("Para_HandoverStatusInactive", GeneralManager.GetHandoverItemStatusInactive)
        cryRpt.SetParameterValue("Para_StatusDamage", GeneralManager.GetHandoverItemDetailStatusDamaged)
        cryRpt.SetParameterValue("Para_StatusDisposed", GeneralManager.GetItemCarParkStatusDisposed)
        cryRpt.SetParameterValue("Para_StatusLost", GeneralManager.GetHandoverItemDetailStatusLost)
        cryRpt.SetParameterValue("Para_StatusReturned", GeneralManager.GetHandoverItemDetailStatusReturned)
        cryRpt.SetParameterValue("Para_ItemCarpark", GeneralManager.GetItemCarPark)
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

      Case "EXTNO_LIST"
        cryRpt.Load(objServer.MapPath("reports\TelephoneExtensionList.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
        cryRpt.SetParameterValue("Para_EmployeeActiveStatus", GeneralManager.GetStatusActive)
        cryRpt.SetParameterValue("Para_Ext", rLstParameters("ParaExt"))
        cryRpt.SetParameterValue("Para_DID", rLstParameters("ParaDID"))
        cryRpt.SetParameterValue("Para_TelpStatus", rLstParameters("ParaStatus"))
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

      Case "BANKTOKEN_REPORT"
        cryRpt.Load(objServer.MapPath("reports\RptBankToken.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Bank_Code", rLstParameters("Para_bank"))
        cryRpt.SetParameterValue("EntityGroup_Code", rLstParameters("Para_CompanyGroup"))
        cryRpt.SetParameterValue("Emp_ID", rLstParameters("Para_empid"))
        'cryRpt.SetParameterValue("Status", rLstParameters("Para_status"))
        cryRpt.SetParameterValue("Entity_Code", rLstParameters("Para_Company"))

      Case "REQUESTFULFILLMENT_FORM"
        cryRpt.Load(objServer.MapPath("reports\RequestFulfillmentForm.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Para_RequestSysNo", rLstParameters("ParaRequestSysNo"))
        cryRpt.SetParameterValue("Para_ItemCode", rLstParameters("ParaItemCode"))
        cryRpt.SetParameterValue("Para_ItemSysNo", IIf(String.IsNullOrEmpty(rLstParameters("ParaItemSysNo")), "", rLstParameters("ParaItemSysNo")))
        cryRpt.SetParameterValue("Para_ActionCode", GeneralManager.GetRequestItemStatusFulfilled)
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

      Case "APPROVALHISTORY_REPORT"
        cryRpt.Load(objServer.MapPath("reports\ApprovalHistoryReport.rpt"))
        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
        cryRpt.SetParameterValue("Para_EmpID", rLstParameters("Para_EmpID"))
        cryRpt.SetParameterValue("Para_UserID", rLstParameters("Para_ActionBy"))
        cryRpt.SetParameterValue("Para_RequestID", rLstParameters("Para_RequestID"))
        cryRpt.SetParameterValue("Para_RequestType", rLstParameters("Para_Type"))
        cryRpt.SetParameterValue("Para_DateFrom", rLstParameters("Para_DateFrom"))
        cryRpt.SetParameterValue("Para_DateTo", rLstParameters("Para_DateTo"))
        cryRpt.SetParameterValue("Para_SystemCode", rLstParameters("Para_SystemCode"))
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

      Case "EMPLOYEEITEM_REPORT"
        cryRpt.Load(objServer.MapPath("reports\RptEmployeeItem.rpt"))
        cryRpt.SetParameterValue("Company_Code", GeneralManager.GetCurrentCompanyCode)
        cryRpt.SetParameterValue("User_ID", objUser.User_ID)
        'cryRpt.SetParameterValue("User_Name", objUser.User_Name)
        cryRpt.SetParameterValue("Emp_ID", rLstParameters("Para_EmpID"))
        cryRpt.SetParameterValue("ItemCategory_Code", rLstParameters("Para_ItemCategory"))
        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

      Case Else

        'Dim dtsThis As DataTable = CType(HttpContext.Current.Session(rLstParameters("id")), DataTable)

        'If (dtsThis Is Nothing) Then
        '  '--- error message here
        '  Exit Sub
        'End If

        'ShowReport(dtsThis, rCryViewer, rCryRpt, rStrReportID)


    End Select

    'localization of report
    SetLocalizedReport(cryRpt)

    cryRpt.SetParameterValue("Para_ImageURL", "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("CrystalReportView.aspx", "") & "images/logo/report/" & GeneralManager.GetReportLogo)
    'cryRpt.SetDatabaseLogon(GeneralManager.GetDBCRUserID, GeneralManager.PasswordDecryption(GeneralManager.GetDBCRPassword), GeneralManager.GetDBServer, GeneralManager.GetDBDatabase)

    'configure db connection
    Dim objConnInfo As New ConnectionInfo
    Dim cryTableLogoninfo As New TableLogOnInfo
    Dim cryTables As Tables
    Dim cryTable As Table

    If rLstParameters.ContainsKey("t") Then
      Dim objConnInfoApp As New ConnectionInfo
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(rLstParameters("t"), objMessage)
      With objConnInfoApp
        .ServerName = objSystemAccess.Conn_ServerName
        .DatabaseName = objSystemAccess.Conn_DatabaseName
        .UserID = objSystemAccess.Conn_UserId
        .Password = objSystemAccess.Conn_Password
        .IntegratedSecurity = False
      End With
      Dim dbname As String = ""
      For Each subReport As ReportDocument In cryRpt.Subreports
        For Each crTable As Table In subReport.Database.Tables
          Dim crTableLoginInfo As TableLogOnInfo = crTable.LogOnInfo
          crTableLoginInfo = crTable.LogOnInfo
          crTableLoginInfo.ConnectionInfo = objConnInfoApp
          dbname = dbname & " " & objConnInfoApp.DatabaseName

          crTable.ApplyLogOnInfo(crTableLoginInfo)
        Next
      Next

    End If

    With objConnInfo
      .ServerName = GeneralManager.GetDBServer
      .DatabaseName = GeneralManager.GetDBDatabase
      .UserID = GeneralManager.GetDBCRUserID
      .Password = GeneralManager.PasswordDecryption(GeneralManager.GetDBCRPassword)
      .IntegratedSecurity = False
    End With

    cryTables = cryRpt.Database.Tables
    For Each cryTable In cryTables
      cryTableLogoninfo = cryTable.LogOnInfo
      cryTableLogoninfo.ConnectionInfo = objConnInfo
      cryTable.ApplyLogOnInfo(cryTableLogoninfo)
    Next



    Dim strID As String = "Report_" & Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
    If rStrReportID = "HISTORY_REPORT" Then
      strID = "System_Access_History_" & Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
    ElseIf rStrReportID = "CLEARANCE_REPORT" Then
      strID = "Employee_Access_Rights_Clearance_Report_" & Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
    ElseIf rStrReportID.Contains("_APPROVALFORM") = True Then
      strID = "ApprovalForm_" & rLstParameters("para1") & "_" & Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
    End If


    If Not rCryViewer Is Nothing Then
      rCryViewer.EnableDatabaseLogonPrompt = False
      rCryViewer.EnableDrillDown = False
      rCryViewer.ReportSource = cryRpt
      rCryViewer.ID = strID

      Return cryRpt
    ElseIf strRequestID <> "" Then
      Try
        'save into Request_Form
        Dim objApproval As Approval = New Approval()
        objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode()
        objApproval.Request_ID = strRequestID
        objApproval.Content_Type = "application/pdf"
        objApproval.File_Name = strID & ".pdf"

        Dim strTemp As String = Path.GetTempFileName() & ".pdf"
        cryRpt.ExportToDisk(ExportFormatType.PortableDocFormat, strTemp)
        If File.Exists(strTemp) Then
          objApproval.File_Content = File.ReadAllBytes(strTemp)
          ApprovalManager.InsertOrUpdateRequestForm(objApproval)
          File.Delete(strTemp)
        End If

        cryRpt.Close()

      Catch ex As Exception

      End Try
    End If

    Return Nothing
  End Function

  Public Shared Sub SaveSystemClearanceForm(ByVal rStrRequestID As String, ByVal rStrSystemCodeUserIDList As String, ByVal rStrEffectiveDate As String, ByVal rStrEmpID As String, ByVal rStrEmpName As String)
    Dim lstParam As Dictionary(Of String, String) = New Dictionary(Of String, String)()
    lstParam.Add("para2", rStrSystemCodeUserIDList)
    lstParam.Add("para3", rStrEffectiveDate)
    lstParam.Add("para4", rStrEmpID)
    lstParam.Add("para5", rStrEmpName)
    lstParam.Add("Request_ID", rStrRequestID)

    ReportManager.GenerateReport(Nothing, "CLEARANCE_REPORT", lstParam, Nothing)
  End Sub

  Public Shared Sub SaveSystemApprovalForm(ByVal rObjSystemAccess As SystemAccess, ByVal rStrReportID As String, ByVal rStrRequestID As String, ByVal rStrEmpID As String, ByVal rStrUserID As String)
    Dim objPrevRequest As SystemAccess = SystemAccessManager.GetPreviousRequest(rObjSystemAccess.System_Code, rStrEmpID, "", Nothing)

    Dim lstParam As Dictionary(Of String, String) = New Dictionary(Of String, String)()
    lstParam.Add("para1", rStrUserID)
    lstParam.Add("para2", rStrRequestID)
    If objPrevRequest Is Nothing Then
      lstParam.Add("para3", "")
    Else
      lstParam.Add("para3", objPrevRequest.Request_ID)
    End If
    lstParam.Add("t", rObjSystemAccess.System_Code)
    lstParam.Add("para4", rStrEmpID)

    ReportManager.GenerateReport(Nothing, rStrReportID, lstParam, Nothing)
  End Sub

  Public Shared Sub SaveSystemApprovalForm(ByVal rStrSystemCode As String, ByVal rStrReportID As String, ByVal rStrEmpID As String, ByVal rStrUserID As String)
    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(rStrSystemCode, Nothing)
    Dim objRequest As SystemAccess = SystemAccessManager.GetLastRequest(rStrSystemCode, rStrEmpID, "", "", Nothing)

    If Not IsNothing(objSystemAccess) And Not IsNothing(objRequest) Then
      SaveSystemApprovalForm(objSystemAccess, rStrReportID, objRequest.Request_ID, rStrEmpID, rStrUserID)
    End If
  End Sub

  Public Shared Sub SaveItemApprovalForm(ByVal rStrRequestSysNo As String)
    Dim lstParam As Dictionary(Of String, String) = New Dictionary(Of String, String)()

    lstParam.Add("para1", rStrRequestSysNo)
    lstParam.Add("para2", "ALL")

    ReportManager.GenerateReport(Nothing, "REQUESTITEM_FORM", lstParam, Nothing)
  End Sub

  Private Shared Sub SetLocalizedReport(ByVal mainRpt As ReportDocument)

    'all labels in main report
    SetLocalizedCaption(mainRpt)

    'subreports
    For Each subReport As ReportDocument In mainRpt.Subreports
      SetLocalizedCaption(subReport)
    Next

  End Sub

  Private Shared Sub SetLocalizedCaption(ByVal cryRpt As ReportDocument)
    Dim enumerator As IEnumerator = cryRpt.ReportDefinition.ReportObjects.GetEnumerator()
    enumerator.Reset()
    While enumerator.MoveNext
      If TypeOf enumerator.Current Is TextObject Then
        Dim txtObj As TextObject = CType(enumerator.Current, TextObject)
        If Not txtObj.Name.ToLower().StartsWith("text") Then
          txtObj.Text = GeneralManager.GetGlobalResourceObject("Report", txtObj.Name).Replace("<br>", Environment.NewLine)
        End If
      End If
    End While

  End Sub

  Public Shared Function GetReportFile(ByVal rStrName As String, ByVal rStrID As String, ByVal rLstParameters As Dictionary(Of String, String)) As Approval
    Dim strID As String = rStrName & "_Form_" & Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
    Dim cryRpt As ReportDocument = New ReportDocument()

    Try
      Dim objApproval As Approval = New Approval()
      objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode()
      objApproval.Request_ID = ""
      objApproval.Content_Type = "application/pdf"
      objApproval.File_Name = strID & ".pdf"

      Dim strTemp As String = Path.GetTempFileName() & ".pdf"
      cryRpt = ReportManager.GenerateReport(New CrystalReportViewer(), rStrID, rLstParameters, Nothing)
      cryRpt.ExportToDisk(ExportFormatType.PortableDocFormat, strTemp)
      If File.Exists(strTemp) Then
        objApproval.File_Content = File.ReadAllBytes(strTemp)
        File.Delete(strTemp)
      End If

      cryRpt.Close()
      Return objApproval
    Catch ex As Exception

    End Try
    Return Nothing
  End Function

End Class
