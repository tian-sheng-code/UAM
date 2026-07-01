Imports Microsoft.VisualBasic

<Serializable> Public Class StandardUser
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "STANDARD"
  End Sub

  Public Sub New(ByVal rStrUserID As String)
    User_ID = rStrUserID
    System_ID = "STANDARD"
  End Sub


#End Region

#Region "Private Variables (User Head)"

  Private _phone_no As String = String.Empty
  Private _section_desc As String = String.Empty
   Private _email_authentication As String = String.Empty


#End Region

#Region "Private Variables (Optional Field)"

  Private _login_user_id_exists As Boolean = True
  Private _email_authentication_exists As Boolean = True
  Private _phone_no_exists As Boolean = True


#End Region

#Region "Private Variables (User Group)"

  Private _group_code As String = String.Empty
  Private _group_desc As String = String.Empty
  Private _group_description_local As String = String.Empty
  Private _group_sequence As Integer = 0
  Private _group_status As String = String.Empty
  Private _group_status_desc As String = String.Empty
  Private _group_remark As String = String.Empty
#End Region

#Region "Private Variables (Section Owner / Access Control)"
    Private _usergroup_id As String = String.Empty
  Private _usergroup_type As String = String.Empty
  Private _usergroup_type_desc As String = String.Empty
  Private _usergroup_name As String = String.Empty
  Private _object_id As String = String.Empty
  Private _object_desc As String = String.Empty
  Private _access_value As String = String.Empty
  Private _access_value_desc As String = String.Empty
#End Region

#Region "Private Variables (Supporting)"

  Private _msection_id As String = String.Empty
  Private _culture_code As String = String.Empty
  Private _popupmessage_content As String = String.Empty
  Private _popupmessage_type As String = String.Empty
  Private _login As String = String.Empty

  Private _lockedsection_id As String = String.Empty
  Private _lockedsection_key As String = String.Empty
  Private _lockedstarting_time As String = String.Empty

#End Region

#Region "Public Properties (User Head)"

  Public Property Phone_No() As String
    Get
      Return _phone_no
    End Get
    Set(ByVal rStrValue As String)
      _phone_no = rStrValue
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

#Region "Public Properties (Optional Field)"

  Public Property Login_User_ID_Exists() As Boolean
    Get
      Return _login_user_id_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _login_user_id_exists = rBlnValue
    End Set
  End Property

  Public Property Email_Authentication_Exists() As Boolean
    Get
      Return _email_authentication_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _email_authentication_exists = rBlnValue
    End Set
  End Property

  Public Property Phone_No_Exists() As Boolean
    Get
      Return _phone_no_exists
    End Get

    Set(ByVal rBlnValue As Boolean)
      _phone_no_exists = rBlnValue
    End Set
  End Property

#End Region


#Region "Public Properties (User Group)"

  Public Property Group_Code() As String
    Get
      Return _group_code
    End Get

    Set(ByVal rStrValue As String)
      _group_code = rStrValue
    End Set
  End Property

  Public Property Group_Desc() As String
    Get
      Return _group_desc
    End Get

    Set(ByVal rStrValue As String)
      _group_desc = rStrValue
    End Set
  End Property

    Public Property Group_Description_Local() As String
        Get
            Return _group_description_local
        End Get

        Set(ByVal rStrValue As String)
            _group_description_local = rStrValue
        End Set
    End Property

    Public Property Group_Remark() As String
        Get
            Return _group_remark
        End Get

        Set(ByVal rStrValue As String)
            _group_remark = rStrValue
        End Set
    End Property

    Public Property Group_Sequence() As Integer
    Get
      Return _group_sequence
    End Get

    Set(ByVal rIntValue As Integer)
      _group_sequence = rIntValue
    End Set
  End Property

  Public Property Group_Status() As String
    Get
      Return _group_status
    End Get

    Set(ByVal rStrValue As String)
      _group_status = rStrValue
    End Set
  End Property

  Public Property Group_Status_Desc() As String
    Get
      Return _group_status_desc
    End Get

    Set(ByVal rStrValue As String)
      _group_status_desc = rStrValue
    End Set
  End Property

  Public Property Status_User As String
    Get
      Return Status
    End Get
    Set(value As String)
      Status = value
    End Set
  End Property

#End Region

#Region "Public Properties (Section Owner / Access Control)"

  Public Property UserGroup_ID() As String
    Get
      Return _usergroup_id
    End Get
    Set(ByVal rstrValue As String)
      _usergroup_id = rstrValue
    End Set
  End Property

  Public Property UserGroup_Type() As String
    Get
      Return _usergroup_type
    End Get
    Set(ByVal rstrValue As String)
      _usergroup_type = rstrValue
    End Set
  End Property

  Public Property UserGroup_Type_Desc() As String
    Get
      Return _usergroup_type_desc
    End Get
    Set(ByVal rstrValue As String)
      _usergroup_type_desc = rstrValue
    End Set
  End Property

  Public Property UserGroup_Name() As String
    Get
      Return _usergroup_name
    End Get
    Set(ByVal rstrValue As String)
      _usergroup_name = rstrValue
    End Set
  End Property

  Public Property Object_ID() As String
    Get
      Return _object_id
    End Get

    Set(ByVal rStrValue As String)
      _object_id = rStrValue
    End Set
  End Property

  Public Property Object_Desc() As String
    Get
      Return _object_desc
    End Get

    Set(ByVal rStrValue As String)
      _object_desc = rStrValue
    End Set
  End Property

  Public Property Access_Value() As String
    Get
      Return _access_value
    End Get

    Set(ByVal rStrValue As String)
      _access_value = rStrValue
    End Set
  End Property

  Public Property Access_Value_Desc() As String
    Get
      Return _access_value_desc
    End Get

    Set(ByVal rStrValue As String)
      _access_value_desc = rStrValue
    End Set
  End Property

#End Region

#Region "Public Properties (Supporting)"

  Public Property MSection_ID() As String
    Get
      Return _msection_id
    End Get
    Set(ByVal rStrValue As String)
      _msection_id = rStrValue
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

  Public Property PopupMessage_Content() As String
    Get
      Return _popupmessage_content
    End Get
    Set(ByVal rStrValue As String)
      _popupmessage_content = rStrValue
    End Set
  End Property

  Public Property PopupMessage_Type() As String
    Get
      Return _popupmessage_type
    End Get
    Set(ByVal rStrValue As String)
      _popupmessage_type = rStrValue
    End Set
  End Property

  Public Property Login() As String
    Get
      Return _login
    End Get
    Set(ByVal rStrValue As String)
      _login = rStrValue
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

  Public Property LockedSection_ID() As String
    Get
      Return _lockedsection_id
    End Get
    Set(ByVal rStrValue As String)
      _lockedsection_id = rStrValue
    End Set
  End Property

  Public Property LockedSection_Key() As String
    Get
      Return _lockedsection_key
    End Get
    Set(ByVal rStrValue As String)
      _lockedsection_key = rStrValue
    End Set
  End Property

  Public Property LockedStarting_Time() As String
    Get
      Return _lockedstarting_time
    End Get
    Set(ByVal rStrValue As String)
      _lockedstarting_time = rStrValue
    End Set
  End Property

#End Region


End Class
