
Partial Class popup_pages_ViewRequestForm
    Inherits System.Web.UI.Page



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
      lblCancelRequestTitle.Text = Resources.Caption.Confirmation
      litReactivateUserConfirmation.Text = Resources.Message.CancelRequestConfirmation
      btnCancelRequestOK.Text = Resources.Caption.ButtonOK
      btnCancelRequestCancel.Text = Resources.Caption.ButtonCancel
      btnCancel.Text = Resources.Caption.ButtonCancelRequest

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


     udcRequestStatus.Request_SysNo = txtRequestSysNo.Value
    udcRequestStatus.Request_Category = txtRequestCategory.Value

    View()
    Dim str As String = ""
    str = str & "document.getElementById('divwaiting').style.display = 'block'"
    Dim strScript As String = ""
    btnCancel.Attributes.Add("onClick", "this.disabled = true; this.className='cssButtonSemiLongDisabled'; " + ClientScript.GetPostBackEventReference(btnCancel, Nothing) + "; document.getElementById('" & btnCancel.ClientID & "').disabled = true; document.getElementById('" & btnCancel.ClientID & "').className='cssButtonSemiLongDisabled';" & str)

    Dim objMessage As MessageObject = New MessageObject
    If txtRequestCategory.Value.ToUpper = "ITEM" Then
      Dim objRequest As RequestItem = New RequestItem
      objRequest = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)
      If objRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
        pnlCancel.Visible = True
      Else
        pnlCancel.Visible = False
      End If
    Else
      Dim objRequest As SystemAccess = New SystemAccess
      objRequest = SystemAccessManager.GetRequest(txtRequestSysNo.Value, objMessage)
      If objRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
        pnlCancel.Visible = True
      Else
        pnlCancel.Visible = False
      End If
    End If
    

  End Sub



#End Region


#Region "Button Action"


  Protected Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click



        Dim objMessage As MessageObject = New MessageObject
        If txtRequestCategory.Value.ToUpper = "ITEM" Then
            ApprovalManager.Cancel_Approval("I", txtRequestSysNo.Value)
        Else
            ApprovalManager.Cancel_Approval("S", txtRequestSysNo.Value)
        End If

        Dim strClose As String = "<script language='javascript'> self.opener.location.reload();self.close();</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "", strClose)
  End Sub


#End Region


#Region "Sub / Function"
  Protected Sub View()
    Dim objApproval As Approval = ApprovalManager.GetRequestForm(Request.QueryString("reqid"), Nothing)
    Dim objForm As Approval = ApprovalManager.GetRequestForm(Request.QueryString("reqid"), Nothing)


    If objApproval Is Nothing Then
      pnlStatus.Visible = False
      Dim strwidth As String = "480"
      If pnlCancel.Visible = True Then strwidth = "360"
      'Dim embed As String = "<object data=""{0}{1}"" type=""application/pdf"" width=""100%"" height=""" & strwidth & "px"">"
      'embed += GeneralManager.GetPDFNotFoundRemark()
      'embed += "</object>"
      'ltEmbed.Text = String.Format(embed, ResolveUrl("~/handler/FormHandler.ashx?reqid="), Request.QueryString("reqid"))
      Dim embed As String = "<object width=""100%"" height=""" & strwidth & "px"">"
      embed += GeneralManager.GetPDFNotFoundRemark()
      embed += "</object>"
      ltEmbed.Text = String.Format(embed)
    Else
      Dim objMessage As MessageObject = New MessageObject
      Dim strHeight As String = "360"
      Dim lstAction As List(Of Approval) = ApprovalManager.GetRequestActions(Request.QueryString("reqid"), objMessage, "")
      If lstAction Is Nothing Then
        pnlStatus.Visible = False
        strHeight = "560"
      Else
        If lstAction.Count = 0 Then
          pnlStatus.Visible = False
          strHeight = "560"
        End If

      End If
      Dim embed As String = "<object data=""{0}{1}"" type=""application/pdf"" width=""100%"" height=""" & strHeight & "px"">"
      embed += "File Not Found"
      embed += "If you are unable to view file, you can download from <a href = ""{0}{1}&download=1"">here</a>"
      embed += " or download <a target = ""_blank"" href = ""http://get.adobe.com/reader/"">Adobe PDF Reader</a> to view the file."
      embed += "</object>"
      ltEmbed.Text = String.Format(embed, ResolveUrl("~/handler/FormHandler.ashx?reqid="), Request.QueryString("reqid"))
    End If

  End Sub

 #End Region

End Class
