Imports System.Collections.Generic
Partial Class RptEmployeeItem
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
    '---  1. This section ensures parameters are correctly passed.                        ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      Dim objMessage As MessageObject = New MessageObject
      Dim objRequester As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequester, objMessage)
      Dim blnAllowFilter As Boolean = Not UserManager.GetIsRestrictedAccess("EMHD024", True)
      Dim strReportingTo As String = ""
      Dim strHOD As String = ""
      If objRequester IsNot Nothing Then 'And Not blnAllowFilter Then

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(GeneralManager.GetCurrentUserID, objMessage)
        If objEmployee IsNot Nothing Then
          If objEmployee.PositionType_Code = "HOD" Then
            strHOD = GeneralManager.GetCurrentUserID
          Else
            strReportingTo = GeneralManager.GetCurrentUserID
          End If
        Else
          strReportingTo = GeneralManager.GetCurrentUserID
        End If


      End If

      Dim lstEmployeeList As List(Of Employee) = New List(Of Employee)
      lstEmployeeList = EmployeeManager.GetEmployees("", "", "", "", "", "A", strReportingTo, strHOD, "", "", objMessage, "")
      lstEmployee.DataSource = lstEmployeeList
      lstEmployee.DataValueField = "Employee_ID"
      lstEmployee.DataTextField = "Employee_Name"
      lstEmployee.DataBind() 

      lstItemCategory.DataSource = MasterManager.GetMasters("", "", GeneralManager.GetStatusActive, "MASTERITEMCATEGORY", objMessage, "")
      lstItemCategory.DataValueField = "code"
      lstItemCategory.DataTextField = "description"
      lstItemCategory.DataBind()
 
      'Dim lstStatusRequest As List(Of Master) = MasterManager.GetMasters(Nothing, Nothing, GeneralManager.GetStatusActive, "SYSREQUESTSTATUS", objMessage, Nothing)
      'Dim lstStatusHandover As List(Of Master) = MasterManager.GetMasters(Nothing, Nothing, GeneralManager.GetStatusActive, "SYSHANDOVERITEMDETAILSTATUS", objMessage, Nothing)

      'For Each obj In lstStatusHandover
      '  lstStatusRequest.Add(obj)
      'Next

      'lstStatus.DataSource = lstStatusRequest
      'lstStatus.DataValueField = "code"
      'lstStatus.DataTextField = "description"
      'lstStatus.DataBind()


    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then
      If Not IsPostBack Then

        '--- Set Language

        'lblEmployeeID.Text = Resources.Caption.EmployeeID 
        lblEmployeeName.Text = Resources.Caption.EmployeeName 
        lstItemCategory.Text = Resources.Caption.ItemCategory
        lblItemCategory.Text = Resources.Caption.ItemCategory

        'lstStatus.Text = Resources.Caption.Status
        btnPrint.Text = Resources.Caption.ButtonPrint
         
        lblPageTitle.Text = Resources.Caption.ScreenEmployeeItemReport
        Page.Title = Resources.Caption.ScreenEmployeeItemReport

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
    '-----------------------------------------------------------------------------------------

    Call CheckRestriction_BrowseMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------


  End Sub

#End Region

#Region "Button Action"
  Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=EMPLOYEEITEM_REPORT" & "&Para_EmpID=" & lstEmployee.SelectedValue & "&Para_ItemCategory=" & lstItemCategory.SelectedValue & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf


    ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

  End Sub
#End Region

#Region "Others"
  Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lst As DropDownList = New DropDownList
    lst = CType(sender, DropDownList)
    If lst.Items.Count > 0 Then
      If (lst.Items(0).Value <> "") Then
        Call GeneralManager.AddBlankDropDownAll(lst, "")
      End If
    Else
      Call GeneralManager.AddBlankDropDownAll(lst, "")
    End If

  End Sub
#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("EIRP001", False)

  End Sub
#End Region


End Class
