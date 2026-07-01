Imports Microsoft.VisualBasic

Public Class ItemMobilePhone

#Region "Constructors"

  Public Sub New()
  End Sub


  Public Sub New(ByVal rStrItemCode As String)
    Me._item_code = rStrItemCode
  End Sub

#End Region

#Region "Private Variables (ItemMobilePhone)"

  Private _company_code As String = String.Empty

  Private _mobilePhone_sysNo As String = String.Empty
  Private _item_code As String = String.Empty
  Private _brand_code As String = String.Empty
  Private _model As String = String.Empty
  Private _serial_number As String = String.Empty
  Private _imei_number As String = String.Empty
  Private _pin_number As String = String.Empty
  Private _itemMobileProvide_code As String = String.Empty
  Private _ownedCompany_code As String = String.Empty
  Private _remark As String = String.Empty

  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty

  Private _created_by As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_date As String = String.Empty

  Private _ownedCompany_desc As String = String.Empty
  Private _brand_desc As String = String.Empty
  Private _itemMobileProvider_desc As String = String.Empty

  Private _created_by_name As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty 

  Private _disposal_source_code As String = String.Empty
  Private _disposal_source_desc As String = String.Empty
  Private _disposal_date As String = String.Empty
    Private _disposal_remark As String = String.Empty
    Private _defaultLocation As String = String.Empty
    Private _Location As String = String.Empty


#End Region

#Region "Private Variables (supporting)"

    Private _section_id As String = String.Empty
  Private _action As String = String.Empty

#End Region

#Region "Public Properties (ItemMobilePhone)"

  Public Property MobilePhone_SysNo() As String
    Get
      Return _mobilePhone_sysNo
    End Get
    Set(ByVal rStrValue As String)
      _mobilePhone_sysNo = rStrValue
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

  Public Property Brand_Code() As String
    Get
      Return _brand_code
    End Get
    Set(ByVal rStrValue As String)
      _brand_code = rStrValue
    End Set
  End Property

  Public Property Model() As String
    Get
      Return _model
    End Get
    Set(ByVal rStrValue As String)
      _model = rStrValue
    End Set
  End Property

  Public Property Serial_Number() As String
    Get
      Return _serial_number
    End Get
    Set(ByVal rStrValue As String)
      _serial_number = rStrValue
    End Set
  End Property

  Public Property IMEI_Number() As String
    Get
      Return _imei_number
    End Get
    Set(ByVal rStrValue As String)
      _imei_number = rStrValue
    End Set
  End Property

  Public Property PIN_Number() As String
    Get
      Return _pin_number
    End Get
    Set(ByVal rStrValue As String)
      _pin_number = rStrValue
    End Set
  End Property

  Public Property ItemMobileProvider_Code() As String
    Get
      Return _itemMobileProvide_code
    End Get
    Set(ByVal rStrValue As String)
      _itemMobileProvide_code = rStrValue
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

  Public Property Remark() As String
    Get
      Return _remark
    End Get
    Set(ByVal rStrValue As String)
      _remark = rStrValue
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

  Public Property Brand_Desc() As String
    Get
      Return _brand_desc
    End Get
    Set(ByVal rStrValue As String)
      _brand_desc = rStrValue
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

  Public Property ItemMobileProvider_Desc() As String
    Get
      Return _itemMobileProvider_desc
    End Get
    Set(ByVal rStrValue As String)
      _itemMobileProvider_desc = rStrValue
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

    Public Property defaultLocation() As String
        Get
            Return _defaultLocation
        End Get
        Set(ByVal rStrValue As String)
            _defaultLocation = rStrValue
        End Set
    End Property

    Public Property Location() As String
        Get
            Return _Location
        End Get
        Set(ByVal rStrValue As String)
            _Location = rStrValue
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
