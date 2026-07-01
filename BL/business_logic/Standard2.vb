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
  Private _access_seller_list As List(Of AccessSeller) = New List(Of AccessSeller)()
#End Region

#Region "Private Variables (User Head)"

  Private _department_code As String = String.Empty
  Private _department_desc As String = String.Empty
  Private _job_title As String = String.Empty
  Private _mobile_no As String = String.Empty

  Private _status_desc As String = String.Empty

  Private _accessseller_option As String = String.Empty
  Private _accessseller_code As String = String.Empty

#End Region

#Region "Private Variables (Optional Field)"

  Private _department_code_exists As Boolean = True
  Private _job_title_exists As Boolean = True
  Private _mobile_no_exists As Boolean = True
  Private _email_authentication_exists As Boolean = True
  Private _culture_code_exists As Boolean = True
  Private _empcompany_code_exists As Boolean = True

  Private _accessseller_option_exists As Boolean = True
  Private _accessseller_code_exists As Boolean = True

#End Region

#Region "Public Properties (User Head)"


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

  Public Property AccessSeller_Option() As String
    Get
      Return _accessseller_option
    End Get
    Set(ByVal rStrValue As String)
      _accessseller_option = rStrValue
    End Set
  End Property

  Public Property AccessSeller_Code() As String
    Get
      Return _accessseller_code
    End Get
    Set(ByVal rStrValue As String)
      _accessseller_code = rStrValue
    End Set
  End Property

#End Region

#Region "Public Properties (Optional Field)"


  Public Property Department_Code_Exists() As Boolean
    Get
      Return _department_code_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _department_code_exists = rBlnValue
    End Set
  End Property

  Public Property Job_Title_Exists() As Boolean
    Get
      Return _job_title_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _job_title_exists = rBlnValue
    End Set
  End Property

  Public Property Mobile_No_Exists() As Boolean
    Get
      Return _mobile_no_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _mobile_no_exists = rBlnValue
    End Set
  End Property


  Public Property Culture_Code_Exists() As Boolean
    Get
      Return _culture_code_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _culture_code_exists = rBlnValue
    End Set
  End Property

  Public Property EmpCompany_Code_Exists() As Boolean
    Get
      Return _empcompany_code_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _empcompany_code_exists = rBlnValue
    End Set
  End Property

  Public Property AccessSeller_Option_Exists() As Boolean
    Get
      Return _accessseller_option_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _accessseller_option_exists = rBlnValue
    End Set
  End Property

  Public Property AccessSeller_Code_Exists() As Boolean
    Get
      Return _accessseller_code_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _accessseller_code_exists = rBlnValue
    End Set
  End Property


#End Region


#Region "Internal Classes"
  <Serializable> Class AccessSeller
    Private _code As String = String.Empty
    Private _id As String = String.Empty
    Private _name As String = String.Empty


    Public Property Code As String
      Get
        Return _code
      End Get
      Set(value As String)
        _code = value
      End Set
    End Property

    Public Property ID As String
      Get
        Return _id
      End Get
      Set(value As String)
        _id = value
      End Set
    End Property

    Public Property Name As String
      Get
        Return _name
      End Get
      Set(value As String)
        _name = value
      End Set
    End Property

  End Class


  <Serializable> Class UserGroup
        Private _code As String = String.Empty
        Private _description As String = String.Empty
        Private _remark As String = String.Empty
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

        Public Property Remark As String
            Get
                Return _remark
            End Get
            Set(value As String)
                _remark = value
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

  Public Property AccessSellerList As List(Of AccessSeller)
    Get
      Return _access_seller_list
    End Get
    Set(value As List(Of AccessSeller))
      _access_seller_list = value
    End Set
  End Property
#End Region

End Class


