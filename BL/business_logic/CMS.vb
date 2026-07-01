Imports Microsoft.VisualBasic

<Serializable> Public Class CMS
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "CMS"
  End Sub

#End Region

#Region "Private Variables (User)"

  Private _department As String = String.Empty
  Private _access_mode As Integer = 0
  Private _user_group_id As String = String.Empty
  Private _deleted As Boolean = False
  Private _deleted_desc As String = String.Empty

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

#Region "Public Properties (User)"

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

  Public Overrides Property Status() As String
    Get
      If Deleted Then Return GeneralManager.GetStatusInactive
      Return GeneralManager.GetStatusActive
    End Get
    Set(value As String)
      Deleted = (value = GeneralManager.GetStatusInactive)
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

End Class
