Imports Microsoft.VisualBasic

<Serializable> Public Class FPS
  Inherits BaseUser

#Region "Constructors"

  Public Sub New()
    System_ID = "FPS"
  End Sub

#End Region

#Region "Private Variables (User)"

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

  Private _accrual_brokerage_report As Integer = 1
  Private _monthly_paper_trades_pl As Integer = 1
  Private _paper_trades_report As Integer = 1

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
      Return Status
    End Get
    Set(ByVal rStrValue As String)
      Status = rStrValue
    End Set
  End Property

  Public Property Status_User_Desc() As String
    Get
      Return Status_Desc
    End Get
    Set(ByVal rStrValue As String)
      Status_Desc = rStrValue
    End Set
  End Property

  Public Property AccrualBrokerageReport() As Integer
    Get
      Return _accrual_brokerage_report
    End Get
    Set(ByVal rIntValue As Integer)
      _accrual_brokerage_report = rIntValue
    End Set
  End Property

  Public Property Monthly_PaperTrades_PL() As Integer
    Get
      Return _monthly_paper_trades_pl
    End Get
    Set(ByVal rIntValue As Integer)
      _monthly_paper_trades_pl = rIntValue
    End Set
  End Property


  Public Property PaperTrades_Report() As Integer
    Get
      Return _paper_trades_report
    End Get
    Set(ByVal rIntValue As Integer)
      _paper_trades_report = rIntValue
    End Set
  End Property

#End Region

End Class
