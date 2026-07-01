Imports Microsoft.VisualBasic

<Serializable()> Public Class RequestItem

#Region "Constructors"

    Public Sub New()

    End Sub


    Public Sub New(ByVal obj As ItemBankTokenDetail)
        Me.Company_Code = GeneralManager.GetCurrentCompanyCode
        Me.BankToken_GroupDetail_SysNo = obj.GroupDetail_SysNo
        Me.BankToken_AccessRight_Code = obj.AccessRight_Code
        Me.BankToken_Sequence = "999"
        Me.BankToken_Status_Code = GeneralManager.GetRequestItemBankTokenStatusAdd
        Me.BankToken_SysNo = obj.BankToken_SysNo
        Me.Item_Code = GeneralManager.GetItemBankTokenPhysical
    End Sub


#End Region

#Region "Private Variables (Request Item Head)"

    Private _company_code As String = String.Empty

    Private _request_sysno As String = String.Empty
    Private _request_refno As String = String.Empty
    Private _employee_id As String = String.Empty
    Private _employee_name As String = String.Empty
    Private _request_by As String = String.Empty
    Private _request_byname As String = String.Empty
    Private _reportingto_id As String = String.Empty
    Private _reportingto_name As String = String.Empty
    Private _hod_id As String = String.Empty
    Private _hod_name As String = String.Empty
    Private _effective_date As String = String.Empty
    Private _status As String = String.Empty
    Private _status_desc As String = String.Empty
    Private _request_status As String = String.Empty
    Private _request_status_desc As String = String.Empty
    Private _request_type As String = String.Empty
    Private _request_type_desc As String = String.Empty
    Private _request_category As String = String.Empty
    Private _request_category_desc As String = String.Empty

    Private _onbehalf_by As String = String.Empty
    Private _onbehalf_byname As String = String.Empty
    Private _email_key As String = String.Empty

    Private _it_status_code As String = String.Empty
    Private _it_status_desc As String = String.Empty
    Private _admin_status_code As String = String.Empty
    Private _admin_status_desc As String = String.Empty
    Private _corpsec_status_code As String = String.Empty
    Private _corpsec_status_desc As String = String.Empty

    Private _lastupdated_by As String = String.Empty
    Private _lastupdated_by_name As String = String.Empty
    Private _lastupdated_date As String = String.Empty

    Private _created_by As String = String.Empty
    Private _created_byname As String = String.Empty
    Private _creation_date As String = String.Empty
    Private _Remark_External As String = String.Empty

#End Region

#Region "Private Variables (Request Item Detail) "
    Private _item_code As String = String.Empty
    Private _item_desc As String = String.Empty
    Private _has_item_attachment As Boolean = False
    Private _itemcategory_code As String = String.Empty
    Private _itemcategory_desc As String = String.Empty
    Private _quantity As Integer = 0
    Private _requestitemaction_code As String = String.Empty
    Private _requestitemaction_desc As String = String.Empty
    Private _requestitemdetail_status As String = String.Empty
    Private _requestitemdetail_status_desc As String = String.Empty
    Private _remark As String = String.Empty
    Private _selected As Boolean = False

    Private _itemprovider_code As String = String.Empty
    Private _itemprovider_desc As String = String.Empty
    Private _itemform_code As String = String.Empty
    Private _itemcolumn_code As String = String.Empty
    Private _controltype_code As String = String.Empty

    Private _fulfillment_remark As String = String.Empty

#End Region

#Region "Private Variables (Request Item Remark)"

    Private _provider_code As String = String.Empty
    Private _provider_remark As String = String.Empty
    Private _provider_comment As String = String.Empty
    Private _provider_review_status As String = String.Empty
    Private _provider_review_status_desc As String = String.Empty
    Private _provider_review_by As String = String.Empty
    Private _provider_review_by_name As String = String.Empty
    Private _provider_review_date As String = String.Empty

#End Region

#Region "Private Variables (Approval)"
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

    Private _approval_status As String = String.Empty
    Private _approval_status_desc As String = String.Empty
    Private _requester_by As String = String.Empty
    Private _requester_byname As String = String.Empty

    Private _previous_status As String = String.Empty

