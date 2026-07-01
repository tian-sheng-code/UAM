Imports Microsoft.VisualBasic

Public Class External

#Region "Constructors"

  Public Sub New()
  End Sub

  Public Sub New(ByVal rStrSystemDescription As String)
    Me._system_description = rStrSystemDescription
  End Sub

#End Region

#Region "Private Variables (System)"

  Private _company_code As String = String.Empty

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
  Private _status As String = String.Empty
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

#End Region

#Region "Private Variables (User)"

  Private _user_id As String = String.Empty
  Private _user_name As String = String.Empty
  Private _email As String = String.Empty
  Private _employee_id As String = String.Empty
  Private _status_user As String = String.Empty
  Private _status_user_desc As String = String.Empty
  Private _effective_date As String = String.Empty
  Private _effective_time As String = String.Empty

  Private _request_id As String = String.Empty
  Private _request_remarks As String = String.Empty
  Private _source_table_type As String = String.Empty
  Private _approval_status As String = String.Empty
  Private _approval_status_desc As String = String.Empty
  Private _requester_by As String = String.Empty
  Private _requester_byname As String = String.Empty

  Private _lastmodified_date As String = String.Empty
  Private _lastmodified_by As String = String.Empty
  Private _lastmodified_by_name As String = String.Empty

  Private _created_by As String = String.Empty
  Private _created_byname As String = String.Empty
  Private _creation_date As String = String.Empty

#End Region

#Region "Private Variables (User Role)"

  Private _userrole_code As String = String.Empty
  Private _userrole_desc As String = String.Empty
  Private _userrole_desc_local As String = String.Empty
  Private _userrole_sequence As Integer = 0
  Private _userrole_status As String = String.Empty
  Private _userrole_status_desc As String = String.Empty

#End Region

#Region "Private Variables (User Database)"

  Private _userdatabase_code As String = String.Empty
  Private _userdatabase_desc As String = String.Empty
  Private _userdatabase_desc_local As String = String.Empty
  Private _userdatabase_sequence As Integer = 0
  Private _userdatabase_status As String = String.Empty
  Private _userdatabase_status_desc As String = String.Empty

#End Region

#Region "Private Variables (Supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty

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

  Public Property Status() As String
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

  Public Property User_Name() As String
    Get
      Return _user_name
    End Get
    Set(ByVal rStrValue As String)
      _user_name = rStrValue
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

  Public Property Status_User() As String
    Get
      Return _status_user
    End Get
    Set(ByVal rStrValue As String)
      _status_user = rStrValue
    End Set
  End Property

  Public Property Status_User_Desc() As String
    Get
      Return _status_user_desc
    End Get
    Set(ByVal rStrValue As String)
      _status_user_desc = rStrValue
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

  Public Property Created_ByName() As String
    Get
      Return _created_byname
    End Get
    Set(ByVal rStrValue As String)
      _created_byname = rStrValue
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

  Public Property LastModified_By() As String
    Get
      Return _lastmodified_by
    End Get
    Set(ByVal rStrValue As String)
      _lastmodified_by = rStrValue
    End Set
  End Property

  Public Property LastModified_ByName() As String
    Get
      Return _lastmodified_by_name
    End Get
    Set(ByVal rStrValue As String)
      _lastmodified_by_name = rStrValue
    End Set
  End Property

  Public Property LastModified_Date() As String
    Get
      Return _lastmodified_date
    End Get
    Set(ByVal rStrValue As String)
      _lastmodified_date = rStrValue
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

#Region "Public Properties (Supporting)"

  Public Property Section_ID() As String
    Get
      Return _section_id
    End Get
    Set(ByVal rStrValue As String)
      _section_id = rStrValue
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

#End Region

End Class
