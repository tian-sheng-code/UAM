Imports Microsoft.VisualBasic
Imports Newtonsoft.Json

<Serializable> Public Class RCS
    Inherits BaseUser

#Region "Constructors"

    Public Sub New()
        System_ID = "RCS"
        User_ID = "0"
    End Sub

#End Region

#Region "Private Variables (User)"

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
    Private _bank_account_no As String = String.Empty
    Private _bank_code As String = String.Empty
    Private _branch_code As String = String.Empty
    Private _resignation_date As String = String.Empty
    Private _department_head_id As Integer = Nothing
    Private _emp_group As String = String.Empty

    Private _status_user As Boolean = False
    Private _status_user_desc As String = String.Empty
#End Region

#Region "Private Variables (User Details)"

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

#Region "Public Properties (User)"

    Public Overrides Property User_Login_ID() As String
        Get
            If _user_login_id = "" Then Return Employee_ID
            Return _user_login_id
        End Get
        Set(ByVal rStrValue As String)
            _user_login_id = rStrValue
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


    Public Property Bank_Account_No() As String
        Get
            Return _bank_account_no
        End Get
        Set(ByVal rStrValue As String)
            _bank_account_no = rStrValue
        End Set
    End Property

    Public Property Bank_Code() As String
        Get
            Return _bank_code
        End Get
        Set(ByVal rStrValue As String)
            _bank_code = rStrValue
        End Set
    End Property

    Public Property Branch_Code() As String
        Get
            Return _branch_code
        End Get
        Set(ByVal rStrValue As String)
            _branch_code = rStrValue
        End Set
    End Property

    Public Property Employee_Group() As String
        Get
            Return _emp_group
        End Get
        Set(ByVal rStrValue As String)
            _emp_group = rStrValue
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

    Public Overrides Property Status As String
        Get
            If Status_User Then Return GeneralManager.GetStatusActive
            Return GeneralManager.GetStatusInactive
        End Get
        Set(value As String)
            Status_User = (value = GeneralManager.GetStatusActive)
        End Set
    End Property

#End Region

#Region "Public Properties (User Details)"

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

    <Serializable> Class UserGroup
        Private _code As String = String.Empty
        Private _description As String = String.Empty
        Private _remark As String = String.Empty


        Public Property Code As String
            Get
                Return _code
            End Get
            Set(value As String)
                _code = value
            End Set
        End Property

        Public Property Description As String
            Get
                Return _description
            End Get
            Set(value As String)
                _description = value
            End Set
        End Property

        Public Property Remark As String
            Get
                Return _remark
            End Get
            Set(value As String)
                _remark = value
            End Set
        End Property
    End Class


End Class

Public Class RCSUserResponse
    Public Property data As List(Of RCSUserDto)
End Class


Public Class RCSUserDto
    Public Property intUserID As Integer
    Public Property nvarcharUserID As String
    Public Property ncharName As String
    Public Property bitStatus As Boolean?
    Public Property intRoleID As Integer?
    Public Property ncharRoleName As String
    Public Property datetimeJoinedDate As DateTime?
    Public Property bitComfirm As Boolean?
    Public Property datetimeComfirmationDate As DateTime?
    Public Property ncharAccountName As String
    Public Property bitLogin As Boolean?
    Public Property intCompanyID As Integer?
    Public Property intnAttempt As Integer?
    Public Property nvarcharFullName As String
    Public Property datetimeResignationDate As DateTime?
    Public Property nvarcharBankAccountNo As String
    Public Property nvarcharEmployeeGroup As String
    Public Property ncharEmail As String
    Public Property ncharEmployeeID As String
    Public Property intDepartmentID As Integer?
    Public Property ncharDepartmentName As String
    Public Property intDepartmentHeadID As Integer?
    Public Property ncharMobileNo As String
    Public Property ncharPhoneNo As String
    Public Property ncharJobTitle As String
    Public Property nvarcharDescription As String
    Public Property Effective_Date As DateTime?
End Class

