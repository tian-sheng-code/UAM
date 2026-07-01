Imports Microsoft.VisualBasic
Imports System.Collections.Generic

Public Class ItemCorporateCard

#Region "Constructors"

  Public Sub New()
  End Sub


  Public Sub New(ByVal rStrItemCode As String)
    Me._item_code = rStrItemCode
  End Sub

#End Region

#Region "Private Variables (ItemCorporateCard)"

  Private _company_code As String = String.Empty

  Private _corporateCard_sysNo As String = String.Empty
  Private _item_code As String = String.Empty
  Private _ownedCompany_code As String = String.Empty
  Private _bank As String = String.Empty
  Private _card_no As String = String.Empty
  Private _card_type As String = String.Empty
  Private _displayed_name As String = String.Empty
  Private _cardholder_name As String = String.Empty
  Private _expiry_date As String = String.Empty
  Private _expiry_date_display As String = String.Empty
  Private _issued_from_bank_date As String = String.Empty
  Private _remark As String = String.Empty
  Private _credit_limit As String = String.Empty
  Private _currency As String = String.Empty

  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty

  Private _created_by As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_date As String = String.Empty

  Private _ownedCompany_desc As String = String.Empty
  Private _created_by_name As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty

  Private _disposal_source_code As String = String.Empty
  Private _disposal_source_desc As String = String.Empty
  Private _disposal_date As String = String.Empty
  Private _disposal_remark As String = String.Empty

#End Region

#Region "Private Variables (supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty

#End Region

#Region "Public Properties (ItemCorporateCard)"

  Public Property CorporateCard_SysNo() As String
    Get
      Return _corporateCard_sysNo
    End Get
    Set(ByVal rStrValue As String)
      _corporateCard_sysNo = rStrValue
    End Set
  End Property

  Public Property Company_Code() As String
    Get
      Return _company_code
    End Get
    Set(ByVal rStrValue As String)
      _company_code = rStrValue
    End Set
  End Property

  Public Property Item_Code() As String
    Get
      Return _item_code
    End Get
    Set(ByVal rStrValue As String)
      _item_code = rStrValue
    End Set
  End Property

  Public Property OwnedCompany_Code() As String
    Get
      Return _ownedCompany_code
    End Get
    Set(ByVal rStrValue As String)
      _ownedCompany_code = rStrValue
    End Set
  End Property

  Public Property Bank() As String
    Get
      Return _bank
    End Get
    Set(ByVal rStrValue As String)
      _bank = rStrValue
    End Set
  End Property

  Public Property Card_No() As String
    Get
      Return _card_no
    End Get
    Set(ByVal rStrValue As String)
      _card_no = rStrValue
    End Set
  End Property

  Public ReadOnly Property Card_No_Masked() As String
    Get
      Dim strNumber As String = _card_no
      Dim i As Integer, j As Integer = 0
      For i = strNumber.Length To 1 Step -1
        If Mid(strNumber, i, 1) >= "0" And Mid(strNumber, i, 1) <= "9" Then
          If j > 2 Then
            Mid(strNumber, i, 1) = "X"
          Else
            j = j + 1
          End If
        End If
      Next
      Return strNumber
    End Get
  End Property

  Public Property Card_Type() As String
    Get
      Return _card_type
    End Get
    Set(ByVal rStrValue As String)
      _card_type = rStrValue
    End Set
  End Property

  Public Property Displayed_Name() As String
    Get
      Return _displayed_name
    End Get
    Set(ByVal rStrValue As String)
      _displayed_name = rStrValue
    End Set
  End Property

  Public Property CardHolder_Name() As String
    Get
      Return _cardholder_name
    End Get
    Set(ByVal rStrValue As String)
      _cardholder_name = rStrValue
    End Set
  End Property

  Public Property Expiry_Date() As String
    Get
      Return _expiry_date
    End Get
    Set(ByVal rStrValue As String)
      _expiry_date = rStrValue
    End Set
  End Property

  Public Property Expiry_Date_Display() As String
    Get
      Return _expiry_date_display
    End Get
    Set(ByVal rStrValue As String)
      _expiry_date_display = rStrValue
    End Set
  End Property

  Public Property Issued_From_Bank_Date() As String
    Get
      Return _issued_from_bank_date
    End Get
    Set(ByVal rStrValue As String)
      _issued_from_bank_date = rStrValue
    End Set
  End Property

  Public Property Remark() As String
    Get
      Return _remark
    End Get
    Set(ByVal rStrValue As String)
      _remark = rStrValue
    End Set
  End Property

  Public Property Credit_Limit() As String
    Get
      Return _credit_limit
    End Get
    Set(ByVal rStrValue As String)
      _credit_limit = rStrValue
    End Set
  End Property

  Public Property Currency() As String
    Get
      Return _currency
    End Get
    Set(ByVal rStrValue As String)
      _currency = rStrValue
    End Set
  End Property

  Public Property Status() As String
    Get
      Return _status
    End Get
    Set(ByVal rStrValue As String)
      _status = rStrValue
    End Set
  End Property

  Public Property Status_Desc() As String
    Get
      Return _status_desc
    End Get
    Set(ByVal rStrValue As String)
      _status_desc = rStrValue
    End Set
  End Property

  Public Property Created_By() As String
    Get
      Return _created_by
    End Get
    Set(ByVal rStrValue As String)
      _created_by = rStrValue
    End Set
  End Property

  Public Property Creation_Date() As String
    Get
      Return _creation_date
    End Get
    Set(ByVal rStrValue As String)
      _creation_date = rStrValue
    End Set
  End Property

  Public Property LastUpdated_By() As String
    Get
      Return _lastupdated_by
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_by = rStrValue
    End Set
  End Property

  Public Property LastUpdated_Date() As String
    Get
      Return _lastupdated_date
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_date = rStrValue
    End Set
  End Property

  Public Property OwnedCompany_Desc() As String
    Get
      Return _ownedCompany_desc
    End Get
    Set(ByVal rStrValue As String)
      _ownedCompany_desc = rStrValue
    End Set
  End Property

  Public Property Created_By_Name() As String
    Get
      Return _created_by_name
    End Get
    Set(ByVal rStrValue As String)
      _created_by_name = rStrValue
    End Set
  End Property

  Public Property LastUpdated_By_Name() As String
    Get
      Return _lastupdated_by_name
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_by_name = rStrValue
    End Set
  End Property


  Public Property Disposal_Source_Code() As String
    Get
      Return _disposal_source_code
    End Get
    Set(ByVal rStrValue As String)
      _disposal_source_code = rStrValue
    End Set
  End Property


  Public Property Disposal_Source_Desc() As String
    Get
      Return _disposal_source_desc
    End Get
    Set(ByVal rStrValue As String)
      _disposal_source_desc = rStrValue
    End Set
  End Property


  Public Property Disposal_Date() As String
    Get
      Return _disposal_date
    End Get
    Set(ByVal rStrValue As String)
      _disposal_date = rStrValue
    End Set
  End Property


  Public Property Disposal_Remark() As String
    Get
      Return _disposal_remark
    End Get
    Set(ByVal rStrValue As String)
      _disposal_remark = rStrValue
    End Set
  End Property

#End Region

#Region "Public Properties (supporting)"

  Public Property Section_ID() As String
    Get
      Return _section_id
    End Get
    Set(ByVal rStrValue As String)
      _section_id = rStrValue
    End Set
  End Property

  Public Property Action() As String
    Get
      Return _action
    End Get

    Set(ByVal rStrValue As String)
      _action = rStrValue
    End Set
  End Property

#End Region

End Class
