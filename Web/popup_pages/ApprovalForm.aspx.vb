
Partial Class popup_pages_ApprovalForm
  Inherits BasePage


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

      Page.Title = Resources.Caption.Approval
      lblRemark.Text = Resources.Caption.ReasonForSystemAccessRequest
      btnApprove.Text = Resources.Caption.ButtonApprove
      btnReject.Text = Resources.Caption.ButtonReject
      rfvRemark.ErrorMessage = Resources.Message.RemarksRequired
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

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    txtRequestCategory.Value = Request.QueryString("cat")
    txtRequestSysNo.Value = Request.QueryString("reqid")
    txtEmpID.Value = Request.QueryString("eid")
    txtRequestStatus.Value = Request.QueryString("stat")
    If Request.QueryString("sb") = "1" Then
      pnlButton.Visible = False
    End If
    Dim strCurrentStatus As String = ""
    Dim objMessage As MessageObject = New MessageObject
    If txtRequestCategory.Value.ToUpper() = "ITEM" Then
      Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)
      strCurrentStatus = objRequestItem.Request_Status
    Else
      Dim objRequest As SystemAccess = SystemAccessManager.GetRequest(txtRequestSysNo.Value, objMessage)
      strCurrentStatus = objRequest.Request_Status
    End If
    If strCurrentStatus <> Request.QueryString("stat") Then
      pnlButton.Visible = False
    End If


    Dim str As String = ""
    str = str & "document.getElementById('divwaiting').style.display = 'block'"
    btnApprove.Attributes.Add("onClick", "this.disabled = true; this.className='cssButtonMidDisabled'; " + ClientScript.GetPostBackEventReference(btnApprove, Nothing) + "; document.getElementById('" & btnReject.ClientID & "').disabled = true; document.getElementById('" & btnReject.ClientID & "').className='cssButtonMidDisabled';" & str)

    Dim strScript As String = ""
    btnReject.Attributes.Add("onClick", "this.disabled = true; this.className='cssButtonMidDisabled'; " + ClientScript.GetPostBackEventReference(btnReject, Nothing) + "; document.getElementById('" & btnApprove.ClientID & "').disabled = true; document.getElementById('" & btnApprove.ClientID & "').className='cssButtonMidDisabled';" & str)
    View()

  End Sub



#End Region


#Region "Button Action"



  Protected Sub btnReject_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim i As Integer = 0
    Dim objMessage As MessageObject = New MessageObject
    If txtRemark.Text = "" Then Exit Sub
    lblError.Text = ""
    If txtRequestCategory.Value.ToUpper = "ITEM" Then
      Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)
      If txtRequestStatus.Value <> objRequestItem.Request_Status Then
        mpeUpdatedApproval.Show()
      Else
        objRequestItem.Remark = txtRemark.Text
        objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
        objRequestItem.Request_SysNo = txtRequestSysNo.Value
        objRequestItem.Previous_Status = objRequestItem.Request_Status
        objRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected

        'UpdateRequestItemRemark(objRequestItem, objMessage)

        RequestItemManager.UpdateRequestStatus(objRequestItem)
        Dim strClose As String = "<script language='javascript'> self.opener.location.reload();self.close();</script>" & vbCrLf
        ClientScript.RegisterStartupScript(Me.GetType, "", strClose)
      End If
      
    ElseIf txtRequestCategory.Value.ToUpper = "SYSTEM" Then


      Dim objRequest As SystemAccess = SystemAccessManager.GetRequest(txtRequestSysNo.Value, objMessage)
      If txtRequestStatus.Value <> objRequest.Request_Status Then
        mpeUpdatedApproval.Show()
      Else
        objRequest.Remark = txtRemark.Text
        objRequest.Company_Code = GeneralManager.GetCurrentCompanyCode
        objRequest.Request_ID = txtRequestSysNo.Value
        objRequest.Previous_Status = objRequest.Request_Status

        objRequest.Request_Status = GeneralManager.GetRequestStatusRejected


        SystemAccessManager.UpdateRequestStatus(objRequest, txtRemark.Text)
        Dim strClose As String = "<script language='javascript'> self.opener.location.reload();self.close();</script>" & vbCrLf
        ClientScript.RegisterStartupScript(Me.GetType, "", strClose)
      End If
     
    End If



  End Sub

  Protected Sub btnApprove_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim i As Integer = 0
    Dim objMessage As MessageObject = New MessageObject
    Dim blnShowTopManagement As Boolean = False
    If txtRequestCategory.Value.ToUpper = "ITEM" Then
      Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)

      If txtRequestStatus.Value <> objRequestItem.Request_Status Then
        mpeUpdatedApproval.Show()
      Else
        blnShowTopManagement = RequestItemManager.CheckRequiredTopManagementApproval(txtRequestSysNo.Value, objMessage)
        objRequestItem.Remark = txtRemark.Text
        objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
        objRequestItem.Request_SysNo = txtRequestSysNo.Value
        objRequestItem.Previous_Status = objRequestItem.Request_Status

        If objRequestItem.Request_Category = GeneralManager.GetRequestBankToken Then
          If objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
            objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
          ElseIf objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
            objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval
          Else
            objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
          End If
        Else
          If objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval And blnShowTopManagement Then
            objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval
          Else
            objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
          End If
        End If


        RequestItemManager.UpdateRequestStatus(objRequestItem)
        Dim strClose As String = "<script language='javascript'> self.opener.location.reload();self.close();</script>" & vbCrLf
        ClientScript.RegisterStartupScript(Me.GetType, "", strClose)
      End If

    ElseIf txtRequestCategory.Value.ToUpper = "SYSTEM" Then

  
      Dim objRequest As SystemAccess = SystemAccessManager.GetRequest(txtRequestSysNo.Value, objMessage)
      If txtRequestStatus.Value <> objRequest.Request_Status Then
        mpeUpdatedApproval.Show()
      Else
        objRequest.Remark = txtRemark.Text
        objRequest.Company_Code = GeneralManager.GetCurrentCompanyCode
        objRequest.Request_ID = txtRequestSysNo.Value
        objRequest.Previous_Status = objRequest.Request_Status
        If objRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval And objRequest.Approver2_By <> "" Then
          objRequest.Request_Status = GeneralManager.GetRequestStatusPendingAccountApproval

        ElseIf objRequest.Request_Status = GeneralManager.GetRequestStatusPendingAccountApproval Or _
               objRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
          objRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval

        Else
          objRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        End If

        SystemAccessManager.UpdateRequestStatus(objRequest, txtRemark.Text)
                ApprovalManager.TransferEffectiveUser(True, objMessage, "", objRequest.System_Code)
                Dim strClose As String = "<script language='javascript'> self.opener.location.reload();self.close();</script>" & vbCrLf
        ClientScript.RegisterStartupScript(Me.GetType, "", strClose)
      End If

    End If

  End Sub

