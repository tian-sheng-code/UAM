
Public Class SystemAccess

#Region "Constructors"

    Public Sub New()
    End Sub

    Public Sub New(ByVal rStrSystemDescription As String)
        Me._system_description = rStrSystemDescription
    End Sub

    Public Sub New(ByVal rObjSystemAccess As SystemAccess)
        Me._company_code = rObjSystemAccess.Company_Code

        Me._system_code = rObjSystemAccess.System_Code
        Me._system_companyname = rObjSystemAccess.System_CompanyName
        Me._system_description = rObjSystemAccess.System_Description

        Me._conn_servername = rObjSystemAccess.Conn_ServerName
        Me._conn_databasename = rObjSystemAccess.Conn_DatabaseName
        Me._conn_userid = rObjSystemAccess.Conn_UserId
        Me._conn_password = rObjSystemAccess.Conn_Password

        Me._access_tablename = rObjSystemAccess.Access_TableName
        Me._access_useridfield = rObjSystemAccess.Access_UserIDField
        Me._access_statusfield = rObjSystemAccess.Access_StatusField
        Me._access_statusinactivevalue = rObjSystemAccess.Access_StatusInactiveValue

        Me._remark = rObjSystemAccess.Remark
        Me._status = rObjSystemAccess.Status
        Me._status_description = rObjSystemAccess.Status_Description

        Me._conn_status = rObjSystemAccess.Conn_Status
        Me._navigate_url = rObjSystemAccess.Navigate_Url
        Me._requested_effective_date = rObjSystemAccess.Requested_Effective_Date

        Me._approvalcondition_code = rObjSystemAccess.ApprovalCondition_Code
        Me._approvalcondition_description = rObjSystemAccess.ApprovalCondition_Description
        Me._approver1_by = rObjSystemAccess.Approver1_By
        Me._approver1_byname = rObjSystemAccess.Approver1_ByName
        Me._approver1_date = rObjSystemAccess.Approver1_Date
        Me._approver1_remark = rObjSystemAccess.Approver1_Remark
        Me._approver2_by = rObjSystemAccess.Approver2_By
        Me._approver2_byname = rObjSystemAccess.Approver2_ByName
        Me._approver2_date = rObjSystemAccess.Approver2_Date
        Me._approver2_remark = rObjSystemAccess.Approver2_Remark

        Me._created_by = rObjSystemAccess.Created_By
        Me._created_byname = rObjSystemAccess.Created_ByName
        Me._creation_date = rObjSystemAccess.Creation_Date
        Me._lastupdated_by = rObjSystemAccess.LastUpdated_By
        Me._lastupdated_byname = rObjSystemAccess.LastUpdated_ByName
        Me._lastupdated_date = rObjSystemAccess.LastUpdated_Date

        Me._unikey = Me.Unikey
        Me._user_id_value = rObjSystemAccess.User_ID_Value
        Me._status_value = rObjSystemAccess.Status_Value
        Me._request_type = rObjSystemAccess.Request_Type
        Me._request_type_desc = rObjSystemAccess.Request_Type_Desc

        Me._ems_api_token_url = rObjSystemAccess._ems_api_token_url
        Me._ems_api_url = rObjSystemAccess._ems_api_url
        Me._ems_api_client_id = rObjSystemAccess._ems_api_client_id
        Me._ems_api_client_secret = rObjSystemAccess._ems_api_client_secret
        Me._ems_project_id = rObjSystemAccess._ems_project_id
        Me._ems_project_code = rObjSystemAccess._ems_project_code

        Me._ExternalUserStatus = rObjSystemAccess._ExternalUserStatus
        Me._SourceUserStatus = rObjSystemAccess._SourceUserStatus
    End Sub

#End Region

