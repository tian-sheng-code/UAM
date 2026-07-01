
<Serializable> Public Class User

#Region "Constructors"

    Public Sub New()
    End Sub

    Public Sub New(ByVal rStrUserID As String)
        Me._user_id = rStrUserID
    End Sub

#End Region

#Region "Private Variables (User Head)"

    Private _company_code As String = String.Empty
    Private _user_id As String = String.Empty
    Private _user_name As String = String.Empty
    Private _requiretwoFA As String = String.Empty
    Private _email2FA As String = String.Empty
    Private _password As String = String.Empty
    Private _email As String = String.Empty
    Private _employee_id As String = String.Empty
    Private _status As String = String.Empty
    Private _status_desc As String = String.Empty
    Private _created_by As String = String.Empty
    Private _created_by_name As String = String.Empty
    Private _creation_date As String = String.Empty
    Private _lastupdated_by As String = String.Empty
    Private _lastupdated_by_name As String = String.Empty
    Private _lastupdated_date As String = String.Empty

#End Region

#Region "Private Variables (User Group)"

    Private _group_code As String = String.Empty
    Private _group_desc As String = String.Empty
    Private _active_from As String = String.Empty
    Private _active_until As String = String.Empty

#End Region

#Region "Private Variables (User Item Provider)"
    Private _itemprovider_code As String = String.Empty
    Private _itemprovider_desc As String = String.Empty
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
    Private _parent_id As String = String.Empty
    Private _sequence As String = String.Empty
#End Region

#Region "Private Variables (Supporting)"

    Private _msection_id As String = String.Empty
    Private _action As String = String.Empty
    Private _culture_code As String = String.Empty
    Private _popupmessage_content As String = String.Empty
    Private _popupmessage_type As String = String.Empty
    Private _login As String = String.Empty

    Private _section_id As String = String.Empty
    Private _section_desc As String = String.Empty

    Private _lockedsection_id As String = String.Empty
    Private _lockedsection_key As String = String.Empty
    Private _lockedstarting_time As String = String.Empty

#End Region

#Region "Public Properties (User Head)"

    Public Property Company_Code() As String
        Get
            Return _company_code
        End Get
        Set(ByVal rStrValue As String)
            _company_code = rStrValue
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

    Public Property requiretwoFA() As String
        Get
            Return _requiretwoFA
        End Get

        Set(ByVal rStrValue As String)
            _requiretwoFA = rStrValue
        End Set
    End Property

    Public Property Email2FA() As String
        Get
            Return _email2FA
        End Get

        Set(ByVal rStrValue As String)
            _email2FA = rStrValue
        End Set
    End Property

    Public Property Password() As String
        Get
            Return _password
        End Get

        Set(ByVal rStrValue As String)
            _password = rStrValue
        End Set
    End Property

    Public Property Email() As String
        Get
            Return _email
        End Get

        Set(ByVal rStrValue As String)
            _email = rStrValue
        End Set
    End Property

    Public Property Employee_ID() As String
        Get
            Return _employee_id
        End Get
        Set(ByVal rStrValue As String)
            _employee_id = rStrValue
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

    Public Property Active_From() As String
        Get
            Return _active_from
        End Get

        Set(ByVal rStrValue As String)
            _active_from = rStrValue
        End Set
    End Property

    Public Property Active_Until() As String
        Get
            Return _active_until
        End Get

        Set(ByVal rStrValue As String)
            _active_until = rStrValue
        End Set
    End Property

#End Region

#Region "Public Properties (User Item Provider)"

    Public Property ItemProvider_Code() As String
        Get
            Return _itemprovider_code
        End Get
        Set(ByVal rStrValue As String)
            _itemprovider_code = rStrValue
        End Set
    End Property

    Public Property ItemProvider_Desc() As String
        Get
            Return _itemprovider_desc
        End Get
        Set(ByVal rStrValue As String)
            _itemprovider_desc = rStrValue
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

    Public Property Parent_ID() As String
        Get
            Return _parent_id
        End Get

        Set(ByVal rStrValue As String)
            _parent_id = rStrValue
        End Set
    End Property

    Public Property Sequence() As String
        Get
            Return _sequence
        End Get

        Set(ByVal rStrValue As String)
            _sequence = rStrValue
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

    Public Property Action() As String
        Get
            Return _action
        End Get

        Set(ByVal rStrValue As String)
            _action = rStrValue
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

    Public Property Section_ID() As String
        Get
            Return _section_id
        End Get
        Set(ByVal rStrValue As String)
            _section_id = rStrValue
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