#End Region

#Region "Private Variables (Request Item Bank Token)"

    Private _banktoken_companygroup_code As String = String.Empty
    Private _banktoken_companygroup_desc As String = String.Empty
    Private _banktoken_company_code As String = String.Empty
    Private _banktoken_company_desc As String = String.Empty
    Private _banktoken_bank_code As String = String.Empty
    Private _banktoken_bank_desc As String = String.Empty
    Private _banktoken_groupdetail_sysno As String = String.Empty
    Private _banktoken_banklocation_code As String = String.Empty
    Private _banktoken_banklocation_desc As String = String.Empty
    Private _banktoken_accessright_code As String = String.Empty
    Private _banktoken_accessright_desc As String = String.Empty
    Private _banktoken_status_code As String = String.Empty
    Private _banktoken_status_desc As String = String.Empty
    Private _banktoken_sequence As Integer = 0
    Private _banktoken_remark As String = String.Empty
    Private _banktoken_newtoken As String = String.Empty
    Private _banktoken_sysno As String = String.Empty
    Private _banktoken_action_code As String = String.Empty
    Private _banktoken_action_desc As String = String.Empty
    Private _banktoken_refno As String = String.Empty

    Private _banktoken_accessright_code_original As String = String.Empty
    Private _banktoken_accessright_desc_original As String = String.Empty
    Private _banktoken_remark_original As String = String.Empty
    Private _banktoken_request_type As String = String.Empty
#End Region

#Region "Private Variables (Supporting)"

    Private _section_id As String = String.Empty
    Private _action As String = String.Empty
    Private _item_info As String = String.Empty
    Private _issued_date As String = String.Empty
    Private _return_date As String = String.Empty

#End Region

#Region "Public Properties (Request Item Head)"

    Public Property Company_Code() As String
        Get
            Return _company_code
        End Get
        Set(ByVal rStrValue As String)
            _company_code = rStrValue
        End Set
    End Property

    Public Property Request_SysNo() As String
        Get
            Return _request_sysno
        End Get
        Set(ByVal rStrValue As String)
            _request_sysno = rStrValue
        End Set
    End Property

    Public Property Request_RefNo() As String
        Get
            Return _request_refno
        End Get
        Set(ByVal rStrValue As String)
            _request_refno = rStrValue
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

    Public Property ReportingTo_ID() As String
        Get
            Return _reportingto_id
        End Get
        Set(ByVal rStrValue As String)
            _reportingto_id = rStrValue
        End Set
    End Property

    Public Property ReportingTo_Name() As String
        Get
            Return _reportingto_name
        End Get
        Set(ByVal rStrValue As String)
            _reportingto_name = rStrValue
        End Set
    End Property

    Public Property HOD_ID() As String
        Get
            Return _hod_id
        End Get
        Set(ByVal rStrValue As String)
            _hod_id = rStrValue
        End Set
    End Property

    Public Property HOD_Name() As String
        Get
            Return _hod_name
        End Get
        Set(ByVal rStrValue As String)
            _hod_name = rStrValue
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

    Public Property Request_Category() As String
        Get
            Return _request_category
        End Get
        Set(ByVal rStrValue As String)
            _request_category = rStrValue
        End Set
    End Property

    Public Property Request_Category_Desc() As String
        Get
            Return _request_category_desc
        End Get
        Set(ByVal rStrValue As String)
            _request_category_desc = rStrValue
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

    Public Property IT_Status_Code() As String
        Get
            Return _it_status_code
        End Get
        Set(ByVal rStrValue As String)
            _it_status_code = rStrValue
        End Set
    End Property

    Public Property IT_Status_Desc() As String
        Get
            Return _it_status_desc
        End Get
        Set(ByVal rStrValue As String)
            _it_status_desc = rStrValue
        End Set
    End Property

    Public Property Admin_Status_Code() As String
        Get
            Return _admin_status_code
        End Get
        Set(ByVal rStrValue As String)
            _admin_status_code = rStrValue
        End Set
    End Property

    Public Property Admin_Status_Desc() As String
        Get
            Return _admin_status_desc
        End Get
        Set(ByVal rStrValue As String)
            _admin_status_desc = rStrValue
        End Set
    End Property

    Public Property CorpSec_Status_Code() As String
        Get
            Return _corpsec_status_code
        End Get
        Set(ByVal rStrValue As String)
            _corpsec_status_code = rStrValue
        End Set
    End Property

    Public Property CorpSec_Status_Desc() As String
        Get
            Return _corpsec_status_desc
        End Get
        Set(ByVal rStrValue As String)
            _corpsec_status_desc = rStrValue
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

    Public Property Remark_External() As String
        Get
            Return _Remark_External
        End Get
        Set(ByVal rStrValue As String)
            _Remark_External = rStrValue
        End Set
    End Property

