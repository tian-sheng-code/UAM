Imports Microsoft.VisualBasic

<Serializable> Public Class EMS
    Inherits BaseUser

#Region "Constructors"

    Public Sub New()
        System_ID = "EMS"
    End Sub



#End Region

    Private _EmployeeAccess As EmployeeAccess = Nothing
    Private _EmployeeProjectAccessInfoDTO As EmployeeProjectAccessInfoDTO = Nothing
    Private _Status_User As String = ""

    Public Property EmployeeProjectAccessInfoDTO As EmployeeProjectAccessInfoDTO
        Get
            Return _EmployeeProjectAccessInfoDTO
        End Get

        Set(ByVal rLstValue As EmployeeProjectAccessInfoDTO)
            _EmployeeProjectAccessInfoDTO = rLstValue
        End Set
    End Property

    Public Property EmployeeAccess As EmployeeAccess
        Get
            Return _EmployeeAccess
        End Get

        Set(ByVal rLstValue As EmployeeAccess)
            _EmployeeAccess = rLstValue
        End Set
    End Property

    Public Property Status_User As String
        Get
            Return _Status_User
        End Get

        Set(ByVal rLstValue As String)
            _Status_User = rLstValue
        End Set
    End Property

    Public Shared ReadOnly Property WFS_StatusCode_Active() As String
        Get
            Return "ACC_ACT"
        End Get
    End Property

    Public Shared ReadOnly Property WFS_StatusCode_Inactive() As String
        Get
            Return "ACC_DE"
        End Get
    End Property

End Class

<Serializable()>
Public Class AccessInfoDTO
    Public Id As Integer
    Public EmployeeId As Integer?
    Public StaffId As String
    Public AliasName As String
    Public EmployeeName As String
    Public Email As String
    Public ProjectId As Integer?
    Public ProjectCode As String
    Public BusinessUnitName As String
    Public DepartmentName As String
    Public SubDepartmentName As String
    Public AccountStatus As String
    Public SystemReqRefNo As String
    Public Remark As String
    Public BusinessUnitId As Integer?
    Public DepartmentId As Integer?
    Public SubDepartmentId As Integer?
    Public EffectiveStartDate_UTC As DateTime?
    Public EffectiveEndDate_UTC As DateTime?
    Public CustomValue As String
    Public UserDefinedValue As String
    Public SQLRowFilterValue As String
    Public WFS_StatusCode As String
    Public WFS_StatusName As String
    Public AccessValue As String
    Public WFS_DocumentId As Integer?
    Public SystemRequestId As Integer?
    Public ListAccessValue As List(Of AccessValueDTO)
End Class


<Serializable()>
Public Class EmployeeProjectAccessInfoDTO
    Public Property Id As Integer
    Public Property EmployeeId As Integer?
    Public Property StaffId As String
    Public Property AliasName As String
    Public Property EmployeeName As String
    Public Property Email As String
    Public Property ProjectCode As String
    Public Property ProjectId As Integer?
    Public Property BusinessUnitName As String
    Public Property DepartmentName As String
    Public Property SubDepartmentName As String
    Public Property AccountStatus As String
    Public Property SystemReqRefNo As String
    Public Property Remark As String
    Public Property BusinessUnitId As Integer?
    Public Property DepartmentId As Integer?
    Public Property SubDepartmentId As Integer?
    Public Property EffectiveStartDate_UTC As DateTime?
    Public Property EffectiveEndDate_UTC As DateTime?
    Public Property CustomValue As String
    Public Property UserDefinedValue As String
    Public Property SQLRowFilterValue As String
    Public Property WFS_StatusCode As String
    Public Property WFS_StatusName As String
    Public Property AccessValue As String
    Public Property WFS_DocumentId As Integer?
    Public Property SystemRequestId As Integer?
    Public Property ListAccessValue As List(Of AccessValueDTO)
End Class

<Serializable()>
Public Class AccessValueDTO
    Public Property RoleId As String
    Public Property RoleCode As String
    Public Property RoleName As String
    'Public Property Power As Integer?
    Public Property SortId As Integer?
    'Public Property MenuItems As ICollection(Of MenuItemInfo)
    Public Property BuDept As ICollection(Of AccessValueBuDeptDTO)
    Public Property E1BuDept As ICollection(Of AccessValueBuDeptDTO)
    Public Property AuthorisationCodeIndividualRoles As ICollection(Of String)
    Public Property AuthoriserCodeIndividualRoles As ICollection(Of String)
End Class

<Serializable()>
Public Class AccessValueBuDeptDTO
    Public Property Bu As String
    Public Property Dept As ICollection(Of String)
End Class

Public Class MenuItemInfo
    Public Property Name As String
    Public Property ProjectModuleName As String
End Class

<Serializable()>
Public Class AuthCodeSectionSetupDTO

    Public Property ProjectCode As String
    Public Property Power As Integer
    Public Property SortId As Integer
    Public Property RoleName As String
    Public Property RoleId As String
    Public Property RoleCode As String
    Public Property RoleDesc As String
    Public Property AuthorisationCustomValue As AuthCodeSectionSetupCustomValueDTO
    Public Property AuthoriserCustomValue As AuthCodeSectionSetupCustomValueDTO
End Class

<Serializable()>
Public Class CoABU

    Public Property Id As Integer
    Public Property Code As String
    Public Property Name As String

End Class

