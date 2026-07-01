Imports System.Collections.Generic

Partial Class BankTokenList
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
      
      btnSelect.Text = Resources.Caption._Select
      btnHandover.Text = Resources.Caption.HandoverItems
      Page.Title = Resources.Caption.ScreenItemBankTokenBrowse
 
      lblBankTokenRefNo.Text = Resources.Caption.TokenNumber & " / " & Resources.Caption.BankAccessCode
      lblEntityGroup.Text = Resources.Caption.Group
      lblExisting.Text = Resources.Caption.ExistingAccess
      lblNew.Text = Resources.Caption.NewAccess
      rfvBankToken.Text = Resources.Message.SelectTokenNoOrBankAccessCode
      lblHandoverTitle.Text = Resources.Caption.Confirmation

      gvwExisting.Columns(0).HeaderText = Resources.Caption.Company
      gvwExisting.Columns(1).HeaderText = Resources.Caption.Bank
      gvwExisting.Columns(2).HeaderText = Resources.Caption.BankLocation
      gvwExisting.Columns(3).HeaderText = Resources.Caption.Access 

      gvwNew.Columns(0).HeaderText = Resources.Caption.Company
      gvwNew.Columns(1).HeaderText = Resources.Caption.Bank
      gvwNew.Columns(2).HeaderText = Resources.Caption.BankLocation
      gvwNew.Columns(3).HeaderText = Resources.Caption.Access
      gvwNew.Columns(4).HeaderText = Resources.Caption.Action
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
    Dim strSysNo As String = ""
    Dim objHandover As HandoverItem = Nothing
    Dim objRequestItem As RequestItem = Nothing
    Dim objMessage As MessageObject = New MessageObject
    Dim strEmpID As String = ""

    If Request.QueryString("pv2") <> "" Then
      txtEntityGroup.Text = MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroup(Request.QueryString("pv2"), New MessageObject()).Description
      If Not String.IsNullOrEmpty(txtEntityGroup.Text) Then txtEntityGroup.ReadOnly = True
    End If
    If Request.QueryString("pv1") <> "" Then
      strSysNo = Request.QueryString("pv1")
      strEmpID = Request.QueryString("pv3")

      If strEmpID = "" Then
        dtsList.SelectParameters("rStrStatus").DefaultValue = GeneralManager.GetItemBankTokenStatusAvailable
        btnHandover.Visible = False
        mpeHandover.Enabled = False
        pnlHandover.Visible = False
      Else
        dtsList.SelectParameters("rStrStatus").DefaultValue = GeneralManager.GetItemBankTokenStatusIssued
        dtsList.SelectParameters("rStrEmpID").DefaultValue = strEmpID

      End If

      txtEmpID.Value = strEmpID
      txtRequestSysNo.Value = strSysNo
      dtsList.DataBind()

      'Load Bank Token Data and assign it to the gridview
      Dim lstBankTokenRequestList As List(Of RequestItem) = New List(Of RequestItem)
      lstBankTokenRequestList = RequestItemManager.GetBankTokenRequestList(txtRequestSysNo.Value)
      ViewState("lstBankTokenRequestList") = lstBankTokenRequestList
      gvwNew.DataSource = lstBankTokenRequestList
      gvwNew.DataBind()


    End If
  End Sub

#End Region


#Region "Button Action"
 

  Protected Sub btnHandover_Click(sender As Object, e As EventArgs) Handles btnHandover.Click

  End Sub
#End Region