#End Region

#Region "Public Properties (Request Item Detail)"
    Public Property Item_Code() As String
        Get
            Return _item_code
        End Get
        Set(ByVal rStrValue As String)
            _item_code = rStrValue
        End Set
    End Property

    Public Property Item_Desc() As String
        Get
            Return _item_desc
        End Get
        Set(ByVal rStrValue As String)
            _item_desc = rStrValue
        End Set
    End Property

    Public Property ItemCategory_Code() As String
        Get
            Return _itemcategory_code
        End Get
        Set(ByVal rStrValue As String)
            _itemcategory_code = rStrValue
        End Set
    End Property

    Public Property HasItemAttachment() As Boolean
        Get
            Return _has_item_attachment
        End Get
        Set(ByVal rStrValue As Boolean)
            _has_item_attachment = rStrValue
        End Set
    End Property


    Public Property ItemCategory_Desc() As String
        Get
            Return _itemcategory_desc
        End Get
        Set(ByVal rStrValue As String)
            _itemcategory_desc = rStrValue
        End Set
    End Property

    Public Property Quantity() As Integer
        Get
            Return _quantity
        End Get
        Set(ByVal rIntValue As Integer)
            _quantity = rIntValue
        End Set
    End Property

    Public Property RequestItemAction_Code() As String
        Get
            Return _requestitemaction_code
        End Get
        Set(ByVal rStrValue As String)
            _requestitemaction_code = rStrValue
        End Set
    End Property

    Public Property RequestItemAction_Desc() As String
        Get
            Return _requestitemaction_desc
        End Get
        Set(ByVal rStrValue As String)
            _requestitemaction_desc = rStrValue
        End Set
    End Property

    Public Property RequestItemDetail_Status() As String
        Get
            Return _requestitemdetail_status
        End Get
        Set(ByVal rStrValue As String)
            _requestitemdetail_status = rStrValue
        End Set
    End Property

    Public Property RequestItemDetail_Status_Desc() As String
        Get
            Return _requestitemdetail_status_desc
        End Get
        Set(ByVal rStrValue As String)
            _requestitemdetail_status_desc = rStrValue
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

    Public Property Selected() As String
        Get
            Return _selected
        End Get
        Set(ByVal rStrValue As String)
            _selected = rStrValue
        End Set
    End Property

    Public Property ItemProvider_Code() As String
        Get
            Return _itemprovider_code
        End Get
        Set(ByVal rStrValue As String)
            _itemprovider_code = rStrValue
        End Set
    End Property

    Public Property ItemProvider_Desc() As String
        Get
            Return _itemprovider_desc
        End Get
        Set(ByVal rStrValue As String)
            _itemprovider_desc = rStrValue
        End Set
    End Property

    Public Property ItemForm_Code() As String
        Get
            Return _itemform_code
        End Get
        Set(ByVal rStrValue As String)
            _itemform_code = rStrValue
        End Set
    End Property

    Public Property ItemColumn_Code() As String
        Get
            Return _itemcolumn_code
        End Get
        Set(ByVal rStrValue As String)
            _itemcolumn_code = rStrValue
        End Set
    End Property

    Public Property ControlType_Code() As String
        Get
            Return _controltype_code
        End Get
        Set(ByVal rStrValue As String)
            _controltype_code = rStrValue
        End Set
    End Property


    Public Property Fulfillment_Remark() As String
        Get
            Return _fulfillment_remark
        End Get
        Set(ByVal rStrValue As String)
            _fulfillment_remark = rStrValue
        End Set
    End Property

