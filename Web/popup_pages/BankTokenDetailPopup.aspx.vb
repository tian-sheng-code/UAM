
Imports System.IO
Imports System.Collections.Generic
Imports AjaxControlToolkit

Public Class popup_pages_BankTokenDetailPopup
  Inherits BasePage

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
    Call CheckParameter()
    Call SetHandler()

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
      If Request.QueryString("id") IsNot Nothing Then
        If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) Then

          Call SetUserInterfaceLanguage()
          Call SetBrowserCompatibility()
          Call SetAuthorization()
          Call ExecutePageLoad()

        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()

    '-----------------------------------------------------------------------------------------
    '---  1. This section loads init box.                                                  ---
    '-----------------------------------------------------------------------------------------

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then



      '--- Set Language
      lblItem.Text = Resources.Caption.Item
      txtItem.Text = Resources.Caption.ItemBankTokenDescription
      lblEntityGroup.Text = Resources.Caption.MasterBankTokenEntityGroupDescription
      lblDetail.Text = Resources.Caption.Details
      lblRequestHistory.Text = Resources.Caption.ItemRequestForm
      chkPassword.Text = Resources.Caption.BankAccessCode

      lblStatus.Text = Resources.Caption.Status

      gvwDetail.Columns(0).HeaderText = Resources.Caption.Company
      gvwDetail.Columns(1).HeaderText = Resources.Caption.Bank
      gvwDetail.Columns(2).HeaderText = Resources.Caption.BankLocation
      gvwDetail.Columns(3).HeaderText = Resources.Caption.Access
      gvwDetail.EmptyDataText = Resources.Message.GridNoRecord

      If chkPassword.Checked Then
        lblBankTokenRefNo.Text = Resources.Caption.BankAccessCode
      Else
        lblBankTokenRefNo.Text = Resources.Caption.TokenNumber
      End If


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

  Private Sub SetAuthorization()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures enablement of objects are set properly.                   ---
    '---  2. Please note that the rest of the Check Restriction are controlled in          ---
    '---     Sub btnLockModeMaster_Click                                                   ---
    '-----------------------------------------------------------------------------------------


  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = New MessageObject
    Dim objItemBankToken As ItemBankToken = ItemBankTokenManager.GetItemBankToken(Request.QueryString("id"), objMessage)

    txtEntityGroupDisplay.Text = objItemBankToken.EntityGroup_Desc
    txtEntityGroup.Text = objItemBankToken.EntityGroup_Code
    txtBankTokenRefNo.Text = objItemBankToken.BankToken_RefNo
    If objItemBankToken.IsPassword = GeneralManager.GetYesCode Then
      chkPassword.Checked = True
    Else
      chkPassword.Checked = False
    End If
    txtlstStatus.Value = objItemBankToken.Status
    lstStatus.DataBind()
    'lstStatus.SelectedValue = objItemBankToken.Status
    txtIssuedTo.Text = objItemBankToken.Emp_ID & " - " & objItemBankToken.Emp_Name
    SetDetailList()
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), False)

  End Sub

#End Region


#Region "Button Action"

  Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub


#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("ItemBankTokenBrowse.aspx")

  End Sub


  Protected Sub gvwDetail_RowDataBound(sender As Object, e As GridViewRowEventArgs)
    If e.Row.RowType = DataControlRowType.Header Then
      e.Row.Cells(0).Text = Resources.Caption.Company
      e.Row.Cells(1).Text = Resources.Caption.Bank
      e.Row.Cells(2).Text = Resources.Caption.BankLocation
      e.Row.Cells(3).Text = Resources.Caption.Access
    End If
  End Sub


  Protected Sub gvwRequest_RowDataBound(sender As Object, e As GridViewRowEventArgs)
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim objRequest As RequestItem = CType(e.Row.DataItem, RequestItem)
      Dim strScript As String = ""

      Dim btnView As LinkButton = CType(e.Row.Cells(0).FindControl("btnView"), LinkButton)
      btnView.Text = objRequest.Request_RefNo
      strScript = ""
      strScript = strScript & "window.open("
      strScript = strScript & "'ViewRequestForm.aspx?"
      strScript = strScript & "reqid=" & objRequest.Request_SysNo & "&"
      strScript = strScript & "cat=" & "Item" & "&"
      strScript = strScript & "eid=" & Request.QueryString("id") & "&"
      strScript = strScript & "sb=" & 1 & "',"
      strScript = strScript & "'Details',"
      strScript = strScript & "'width=800px,"
      strScript = strScript & "height=600px',"
      strScript = strScript & "'scrollbars=no, menubar=no, toolbar=no, statusbar=no, resizable=yes, location=no'); "
      btnView.Attributes.Add("OnClick", strScript)
    End If
  End Sub


  Protected Sub SetDetailList()


    Dim lstBankTokenDetail As List(Of ItemBankTokenDetail)
    Dim lstRequest As List(Of RequestItem)
    If txtEntityGroupDisplay.Text <> "" Then
      lstBankTokenDetail = ItemBankTokenManager.GetItemBankTokenDetailList(Request.QueryString("id"), txtEntityGroup.Text, Nothing, "")
      gvwDetail.DataSource = lstBankTokenDetail
      gvwDetail.DataBind()

    End If

        lstRequest = ItemBankTokenManager.GetRequestItemBankToken(Request.QueryString("id"), txtEntityGroup.Text, Request.QueryString("eid"), Nothing)
        gvwRequestHistory.DataSource = lstRequest
    gvwRequestHistory.DataBind()

  End Sub
#End Region

#Region "Other Events"


  Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lst As DropDownList = CType(sender, DropDownList)

    Dim txt As HiddenField = CType(lst.Parent.FindControl("txt" & lst.ID), HiddenField)
    If txt Is Nothing Then
      GeneralManager.AddBlankDropDown(lst, lst.SelectedValue)
    Else
      Try
        GeneralManager.AddBlankDropDown(lst, txt.Value)
      Catch ex As Exception
        Dim strDesc As String = String.Empty

        If lst.ID = "lstEntityGroup" Then strDesc = MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroup(txt.Value, Nothing).Description
        If lst.ID = "lstStatus" Then strDesc = MasterManager.GetMaster(txt.Value, "SYSITEMBANKTOKENHEADSTATUS", Nothing).Description
        lst.Items.Add(New ListItem(strDesc, txt.Value))
        lst.SelectedIndex = lst.Items.Count - 1
      End Try
    End If

  End Sub

#End Region


#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    'Call UserManager.GetIsRestrictedAccess("IBTH002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    'Call UserManager.GetIsRestrictedAccess("IBTH003", False)

  End Sub




#End Region

End Class

