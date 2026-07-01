Imports Microsoft.VisualBasic

Public Class TelephoneNumber


#Region "Constructors"

  Public Sub New()
  End Sub


  Public Sub New(ByVal rStrCode As String)
    Me._ext_no = rStrCode
  End Sub

#End Region

#Region "Private Variables"

  Private _company_code As String = String.Empty

  Private _action As String = String.Empty
  Private _section_id As String = String.Empty

  Private _ext_no As String = String.Empty
  Private _did_no As String = String.Empty

  Private _sequence As Integer = 0
  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty

  Private _created_by As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_date As String = String.Empty

  Private _created_by_name As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty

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

  Public Property Action() As String
    Get
      Return _action
    End Get
    Set(ByVal rStrValue As String)
      _action = rStrValue
    End Set
  End Property
  Public Property Section_ID() As String
    Get
      Return _section_id
    End Get
    Set(ByVal rStrValue As String)
      _section_id = rStrValue
    End Set
  End Property

  Public Property Ext_No() As String
    Get
      Return _ext_no
    End Get
    Set(ByVal rStrValue As String)
      _ext_no = rStrValue
    End Set
  End Property

  Public Property DID_No() As String
    Get
      Return _did_no
    End Get
    Set(ByVal rStrValue As String)
      _did_no = rStrValue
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
End Class
