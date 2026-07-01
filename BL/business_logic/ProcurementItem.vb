Imports Microsoft.VisualBasic
Imports System.Collections.Generic

Public Class ProcurementItem

#Region "Constructors"

  Public Sub New()
  End Sub


  Public Sub New(ByVal rStrItemCode As String)
    Me._item_code = rStrItemCode
  End Sub

#End Region

#Region "Private Variables "

  Private _company_code As String = String.Empty
  Private _item_id As String = String.Empty
  Private _item_code As String = String.Empty
  Private _item_name As String = String.Empty
  Private _uom_code As String = String.Empty
  Private _group_name As String = String.Empty
  Private _category_name As String = String.Empty
  Private _sub_category_name1 As String = String.Empty
  Private _sub_category_name2 As String = String.Empty

  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty

  Private _created_by As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_date As String = String.Empty
  Private _created_by_name As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty

#End Region

#Region "Private Variables (supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty

#End Region

#Region "Public Properties"

  Public Property Company_Code() As String
    Get
      Return _company_code
    End Get
    Set(ByVal rStrValue As String)
      _company_code = rStrValue
    End Set
  End Property
  Public Property Item_ID() As String
    Get
      Return _item_id
    End Get
    Set(ByVal rStrValue As String)
      _item_id = rStrValue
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

  Public Property Item_Name() As String
    Get
      Return _item_name
    End Get
    Set(ByVal rStrValue As String)
      _item_name = rStrValue
    End Set
  End Property

  Public Property UOM_Code() As String
    Get
      Return _uom_code
    End Get
    Set(ByVal rStrValue As String)
      _uom_code = rStrValue
    End Set
  End Property

  Public Property Group_Name() As String
    Get
      Return _group_name
    End Get
    Set(ByVal rStrValue As String)
      _group_name = rStrValue
    End Set
  End Property

  Public Property Category_Name() As String
    Get
      Return _category_name
    End Get
    Set(ByVal rStrValue As String)
      _category_name = rStrValue
    End Set
  End Property

  Public Property SubCategory_Name1() As String
    Get
      Return _sub_category_name1
    End Get
    Set(ByVal rStrValue As String)
      _sub_category_name1 = rStrValue
    End Set
  End Property

  Public Property SubCategory_Name2() As String
    Get
      Return _sub_category_name2
    End Get
    Set(ByVal rStrValue As String)
      _sub_category_name2 = rStrValue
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
