Option Strict On

Imports System.Data
Imports System.Collections.Generic
Imports NPOI.SS.UserModel
Imports NPOI.HSSF.UserModel
Imports NPOI.XSSF.UserModel
Imports System.Data.SqlClient
Imports System.IO
Public Class ExcelOutputManager

    Private Const DEFAULT_DATE_CELL_WIDTH As Integer = 3500

    Public Enum ExcelDocumentFormat
        Xls
        Xlsx
    End Enum


#Region "Workbook/Worksheets"
    Public Shared Function CreateWorkbook(ByVal rDocumentType As ExcelDocumentFormat) As IWorkbook
        Dim wb As IWorkbook = Nothing
        Select Case rDocumentType
            Case ExcelDocumentFormat.Xls
                wb = New HSSFWorkbook()
            Case ExcelDocumentFormat.Xlsx
                wb = New XSSFWorkbook()
            Case Else
                Throw New ArgumentOutOfRangeException("Invalid Excel document type.")
        End Select

        Return wb
    End Function

    Public Shared Function CreateWorksheetFromDataTable(ByVal rWb As IWorkbook, ByVal rWorksheetName As String, ByVal rDt As DataTable) As ISheet
        Return CreateWorksheetFromDataTables(rWb, rWorksheetName, New DataTable() {rDt})
    End Function

    Public Shared Function CreateWorksheetFromDataTables(ByVal rWb As IWorkbook, ByVal rWorksheetName As String, ByVal rDtList As IList(Of DataTable)) As ISheet
        Dim ws As ISheet = rWb.CreateSheet(rWorksheetName)
        AppendDataTablesToWorksheet(ws, rDtList, New List(Of String))
        Return ws
    End Function

    Public Shared Sub AppendDataTablesToWorksheet(ByVal rWS As ISheet, ByVal rDtList As IList(Of DataTable), ByVal rLstExcludeColumnNames As ICollection(Of String))
        If rDtList.Count = 0 Then
            Exit Sub
        End If
        Dim lstText As List(Of String) = New List(Of String)
        lstText.Add("Bank Account No")
        lstText.Add("ACH Bank Code")
        lstText.Add("ACH Branch Code")

        Dim dictExcludeColumnNames As New Dictionary(Of String, Integer)
        For Each excludeColumnName As String In rLstExcludeColumnNames
            If Not dictExcludeColumnNames.ContainsKey(excludeColumnName) Then
                dictExcludeColumnNames.Add(excludeColumnName, 0)
            End If
        Next
        Dim headerCellStyle As ICellStyle = CreateHeaderCellStyle(rWS.Workbook)
        Dim textCellStyle As ICellStyle = CreateTextCellStyle(rWS.Workbook)
        Dim numericCellStyle As ICellStyle = CreateNumericCellStyle(rWS.Workbook)
        Dim dateCellStyle As ICellStyle = CreateDateCellStyle(rWS.Workbook)
        textCellStyle.WrapText = False

        ' use the 1st datatable to build header row - 
        Dim headerRow As IRow = rWS.CreateRow(rWS.PhysicalNumberOfRows)
        Dim headerColumnIndex As Integer = -1
        For Each dc As DataColumn In rDtList(0).Columns
            If dictExcludeColumnNames.ContainsKey(dc.ColumnName) Then
                Continue For
            End If

            headerColumnIndex += 1
            CreateHeaderCell(headerRow, headerColumnIndex, headerCellStyle, dc)
            rWS.AutoSizeColumn(headerColumnIndex)
        Next

        ' data rows
        For Each dt As DataTable In rDtList
            For Each dr As DataRow In dt.Rows
                Dim wsRow As IRow = rWS.CreateRow(rWS.PhysicalNumberOfRows)
                Dim columnIndex As Integer = -1
                For Each dc As DataColumn In dt.Columns
                    columnIndex += 1
                    If dictExcludeColumnNames.ContainsKey(dc.ColumnName) Then
                        Continue For
                    End If
                    Dim cellValue As Object = dr(dc.ColumnName)
                    Dim wsCell As ICell = Nothing
                    If dc.DataType Is GetType(Date) Then
                        If cellValue Is System.DBNull.Value Then
                            wsCell = CreateCell(wsRow, columnIndex, textCellStyle, TryCast(cellValue, String))
                        Else
                            wsCell = CreateCell(wsRow, columnIndex, dateCellStyle, CType(cellValue, Date))
                        End If
                    Else
                        If IsNumeric(cellValue) Then
                            If lstText.Contains(dc.ColumnName) Then
                                wsCell = CreateCell(wsRow, columnIndex, textCellStyle, TryCast(cellValue, String))
                            Else
                                wsCell = CreateCell(wsRow, columnIndex, numericCellStyle, CType(cellValue, Double))
                            End If
                        Else
                            wsCell = CreateCell(wsRow, columnIndex, textCellStyle, TryCast(cellValue, String))
                        End If
                    End If
                Next
            Next
        Next
        For Each dt As DataTable In rDtList
            Dim columnIndex As Integer = -1
            For Each dc As DataColumn In dt.Columns
                columnIndex += 1
                rWS.AutoSizeColumn(columnIndex)
            Next
            Exit For
        Next
    End Sub

