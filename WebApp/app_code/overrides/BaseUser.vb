Imports Microsoft.VisualBasic
Imports System.Xml.Serialization
Imports System

<Serializable()> Public Class BaseUser

#Region "protected Variables (User)"
  Protected _user_id As String = String.Empty
  Protected _user_login_id As String = String.Empty
  Protected _user_name As String = String.Empty
  Protected _password As String = String.Empty
  Protected _email As String = String.Empty
  Protected _employee_id As String = String.Empty
  Protected _effective_date As String = String.Empty
  Protected _effective_time As String = String.Empty

  Protected _request_id As String = String.Empty
  Protected _request_remarks As String = String.Empty
  Protected _source_table_type As String = String.Empty
  Protected _approval_status As String = String.Empty
  Protected _approval_status_desc As String = String.Empty
  Protected _requester_by As String = String.Empty
  Protected _requester_byname As String = String.Empty
  Protected _request_type As String = String.Empty

  Protected _lastupdated_date As String = String.Empty
  Protected _lastupdated_by As String = String.Empty
  Protected _lastupdated_by_name As String = String.Empty

  Protected _created_by As String = String.Empty
  Protected _created_byname As String = String.Empty
  Protected _creation_date As String = String.Empty

  Protected _active_from As String = String.Empty
  Protected _active_until As String = String.Empty
#End Region

#Region "protected Variables (System)"

  Protected _company_code As String = String.Empty

  Protected _system_code As String = String.Empty
  Protected _system_companyname As String = String.Empty
  Protected _system_description As String = String.Empty

  Protected _conn_servername As String = String.Empty
  Protected _conn_databasename As String = String.Empty
  Protected _conn_userid As String = String.Empty
  Protected _conn_password As String = String.Empty

  Protected _access_tablename As String = String.Empty
  Protected _access_useridfield As String = String.Empty
  Protected _access_statusfield As String = String.Empty
  Protected _access_statusinactivevalue As String = String.Empty

  Protected _remark As String = String.Empty
  Protected _status As String = String.Empty
  Protected _status_description As String = String.Empty

  Protected _conn_status As String = String.Empty
  Protected _navigate_url As String = String.Empty

  Protected _approval_condition_code As String = String.Empty
  Protected _approver1_by As String = String.Empty
  Protected _approver1_remark As String = String.Empty
  Protected _approver1_byname As String = String.Empty
  Protected _approver1_date As String = String.Empty
  Protected _approver2_by As String = String.Empty
  Protected _approver2_byname As String = String.Empty
  Protected _approver2_date As String = String.Empty
  Protected _approver2_remark As String = String.Empty

  Protected _hodapprover_by As String = String.Empty
  Protected _hodapprover_remark As String = String.Empty
  Protected _hodapprover_byname As String = String.Empty
  Protected _hodapprover_date As String = String.Empty

  Protected _hodapprover_id As String = String.Empty
  Protected _hoddelegatee_id As String = String.Empty

  Protected _system_id As String = String.Empty

#End Region

#Region "protected Variables (Supporting)"

  Protected _section_id As String = String.Empty
  Protected _action As String = String.Empty
  Protected _data As String = String.Empty

#End Region

