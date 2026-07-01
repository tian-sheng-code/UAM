
Public Class Menu

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Private Variables (Standard)"

  Private _company_code As String = String.Empty
  Private _menu_id As String = String.Empty
  Private _description As String = String.Empty
  Private _parent_id As String = String.Empty
  Private _parent_desc As String = String.Empty
  Private _sequence As Integer = Nothing
  Private _target As String = String.Empty
  Private _navigate_url As String = String.Empty
  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty
  Private _accessright As String = String.Empty
  Private _created_by As String = String.Empty
  Private _created_by_name As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty
  Private _lastupdated_date As String = String.Empty
#End Region

#Region "Private Variables (Supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty
  Private _delete_mode As String = String.Empty
  Private _culture_code As String = String.Empty

#End Region

#Region "Public Properties (Standard)"

  Public Property Company_Code() As String
    Get
      Return _company_code
    End Get
    Set(ByVal rStrValue As String)
      _company_code = rStrValue
    End Set
  End Property

  Public Property Menu_ID() As String
    Get
      Return _menu_id
    End Get
    Set(ByVal rStrValue As String)
      _menu_id = rStrValue
    End Set
  End Property

  Public Property Description() As String
    Get
      Return _description
    End Get
    Set(ByVal rStrValue As String)
      _description = rStrValue
    End Set
  End Property

  Public Property Parent_ID() As String
    Get
      Return _parent_id
    End Get
    Set(ByVal rStrValue As String)
      _parent_id = rStrValue
    End Set
  End Property

  Public Property Parent_Desc() As String
    Get
      Return _parent_desc
    End Get
    Set(ByVal rStrValue As String)
      _parent_desc = rStrValue
    End Set
  End Property

  Public Property Sequence() As Integer
    Get
      Return _sequence
    End Get
    Set(ByVal rIntValue As Integer)
      _sequence = rIntValue
    End Set
  End Property

  Public Property Target() As String
    Get
      Return _target
    End Get
    Set(ByVal rStrValue As String)
      _target = rStrValue
    End Set
  End Property

  Public Property Navigate_URL() As String
    Get
      Return _navigate_url
    End Get
    Set(ByVal rStrValue As String)
      _navigate_url = rStrValue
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

  Public Property AccessRight() As String
    Get
      Return _accessright
    End Get
    Set(ByVal rStrValue As String)
      _accessright = rStrValue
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

  Public Property Created_By_Name() As String
    Get
      Return _created_by_name
    End Get
    Set(ByVal rStrValue As String)
      _created_by_name = rStrValue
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

  Public Property LastUpdated_By_Name() As String
    Get
      Return _lastupdated_by_name
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_by_name = rStrValue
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

#End Region

#Region "Public Properties (Supporting)"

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

  Public Property Delete_Mode() As String
    Get
      Return _delete_mode
    End Get
    Set(ByVal rStrValue As String)
      _delete_mode = rStrValue
    End Set
  End Property

  Public Property Culture_Code() As String
    Get
      Return _culture_code
    End Get
    Set(ByVal rStrValue As String)
      _culture_code = rStrValue
    End Set
  End Property
#End Region

End Class
