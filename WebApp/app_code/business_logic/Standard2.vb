Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable> Public Class Standard2
  Inherits StandardUser

#Region "Constructors"

  Public Sub New()
    System_ID = "STANDARD2"
  End Sub

#End Region

#Region "Private Variables (Linked tables)"
  Private _user_group_list As List(Of UserGroup) = New List(Of UserGroup)()
#End Region

#Region "Private Variables (User Head)"
  Private _login_user_id As String = String.Empty
  Private _department_code As String = String.Empty
  Private _department_desc As String = String.Empty
  Private _job_title As String = String.Empty
  Private _mobile_no As String = String.Empty
  Private _email_authentication As String = String.Empty
  Private _status_desc As String = String.Empty
#End Region

#Region "Public Properties (User Head)"

  Public Property Login_User_ID() As String
    Get
      Return _login_user_id
    End Get

    Set(ByVal rStrValue As String)
      _login_user_id = rStrValue
    End Set
  End Property

  Public Property Department_Code() As String
    Get
      Return _department_code
    End Get
    Set(rStrValue As String)
      _department_code = rStrValue
    End Set
  End Property

  Public Property Department_Desc() As String
    Get
      Return _department_desc
    End Get
    Set(rStrValue As String)
      _department_desc = rStrValue
    End Set
  End Property

  Public Property Job_Title() As String
    Get
      Return _job_title
    End Get
    Set(rStrValue As String)
      _job_title = rStrValue
    End Set
  End Property

  Public Property Mobile_No() As String
    Get
      Return _mobile_no
    End Get
    Set(ByVal rStrValue As String)
      _mobile_no = rStrValue
    End Set
  End Property

  Public Property Email_Authentication() As String
    Get
      Return _email_authentication
    End Get
    Set(ByVal rStrValue As String)
      _email_authentication = rStrValue
    End Set
  End Property

#End Region

#Region "Internal Classes"
  <Serializable> Class UserGroup
    Private _code As String = String.Empty
    Private _description As String = String.Empty
    Private _active_from As String = String.Empty
    Private _active_until As String = String.Empty

    Public Property Code As String
      Get
        Return _code
      End Get
      Set(value As String)
        _code = value
      End Set
    End Property

    Public Property Description As String
      Get
        Return _description
      End Get
      Set(value As String)
        _description = value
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

#End Region

#Region "Public Properties (Linked tables)"
  Public Property UserGroupList As List(Of UserGroup)
    Get
      Return _user_group_list
    End Get
    Set(value As List(Of UserGroup))
      _user_group_list = value
    End Set
  End Property
#End Region

End Class


