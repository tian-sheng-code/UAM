
Public Class MessageObject

  Private _msgcode As String = String.Empty
  Private _msgtype As String = String.Empty
  Private _msgbody As String = String.Empty
  Private _msgnumber As Long = 0
  Private _returnkey As String = String.Empty
  Private _returnobject As Object = Nothing

#Region "Constructors"

  Public Sub New()
  End Sub

  Public Sub New(ByVal rStrValue As String)
    Me._msgcode = rStrValue
  End Sub

#End Region

#Region "Public Properties (Standard)"

  Public Property MsgCode() As String
    Get
      Return _msgcode
    End Get
    Set(ByVal rStrValue As String)
      _msgcode = rStrValue
    End Set
  End Property

  Public Property MsgType() As String
    Get
      Return _msgtype
    End Get
    Set(ByVal rStrValue As String)
      _msgtype = rStrValue
    End Set
  End Property

  Public Property MsgBody() As String
    Get
      Return _msgbody
    End Get
    Set(ByVal rStrValue As String)
      _msgbody = rStrValue
    End Set
  End Property

  Public Property MsgNumber() As Long
    Get
      Return _msgnumber
    End Get

    Set(ByVal rLngValue As Long)
      _msgnumber = rLngValue
    End Set
  End Property

  Public Property ReturnKey() As String
    Get
      Return _returnkey
    End Get
    Set(ByVal rStrValue As String)
      _returnkey = rStrValue
    End Set
  End Property

  Public Property ReturnObject() As Object
    Get
      Return _returnobject
    End Get
    Set(ByVal rObjValue As Object)
      _returnobject = rObjValue
    End Set
  End Property

#End Region

End Class
