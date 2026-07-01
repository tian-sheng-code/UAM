Public Class Card
  Inherits System.Web.UI.UserControl

#Region "Public Properties"

  Private _readonly As Boolean
  Public WriteOnly Property Card_Label As String
    Set(value As String)
      lblCard.Text = value
    End Set
  End Property

  Public WriteOnly Property Card_ErrorLabel As String
    Set(value As String)
      cvCard.Text = value
    End Set
  End Property

  Public WriteOnly Property Date_Label As String
    Set(value As String)
      lblDate.Text = value
    End Set
  End Property
  Public WriteOnly Property Date_ErrorLabel As String
    Set(value As String)
      cvDate.Text = value
    End Set
  End Property
  Public Property Card_Value As String
    Get
      Return txtCard.Text
    End Get
    Set(value As String)
      txtCard.Text = value
      lblCardValue.Text = value
    End Set
  End Property
  Public Property Card_Type As String
    Get
      Return ViewState("card_type")
    End Get
    Set(value As String)
      ViewState("card_type") = value
    End Set
  End Property
  Public Property Date_Value As String
    Get
      Return txtDate.Text
    End Get
    Set(value As String)
      txtDate.Text = value
      lblDateValue.Text = value
    End Set
  End Property
  Public Property Data_Source As DataTable
    Get
      Return CType(ViewState("autocomplete_data_source"), DataTable)
    End Get
    Set(value As DataTable)
      ViewState("autocomplete_data_source") = value
      If GeneralManager.HasLinkWithAMS Then txtCard.Attributes.Add("data-item-source", GeneralManager.ConvertObjectToJSON(value))
    End Set
  End Property

  Public Property Item_ID As String
    Get
      Return txtKeyID.Value
    End Get
    Set(value As String)
      txtKeyID.Value = value
    End Set
  End Property

  Public WriteOnly Property Read_Only As Boolean
    Set(value As Boolean)
      txtCard.ReadOnly = value
      txtDate.ReadOnly = value
    End Set
  End Property

    Public WriteOnly Property Enabled As Boolean
        Set(value As Boolean)
            txtCard.Enabled = value
            txtDate.Enabled = value
            cexCard.Enabled = value
        End Set
    End Property

    Public WriteOnly Property Show As Boolean
        Set(value As Boolean)
            lblDateValue.Visible = value
            lblCardValue.Visible = value
        End Set
    End Property

    Public WriteOnly Property Back_Color As Drawing.Color
    Set(value As Drawing.Color)
      txtCard.BackColor = value
      txtDate.BackColor = value
    End Set
  End Property

  Public WriteOnly Property VCE_PopupPosition As AjaxControlToolkit.ValidatorCalloutPosition
    Set(value As AjaxControlToolkit.ValidatorCalloutPosition)
      vceCard.PopupPosition = value
    End Set
  End Property
#End Region
  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
    cexCard.Format = GeneralManager.GetDateTimeEntryFormatConfig


        Dim c As Card = TryCast(sender, Card)

        If (c IsNot Nothing) Then
            If (c.ID = "ucBrokerCard") Then

                lblCardValue.Visible = False
                lblDate.Visible = False
                txtCard.CssClass = "cssTextBoxAutoComplete"
                txtCard.Attributes.Add("data-ctrl-id", txtKeyID.ClientID)
                txtCard.Attributes.Add("data-item-source", GeneralManager.ConvertObjectToJSON(Data_Source))
            Else
                If GeneralManager.HasLinkWithAMS Then
                    txtCard.CssClass = "cssTextBoxAutoComplete"
                    txtCard.Attributes.Add("data-ctrl-id", txtKeyID.ClientID)
                    txtCard.Attributes.Add("data-item-source", GeneralManager.ConvertObjectToJSON(Data_Source))
                Else
                    txtCard.CssClass = "cssTextBox"
                End If
            End If
        Else
            'AMS
            If GeneralManager.HasLinkWithAMS Then
                txtCard.CssClass = "cssTextBoxAutoComplete"
                txtCard.Attributes.Add("data-ctrl-id", txtKeyID.ClientID)
                txtCard.Attributes.Add("data-item-source", GeneralManager.ConvertObjectToJSON(Data_Source))
            Else
                txtCard.CssClass = "cssTextBox"
            End If
        End If


    End Sub

  Protected Sub cvCard_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim empID As String = Request.Params("id")
    Dim objExisting As Employee = EmployeeManager.GetEmployee(empID, Nothing)
    Dim blnResult As Boolean = True
    If Not String.IsNullOrEmpty(txtCard.Text) Then
      If Card_Type = GeneralManager.GetBuildingAccessCardCode Then
        If objExisting.Building_Card <> txtCard.Text Then
          blnResult = Data_Source.AsEnumerable().Where(Function(k) k.Item("label") = CStr(txtCard.Text)).Any()
        End If
      ElseIf Card_Type = GeneralManager.GetEmployeeCardCode Then
        If objExisting.Employee_Card <> txtCard.Text Then
          blnResult = Data_Source.AsEnumerable().Where(Function(k) k.Item("label") = CStr(txtCard.Text)).Any()
        End If
      End If
    End If
    args.IsValid = blnResult
  End Sub

  Protected Sub cvDate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    If IsDate(txtDate.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If
  End Sub
End Class