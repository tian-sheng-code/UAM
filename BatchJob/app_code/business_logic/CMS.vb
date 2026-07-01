Imports Microsoft.VisualBasic

Public Class CMS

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
  Private _password As String = String.Empty
  Private _email As String = String.Empty
  Private _employee_id As String = String.Empty
  Private _department As String = String.Empty
  Private _access_mode As Integer = 0
  Private _user_group_id As String = String.Empty
  Private _deleted As Boolean = False
  Private _deleted_desc As String = String.Empty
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

#Region "Private Variables (User Group)"

  Private _user_group_name As String = String.Empty
  Private _menu_access_mode As Long = 0
  Private _form_access_mode As Long = 0
  Private _function_access_mode As Long = 0

  Private _menu_master As Boolean = False
  Private _menu_maintenance As Boolean = False
  Private _menu_tools As Boolean = False
  Private _menu_reports As Boolean = False
  Private _menu_setup As Boolean = False

  Private _form_basis As Boolean = False
  Private _form_budget As Boolean = False
  Private _form_business_partner As Boolean = False
  Private _form_contract_terms As Boolean = False
  Private _form_country As Boolean = False
  Private _form_currency As Boolean = False
  Private _form_payment_terms As Boolean = False
  Private _form_port As Boolean = False
  Private _form_product As Boolean = False
  Private _form_trade_office As Boolean = False
  Private _form_trader As Boolean = False
  Private _form_vessel As Boolean = False
  Private _form_weight_quality As Boolean = False
  Private _form_exchange_rate As Boolean = False

  Private _form_trade_report_enquiry As Boolean = False
  Private _form_trade_report As Boolean = False
  Private _form_vessel_register As Boolean = False
  Private _form_forex As Boolean = False

  Private _form_bl_updating As Boolean = False
  Private _form_declare_tcpc As Boolean = False

  Private _form_tr_report As Boolean = False
  Private _form_tcpc_report As Boolean = False
  Private _form_shipment_schedule_report As Boolean = False
  Private _form_contract_listing As Boolean = False
  Private _form_audit_report As Boolean = False
  Private _form_osforex_trade As Boolean = False
  Private _form_third_party_purchase_report As Boolean = False
  Private _form_trade_concluded_icof_sg As Boolean = False

  Private _form_default_value_setup As Boolean = False
  Private _form_user_group_access_rights As Boolean = False
  Private _form_reset_user_password As Boolean = False
  Private _form_user_setup As Boolean = False

  Private _function_create_update_tr As Boolean = False
  Private _function_confirm_tr As Boolean = False
  Private _function_copy_tr As Boolean = False
  Private _function_default_tr As Boolean = False
  Private _function_delete_tr As Boolean = False
  Private _function_split_tr As Boolean = False
  Private _function_access_tr_only As Boolean = False
  Private _function_create_update_tcpc As Boolean = False
  Private _function_copy_pc As Boolean = False
  Private _function_delete_tcpc As Boolean = False
  Private _function_default_tcpc As Boolean = False
  Private _function_split_tcpc As Boolean = False
  Private _function_link_unlink_tr_tcpc As Boolean = False
  Private _function_generate_draft_tc As Boolean = False
  Private _function_link_unlink_draft_tc As Boolean = False
  Private _function_update_golden_rules_price As Boolean = False
  Private _function_match_unmatched_qty As Boolean = False
  Private _function_tr_audit As Boolean = False

  Private _function_vr_audit As Boolean = False

  Private _function_update_tr_forex As Boolean = False
  Private _function_add_remove_tr_forex As Boolean = False
  Private _function_add_remove_tr_forex_confirmed As Boolean = False
  Private _function_unlock_tr_forex As Boolean = False
  Private _function_confirm_tr_forex As Boolean = False
  Private _function_confirm_fx As Boolean = False
  Private _function_delete_forex As Boolean = False
  Private _function_create_forex_fx As Boolean = False
  Private _function_update_fx As Boolean = False
  Private _function_delete_fx As Boolean = False

  Private _function_admin As Boolean = False
  Private _function_limited_admin As Boolean = False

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

  Public Property Department() As String
    Get
      Return _department
    End Get
    Set(ByVal rStrValue As String)
      _department = rStrValue
    End Set
  End Property

  Public Property Access_Mode() As Integer
    Get
      Return _access_mode
    End Get
    Set(ByVal rIntValue As Integer)
      _access_mode = rIntValue
    End Set
  End Property

  Public Property User_Group_ID() As String
    Get
      Return _user_group_id
    End Get
    Set(ByVal rStrValue As String)
      _user_group_id = rStrValue
    End Set
  End Property

  Public Property Deleted() As Boolean
    Get
      Return _deleted
    End Get
    Set(ByVal rBlnValue As Boolean)
      _deleted = rBlnValue
    End Set
  End Property

  Public Property Deleted_Desc() As String
    Get
      Return _deleted_desc
    End Get
    Set(ByVal rStrValue As String)
      _deleted_desc = rStrValue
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

