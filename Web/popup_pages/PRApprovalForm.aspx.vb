
Partial Class PRApprovalForm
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
      lblRemark.Text = Resources.Caption.Remarks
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
    txtHandoverSysNo.Value = Request.QueryString("hoid")
    txtEmpID.Value = Request.QueryString("eid")
    If Request.QueryString("sb") = "1" Then
      pnlButton.Visible = False
    End If
    Dim strCurrentStatus As String = ""
    Dim objMessage As MessageObject = New MessageObject
    'If txtRequestCategory.Value.ToUpper() = "ITEM" Then
    '  Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)
    '  strCurrentStatus = objRequestItem.Request_Status
    'Else
    '  Dim objRequest As SystemAccess = SystemAccessManager.GetRequest(txtRequestSysNo.Value, objMessage)
    '  strCurrentStatus = objRequest.Request_Status
    'End If
    'If strCurrentStatus <> Request.QueryString("stat") Then
    '  pnlButton.Visible = False
    'End If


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

    Dim strClose As String = "<script language='javascript'> self.opener.location.reload();self.close();</script>" & vbCrLf

    If UpdateHandoverItem("reject") Then ClientScript.RegisterStartupScript(Me.GetType, "", strClose)

    'If txtRequestCategory.Value.ToUpper = "ITEM" Then
    '  Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)
    '  If txtRequestStatus.Value <> objRequestItem.Request_Status Then
    '    mpeUpdatedApproval.Show()
    '  Else
    '    objRequestItem.Remark = txtRemark.Text
    '    objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
    '    objRequestItem.Request_SysNo = txtRequestSysNo.Value
    '    objRequestItem.Previous_Status = objRequestItem.Request_Status
    '    objRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected

    '    'UpdateRequestItemRemark(objRequestItem, objMessage)

    '    RequestItemManager.UpdateRequestStatus(objRequestItem)
    '    Dim strClose As String = "<script language='javascript'> self.opener.location.reload();self.close();</script>" & vbCrLf
    '    ClientScript.RegisterStartupScript(Me.GetType, "", strClose)
    '  End If

    'ElseIf txtRequestCategory.Value.ToUpper = "SYSTEM" Then


    '  Dim objRequest As SystemAccess = SystemAccessManager.GetRequest(txtRequestSysNo.Value, objMessage)
    '  If txtRequestStatus.Value <> objRequest.Request_Status Then
    '    mpeUpdatedApproval.Show()
    '  Else
    '    objRequest.Remark = txtRemark.Text
    '    objRequest.Company_Code = GeneralManager.GetCurrentCompanyCode
    '    objRequest.Request_ID = txtRequestSysNo.Value
    '    objRequest.Previous_Status = objRequest.Request_Status

    '    objRequest.Request_Status = GeneralManager.GetRequestStatusRejected


    '    SystemAccessManager.UpdateRequestStatus(objRequest, txtRemark.Text)
    '    Dim strClose As String = "<script language='javascript'> self.opener.location.reload();self.close();</script>" & vbCrLf
    '    ClientScript.RegisterStartupScript(Me.GetType, "", strClose)
    '  End If

    'End If



  End Sub
  Protected Sub btnApprove_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim i As Integer = 0
    Dim objMessage As MessageObject = New MessageObject
    Dim blnShowTopManagement As Boolean = False
    Dim strClose As String = "<script language='javascript'> self.opener.location.reload();self.close();</script>" & vbCrLf

    If UpdateHandoverItem("approve") Then ClientScript.RegisterStartupScript(Me.GetType, "", strClose)

    'If txtRequestCategory.Value.ToUpper = "ITEM" Then
    '  Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)

    '  If txtRequestStatus.Value <> objRequestItem.Request_Status Then
    '    mpeUpdatedApproval.Show()
    '  Else
    '    blnShowTopManagement = RequestItemManager.CheckRequiredTopManagementApproval(txtRequestSysNo.Value, objMessage)
    '    objRequestItem.Remark = txtRemark.Text
    '    objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
    '    objRequestItem.Request_SysNo = txtRequestSysNo.Value
    '    objRequestItem.Previous_Status = objRequestItem.Request_Status

    '    If objRequestItem.Request_Category = GeneralManager.GetRequestBankToken Then
    '      If objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
    '        objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
    '      ElseIf objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
    '        objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingCorpSecApproval
    '      Else
    '        objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
    '      End If
    '    Else
    '      If objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval And blnShowTopManagement Then
    '        objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval
    '      Else
    '        objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
    '      End If
    '    End If


    '    RequestItemManager.UpdateRequestStatus(objRequestItem)
    '    Dim strClose As String = "<script language='javascript'> self.opener.location.reload();self.close();</script>" & vbCrLf
    '    ClientScript.RegisterStartupScript(Me.GetType, "", strClose)
    '  End If

    'ElseIf txtRequestCategory.Value.ToUpper = "SYSTEM" Then


    '  Dim objRequest As SystemAccess = SystemAccessManager.GetRequest(txtRequestSysNo.Value, objMessage)
    '  If txtRequestStatus.Value <> objRequest.Request_Status Then
    '    mpeUpdatedApproval.Show()
    '  Else
    '    objRequest.Remark = txtRemark.Text
    '    objRequest.Company_Code = GeneralManager.GetCurrentCompanyCode
    '    objRequest.Request_ID = txtRequestSysNo.Value
    '    objRequest.Previous_Status = objRequest.Request_Status
    '    If objRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval And objRequest.Approver2_By <> "" Then
    '      objRequest.Request_Status = GeneralManager.GetRequestStatusPendingAccountApproval

    '    ElseIf objRequest.Request_Status = GeneralManager.GetRequestStatusPendingAccountApproval Or
    '           objRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
    '      objRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval

    '    Else
    '      objRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
    '    End If

    '    SystemAccessManager.UpdateRequestStatus(objRequest, txtRemark.Text)
    '    ApprovalManager.TransferEffectiveUser(True, objMessage)
    '    Dim strClose As String = "<script language='javascript'> self.opener.location.reload();self.close();</script>" & vbCrLf
    '    ClientScript.RegisterStartupScript(Me.GetType, "", strClose)
    '  End If

    'End If

  End Sub