<Serializable()>
Public Class AuthCodeSectionSetupCustomValueDTO
    Public Property IsRoleVisible As Boolean?
    Public Property IsBuDeptVisible As Boolean?
    Public Property IsRoleRequired As Boolean?
    Public Property IsRoleAllowMultiple As Boolean?
    Public Property RoleDefaultValue As ICollection(Of String)
    Public Property RoleAllowedValue As ICollection(Of String)
    Public Property RoleLabelText As String
    Public Property isMaximumOneRolePerCompany As Boolean?
    Public Property isDeptVisible As Boolean?
    Public Property EligibleBuDeptList As List(Of EligibleBuDeptList)
End Class

<Serializable()>
Public Class APIResp(Of T)
    Public Property totalCount As Integer
    Public Property dataSet As List(Of T)
End Class

<Serializable()>
Public Class ProjectIndividualRole
    Public Property Code As String
    Public Property Name As String
    Public Property Id As String
End Class

Public Class ApplicationLabelText
    Public Property AuthorisationCodeLabelText As String
    Public Property AuthoriserCodeLabelText As String
End Class

<Serializable()>
Public Class EmployeeAccess
    Public Property StaffId As String
    Public Property ProjectCode As String
    Public Property AccessValue As List(Of AccessValueDTO)
End Class

<Serializable()>
Public Class EmployeeDTO
    Public Property Id As Integer
    Public Property StaffId As String
    Public Property FullName As String
    Public Property BusinessUnitCode As String
    Public Property BusinessUnitName As String
    Public Property DepartmentCode As String
    Public Property DepartmentName As String
    Public Property SubDepartmentCode As String
    Public Property SubDepartmentName As String
End Class

<Serializable()>
Public Class DelegationExternalReqDTO
    Public Property ProjectCode As String
    Public Property DelegatorStaffId As String
    Public Property Delegations As IEnumerable(Of DelegationSettingDTO)
End Class

<Serializable()>
Public Class DelegationSettingDTO
    Public Property DelegateeStaffId As String
    Public Property StartDate_UTC As DateTime?
    Public Property EndDate_UTC As DateTime?
End Class

<Serializable()>
Public Class DelegationSettingInfoDTO
    Public Property ProjectCode As String
    Public Property DelegatorStaffId As String
    Public Property DelegatorFullName As String
    Public Property DelegateeStaffId As String
    Public Property DelegateeFullName As String
    Public Property StartDate_UTC As DateTime?
    Public Property EndDate_UTC As DateTime?
    Public Property StartDate As String
    Public Property EndDate As String
End Class

<Serializable()>
Public Class OnBehalfExternalReqDTO
    Public Property ProjectCode As String
    Public Property RepresentativeStaffId As String
    Public Property OnBehalfs As IEnumerable(Of OnBehalfSettingDTO)
End Class

<Serializable()>
Public Class OnBehalfSettingDTO
    Public Property OriginalStaffId As String
    Public Property StartDate_UTC As DateTime?
    Public Property EndDate_UTC As DateTime?
End Class

<Serializable()>
Public Class OnBehalfSettingInfoDTO
    Public Property ProjectCode As String
    Public Property RepresentativeStaffId As String
    Public Property RepresentativeFullName As String
    Public Property OriginalStaffId As String
    Public Property OriginalFullName As String
    Public Property StartDate_UTC As DateTime?
    Public Property EndDate_UTC As DateTime?
    Public Property StartDate As String
    Public Property EndDate As String
End Class

Public Class dtAccessValue
    Public Property RoleID As String
    Public Property RoleName As String
    Public Property RoleCode As String
    Public Property AccessValue_ID As Integer
    Public Property rootNode_ID As Integer
    Public Property Selected As Boolean
    Public Property Existing As Boolean
    Public Property RoleDesc As String
End Class

Public Class dtAuthorisationCodeIndividualRoles
    Public Property AuthorisationCodeIndividualRoles_Text As String
    Public Property AuthorisationCodeIndividualRoles_Name As String
    Public Property AccessValue_ID As Integer
    Public Property Selected As Boolean
    Public Property Existing As Boolean
    Public Property RoleID As String

End Class

Public Class dtAuthoriserCodeIndividualRoles
    Public Property AuthoriserCodeIndividualRoles_Text As String
    Public Property AuthoriserCodeIndividualRoles_Name As String
    Public Property AccessValue_ID As Integer
    Public Property Selected As Boolean
    Public Property Existing As Boolean
    Public Property RoleID As String

End Class

Public Class dtDept
    Public Property Dept_Text As String
    Public Property Dept_Desc As String
    Public Property BuDept_Id As Integer
    Public Property Bu As String
    Public Property Bu_Desc As String
    Public Property Selected As Boolean
    Public Property Existing As Boolean
    Public Property RoleID As String
End Class

<Serializable()>
Public Class EligibleProjects
    Public Property Name As String
    Public Property Description As String
End Class

<Serializable()>
Public Class EligibleBuDeptList
    Public Property BuId As Integer?
    Public Property BuCode As String
    Public Property BuName As String
    Public Property DepartmentList As List(Of E1Dept)
    Public Property IsAllowSelectAllDepartment As Boolean?
End Class

<Serializable()>
Public Class E1Dept
    Public Property Id As Integer?
    Public Property ParentId As Integer?
    Public Property Name As String
    Public Property Code As String
End Class

<Serializable()>
Public Class ValidationStatus
    Public Property Status As String
    Public Property Remarks As ICollection(Of String)
End Class


