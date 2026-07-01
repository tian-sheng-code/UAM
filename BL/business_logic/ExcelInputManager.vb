Option Strict On

Imports System.Data
Imports System.Collections.Generic
Imports NPOI.SS.UserModel
Imports NPOI.HSSF.UserModel
Imports NPOI.XSSF.UserModel
Imports System.Data.SqlClient
Imports System.IO
Public Class ExcelInputManager

    Public Shared Sub BulkInsertExcelData(excelFilePath As String, GetSheetAt As Integer, connectionString As String, columnMappings As List(Of ExcelColMapping))
        Try
            ' Open the Excel file
            Dim fileStream As New FileStream(excelFilePath, FileMode.Open, FileAccess.Read)
            Dim workbook As New HSSFWorkbook(fileStream)
            Dim sheet As ISheet = workbook.GetSheetAt(GetSheetAt)
            Dim sheetName As String = sheet.SheetName ' Get the sheet name
            fileStream.Close()

            ' Extract column indexes based on Excel column names in the header row
            Dim headerRow As IRow = sheet.GetRow(0)
            Dim excelColumnIndexes As New Dictionary(Of String, Integer)
            For colIndex As Integer = 0 To headerRow.LastCellNum - 1
                If headerRow.GetCell(colIndex) IsNot Nothing Then
                    Dim columnName As String = headerRow.GetCell(colIndex).ToString().Trim()
                    If Not String.IsNullOrEmpty(columnName) Then
                        excelColumnIndexes(columnName) = colIndex
                    End If
                End If
            Next

            ' Add SheetName to the SQL insert query
            Dim sql As String = "INSERT INTO ADList (" &
                            String.Join(", ", columnMappings.Select(Function(m) "[" & m.SqlColumnName & "]")) & ", [SheetName]) VALUES (" &
                            String.Join(", ", columnMappings.Select(Function(m) "@" & m.SqlColumnName)) & ", @SheetName)"

            Using connection As New SqlConnection(connectionString)
                connection.Open()

                ' Process each row starting from the second row
                For rowIndex As Integer = 1 To sheet.PhysicalNumberOfRows - 1
                    Dim row As IRow = sheet.GetRow(rowIndex)
                    If row Is Nothing Then Exit For ' End processing if row is empty

                    ' Check if the row is completely empty
                    Dim isRowEmpty As Boolean = True
                    For Each cell As ICell In row.Cells
                        If Not String.IsNullOrWhiteSpace(cell.ToString()) Then
                            isRowEmpty = False
                            Exit For
                        End If
                    Next
                    If isRowEmpty Then Exit For ' Stop processing if row is empty

                    Using cmd As New SqlCommand(sql, connection)
                        ' Map values to SQL parameters based on column mappings
                        For Each mapping In columnMappings
                            Dim value As String = Nothing

                            For Each excelColumnName In mapping.ExcelColumnNames
                                ' Find a matching Excel column name based on text containment
                                Dim matchedColumn As KeyValuePair(Of String, Integer)? = excelColumnIndexes.
                                FirstOrDefault(Function(kv) kv.Key.IndexOf(excelColumnName, StringComparison.OrdinalIgnoreCase) >= 0)

                                If matchedColumn.HasValue AndAlso Not String.IsNullOrEmpty(matchedColumn.Value.Key) Then
                                    Dim colIndex As Integer = matchedColumn.Value.Value
                                    Dim cell As ICell = row.GetCell(colIndex)
                                    If cell IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(cell.ToString()) Then
                                        value = cell.ToString()
                                        Exit For
                                    End If
                                End If

                                'If matchedColumn.HasValue Then
                                '    Dim colIndex As Integer = matchedColumn.Value.Value
                                '    Dim cell As ICell = row.GetCell(colIndex)
                                '    If cell IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(cell.ToString()) Then
                                '        value = cell.ToString()
                                '        Exit For ' Use the first non-empty value
                                '    End If
                                'End If
                            Next

                            ' Convert value based on data type
                            Dim finalValue As Object = GetCellValueByDataType(value, mapping.DataType)
                            cmd.Parameters.AddWithValue("@" & mapping.SqlColumnName, finalValue)
                        Next

                        ' Add the SheetName parameter
                        cmd.Parameters.AddWithValue("@SheetName", sheetName)

                        ' Execute the command
                        cmd.ExecuteNonQuery()
                    End Using
                Next
                connection.Close()
            End Using

            Console.WriteLine("Bulk insert completed successfully.")
        Catch ex As Exception
            Console.WriteLine("Error: " & ex.Message)
        End Try
    End Sub


    Private Shared Function GetCellValueByDataType(value As String, dataType As String) As Object
        If String.IsNullOrWhiteSpace(value) Then
            Return DBNull.Value
        End If

        Try
            Select Case dataType.ToLower()
                Case "int"
                    Dim intValue As Integer
                    If Integer.TryParse(value, intValue) Then
                        Return intValue
                    End If
                Case "datetime"
                    If IsDate(value) Then
                        Return Convert.ToDateTime(value)
                    End If
                Case "nvarchar"
                    Return value
                Case Else
                    Return value ' Default to string for unknown data types
            End Select
        Catch ex As Exception
            ' Handle data type conversion errors
            Return DBNull.Value
        End Try

        Return DBNull.Value
    End Function

End Class
