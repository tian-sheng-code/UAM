Imports Microsoft.VisualBasic
Imports System.Collections.Generic

Public Class ICTS

#Region "Constructors"

  Public Sub New()
  End Sub

  Public Sub New(ByVal rStrUserID As String)
    Me._user_id = rStrUserID
  End Sub

#End Region

#Region "Private Variables (System)"

  Private _system_code As String = String.Empty
  Private _system_companyname As String = String.Empty
  Private _system_description As String = String.Empty

  Private _conn_servername As String = String.Empty
  Private _conn_databasename As String = String.Empty
  Private _conn_userid As String = String.Empty
  Private _conn_password As String = String.Empty

  Private _access_tablename As String = String.Empty
  Private _access_useridfield As String = String.Empty
  Private _access_statusfield As String = String.Empty
  Private _access_statusinactivevalue As String = String.Empty

  Private _remark As String = String.Empty
  Private _status_system As String = String.Empty
  Private _status_description As String = String.Empty

  Private _conn_status As String = String.Empty
  Private _navigate_url As String = String.Empty

  Private _approval_condition_code As String = String.Empty
  Private _approver1_by As String = String.Empty
  Private _approver1_remark As String = String.Empty
  Private _approver1_byname As String = String.Empty
  Private _approver1_date As String = String.Empty
  Private _approver2_by As String = String.Empty
  Private _approver2_byname As String = String.Empty
  Private _approver2_date As String = String.Empty
  Private _approver2_remark As String = String.Empty

  Private _hodapprover_by As String = String.Empty
  Private _hodapprover_remark As String = String.Empty
  Private _hodapprover_byname As String = String.Empty
  Private _hodapprover_date As String = String.Empty

  Private _hodapprover_id As String = String.Empty
  Private _hoddelegatee_id As String = String.Empty


#End Region

#Region "Private Variables (Linked tables)"
  Private _user_group_list As List(Of UserGroup) = New List(Of UserGroup)()
  Private _department_group_list As List(Of DepartmentGroup) = New List(Of DepartmentGroup)()
  Private _insured_entity_list As List(Of InsuredEntity) = New List(Of InsuredEntity)()
  Private _class_of_insurance_list As List(Of ClassOfInsurance) = New List(Of ClassOfInsurance)()
#End Region

#Region "Private Variables (User Head)"

  Private _company_code As String = String.Empty
  Private _user_id As String = String.Empty
  Private _user_name As String = String.Empty
  Private _usertype_code As String = String.Empty
  Private _usertype_desc As String = String.Empty
  Private _description As String = String.Empty
  Private _employee_id As String = String.Empty
  Private _department_code As String = String.Empty
  Private _department_desc As String = String.Empty
  Private _password As String = String.Empty
  Private _email As String = String.Empty
  Private _phone_no As String = String.Empty
  Private _mobile As String = String.Empty
  Private _supervisor_id As String = String.Empty
  Private _supervisor_name As String = String.Empty
  Private _active_from As String = String.Empty
  Private _active_until As String = String.Empty
  Private _status As String = String.Empty
  Private _status_desc As String = String.Empty
  Private _effective_date As String = String.Empty
  Private _effective_time As String = String.Empty

  Private _created_by As String = String.Empty
  Private _created_by_name As String = String.Empty
  Private _creation_date As String = String.Empty

  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty
  Private _lastupdated_date As String = String.Empty

  Private _section_id As String = String.Empty
  Private _section_desc As String = String.Empty

  Private _request_id As String = String.Empty
  Private _request_remarks As String = String.Empty
  Private _source_table_type As String = String.Empty
  Private _approval_status As String = String.Empty
  Private _approval_status_desc As String = String.Empty
  Private _requester_by As String = String.Empty
  Private _requester_byname As String = String.Empty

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
  Private _action As String = String.Empty
  Private _culture_code As String = String.Empty
  Private _popupmessage_content As String = String.Empty
  Private _popupmessage_type As String = String.Empty
  Private _login As String = String.Empty

  Private _lockedsection_id As String = String.Empty
  Private _lockedsection_key As String = String.Empty
  Private _lockedstarting_time As String = String.Empty

#End Region

