Imports Microsoft.VisualBasic

Public Class FPS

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

  Private _vessel As Integer = 1
  Private _shipment_supplier As Integer = 1
  Private _shipment_import_export As Integer = 1
  Private _provosional_invoice As Integer = 1
  Private _final_invoice As Integer = 1
  Private _tr_details As Integer = 1
  Private _tr_redemption As Integer = 1
  Private _export_settlement As Integer = 1
  Private _broker_settlement As Integer = 1
  Private _reverse_tr As Integer = 1
  Private _bank_master As Integer = 1
  Private _gold_hill As Integer = 1
  Private _user_account As Integer = 1
  Private _shipment_schedule As Integer = 1
  Private _shipment_schedule_3_columns As Integer = 1
  Private _outstanding_receivable_report As Integer = 1
  Private _outstanding_payable_report As Integer = 1
  Private _icof_position_report As Integer = 1
  Private _loan_position_report As Integer = 1
  Private _monthly_shipment_pl As Integer = 1
  Private _daily_transaction_report As Integer = 1
  Private _purchases_report As Integer = 1
  Private _monthly_export_report As Integer = 1
  Private _lc_nego_bank_report As Integer = 1
  Private _external As Integer = 1
  Private _claim_bill_edit As Integer = 1
  Private _claim_bill_verify As Integer = 1
  Private _budgeted_freight_report As Integer = 1
  Private _insurance_report As Integer = 1
  Private _short_weight_claim_report As Integer = 1
  Private _import_supplier As Integer = 1
  Private _sikof_receipt As Integer = 1
  Private _master_data As Integer = 1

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

  Public Property Vessel() As Integer
    Get
      Return _vessel
    End Get
    Set(ByVal rIntValue As Integer)
      _vessel = rIntValue
    End Set
  End Property
  Public Property Shipment_Supplier() As Integer
    Get
      Return _shipment_supplier
    End Get
    Set(ByVal rIntValue As Integer)
      _shipment_supplier = rIntValue
    End Set
  End Property
  Public Property Shipment_Import_Export() As Integer
    Get
      Return _shipment_import_export
    End Get
    Set(ByVal rIntValue As Integer)
      _shipment_import_export = rIntValue
    End Set
  End Property
  Public Property Provisional_Invoice() As Integer
    Get
      Return _provosional_invoice
    End Get
    Set(ByVal rIntValue As Integer)
      _provosional_invoice = rIntValue
    End Set
  End Property
  Public Property Final_Invoice() As Integer
    Get
      Return _final_invoice
    End Get
    Set(ByVal rIntValue As Integer)
      _final_invoice = rIntValue
    End Set
  End Property
  Public Property TR_Details() As Integer
    Get
      Return _tr_details
    End Get
    Set(ByVal rIntValue As Integer)
      _tr_details = rIntValue
    End Set
  End Property
  Public Property TR_Redemption() As Integer
    Get
      Return _tr_redemption
    End Get
    Set(ByVal rIntValue As Integer)
      _tr_redemption = rIntValue
    End Set
  End Property
  Public Property Export_Settlement() As Integer
    Get
      Return _export_settlement
    End Get
    Set(ByVal rIntValue As Integer)
      _export_settlement = rIntValue
    End Set
  End Property
  Public Property Broker_Settlement() As Integer
    Get
      Return _broker_settlement
    End Get
    Set(ByVal rIntValue As Integer)
      _broker_settlement = rIntValue
    End Set
  End Property
  Public Property Reverse_TR() As Integer
    Get
      Return _reverse_tr
    End Get
    Set(ByVal rIntValue As Integer)
      _reverse_tr = rIntValue
    End Set
  End Property
  Public Property Bank_Master() As Integer
    Get
      Return _bank_master
    End Get
    Set(ByVal rIntValue As Integer)
      _bank_master = rIntValue
    End Set
  End Property
  Public Property Gold_Hill() As Integer
    Get
      Return _gold_hill
    End Get
    Set(ByVal rIntValue As Integer)
      _gold_hill = rIntValue
    End Set
  End Property
  Public Property User_Account() As Integer
    Get
      Return _user_account
    End Get
    Set(ByVal rIntValue As Integer)
      _user_account = rIntValue
    End Set
  End Property
  Public Property Shipment_Schedule() As Integer
    Get
      Return _shipment_schedule
    End Get
    Set(ByVal rIntValue As Integer)
      _shipment_schedule = rIntValue
    End Set
  End Property
  Public Property Shipment_Schedule_3_Columns() As Integer
    Get
      Return _shipment_schedule_3_columns
    End Get
    Set(ByVal rIntValue As Integer)
      _shipment_schedule_3_columns = rIntValue
    End Set
  End Property
  Public Property Outstanding_Receivable_Report() As Integer
    Get
      Return _outstanding_receivable_report
    End Get
    Set(ByVal rIntValue As Integer)
      _outstanding_receivable_report = rIntValue
    End Set
  End Property
  Public Property Outstanding_Payable_Report() As Integer
    Get
      Return _outstanding_payable_report
    End Get
    Set(ByVal rIntValue As Integer)
      _outstanding_payable_report = rIntValue
    End Set
  End Property
  Public Property ICOF_Position_Report() As Integer
    Get
      Return _icof_position_report
    End Get
    Set(ByVal rIntValue As Integer)
      _icof_position_report = rIntValue
    End Set
  End Property
  Public Property Loan_Position_Report() As Integer
    Get
      Return _loan_position_report
    End Get
    Set(ByVal rIntValue As Integer)
      _loan_position_report = rIntValue
    End Set
  End Property
  Public Property Monthly_Shipment_PL() As Integer
    Get
      Return _monthly_shipment_pl
    End Get
    Set(ByVal rIntValue As Integer)
      _monthly_shipment_pl = rIntValue
    End Set
  End Property
  Public Property Daily_Transaction_Report() As Integer
    Get
      Return _daily_transaction_report
    End Get
    Set(ByVal rIntValue As Integer)
      _daily_transaction_report = rIntValue
    End Set
  End Property
  Public Property Purchases_Report() As Integer
    Get
      Return _purchases_report
    End Get
    Set(ByVal rIntValue As Integer)
      _purchases_report = rIntValue
    End Set
  End Property
  Public Property Monthly_Export_Report() As Integer
    Get
      Return _monthly_export_report
    End Get
    Set(ByVal rIntValue As Integer)
      _monthly_export_report = rIntValue
    End Set
  End Property
  Public Property LC_Nego_Bank_Report() As Integer
    Get
      Return _lc_nego_bank_report
    End Get
    Set(ByVal rIntValue As Integer)
      _lc_nego_bank_report = rIntValue
    End Set
  End Property
  Public Property External() As Integer
    Get
      Return _external
    End Get
    Set(ByVal rIntValue As Integer)
      _external = rIntValue
    End Set
  End Property
  Public Property Claim_Bill_Edit() As Integer
    Get
      Return _claim_bill_edit
    End Get
    Set(ByVal rIntValue As Integer)
      _claim_bill_edit = rIntValue
    End Set
  End Property
  Public Property Claim_Bill_Verify() As Integer
    Get
      Return _claim_bill_verify
    End Get
    Set(ByVal rIntValue As Integer)
      _claim_bill_verify = rIntValue
    End Set
  End Property
  Public Property Budgeted_Freight_Report() As Integer
    Get
      Return _budgeted_freight_report
    End Get
    Set(ByVal rIntValue As Integer)
      _budgeted_freight_report = rIntValue
    End Set
  End Property
  Public Property Insurance_Report() As Integer
    Get
      Return _insurance_report
    End Get
    Set(ByVal rIntValue As Integer)
      _insurance_report = rIntValue
    End Set
  End Property
  Public Property Short_Weight_Claim_Report() As Integer
    Get
      Return _short_weight_claim_report
    End Get
    Set(ByVal rIntValue As Integer)
      _short_weight_claim_report = rIntValue
    End Set
  End Property

  Public Property Import_Supplier() As Integer
    Get
      Return _import_supplier
    End Get
    Set(ByVal rIntValue As Integer)
      _import_supplier = rIntValue
    End Set
  End Property

  Public Property SIKOF_Receipt() As Integer
    Get
      Return _sikof_receipt
    End Get
    Set(ByVal rIntValue As Integer)
      _sikof_receipt = rIntValue
    End Set
  End Property

  Public Property Master_Data() As Integer
    Get
      Return _master_data
    End Get
    Set(ByVal rIntValue As Integer)
      _master_data = rIntValue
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
