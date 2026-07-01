Imports Microsoft.VisualBasic
Imports System.Collections.Generic

Public Class ItemCarPark

#Region "Constructors"

  Public Sub New()
  End Sub


  Public Sub New(ByVal rStrItemCode As String)
    Me._item_code = rStrItemCode
  End Sub

#End Region

#Region "Private Variables (ItemCarPark)"

  Private _company_code As String = String.Empty

  Private _carPark_sysNo As String = String.Empty
  Private _item_code As String = String.Empty
  Private _carPlate_no As String = String.Empty
  Private _iu_code As String = String.Empty
  Private _periodStart_date As String = String.Empty
  Private _periodEnd_date As String = String.Empty
  Private _ownedCompany_code As String = String.Empty
  Private _remark As String = String.Empty

  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty

  Private _itemcarparkdetail_list As List(Of ItemCarParkDetail) = New List(Of ItemCarParkDetail)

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

#Region "Public Properties (ItemCarPark)"

  Public Property CarPark_SysNo() As String
    Get
      Return _carPark_sysNo
    End Get
    Set(ByVal rStrValue As String)
      _carPark_sysNo = rStrValue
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

  Public Property CarPlate_No() As String
    Get
      Return _carPlate_no
    End Get
    Set(ByVal rStrValue As String)
      _carPlate_no = rStrValue
    End Set
  End Property

  Public Property IU_Code() As String
    Get
      Return _iu_code
    End Get
    Set(ByVal rStrValue As String)
      _iu_code = rStrValue
    End Set
  End Property

  Public Property PeriodStart_Date() As String
    Get
      Return _periodStart_date
    End Get
    Set(ByVal rStrValue As String)
      _periodStart_date = rStrValue
    End Set
  End Property

  Public Property PeriodEnd_Date() As String
    Get
      Return _periodEnd_date
    End Get
    Set(ByVal rStrValue As String)
      _periodEnd_date = rStrValue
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

  Public Property ItemCarParkDetail_List() As List(Of ItemCarParkDetail)
    Get
      Return _itemcarparkdetail_list
    End Get
    Set(ByVal rObjValue As List(Of ItemCarParkDetail))
      _itemcarparkdetail_list = rObjValue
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
