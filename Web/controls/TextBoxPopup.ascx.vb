Imports System.ComponentModel

Partial Class TextBoxPopup
  Inherits System.Web.UI.UserControl

#Region "Private Variables"

  Dim _popup_url As String = ""
  Dim _popup_windowname As String = ""
  Dim _popup_width As String = "400px"
  Dim _popup_height As String = "280px"
  Dim _popup_left As String = "-1"
  Dim _popup_top As String = "-1"

  Dim _targetcontrolid As String
  Dim _autopostback As Boolean = False

  Dim _button_css As String = ""
  Dim _button_text As String = "..."
  Dim _button_enable As Boolean = True
  Dim _button_visible As Boolean = True

  Dim _sourceTable As String = ""
  Dim _parameter_value1 As String = ""
  Dim _parameter_value2 As String = ""
  Dim _parameter_value3 As String = ""

#End Region

#Region "Properties"

  Public Property Popup_URL() As String
    Get
      Return _popup_url
    End Get
    Set(ByVal value As String)
      _popup_url = value
    End Set
  End Property

  Public Property Popup_WindowName() As String
    Get
      Return _popup_windowname
    End Get
    Set(ByVal value As String)
      _popup_windowname = value
    End Set
  End Property

  Public Property Popup_Width() As String
    Get
      Return _popup_width
    End Get
    Set(ByVal value As String)
      _popup_width = value
    End Set
  End Property

  Public Property Popup_Height() As String
    Get
      Return _popup_height
    End Get
    Set(ByVal value As String)
      _popup_height = value
    End Set
  End Property

  Public Property Popup_Left() As String
    Get
      Return _popup_left
    End Get
    Set(ByVal value As String)
      _popup_left = value
    End Set
  End Property

  Public Property Popup_Top() As String
    Get
      Return _popup_top
    End Get
    Set(ByVal value As String)
      _popup_top = value
    End Set
  End Property

  Public Property TargetControlID() As String
    Get
      Return Me._targetcontrolid
    End Get
    Set(ByVal value As String)
      Me._targetcontrolid = value
    End Set
  End Property

  Public Property AutoPostBack() As Boolean
    Get
      Return _autopostback
    End Get
    Set(ByVal value As Boolean)
      _autopostback = value
    End Set
  End Property

  Public Property Button_CSS() As String
    Get
      Return _button_css
    End Get
    Set(ByVal value As String)
      _button_css = value
      btnPopup.CssClass = value
    End Set
  End Property

  Public Property Button_Text() As String
    Get
      Return _button_text
    End Get
    Set(ByVal value As String)
      _button_text = value
    End Set
  End Property

  Public Property SourceTable() As String
    Get
      Return Me._sourceTable
    End Get
    Set(ByVal value As String)
      Me._sourceTable = value
    End Set
  End Property

  Public Property Parameter_Value1() As String
    Get
      Return Me._parameter_value1
    End Get
    Set(ByVal value As String)
      Me._parameter_value1 = value
    End Set
  End Property

  Public Property Parameter_Value2() As String
    Get
      Return Me._parameter_value2
    End Get
    Set(ByVal value As String)
      Me._parameter_value2 = value
    End Set
  End Property

  Public Property Parameter_Value3() As String
    Get
      Return Me._parameter_value3
    End Get
    Set(ByVal value As String)
      Me._parameter_value3 = value
    End Set
  End Property
  Public Property SelectedCode() As String
    Get
      Return txtCode.Value.ToString
    End Get
    Set(ByVal value As String)
      txtCode.Value = value
    End Set
  End Property

  Public Property SelectedDescription() As String
    Get
      Return txtDescription.Value.ToString
    End Get
    Set(ByVal value As String)
      txtDescription.Value = value
    End Set
  End Property

  Public Property SelectedEmail() As String
    Get
      Return txtEmail.Value.ToString
    End Get
    Set(ByVal value As String)
      txtEmail.Value = value
    End Set
  End Property

  Public Property Button_Enable() As Boolean
    Get
      Return _button_enable
    End Get
    Set(ByVal value As Boolean)
      _button_enable = value
      btnPopup.Enabled = value
    End Set
  End Property

  Public Property Button_Visible() As Boolean
    Get
      Return _button_visible
    End Get
    Set(ByVal value As Boolean)
      _button_visible = value
      btnPopup.Visible = value
    End Set
  End Property

