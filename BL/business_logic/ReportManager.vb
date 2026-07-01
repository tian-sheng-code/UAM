Imports Microsoft.VisualBasic
Imports CrystalDecisions.Shared
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data
Imports CrystalDecisions.Web
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Web
Imports System.Data.SqlClient

Public Class ReportManager

    Public Shared Function GenerateReport(ByVal rCryViewer As CrystalReportViewer, ByVal rStrReportID As String, ByVal rLstParameters As Dictionary(Of String, String), ByRef objMessage As MessageObject, Optional ByVal rObjRequest As HttpRequest = Nothing, Optional ByVal rStrRecepient As String = "") As ReportDocument
        Dim struserID As String
        Dim strRequestID As String = ""

        Dim subConnstr = ""

        Dim cryRpt As ReportDocument = New ReportDocument()
        If rLstParameters Is Nothing Then rLstParameters = New Dictionary(Of String, String)()



        'add all parameter into dictionary
        If Not rObjRequest Is Nothing Then
            For Each strKey As String In rObjRequest.QueryString.AllKeys
                rLstParameters.Add(strKey, rObjRequest.QueryString(strKey))
            Next
        End If

        If Not rLstParameters.Keys.Contains("ConnString") Then
            rLstParameters.Add("ConnString", GeneralManager.GetConnectionString)
        End If

        Dim strConnString As String = rLstParameters("ConnString")
        Dim objStringBuilder As SqlConnectionStringBuilder = New SqlConnectionStringBuilder(strConnString)

        Dim objConnInfoSub As New ConnectionInfo


        struserID = GeneralManager.GetCurrentUserID
        struserID = IIf(String.IsNullOrEmpty(struserID), GeneralManager.GetSystemDesc, struserID)
        Dim objUser As User = UserManager.GetUser(struserID, strConnString, objMessage)
        Dim strInfoTemp As String = ""

        If HttpContext.Current Is Nothing Then
            Select Case rStrReportID.ToUpper
                Case "IFUND_APPROVALFORM", "ACMS_APPROVALFORM", "CFS_APPROVALFORM", "CMS_APPROVALFORM",
          "EXTERNAL_APPROVALFORM", "FPS_APPROVALFORM", "HDP_APPROVALFORM", "HDPT_APPROVALFORM",
          "ICP_APPROVALFORM", "RCS_APPROVALFORM", "RMI_APPROVALFORM", "STANDARD_APPROVALFORM",
          "ICTS_APPROVALFORM", "EPS_APPROVALFORM", "NCTS_APPROVALFORM",
          "STANDARD2_APPROVALFORM", "STANDARD2_APPROVALFORMADDITIONAL", "UM_APPROVALFORM",
          "CORPPASS_APPROVALFORM", "SHAREPOINT_APPROVALFORM", "STANDARD3_APPROVALFORM", "EMS_APPROVALFORM", "EIR_APPROVALFORM"


                    Dim objRequest As SystemAccess = SystemAccessManager.GetRequest(strRequestID, strConnString, objMessage)

                    If rStrReportID.ToUpper = "STANDARD_APPROVALFORM" Then
                        Dim bolDeploymentInstanceAccess As Boolean = False
                        bolDeploymentInstanceAccess = StandardUserDB.CheckOptionalColumnExists(objRequest.System_Code, "User_Head", "DeploymentInstanceAccess", objMessage)
                        If bolDeploymentInstanceAccess Then
                            rStrReportID = rStrReportID + "APPENDIX"
                        End If
                    ElseIf rStrReportID.ToUpper = "STANDARD2_APPROVALFORM" Then

                        Dim objOptionalField As Standard2
                        objOptionalField = Standard2Manager.GetOptionalFieldStatus(objRequest.System_Code, objMessage)
                        If objOptionalField.AccessSeller_Option_Exists = True Then
                            rStrReportID = rStrReportID + "ADDITIONAL"
                        End If
                    ElseIf rStrReportID.ToUpper = "EMS_APPROVALFORM" Then

                        GenerateReport_E1System(rCryViewer, rStrReportID, rLstParameters, objMessage, rObjRequest, rStrRecepient)
                        Return Nothing

                    ElseIf rStrReportID.ToUpper = "EIR_APPROVALFORM" Then

                        GenerateReport_eIRSystem(rCryViewer, rStrReportID, rLstParameters, objMessage, rObjRequest, rStrRecepient)
                        Return Nothing

                    ElseIf rStrReportID.ToUpper = "STANDARD3_APPROVALFORM" Then
                        Dim objOptionalField As Standard3
                        objOptionalField = Standard3Manager.GetOptionalFieldStatus(objRequest.System_Code, objMessage)
                        If objOptionalField.User_AssetGroup_Exists = True And objOptionalField.User_CompGroup_Exists = True Then
                            rStrReportID = rStrReportID + "ASSETCOMP"
                        ElseIf objOptionalField.User_AssetCategory_Exists = True And objOptionalField.User_Location_Exists = True Then
                            rStrReportID = rStrReportID + "CATLOC"
                        ElseIf objOptionalField.User_ItemGroup_Exists = True And objOptionalField.User_Company_Exists = True Then
                            rStrReportID = rStrReportID + "ITEMCOMP"
                        ElseIf objOptionalField.User_AssetCategory_Exists = True And objOptionalField.User_Location_Exists = False Then
                            rStrReportID = rStrReportID + "ASSETCOMP2"

                        ElseIf objOptionalField.User_ItemGroup_Exists = True Then
                            rStrReportID = rStrReportID + "ITEM"
                        End If
                    End If




                    Try
                        cryRpt.Load(GeneralManager.GetUAMAppPath() & "reports\" & rStrReportID.Replace("_", "") & ".rpt")
                        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                        cryRpt.SetParameterValue("Para_UserName", GeneralManager.GetSystemDesc)
                        cryRpt.SetParameterValue("Para_UserID", rLstParameters("para1"))
                        cryRpt.SetParameterValue("Para_RequestID", rLstParameters("para2"))
                        cryRpt.SetParameterValue("Para_OldRequestID", rLstParameters("para3"))
                        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
                        If rLstParameters.ContainsKey("Remark") And rStrReportID = "UM_APPROVALFORM" Then cryRpt.SetParameterValue("Para_Remark", rLstParameters("Remark"))
                        strRequestID = rLstParameters("para2")
                    Catch ex As Exception
                        objMessage.MsgBody = rStrReportID
                        objMessage.MsgType = "cryRpt.Load|HttpContext.Current Nothing"
                        objMessage.MsgCode = ex.ToString()
                        Return Nothing
                    End Try


                    Dim strHODID As String = "-"
                    Dim strHODName As String = "-"
                    Dim strHODDate As String = "-"
                    Dim strHODRemark As String = "-"
                    Dim strAccAppID As String = "-"
                    Dim strAccAppName As String = "-"
                    Dim strAccApptDate As String = "-"
                    Dim strAccAppRemark As String = "-"
                    Dim strTopManagementID As String = "-"
                    Dim strTopManagementName As String = "-"
                    Dim strTopManagementDate As String = "-"
                    Dim strTopManagementRemark As String = "-"

                    Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("System", strRequestID, strConnString, objMessage)
                    Dim dictApproval As Dictionary(Of String, String) = SystemAccessManager.GetApprovalInfo(objRequest, objApproval, objMessage, strConnString)
                    If dictApproval IsNot Nothing Then
                        dictApproval.TryGetValue("HODID", strHODID)
                        dictApproval.TryGetValue("HODName", strHODName)
                        dictApproval.TryGetValue("HODDate", strHODDate)
                        dictApproval.TryGetValue("HODRemark", strHODRemark)
                        dictApproval.TryGetValue("AccAppID", strTopManagementID)
                        dictApproval.TryGetValue("AccAppName", strTopManagementName)
                        dictApproval.TryGetValue("AccAppDate", strTopManagementDate)
                        dictApproval.TryGetValue("AccAppRemark", strTopManagementRemark)
                        dictApproval.TryGetValue("TopManagementID", strTopManagementID)
                        dictApproval.TryGetValue("TopManagementName", strTopManagementName)
                        dictApproval.TryGetValue("TopManagementDate", strTopManagementDate)
                        dictApproval.TryGetValue("TopManagementRemark", strTopManagementRemark)
                    End If
                    cryRpt.SetParameterValue("Para_ApprovalStatus", objApproval.Status)
                    cryRpt.SetParameterValue("Para_HODName", strHODName)
                    cryRpt.SetParameterValue("Para_HODDate", strHODDate)
                    cryRpt.SetParameterValue("Para_HODRemark", strHODRemark)
                    cryRpt.SetParameterValue("Para_Approver1Name", strTopManagementName)
                    cryRpt.SetParameterValue("Para_Approver1Date", strTopManagementDate)
                    cryRpt.SetParameterValue("Para_Approver1Remark", strTopManagementRemark)
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
                    strInfoTemp = ""
                    strInfoTemp = GetSystemApprovalInfo(strRequestID, strConnString, objMessage)
                    cryRpt.SetParameterValue("Para_ApprovalInfo", strInfoTemp)



            End Select

            Try
                'localization of report
                SetLocalizedReport(cryRpt)

                cryRpt.SetParameterValue("Para_ImageURL", GeneralManager.GetUAMAppPath() & "images/logo/report/" & GeneralManager.GetReportLogo)

            Catch ex As Exception
                objMessage.MsgBody = rStrReportID
                objMessage.MsgType = "SetLocalizedReport|HttpContext.Current Nothing"
                objMessage.MsgCode = ex.ToString()
                Return Nothing
            End Try


        Else
            Dim objServer As HttpServerUtility = HttpContext.Current.Server
            Select Case rStrReportID.ToUpper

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

                Case "IFUND_APPROVALFORM", "ACMS_APPROVALFORM", "CFS_APPROVALFORM", "CMS_APPROVALFORM",
          "EXTERNAL_APPROVALFORM", "FPS_APPROVALFORM", "HDP_APPROVALFORM", "HDPT_APPROVALFORM",
          "ICP_APPROVALFORM", "RCS_APPROVALFORM", "RMI_APPROVALFORM", "STANDARD_APPROVALFORM",
          "ICTS_APPROVALFORM", "EPS_APPROVALFORM", "NCTS_APPROVALFORM",
          "STANDARD2_APPROVALFORM", "STANDARD2_APPROVALFORMADDITIONAL", "UM_APPROVALFORM",
          "CORPPASS_APPROVALFORM", "SHAREPOINT_APPROVALFORM", "STANDARD3_APPROVALFORM", "EMS_APPROVALFORM", "EIR_APPROVALFORM"

                    strRequestID = rLstParameters("para2")
                    Dim objRequest As SystemAccess = SystemAccessManager.GetRequest(strRequestID, objMessage)



                    If rStrReportID.ToUpper = "STANDARD_APPROVALFORM" Then
                        Dim bolDeploymentInstanceAccess As Boolean = False
                        bolDeploymentInstanceAccess = StandardUserDB.CheckOptionalColumnExists(objRequest.System_Code, "User_Head", "DeploymentInstanceAccess", objMessage)
                        If bolDeploymentInstanceAccess Then
                            rStrReportID = rStrReportID + "APPENDIX"
                        End If
                    ElseIf rStrReportID.ToUpper = "STANDARD2_APPROVALFORM" Then

                        Dim objOptionalField As Standard2
                        objOptionalField = Standard2Manager.GetOptionalFieldStatus(objRequest.System_Code, objMessage)
                        If objOptionalField.AccessSeller_Option_Exists = True Then
                            rStrReportID = rStrReportID + "ADDITIONAL"
                        End If
                    ElseIf rStrReportID.ToUpper = "EMS_APPROVALFORM" Then

                        GenerateReport_E1System(rCryViewer, rStrReportID, rLstParameters, objMessage, rObjRequest, rStrRecepient)
                        Return Nothing
                    ElseIf rStrReportID.ToUpper = "EIR_APPROVALFORM" Then

                        GenerateReport_eIRSystem(rCryViewer, rStrReportID, rLstParameters, objMessage, rObjRequest, rStrRecepient)
                        Return Nothing


                    ElseIf rStrReportID.ToUpper = "STANDARD3_APPROVALFORM" Then
                        Dim objOptionalField As Standard3
                        objOptionalField = Standard3Manager.GetOptionalFieldStatus(objRequest.System_Code, objMessage)
                        If objOptionalField.User_AssetGroup_Exists = True And objOptionalField.User_CompGroup_Exists = True Then
                            rStrReportID = rStrReportID + "ASSETCOMP"
                        ElseIf objOptionalField.User_AssetCategory_Exists = True And objOptionalField.User_Location_Exists = True Then
                            rStrReportID = rStrReportID + "CATLOC"
                        ElseIf objOptionalField.User_ItemGroup_Exists = True And objOptionalField.User_Company_Exists = True Then
                            rStrReportID = rStrReportID + "ITEMCOMP"
                        ElseIf objOptionalField.User_AssetCategory_Exists = True And objOptionalField.User_Location_Exists = False Then
                            rStrReportID = rStrReportID + "ASSETCOMP2"

                        ElseIf objOptionalField.User_ItemGroup_Exists = True Then
                            rStrReportID = rStrReportID + "ITEM"
                        End If

                    End If

                    objMessage.MsgBody = rStrReportID

                    Try
                        cryRpt.Load(objServer.MapPath("~\reports\" & rStrReportID.Replace("_", "") & ".rpt"))
                        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                        cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
                        cryRpt.SetParameterValue("Para_UserID", rLstParameters("para1"))
                        cryRpt.SetParameterValue("Para_RequestID", rLstParameters("para2"))
                        cryRpt.SetParameterValue("Para_OldRequestID", rLstParameters("para3"))
                        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
                        If rLstParameters.ContainsKey("Remark") And rStrReportID = "UM_APPROVALFORM" Then cryRpt.SetParameterValue("Para_Remark", rLstParameters("Remark"))

                    Catch ex As Exception
                        objMessage.MsgBody = rStrReportID
                        objMessage.MsgType = "cryRpt.Load|HttpContext.Current"
                        objMessage.MsgCode = ex.ToString()
                        Return Nothing
                    End Try




                    'Dim strHODApprovalBy As String = ""
                    'Dim strTopManagementApprovalBy As String = ""
                    Dim strHODID As String = "-"
                    Dim strHODName As String = "-"
                    Dim strHODDate As String = "-"
                    Dim strHODRemark As String = "-"
                    Dim strAccAppID As String = "-"
                    Dim strAccAppName As String = "-"
                    Dim strAccAppDate As String = "-"
                    Dim strAccAppRemark As String = "-"
                    Dim strTopManagementID As String = "-"
                    Dim strTopManagementName As String = "-"
                    Dim strTopManagementDate As String = "-"
                    Dim strTopManagementRemark As String = "-"

                    Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("System", strRequestID, objMessage)
                    Dim dictApproval As Dictionary(Of String, String) = SystemAccessManager.GetApprovalInfo(objRequest, objApproval, objMessage)
                    If dictApproval IsNot Nothing Then
                        dictApproval.TryGetValue("HODID", strHODID)
                        dictApproval.TryGetValue("HODName", strHODName)
                        dictApproval.TryGetValue("HODDate", strHODDate)
                        dictApproval.TryGetValue("HODRemark", strHODRemark)
                        dictApproval.TryGetValue("AccAppID", strAccAppID)
                        dictApproval.TryGetValue("AccAppName", strAccAppName)
                        dictApproval.TryGetValue("AccAppDate", strAccAppDate)
                        dictApproval.TryGetValue("AccAppRemark", strAccAppRemark)
                        dictApproval.TryGetValue("TopManagementID", strTopManagementID)
                        dictApproval.TryGetValue("TopManagementName", strTopManagementName)
                        dictApproval.TryGetValue("TopManagementDate", strTopManagementDate)
                        dictApproval.TryGetValue("TopManagementRemark", strTopManagementRemark)
                    End If
                    'Dim lstApprovalAction As List(Of Approval) = ApprovalManager.GetRequestActions(strRequestID, objMessage, "")
                    'Dim objApprovalAction As Approval
                    'For Each objApprovalAction In lstApprovalAction
                    '  If objRequest.Request_Status = GeneralManager.GetRequestStatusNew Or objRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                    '    Exit For
                    '  End If
                    '  If objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                    '    If objApprovalAction.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
                    '      strHODID = objApprovalAction.Action_By
                    '      strHODName = objApprovalAction.Action_ByName
                    '      strHODDate = objApprovalAction.Action_Date
                    '      strHODRemark = objApprovalAction.Action_Remarks
                    '      strTopManagementID = objApprovalAction.Action_By
                    '      strTopManagementName = objApprovalAction.Action_ByName
                    '      strTopManagementDate = objApprovalAction.Action_Date
                    '      strTopManagementRemark = objApprovalAction.Action_Remarks
                    '      Exit For
                    '    Else
                    '      strHODID = objApprovalAction.Action_By
                    '      strHODName = objApprovalAction.Action_ByName
                    '      strHODDate = objApprovalAction.Action_Date
                    '      strHODRemark = objApprovalAction.Action_Remarks
                    '      Exit For
                    '    End If
                    '  ElseIf objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval And strHODID = "-" Then
                    '    strTopManagementID = objApprovalAction.Action_By
                    '    strTopManagementName = objApprovalAction.Action_ByName
                    '    strTopManagementDate = objApprovalAction.Action_Date
                    '    strTopManagementRemark = objApprovalAction.Action_Remarks
                    '  End If
                    'Next

                    cryRpt.SetParameterValue("Para_ApprovalStatus", objApproval.Status)
                    cryRpt.SetParameterValue("Para_HODName", strHODName)
                    cryRpt.SetParameterValue("Para_HODDate", strHODDate)
                    cryRpt.SetParameterValue("Para_HODRemark", strHODRemark)
                    cryRpt.SetParameterValue("Para_Approver1Name", strTopManagementName)
                    cryRpt.SetParameterValue("Para_Approver1Date", strTopManagementDate)
                    cryRpt.SetParameterValue("Para_Approver1Remark", strTopManagementRemark)
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
                    strInfoTemp = ""
                    strInfoTemp = GetSystemApprovalInfo(strRequestID, strConnString, objMessage)
                    cryRpt.SetParameterValue("Para_ApprovalInfo", strInfoTemp)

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
                    cryRpt.SetParameterValue("Para_AccessCardLabel", GeneralManager.GetBuildingAccessCardLabel & GeneralManager.GetGlobalResourceObject("Report", "AccessCard"))

                    With objConnInfoSub
                        .ServerName = objStringBuilder.DataSource
                        .DatabaseName = objStringBuilder.InitialCatalog
                        .UserID = objStringBuilder.UserID
                        .Password = GeneralManager.GetDBPassword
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

                Case "EMPLOYEELIST_REPORT"
                    cryRpt.Load(objServer.MapPath("reports\EmployeeListReport.rpt"))
                    cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
                    cryRpt.SetParameterValue("Para_EmpID", rLstParameters("Para_EmployeeID"))
                    cryRpt.SetParameterValue("Para_EmpName", rLstParameters("Para_EmployeeName"))
                    cryRpt.SetParameterValue("Para_PseudoID", rLstParameters("Para_PseudoID"))
                    cryRpt.SetParameterValue("Para_OrgStruct_ShortName", rLstParameters("Para_OrgStructShortName"))
                    cryRpt.SetParameterValue("Para_Status", rLstParameters("Para_Status"))
                    cryRpt.SetParameterValue("Para_ReportingTo", rLstParameters("Para_ReportingToID"))
                    cryRpt.SetParameterValue("Para_HODID", rLstParameters("Para_HODID"))
                    cryRpt.SetParameterValue("Para_JoinedDate_From", IIf(String.IsNullOrEmpty(rLstParameters("Para_JoinedDateFrom")), "1-Jan-1990", rLstParameters("Para_JoinedDateFrom")))
                    cryRpt.SetParameterValue("Para_JoinedDate_To", IIf(String.IsNullOrEmpty(rLstParameters("Para_JoinedDateTo")), "31-Dec-2099", rLstParameters("Para_JoinedDateTo")))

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

                    Dim strHODID As String = "-"
                    Dim strHODName As String = "-"
                    Dim strHODDate As String = "-"
                    Dim strHODRemark As String = "-"
                    Dim strTopManagementID As String = "-"
                    Dim strTopManagementName As String = "-"
                    Dim strTopManagementDate As String = "-"
                    Dim strTopManagementRemark As String = "-"

                    Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("Item", strRequestID, objMessage)
                    Dim dictApproval As Dictionary(Of String, String) = RequestItemManager.GetApprovalInfo(objItemRequestStatus, objApproval, objMessage)
                    If dictApproval IsNot Nothing Then
                        dictApproval.TryGetValue("HODID", strHODID)
                        dictApproval.TryGetValue("HODName", strHODName)
                        dictApproval.TryGetValue("HODDate", strHODDate)
                        dictApproval.TryGetValue("HODRemark", strHODRemark)
                        dictApproval.TryGetValue("TopManagementID", strTopManagementID)
                        dictApproval.TryGetValue("TopManagementName", strTopManagementName)
                        dictApproval.TryGetValue("TopManagementDate", strTopManagementDate)
                        dictApproval.TryGetValue("TopManagementRemark", strTopManagementRemark)
                    End If
                    cryRpt.SetParameterValue("Para_ApprovalStatus", objApproval.Status)
                    cryRpt.SetParameterValue("Para_HODName", strHODName)
                    cryRpt.SetParameterValue("Para_HODDate", strHODDate)
                    cryRpt.SetParameterValue("Para_HODRemark", strHODRemark)
                    cryRpt.SetParameterValue("Para_TopManagementName", strTopManagementName)
                    cryRpt.SetParameterValue("Para_TopManagementDate", strTopManagementDate)
                    cryRpt.SetParameterValue("Para_TopManagementRemark", strTopManagementRemark)
                    cryRpt.SetParameterValue("Para_ApprovalInfo", GetItemApprovalInfo(strRequestID, objMessage))

                Case "HANDOVERITEM_FORM"
                    cryRpt.Load(objServer.MapPath("reports\ItemHandoverForm.rpt"))
                    strRequestID = rLstParameters("RequestSysNo")


                    Dim objRequest As RequestItem
                    objRequest = RequestItemManager.GetRequestItem(strRequestID, objMessage)

                    'Dim strHODApprovalBy As String = ""
                    'Dim strTopManagementApprovalBy As String = ""
                    Dim strHODID As String = "-"
                    Dim strHODName As String = "-"
                    Dim strHODDate As String = "-"
                    Dim strHODRemark As String = "-"
                    Dim strAccAppID As String = "-"
                    Dim strAccAppName As String = "-"
                    Dim strAccAppDate As String = "-"
                    Dim strAccAppRemark As String = "-"
                    Dim strTopManagementID As String = "-"
                    Dim strTopManagementName As String = "-"
                    Dim strTopManagementDate As String = "-"
                    Dim strTopManagementRemark As String = "-"

                    Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("Item", strRequestID, objMessage)
                    Dim dictApproval As Dictionary(Of String, String) = RequestItemManager.GetApprovalInfo(objRequest, objApproval, objMessage)
                    If dictApproval IsNot Nothing Then
                        dictApproval.TryGetValue("HODID", strHODID)
                        dictApproval.TryGetValue("HODName", strHODName)
                        dictApproval.TryGetValue("HODDate", strHODDate)
                        dictApproval.TryGetValue("HODRemark", strHODRemark)
                        dictApproval.TryGetValue("AccAppID", strAccAppID)
                        dictApproval.TryGetValue("AccAppName", strAccAppName)
                        dictApproval.TryGetValue("AccAppDate", strAccAppDate)
                        dictApproval.TryGetValue("AccAppRemark", strAccAppRemark)
                        dictApproval.TryGetValue("TopManagementID", strTopManagementID)
                        dictApproval.TryGetValue("TopManagementName", strTopManagementName)
                        dictApproval.TryGetValue("TopManagementDate", strTopManagementDate)
                        dictApproval.TryGetValue("TopManagementRemark", strTopManagementRemark)
                    End If
                    strInfoTemp = ""
                    cryRpt.SetParameterValue("Para_ApprovalInfo", GetItemApprovalInfo(strRequestID, objMessage))

                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_HandoverSysNo", rLstParameters("para1"))
                    cryRpt.SetParameterValue("Para_ItemCategoryCode_MPHONE", rLstParameters("para2"))
                    cryRpt.SetParameterValue("Para_ItemProviderCode_CORSEC", rLstParameters("para3"))
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

                Case "PURCHASE_FORM"
                    Dim strRptPath As String = ""
                    Dim blnCallerPopup As Boolean = False
                    If rLstParameters.ContainsKey("Popup") Then
                        '---need to change directory from popup dir
                        blnCallerPopup = True
                        strRptPath = objServer.MapPath("..\reports\PurchaseForm.rpt")
                    Else
                        strRptPath = objServer.MapPath("reports\PurchaseForm.rpt")
                    End If
                    cryRpt.Load(strRptPath)
                    strRequestID = rLstParameters("RequestSysNo")

                    Dim strItemStatus As String = String.Empty
                    'Dim strPRApprovalInfo As String = ""
                    Dim strHandoverSysNo As String = rLstParameters("para1")
                    '--- get item reviewer
                    Dim strVerifiedBy As String = String.Empty
                    Dim strPreparedBy As String = objUser.User_Name
                    Dim strProcCustID As String = String.Empty
                    Dim strJSONItemList As String = String.Empty
                    Dim lstItemStatus As New List(Of String)

                    If blnCallerPopup Then
                        lstItemStatus = {GeneralManager.GetHandoverItemDetailStatusPendingPRReview, GeneralManager.GetHandoverItemDetailStatusPendingPRApproval, GeneralManager.GetHandoverItemDetailStatusProcessing}.ToList()
                    Else
                        lstItemStatus = {GeneralManager.GetHandoverItemDetailStatusPurchasing}.ToList()
                    End If

                    Dim objHandover As HandoverItem = HandoverItemManager.GetHandoverItem(strHandoverSysNo, objMessage, strRequestID)
                    If objHandover IsNot Nothing Then
                        objHandover.HandoverItem_Detail = HandoverItemManager.GetHandoverItemDetails(strHandoverSysNo, strRequestID, objMessage, "")
                        strProcCustID = GeneralManager.GetProcCustomerID(objHandover.Employee_ID)
                        If Not String.IsNullOrEmpty(strProcCustID) Then
                            strJSONItemList = objHandover.ConvertToJSON(lstItemStatus)
                            Dim objPreparer As User = PRManager.GetITItemProvider(objHandover, objMessage)
                            Dim objReviewer As User = PRManager.GetITItemReviewer(objHandover, objMessage)
                            If objPreparer IsNot Nothing Then strPreparedBy = objPreparer.User_Name
                            If objReviewer IsNot Nothing Then strVerifiedBy = objReviewer.User_Name
                        Else
                            Dim objITReviewer As User = ItemProviderReviewManager.GetItemReviewer(GeneralManager.GetItemProviderITCode, objHandover.Request_SysNo)
                            If objITReviewer IsNot Nothing Then strVerifiedBy = objITReviewer.User_Name
                        End If
                    End If

                    If Not String.IsNullOrEmpty(strProcCustID) Then
                        If blnCallerPopup Then
                            strItemStatus = "'" & GeneralManager.GetHandoverItemDetailStatusPendingPRReview & "','" & GeneralManager.GetHandoverItemDetailStatusPendingPRApproval & "'"
                        Else
                            strItemStatus = "'" & GeneralManager.GetHandoverItemDetailStatusPurchasing & "'"
                        End If
                    Else
                        strItemStatus = "'" & GeneralManager.GetHandoverItemDetailStatusPurchasing & "'"
                    End If

                    cryRpt.SetParameterValue("Para_ApprovalInfo", GetItemApprovalInfo(strRequestID, objMessage))
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_HandoverSysNo", strHandoverSysNo)
                    cryRpt.SetParameterValue("Para_PreparedBy", strPreparedBy)
                    cryRpt.SetParameterValue("Para_VerifiedBy", strVerifiedBy)
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
                    cryRpt.SetParameterValue("Para_PurchaseRequestFormFormat", GeneralManager.GetPurchaseRequestFormFormat)
                    cryRpt.SetParameterValue("Para_ItemDetailStatus", strItemStatus)
                    cryRpt.SetParameterValue("Para_ProcCustID", strProcCustID)
                    cryRpt.SetParameterValue("Para_ItemList", strJSONItemList)
                    cryRpt.SetParameterValue("Para_RequestSubmitActionCode", GeneralManager.GetApprovalActionRequestSubmitted)

                Case "ISSUEDITEM_REPORT"
                    cryRpt.Load(objServer.MapPath("reports\RptIssuedItem.rpt"))
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("inactive_status", rLstParameters("para1"))
                    cryRpt.SetParameterValue("issued_status", rLstParameters("para2"))
                    cryRpt.SetParameterValue("item_category", rLstParameters("para3"))
                    cryRpt.SetParameterValue("item_code", String.Join(",", (From i In rLstParameters("para4").Split(",") Select "'" & i & "'").ToList()))
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

                Case "DISPOSALITEM_REPORT"
                    cryRpt.Load(objServer.MapPath("reports\RptDisposalItem.rpt"))
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_item_desc", "%" & rLstParameters("para1") + "%")
                    cryRpt.SetParameterValue("Para_disposal_source", String.Join(",", (From i In rLstParameters("para2").Split(",") Select "'" & i & "'").ToList()))
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
                    cryRpt.SetParameterValue("Para_CurrentUserID", GeneralManager.GetCurrentUserID)
                    cryRpt.SetParameterValue("Para_disposal_code", GeneralManager.GetItemMobilePhoneStatusDisposed)
                    cryRpt.SetParameterValue("Para_termination_code", GeneralManager.GetItemMobilePlanStatusTeminated)
                    cryRpt.SetParameterValue("Para_MPhone_code", GeneralManager.GetItemMobilePhone)
                    cryRpt.SetParameterValue("Para_MPlan_code", GeneralManager.GetItemMobilePlan)
                    cryRpt.SetParameterValue("Para_CCard_code", GeneralManager.GetItemCorporateCard)
                    cryRpt.SetParameterValue("Para_CarPark_code", GeneralManager.GetItemCarPark)

                Case "USERSYSTEMACCESS_REPORT"
                    'cryRpt.Load(objServer.MapPath("reports\RptUserSystemAccess.rpt"))
                    cryRpt.Load(objServer.MapPath("reports\" & IIf(rLstParameters("Para_Group") = "1", "RptUserListBySystem.rpt", "RptUserListByEmployee.rpt")))
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    'cryRpt.SetParameterValue("Para_application", rLstParameters("Para_application"))
                    'cryRpt.SetParameterValue("Para_department", rLstParameters("Para_department"))
                    'cryRpt.SetParameterValue("Para_emp_id", rLstParameters("Para_emp_id"))
                    'cryRpt.SetParameterValue("Para_OrgStruct", rLstParameters("Para_OrgStruct"))
                    cryRpt.SetParameterValue("Para_Current_User", struserID)
                    cryRpt.SetParameterValue("Para_DeptCode", rLstParameters("Para_department"))
                    cryRpt.SetParameterValue("Para_EmpID", rLstParameters("Para_emp_id"))
                    cryRpt.SetParameterValue("Para_OrgStructCode", rLstParameters("Para_OrgStruct"))
                    cryRpt.SetParameterValue("Para_SystemCode", rLstParameters("Para_application"))
                    Dim blnAdminGroup As Boolean = (From obj In UserManager.GetUserGroups(GeneralManager.GetCurrentUserID, objMessage, "") Where obj.Group_Code = GeneralManager.GetGroupAllModules Or obj.Group_Code = GeneralManager.GetGroupLimitedAdmin Or obj.Group_Code = GeneralManager.GetGroupADMIN).Any()
                    cryRpt.SetParameterValue("Para_Status", IIf(blnAdminGroup, rLstParameters("Para_Status"), GeneralManager.GetStatusActive))
                    cryRpt.SetParameterValue("Para_AdminGroup", IIf(blnAdminGroup, 1, 0))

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
                    cryRpt.SetParameterValue("Emp_ID", IIf(String.IsNullOrEmpty(rLstParameters("Para_empid")), "", rLstParameters("Para_empid")))
                    'cryRpt.SetParameterValue("Status", rLstParameters("Para_status"))
                    cryRpt.SetParameterValue("Entity_Code", IIf(String.IsNullOrEmpty(rLstParameters("Para_Company")), "", rLstParameters("Para_Company")))

                Case "EMPLOYEE_BANKTOKEN_REPORT"
                    cryRpt.Load(objServer.MapPath("reports\RptEmployeeBankToken.rpt"))
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_BankCode", rLstParameters("Para_bank"))
                    cryRpt.SetParameterValue("Para_EntityGroupCode", rLstParameters("Para_CompanyGroup"))
                    cryRpt.SetParameterValue("Para_EmpID", IIf(String.IsNullOrEmpty(rLstParameters("Para_empid")), "", rLstParameters("Para_empid")))
                    cryRpt.SetParameterValue("Para_UserID", objUser.User_ID)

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

                Case "LOSTDAMAGED_REPORT"
                    cryRpt.Load(objServer.MapPath("reports\RptLostDamagedItem.rpt"))
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
                    cryRpt.SetParameterValue("Para_CurrentUserID", objUser.User_ID)
                    cryRpt.SetParameterValue("Para_EmpID", rLstParameters("Para_EmpID"))
                    cryRpt.SetParameterValue("Para_EmpName", rLstParameters("Para_EmpName"))
                    cryRpt.SetParameterValue("Para_ItemDesc", rLstParameters("Para_ItemDesc"))
                    cryRpt.SetParameterValue("Para_ReportStatus", rLstParameters("Para_ReportStatus"))
                    cryRpt.SetParameterValue("Para_ItemStatus", rLstParameters("Para_ItemStatus"))
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

                Case Else

                    'Dim dtsThis As DataTable = CType(HttpContext.Current.Session(rLstParameters("id")), DataTable)

                    'If (dtsThis Is Nothing) Then
                    '  '--- error message here
                    '  Exit Sub
                    'End If

                    'ShowReport(dtsThis, rCryViewer, rCryRpt, rStrReportID)


            End Select

            Try
                'localization of report
                SetLocalizedReport(cryRpt)

                cryRpt.SetParameterValue("Para_ImageURL", "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("CrystalReportView.aspx", "") & "images/logo/report/" & GeneralManager.GetReportLogo)
                'cryRpt.SetDatabaseLogon(GeneralManager.GetDBCRUserID, GeneralManager.PasswordDecryption(GeneralManager.GetDBCRPassword), GeneralManager.GetDBServer, GeneralManager.GetDBDatabase)


            Catch ex As Exception
                objMessage.MsgBody = rStrReportID
                objMessage.MsgType = "SetLocalizedReport|HttpContext.Current"
                objMessage.MsgCode = ex.ToString()
                Return Nothing
            End Try

        End If

        'configure db connection
        Dim objConnInfo As New ConnectionInfo
        Dim cryTableLogoninfo As TableLogOnInfo
        'Dim cryTableLogoninfo As New TableLogOnInfo

        Dim cryTable As Table



        If rLstParameters.ContainsKey("t") Then
            Dim objConnInfoApp As New ConnectionInfo
            Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(rLstParameters("t"), strConnString, objMessage)


            With objConnInfoApp
                .ServerName = objSystemAccess.Conn_ServerName
                .DatabaseName = objSystemAccess.Conn_DatabaseName
                .UserID = objSystemAccess.Conn_UserId
                .Password = objSystemAccess.Conn_Password
                .IntegratedSecurity = False
            End With


            'GeneralManager.SendActualEmail(objSystemAccess.Conn_ServerName + "|" + objSystemAccess.Conn_DatabaseName + "|" + objSystemAccess.Conn_UserId + "|" + objSystemAccess.Conn_Password, "vincentwh.law@icofgroup.com")
            Dim dbname As String = ""
            For Each subReport As ReportDocument In cryRpt.Subreports

                For Each crTable As Table In subReport.Database.Tables

                    Dim crTableLoginInfo As TableLogOnInfo = crTable.LogOnInfo
                    crTableLoginInfo = crTable.LogOnInfo
                    crTableLoginInfo.ConnectionInfo = objConnInfoApp
                    dbname = dbname & " " & objConnInfoApp.DatabaseName

                    Try
                        crTable.ApplyLogOnInfo(crTableLoginInfo)
                        If Not (crTable.TestConnectivity()) Then
                            objMessage.MsgBody = rStrReportID
                            objMessage.MsgType = "SubReportApplyLogOnInfo"
                            objMessage.MsgCode = "TestConnectivity2 Failed|" + crTable.LogOnInfo.ReportName + "|" + crTable.LogOnInfo.TableName + "|" + crTable.LogOnInfo.ConnectionInfo.ServerName + "|" + crTable.LogOnInfo.ConnectionInfo.DatabaseName + "|" + crTable.LogOnInfo.ConnectionInfo.UserID + "|" + crTable.LogOnInfo.ConnectionInfo.Password

                            Return Nothing
                        Else
                            subConnstr = subConnstr + "TestConnectivity2 OK|" + crTable.LogOnInfo.ReportName + "|" + crTable.LogOnInfo.TableName + "|" + crTable.LogOnInfo.ConnectionInfo.ServerName + "|" + crTable.LogOnInfo.ConnectionInfo.DatabaseName + "|" + crTable.LogOnInfo.ConnectionInfo.UserID + "|" + crTable.LogOnInfo.ConnectionInfo.Password
                        End If


                    Catch ex As Exception
                        objMessage.MsgBody = rStrReportID
                        objMessage.MsgType = "SubReportApplyLogOnInfo|" + crTable.LogOnInfo.ReportName + "|" + crTable.LogOnInfo.TableName + "|" + crTable.LogOnInfo.ConnectionInfo.ServerName + "|" + crTable.LogOnInfo.ConnectionInfo.DatabaseName + "|" + crTable.LogOnInfo.ConnectionInfo.UserID + "|" + crTable.LogOnInfo.ConnectionInfo.Password
                        objMessage.MsgCode = ex.ToString()
                        Return Nothing
                    End Try


                Next
            Next

        End If


        objConnInfo.ServerName = objStringBuilder.DataSource
        objConnInfo.DatabaseName = objStringBuilder.InitialCatalog
        objConnInfo.UserID = objStringBuilder.UserID
        objConnInfo.Password = GeneralManager.GetDBPassword
        objConnInfo.AllowCustomConnection = False
        objConnInfo.IntegratedSecurity = False




        'With objConnInfo
        '    .ServerName = objStringBuilder.DataSource
        '    .DatabaseName = objStringBuilder.InitialCatalog
        '    .UserID = objStringBuilder.UserID
        '    .Password = GeneralManager.GetDBPassword
        '    .IntegratedSecurity = False
        'End With

        Dim connstring = "connstring: " & objStringBuilder.DataSource & "^" & objStringBuilder.InitialCatalog & "^" & objStringBuilder.UserID & "^" & GeneralManager.GetDBPassword & "|"

        'cryTables = cryRpt.Database.Tables

        For Each cryTable In cryRpt.Database.Tables

            'cryTableLogoninfo = cryTable.LogOnInfo
            'cryTableLogoninfo.ConnectionInfo = objConnInfo

            cryTable.LogOnInfo.ConnectionInfo = objConnInfo
            cryTableLogoninfo = cryTable.LogOnInfo
            cryTableLogoninfo.ReportName = cryRpt.Name
            cryTableLogoninfo.TableName = cryTable.Name


            Try



                cryTable.ApplyLogOnInfo(cryTableLogoninfo)

                If Not (cryTable.TestConnectivity()) Then
                    objMessage.MsgBody = rStrReportID
                    objMessage.MsgType = "SubReportApplyLogOnInfo"
                    objMessage.MsgCode = "TestConnectivity Failed|" + cryTable.LogOnInfo.ReportName + "|" + cryTable.Name + "|" + cryTable.LogOnInfo.ConnectionInfo.ServerName + "|" + cryTable.LogOnInfo.ConnectionInfo.DatabaseName + "|" + cryTable.LogOnInfo.ConnectionInfo.UserID + "|" + cryTable.LogOnInfo.ConnectionInfo.Password + connstring



                    'Return Nothing
                Else
                    subConnstr = subConnstr + "TestConnectivity OK|" + cryTable.LogOnInfo.ReportName + "|" + cryTable.Name + "|" + cryTable.LogOnInfo.ConnectionInfo.ServerName + "|" + cryTable.LogOnInfo.ConnectionInfo.DatabaseName + "|" + cryTable.LogOnInfo.ConnectionInfo.UserID + "|" + cryTable.LogOnInfo.ConnectionInfo.Password
                End If
            Catch ex As Exception
                objMessage.MsgBody = rStrReportID
                objMessage.MsgType = "SubReportApplyLogOnInfo|" + cryTable.LogOnInfo.ReportName + "|" + cryTable.LogOnInfo.TableName + "|" + cryTable.LogOnInfo.ConnectionInfo.ServerName + "|" + cryTable.LogOnInfo.ConnectionInfo.DatabaseName + "|" + cryTable.LogOnInfo.ConnectionInfo.UserID + "|" + cryTable.LogOnInfo.ConnectionInfo.Password
                objMessage.MsgCode = ex.ToString()
                Return Nothing
            End Try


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

                    If String.IsNullOrEmpty(rStrRecepient) Then
                        ApprovalManager.InsertOrUpdateRequestForm(objApproval, strConnString)
                    Else
                        GeneralManager.sentEmail_direct(rStrRecepient, "UAM Test Report", "", objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type)
                    End If



                    File.Delete(strTemp)
                End If

            Catch ex As Exception
                objMessage.MsgBody = rStrReportID
                objMessage.MsgType = "save into Request_Form"
                objMessage.MsgCode = ex.ToString()
                Return Nothing
            Finally
                cryRpt.Close()
            End Try

        ElseIf Not String.IsNullOrEmpty(rStrRecepient) Then

            Try
                'save into Request_Form
                Dim objApproval As Approval = New Approval()
                objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode()
                objApproval.Request_ID = ""
                objApproval.Content_Type = "application/pdf"
                objApproval.File_Name = strID & ".pdf"

                Dim strTemp As String = Path.GetTempFileName() & ".pdf"
                cryRpt.ExportToDisk(ExportFormatType.PortableDocFormat, strTemp)

                If File.Exists(strTemp) Then
                    objApproval.File_Content = File.ReadAllBytes(strTemp)

                    GeneralManager.sentEmail_direct(rStrRecepient, "UAM Test Report", "", objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type)
                    File.Delete(strTemp)
                End If

            Catch ex As Exception
                objMessage.MsgBody = rStrReportID
                objMessage.MsgType = objMessage.MsgType + "|" + "save into Request_Form"
                objMessage.MsgCode = objMessage.MsgCode + "|" + ex.ToString()
                Return Nothing
            Finally
                cryRpt.Close()
            End Try

        End If

        objMessage.MsgBody = rStrReportID
        objMessage.MsgType = objMessage.MsgType + "|" + "Success"
        objMessage.MsgCode = objMessage.MsgCode + "|" + "Success " + subConnstr

        Return Nothing
    End Function



    Public Shared Function GenerateReport_E1System(ByVal rCryViewer As CrystalReportViewer, ByVal rStrReportID As String, ByVal rLstParameters As Dictionary(Of String, String), ByRef objMessage As MessageObject, Optional ByVal rObjRequest As HttpRequest = Nothing, Optional ByVal rStrRecepient As String = "") As ReportDocument
        Dim struserID As String
        Dim strRequestID As String = rLstParameters("para2")

        Dim subConnstr = ""

        Dim cryRpt As ReportDocument = New ReportDocument()
        If rLstParameters Is Nothing Then rLstParameters = New Dictionary(Of String, String)()



        'add all parameter into dictionary
        If Not rObjRequest Is Nothing Then
            For Each strKey As String In rObjRequest.QueryString.AllKeys
                rLstParameters.Add(strKey, rObjRequest.QueryString(strKey))
            Next
        End If

        If Not rLstParameters.Keys.Contains("ConnString") Then
            rLstParameters.Add("ConnString", GeneralManager.GetConnectionString)
        End If

        Dim strConnString As String = rLstParameters("ConnString")
        Dim objStringBuilder As SqlConnectionStringBuilder = New SqlConnectionStringBuilder(strConnString)

        Dim objConnInfoSub As New ConnectionInfo


        struserID = GeneralManager.GetCurrentUserID
        struserID = IIf(String.IsNullOrEmpty(struserID), GeneralManager.GetSystemDesc, struserID)
        Dim objUser As User = UserManager.GetUser(struserID, strConnString, objMessage)





        If HttpContext.Current Is Nothing Then

            cryRpt.Load(GeneralManager.GetUAMAppPath() & "reports\E1SystemApprovalForm.rpt")

        Else
            Dim objServer As HttpServerUtility = HttpContext.Current.Server

            Dim url = objServer.MapPath("~\reports\E1SystemApprovalForm.rpt")
            Dim url2 = objServer.MapPath("~\reports\E1SystemApprovalForm.rpt")

            Try
                url = url.Replace("\popup_page", "")
                url = url.Replace("\Webs\", "\Web\")
                url = url.Replace("UserAccessManagements\", "UserAccessManagement\")
                url = url.Replace("handler\", "")
                url = url.Replace("api\employee\", "")

                cryRpt.Load(url)
            Catch ex As Exception

                GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Err: GenerateReport_E1System (cryRpt.Load): " + strRequestID + url2 + "|" + url + "|" + ex.ToString())

                Try
                    cryRpt.Load("D:\WebApps\UserAccessManagement\reports\E1SystemApprovalForm.rpt")
                Catch ex2 As Exception
                    GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Err: GenerateReport_E1System_2 (cryRpt.Load): " + strRequestID + url2 + "|" + url + "|" + ex.ToString())
                End Try

            End Try

        End If

        Try
            'localization of report
            SetLocalizedReport(cryRpt)

        Catch ex As Exception
            objMessage.MsgBody = rStrReportID
            objMessage.MsgType = "SetLocalizedReport|HttpContext.Current"
            objMessage.MsgCode = ex.ToString()

            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Err: GenerateReport_E1System (SetLocalizedReport): " + strRequestID + ex.ToString())

            Return Nothing
        End Try

        Dim strInfoTemp As String = ""





        'Dim ds1 As New DataSet
        'Dim ds2 As New DataSet
        'ds1 = SystemAccessManager.GetRequestHead_Rpt(strRequestID)

        'ds2 = EMSManager.GetUserReport(ds1.Tables(0)(0)("System_Code").ToString(), ds1.Tables(0)(0)("Emp_ID").ToString(), New MessageObject())
        'ds2.Tables("dt_Request_Head").Merge(ds1.Tables(0))
        'cryRpt.SetDataSource(ds2)


        Dim ds1 As New DataSet
        Dim ds2 As New DataSet

        ds1 = SystemAccessManager.GetRequestHead_Rpt(strRequestID)

        Dim dsRequest_HeadTemp As New Request_Head
        dsRequest_HeadTemp.dt_Request_Head.Merge(ds1.Tables(0))

        ds2 = EMSDB.GetUserReport(dsRequest_HeadTemp, ds1.Tables(0)(0)("System_Code").ToString(), ds1.Tables(0)(0)("Emp_ID").ToString(), New MessageObject())

        cryRpt.SetDataSource(ds2)

        If (ds2.Tables("Dept").Rows.Count <= 0) Then
            cryRpt.SetParameterValue("Para_DisplaySubRpt_Dept", "N")
        Else
            cryRpt.SetParameterValue("Para_DisplaySubRpt_Dept", "Y")
        End If

        If (ds2.Tables("AuthorisationCodeIndividualRoles").Rows.Count <= 0) Then
            cryRpt.SetParameterValue("Para_DisplaySubRpt_Authorisation", "N")
        Else
            cryRpt.SetParameterValue("Para_DisplaySubRpt_Authorisation", "Y")
        End If

        If (ds2.Tables("AuthoriserCodeIndividualRoles").Rows.Count <= 0) Then
            cryRpt.SetParameterValue("Para_DisplaySubRpt_Authoriser", "N")
        Else
            cryRpt.SetParameterValue("Para_DisplaySubRpt_Authoriser", "Y")
        End If



        Dim rObjMessage = New MessageObject()
        Dim rtn As New APIResp(Of ApplicationLabelText)
        rtn = EMSManager.GetApplicationLabelText(ds2.Tables("dt_Request_Head")(0)("System_Code").ToString(), rObjMessage)


        strInfoTemp = ""
        strInfoTemp = GetSystemApprovalInfo(strRequestID, strConnString, objMessage)
        cryRpt.SetParameterValue("Para_ApprovalInfo", strInfoTemp)
        If Not (rtn Is Nothing) Then
            cryRpt.SetParameterValue("Para_AuthorisationCodeLabel", IIf(rtn.dataSet(0).AuthorisationCodeLabelText = Nothing, "", rtn.dataSet(0).AuthorisationCodeLabelText))
            cryRpt.SetParameterValue("Para_AuthoriserCodeLabel", IIf(rtn.dataSet(0).AuthoriserCodeLabelText = Nothing, "", rtn.dataSet(0).AuthoriserCodeLabelText))
        End If


        Dim strID = "ApprovalForm_" & rLstParameters("para1") & "_" & Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)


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

                    If String.IsNullOrEmpty(rStrRecepient) Then
                        ApprovalManager.InsertOrUpdateRequestForm(objApproval, strConnString)
                    Else
                        GeneralManager.sentEmail_direct(rStrRecepient, "UAM Test Report", "", objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type)
                    End If

                    File.Delete(strTemp)
                End If

            Catch ex As Exception
                objMessage.MsgBody = rStrReportID
                objMessage.MsgType = "save into Request_Form"
                objMessage.MsgCode = ex.ToString()

                GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Err: GenerateReport_E1System (save into Request_Form): " + strRequestID + ex.ToString())

                Return Nothing
            Finally
                cryRpt.Close()
            End Try

        ElseIf Not String.IsNullOrEmpty(rStrRecepient) Then

            Try
                'save into Request_Form
                Dim objApproval As Approval = New Approval()
                objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode()
                objApproval.Request_ID = ""
                objApproval.Content_Type = "application/pdf"
                objApproval.File_Name = strID & ".pdf"

                Dim strTemp As String = Path.GetTempFileName() & ".pdf"
                cryRpt.ExportToDisk(ExportFormatType.PortableDocFormat, strTemp)

                If File.Exists(strTemp) Then
                    objApproval.File_Content = File.ReadAllBytes(strTemp)

                    GeneralManager.sentEmail_direct(rStrRecepient, "UAM Test Report", "", objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type)

                    File.Delete(strTemp)
                End If

            Catch ex As Exception
                objMessage.MsgBody = rStrReportID
                objMessage.MsgType = objMessage.MsgType + "|" + "save into Request_Form"
                objMessage.MsgCode = objMessage.MsgCode + "|" + ex.ToString()
                Return Nothing
            Finally
                cryRpt.Close()
            End Try

        End If

        objMessage.MsgBody = rStrReportID
        objMessage.MsgType = objMessage.MsgType + "|" + "Success"
        objMessage.MsgCode = objMessage.MsgCode + "|" + "Success " + subConnstr

        Return Nothing
    End Function

    Public Shared Function GenerateReport_eIRSystem(ByVal rCryViewer As CrystalReportViewer, ByVal rStrReportID As String, ByVal rLstParameters As Dictionary(Of String, String), ByRef objMessage As MessageObject, Optional ByVal rObjRequest As HttpRequest = Nothing, Optional ByVal rStrRecepient As String = "") As ReportDocument
        Dim struserID As String
        Dim strRequestID As String = rLstParameters("para2")

        Dim subConnstr = ""

        Dim cryRpt As ReportDocument = New ReportDocument()
        If rLstParameters Is Nothing Then rLstParameters = New Dictionary(Of String, String)()



        'add all parameter into dictionary
        If Not rObjRequest Is Nothing Then
            For Each strKey As String In rObjRequest.QueryString.AllKeys
                rLstParameters.Add(strKey, rObjRequest.QueryString(strKey))
            Next
        End If

        If Not rLstParameters.Keys.Contains("ConnString") Then
            rLstParameters.Add("ConnString", GeneralManager.GetConnectionString)
        End If

        Dim strConnString As String = rLstParameters("ConnString")
        Dim objStringBuilder As SqlConnectionStringBuilder = New SqlConnectionStringBuilder(strConnString)

        Dim objConnInfoSub As New ConnectionInfo


        struserID = GeneralManager.GetCurrentUserID
        struserID = IIf(String.IsNullOrEmpty(struserID), GeneralManager.GetSystemDesc, struserID)
        Dim objUser As User = UserManager.GetUser(struserID, strConnString, objMessage)





        If HttpContext.Current Is Nothing Then

            cryRpt.Load(GeneralManager.GetUAMAppPath() & "reports\eIRSystemApprovalForm.rpt")

        Else
            Dim objServer As HttpServerUtility = HttpContext.Current.Server

            Dim url = objServer.MapPath("~\reports\eIRSystemApprovalForm.rpt")
            Dim url2 = objServer.MapPath("~\reports\eIRSystemApprovalForm.rpt")


            Try


                url = url.Replace("\popup_page", "")
                url = url.Replace("\Webs\", "\Web\")
                url = url.Replace("UserAccessManagements\", "UserAccessManagement\")
                url = url.Replace("handler\", "")
                url = url.Replace("api\employee\", "")

                cryRpt.Load(url)
            Catch ex As Exception

                GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Err: GenerateReport_E1System (cryRpt.Load): " + strRequestID + url2 + "|" + url + "|" + ex.ToString())

                Try
                    cryRpt.Load("D:\WebApps\UserAccessManagement\reports\eIRSystemApprovalForm.rpt")
                Catch ex2 As Exception
                    GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Err: GenerateReport_E1System_2 (cryRpt.Load): " + strRequestID + url2 + "|" + url + "|" + ex.ToString())
                End Try

            End Try

        End If

        Try
            'localization of report
            SetLocalizedReport(cryRpt)

        Catch ex As Exception
            objMessage.MsgBody = rStrReportID
            objMessage.MsgType = "SetLocalizedReport|HttpContext.Current"
            objMessage.MsgCode = ex.ToString()

            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Err: GenerateReport_E1System (SetLocalizedReport): " + strRequestID + ex.ToString())

            Return Nothing
        End Try

        Dim strInfoTemp As String = ""


        Dim ds1 As New DataSet
        Dim ds2 As New DataSet

        ds1 = SystemAccessManager.GetRequestHead_Rpt(strRequestID)

        Dim dsRequest_HeadTemp As New eIRRequest_Head
        dsRequest_HeadTemp.dt_Request_Head.Merge(ds1.Tables(0))

        ds2 = eIRDB.GetUserReport(dsRequest_HeadTemp, ds1.Tables(0)(0)("System_Code").ToString(), ds1.Tables(0)(0)("Emp_ID").ToString(), New MessageObject())

        cryRpt.SetDataSource(ds2)

        strInfoTemp = ""
        strInfoTemp = GetSystemApprovalInfo(strRequestID, strConnString, objMessage)
        cryRpt.SetParameterValue("Para_ApprovalInfo", strInfoTemp)


        Dim strID = "ApprovalForm_" & rLstParameters("para1") & "_" & Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)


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

                    If String.IsNullOrEmpty(rStrRecepient) Then
                        ApprovalManager.InsertOrUpdateRequestForm(objApproval, strConnString)
                    Else
                        GeneralManager.sentEmail_direct(rStrRecepient, "UAM Test Report", "", objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type)
                    End If

                    File.Delete(strTemp)
                End If

            Catch ex As Exception
                objMessage.MsgBody = rStrReportID
                objMessage.MsgType = "save into Request_Form"
                objMessage.MsgCode = ex.ToString()

                GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Err: GenerateReport_E1System (save into Request_Form): " + strRequestID + ex.ToString())

                Return Nothing
            Finally
                cryRpt.Close()
            End Try

        ElseIf Not String.IsNullOrEmpty(rStrRecepient) Then

            Try
                'save into Request_Form
                Dim objApproval As Approval = New Approval()
                objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode()
                objApproval.Request_ID = ""
                objApproval.Content_Type = "application/pdf"
                objApproval.File_Name = strID & ".pdf"

                Dim strTemp As String = Path.GetTempFileName() & ".pdf"
                cryRpt.ExportToDisk(ExportFormatType.PortableDocFormat, strTemp)

                If File.Exists(strTemp) Then
                    objApproval.File_Content = File.ReadAllBytes(strTemp)
                    GeneralManager.sentEmail_direct(rStrRecepient, "UAM Test Report", "", objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type)
                    File.Delete(strTemp)
                End If

            Catch ex As Exception
                objMessage.MsgBody = rStrReportID
                objMessage.MsgType = objMessage.MsgType + "|" + "save into Request_Form"
                objMessage.MsgCode = objMessage.MsgCode + "|" + ex.ToString()
                Return Nothing
            Finally
                cryRpt.Close()
            End Try

        End If

        objMessage.MsgBody = rStrReportID
        objMessage.MsgType = objMessage.MsgType + "|" + "Success"
        objMessage.MsgCode = objMessage.MsgCode + "|" + "Success " + subConnstr

        Return Nothing
    End Function


    Public Shared Sub SaveSystemClearanceForm(ByVal rStrRequestID As String, ByVal rStrSystemCodeUserIDList As String, ByVal rStrEffectiveDate As String, ByVal rStrEmpID As String, ByVal rStrEmpName As String)
        Dim lstParam As Dictionary(Of String, String) = New Dictionary(Of String, String)()
        lstParam.Add("para2", rStrSystemCodeUserIDList)
        lstParam.Add("para3", rStrEffectiveDate)
        lstParam.Add("para4", rStrEmpID)
        lstParam.Add("para5", rStrEmpName)
        lstParam.Add("Request_ID", rStrRequestID)
        lstParam.Add("ConnString", GeneralManager.GetConnectionString)

        ReportManager.GenerateReport(Nothing, "CLEARANCE_REPORT", lstParam, Nothing)
    End Sub

    Public Shared Sub SaveSystemApprovalForm(ByVal rObjSystemAccess As SystemAccess, ByVal rStrReportID As String, ByVal rStrRequestID As String, ByVal rStrEmpID As String, ByVal rStrUserID As String, Optional ByVal rStrConnString As String = "")

        Dim strConnString As String = IIf(rStrConnString = "", GeneralManager.GetConnectionString, rStrConnString)
        Dim objPrevRequest As SystemAccess = SystemAccessManager.GetPreviousRequest(rObjSystemAccess.System_Code, rStrEmpID, "", strConnString, Nothing)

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
        lstParam.Add("ConnString", strConnString)
        lstParam.Add("Remark", rObjSystemAccess.Remark)

        Dim rObjMessage As New MessageObject
        ReportManager.GenerateReport(Nothing, rStrReportID, lstParam, rObjMessage, Nothing)
    End Sub

    Public Shared Sub SaveSystemApprovalForm_Manual(ByVal rObjSystemAccess As SystemAccess, ByVal rStrReportID As String, ByVal rStrRequestID As String, ByVal rStrEmpID As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrConnString As String = "", Optional ByVal rStrRecepient As String = "")

        Dim strConnString As String = IIf(rStrConnString = "", GeneralManager.GetConnectionString, rStrConnString)
        Dim objPrevRequest As SystemAccess = SystemAccessManager.GetPreviousRequest(rObjSystemAccess.System_Code, rStrEmpID, "", strConnString, Nothing)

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
        lstParam.Add("ConnString", strConnString)
        lstParam.Add("Remark", rObjSystemAccess.Remark)


        ReportManager.GenerateReport(Nothing, rStrReportID, lstParam, rObjMessage, Nothing, rStrRecepient)
    End Sub

    Public Shared Sub SaveSystemApprovalForm(ByVal rStrSystemCode As String, ByVal rStrReportID As String, ByVal rStrEmpID As String, ByVal rStrUserID As String, Optional ByVal rStrConnString As String = "")
        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(rStrSystemCode, Nothing)
        Dim objRequest As SystemAccess = SystemAccessManager.GetLastRequest(rStrSystemCode, rStrEmpID, "", "", Nothing)
        Dim strConnString As String = IIf(rStrConnString = "", GeneralManager.GetConnectionString, rStrConnString)

        If Not IsNothing(objSystemAccess) And Not IsNothing(objRequest) Then
            SaveSystemApprovalForm(objSystemAccess, rStrReportID, objRequest.Request_ID, rStrEmpID, rStrUserID, strConnString)
        End If
    End Sub

    Public Shared Sub SaveItemApprovalForm(ByVal rStrRequestSysNo As String)
        Dim lstParam As Dictionary(Of String, String) = New Dictionary(Of String, String)()

        lstParam.Add("para1", rStrRequestSysNo)
        lstParam.Add("para2", "ALL")
        lstParam.Add("ConnString", GeneralManager.GetConnectionString)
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

    Public Shared Function getSystemApprovalForm_byte(ByVal rStrEmpID As String, ByVal System_Code As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrConnString As String = "") As Byte()


        Dim fileBytes As Byte() = Nothing

        Try
            Dim strConnString As String = IIf(rStrConnString = "", GeneralManager.GetConnectionString, rStrConnString)
            Dim objPrevRequest As SystemAccess = SystemAccessManager.GetLastRequest(System_Code, rStrEmpID, "", "", strConnString, Nothing)

            Dim objSystemAccess = SystemAccessManager.GetServer(System_Code, Nothing)
            Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
            Dim objSystemUser = objSystemUserManager.GetSystemUser("", rStrEmpID, Nothing)

            Dim lstParam As Dictionary(Of String, String) = New Dictionary(Of String, String)()
            lstParam.Add("para1", objPrevRequest.Employee_ID)
            lstParam.Add("para2", objPrevRequest.Request_ID)
            lstParam.Add("para3", objPrevRequest.Request_ID)
            lstParam.Add("t", objPrevRequest.System_Code)
            lstParam.Add("para4", rStrEmpID)
            lstParam.Add("ConnString", strConnString)
            lstParam.Add("Remark", objPrevRequest.Remark)

            Dim objMessage As New MessageObject
            Dim cryRpt = ReportManager.GenerateReport(Nothing, objSystemUser.Approval_Form, lstParam, False, objMessage, Nothing)

            If (String.IsNullOrEmpty(rObjMessage.MsgCode)) Then
                fileBytes = ConvertReportToBytes(cryRpt)
                Return fileBytes
            Else
                Dim ex As New Exception(rObjMessage.MsgCode)
                Throw ex
            End If
        Catch ex As Exception
            Throw ex
        End Try


    End Function

    Public Shared Function GenerateReport(ByVal rCryViewer As CrystalReportViewer, ByVal rStrReportID As String, ByVal rLstParameters As Dictionary(Of String, String), blSaveApprovalForm As Boolean, ByRef objMessage As MessageObject, Optional ByVal rObjRequest As HttpRequest = Nothing) As ReportDocument

        Dim subConnstr = ""
        Dim strRequestID = ""

        Try

            ' Initialize parameters if Nothing
            If rLstParameters Is Nothing Then
                rLstParameters = New Dictionary(Of String, String)()
            End If

            ' Add all request parameters into dictionary
            If Not rObjRequest Is Nothing Then
                For Each strKey As String In rObjRequest.QueryString.AllKeys
                    If Not rLstParameters.ContainsKey(strKey) Then
                        rLstParameters.Add(strKey, rObjRequest.QueryString(strKey))
                    End If
                Next
            End If

            ' Add connection string if not present
            If Not rLstParameters.Keys.Contains("ConnString") Then
                rLstParameters.Add("ConnString", GeneralManager.GetConnectionString)
            End If

            Dim strConnString As String = rLstParameters("ConnString")
            Dim objStringBuilder As SqlConnectionStringBuilder = New SqlConnectionStringBuilder(strConnString)

            Dim cryRpt As ReportDocument = Nothing

            cryRpt = loadRpt_param(strConnString, rStrReportID, rLstParameters, strRequestID, objMessage)


            If cryRpt Is Nothing Then
                objMessage.MsgBody = $"Failed to load report: {rStrReportID}"
                objMessage.MsgType = "LoadError"
                objMessage.MsgCode = "Report could not be loaded"
                Return Nothing
            End If

            If rStrReportID.ToUpper <> "EMS_APPROVALFORM" And rStrReportID.ToUpper <> "EIR_APPROVALFORM" Then
                ' these report doesnt need to set db connection

                Dim emailBody As New System.Text.StringBuilder()
                Try
                    ' Prepare email log
                    emailBody.AppendLine($"--- {DateTime.Now} | Report: {rStrReportID} ---")

                    'report use connstr from other system
                    If rLstParameters.ContainsKey("t") Then
                        Dim objConnInfoApp As New ConnectionInfo
                        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(rLstParameters("t"), strConnString, objMessage)


                        With objConnInfoApp
                            .ServerName = objSystemAccess.Conn_ServerName
                            .DatabaseName = objSystemAccess.Conn_DatabaseName
                            .UserID = objSystemAccess.Conn_UserId
                            .Password = objSystemAccess.Conn_Password
                            .IntegratedSecurity = False
                        End With


                        'GeneralManager.SendActualEmail(objSystemAccess.Conn_ServerName + "|" + objSystemAccess.Conn_DatabaseName + "|" + objSystemAccess.Conn_UserId + "|" + objSystemAccess.Conn_Password, "vincentwh.law@icofgroup.com")
                        Dim dbname As String = ""
                        For Each subReport As ReportDocument In cryRpt.Subreports

                            For Each crTable As Table In subReport.Database.Tables

                                Dim crTableLoginInfo As TableLogOnInfo = crTable.LogOnInfo
                                crTableLoginInfo = crTable.LogOnInfo
                                crTableLoginInfo.ConnectionInfo = objConnInfoApp
                                dbname = dbname & " " & objConnInfoApp.DatabaseName

                                Try
                                    crTable.ApplyLogOnInfo(crTableLoginInfo)
                                    If Not (crTable.TestConnectivity()) Then
                                        objMessage.MsgBody = rStrReportID
                                        objMessage.MsgType = "SubReportApplyLogOnInfo"
                                        objMessage.MsgCode = "TestConnectivity2 Failed|" + crTable.LogOnInfo.ReportName + "|" + crTable.LogOnInfo.TableName + "|" + crTable.LogOnInfo.ConnectionInfo.ServerName + "|" + crTable.LogOnInfo.ConnectionInfo.DatabaseName + "|" + crTable.LogOnInfo.ConnectionInfo.UserID + "|" + crTable.LogOnInfo.ConnectionInfo.Password
                                        Return Nothing
                                    Else
                                        subConnstr = subConnstr + "TestConnectivity2 OK|" + crTable.LogOnInfo.ReportName + "|" + crTable.LogOnInfo.TableName + "|" + crTable.LogOnInfo.ConnectionInfo.ServerName + "|" + crTable.LogOnInfo.ConnectionInfo.DatabaseName + "|" + crTable.LogOnInfo.ConnectionInfo.UserID + "|" + crTable.LogOnInfo.ConnectionInfo.Password
                                    End If


                                Catch ex As Exception
                                    objMessage.MsgBody = rStrReportID
                                    objMessage.MsgType = "SubReportApplyLogOnInfo|" + crTable.LogOnInfo.ReportName + "|" + crTable.LogOnInfo.TableName + "|" + crTable.LogOnInfo.ConnectionInfo.ServerName + "|" + crTable.LogOnInfo.ConnectionInfo.DatabaseName + "|" + crTable.LogOnInfo.ConnectionInfo.UserID + "|" + crTable.LogOnInfo.ConnectionInfo.Password
                                    objMessage.MsgCode = ex.ToString()
                                    Return Nothing
                                End Try


                            Next
                        Next
                    End If


                    ' Setup database connection info
                    Dim connInfo As New ConnectionInfo() With {
                    .ServerName = objStringBuilder.DataSource,
                    .DatabaseName = objStringBuilder.InitialCatalog,
                    .UserID = objStringBuilder.UserID,
                    .Password = GeneralManager.GetDBPassword(),
                    .IntegratedSecurity = False,
                    .AllowCustomConnection = False
                }


                    ' Apply connection info + connectivity check for all tables
                    For Each table As Table In cryRpt.Database.Tables
                        Try
                            table.LogOnInfo.ConnectionInfo = connInfo
                            table.ApplyLogOnInfo(table.LogOnInfo)

                            Dim isConnected As Boolean = False
                            Try
                                isConnected = table.TestConnectivity()
                            Catch sqlEx As SqlClient.SqlException
                                emailBody.AppendLine($"!!! SQL Exception on table {table.Name}: {sqlEx.Message}")
                                objMessage.MsgBody = $"SQL Exception for table: {table.Name}"
                                objMessage.MsgType = "SQL_Exception"
                                objMessage.MsgCode = sqlEx.ToString()
                            Catch ex As Exception
                                emailBody.AppendLine($"!!! Exception on table {table.Name}: {ex.Message}")
                                objMessage.MsgBody = $"Error testing connectivity for table: {table.Name}"
                                objMessage.MsgType = "Error"
                                objMessage.MsgCode = ex.ToString()
                            End Try

                            If isConnected Then
                                emailBody.AppendLine($"Table: {table.Name} | Server={connInfo.ServerName} | DB={connInfo.DatabaseName} | User={connInfo.UserID} | OK")
                            Else
                                emailBody.AppendLine($"!!! Connectivity failed for table {table.Name} | Server={connInfo.ServerName} | DB={connInfo.DatabaseName} | User={connInfo.UserID}")
                                objMessage.MsgBody = $"Connectivity failed for table: {table.Name}"
                                objMessage.MsgType = "ConnectivityFail"
                                objMessage.MsgCode = $"Server={connInfo.ServerName}, DB={connInfo.DatabaseName}, User={connInfo.UserID}"
                            End If
                        Catch ex As Exception
                            emailBody.AppendLine($"!!! Unexpected error applying connection for {table.Name}: {ex.Message}")
                            objMessage.MsgBody = $"Unexpected error on table: {table.Name}"
                            objMessage.MsgType = "Error"
                            objMessage.MsgCode = ex.ToString()
                        End Try
                    Next
                Catch ex As Exception
                    GeneralManager.Log($"[{GeneralManager.GetUAMSiteName()}] Report Runtime Log: {rStrReportID}")
                End Try
            End If


            ' Localization and parameter setup
            Try
                SetLocalizedReport(cryRpt)

            Catch ex As Exception
                GeneralManager.Log($"[{GeneralManager.GetUAMSiteName()}] Report Runtime Log: {rStrReportID} SetLocalizedReport|HttpContext")


            End Try

            Dim fileName As String = $"{rStrReportID}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"

            Dim strID As String = "Report_" & Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
            If rStrReportID = "HISTORY_REPORT" Then
                strID = "System_Access_History_" & Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
            ElseIf rStrReportID = "CLEARANCE_REPORT" Then
                strID = "Employee_Access_Rights_Clearance_Report_" & Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
            ElseIf rStrReportID.Contains("_APPROVALFORM") = True Then
                strID = "ApprovalForm_" & rLstParameters("para1") & "_" & Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
            End If

            If Not rCryViewer Is Nothing Then
                ' Setup viewer
                rCryViewer.ReportSource = cryRpt
                rCryViewer.EnableDatabaseLogonPrompt = False
                rCryViewer.EnableDrillDown = False
                rCryViewer.ID = strID
                rCryViewer.RefreshReport()
            End If

            If (blSaveApprovalForm) Then
                Dim fileBytes As Byte() = Nothing
                fileBytes = ReportManager.ConvertReportToBytes(cryRpt)

                If fileBytes IsNot Nothing AndAlso fileBytes.Length > 0 Then

                    Dim objApproval As Approval = New Approval()
                    objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode()
                    objApproval.Request_ID = strRequestID
                    objApproval.Content_Type = "application/pdf"
                    objApproval.File_Name = strID & ".pdf"
                    objApproval.File_Content = fileBytes

                    ApprovalManager.InsertOrUpdateRequestForm(objApproval, strConnString)

                End If

            End If

            Return cryRpt

        Catch ex As Exception
            If objMessage IsNot Nothing Then
                objMessage.MsgBody = $"Exception generating report: {rStrReportID}"
                objMessage.MsgType = "Error"
                objMessage.MsgCode = ex.ToString()
            End If
            Return Nothing
        End Try
    End Function

    Public Shared Function loadRpt_param(ByVal strConnString As String, ByVal rStrReportID As String, ByVal rLstParameters As Dictionary(Of String, String), ByRef strRequestID As String, ByRef objMessage As MessageObject) As ReportDocument

        Dim cryRpt As ReportDocument = New ReportDocument()
        Dim rpt_path As String = ""
        Dim logo_path As String = ""


        Try
            Dim strInfoTemp As String = ""
            Dim struserID As String
            struserID = GeneralManager.GetCurrentUserID
            struserID = IIf(String.IsNullOrEmpty(struserID), GeneralManager.GetSystemDesc, struserID)
            Dim objUser As User = UserManager.GetUser(struserID, strConnString, objMessage)

            rpt_path = GeneralManager.GetUAMAppPath() & "reports\"
            logo_path = GeneralManager.GetUAMAppPath() & "images\logo\Report\"

            Dim objServer As HttpServerUtility = Nothing
            If (HttpContext.Current) IsNot Nothing Then

                objServer = HttpContext.Current.Server
                rpt_path = objServer.MapPath("reports\")
                logo_path = objServer.MapPath("images\logo\Report\")

                rpt_path = rpt_path.Replace("\popup_page", "")
                rpt_path = rpt_path.Replace("\Webs\", "\Web\")
                rpt_path = rpt_path.Replace("UserAccessManagements\", "UserAccessManagement\")
                rpt_path = rpt_path.Replace("handler\", "")
                rpt_path = rpt_path.Replace("api\employee\", "")

                logo_path = logo_path.Replace("\popup_page", "")
                logo_path = logo_path.Replace("\Webs\", "\Web\")
                logo_path = logo_path.Replace("UserAccessManagements\", "UserAccessManagement\")
                logo_path = logo_path.Replace("handler\", "")
                logo_path = logo_path.Replace("api\employee\", "")
            End If



            Select Case rStrReportID.ToUpper

                Case "HISTORY_REPORT"
                    cryRpt.Load(rpt_path & "HistoryReport.rpt")
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
                    cryRpt.SetParameterValue("Para_UserID", rLstParameters("para1"))
                    cryRpt.SetParameterValue("Para_SystemDesc", rLstParameters("para2"))
                    cryRpt.SetParameterValue("Para_CompanyName", rLstParameters("para3"))
                    cryRpt.SetParameterValue("Para_DateFrom", rLstParameters("para4"))
                    cryRpt.SetParameterValue("Para_DateTo", rLstParameters("para5"))
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

                Case "CLEARANCE_REPORT"
                    cryRpt.Load(rpt_path & "ClearanceReport.rpt")
                    cryRpt.SetParameterValue("Para_CompanyCode", "'" & GeneralManager.GetCurrentCompanyCode & "'")
                    cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
                    cryRpt.SetParameterValue("Para_SystemCode", "'" & rLstParameters("para2").Replace(",", "','") & "'")
                    cryRpt.SetParameterValue("Para_EffectiveDate", rLstParameters("para3"))
                    cryRpt.SetParameterValue("Para_EmployeeID", rLstParameters("para4"))
                    cryRpt.SetParameterValue("Para_EmployeeName", rLstParameters("para5"))
                    If rLstParameters.ContainsKey("Request_ID") Then strRequestID = rLstParameters("Request_ID")

                Case "EMS_APPROVALFORM"
                    cryRpt.Load(rpt_path & "E1SystemApprovalForm.rpt")

                    strRequestID = rLstParameters("para2")

                    Dim ds1 As New DataSet
                    Dim ds2 As New DataSet

                    ds1 = SystemAccessManager.GetRequestHead_Rpt(strRequestID)

                    Dim dsRequest_HeadTemp As New Request_Head
                    dsRequest_HeadTemp.dt_Request_Head.Merge(ds1.Tables(0))

                    ds2 = EMSDB.GetUserReport(dsRequest_HeadTemp, ds1.Tables(0)(0)("System_Code").ToString(), ds1.Tables(0)(0)("Emp_ID").ToString(), New MessageObject())

                    cryRpt.SetDataSource(ds2)

                    If (ds2.Tables("Dept").Rows.Count <= 0) Then
                        cryRpt.SetParameterValue("Para_DisplaySubRpt_Dept", "N")
                    Else
                        cryRpt.SetParameterValue("Para_DisplaySubRpt_Dept", "Y")
                    End If

                    If (ds2.Tables("AuthorisationCodeIndividualRoles").Rows.Count <= 0) Then
                        cryRpt.SetParameterValue("Para_DisplaySubRpt_Authorisation", "N")
                    Else
                        cryRpt.SetParameterValue("Para_DisplaySubRpt_Authorisation", "Y")
                    End If

                    If (ds2.Tables("AuthoriserCodeIndividualRoles").Rows.Count <= 0) Then
                        cryRpt.SetParameterValue("Para_DisplaySubRpt_Authoriser", "N")
                    Else
                        cryRpt.SetParameterValue("Para_DisplaySubRpt_Authoriser", "Y")
                    End If


                    Dim rObjMessage = New MessageObject()
                    Dim rtn As New APIResp(Of ApplicationLabelText)
                    rtn = EMSManager.GetApplicationLabelText(ds2.Tables("dt_Request_Head")(0)("System_Code").ToString(), rObjMessage)


                    strInfoTemp = ""
                    strInfoTemp = GetSystemApprovalInfo(strRequestID, strConnString, objMessage)
                    cryRpt.SetParameterValue("Para_ApprovalInfo", strInfoTemp)
                    If Not (rtn Is Nothing) Then
                        cryRpt.SetParameterValue("Para_AuthorisationCodeLabel", IIf(rtn.dataSet(0).AuthorisationCodeLabelText = Nothing, "", rtn.dataSet(0).AuthorisationCodeLabelText))
                        cryRpt.SetParameterValue("Para_AuthoriserCodeLabel", IIf(rtn.dataSet(0).AuthoriserCodeLabelText = Nothing, "", rtn.dataSet(0).AuthoriserCodeLabelText))
                    End If

                    Return cryRpt

                Case "EIR_APPROVALFORM"

                    cryRpt.Load(rpt_path & "eIRSystemApprovalForm.rpt")

                    Dim ds1 As New DataSet
                    Dim ds2 As New DataSet

                    ds1 = SystemAccessManager.GetRequestHead_Rpt(strRequestID)

                    Dim dsRequest_HeadTemp As New eIRRequest_Head
                    dsRequest_HeadTemp.dt_Request_Head.Merge(ds1.Tables(0))

                    ds2 = eIRDB.GetUserReport(dsRequest_HeadTemp, ds1.Tables(0)(0)("System_Code").ToString(), ds1.Tables(0)(0)("Emp_ID").ToString(), New MessageObject())

                    cryRpt.SetDataSource(ds2)

                    strInfoTemp = ""
                    strInfoTemp = GetSystemApprovalInfo(strRequestID, strConnString, objMessage)
                    cryRpt.SetParameterValue("Para_ApprovalInfo", strInfoTemp)

                    Return cryRpt


                Case "IFUND_APPROVALFORM", "ACMS_APPROVALFORM", "CFS_APPROVALFORM", "CMS_APPROVALFORM",
                      "EXTERNAL_APPROVALFORM", "FPS_APPROVALFORM", "HDP_APPROVALFORM", "HDPT_APPROVALFORM",
                      "ICP_APPROVALFORM", "RCS_APPROVALFORM", "RMI_APPROVALFORM", "STANDARD_APPROVALFORM",
                      "ICTS_APPROVALFORM", "EPS_APPROVALFORM", "NCTS_APPROVALFORM",
                      "STANDARD2_APPROVALFORM", "STANDARD2_APPROVALFORMADDITIONAL", "UM_APPROVALFORM",
                      "CORPPASS_APPROVALFORM", "SHAREPOINT_APPROVALFORM", "STANDARD3_APPROVALFORM", "EMS_APPROVALFORM", "EIR_APPROVALFORM"

                    strRequestID = rLstParameters("para2")
                    Dim objRequest As SystemAccess = SystemAccessManager.GetRequest(strRequestID, objMessage)


                    If rStrReportID.ToUpper = "STANDARD_APPROVALFORM" Then
                        Dim bolDeploymentInstanceAccess As Boolean = False
                        bolDeploymentInstanceAccess = StandardUserDB.CheckOptionalColumnExists(objRequest.System_Code, "User_Head", "DeploymentInstanceAccess", objMessage)
                        If bolDeploymentInstanceAccess Then
                            rStrReportID = rStrReportID + "APPENDIX"
                        End If
                    ElseIf rStrReportID.ToUpper = "STANDARD2_APPROVALFORM" Then

                        Dim objOptionalField As Standard2
                        objOptionalField = Standard2Manager.GetOptionalFieldStatus(objRequest.System_Code, objMessage)
                        If objOptionalField.AccessSeller_Option_Exists = True Then
                            rStrReportID = rStrReportID + "ADDITIONAL"
                        End If

                    ElseIf rStrReportID.ToUpper = "STANDARD3_APPROVALFORM" Then
                        Dim objOptionalField As Standard3
                        objOptionalField = Standard3Manager.GetOptionalFieldStatus(objRequest.System_Code, objMessage)
                        If objOptionalField.User_AssetGroup_Exists = True And objOptionalField.User_CompGroup_Exists = True Then
                            rStrReportID = rStrReportID + "ASSETCOMP"
                        ElseIf objOptionalField.User_AssetCategory_Exists = True And objOptionalField.User_Location_Exists = True Then
                            rStrReportID = rStrReportID + "CATLOC"
                        ElseIf objOptionalField.User_ItemGroup_Exists = True And objOptionalField.User_Company_Exists = True Then
                            rStrReportID = rStrReportID + "ITEMCOMP"
                        ElseIf objOptionalField.User_AssetCategory_Exists = True And objOptionalField.User_Location_Exists = False Then
                            rStrReportID = rStrReportID + "ASSETCOMP2"

                        ElseIf objOptionalField.User_ItemGroup_Exists = True Then
                            rStrReportID = rStrReportID + "ITEM"
                        End If

                    End If

                    objMessage.MsgBody = rStrReportID

                    Try
                        cryRpt.Load(rpt_path & rStrReportID.Replace("_", "") & ".rpt")

                        cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                        cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
                        cryRpt.SetParameterValue("Para_UserID", rLstParameters("para1"))
                        cryRpt.SetParameterValue("Para_RequestID", rLstParameters("para2"))
                        cryRpt.SetParameterValue("Para_OldRequestID", rLstParameters("para3"))
                        cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
                        If rLstParameters.ContainsKey("Remark") And rStrReportID = "UM_APPROVALFORM" Then cryRpt.SetParameterValue("Para_Remark", rLstParameters("Remark"))

                    Catch ex As Exception
                        objMessage.MsgBody = rStrReportID
                        objMessage.MsgType = "cryRpt.Load|HttpContext.Current"
                        objMessage.MsgCode = ex.ToString()
                        Return Nothing
                    End Try

                    'Dim strHODApprovalBy As String = ""
                    'Dim strTopManagementApprovalBy As String = ""
                    Dim strHODID As String = "-"
                    Dim strHODName As String = "-"
                    Dim strHODDate As String = "-"
                    Dim strHODRemark As String = "-"
                    Dim strAccAppID As String = "-"
                    Dim strAccAppName As String = "-"
                    Dim strAccAppDate As String = "-"
                    Dim strAccAppRemark As String = "-"
                    Dim strTopManagementID As String = "-"
                    Dim strTopManagementName As String = "-"
                    Dim strTopManagementDate As String = "-"
                    Dim strTopManagementRemark As String = "-"

                    Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("System", strRequestID, objMessage)

                    cryRpt.SetParameterValue("Para_ApprovalStatus", objApproval.Status)
                    cryRpt.SetParameterValue("Para_HODName", strHODName)
                    cryRpt.SetParameterValue("Para_HODDate", strHODDate)
                    cryRpt.SetParameterValue("Para_HODRemark", strHODRemark)
                    cryRpt.SetParameterValue("Para_Approver1Name", strTopManagementName)
                    cryRpt.SetParameterValue("Para_Approver1Date", strTopManagementDate)
                    cryRpt.SetParameterValue("Para_Approver1Remark", strTopManagementRemark)
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
                    strInfoTemp = ""
                    strInfoTemp = GetSystemApprovalInfo(strRequestID, strConnString, objMessage)
                    cryRpt.SetParameterValue("Para_ApprovalInfo", strInfoTemp)

                Case "EMPLOYEEITEMLIST_REPORT"
                    cryRpt.Load(rpt_path & "EmployeeItemListReport.rpt")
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
                    cryRpt.Load(rpt_path & "EmployeeSystemListReport.rpt")
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
                    cryRpt.SetParameterValue("Para_EmployeeID", rLstParameters("para1"))
                    cryRpt.SetParameterValue("Para_SystemCode", rLstParameters("para2"))
                    cryRpt.SetParameterValue("Para_EmployeeName", rLstParameters("para3"))

                Case "EMPLOYEEINFO_REPORT"
                    cryRpt.Load(rpt_path & "EmployeeInfoReport.rpt")
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
                    cryRpt.SetParameterValue("Para_EmployeeID", rLstParameters("para1"))
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
                    cryRpt.SetParameterValue("Para_AccessCardLabel", GeneralManager.GetBuildingAccessCardLabel & GeneralManager.GetGlobalResourceObject("Report", "AccessCard"))


                Case "EMPLOYEELIST_REPORT"
                    cryRpt.Load(rpt_path & "EmployeeListReport.rpt")
                    cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
                    cryRpt.SetParameterValue("Para_EmpID", rLstParameters("Para_EmployeeID"))
                    cryRpt.SetParameterValue("Para_EmpName", rLstParameters("Para_EmployeeName"))
                    cryRpt.SetParameterValue("Para_PseudoID", rLstParameters("Para_PseudoID"))
                    cryRpt.SetParameterValue("Para_OrgStruct_ShortName", rLstParameters("Para_OrgStructShortName"))
                    cryRpt.SetParameterValue("Para_Status", rLstParameters("Para_Status"))
                    cryRpt.SetParameterValue("Para_ReportingTo", rLstParameters("Para_ReportingToID"))
                    cryRpt.SetParameterValue("Para_HODID", rLstParameters("Para_HODID"))
                    cryRpt.SetParameterValue("Para_JoinedDate_From", IIf(String.IsNullOrEmpty(rLstParameters("Para_JoinedDateFrom")), "1-Jan-1990", rLstParameters("Para_JoinedDateFrom")))
                    cryRpt.SetParameterValue("Para_JoinedDate_To", IIf(String.IsNullOrEmpty(rLstParameters("Para_JoinedDateTo")), "31-Dec-2099", rLstParameters("Para_JoinedDateTo")))

                Case "REQUESTITEM_FORM"
                    strRequestID = rLstParameters("para1")

                    Dim objItemRequestStatus As RequestItem = Nothing
                    objItemRequestStatus = RequestItemManager.GetRequestItem(strRequestID, objMessage)
                    'If objItemRequestStatus.Request_Category = GeneralManager.GetRequestBankToken Then
                    '    'cryRpt.Load(objServer.MapPath("~\reports\ItemBankTokenRequestForm.rpt"))
                    '    cryRpt.Load(objServer.MapPath("~\reports\ItemRequestForm.rpt"))
                    'Else
                    '    cryRpt.Load(objServer.MapPath("~\reports\ItemRequestForm.rpt"))
                    'End If

                    cryRpt.Load(rpt_path & "ItemRequestForm.rpt")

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

                    Dim strHODID As String = "-"
                    Dim strHODName As String = "-"
                    Dim strHODDate As String = "-"
                    Dim strHODRemark As String = "-"
                    Dim strTopManagementID As String = "-"
                    Dim strTopManagementName As String = "-"
                    Dim strTopManagementDate As String = "-"
                    Dim strTopManagementRemark As String = "-"

                    Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("Item", strRequestID, objMessage)

                    cryRpt.SetParameterValue("Para_ApprovalStatus", objApproval.Status)
                    cryRpt.SetParameterValue("Para_HODName", strHODName)
                    cryRpt.SetParameterValue("Para_HODDate", strHODDate)
                    cryRpt.SetParameterValue("Para_HODRemark", strHODRemark)
                    cryRpt.SetParameterValue("Para_TopManagementName", strTopManagementName)
                    cryRpt.SetParameterValue("Para_TopManagementDate", strTopManagementDate)
                    cryRpt.SetParameterValue("Para_TopManagementRemark", strTopManagementRemark)
                    cryRpt.SetParameterValue("Para_ApprovalInfo", GetItemApprovalInfo(strRequestID, objMessage))

                Case "HANDOVERITEM_FORM"
                    cryRpt.Load(rpt_path & "ItemHandoverForm.rpt")
                    strRequestID = rLstParameters("RequestSysNo")


                    Dim objRequest As RequestItem
                    objRequest = RequestItemManager.GetRequestItem(strRequestID, objMessage)

                    'Dim strHODApprovalBy As String = ""
                    'Dim strTopManagementApprovalBy As String = ""
                    Dim strHODID As String = "-"
                    Dim strHODName As String = "-"
                    Dim strHODDate As String = "-"
                    Dim strHODRemark As String = "-"
                    Dim strAccAppID As String = "-"
                    Dim strAccAppName As String = "-"
                    Dim strAccAppDate As String = "-"
                    Dim strAccAppRemark As String = "-"
                    Dim strTopManagementID As String = "-"
                    Dim strTopManagementName As String = "-"
                    Dim strTopManagementDate As String = "-"
                    Dim strTopManagementRemark As String = "-"

                    Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("Item", strRequestID, objMessage)

                    cryRpt.SetParameterValue("Para_ApprovalInfo", GetItemApprovalInfo(strRequestID, objMessage))

                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_HandoverSysNo", rLstParameters("para1"))
                    cryRpt.SetParameterValue("Para_ItemCategoryCode_MPHONE", rLstParameters("para2"))
                    cryRpt.SetParameterValue("Para_ItemProviderCode_CORSEC", rLstParameters("para3"))
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

                Case "PURCHASE_FORM"
                    'Dim strRptPath As String = ""
                    'Dim blnCallerPopup As Boolean = False
                    'If rLstParameters.ContainsKey("Popup") Then
                    '    '---need to change directory from popup dir
                    '    blnCallerPopup = True
                    '    strRptPath = objServer.MapPath("..\reports\PurchaseForm.rpt")
                    'Else
                    '    strRptPath = objServer.MapPath("reports\PurchaseForm.rpt")
                    'End If
                    cryRpt.Load(rpt_path & "PurchaseForm.rpt")

                    strRequestID = rLstParameters("RequestSysNo")

                    Dim strItemStatus As String = String.Empty
                    'Dim strPRApprovalInfo As String = ""
                    Dim strHandoverSysNo As String = rLstParameters("para1")
                    '--- get item reviewer
                    Dim strVerifiedBy As String = String.Empty
                    Dim strPreparedBy As String = objUser.User_Name
                    Dim strProcCustID As String = String.Empty
                    Dim strJSONItemList As String = String.Empty
                    Dim lstItemStatus As New List(Of String)

                    If rLstParameters.ContainsKey("Popup") Then
                        lstItemStatus = {GeneralManager.GetHandoverItemDetailStatusPendingPRReview, GeneralManager.GetHandoverItemDetailStatusPendingPRApproval, GeneralManager.GetHandoverItemDetailStatusProcessing}.ToList()
                    Else
                        lstItemStatus = {GeneralManager.GetHandoverItemDetailStatusPurchasing}.ToList()
                    End If

                    Dim objHandover As HandoverItem = HandoverItemManager.GetHandoverItem(strHandoverSysNo, objMessage, strRequestID)
                    If objHandover IsNot Nothing Then
                        objHandover.HandoverItem_Detail = HandoverItemManager.GetHandoverItemDetails(strHandoverSysNo, strRequestID, objMessage, "")
                        strProcCustID = GeneralManager.GetProcCustomerID(objHandover.Employee_ID)
                        If Not String.IsNullOrEmpty(strProcCustID) Then
                            strJSONItemList = objHandover.ConvertToJSON(lstItemStatus)
                            Dim objPreparer As User = PRManager.GetITItemProvider(objHandover, objMessage)
                            Dim objReviewer As User = PRManager.GetITItemReviewer(objHandover, objMessage)
                            If objPreparer IsNot Nothing Then strPreparedBy = objPreparer.User_Name
                            If objReviewer IsNot Nothing Then strVerifiedBy = objReviewer.User_Name
                        Else
                            Dim objITReviewer As User = ItemProviderReviewManager.GetItemReviewer(GeneralManager.GetItemProviderITCode, objHandover.Request_SysNo)
                            If objITReviewer IsNot Nothing Then strVerifiedBy = objITReviewer.User_Name
                        End If
                    End If

                    If Not String.IsNullOrEmpty(strProcCustID) Then
                        If rLstParameters.ContainsKey("Popup") Then
                            strItemStatus = "'" & GeneralManager.GetHandoverItemDetailStatusPendingPRReview & "','" & GeneralManager.GetHandoverItemDetailStatusPendingPRApproval & "'"
                        Else
                            strItemStatus = "'" & GeneralManager.GetHandoverItemDetailStatusPurchasing & "'"
                        End If
                    Else
                        strItemStatus = "'" & GeneralManager.GetHandoverItemDetailStatusPurchasing & "'"
                    End If

                    cryRpt.SetParameterValue("Para_ApprovalInfo", GetItemApprovalInfo(strRequestID, objMessage))
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_HandoverSysNo", strHandoverSysNo)
                    cryRpt.SetParameterValue("Para_PreparedBy", strPreparedBy)
                    cryRpt.SetParameterValue("Para_VerifiedBy", strVerifiedBy)
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
                    cryRpt.SetParameterValue("Para_PurchaseRequestFormFormat", GeneralManager.GetPurchaseRequestFormFormat)
                    cryRpt.SetParameterValue("Para_ItemDetailStatus", strItemStatus)
                    cryRpt.SetParameterValue("Para_ProcCustID", strProcCustID)
                    cryRpt.SetParameterValue("Para_ItemList", strJSONItemList)
                    cryRpt.SetParameterValue("Para_RequestSubmitActionCode", GeneralManager.GetApprovalActionRequestSubmitted)

                Case "ISSUEDITEM_REPORT"
                    cryRpt.Load(rpt_path & "RptIssuedItem.rpt")
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("inactive_status", rLstParameters("para1"))
                    cryRpt.SetParameterValue("issued_status", rLstParameters("para2"))
                    cryRpt.SetParameterValue("item_category", rLstParameters("para3"))
                    cryRpt.SetParameterValue("item_code", String.Join(",", (From i In rLstParameters("para4").Split(",") Select "'" & i & "'").ToList()))
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

                Case "DISPOSALITEM_REPORT"
                    cryRpt.Load(rpt_path & "RptDisposalItem.rpt")
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_item_desc", "%" & rLstParameters("para1") + "%")
                    cryRpt.SetParameterValue("Para_disposal_source", String.Join(",", (From i In rLstParameters("para2").Split(",") Select "'" & i & "'").ToList()))
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
                    cryRpt.SetParameterValue("Para_CurrentUserID", GeneralManager.GetCurrentUserID)
                    cryRpt.SetParameterValue("Para_disposal_code", GeneralManager.GetItemMobilePhoneStatusDisposed)
                    cryRpt.SetParameterValue("Para_termination_code", GeneralManager.GetItemMobilePlanStatusTeminated)
                    cryRpt.SetParameterValue("Para_MPhone_code", GeneralManager.GetItemMobilePhone)
                    cryRpt.SetParameterValue("Para_MPlan_code", GeneralManager.GetItemMobilePlan)
                    cryRpt.SetParameterValue("Para_CCard_code", GeneralManager.GetItemCorporateCard)
                    cryRpt.SetParameterValue("Para_CarPark_code", GeneralManager.GetItemCarPark)

                Case "USERSYSTEMACCESS_REPORT"
                    'cryRpt.Load(objServer.MapPath("reports\RptUserSystemAccess.rpt"))
                    cryRpt.Load(rpt_path & IIf(rLstParameters("Para_Group") = "1", "RptUserListBySystem.rpt", "RptUserListByEmployee.rpt"))
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    'cryRpt.SetParameterValue("Para_application", rLstParameters("Para_application"))
                    'cryRpt.SetParameterValue("Para_department", rLstParameters("Para_department"))
                    'cryRpt.SetParameterValue("Para_emp_id", rLstParameters("Para_emp_id"))
                    'cryRpt.SetParameterValue("Para_OrgStruct", rLstParameters("Para_OrgStruct"))
                    cryRpt.SetParameterValue("Para_Current_User", struserID)
                    cryRpt.SetParameterValue("Para_DeptCode", rLstParameters("Para_department"))
                    cryRpt.SetParameterValue("Para_EmpID", rLstParameters("Para_emp_id"))
                    cryRpt.SetParameterValue("Para_OrgStructCode", rLstParameters("Para_OrgStruct"))
                    cryRpt.SetParameterValue("Para_SystemCode", rLstParameters("Para_application"))
                    Dim blnAdminGroup As Boolean = (From obj In UserManager.GetUserGroups(GeneralManager.GetCurrentUserID, objMessage, "") Where obj.Group_Code = GeneralManager.GetGroupAllModules Or obj.Group_Code = GeneralManager.GetGroupLimitedAdmin Or obj.Group_Code = GeneralManager.GetGroupADMIN).Any()
                    cryRpt.SetParameterValue("Para_Status", IIf(blnAdminGroup, rLstParameters("Para_Status"), GeneralManager.GetStatusActive))
                    cryRpt.SetParameterValue("Para_AdminGroup", IIf(blnAdminGroup, 1, 0))

                Case "EXITCLEARANCEFORM"
                    cryRpt.Load(rpt_path & "EmployeeExitClearanceForm.rpt")
                    cryRpt.SetParameterValue("para_ecsysno", rLstParameters("para1"))
                    cryRpt.SetParameterValue("Para_InActiveStatus", rLstParameters("stat"))
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

                Case "MOBILEPLAN_LIST"
                    cryRpt.Load(rpt_path & "MobilePlanList.rpt")
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
                    cryRpt.SetParameterValue("Para_MobilePlanIssued", GeneralManager.GetHandoverItemDetailStatusIssued)
                    cryRpt.SetParameterValue("Para_MobilePlanActiveStatus", GeneralManager.GetHandoverItemStatusActive)
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

                Case "CARPARK_LIST"
                    cryRpt.Load(rpt_path & "CarParkList.rpt")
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
                    cryRpt.Load(rpt_path & "TelephoneExtensionList.rpt")
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
                    cryRpt.SetParameterValue("Para_EmployeeActiveStatus", GeneralManager.GetStatusActive)
                    cryRpt.SetParameterValue("Para_Ext", rLstParameters("ParaExt"))
                    cryRpt.SetParameterValue("Para_DID", rLstParameters("ParaDID"))
                    cryRpt.SetParameterValue("Para_TelpStatus", rLstParameters("ParaStatus"))
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

                Case "BANKTOKEN_REPORT"
                    cryRpt.Load(rpt_path & "RptBankToken.rpt")
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Bank_Code", rLstParameters("Para_bank"))
                    cryRpt.SetParameterValue("EntityGroup_Code", rLstParameters("Para_CompanyGroup"))
                    cryRpt.SetParameterValue("Emp_ID", IIf(String.IsNullOrEmpty(rLstParameters("Para_empid")), "", rLstParameters("Para_empid")))
                    'cryRpt.SetParameterValue("Status", rLstParameters("Para_status"))
                    cryRpt.SetParameterValue("Entity_Code", IIf(String.IsNullOrEmpty(rLstParameters("Para_Company")), "", rLstParameters("Para_Company")))

                Case "EMPLOYEE_BANKTOKEN_REPORT"
                    cryRpt.Load(rpt_path & "RptEmployeeBankToken.rpt")
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_BankCode", rLstParameters("Para_bank"))
                    cryRpt.SetParameterValue("Para_EntityGroupCode", rLstParameters("Para_CompanyGroup"))
                    cryRpt.SetParameterValue("Para_EmpID", IIf(String.IsNullOrEmpty(rLstParameters("Para_empid")), "", rLstParameters("Para_empid")))
                    cryRpt.SetParameterValue("Para_UserID", objUser.User_ID)

                Case "REQUESTFULFILLMENT_FORM"
                    cryRpt.Load(rpt_path & "RequestFulfillmentForm.rpt")
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_RequestSysNo", rLstParameters("ParaRequestSysNo"))
                    cryRpt.SetParameterValue("Para_ItemCode", rLstParameters("ParaItemCode"))
                    cryRpt.SetParameterValue("Para_ItemSysNo", IIf(String.IsNullOrEmpty(rLstParameters("ParaItemSysNo")), "", rLstParameters("ParaItemSysNo")))
                    cryRpt.SetParameterValue("Para_ActionCode", GeneralManager.GetRequestItemStatusFulfilled)
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

                Case "APPROVALHISTORY_REPORT"
                    cryRpt.Load(rpt_path & "ApprovalHistoryReport.rpt")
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
                    cryRpt.Load(rpt_path & "RptEmployeeItem.rpt")
                    cryRpt.SetParameterValue("Company_Code", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("User_ID", objUser.User_ID)
                    'cryRpt.SetParameterValue("User_Name", objUser.User_Name)
                    cryRpt.SetParameterValue("Emp_ID", rLstParameters("Para_EmpID"))
                    cryRpt.SetParameterValue("ItemCategory_Code", rLstParameters("Para_ItemCategory"))
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

                Case "LOSTDAMAGED_REPORT"
                    cryRpt.Load(rpt_path & "RptLostDamagedItem.rpt")
                    cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
                    cryRpt.SetParameterValue("Para_UserName", objUser.User_Name)
                    cryRpt.SetParameterValue("Para_CurrentUserID", objUser.User_ID)
                    cryRpt.SetParameterValue("Para_EmpID", rLstParameters("Para_EmpID"))
                    cryRpt.SetParameterValue("Para_EmpName", rLstParameters("Para_EmpName"))
                    cryRpt.SetParameterValue("Para_ItemDesc", rLstParameters("Para_ItemDesc"))
                    cryRpt.SetParameterValue("Para_ReportStatus", rLstParameters("Para_ReportStatus"))
                    cryRpt.SetParameterValue("Para_ItemStatus", rLstParameters("Para_ItemStatus"))
                    cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)

                Case Else

                    'Dim dtsThis As DataTable = CType(HttpContext.Current.Session(rLstParameters("id")), DataTable)

                    'If (dtsThis Is Nothing) Then
                    '  '--- error message here
                    '  Exit Sub
                    'End If

                    'ShowReport(dtsThis, rCryViewer, rCryRpt, rStrReportID)


            End Select

            cryRpt.SetParameterValue("Para_ImageURL", logo_path & GeneralManager.GetReportLogo())

        Catch ex As Exception
            Throw ex
        End Try




        Return cryRpt
    End Function

    Public Shared Function ConvertReportToBytes(ByVal report As ReportDocument, Optional ByVal exportFormat As ExportFormatType = ExportFormatType.PortableDocFormat) As Byte()
        Try
            If report Is Nothing Then
                Throw New ArgumentNullException("report", "Report document cannot be null")
            End If

            Using pdfStream = report.ExportToStream(exportFormat)
                Using ms As New MemoryStream()
                    pdfStream.CopyTo(ms)
                    Return ms.ToArray()
                End Using
            End Using

        Catch ex As Exception
            Throw New Exception($"Failed to convert report to bytes: {ex.Message}", ex)
        End Try
    End Function
#Region "Approval Info"

    Public Shared Function GetSystemApprovalInfo(ByVal rStrRequestID As String, ByVal rStrConnString As String, ByVal rObjMessage As MessageObject) As String
        Dim strTopManagementApprovalBy As String = ""
        Dim strAccappApprovalBy As String = ""
        Dim strHODApprovalBy As String = ""
        Dim strHODID As String = "-"
        Dim strHODName As String = "-"
        Dim strHODDate As String = "-"
        Dim strHODRemark As String = "-"
        Dim strAccAppID As String = "-"
        Dim strAccAppName As String = "-"
        Dim strAccAppDate As String = "-"
        Dim strAccAppRemark As String = "-"
        Dim strTopManagementID As String = "-"
        Dim strTopManagementName As String = "-"
        Dim strTopManagementDate As String = "-"
        Dim strTopManagementRemark As String = "-"
        Dim strSpvName As String = ""

        Dim objRequest As SystemAccess = SystemAccessManager.GetRequest(rStrRequestID, rStrConnString, rObjMessage)
        If objRequest IsNot Nothing Then
            Dim objEmployeeSpv As Employee = EmployeeManager.GetEmployee(objRequest.Employee_ID, rStrConnString, rObjMessage)
            If objEmployeeSpv IsNot Nothing Then
                If (objRequest.Request_By <> objRequest.OnBehalf_By And objRequest.OnBehalf_By <> "") Then
                    strSpvName = objEmployeeSpv.ReportingTo_Name
                End If
            End If
        End If
        Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("System", rStrRequestID, rStrConnString, rObjMessage)
        Dim dictApproval As Dictionary(Of String, String) = SystemAccessManager.GetApprovalInfo(objRequest, objApproval, rObjMessage, rStrConnString)
        If dictApproval IsNot Nothing Then
            dictApproval.TryGetValue("HODID", strHODID)
            dictApproval.TryGetValue("HODName", strHODName)
            dictApproval.TryGetValue("HODDate", strHODDate)
            dictApproval.TryGetValue("HODRemark", strHODRemark)
            dictApproval.TryGetValue("AccAppID", strAccAppID)
            dictApproval.TryGetValue("AccAppName", strAccAppName)
            dictApproval.TryGetValue("AccAppDate", strAccAppDate)
            dictApproval.TryGetValue("AccAppRemark", strAccAppRemark)
            dictApproval.TryGetValue("TopManagementID", strTopManagementID)
            dictApproval.TryGetValue("TopManagementName", strTopManagementName)
            dictApproval.TryGetValue("TopManagementDate", strTopManagementDate)
            dictApproval.TryGetValue("TopManagementRemark", strTopManagementRemark)
        End If

        'Dim objEmployee As Employee = EmployeeManager.GetEmployee(objRequest.Employee_ID, rObjMessage)
        'If objEmployee.HOD_ID = objRequest.Request_By Then
        '  objEmployee = EmployeeManager.GetEmployee(objRequest.Request_By, rObjMessage)
        'ElseIf (objRequest.Request_By = objRequest.OnBehalf_By Or objRequest.OnBehalf_By = "") Then
        '  objEmployee = EmployeeManager.GetEmployee(objRequest.Request_By, rObjMessage)
        'End If
        If Not String.IsNullOrEmpty(objApproval.HODApprover_ID) Then
            Dim objHOD As Employee = EmployeeManager.GetEmployee(objApproval.HODApprover_ID, rStrConnString, rObjMessage)
            If objHOD IsNot Nothing Then strHODApprovalBy = objHOD.Employee_Name
        End If
        'If strHODID <> "-" Then
        '  If objEmployee.HOD_ID <> strHODID Then
        '    strHODName = objEmployee.HOD_Name & " (via " & strHODName & ")"
        '  End If
        'End If
        'Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(objRequest.System_Code, rObjMessage)
        'Dim objTopManagement As User = UserManager.GetUser(objSystemAccess.Approver1_By, rObjMessage)
        'If strTopManagementID <> "-" Then
        '  If objSystemAccess.Approver1_By <> strTopManagementID Then
        '    strTopManagementName = objTopManagement.User_Name & " (via " & strTopManagementName & ")"
        '  End If
        'End If
        If Not String.IsNullOrEmpty(objApproval.Approver1_ID) Then
            Dim objApprover1 As Employee = EmployeeManager.GetEmployee(objApproval.Approver1_ID, rStrConnString, rObjMessage)
            If objApprover1 IsNot Nothing Then
                strTopManagementApprovalBy = objApprover1.Employee_Name
            Else
                Dim objApprover1User As User = UserManager.GetUser(objApproval.Approver1_ID, rStrConnString, rObjMessage)
                If objApprover1User IsNot Nothing Then strTopManagementApprovalBy = objApprover1User.User_Name
            End If
        End If
        If Not String.IsNullOrEmpty(objApproval.Approver2_ID) Then
            Dim objApprover2 As Employee = EmployeeManager.GetEmployee(objApproval.Approver2_ID, rStrConnString, rObjMessage)
            If objApprover2 IsNot Nothing Then
                strAccappApprovalBy = objApprover2.Employee_Name
            Else
                Dim objApprover2User As User = UserManager.GetUser(objApproval.Approver2_ID, rStrConnString, rObjMessage)
                If objApprover2User IsNot Nothing Then strAccappApprovalBy = objApprover2User.User_Name
            End If
        End If

        Dim strApprovalInfo As String = "[nextline]"
        Dim lstFlow As List(Of Approval) = ApprovalManager.GetRequestStatusFlowWithDetails("SYSTEM", rStrRequestID, GeneralManager.GetCultureCode, rStrConnString)

        Dim objRequestSystem As SystemAccess = SystemAccessManager.GetRequest(rStrRequestID, rStrConnString, rObjMessage)
        Dim dtRequestStatus As DataTable = MasterManager.GetMasterListActive("SYSREQUESTSTATUSSEQUENCE", String.Empty).Tables(0)

        For Each objFlow In lstFlow

            If objFlow.Status = GeneralManager.GetRequestStatusCompleted Then Continue For
            If objFlow.Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then Continue For
            'If objFlow.Status = GeneralManager.GetRequestStatusCancelled Then Continue For

            If GeneralManager.GetCultureCode.ToLower() <> GeneralManager.GetENLanguage.ToLower() Then
                If dtRequestStatus IsNot Nothing Then strApprovalInfo = strApprovalInfo & (From row In dtRequestStatus.AsEnumerable() Where row.Field(Of String)("Code") = objFlow.Status And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage And row.Field(Of String)("Category") = "SYSTEM" Select row.Field(Of String)("Description")).SingleOrDefault() & "/"
            End If
            strApprovalInfo = strApprovalInfo & objFlow.Status_Desc
            If objFlow.Status = GeneralManager.GetRequestStatusPendingHODApproval And strHODApprovalBy <> "" Then
                strApprovalInfo = strApprovalInfo & " (" & strHODApprovalBy & ")"
            ElseIf objFlow.Status = GeneralManager.GetRequestStatusPendingAccountApproval And strAccappApprovalBy <> "" Then
                strApprovalInfo = strApprovalInfo & " (" & strAccappApprovalBy & ")"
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
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "aDate") & ": " & IIf(objFlow.Action_Date = "", "-", objFlow.Action_Date)
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Remarks") & ": " & objFlow.Action_Remarks
            ElseIf objFlow.Status = GeneralManager.GetRequestStatusPendingAccountApproval Then
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "By") & ": " & strAccAppName
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "aDate") & ": " & IIf(objFlow.Action_Date = "", "-", objFlow.Action_Date)
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Remarks") & ": " & objFlow.Action_Remarks

            ElseIf objFlow.Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "By") & ": " & strTopManagementName
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "aDate") & ": " & IIf(objFlow.Action_Date = "", "-", objFlow.Action_Date)
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Remarks") & ": " & objFlow.Action_Remarks
                'ElseIf objFlow.Status = GeneralManager.GetRequestStatusNew And strSpvName <> "" And strSpvName <> objFlow.Action_ByName Then
                'strApprovalInfo = strApprovalInfo & "[nextline]" & "By: " & IIf(objFlow.Action_ByName = "", "-", strSpvName & "(via " & objFlow.Action_ByName & ")")
            Else
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "By") & ": " & IIf(objFlow.Action_ByName = "", "-", objFlow.Action_ByName)
                strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "aDate") & ": " & IIf(objFlow.Action_Date = "", "-", objFlow.Action_Date)
            End If

            If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Then Exit For
            strApprovalInfo = strApprovalInfo & "[nextline][nextline]"
        Next

        Return strApprovalInfo
    End Function

    Public Shared Function GetItemApprovalInfo(ByVal rStrRequestID As String, ByRef rObjMessage As MessageObject) As String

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

        Dim objItemRequestStatus As RequestItem = Nothing
        objItemRequestStatus = RequestItemManager.GetRequestItem(rStrRequestID, rObjMessage)

        Dim blnShowTopManagement As Boolean = RequestItemManager.CheckRequiredTopManagementApproval(objItemRequestStatus.Request_SysNo, rObjMessage)

        If objItemRequestStatus.Request_By <> objItemRequestStatus.OnBehalf_By And objItemRequestStatus.OnBehalf_By <> "" Then
            Dim objRequestItemBy As User = UserManager.GetUser(objItemRequestStatus.Request_By, rObjMessage)
            If objRequestItemBy IsNot Nothing Then
                If (objItemRequestStatus.Request_By <> objItemRequestStatus.OnBehalf_By And objItemRequestStatus.OnBehalf_By <> "") Then
                    strSpvName = objRequestItemBy.User_Name
                End If
            End If
        End If

        Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("Item", rStrRequestID, rObjMessage)
        Dim dictApproval As Dictionary(Of String, String) = RequestItemManager.GetApprovalInfo(objItemRequestStatus, objApproval, rObjMessage)
        If dictApproval IsNot Nothing Then
            dictApproval.TryGetValue("HODID", strHODID)
            dictApproval.TryGetValue("HODName", strHODName)
            dictApproval.TryGetValue("HODDate", strHODDate)
            dictApproval.TryGetValue("HODRemark", strHODRemark)
            dictApproval.TryGetValue("TopManagementID", strTopManagementID)
            dictApproval.TryGetValue("TopManagementName", strTopManagementName)
            dictApproval.TryGetValue("TopManagementDate", strTopManagementDate)
            dictApproval.TryGetValue("TopManagementRemark", strTopManagementRemark)
        End If

        'Dim objEmployee As Employee = EmployeeManager.GetEmployee(objApproval.Emp_ID, rObjMessage)
        'If objEmployee.HOD_ID = objItemRequestStatus.Request_By Then
        '  objEmployee = EmployeeManager.GetEmployee(objItemRequestStatus.Request_By, rObjMessage)
        'End If
        If Not String.IsNullOrEmpty(objApproval.HODApprover_ID) Then
            Dim objHOD As Employee = EmployeeManager.GetEmployee(objApproval.HODApprover_ID, rObjMessage)
            strHODApprovalBy = objHOD.Employee_Name
        End If
        'If strHODID <> "-" Then
        '  If objEmployee.HOD_ID <> strHODID Then
        '    strHODName = objEmployee.HOD_Name & " (via " & strHODName & ")"
        '  End If
        'End If

        'Dim blnFound As Boolean = False
        'Dim lstUser As List(Of User) = ApprovalManager.GetTopManagementApprovers(rObjMessage)

        'If lstUser.Count > 0 Then
        '  For Each objUser In lstUser
        '    strTopManagementApprovalBy = lstUser(0).User_Name
        '  Next
        'End If
        'If strTopManagementID <> "-" And objItemRequestStatus.Request_Category <> GeneralManager.GetRequestCategoryBankToken Then
        '  If lstUser.Count > 0 Then
        '    For Each objUser In lstUser
        '      If objUser.User_ID = strTopManagementID Then
        '        blnFound = True
        '      End If
        '    Next
        '    If blnFound = False Then
        '      strTopManagementName = lstUser(0).User_Name & " (via " & strTopManagementName & ")"
        '    End If
        '  End If

        'End If
        'If objApproval.Status = GeneralManager.GetRequestStatusPendingHandover Or objApproval.Status = GeneralManager.GetRequestStatusCompleted Then
        '  If strHODName = "-" Then
        '    strHODName = "N.A."
        '    strHODDate = "N.A."
        '    strHODRemark = "N.A."
        '  End If
        '  If strTopManagementName = "-" Then
        '    strTopManagementName = "N.A."
        '    strTopManagementDate = "N.A."
        '    strTopManagementRemark = "N.A."
        '  End If
        'End If
        'If blnShowTopManagement = False And strTopManagementName = "-" Then
        '  strTopManagementName = "N.A."
        '  strTopManagementDate = "N.A."
        '  strTopManagementRemark = "N.A."
        'End If
        'If Not strTopManagementName = "-" And Not strTopManagementName = "" Then

        If Not String.IsNullOrEmpty(objApproval.Approver1_ID) Then
            Dim objApprover1 As Employee = EmployeeManager.GetEmployee(objApproval.Approver1_ID, rObjMessage)
            If objApprover1 Is Nothing Then
                Dim objApproverUser As User = UserManager.GetUser(objApproval.Approver1_ID, rObjMessage)
                If Not objApproverUser Is Nothing Then strTopManagementApprovalBy = objApproverUser.User_Name
            Else
                strTopManagementApprovalBy = objApprover1.Employee_Name
            End If

        End If
        'End If

        Dim strApprovalInfo As String = "[nextline]"
        Dim lstFlow As List(Of Approval)
        If objItemRequestStatus.Request_Category = GeneralManager.GetRequestBankToken Then
            lstFlow = ApprovalManager.GetRequestStatusFlowWithDetails("ITEM_" & GeneralManager.GetRequestBankToken, rStrRequestID, GeneralManager.GetCultureCode)

        Else
            lstFlow = ApprovalManager.GetRequestStatusFlowWithDetails("ITEM", rStrRequestID, GeneralManager.GetCultureCode)

        End If

        Dim lstItemProvider As List(Of RequestItem) = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(rStrRequestID, rObjMessage)
        lstItemProvider = ItemProviderReviewManager.GetItemProviderList(rStrRequestID, GeneralManager.GetCultureCode, rObjMessage)

        Dim dtRequestStatus As DataTable = MasterManager.GetMasterListActive("SYSREQUESTSTATUSSEQUENCE", String.Empty).Tables(0)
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
                        strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Status") & ": " & objItemProvider.Provider_Review_Status_Desc
                    Else
                        strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Status") & ": " & objFlow.Previous_Status
                    End If
                    strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "By") & ": " & IIf(objItemProvider.Provider_Review_By_Name = "", "-", objItemProvider.Provider_Review_By_Name)
                    strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "aDate") & ": " & IIf(objItemProvider.Provider_Review_Date = "", "-", objItemProvider.Provider_Review_Date)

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
                    strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "aDate") & ": " & IIf(objFlow.Action_Date = "", "-", objFlow.Action_Date)
                    strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Remarks") & ": " & objFlow.Action_Remarks
                ElseIf objFlow.Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Or objFlow.Status = GeneralManager.GetRequestStatusPendingCorpSecApproval Then
                    strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "By") & ": " & strTopManagementName
                    strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "aDate") & ": " & IIf(objFlow.Action_Date = "", "-", objFlow.Action_Date)
                    strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "Remarks") & ": " & objFlow.Action_Remarks
                    'ElseIf objFlow.Status = GeneralManager.GetRequestStatusNew And strSpvName <> "" And strSpvName <> objFlow.Action_ByName Then
                    'strApprovalInfo = strApprovalInfo & "[nextline]" & "By: " & IIf(objFlow.Action_ByName = "", "-", strSpvName & "(via " & objFlow.Action_ByName & ")")
                Else
                    strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "By") & ": " & IIf(objFlow.Action_ByName = "", "-", objFlow.Action_ByName)
                    strApprovalInfo = strApprovalInfo & "[nextline]" & GeneralManager.GetGlobalResourceObject("Report", "aDate") & ": " & IIf(objFlow.Action_Date = "", "-", objFlow.Action_Date)
                End If
                strApprovalInfo = strApprovalInfo & "[nextline][nextline]"
                If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Then Exit For
            End If
        Next

        Return strApprovalInfo
    End Function

#End Region

End Class