#Region "Private Variables (Standard)"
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
    Private _multiple_role As String = String.Empty
    Private _status As String = String.Empty
    Private _status_description As String = String.Empty
    Private _system_owner As String = String.Empty
    Private _template_url As String = String.Empty
    Private _summary As String = String.Empty

    Private _conn_status As String = String.Empty
    Private _navigate_url As String = String.Empty
    Private _userid_format As String = String.Empty
    Private _userid_format_desc As String = String.Empty
    Private _password_type As String = String.Empty
    Private _password_type_desc As String = String.Empty
    Private _password_generate As String = String.Empty
    Private _requested_effective_date As String = String.Empty
    Private _approvalcondition_code As String = String.Empty
    Private _approvalcondition_description As String = String.Empty
    Private _approver1_by As String = String.Empty
    Private _approver1_byname As String = String.Empty
    Private _approver1_date As String = String.Empty
    Private _approver1_remark As String = String.Empty
    Private _approver2_by As String = String.Empty
    Private _approver2_byname As String = String.Empty
    Private _approver2_date As String = String.Empty
    Private _approver2_remark As String = String.Empty

    Private _hodapprover_by As String = String.Empty
    Private _hodapprover_remark As String = String.Empty
    Private _hodapprover_byname As String = String.Empty
    Private _hodapprover_date As String = String.Empty

    Private _created_by As String = String.Empty
    Private _created_byname As String = String.Empty
    Private _creation_date As String = String.Empty
    Private _lastupdated_by As String = String.Empty
    Private _lastupdated_byname As String = String.Empty
    Private _lastupdated_date As String = String.Empty

    Private _system_type As String = String.Empty
    Private _system_address As String = String.Empty
    Private _system_groupcode As String = String.Empty
    Private _system_icon As String = String.Empty

    Private _ems_api_token_url As String = String.Empty
    Private _ems_api_url As String = String.Empty
    Private _ems_api_client_id As String = String.Empty
    Private _ems_api_client_secret As String = String.Empty
    Private _ems_project_id As String = String.Empty
    Private _ems_project_code As String = String.Empty
    Private _ExternalUserStatus As String = String.Empty
    Private _SourceUserStatus As String = String.Empty


#End Region

#Region "Private Variables (History)"
    Private _unikey As Long = 0

    Private _user_id_value As String = String.Empty
    Private _status_value As String = String.Empty
    Private _request_type As String = String.Empty
    Private _request_type_desc As String = String.Empty

    Private _previous_status As String = String.Empty

#End Region

#Region "Private Variables (System Department)"

    Private _orgstruct_code As String = String.Empty
    Private _orgstruct_desc As String = String.Empty
    Private _department_code As String = String.Empty
    Private _department_desc As String = String.Empty

#End Region

#Region "Private Variables (Request)"

    Private _request_id As String = String.Empty
    Private _employee_id As String = String.Empty
    Private _employee_name As String = String.Empty
    Private _request_by As String = String.Empty
    Private _request_byname As String = String.Empty
    Private _request_status As String = String.Empty
    Private _request_status_desc As String = String.Empty
    Private _request_remarks As String = String.Empty
    Private _user_id As String = String.Empty
    Private _user_Type As String = String.Empty
    Private _onbehalf_by As String = String.Empty
    Private _onbehalf_byname As String = String.Empty
    Private _email_key As String = String.Empty

#End Region

#Region "Private Variables (Supporting)"

    Private _section_id As String = String.Empty
    Private _action As String = String.Empty

#End Region

