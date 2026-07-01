Imports Microsoft.VisualBasic

<Serializable> Public Class ACMS
  Inherits BaseUser


#Region "Constructors"

  Public Sub New()
    System_ID = "ACMS"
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
  Private _menu_access_mode As Integer = 0
  Private _form_access_mode As Integer = 0
  Private _function_access_mode As Integer = 0

  Private _menu_master As Boolean = False
  Private _menu_maintenance As Boolean = False
  Private _menu_tools As Boolean = False
  Private _menu_reports As Boolean = False
  Private _menu_setup As Boolean = False

  Private _form_basis As Boolean = False
  Private _form_business_partner As Boolean = False
  Private _form_contract_terms As Boolean = False
  Private _form_country As Boolean = False
  Private _form_currency As Boolean = False
  Private _form_payment_terms As Boolean = False
  Private _form_port As Boolean = False
  Private _form_product As Boolean = False
  Private _form_trade_office As Boolean = False
  Private _form_vessel As Boolean = False
  Private _form_weight_quality As Boolean = False
  Private _form_packing As Boolean = False
  Private _form_product_group As Boolean = False
  Private _form_product_group_packing As Boolean = False
  Private _form_container_size As Boolean = False
  Private _form_unit_of_measurement As Boolean = False
  Private _form_product_group_uom As Boolean = False

  Private _form_contract_enquiry As Boolean = False
  Private _form_contract As Boolean = False

  Private _form_bl_updating As Boolean = False
  Private _form_confirm_scpc As Boolean = False
  Private _form_export_fps As Boolean = False

  Private _form_contract_report As Boolean = False
  Private _form_contract_listing As Boolean = False

  Private _form_default_value_setup As Boolean = False
  Private _form_reset_user_password As Boolean = False
  Private _form_user_group_access_rights As Boolean = False
  Private _form_user_setup As Boolean = False

  Private _function_create_update_contract As Boolean = False
  Private _function_copy_contract As Boolean = False
  Private _function_default_contract As Boolean = False
  Private _function_delete_contract As Boolean = False
  Private _function_split_contract As Boolean = False
  Private _function_link_unlink_contract As Boolean = False
  Private _function_generate_draft_contract As Boolean = False
  Private _function_update_golden_rules_price As Boolean = False
  Private _function_match_unmatched_qty As Boolean = False
  Private _function_contract_audit As Boolean = False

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

  Public Property Menu_Access_Mode() As Integer
    Get
      Return _menu_access_mode
    End Get
    Set(ByVal rIntValue As Integer)
      _menu_access_mode = rIntValue
    End Set
  End Property

  Public Property Form_Access_Mode() As Integer
    Get
      Return _form_access_mode
    End Get
    Set(ByVal rIntValue As Integer)
      _form_access_mode = rIntValue
    End Set
  End Property

  Public Property Function_Access_Mode() As Integer
    Get
      Return _function_access_mode
    End Get
    Set(ByVal rIntValue As Integer)
      _function_access_mode = rIntValue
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

  Public Property Form_Packing() As Boolean
    Get
      Return _form_packing
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_packing = rBlnValue
    End Set
  End Property

  Public Property Form_Product_Group() As Boolean
    Get
      Return _form_product_group
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_product_group = rBlnValue
    End Set
  End Property

  Public Property Form_Product_Group_Packing() As Boolean
    Get
      Return _form_product_group_packing
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_product_group_packing = rBlnValue
    End Set
  End Property

  Public Property Form_Container_Size() As Boolean
    Get
      Return _form_container_size
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_container_size = rBlnValue
    End Set
  End Property

  Public Property Form_Unit_of_Measurement() As Boolean
    Get
      Return _form_unit_of_measurement
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_unit_of_measurement = rBlnValue
    End Set
  End Property

  Public Property Form_Product_Group_UOM() As Boolean
    Get
      Return _form_product_group_uom
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_product_group_uom = rBlnValue
    End Set
  End Property

  Public Property Form_Contract_Enquiry() As Boolean
    Get
      Return _form_contract_enquiry
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_contract_enquiry = rBlnValue
    End Set
  End Property

  Public Property Form_Contract() As Boolean
    Get
      Return _form_contract
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_contract = rBlnValue
    End Set
  End Property

  Public Property Form_Bl_Updating() As Boolean
    Get
      Return _form_bl_updating
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_bl_updating = rBlnValue
    End Set
  End Property

  Public Property Form_Confirm_SCPC() As Boolean
    Get
      Return _form_confirm_scpc
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_confirm_scpc = rBlnValue
    End Set
  End Property

  Public Property Form_Export_FPS() As Boolean
    Get
      Return _form_export_fps
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_export_fps = rBlnValue
    End Set
  End Property

  Public Property Form_Contract_Report() As Boolean
    Get
      Return _form_contract_report
    End Get
    Set(ByVal rBlnValue As Boolean)
      _form_contract_report = rBlnValue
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

  Public Property Function_Create_Update_Contract() As Boolean
    Get
      Return _function_create_update_contract
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_create_update_contract = rBlnValue
    End Set
  End Property

  Public Property Function_Copy_Contract() As Boolean
    Get
      Return _function_copy_contract
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_copy_contract = rBlnValue
    End Set
  End Property

  Public Property Function_Default_Contract() As Boolean
    Get
      Return _function_default_contract
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_default_contract = rBlnValue
    End Set
  End Property

  Public Property Function_Delete_Contract() As Boolean
    Get
      Return _function_delete_contract
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_delete_contract = rBlnValue
    End Set
  End Property

  Public Property Function_Split_Contract() As Boolean
    Get
      Return _function_split_contract
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_split_contract = rBlnValue
    End Set
  End Property

  Public Property Function_Link_Unlink_Contract() As Boolean
    Get
      Return _function_link_unlink_contract
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_link_unlink_contract = rBlnValue
    End Set
  End Property

  Public Property Function_Generate_Draft_Contract() As Boolean
    Get
      Return _function_generate_draft_contract
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_generate_draft_contract = rBlnValue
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

  Public Property Function_Contract_Audit() As Boolean
    Get
      Return _function_contract_audit
    End Get
    Set(ByVal rBlnValue As Boolean)
      _function_contract_audit = rBlnValue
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
