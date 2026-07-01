Imports Microsoft.VisualBasic

Public Class RCS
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

  Private _user_id As Integer = 0
  Private _user_login_id As String = String.Empty
  Private _user_name As String = String.Empty
  Private _password As String = String.Empty

  Private _role_id As Integer = 0
  Private _role_desc As String = String.Empty
  Private _joined_date As String = String.Empty
  Private _confirmation As Boolean = False
  Private _confirmation_date As String = String.Empty
  Private _account_name As String = String.Empty
  Private _allow_login As Boolean = False
  Private _company_id As Integer = 0
  Private _company_desc As String = String.Empty
  Private _attempt As Integer = 0
  Private _full_name As String = String.Empty
  Private _resignation_date As String = String.Empty
  Private _department_head_id As Integer = Nothing

  Private _status_user As Boolean = False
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

#Region "Private Variables (User Details)"

  Private _employee_id As String = String.Empty
  Private _email As String = String.Empty
  Private _mobile_no As String = String.Empty
  Private _phone_no As String = String.Empty
  Private _job_title As String = String.Empty
  Private _description As String = String.Empty
  Private _department_id As Integer = 0
  Private _department_desc As String = String.Empty

#End Region

#Region "Private Variables (User Role)"

  Private _role_name As String = String.Empty
  Private _role_announcement_view As Boolean = False
  Private _role_announcement_add As Boolean = False
  Private _role_announcement_edit As Boolean = False
  Private _role_announcement_delete As Boolean = False
  Private _role_cashvoucher_view As Boolean = False
  Private _role_cashvoucher_add As Boolean = False
  Private _role_cashvoucher_edit As Boolean = False
  Private _role_cashvoucher_delete As Boolean = False
  Private _role_transactions_view As Boolean = False
  Private _role_transactions_add As Boolean = False
  Private _role_transactions_edit As Boolean = False
  Private _role_transactions_delete As Boolean = False
  Private _role_reports_view As Boolean = False
  Private _role_reports_add As Boolean = False
  Private _role_reports_edit As Boolean = False
  Private _role_reports_delete As Boolean = False
  Private _role_administration_view As Boolean = False
  Private _role_administration_add As Boolean = False
  Private _role_administration_edit As Boolean = False
  Private _role_administration_delete As Boolean = False

  Private _role_global_view As Boolean = False
  Private _role_user As Boolean = False
  Private _role_department_head As Boolean = False
  Private _role_accountant As Boolean = False
  Private _role_management As Boolean = False

  Private _role_custodian_panel As Boolean = False
  Private _role_hr_panel As Boolean = False
  Private _role_admin_panel As Boolean = False
  Private _role_admin_general_panel As Boolean = False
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

  Public Property User_ID() As Integer
    Get
      Return _user_id
    End Get
    Set(ByVal rIntValue As Integer)
      _user_id = rIntValue
    End Set
  End Property

  Public Property User_Login_ID() As String
    Get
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

  Public Property Password() As String
    Get
      Return _password
    End Get
    Set(ByVal rStrValue As String)
      _password = rStrValue
    End Set
  End Property

  Public Property Role_ID() As Integer
    Get
      Return _role_id
    End Get
    Set(ByVal rIntValue As Integer)
      _role_id = rIntValue
    End Set
  End Property

  Public Property Role_Desc() As String
    Get
      Return _role_desc
    End Get
    Set(ByVal rStrValue As String)
      _role_desc = rStrValue
    End Set
  End Property

  Public Property Joined_Date() As String
    Get
      Return _joined_date
    End Get
    Set(ByVal rStrValue As String)
      _joined_date = rStrValue
    End Set
  End Property

  Public Property Confirmation() As Boolean
    Get
      Return _confirmation
    End Get
    Set(ByVal rBlnValue As Boolean)
      _confirmation = rBlnValue
    End Set
  End Property

  Public Property Confirmation_Date() As String
    Get
      Return _confirmation_date
    End Get
    Set(ByVal rStrValue As String)
      _confirmation_date = rStrValue
    End Set
  End Property

  Public Property Account_Name() As String
    Get
      Return _account_name
    End Get
    Set(ByVal rStrValue As String)
      _account_name = rStrValue
    End Set
  End Property

  Public Property Allow_Login() As Boolean
    Get
      Return _allow_login
    End Get
    Set(ByVal rBlnValue As Boolean)
      _allow_login = rBlnValue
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

  Public Property Company_Desc() As String
    Get
      Return _company_desc
    End Get
    Set(ByVal rStrValue As String)
      _company_desc = rStrValue
    End Set
  End Property

  Public Property Attempt() As Integer
    Get
      Return _attempt
    End Get
    Set(ByVal rIntValue As Integer)
      _attempt = rIntValue
    End Set
  End Property

  Public Property Full_Name() As String
    Get
      Return _full_name
    End Get
    Set(ByVal rStrValue As String)
      _full_name = rStrValue
    End Set
  End Property

  Public Property Department_Head_ID() As Integer
    Get
      Return _department_head_id
    End Get
    Set(ByVal rIntValue As Integer)
      _department_head_id = rIntValue
    End Set
  End Property

  Public Property Resignation_Date() As String
    Get
      Return _resignation_date
    End Get
    Set(ByVal rStrValue As String)
      _resignation_date = rStrValue
    End Set
  End Property

  Public Property Status_User() As Boolean
    Get
      Return _status_user
    End Get
    Set(ByVal rBlnValue As Boolean)
      _status_user = rBlnValue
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