#End Region


#Region "Sub / Function"
  Protected Sub View()
    Dim objApproval As Approval = ApprovalManager.GetRequestForm(Request.QueryString("reqid"), Nothing)
    If objApproval Is Nothing Then
      Dim embed As String = "<object data=""{0}{1}"" type=""application/pdf"" width=""100%"" height=""480px"">"
      embed += GeneralManager.GetPDFNotFoundRemark()
      embed += "</object>"
      ltEmbed.Text = String.Format(embed, ResolveUrl("~/handler/FormHandler.ashx?reqid="), Request.QueryString("reqid"))
    Else
      Dim embed As String = "<object data=""{0}{1}"" type=""application/pdf"" width=""100%"" height=""480px"">"
      embed += "If you are unable to view file, you can download from <a href = ""{0}{1}&download=1"">here</a>"
      embed += " or download <a target = ""_blank"" href = ""http://get.adobe.com/reader/"">Adobe PDF Reader</a> to view the file."
      embed += "</object>"
      ltEmbed.Text = String.Format(embed, ResolveUrl("~/handler/FormHandler.ashx?reqid="), Request.QueryString("reqid"))
    End If
   
  End Sub

  Protected Sub UpdateRequestItemRemark(ByVal rObjRequestItem As RequestItem, ByVal rObjMessage As MessageObject)
    Dim objRequestRemarks As RequestItem

    objRequestRemarks = Nothing
    objRequestRemarks = RequestItemManager.GetRequestItemRemark(rObjRequestItem.Request_SysNo, GeneralManager.GetItemProviderITCode, rObjMessage)
    If ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, rObjRequestItem.Request_SysNo) Then
      RequestItemManager.UpdateRequestItemRemarksStatus(rObjRequestItem.Request_SysNo, objRequestRemarks.Provider_Code, "")
    End If

    objRequestRemarks = Nothing
    objRequestRemarks = RequestItemManager.GetRequestItemRemark(rObjRequestItem.Request_SysNo, GeneralManager.GetItemProviderHRCode, rObjMessage)
    If ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, rObjRequestItem.Request_SysNo) Then
      RequestItemManager.UpdateRequestItemRemarksStatus(rObjRequestItem.Request_SysNo, objRequestRemarks.Provider_Code, "")
    End If

    objRequestRemarks = Nothing
    objRequestRemarks = RequestItemManager.GetRequestItemRemark(rObjRequestItem.Request_SysNo, GeneralManager.GetItemProviderCorporateSecretaryCode, rObjMessage)
    If ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, rObjRequestItem.Request_SysNo) Then
      RequestItemManager.UpdateRequestItemRemarksStatus(rObjRequestItem.Request_SysNo, objRequestRemarks.Provider_Code, "")
    End If


  End Sub
#End Region

End Class