#Region "Public Properties (Standard)"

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

    Public Property MultipleRole() As String
        Get
            Return _multiple_role
        End Get
        Set(ByVal rStrValue As String)
            _multiple_role = rStrValue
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

    Public Property System_Owner() As String
        Get
            Return _system_owner
        End Get
        Set(ByVal rStrValue As String)
            _system_owner = rStrValue
        End Set
    End Property

    Public Property Template_URL() As String
        Get
            Return _template_url
        End Get
        Set(ByVal rStrValue As String)
            _template_url = rStrValue
        End Set
    End Property

    Public Property Summary() As String
        Get
            Return _summary
        End Get
        Set(ByVal rStrValue As String)
            _summary = rStrValue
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

    Public Property Navigate_Url() As String
        Get
            Return _navigate_url
        End Get
        Set(ByVal rStrValue As String)
            _navigate_url = rStrValue
        End Set
    End Property

    Public Property UserID_Format() As String
        Get
            Return _userid_format
        End Get
        Set(ByVal rStrValue As String)
            _userid_format = rStrValue
        End Set
    End Property

    Public Property UserID_Format_Desc() As String
        Get
            Return _userid_format_desc
        End Get
        Set(ByVal rStrValue As String)
            _userid_format_desc = rStrValue
        End Set
    End Property

    Public Property Password_Type() As String
        Get
            Return _password_type
        End Get
        Set(ByVal rStrValue As String)
            _password_type = rStrValue
        End Set
    End Property

    Public Property Password_Type_Desc() As String
        Get
            Return _password_type_desc
        End Get
        Set(ByVal rStrValue As String)
            _password_type_desc = rStrValue
        End Set
    End Property

    Public Property Password_Generate() As String
        Get
            Return _password_generate
        End Get
        Set(ByVal rStrValue As String)
            _password_generate = rStrValue
        End Set
    End Property

    Public Property Requested_Effective_Date() As String
        Get
            Return _requested_effective_date
        End Get
        Set(ByVal rStrValue As String)
            _requested_effective_date = rStrValue
        End Set
    End Property

    Public Property ApprovalCondition_Code() As String
        Get
            Return _approvalcondition_code
        End Get
        Set(ByVal rStrValue As String)
            _approvalcondition_code = rStrValue
        End Set
    End Property

    Public Property ApprovalCondition_Description() As String
        Get
            Return _approvalcondition_description
        End Get
        Set(ByVal rStrValue As String)
            _approvalcondition_description = rStrValue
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


    Public Property Approver2_Remark() As String
        Get
            Return _approver2_remark
        End Get
        Set(ByVal rStrValue As String)
            _approver2_remark = rStrValue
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

    Public Property LastUpdated_By() As String
        Get
            Return _lastupdated_by
        End Get
        Set(ByVal rStrValue As String)
            _lastupdated_by = rStrValue
        End Set
    End Property

    Public Property LastUpdated_ByName() As String
        Get
            Return _lastupdated_byname
        End Get
        Set(ByVal rStrValue As String)
            _lastupdated_byname = rStrValue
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

    Public Property System_Type() As String
        Get
            Return _system_type
        End Get
        Set(ByVal rStrValue As String)
            _system_type = rStrValue
        End Set
    End Property

    Public Property System_Address() As String
        Get
            Return _system_address
        End Get
        Set(ByVal rStrValue As String)
            _system_address = rStrValue
        End Set
    End Property

    Public Property System_GroupCode() As String
        Get
            Return _system_groupcode
        End Get
        Set(ByVal rStrValue As String)
            _system_groupcode = rStrValue
        End Set
    End Property

    Public Property System_Icon() As String
        Get
            Return _system_icon
        End Get
        Set(ByVal rStrValue As String)
            _system_icon = rStrValue
        End Set
    End Property

    Public Property EMS_Api_Token_URL() As String
        Get
            Return _ems_api_token_url
        End Get
        Set(ByVal rStrValue As String)
            _ems_api_token_url = rStrValue
        End Set
    End Property

    Public Property EMS_Api_URL() As String
        Get
            Return _ems_api_url
        End Get
        Set(ByVal rStrValue As String)
            _ems_api_url = rStrValue
        End Set
    End Property

    Public Property EMS_Api_Client_Id() As String
        Get
            Return _ems_api_client_id
        End Get
        Set(ByVal rStrValue As String)
            _ems_api_client_id = rStrValue
        End Set
    End Property

    Public Property EMS_Api_Client_Secret() As String
        Get
            Return _ems_api_client_secret
        End Get
        Set(ByVal rStrValue As String)
            _ems_api_client_secret = rStrValue
        End Set
    End Property

    Public Property EMS_Project_Id() As String
        Get
            Return _ems_project_id
        End Get
        Set(ByVal rStrValue As String)
            _ems_project_id = rStrValue
        End Set
    End Property

    Public Property EMS_Project_Code() As String
        Get
            Return _ems_project_code
        End Get
        Set(ByVal rStrValue As String)
            _ems_project_code = rStrValue
        End Set
    End Property

    Public Property ExternalUserStatus() As String
        Get
            Return _ExternalUserStatus
        End Get
        Set(ByVal rStrValue As String)
            _ExternalUserStatus = rStrValue
        End Set
    End Property
    Public Property SourceUserStatus() As String
        Get
            Return _SourceUserStatus
        End Get
        Set(ByVal rStrValue As String)
            _SourceUserStatus = rStrValue
        End Set
    End Property





#End Region