#Region "Public Properties (System)"

  Public Property System_Code() As String
    Get
      Return _system_code
    End Get
    Set(ByVal rStrValue As String)
      _system_code = rStrValue
    End Set
  End Property

  Public Property System_CompanyName() As String
    Get
      Return _system_companyname
    End Get
    Set(ByVal rStrValue As String)
      _system_companyname = rStrValue
    End Set
  End Property

  Public Property System_Description() As String
    Get
      Return _system_description
    End Get
    Set(ByVal rStrValue As String)
      _system_description = rStrValue
    End Set
  End Property

  Public Property Conn_ServerName() As String
    Get
      Return _conn_servername
    End Get
    Set(ByVal rStrValue As String)
      _conn_servername = rStrValue
    End Set
  End Property

  Public Property Conn_DatabaseName() As String
    Get
      Return _conn_databasename
    End Get
    Set(ByVal rStrValue As String)
      _conn_databasename = rStrValue
    End Set
  End Property

  Public Property Conn_UserId() As String
    Get
      Return _conn_userid
    End Get
    Set(ByVal rStrValue As String)
      _conn_userid = rStrValue
    End Set
  End Property

  Public Property Conn_Password() As String
    Get
      Return _conn_password
    End Get
    Set(ByVal rStrValue As String)
      _conn_password = rStrValue
    End Set
  End Property

  Public Property Access_TableName() As String
    Get
      Return _access_tablename
    End Get
    Set(ByVal rStrValue As String)
      _access_tablename = rStrValue
    End Set
  End Property

  Public Property Access_UserIDField() As String
    Get
      Return _access_useridfield
    End Get
    Set(ByVal rStrValue As String)
      _access_useridfield = rStrValue
    End Set
  End Property

  Public Property Access_StatusField() As String
    Get
      Return _access_statusfield
    End Get
    Set(ByVal rStrValue As String)
      _access_statusfield = rStrValue
    End Set
  End Property

  Public Property Access_StatusInactiveValue() As String
    Get
      Return _access_statusinactivevalue
    End Get
    Set(ByVal rStrValue As String)
      _access_statusinactivevalue = rStrValue
    End Set
  End Property

  Public Property Remark() As String
    Get
      Return _remark
    End Get
    Set(ByVal rStrValue As String)
      _remark = rStrValue
    End Set
  End Property

  Public Property Status_System() As String
    Get
      Return _status_system
    End Get
    Set(ByVal rStrValue As String)
      _status_system = rStrValue
    End Set
  End Property

  Public Property Status_Description() As String
    Get
      Return _status_description
    End Get
    Set(ByVal rStrValue As String)
      _status_description = rStrValue
    End Set
  End Property

  Public Property Conn_Status() As String
    Get
      Return _conn_status
    End Get
    Set(ByVal rStrValue As String)
      _conn_status = rStrValue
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

  Public Property Approval_Condition_Code() As String
    Get
      Return _approval_condition_code
    End Get
    Set(ByVal rStrValue As String)
      _approval_condition_code = rStrValue
    End Set
  End Property

  Public Property Approver1_By() As String
    Get
      Return _approver1_by
    End Get
    Set(ByVal rStrValue As String)
      _approver1_by = rStrValue
    End Set
  End Property

  Public Property Approver1_ByName() As String
    Get
      Return _approver1_byname
    End Get
    Set(ByVal rStrValue As String)
      _approver1_byname = rStrValue
    End Set
  End Property

  Public Property Approver1_Date() As String
    Get
      Return _approver1_date
    End Get
    Set(ByVal rStrValue As String)
      _approver1_date = rStrValue
    End Set
  End Property

  Public Property Approver1_Remark() As String
    Get
      Return _approver1_remark
    End Get
    Set(ByVal rStrValue As String)
      _approver1_remark = rStrValue
    End Set
  End Property

  Public Property Approver2_By() As String
    Get
      Return _approver2_by
    End Get
    Set(ByVal rStrValue As String)
      _approver2_by = rStrValue
    End Set
  End Property

  Public Property Approver2_ByName() As String
    Get
      Return _approver2_byname
    End Get
    Set(ByVal rStrValue As String)
      _approver2_byname = rStrValue
    End Set
  End Property

  Public Property Approver2_Date() As String
    Get
      Return _approver2_date
    End Get
    Set(ByVal rStrValue As String)
      _approver2_date = rStrValue
    End Set
  End Property

  Public Property Approver2_Remark() As String
    Get
      Return _approver2_remark
    End Get
    Set(ByVal rStrValue As String)
      _approver2_remark = rStrValue
    End Set
  End Property

  Public Property HODApprover_By() As String
    Get
      Return _hodapprover_by
    End Get
    Set(ByVal rStrValue As String)
      _hodapprover_by = rStrValue
    End Set
  End Property

  Public Property HODApprover_ByName() As String
    Get
      Return _hodapprover_byname
    End Get
    Set(ByVal rStrValue As String)
      _hodapprover_byname = rStrValue
    End Set
  End Property

  Public Property HODApprover_Date() As String
    Get
      Return _hodapprover_date
    End Get
    Set(ByVal rStrValue As String)
      _hodapprover_date = rStrValue
    End Set
  End Property

  Public Property HODApprover_Remark() As String
    Get
      Return _hodapprover_remark
    End Get
    Set(ByVal rStrValue As String)
      _hodapprover_remark = rStrValue
    End Set
  End Property

  Public Property HODApprover_ID() As String
    Get
      Return _hodapprover_id
    End Get
    Set(ByVal rStrValue As String)
      _hodapprover_id = rStrValue
    End Set
  End Property

  Public Property HODDelegatee_ID() As String
    Get
      Return _hoddelegatee_id
    End Get
    Set(ByVal rStrValue As String)
      _hoddelegatee_id = rStrValue
    End Set
  End Property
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

  Public Property Description() As String
    Get
      Return _description
    End Get

    Set(ByVal rStrValue As String)
      _description = rStrValue
    End Set
  End Property

  Public Property UserType_Code() As String
    Get
      Return _usertype_code
    End Get
    Set(rStrValue As String)
      _usertype_code = rStrValue
    End Set
  End Property

  Public Property UserType_Desc() As String
    Get
      Return _usertype_desc
    End Get
    Set(rStrValue As String)
      _usertype_desc = rStrValue
    End Set
  End Property

  Public Property Department_Code As String
    Get
      Return _department_code
    End Get
    Set(rStrValue As String)
      _department_code = rStrValue
    End Set
  End Property

  Public Property Department_Desc As String
    Get
      Return _department_desc
    End Get
    Set(rStrValue As String)
      _department_desc = rStrValue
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

  Public Property Phone_No() As String
    Get
      Return _phone_no
    End Get
    Set(ByVal rStrValue As String)
      _phone_no = rStrValue
    End Set
  End Property

  Public Property Mobile() As String
    Get
      Return _mobile
    End Get
    Set(ByVal rStrValue As String)
      _mobile = rStrValue
    End Set
  End Property

  Public Property Supervisor_ID As String
    Get
      Return _supervisor_id
    End Get
    Set(rStrValue As String)
      _supervisor_id = rStrValue
    End Set
  End Property

  Public Property Supervisor_Name As String
    Get
      Return _supervisor_name
    End Get
    Set(rStrValue As String)
      _supervisor_name = rStrValue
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

  Public Property Effective_Date() As String
    Get
      Return _effective_date
    End Get
    Set(ByVal rStrValue As String)
      _effective_date = rStrValue
    End Set
  End Property

  Public Property Effective_Time() As String
    Get
      Return _effective_time
    End Get
    Set(ByVal rStrValue As String)
      _effective_time = rStrValue
    End Set
  End Property

  Public Property Request_ID() As String
    Get
      Return _request_id
    End Get
    Set(ByVal rStrValue As String)
      _request_id = rStrValue
    End Set
  End Property

  Public Property Request_Remarks() As String
    Get
      Return _request_remarks
    End Get
    Set(ByVal rStrValue As String)
      _request_remarks = rStrValue
    End Set
  End Property

  Public Property Source_Table_Type() As String
    Get
      Return _source_table_type
    End Get
    Set(ByVal rStrValue As String)
      _source_table_type = rStrValue
    End Set
  End Property

  Public Property Approval_Status() As String
    Get
      Return _approval_status
    End Get
    Set(ByVal rStrValue As String)
      _approval_status = rStrValue
    End Set
  End Property

  Public Property Approval_Status_Desc() As String
    Get
      Return _approval_status_desc
    End Get
    Set(ByVal rStrValue As String)
      _approval_status_desc = rStrValue
    End Set
  End Property

  Public Property Requester_By() As String
    Get
      Return _requester_by
    End Get
    Set(ByVal rStrValue As String)
      _requester_by = rStrValue
    End Set
  End Property

  Public Property Requester_ByName() As String
    Get
      Return _requester_byname
    End Get
    Set(ByVal rStrValue As String)
      _requester_byname = rStrValue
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

#Region "Internal Classes"
  Class InsuredEntity
    Public Code As String = String.Empty
    Public Description As String = String.Empty
  End Class

  Class DepartmentGroup
    Public Code As String = String.Empty
    Public Description As String = String.Empty
  End Class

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

  Class ClassOfInsurance
    Public Code As String = String.Empty
    Public Description As String = String.Empty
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

  Public Property ClassOfInsuranceList As List(Of ClassOfInsurance)
    Get
      Return _class_of_insurance_list
    End Get
    Set(value As List(Of ClassOfInsurance))
      _class_of_insurance_list = value
    End Set
  End Property

  Public Property InsuredEntityList As List(Of InsuredEntity)
    Get
      Return _insured_entity_list
    End Get
    Set(value As List(Of InsuredEntity))
      _insured_entity_list = value
    End Set
  End Property

  Public Property DepartmentGroupList As List(Of DepartmentGroup)
    Get
      Return _department_group_list
    End Get
    Set(value As List(Of DepartmentGroup))
      _department_group_list = value
    End Set
  End Property
#End Region

End Class