Public Class UserOrdinals
    Public UserID As Integer
    Public UserLogin As Integer
    Public UserName As Integer
    Public Status As Integer
    Public RoleID As Integer
    Public RoleName As Integer
    Public JoinedDate As Integer
    Public Confirm As Integer
    Public ConfirmDate As Integer
    Public AccountName As Integer
    Public Login As Integer
    Public CompanyID As Integer
    Public Attempt As Integer
    Public FullName As Integer
    Public BankAcc As Integer
    Public ResignDate As Integer
    Public DeptID As Integer
    Public DeptName As Integer
    Public Email As Integer
    Public EmpID As Integer
    Public EmpGroup As Integer

    ' extended fields (GetUser only)
    Public DeptHeadID As Integer = -1
    Public MobileNo As Integer = -1
    Public PhoneNo As Integer = -1
    Public JobTitle As Integer = -1
    Public Description As Integer = -1
    Public EffectiveDate As Integer = -1
End Class


Public Class ApiResponse(Of T)

  <JsonProperty("Mode", NullValueHandling:=NullValueHandling.Ignore)>
  Public Property Mode As String
  <JsonProperty("Data", NullValueHandling:=NullValueHandling.Ignore)>
  Public Property Data As T
  <JsonProperty("status")>
  Public Property Status As String
  <JsonProperty("message")>
  Public Property Message As String
  <JsonProperty("tblUserM", NullValueHandling:=NullValueHandling.Ignore)>
  Public Property TblUserM As TblUserM
  <JsonProperty("tblUserD", NullValueHandling:=NullValueHandling.Ignore)>
  Public Property TblUserD As TblUserD

End Class

Public Class TblUserM
    Public Property intUserID As Integer?
    Public Property ncharName As String
    Public Property bitStatus As Boolean?
    Public Property intRoleID As Integer?
    Public Property datetimeJoinedDate As DateTime?
    Public Property bitComfirm As Boolean?
    Public Property datetimeComfirmationDate As DateTime?
    Public Property ncharAccountName As String
    Public Property bitLogin As Boolean?
    Public Property intCompanyID As Integer?
    Public Property intnAttempt As Integer?
    Public Property nvarcharFullName As String
    Public Property datetimeResignationDate As DateTime?
    Public Property nvarcharLastUserName As String
    Public Property intLastUserID As Integer?
    Public Property smalldatetimeTimeStamp As DateTime?
    Public Property nvarcharUserID As String
    Public Property nvarcharBankAccountNo As String
    Public Property nvarcharEmployeeGroup As String
    Public Property Effective_Date As DateTime?
    Public Property RowVersion As Byte()
End Class

Public Class TblUserD
    Public Property intUserID As Integer?
    Public Property ncharEmployeeID As String
    Public Property ncharEmail As String
    Public Property ncharMobileNo As String
    Public Property ncharPhoneNo As String
    Public Property ncharJobTitle As String
    Public Property nvarcharDescription As String
    Public Property intDepartmentID As Integer?
    Public Property intDepartmentHeadID As Integer?
    Public Property nvarcharLastUserName As String
    Public Property intLastUserID As Integer?
    Public Property smalldatetimeTimeStamp As DateTime?
End Class

Public Class CompanyApiWrapper
    Public Property data As List(Of CompanyApiResponse)
End Class

Public Class CompanyApiResponse
    Public Property intCompanyID As Integer
    Public Property ncharCompanyName As String
    Public Property nvarcharCompanyDescription As String
    Public Property bitStatus As Boolean?
    Public Property ncharCurrency As String
    Public Property nvarcharLastUserName As String
    Public Property intLastUserID As Integer?
    Public Property smalldatetimeTimeStamp As DateTime?
End Class

Public Class DepartmentApiDto
    Public Property intDepartmentID As Integer
    Public Property ncharDepartmentName As String
    Public Property nvarcharLastUserName As String
    Public Property intLastUserID As Integer?
    Public Property smalldatetimeTimeStamp As DateTime?
End Class

Public Class DepartmentApiResponse
    Public Property data As List(Of DepartmentApiDto)
    Public Property status As String
    Public Property message As String
End Class

Public Class RoleApiDto
    Public Property intRoleID As Integer
    Public Property ncharRoleName As String
    Public Property nvarcharDescription As String
    Public Property bitStatus As Boolean?
End Class

Public Class RoleMasterDto
    Public Property Code As Integer
    Public Property Description As String
    Public Property Remark As String
End Class