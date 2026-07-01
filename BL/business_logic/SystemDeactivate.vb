Public Class SystemDeactivate
    Public Property Company_Code As String = String.Empty
    Public Property System_Code As String = String.Empty
    Public Property System_Description As String = String.Empty
    Public Property Conn_ServerName As String = String.Empty
    Public Property Conn_DatabaseName As String = String.Empty
    Public Property Conn_UserID As String = String.Empty
    Public Property Conn_Password As String = String.Empty
    Public Property System_Template As String = String.Empty
    Public Property Remark As String = String.Empty
    Public Property Status As String = String.Empty
    Public Property Status_Desc As String = String.Empty
    Public Property Created_By As String = String.Empty
    Public Property Created_By_Name As String = String.Empty
    Public Property Creation_Date As String = String.Empty
    Public Property LastUpdated_By As String = String.Empty
    Public Property LastUpdated_By_Name As String = String.Empty
    Public Property LastUpdated_Date As String = String.Empty
    Public Property System_Type As String = String.Empty
    Public Property System_Add As String = String.Empty
    Public Property System_GroupCode As String = String.Empty
    Public Property System_Icon As String = String.Empty
    Public Property Action As String = String.Empty
    Public Property Section_ID As String = String.Empty
    Public Property Use_DSS_Agent As Boolean = False
End Class

Public Class UserDeactivate
    Public Property Emp_ID As String = String.Empty
    Public Property Emp_Name As String = String.Empty
    Public Property Emp_Email As String = String.Empty
    Public Property Status As String = String.Empty
    Public Property Remark As String = String.Empty
    Public Property Creation_Date As String = String.Empty
    Public Property Systems As List(Of SystemDeactivation) = New List(Of SystemDeactivation)
End Class

Public Class SystemDeactivation
    Public Property System_Desc As String = String.Empty
    Public Property User_Status As String = String.Empty
    Public Property Status_Remark As String = String.Empty
End Class
