<Serializable>
Public Class eIR
    Inherits BaseUser

#Region "Constructors"

    Public Sub New()
        System_ID = "EIR"
    End Sub

#End Region

    Public Property EmployeeAccess As EIRUserProfile

End Class


<Serializable>
Public Class EIRUserProfile
    Public Property EmployeeID As String
    Public Property EmployeeName As String
    Public Property Email As String
    Public Property EmailAuth As String
    Public Property bitStatus As Boolean
    Public Property defaultCompanyCode As String

    Public Property AssignedCompanies As List(Of eIRCompany)
    Public Property AssignedRoles As List(Of eIRRoles)
End Class

<Serializable>
Public Class eIRCompany
    Public Property Company_Code As String
    Public Property Company_Name As String
    Public Property bitStatus As Boolean
End Class

<Serializable>
Public Class eIRRoles
    Public Property Id As Integer
    Public Property Name As String
    Public Property RoleDescription As String
End Class

<Serializable>
Public Class dtEIRRoles
    Public Property Id As Integer
    Public Property Name As String
    Public Property RoleDescription As String
    Public Property Selected As Boolean
    Public Property Existing As Boolean
End Class

<Serializable>
Public Class dtEIRCompany
    Public Property Company_Code As String
    Public Property Company_Name As String
    Public Property Selected As Boolean
    Public Property Existing As Boolean
End Class