#End Region

#Region "Public Properties (Request Item Remark)"

    Public Property Provider_Code() As String
        Get
            Return _provider_code
        End Get
        Set(ByVal rStrValue As String)
            _provider_code = rStrValue
        End Set
    End Property

    Public Property Provider_Remark() As String
        Get
            Return _provider_remark
        End Get
        Set(ByVal rStrValue As String)
            _provider_remark = rStrValue
        End Set
    End Property

    Public Property Provider_Comment() As String
        Get
            Return _provider_comment
        End Get
        Set(ByVal rStrValue As String)
            _provider_comment = rStrValue
        End Set
    End Property

    Public Property Provider_Review_Status() As String
        Get
            Return _provider_review_status
        End Get
        Set(ByVal rStrValue As String)
            _provider_review_status = rStrValue
        End Set
    End Property


    Public Property Provider_Review_Status_Desc() As String
        Get
            Return _provider_review_status_desc
        End Get
        Set(ByVal rStrValue As String)
            _provider_review_status_desc = rStrValue
        End Set
    End Property

    Public Property Provider_Review_By() As String
        Get
            Return _provider_review_by
        End Get
        Set(ByVal rStrValue As String)
            _provider_review_by = rStrValue
        End Set
    End Property
    Public Property Provider_Review_By_Name() As String
        Get
            Return _provider_review_by_name
        End Get
        Set(ByVal rStrValue As String)
            _provider_review_by_name = rStrValue
        End Set
    End Property

    Public Property Provider_Review_Date() As String
        Get
            Return _provider_review_date
        End Get
        Set(ByVal rStrValue As String)
            _provider_review_date = rStrValue
        End Set
    End Property
#End Region

