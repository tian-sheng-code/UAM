<Serializable>
Public Class ExcelColMapping

    ' Properties
    Public Property SqlColumnName As String = String.Empty
    Public Property ExcelColumnNames As List(Of String) = New List(Of String)()
    Public Property DataType As String = String.Empty

    ' Default constructor
    Public Sub New()
    End Sub

    ' Parameterized constructor for convenience
    Public Sub New(sqlColumnName As String, excelColumnNames As List(Of String), dataType As String)
        Me.SqlColumnName = sqlColumnName
        Me.ExcelColumnNames = excelColumnNames
        Me.DataType = dataType
    End Sub

End Class
