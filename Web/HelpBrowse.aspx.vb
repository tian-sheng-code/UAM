Imports System.IO
Partial Class HelpBrowse

  Inherits BasePage

  Dim strHelpPage As String = "<script language='javascript'>" & vbCrLf & "window.open('<UserGuideFile>','_blank','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no');" & vbCrLf & "</script>"
  Dim strFilePath As String = ""

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
    Call CheckParameter()
    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()
    Call SetObjectProperty()
    Call SetAuthorization()
    Call ExecutePageLoad()

  End Sub


  Private Sub CheckSecurity()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures security is taken care.                                   ---
    '---  2. Object authorization will be handled by SetAuthorization sub.                 ---
    '-----------------------------------------------------------------------------------------

    Call UserManager.CheckSecurity()

  End Sub

  Private Sub CheckParameter()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures parameters are correctly passed.                          ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then

    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
   
      lblPageTitle.Text = Resources.Caption.ScreenHelpBrowse
      Page.Title = Resources.Caption.ScreenHelpBrowse

      lblApprover.Text = Resources.Caption.Approver
      btnApprover.Text = Resources.Caption.HowToApprove
      btnApproverHistory.Text = Resources.Caption.HowToViewApprovedRejectedList
      lblHR.Text = Resources.Caption.HR
      btnHR.Text = Resources.Caption.EmployeeModule
      btnHRTransferDept.Text = Resources.Caption.HowToTransferDepartment
      btnHRExitClearance.Text = Resources.Caption.HowToDoExitClearance
      btnITEmployee.Text = Resources.Caption.HowToUpdateEmailAndADAccount
      btnAdminEmployee.Text = Resources.Caption.HowToUpdateExtensionNumber
      lblRequester.Text = Resources.Caption.Requester
      btnRequesterEmployee.Text = Resources.Caption.EmployeeModule
      btnRequesterCreateItem.Text = Resources.Caption.HowToCreateItemRequest
      btnRequesterCreateBankToken.Text = Resources.Caption.HowtoCreateBankTokenRequest
      btnRequesterCreateSystem.Text = Resources.Caption.HowToCreateSystemRequest
      btnRequesterPending.Text = Resources.Caption.HowToViewPendingRequest
      btnRequesterCompleted.Text = Resources.Caption.HowToViewCompleted
      btnRequesterRejected.Text = Resources.Caption.HowToRejected
      btnRequesterPrint.Text = Resources.Caption.HowToPrint
      btnRequesterDelegation.Text = Resources.Caption.HowToDelegation
      btnRequesterExitClearance.Text = Resources.Caption.HowToDoExitClearance
      btnRequesterReportLostDamageItem.Text = Resources.Caption.HowToReportLostDamageItem
      btnProviderReview.Text = Resources.Caption.HowToDoItemReview
      btnProviderHandoverItem.Text = Resources.Caption.HowToDoProcessRequest
      btnProviderModifyHandoverItem.Text = Resources.Caption.HowToDoModifyHandoverItem
      btnProviderMobileRecontract.Text = Resources.Caption.HowToIssueRecontractMobilePhone
      btnProviderExitClearance.Text = Resources.Caption.HowToDoExitClearance

      lblApprover.Text = Resources.Caption.Approver
      cpe.CollapsedText = Resources.Caption.Approver & " [+]"
      cpe.ExpandedText = Resources.Caption.Approver & " [-]"

      lblRequester.Text = Resources.Caption.Requester
      cpeRequester.CollapsedText = Resources.Caption.Requester & " [+]"
      cpeRequester.ExpandedText = Resources.Caption.Requester & " [-]"

      lblItemProvider.Text = Resources.Caption.ItemProvider
      cpeItemProvider.CollapsedText = Resources.Caption.ItemProvider & " [+]"
      cpeItemProvider.ExpandedText = Resources.Caption.ItemProvider & " [-]"

    End If

  End Sub

  Private Sub SetBrowserCompatibility()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all objects are properly set nicely on browsers.          ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.CheckBrowser(Request.Browser) = "IE") Then
      '--- Put special treatment for IE here
    Else
      '--- Put special treatment for Non-IE here
    End If

  End Sub

  Private Sub SetObjectProperty()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all objects are properly set nicely.                      ---
    '-----------------------------------------------------------------------------------------


  End Sub

  Private Sub SetAuthorization()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures enablement of objects are set properly.                   ---
    '-----------------------------------------------------------------------------------------

    Call CheckRestriction_HelpBrowseScreen()
    Call CheckRestriction_ApproverPanel()
    Call CheckRestriction_HRPanel()
    Call CheckRestriction_RequesterPanel()
    Call CheckRestriction_ITPanel()
    Call CheckRestriction_AdminPanel()
    Call CheckRestriction_ProviderPanel()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    strFilePath = IIf(GeneralManager.GetUserCulture.ToLower() = GeneralManager.GetENLanguage.ToLower(), "help/", "help/" & GeneralManager.GetUserCulture & "/")

    If Not Page.IsPostBack Then


    End If
  End Sub