#Region "Public Properties (Request Item Bank Token)"

    Public Property BankToken_CompanyGroup_Code() As String
        Get
            Return _banktoken_companygroup_code
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_companygroup_code = rStrValue
        End Set
    End Property

    Public Property BankToken_CompanyGroup_Desc() As String
        Get
            Return _banktoken_companygroup_desc
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_companygroup_desc = rStrValue
        End Set
    End Property

    Public Property BankToken_Company_Code() As String
        Get
            Return _banktoken_company_code
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_company_code = rStrValue
        End Set
    End Property

    Public Property BankToken_Company_Desc() As String
        Get
            Return _banktoken_company_desc
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_company_desc = rStrValue
        End Set
    End Property

    Public Property BankToken_Bank_Code() As String
        Get
            Return _banktoken_bank_code
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_bank_code = rStrValue
        End Set
    End Property

    Public Property BankToken_Bank_Desc() As String
        Get
            Return _banktoken_bank_desc
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_bank_desc = rStrValue
        End Set
    End Property

    Public Property BankToken_GroupDetail_SysNo() As String
        Get
            Return _banktoken_groupdetail_sysno
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_groupdetail_sysno = rStrValue
        End Set
    End Property

    Public Property BankToken_BankLocation_Code() As String
        Get
            Return _banktoken_banklocation_code
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_banklocation_code = rStrValue
        End Set
    End Property

    Public Property BankToken_BankLocation_Desc() As String
        Get
            Return _banktoken_banklocation_desc
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_banklocation_desc = rStrValue
        End Set
    End Property

    Public Property BankToken_AccessRight_Code() As String
        Get
            Return _banktoken_accessright_code
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_accessright_code = rStrValue
        End Set
    End Property

    Public Property BankToken_AccessRight_Desc() As String
        Get
            Return _banktoken_accessright_desc
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_accessright_desc = rStrValue
        End Set
    End Property

    Public Property BankToken_Status_Code() As String
        Get
            Return _banktoken_status_code
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_status_code = rStrValue
        End Set
    End Property


    Public Property BankToken_Status_Desc() As String
        Get
            Return _banktoken_status_desc
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_status_desc = rStrValue
        End Set
    End Property

    Public Property BankToken_Action_Code() As String
        Get
            Return _banktoken_action_code
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_action_code = rStrValue
        End Set
    End Property


    Public Property BankToken_Action_Desc() As String
        Get
            Return _banktoken_action_desc
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_action_desc = rStrValue
        End Set
    End Property

    Public Property BankToken_Sequence() As Integer
        Get
            Return _banktoken_sequence
        End Get
        Set(ByVal rIntValue As Integer)
            _banktoken_sequence = rIntValue
        End Set
    End Property
    Public Property BankToken_Remark() As String
        Get
            Return _banktoken_remark
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_remark = rStrValue
        End Set
    End Property

    Public Property BankToken_NewToken() As String
        Get
            Return _banktoken_newtoken
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_newtoken = rStrValue
        End Set
    End Property

    Public Property BankToken_SysNo() As String
        Get
            Return _banktoken_sysno
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_sysno = rStrValue
        End Set
    End Property

    Public Property BankToken_RefNo() As String
        Get
            Return _banktoken_refno
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_refno = rStrValue
        End Set
    End Property

    Public Property BankToken_AccessRight_Code_Original() As String
        Get
            Return _banktoken_accessright_code_original
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_accessright_code_original = rStrValue
        End Set
    End Property

    Public Property BankToken_AccessRight_Desc_Original() As String
        Get
            Return _banktoken_accessright_desc_original
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_accessright_desc_original = rStrValue
        End Set
    End Property

    Public Property BankToken_Remark_Original() As String
        Get
            Return _banktoken_remark_original
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_remark_original = rStrValue
        End Set

    End Property

    Public Property BankToken_Request_Type() As String
        Get
            Return _banktoken_request_type
        End Get
        Set(ByVal rStrValue As String)
            _banktoken_request_type = rStrValue
        End Set
    End Property
#End Region

#Region "Public Properties (Approval)"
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

    Public Property Previous_Status() As String
        Get
            Return _previous_status
        End Get
        Set(ByVal rStrValue As String)
            _previous_status = rStrValue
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

    Public Property Item_Info() As String
        Get
            Return _item_info
        End Get

        Set(ByVal rStrValue As String)
            _item_info = rStrValue
        End Set
    End Property

    Public Property Issued_Date() As String
        Get
            Return _issued_date
        End Get

        Set(ByVal rStrValue As String)
            _issued_date = rStrValue
        End Set
    End Property



    Public Property Return_Date() As String
        Get
            Return _return_date
        End Get

        Set(ByVal rStrValue As String)
            _return_date = rStrValue
        End Set
    End Property
#End Region

End Class

<Serializable()> Public Class SubscriptionMaster

    Public Property Subscription_Category As List(Of SubscriptionItem)
    Public Property Subscription_Subcategory As List(Of SubscriptionItem)
    Public Property Subscription As List(Of SubscriptionItem)

End Class

<Serializable()> Public Class SubscriptionItem

    Public Property Company_Code As String
    Public Property Request_SysNo As String
    Public Property Employee_ID As String
    Public Property Employee_Name As String
    Public Property Email As String
    Public Property Is_Active As Object
    Public Property Subscription_Category_ID As String
    Public Property Subscription_Category_Description As String
    Public Property Subscription_Subcategory_ID As String
    Public Property Subscription_Subcategory_Description As String
    Public Property Subscription_ID As String
    Public Property Subscription_Description As String
    Public Property Action As String

    Public Property ItemCode As String
    Public Property ResponseStatus As String
    Public Property Remark As String
    Public Property ResponseMsg As String
End Class

<Serializable()> Public Class SubscriptionResponse

    Public Property AppKey As String
    Public Property MsgCode As String
    Public Property MsgBody As String
    Public Property Exception As Object
    Public Property RecordsCount As Integer
    Public Property ErrorMessage As String

End Class