#End Region
#Region "Cell Styles"
    Public Shared Function CreateTextCellStyle(ByVal rWb As IWorkbook) As ICellStyle
        Dim style As ICellStyle = rWb.CreateCellStyle()
        With style
            .VerticalAlignment = VerticalAlignment.Top
            .Alignment = HorizontalAlignment.Left
            .WrapText = True
        End With
        Return style
    End Function
    Public Shared Sub SetupBorderedCellStyle(ByVal rStyle As ICellStyle)
        With rStyle
            .BorderTop = BorderStyle.Thin
            .BorderBottom = BorderStyle.Thin
            .BorderLeft = BorderStyle.Thin
            .BorderRight = BorderStyle.Thin
        End With
    End Sub
    Public Shared Function CreateBoldFont(ByVal rWb As IWorkbook) As IFont
        Dim font As IFont = rWb.CreateFont()
        font.Boldweight = CShort(FontBoldWeight.Bold)
        Return font
    End Function
    Public Shared Function CreateHeaderCellStyle(ByVal rWb As IWorkbook) As ICellStyle
        Dim style As ICellStyle = CreateTextCellStyle(rWb)
        style.SetFont(CreateBoldFont(rWb))
        Return style
    End Function
    Public Shared Function CreateNumericCellStyle(ByVal rWb As IWorkbook) As ICellStyle
        Dim style As ICellStyle = rWb.CreateCellStyle()
        With style
            .Alignment = HorizontalAlignment.Right
            .VerticalAlignment = VerticalAlignment.Top
            .WrapText = False
        End With
        Return style
    End Function
    Public Shared Function CreateIntCellStyle(ByVal rWb As IWorkbook) As ICellStyle
        Return CreateNumericWithDataFormatCellStyle(rWb, 0)
    End Function
    Public Shared Function CreateDecimalCellStyle(ByVal rWb As IWorkbook, ByVal rNoOfDecimalPlaces As Integer) As ICellStyle
        Return CreateNumericWithDataFormatCellStyle(rWb, rNoOfDecimalPlaces)
    End Function
    Private Shared Function CreateNumericWithDataFormatCellStyle(ByVal rWb As IWorkbook, ByVal rNoOfDecimalPlaces As Integer) As ICellStyle
        Dim style As ICellStyle = CreateNumericCellStyle(rWb)
        Dim formatString As String = "#,##0"
        If rNoOfDecimalPlaces > 0 Then
            formatString &= "." & String.Join("#", New String(rNoOfDecimalPlaces) {})
        End If
        style.DataFormat = rWb.CreateDataFormat().GetFormat(formatString)

        Return style
    End Function
    Public Shared Function CreateDateCellStyle(ByVal rWb As IWorkbook) As ICellStyle
        Dim style As ICellStyle = CreateTextCellStyle(rWb)
        style.DataFormat = rWb.CreateDataFormat().GetFormat(GeneralManager.GetDateTimeEntryFormatConfig)
        Return style
    End Function

#End Region
#Region "Cells"
    Public Shared Function CreateCell(ByVal rRow As IRow, ByVal rColumnIndex As Integer, ByVal rCellStyle As ICellStyle) As ICell
        Return CreateCell(rRow, rColumnIndex, rCellStyle, CellType.Blank)
    End Function

    Public Shared Function CreateHeaderCell(ByVal rRow As IRow, ByVal rColumnIndex As Integer, ByVal rCellStyle As ICellStyle, ByVal rDataColumn As DataColumn) As ICell
        Dim cell As ICell = CreateCell(rRow, rColumnIndex, rCellStyle, rDataColumn.ColumnName)
        If rDataColumn.DataType Is GetType(Date) Then
            cell.Sheet.SetColumnWidth(rColumnIndex, DEFAULT_DATE_CELL_WIDTH)
        End If
        Return cell
    End Function

    Public Shared Function CreateCell(ByVal rRow As IRow, ByVal rColumnIndex As Integer, ByVal rCellStyle As ICellStyle, ByVal rCellValue As String) As ICell
        Dim cell As ICell = CreateCell(rRow, rColumnIndex, rCellStyle, CellType.String)
        cell.SetCellValue(rCellValue)
        Return cell
    End Function
    Public Shared Function CreateCell(ByVal rRow As IRow, ByVal rColumnIndex As Integer, ByVal rCellStyle As ICellStyle, ByVal rCellValue As Double) As ICell
        Dim cell As ICell = CreateCell(rRow, rColumnIndex, rCellStyle, CellType.Numeric)
        cell.SetCellValue(rCellValue)
        Return cell
    End Function

    Public Shared Function CreateCell(ByVal rRow As IRow, ByVal rColumnIndex As Integer, ByVal rCellStyle As ICellStyle, ByVal rCellValue As Date) As ICell
        Dim cell As ICell = CreateCell(rRow, rColumnIndex, rCellStyle, CellType.Blank)
        cell.SetCellValue(rCellValue)
        Return cell
    End Function

    Public Shared Function CreateCell(ByVal rRow As IRow, ByVal rColumnIndex As Integer, ByVal rCellStyle As ICellStyle, ByVal rCellType As CellType) As ICell
        Dim cell As ICell = rRow.CreateCell(rColumnIndex, rCellType)
        If rCellStyle IsNot Nothing Then
            cell.CellStyle = rCellStyle
        End If
        Return cell
    End Function

#End Region

End Class