#Region "Public Properties (User)"

  Public Property User_ID() As String
    Get
      Return _user_id
    End Get
    Set(ByVal rStrValue As String)
      _user_id = rStrValue
    End Set
  End Property

  Public Overridable Property User_Login_ID() As String
    Get
      If _user_login_id = "" Then Return _user_id
      Return _user_login_id
    End Get
    Set(ByVal rStrValue As String)
      _user_login_id = rStrValue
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

  <XmlIgnore> Public Property Password() As String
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

  <XmlIgnore> Public Property Source_Table_Type() As String
    Get
      Return _source_table_type
    End Get
    Set(ByVal rStrValue As String)
      _source_table_type = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Approval_Status() As String
    Get
      Return _approval_status
    End Get
    Set(ByVal rStrValue As String)
      _approval_status = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Approval_Status_Desc() As String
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

  Public Property Request_Type() As String
    Get
      Return _request_type
    End Get
    Set(ByVal rStrValue As String)
      _request_type = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Created_By() As String
    Get
      Return _created_by
    End Get
    Set(ByVal rStrValue As String)
      _created_by = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Created_ByName() As String
    Get
      Return _created_byname
    End Get
    Set(ByVal rStrValue As String)
      _created_byname = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Creation_Date() As String
    Get
      Return _creation_date
    End Get
    Set(ByVal rStrValue As String)
      _creation_date = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property LastUpdated_By() As String
    Get
      Return _lastupdated_by
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_by = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property LastUpdated_ByName() As String
    Get
      Return _lastupdated_by_name
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_by_name = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property LastUpdated_Date() As String
    Get
      Return _lastupdated_date
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_date = rStrValue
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

#Region "Public Properties (System)"

  Public Property Company_Code() As String
    Get
      Return _company_code
    End Get
    Set(ByVal rStrValue As String)
      _company_code = rStrValue
    End Set
  End Property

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

  <XmlIgnore> Public Property Conn_ServerName() As String
    Get
      Return _conn_servername
    End Get
    Set(ByVal rStrValue As String)
      _conn_servername = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Conn_DatabaseName() As String
    Get
      Return _conn_databasename
    End Get
    Set(ByVal rStrValue As String)
      _conn_databasename = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Conn_UserId() As String
    Get
      Return _conn_userid
    End Get
    Set(ByVal rStrValue As String)
      _conn_userid = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Conn_Password() As String
    Get
      Return _conn_password
    End Get
    Set(ByVal rStrValue As String)
      _conn_password = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Access_TableName() As String
    Get
      Return _access_tablename
    End Get
    Set(ByVal rStrValue As String)
      _access_tablename = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Access_UserIDField() As String
    Get
      Return _access_useridfield
    End Get
    Set(ByVal rStrValue As String)
      _access_useridfield = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Access_StatusField() As String
    Get
      Return _access_statusfield
    End Get
    Set(ByVal rStrValue As String)
      _access_statusfield = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Access_StatusInactiveValue() As String
    Get
      Return _access_statusinactivevalue
    End Get
    Set(ByVal rStrValue As String)
      _access_statusinactivevalue = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Remark() As String
    Get
      Return _remark
    End Get
    Set(ByVal rStrValue As String)
      _remark = rStrValue
    End Set
  End Property

  Public Overridable Property Status() As String
    Get
      Return _status
    End Get
    Set(ByVal rStrValue As String)
      _status = rStrValue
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

  Public Overridable Property Status_Desc() As String
    Get
      Return _status_description
    End Get
    Set(ByVal rStrValue As String)
      _status_description = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Conn_Status() As String
    Get
      Return _conn_status
    End Get
    Set(ByVal rStrValue As String)
      _conn_status = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Navigate_URL() As String
    Get
      Return _navigate_url
    End Get
    Set(ByVal rStrValue As String)
      _navigate_url = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Approval_Condition_Code() As String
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

  Public Property System_ID() As String
    Get
      Return _system_id
    End Get
    Set(ByVal rStrValue As String)
      _system_id = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Overridable ReadOnly Property Approval_Form As String
    Get
      Return System_ID & "_APPROVALFORM"
    End Get
  End Property
#End Region

#Region "Public Properties (Supporting)"

  Public Property Section_ID() As String
    Get
      Return _section_id
    End Get
    Set(ByVal rStrValue As String)
      _section_id = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Action() As String
    Get
      Return _action
    End Get

    Set(ByVal rStrValue As String)
      _action = rStrValue
    End Set
  End Property

  <XmlIgnore> Public Property Data() As String
    Get
      Return _data
    End Get

    Set(ByVal rStrValue As String)
      _data = rStrValue
    End Set
  End Property

#End Region

End Class