#Region "Sub / Function"


  Protected Sub SelectedItem()
    Dim objItem As ItemBankToken
    Dim str As String = ""
    Dim strDesc As String = ""
    Dim intRequestBankToken As Integer = 0

    If lstBankToken.Items.Count = 0 Then
      btnSelect.Attributes.Add("onclick", "javascript:setParentWindowValue('" & lstBankToken.SelectedValue & "','" & Resources.Caption._Select & "','" & strDesc.Replace("'", "\\'") & "','" & lstBankToken.Text & "');")
      btnSelect.Visible = False

      litHandover.Text = Resources.Message.ContinueToProcessing
      btnHandoverOK.Attributes.Add("onclick", "javascript:setParentWindowValue('1','" & Resources.Caption.HandoverItems & "','" & strDesc.Replace("'", "\\'") & "','" & lstBankToken.Text & "');")

    Else
      Dim lstItem As List(Of ItemBankToken) = ItemBankTokenManager.GetItemBankTokenList("", "", "", txtEntityGroup.Text, lstBankToken.SelectedItem.Text, txtEmpID.Value, "", New MessageObject(), "")

      If lstItem.Count > 0 Then
        objItem = lstItem.Item(0)
        If objItem.IsPassword = GeneralManager.GetYesCode Then
          str = GeneralManager.GetGlobalResourceObject("Caption", "BankAccessCode", GeneralManager.GetENLanguage)
        Else : str = GeneralManager.GetGlobalResourceObject("Caption", "TokenNumber", GeneralManager.GetENLanguage)
        End If
        strDesc = strDesc & str & ": " & lstBankToken.SelectedItem.Text & "<br/> "
        strDesc = strDesc & GeneralManager.GetGlobalResourceObject("Caption", "CompanyGroup", GeneralManager.GetENLanguage) & ": " & objItem.EntityGroup_Desc & "<br/> "
      End If

      btnSelect.Visible = True
      btnSelect.Attributes.Add("onclick", "javascript:setParentWindowValue('" & lstBankToken.SelectedValue & "','" & Resources.Caption._Select & "','" & strDesc.Replace("'", "\\'") & "','" & lstBankToken.Text & "');")

      
      Dim blnRemovalRequest As Boolean
      Dim blnEmpty As Boolean
      blnRemovalRequest = True
      blnEmpty = True

      'get requested token detail
      Dim lstBankTokenRequestList As List(Of RequestItem) = New List(Of RequestItem)
      If ViewState("lstBankTokenRequestList") IsNot Nothing Then
        lstBankTokenRequestList = ViewState("lstBankTokenRequestList")
      Else
        lstBankTokenRequestList = RequestItemManager.GetBankTokenRequestList(txtRequestSysNo.Value)
      End If

      For Each obj As RequestItem In lstBankTokenRequestList
        If obj.BankToken_CompanyGroup_Code = Request.QueryString("pv2") Then 
          If obj.BankToken_Action_Code <> GeneralManager.GetRequestBankTokenActionRemove Then 
            blnRemovalRequest = False
          Else
            intRequestBankToken = intRequestBankToken + 1
          End If

        End If
      Next

      If lstBankToken.SelectedValue <> "" Then 
        If blnRemovalRequest Then
          'get existing token detail
          Dim lstBankTokenDetail As List(Of ItemBankTokenDetail)
          If ViewState("lstBankTokenDetail") IsNot Nothing Then
            lstBankTokenDetail = ViewState("lstBankTokenDetail")
          Else
            lstBankTokenDetail = ItemBankTokenManager.GetItemBankTokenDetailList(lstBankToken.SelectedValue, Request.QueryString("pv2"), Nothing, "", True)
          End If

          If lstBankTokenDetail.Count <> intRequestBankToken Then
            blnEmpty = False
            'Else
            '  For i As Integer = 0 To lstBankTokenDetail.Count - 1
            '    If lstBankTokenDetail(i).GroupDetail_SysNo <> lstBankTokenRequestList(i).BankToken_GroupDetail_SysNo Then
            '      blnEmpty = False
            '      Exit For
            '    End If
            '    i = i + 1
            '  Next
          End If
        End If

        If blnRemovalRequest And blnEmpty Then
          litHandover.Text = Resources.Message.TokenHasNoAccess
        Else
          litHandover.Text = Resources.Message.ContinueToHandoverReturn
        End If
        ''''' 
        btnHandoverOK.Attributes.Add("onclick", "javascript:setParentWindowValue('" & lstBankToken.SelectedValue & "','" & Resources.Caption.HandoverItems & "','" & strDesc.Replace("'", "\\'") & "','" & lstBankToken.Text & "');")

      Else
        If blnRemovalRequest Then
          litHandover.Text = Resources.Message.AllRequestedAccessIsRemoval
        Else
          litHandover.Text = Resources.Message.ContinueToProcessing
        End If
        btnHandoverOK.Attributes.Add("onclick", "javascript:setParentWindowValue('" & 1 & "','" & Resources.Caption.HandoverItems & "','" & strDesc.Replace("'", "\\'") & "','" & lstBankToken.Text & "');")
      End If
      End If
  End Sub

  Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim strValue As String = ""
    Dim lst As DropDownList = CType(lstBankToken, DropDownList)
    If lst.Items.Count > 1 Then
      If lst.Items(0).Value <> "" Then
        If txtBankTokenSysNo.Value = "" Then Call GeneralManager.AddBlankDropDown(lst, "")
      End If
    Else
      Call GeneralManager.AddBlankDropDown(lst, "")
    End If

    SelectedItem()

  End Sub

  Protected Sub dtsList_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsList.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

  Protected Sub lstBankToken_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstBankTokenDetail As List(Of ItemBankTokenDetail)
    If txtBankTokenSysNo.Value = lstBankToken.SelectedValue Then Exit Sub

    txtBankTokenSysNo.Value = lstBankToken.SelectedValue
    lstBankTokenDetail = ItemBankTokenManager.GetItemBankTokenDetailList(txtBankTokenSysNo.Value, Request.QueryString("pv2"), Nothing, "", True)
    ViewState("lstBankTokenDetail") = lstBankTokenDetail
    gvwExisting.DataSource = lstBankTokenDetail
    gvwExisting.DataBind()

    SelectedItem()

  End Sub

  Protected Sub gvwNew_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvwNew.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim txtEntityGroupCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtEntityGroupCode"), HiddenField)
      If txtEntityGroupCode.Value <> Request.QueryString("pv2") Then e.Row.Visible = False
    End If
  End Sub

#End Region



End Class