#Region "Public Properties (Group Company)"

  Public Property User_Group_Name() As String
    Get
      Return _user_group_name
    End Get
    Set(ByVal rStrValue As String)
      _user_group_name = rStrValue
    End Set
  End Property

  Public Property Menu_Access_Mode() As Long
    Get
      Return _menu_access_mode
    End Get
    Set(ByVal rLngValue As Long)
      _menu_access_mode = rLngValue
    End Set
  End Property

  Public Property Form_Access_Mode() As Long
    Get
      Return _form_access_mode
    End Get
    Set(ByVal rLngValue As Long)
      _form_access_mode = rLngValue
    End Set
  End Property

  Public Property Function_Access_Mode() As Long
    Get
      Return _function_access_mode
    End Get
    Set(ByVal rLngValue As Long)
      _function_access_mode = rLngValue
    End Set
  End Property

  Public Property Menu_Master() As Boolean
    Get
      Return _menu_master
    End Get
    Set(ByVal rBlnValue As Boolean)
      _menu_master = rBlnValue
    End Set
  End Property

  Public Property Menu_Maintenance() As Boolean
    Get
      Return _menu_maintenance
    End Get
    Set(ByVal rBlnValue As Boolean)
      _menu_maintenance = rBlnValue
    End Set
  End Property

  Public Property Menu_Tools() As Boolean
    Get
      Return _menu_tools
    End Get
    Set(ByVal rBlnValue As Boolean)
      _menu_tools = rBlnValue
    End Set
  End Property

  Public Property Menu_Reports() As Boolean
    Get
      Return _menu_reports
    End Get
    Set(ByVal rBlnValue As Boolean)
      _menu_reports = rBlnValue
    End Set
  End Property

  Public Property Menu_Setup() As Boolean
    Get
      Return _menu_setup
    End Get
    Set(ByVal rBlnValue As Boolean)
      _menu_setup = rBlnValue
    End Set
  End Property

  Public Property Form_Basis() As Boolean
    Get
      Return _form_basis
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_basis = rBlnValue
    End Set
  End Property

  Public Property Form_Budget() As Boolean
    Get
      Return _form_budget
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_budget = rBlnValue
    End Set
  End Property

  Public Property Form_Business_Partner() As Boolean
    Get
      Return _form_business_partner
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_business_partner = rBlnValue
    End Set
  End Property

  Public Property Form_Contract_Terms() As Boolean
    Get
      Return _form_contract_terms
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_contract_terms = rBlnValue
    End Set
  End Property

  Public Property Form_Country() As Boolean
    Get
      Return _form_country
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_country = rBlnValue
    End Set
  End Property

  Public Property Form_Currency() As Boolean
    Get
      Return _form_currency
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_currency = rBlnValue
    End Set
  End Property

  Public Property Form_Payment_Terms() As Boolean
    Get
      Return _form_payment_terms
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_payment_terms = rBlnValue
    End Set
  End Property

  Public Property Form_Port() As Boolean
    Get
      Return _form_port
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_port = rBlnValue
    End Set
  End Property

  Public Property Form_Product() As Boolean
    Get
      Return _form_product
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_product = rBlnValue
    End Set
  End Property

  Public Property Form_Trade_Office() As Boolean
    Get
      Return _form_trade_office
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_trade_office = rBlnValue
    End Set
  End Property

  Public Property Form_Trader() As Boolean
    Get
      Return _form_trader
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_trader = rBlnValue
    End Set
  End Property

  Public Property Form_Vessel() As Boolean
    Get
      Return _form_vessel
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_vessel = rBlnValue
    End Set
  End Property

  Public Property Form_Weight_Quality() As Boolean
    Get
      Return _form_weight_quality
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_weight_quality = rBlnValue
    End Set
  End Property

  Public Property Form_Exchange_Rate() As Boolean
    Get
      Return _form_exchange_rate
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_exchange_rate = rBlnValue
    End Set
  End Property

  Public Property Form_Trade_Report_Enquiry() As Boolean
    Get
      Return _form_trade_report_enquiry
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_trade_report_enquiry = rBlnValue
    End Set
  End Property

  Public Property Form_Trade_Report() As Boolean
    Get
      Return _form_trade_report
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_trade_report = rBlnValue
    End Set
  End Property

  Public Property Form_Vessel_Register() As Boolean
    Get
      Return _form_vessel_register
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_vessel_register = rBlnValue
    End Set
  End Property

  Public Property Form_Forex() As Boolean
    Get
      Return _form_forex
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_forex = rBlnValue
    End Set
  End Property

  Public Property Form_BL_Updating() As Boolean
    Get
      Return _form_bl_updating
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_bl_updating = rBlnValue
    End Set
  End Property

  Public Property Form_Declare_TCPC() As Boolean
    Get
      Return _form_declare_tcpc
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_declare_tcpc = rBlnValue
    End Set
  End Property

  Public Property Form_TR_Report() As Boolean
    Get
      Return _form_tr_report
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_tr_report = rBlnValue
    End Set
  End Property

  Public Property Form_TCPC_Report() As Boolean
    Get
      Return _form_tcpc_report
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_tcpc_report = rBlnValue
    End Set
  End Property

  Public Property Form_Shipment_Schedule_Report() As Boolean
    Get
      Return _form_shipment_schedule_report
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_shipment_schedule_report = rBlnValue
    End Set
  End Property

  Public Property Form_Contract_Listing() As Boolean
    Get
      Return _form_contract_listing
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_contract_listing = rBlnValue
    End Set
  End Property

  Public Property Form_Audit_Report() As Boolean
    Get
      Return _form_audit_report
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_audit_report = rBlnValue
    End Set
  End Property

  Public Property Form_OSFOREX_Trade() As Boolean
    Get
      Return _form_osforex_trade
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_osforex_trade = rBlnValue
    End Set
  End Property

  Public Property Form_Third_Party_Purchase_Report() As Boolean
    Get
      Return _form_third_party_purchase_report
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_third_party_purchase_report = rBlnValue
    End Set
  End Property

  Public Property Form_Trade_Concluded_ICOF_SG() As Boolean
    Get
      Return _form_trade_concluded_icof_sg
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_trade_concluded_icof_sg = rBlnValue
    End Set
  End Property

  Public Property Form_Default_Value_Setup() As Boolean
    Get
      Return _form_default_value_setup
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_default_value_setup = rBlnValue
    End Set
  End Property

  Public Property Form_User_Group_Access_Rights() As Boolean
    Get
      Return _form_user_group_access_rights
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_user_group_access_rights = rBlnValue
    End Set
  End Property

  Public Property Form_Reset_User_Password() As Boolean
    Get
      Return _form_reset_user_password
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_reset_user_password = rBlnValue
    End Set
  End Property

  Public Property Form_User_Setup() As Boolean
    Get
      Return _form_user_setup
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_user_setup = rBlnValue
    End Set
  End Property

  Public Property Function_Create_Update_TR() As Boolean
    Get
      Return _function_create_update_tr
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_create_update_tr = rBlnValue
    End Set
  End Property

  Public Property Function_Confirm_TR() As Boolean
    Get
      Return _function_confirm_tr
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_confirm_tr = rBlnValue
    End Set
  End Property

  Public Property Function_Copy_TR() As Boolean
    Get
      Return _function_copy_tr
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_copy_tr = rBlnValue
    End Set
  End Property

  Public Property Function_Default_TR() As Boolean
    Get
      Return _function_default_tr
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_default_tr = rBlnValue
    End Set
  End Property

  Public Property Function_Delete_TR() As Boolean
    Get
      Return _function_delete_tr
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_delete_tr = rBlnValue
    End Set
  End Property

  Public Property Function_Split_TR() As Boolean
    Get
      Return _function_split_tr
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_split_tr = rBlnValue
    End Set
  End Property

  Public Property Function_Access_TR_Only() As Boolean
    Get
      Return _function_access_tr_only
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_access_tr_only = rBlnValue
    End Set
  End Property

  Public Property Function_Create_Update_TCPC() As Boolean
    Get
      Return _function_create_update_tcpc
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_create_update_tcpc = rBlnValue
    End Set
  End Property

  Public Property Function_Copy_PC() As Boolean
    Get
      Return _function_copy_pc
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_copy_pc = rBlnValue
    End Set
  End Property

  Public Property Function_Delete_TCPC() As Boolean
    Get
      Return _function_delete_tcpc
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_delete_tcpc = rBlnValue
    End Set
  End Property

  Public Property Function_Default_TCPC() As Boolean
    Get
      Return _function_default_tcpc
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_default_tcpc = rBlnValue
    End Set
  End Property

  Public Property Function_Split_TCPC() As Boolean
    Get
      Return _function_split_tcpc
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_split_tcpc = rBlnValue
    End Set
  End Property

  Public Property Function_Link_Unlink_TR_TCPC() As Boolean
    Get
      Return _function_link_unlink_tr_tcpc
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_link_unlink_tr_tcpc = rBlnValue
    End Set
  End Property

  Public Property Function_Generate_Draft_TC() As Boolean
    Get
      Return _function_generate_draft_tc
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_generate_draft_tc = rBlnValue
    End Set
  End Property

  Public Property Function_Link_Unlink_Draft_TC() As Boolean
    Get
      Return _function_link_unlink_draft_tc
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_link_unlink_draft_tc = rBlnValue
    End Set
  End Property

  Public Property Function_Update_Golden_Rules_Price() As Boolean
    Get
      Return _function_update_golden_rules_price
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_update_golden_rules_price = rBlnValue
    End Set
  End Property

  Public Property Function_Match_Unmatched_Qty() As Boolean
    Get
      Return _function_match_unmatched_qty
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_match_unmatched_qty = rBlnValue
    End Set
  End Property

  Public Property Function_TR_Audit() As Boolean
    Get
      Return _function_tr_audit
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_tr_audit = rBlnValue
    End Set
  End Property

  Public Property Function_VR_Audit() As Boolean
    Get
      Return _function_vr_audit
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_vr_audit = rBlnValue
    End Set
  End Property

  Public Property Function_Update_TR_Forex() As Boolean
    Get
      Return _function_update_tr_forex
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_update_tr_forex = rBlnValue
    End Set
  End Property

  Public Property Function_Add_Remove_TR_Forex() As Boolean
    Get
      Return _function_add_remove_tr_forex
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_add_remove_tr_forex = rBlnValue
    End Set
  End Property

  Public Property Function_Add_Remove_TR_Forex_Confirmed() As Boolean
    Get
      Return _function_add_remove_tr_forex_confirmed
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_add_remove_tr_forex_confirmed = rBlnValue
    End Set
  End Property

  Public Property Function_Unlock_TR_Forex() As Boolean
    Get
      Return _function_unlock_tr_forex
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_unlock_tr_forex = rBlnValue
    End Set
  End Property

  Public Property Function_Confirm_TR_Forex() As Boolean
    Get
      Return _function_confirm_tr_forex
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_confirm_tr_forex = rBlnValue
    End Set
  End Property

  Public Property Function_Confirm_FX() As Boolean
    Get
      Return _function_confirm_fx
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_confirm_fx = rBlnValue
    End Set
  End Property

  Public Property Function_Delete_Forex() As Boolean
    Get
      Return _function_delete_forex
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_delete_forex = rBlnValue
    End Set
  End Property

  Public Property Function_Create_Forex_FX() As Boolean
    Get
      Return _function_create_forex_fx
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_create_forex_fx = rBlnValue
    End Set
  End Property

  Public Property Function_Update_FX() As Boolean
    Get
      Return _function_update_fx
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_update_fx = rBlnValue
    End Set
  End Property

  Public Property Function_Delete_FX() As Boolean
    Get
      Return _function_delete_fx
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_delete_fx = rBlnValue
    End Set
  End Property

  Public Property Function_Admin() As Boolean
    Get
      Return _function_admin
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_admin = rBlnValue
    End Set
  End Property

  Public Property Function_Limited_Admin() As Boolean
    Get
      Return _function_limited_admin
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_limited_admin = rBlnValue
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