#End Region

#Region "Sub / Function"
  Protected Sub View()
    Dim objMessage As New MessageObject
    'Dim objHandover As HandoverItem = HandoverItemManager.GetHandoverItem(txtHandoverSysNo.Value, objMessage)
    'Dim objApproval As Approval = ApprovalManager.GetRequestForm(Request.QueryString("reqid"), Nothing)
    'Dim lstPara As New Dictionary(Of String, String)
    'lstPara.Add("RequestSysNo", objHandover.Request_SysNo)
    'lstPara.Add("para1", objHandover.Handover_SysNo)
    'lstPara.Add("Popup", True)
    'Dim objApproval As Approval = ReportManager.GetReportFile("PR", "PURCHASE_FORM", lstPara)
    Dim objApproval As Approval = New Approval()
    objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode()
    objApproval.Content_Type = "application/pdf"
    objApproval.Request_Sys_No = Request.QueryString("reqid")
    If objApproval Is Nothing Then
      Dim embed As String = "<object data=""{0}"" type=""application/pdf"" width=""100%"" height=""480px"">"
      embed += GeneralManager.GetPDFNotFoundRemark()
      embed += "</object>"
      'ltEmbed.Text = String.Format(embed, ResolveUrl("~/handler/FormHandler.ashx?reqid="), Request.QueryString("reqid"))
      ltEmbed.Text = String.Format(embed)
    Else
      Dim embed As String = "<object data=""{0}{1}"" type=""application/pdf"" width=""100%"" height=""480px"">"
      embed += "If you are unable to view file, you can download from <a href = ""{0}{1}&download=1"">here</a>"
      embed += " or download <a target = ""_blank"" href = ""http://get.adobe.com/reader/"">Adobe PDF Reader</a> to view the file."
      embed += "</object>"
      ltEmbed.Text = String.Format(embed, ResolveUrl("~/handler/FormHandler.ashx?hoid="), txtHandoverSysNo.Value)
      'ltEmbed.Text = String.Format(embed, objApproval.File_Content, objHandover.Handover_SysNo)
    End If

  End Sub

  'Protected Sub UpdateRequestItemRemark(ByVal rObjRequestItem As RequestItem, ByVal rObjMessage As MessageObject)
  '  Dim objRequestRemarks As RequestItem

  '  objRequestRemarks = Nothing
  '  objRequestRemarks = RequestItemManager.GetRequestItemRemark(rObjRequestItem.Request_SysNo, GeneralManager.GetItemProviderITCode, rObjMessage)
  '  If ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, rObjRequestItem.Request_SysNo) Then
  '    RequestItemManager.UpdateRequestItemRemarksStatus(rObjRequestItem.Request_SysNo, objRequestRemarks.Provider_Code, "")
  '  End If

  '  objRequestRemarks = Nothing
  '  objRequestRemarks = RequestItemManager.GetRequestItemRemark(rObjRequestItem.Request_SysNo, GeneralManager.GetItemProviderHRCode, rObjMessage)
  '  If ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, rObjRequestItem.Request_SysNo) Then
  '    RequestItemManager.UpdateRequestItemRemarksStatus(rObjRequestItem.Request_SysNo, objRequestRemarks.Provider_Code, "")
  '  End If

  '  objRequestRemarks = Nothing
  '  objRequestRemarks = RequestItemManager.GetRequestItemRemark(rObjRequestItem.Request_SysNo, GeneralManager.GetItemProviderCorporateSecretaryCode, rObjMessage)
  '  If ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, rObjRequestItem.Request_SysNo) Then
  '    RequestItemManager.UpdateRequestItemRemarksStatus(rObjRequestItem.Request_SysNo, objRequestRemarks.Provider_Code, "")
  '  End If


  'End Sub
  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstPopupPage As PopupMasterPage = Me.Master
    mstPopupPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Private Function UpdateHandoverItem(ByVal rStrAction As String) As Boolean
    Dim objMessage As New MessageObject
    Dim blnPRApproved As Boolean = False

    'update handoveritem
    Dim objHandoverItem As HandoverItem = HandoverItemManager.GetHandoverItem(txtHandoverSysNo.Value, objMessage)
    objHandoverItem.HandoverItem_Detail = HandoverItemManager.GetHandoverItemDetails(txtHandoverSysNo.Value, "", objMessage, "")
    Dim strActionCode As String = ""
    Dim strJSONItemList As String = objHandoverItem.ConvertToJSON({GeneralManager.GetHandoverItemDetailStatusPendingPRReview, GeneralManager.GetHandoverItemDetailStatusPendingPRApproval}.ToList())

    For Each objItem As HandoverItem In objHandoverItem.HandoverItem_Detail
      'check 
      Dim strCurrentItemStatus As String = objItem.ItemDetail_Status
      objItem.Proc_RequiredApproval = True
      objItem.Send_Email = True
      Select Case rStrAction.ToLower()
        Case "approve"
          If strCurrentItemStatus = GeneralManager.GetHandoverItemDetailStatusPendingPRReview Then
            'objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPendingPRApproval
            objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPurchasing
            blnPRApproved = True

            strActionCode = GeneralManager.GetApprovalActionITReviewerApproved

            'ElseIf strCurrentItemStatus = GeneralManager.GetHandoverItemDetailStatusPendingPRApproval Then
            '  objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPurchasing
            '  blnPRApproved = True
            '  strActionCode = GeneralManager.GetApprovalActionITHODApproved
          Else
            objItem.Proc_RequiredApproval = False 'existing item
            objItem.Send_Email = False
          End If
        Case "reject"
          If strCurrentItemStatus = GeneralManager.GetHandoverItemDetailStatusPendingPRReview Then
            strActionCode = GeneralManager.GetApprovalActionITReviewerRejected
            objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusProcessing

            'ElseIf strCurrentItemStatus = GeneralManager.GetHandoverItemDetailStatusPendingPRApproval Then
            '  strActionCode = GeneralManager.GetApprovalActionITHODRejected
            '  objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusProcessing

          Else
            objItem.Proc_RequiredApproval = False 'existing item
            objItem.Send_Email = False
          End If
      End Select

    Next

    objMessage = HandoverItemManager.InsertUpdateHandoverItem(objHandoverItem)
    If objMessage.MsgType <> "" Then
      Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
    Else
      'insert approval action
      Dim objMessageAction As New MessageObject
      Dim objApprovalAction As Approval = New Approval
      objApprovalAction.Handover_SysNo = objMessage.ReturnKey
      objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
      objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
      objApprovalAction.Action_Remarks = txtRemark.Text
      objApprovalAction.Action_Code = strActionCode
      objApprovalAction.Item_List = strJSONItemList
      objMessageAction = PRManager.InsertApprovalAction(objApprovalAction, objHandoverItem)
      If objMessageAction.MsgType <> "" Then
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
      End If
    End If
    Return True

  End Function
#End Region

End Class