#End Region

#Region "Button Action"
  Protected Sub btnApprover_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Approver v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnApproverHistory_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Approver_History v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnHRTransferDept_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_HR_TransferDepartment_v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnHRExitClearance_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_HR_ExitClearance_v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnHR_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_HR_Employee_v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnHREmployeeList_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_HR_EmployeeList_v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub
  Protected Sub btnRequesterEmployee_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Requester_Employee v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

    Protected Sub btnRequesterCreateItem_Click()
        Dim objMessage As MessageObject = New MessageObject
        Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Requester_How To Create Item Request v2.1.pdf")
        ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
    End Sub

    Protected Sub btnRequesterSubscription_Click()
        Dim objMessage As MessageObject = New MessageObject
        Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Requester_How To Request for Subscription v2.1.pdf")
        ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
    End Sub


    Protected Sub btnRequesterCreateBankToken_Click(sender As Object, e As EventArgs)
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Requester_How To Create Bank Token Request v2.2.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnRequesterSystem_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Requester_How To Create System Request v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnRequesterPending_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Requester_How to Open Pending Request v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnRequesterRejected_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Requester_How to Follow up Rejected Request v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnRequesterCompleted_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Requester_How to View Completed Cancelled Request v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnRequesterExitClearance_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Requester_Exit Clearance_v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnRequesterPrint_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Requester_Print.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnRequesterDelegation_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Requester_Delegation_v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnITEmployee_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_IT_Employee_v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnAdminEmployee_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Admin_Employee_v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub


  Protected Sub btnProviderReview_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_ItemProvider_ReviewItem_v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnProviderProcessRequest_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_ItemProvider_ProcessItem_v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub


  Protected Sub btnProviderModifyHandoverItem_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_ItemProvider_Modify_HandoverItem_v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnProviderMobileRecontract_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_ItemProvider_Handover_Mobile_Recontract_v2_1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub
  Protected Sub btnProviderExitClearance_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_ItemProvider_ExitClearance_v2.1.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnProviderAttachItem_Click()
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_ItemProvider_HowToAttachItem.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub

  Protected Sub btnRequesterReportLostDamageItem_Click(sender As Object, e As EventArgs)
    Dim objMessage As MessageObject = New MessageObject
    Dim strPage As String = strHelpPage.Replace("<UserGuideFile>", strFilePath & "UAM_Requester_How To Report Lost Damage Item_v2.2.pdf")
    ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strPage)
  End Sub
#End Region

#Region "Sub / Function"


#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_HelpBrowseScreen()

    Call UserManager.GetIsRestrictedAccess("HEBR001", False)

  End Sub

  Private Sub CheckRestriction_ITPanel()

    If (UserManager.GetIsRestrictedAccess("HEBR002", True)) Then
      pnlIT.Visible = False
    End If

  End Sub
  Private Sub CheckRestriction_AdminPanel()

    If (UserManager.GetIsRestrictedAccess("HEBR003", True)) Then
      pnlAdmin.Visible = False
    End If

  End Sub
 

  Private Sub CheckRestriction_ApproverPanel()

    If (UserManager.GetIsRestrictedAccess("HEBR004", True)) Then
      pnlApprover.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_HRPanel()

    If (UserManager.GetIsRestrictedAccess("HEBR005", True)) Then
      pnlHR.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_RequesterPanel()

    If (UserManager.GetIsRestrictedAccess("HEBR006", True)) Then
      pnlRequester.Visible = False
    End If

  End Sub


  Private Sub CheckRestriction_ProviderPanel()

    If (UserManager.GetIsRestrictedAccess("HEBR007", True)) Then
      pnlItemProvider.Visible = False
    End If

  End Sub


#End Region

End Class