#Region "Public Properties (User Details)"

  Public Property Employee_ID() As String
    Get
      Return _employee_id
    End Get
    Set(ByVal rStrValue As String)
      _employee_id = rStrValue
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

  Public Property Mobile_No() As String
    Get
      Return _mobile_no
    End Get
    Set(ByVal rStrValue As String)
      _mobile_no = rStrValue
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

  Public Property Job_Title() As String
    Get
      Return _job_title
    End Get
    Set(ByVal rStrValue As String)
      _job_title = rStrValue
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

  Public Property Department_ID() As Integer
    Get
      Return _department_id
    End Get
    Set(ByVal rIntValue As Integer)
      _department_id = rIntValue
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

#Region "Public Properties (User Role)"


  Public Property Role_Name() As String
    Get
      Return _role_name
    End Get
    Set(ByVal rStrValue As String)
      _role_name = rStrValue
    End Set
  End Property

  Public Property Role_Announcement_View() As Boolean
    Get
      Return _role_announcement_view
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_announcement_view = rBlnValue
    End Set
  End Property

  Public Property Role_Announcement_Add() As Boolean
    Get
      Return _role_announcement_add
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_announcement_add = rBlnValue
    End Set
  End Property

  Public Property Role_Announcement_Edit() As Boolean
    Get
      Return _role_announcement_edit
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_announcement_edit = rBlnValue
    End Set
  End Property

  Public Property Role_Announcement_Delete() As Boolean
    Get
      Return _role_announcement_delete
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_announcement_delete = rBlnValue
    End Set
  End Property

  Public Property Role_CashVoucher_View() As Boolean
    Get
      Return _role_cashvoucher_view
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_cashvoucher_view = rBlnValue
    End Set
  End Property

  Public Property Role_CashVoucher_Add() As Boolean
    Get
      Return _role_cashvoucher_add
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_cashvoucher_add = rBlnValue
    End Set
  End Property

  Public Property Role_CashVoucher_Edit() As Boolean
    Get
      Return _role_cashvoucher_edit
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_cashvoucher_edit = rBlnValue
    End Set
  End Property

  Public Property Role_CashVoucher_Delete() As Boolean
    Get
      Return _role_cashvoucher_delete
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_cashvoucher_delete = rBlnValue
    End Set
  End Property

  Public Property Role_Transactions_View() As Boolean
    Get
      Return _role_transactions_view
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_transactions_view = rBlnValue
    End Set
  End Property

  Public Property Role_Transactions_Add() As Boolean
    Get
      Return _role_transactions_add
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_transactions_add = rBlnValue
    End Set
  End Property

  Public Property Role_Transactions_Edit() As Boolean
    Get
      Return _role_transactions_edit
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_transactions_edit = rBlnValue
    End Set
  End Property

  Public Property Role_Transactions_Delete() As Boolean
    Get
      Return _role_transactions_delete
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_transactions_delete = rBlnValue
    End Set
  End Property

  Public Property Role_Reports_View() As Boolean
    Get
      Return _role_reports_view
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_reports_view = rBlnValue
    End Set
  End Property

  Public Property Role_Reports_Add() As Boolean
    Get
      Return _role_reports_add
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_reports_add = rBlnValue
    End Set
  End Property

  Public Property Role_Reports_Edit() As Boolean
    Get
      Return _role_reports_edit
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_reports_edit = rBlnValue
    End Set
  End Property

  Public Property Role_Reports_Delete() As Boolean
    Get
      Return _role_reports_delete
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_reports_delete = rBlnValue
    End Set
  End Property

  Public Property Role_Administration_View() As Boolean
    Get
      Return _role_administration_view
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_administration_view = rBlnValue
    End Set
  End Property

  Public Property Role_Administration_Add() As Boolean
    Get
      Return _role_administration_add
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_administration_add = rBlnValue
    End Set
  End Property

  Public Property Role_Administration_Edit() As Boolean
    Get
      Return _role_administration_edit
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_administration_edit = rBlnValue
    End Set
  End Property

  Public Property Role_Administration_Delete() As Boolean
    Get
      Return _role_administration_delete
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_administration_delete = rBlnValue
    End Set
  End Property

  Public Property Role_Global_View() As Boolean
    Get
      Return _role_global_view
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_global_view = rBlnValue
    End Set
  End Property

  Public Property Role_User() As Boolean
    Get
      Return _role_user
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_user = rBlnValue
    End Set
  End Property

  Public Property Role_Department_Head() As Boolean
    Get
      Return _role_department_head
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_department_head = rBlnValue
    End Set
  End Property

  Public Property Role_Accountant() As Boolean
    Get
      Return _role_accountant
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_accountant = rBlnValue
    End Set
  End Property

  Public Property Role_Management() As Boolean
    Get
      Return _role_management
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_management = rBlnValue
    End Set
  End Property

  Public Property Role_Custodian_Panel() As Boolean
    Get
      Return _role_custodian_panel
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_custodian_panel = rBlnValue
    End Set
  End Property

  Public Property Role_HR_Panel() As Boolean
    Get
      Return _role_hr_panel
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_hr_panel = rBlnValue
    End Set
  End Property

  Public Property Role_Admin_Panel() As Boolean
    Get
      Return _role_admin_panel
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_admin_panel = rBlnValue
    End Set
  End Property

  Public Property Role_Admin_General_Panel() As Boolean
    Get
      Return _role_admin_general_panel
    End Get
    Set(ByVal rBlnValue As Boolean)
      _role_admin_general_panel = rBlnValue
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