#End Region

#Region "Misc"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If TargetControlID = "ctl00_cphBody_frmUser_txtUserID" Or TargetControlID = "cphBody_txtSelectedUserID" Then
            Call AddOnClickScript()
            btnPopup.CssClass = Button_CSS
            btnPopup.Text = Button_Text
            btnPopup.Enabled = Button_Enable
        ElseIf Right(TargetControlID, 12) = "txtItemSysNo" Then
            Call AddOnClickScript()
            btnPopup.CssClass = Button_CSS
            btnPopup.Text = Button_Text
            btnPopup.Enabled = Button_Enable
        ElseIf TargetControlID = "txtLockerSysNo" Then
            AddOnClickScriptOpenOnly()
            btnPopup.CssClass = Button_CSS
            btnPopup.Text = Button_Text
            btnPopup.Enabled = Button_Enable
        Else
            If Not (TargetControlID Is Nothing) Then
                If TargetControlID.Contains("txtLocationMaster") Then
                    Call AddOnClickScript()
                    btnPopup.CssClass = Button_CSS
                    btnPopup.Text = Button_Text
                    btnPopup.Enabled = Button_Enable

                    Return
                End If
            End If

            If Not Page.IsPostBack Then
                Call AddOnClickScript()
                btnPopup.CssClass = Button_CSS
                btnPopup.Text = Button_Text
                btnPopup.Enabled = Button_Enable
            End If

        End If

  End Sub

  Sub AddOnClickScript()

    Dim strScript As String = ""
    strScript = strScript + Me.Popup_WindowName + "="
    strScript = strScript & "window.open("
    strScript = strScript & "'" & Me.Popup_URL & "?"
    strScript = strScript & "t=" & TargetControlID & "&"
    strScript = strScript & "c=" & txtCode.ClientID & "&"
    strScript = strScript & "d=" & txtDescription.ClientID & "&"
    strScript = strScript & "e=" & txtEmail.ClientID & "&"
    strScript = strScript & "p=" & AutoPostBack.ToString & "&"
    strScript = strScript & "pv1=" & Parameter_Value1 & "&"
    strScript = strScript & "pv2=" & Parameter_Value2 & "&"
    strScript = strScript & "pv3=" & Parameter_Value3 & "&"
    strScript = strScript & "sourceTable=" & Me.SourceTable() & "',"
    strScript = strScript & "'" & Me.Popup_WindowName & "',"
    strScript = strScript & "'width=" & Me.Popup_Width.ToString & ","
    strScript = strScript & "height=" & Me.Popup_Height.ToString & ","
    strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no,"
    strScript = strScript & "left=" & Me.Popup_Left.ToString & ","
    strScript = strScript & "top=" & Me.Popup_Top.ToString & "');"

    btnPopup.OnClientClick = strScript

    If Popup_Left = "-1" And Popup_Top = "-1" Then
      strScript = strScript + Me._popup_windowname + ".moveTo(screen.width /2,screen.height/4);"
    End If

    btnPopup.OnClientClick = strScript

  End Sub

  Sub AddOnClickScriptOpenOnly()

    Dim strScript As String = ""
    strScript = strScript + Me.Popup_WindowName + "="
    strScript = strScript & "window.open("
    strScript = strScript & "'" & Me.Popup_URL & "?"
    strScript = strScript & "pv1=" & Parameter_Value1 & "&"
    strScript = strScript & "pv2=" & Parameter_Value2 & "&"
    strScript = strScript & "pv3=" & Parameter_Value3 & "&"
    strScript = strScript & "sourceTable=" & Me.SourceTable() & "',"
    strScript = strScript & "'" & Me.Popup_WindowName & "',"
    strScript = strScript & "'width=" & Me.Popup_Width.ToString & ","
    strScript = strScript & "height=" & Me.Popup_Height.ToString & ","
    strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no,"
    strScript = strScript & "left=" & Me.Popup_Left.ToString & ","
    strScript = strScript & "top=" & Me.Popup_Top.ToString & "');"

    btnPopup.OnClientClick = strScript

    If Popup_Left = "-1" And Popup_Top = "-1" Then
      strScript = strScript + Me._popup_windowname + ".moveTo(screen.width /2,screen.height/4);"
    End If

    btnPopup.OnClientClick = strScript

  End Sub

#End Region

End Class