#Region "Public Properties (History)"

    Public Property Unikey() As Long
        Get
            Return _unikey
        End Get
        Set(ByVal rLngValue As Long)
            _unikey = rLngValue
        End Set
    End Property

    Public Property User_ID_Value() As String
        Get
            Return _user_id_value
        End Get
        Set(ByVal rStrValue As String)
            _user_id_value = rStrValue
        End Set
    End Property

    Public Property User_Type() As String
        Get
            Return _user_Type
        End Get
        Set(ByVal rStrValue As String)
            _user_Type = rStrValue
        End Set
    End Property


    Public Property Status_Value() As String
        Get
            Return _status_value
        End Get
        Set(ByVal rStrValue As String)
            _status_value = rStrValue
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

    Public Property Request_Type_Desc() As String
        Get
            Return _request_type_desc
        End Get
        Set(ByVal rStrValue As String)
            _request_type_desc = rStrValue
        End Set
    End Property

    Public Property Previous_Status() As String
        Get
            Return _previous_status
        End Get
        Set(ByVal rStrValue As String)
            _previous_status = rStrValue
        End Set
    End Property
#End Region

#Region "Public Properties (System Department)"

    Public Property OrgStruct_Code() As String
        Get
            Return _orgstruct_code
        End Get
        Set(ByVal rStrValue As String)
            _orgstruct_code = rStrValue
        End Set
    End Property

    Public Property OrgStruct_Desc() As String
        Get
            Return _orgstruct_desc
        End Get
        Set(ByVal rStrValue As String)
            _orgstruct_desc = rStrValue
        End Set
    End Property

    Public Property Department_Code() As String
        Get
            Return _department_code
        End Get
        Set(ByVal rStrValue As String)
            _department_code = rStrValue
        End Set
    End Property

    Public Property Department_Desc() As String
        Get
            Return _department_desc
        End Get
        Set(ByVal rStrValue As String)
            _department_desc = rStrValue
        End Set
    End Property

#End Region

#Region "Public Properties (Request)"

    Public Property Request_ID() As String
        Get
            Return _request_id
        End Get
        Set(ByVal rStrValue As String)
            _request_id = rStrValue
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

    Public Property Employee_Name() As String
        Get
            Return _employee_name
        End Get
        Set(ByVal rStrValue As String)
            _employee_name = rStrValue
        End Set
    End Property

    Public Property Request_By() As String
        Get
            Return _request_by
        End Get
        Set(ByVal rStrValue As String)
            _request_by = rStrValue
        End Set
    End Property

    Public Property Request_ByName() As String
        Get
            Return _request_byname
        End Get
        Set(ByVal rStrValue As String)
            _request_byname = rStrValue
        End Set
    End Property

    Public Property Request_Status() As String
        Get
            Return _request_status
        End Get
        Set(ByVal rStrValue As String)
            _request_status = rStrValue
        End Set
    End Property

    Public Property Request_Status_Desc() As String
        Get
            Return _request_status_desc
        End Get
        Set(ByVal rStrValue As String)
            _request_status_desc = rStrValue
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

    Public Property User_ID() As String
        Get
            Return _user_id
        End Get
        Set(ByVal rStrValue As String)
            _user_id = rStrValue
        End Set
    End Property


    Public Property OnBehalf_By() As String
        Get
            Return _onbehalf_by
        End Get
        Set(ByVal rStrValue As String)
            _onbehalf_by = rStrValue
        End Set
    End Property

    Public Property OnBehalf_ByName() As String
        Get
            Return _onbehalf_byname
        End Get
        Set(ByVal rStrValue As String)
            _onbehalf_byname = rStrValue
        End Set
    End Property

    Public Property Email_Key() As String
        Get
            Return _email_key
        End Get
        Set(ByVal rStrValue As String)
            _email_key = rStrValue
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

Public Class SystemUser

    Public Property SystemCode As String
    Public Property SystemDescription As String

    Property Conn_DatabaseName As String
    Public Property UserID As String
    Public Property EmpID As String
    Public Property EmpName As String

    Public Property Designation As String
    Public Property Email As String
    Public Property AD_Acct As String
    Public Property AD_Status As String
    Public Property AD_LastLogon As Date
    Public Property AD_Server As String
    Public Property Status As String
    Public Property StatusInUAM As String
    Public Property EmpStatus As String
    Public Property Remark As String
    Public Property LastModifiedDate As DateTime
    Public Property OfficialLast_Date As String
    Public Property UAM_Instance_Main As String
    Public Property UAM_Instance_List As String

End Class

Public Class datatableColumn

    Public Property propName As String
    Public Property colName As String

    Public Sub New(propName As String, colName As String)
        Me.propName = propName
        Me.colName = colName
    End Sub
End Class

