Imports Microsoft.VisualBasic

<Serializable> Public Class CLS
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "CLS"
  End Sub

#End Region

#Region "Private Variables (User)"

  Private _admin_role As Boolean = False
  Private _email_sent As Boolean = False
  Private _limited_admin As Boolean = False

#End Region

#Region "Private Variables (Group Company)"

  Private _group_id As Integer
  Private _group_name As String
  Private _company_id As Integer
  Private _company_name As String

#End Region

#Region "Public Properties (User)"

  Public Property Admin_Role() As Boolean
    Get
      Return _admin_role
    End Get
    Set(ByVal rBlnValue As Boolean)
      _admin_role = rBlnValue
    End Set
  End Property

  Public Property Email_Sent() As Boolean
    Get
      Return _email_sent
    End Get
    Set(ByVal rBlnValue As Boolean)
      _email_sent = rBlnValue
    End Set
  End Property

  Public Property Status_User() As String
    Get
      Return Status
    End Get
    Set(ByVal rStrValue As String)
      Status = rStrValue
    End Set
  End Property

  Public Property Limited_Admin() As Boolean
    Get
      Return _limited_admin
    End Get
    Set(ByVal rBlnValue As Boolean)
      _limited_admin = rBlnValue
    End Set
  End Property

#End Region

#Region "Public Properties (Group Company)"

  Public Property Group_ID() As Integer
    Get
      Return _group_id
    End Get
    Set(ByVal rIntValue As Integer)
      _group_id = rIntValue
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

  Public Property Company_ID() As Integer
    Get
      Return _company_id
    End Get
    Set(ByVal rIntValue As Integer)
      _company_id = rIntValue
    End Set
  End Property

  Public Property Company_Name() As String
    Get
      Return _company_name
    End Get
    Set(ByVal rStrValue As String)
      _company_name = rStrValue
    End Set
  End Property

#End Region

End Class
