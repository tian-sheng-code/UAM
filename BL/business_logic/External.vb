Imports Microsoft.VisualBasic
Imports System.Collections.Generic

Public Class External
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "EXTERNAL"
  End Sub

#End Region

#Region "Private Variables (User)"

  Private _attributes As String = String.Empty

#End Region

#Region "Private Variables (User Role)"

  Private _userrole_code As String = String.Empty
  Private _userrole_desc As String = String.Empty
  Private _userrole_desc_local As String = String.Empty
  Private _userrole_sequence As Integer = 0
  Private _userrole_status As String = String.Empty
  Private _userrole_status_desc As String = String.Empty

  Private _roles As List(Of Role) = Nothing
#End Region

#Region "Private Variables (User Database)"

  Private _userdatabase_code As String = String.Empty
  Private _userdatabase_desc As String = String.Empty
  Private _userdatabase_desc_local As String = String.Empty
  Private _userdatabase_sequence As Integer = 0
  Private _userdatabase_status As String = String.Empty
  Private _userdatabase_status_desc As String = String.Empty

#End Region

#Region "Public Properties (User)"

  Public Property Status_User() As String
    Get
      Return Status
    End Get
    Set(ByVal rStrValue As String)
      Status = rStrValue
    End Set
  End Property

  Public Property Status_User_Desc() As String
    Get
      Return Status_Desc
    End Get
    Set(ByVal rStrValue As String)
      Status_Desc = rStrValue
    End Set
  End Property

  Public Property Attributes As String
    Get
      Return _attributes
    End Get
    Set(ByVal rStrValue As String)
      _attributes = rStrValue
    End Set
  End Property

#End Region

#Region "Public Properties (User Role)"

  Public Property UserRole_Code() As String
    Get
      Return _userrole_code
    End Get
    Set(ByVal rStrValue As String)
      _userrole_code = rStrValue
    End Set
  End Property

  Public Property UserRole_Desc() As String
    Get
      Return _userrole_desc
    End Get

    Set(ByVal rStrValue As String)
      _userrole_desc = rStrValue
    End Set
  End Property

  Public Property UserRole_Desc_Local() As String
    Get
      Return _userrole_desc_local
    End Get

    Set(ByVal rStrValue As String)
      _userrole_desc_local = rStrValue
    End Set
  End Property

  Public Property UserRole_Sequence() As Integer
    Get
      Return _userrole_sequence
    End Get

    Set(ByVal rIntValue As Integer)
      _userrole_sequence = rIntValue
    End Set
  End Property

  Public Property UserRole_Status() As String
    Get
      Return _userrole_status
    End Get

    Set(ByVal rStrValue As String)
      _userrole_status = rStrValue
    End Set
  End Property

  Public Property UserRole_Status_Desc() As String
    Get
      Return _userrole_status_desc
    End Get

    Set(ByVal rStrValue As String)
      _userrole_status_desc = rStrValue
    End Set
  End Property

  Public Property Roles As List(Of Role)
    Get
      Return _roles
    End Get

    Set(ByVal rLstValue As List(Of Role))
      _roles = rLstValue
    End Set
  End Property

#End Region

#Region "Public Properties (User Database)"

  Public Property UserDatabase_Code() As String
    Get
      Return _userdatabase_code
    End Get
    Set(ByVal rStrValue As String)
      _userdatabase_code = rStrValue
    End Set
  End Property

  Public Property UserDatabase_Desc() As String
    Get
      Return _userdatabase_desc
    End Get

    Set(ByVal rStrValue As String)
      _userdatabase_desc = rStrValue
    End Set
  End Property

  Public Property UserDatabase_Desc_Local() As String
    Get
      Return _userdatabase_desc_local
    End Get

    Set(ByVal rStrValue As String)
      _userdatabase_desc_local = rStrValue
    End Set
  End Property

  Public Property UserDatabase_Sequence() As Integer
    Get
      Return _userdatabase_sequence
    End Get

    Set(ByVal rIntValue As Integer)
      _userdatabase_sequence = rIntValue
    End Set
  End Property

  Public Property UserDatabase_Status() As String
    Get
      Return _userdatabase_status
    End Get

    Set(ByVal rStrValue As String)
      _userdatabase_status = rStrValue
    End Set
  End Property

  Public Property UserDatabase_Status_Desc() As String
    Get
      Return _userdatabase_status_desc
    End Get

    Set(ByVal rStrValue As String)
      _userdatabase_status_desc = rStrValue
    End Set
  End Property

#End Region

  Public Class Role

    Private _role_code As String = String.Empty
    Private _role_desc As String = String.Empty
    Private _active_from As String = String.Empty
    Private _active_until As String = String.Empty

    Public Property Role_Code As String
      Get
        Return _role_code
      End Get
      Set(value As String)
        _role_code = value
      End Set
    End Property

    Public Property Role_Desc As String
      Get
        Return _role_desc
      End Get
      Set(value As String)
        _role_desc = value
      End Set
    End Property

    Public Property Active_From As String
      Get
        Return _active_from
      End Get
      Set(value As String)
        _active_from = value
      End Set
    End Property

    Public Property Active_Until As String
      Get
        Return _active_until
      End Get
      Set(value As String)
        _active_until = value
      End Set
    End Property

  End Class

End Class


Public Class ExternalComparer
    Implements IEqualityComparer(Of External)

    Public Overloads Function Equals(x As External, y As External) As Boolean Implements IEqualityComparer(Of External).Equals
        Return x.Employee_ID = y.Employee_ID AndAlso x.System_Code = y.System_Code
    End Function

    Public Overloads Function GetHashCode(obj As External) As Integer Implements IEqualityComparer(Of External).GetHashCode
        Return (obj.Employee_ID & obj.System_Code).GetHashCode()
    End Function
End Class

Public Class ExternalRoleComparer
    Implements IEqualityComparer(Of External.Role)

    Public Overloads Function Equals(x As External.Role, y As External.Role) As Boolean Implements IEqualityComparer(Of External.Role).Equals
        Return x.Role_Code.ToLower() = y.Role_Code.ToLower()
    End Function

    Public Overloads Function GetHashCode(obj As External.Role) As Integer Implements IEqualityComparer(Of External.Role).GetHashCode
        Return obj.Role_Code.GetHashCode()
    End Function
End Class



