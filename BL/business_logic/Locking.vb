
Public Class Locking

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Private Variables (Standard)"

  Private _company_code As String = String.Empty
  Private _section_id As String = String.Empty
  Private _record_id As String = String.Empty
  Private _user_id As String = String.Empty
  Private _user_name As String = String.Empty
  Private _locked_date As String = String.Empty
  Private _section_desc As String = String.Empty

#End Region

#Region "Private Variables (Supporting)"

  Private _action As String = String.Empty
  Private _using_previous_session As String = String.Empty
  Private _extension_second As Long = 0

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

  Public Property Section_ID() As String
    Get
      Return _section_id
    End Get
    Set(ByVal rStrValue As String)
      _section_id = rStrValue
    End Set
  End Property

  Public Property Record_ID() As String
    Get
      Return _record_id
    End Get
    Set(ByVal rStrValue As String)
      _record_id = rStrValue
    End Set
  End Property

  Public Property User_ID() As String
    Get
      Return _user_id
    End Get
    Set(ByVal rStrValue As String)
      _user_id = rStrValue
    End Set
  End Property

  Public Property User_Name() As String
    Get
      Return _user_name
    End Get
    Set(ByVal rStrValue As String)
      _user_name = rStrValue
    End Set
  End Property

  Public Property Locked_Date() As String
    Get
      Return _locked_date
    End Get
    Set(ByVal rStrValue As String)
      _locked_date = rStrValue
    End Set
  End Property

  Public Property Section_Desc() As String
    Get
      Return _section_desc
    End Get

    Set(ByVal rStrValue As String)
      _section_desc = rStrValue
    End Set
  End Property

#End Region

#Region "Public Properties (Supporting)"

  Public Property Action() As String
    Get
      Return _action
    End Get

    Set(ByVal rStrValue As String)
      _action = rStrValue
    End Set
  End Property

  Public Property Using_Previous_Session() As String
    Get
      Return _using_previous_session
    End Get

    Set(ByVal rStrValue As String)
      _using_previous_session = rStrValue
    End Set
  End Property

  Public Property Extension_Second() As Long
    Get
      Return _extension_second
    End Get

    Set(ByVal rLngValue As Long)
      _extension_second = rLngValue
    End Set
  End Property

#End Region

End Class
