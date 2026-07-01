Imports NPOI.SS.UserModel
Imports System.IO
Imports NPOI.HSSF.Util
Imports NPOI.SS.Util
Imports System.Web

Public Enum OutstandingListType
    REQUEST
    EXIT_CLEARANCE
    REQUEST_TOPROVIDER
End Enum
Public Class OutstandingRequestManager

    Private _outstandingDays As Integer = 0
    Private _outstandinglist_type As OutstandingListType
    Private _filename As String
    Private _autosize_column As Boolean
    Private Const MAXWIDTH As Decimal = 1.36
    Private totalcharArr() As Integer

    Public Enum ExcelDocumentFormat
        Xls
        Xlsx
    End Enum

    Public Sub New(ByVal rType As OutstandingListType)
        OutstandingListType = rType
    End Sub

#Region "Public Property"

    Public Property OutstandingDays() As Integer
        Get
            Return _outstandingDays
        End Get
        Set(value As Integer)
            _outstandingDays = value
        End Set
    End Property
    Public Property OutstandingListType() As OutstandingListType
        Get
            Return _outstandinglist_type
        End Get
        Set(value As OutstandingListType)
            _outstandinglist_type = value
        End Set
    End Property
    Public Property AutoSizeColumn() As Boolean
        Get
            Return _autosize_column
        End Get
        Set(value As Boolean)
            _autosize_column = value
        End Set
    End Property

#End Region

#Region "Public functions"
    Public Function GetSubject() As String
        Select Case OutstandingListType
            Case OutstandingListType.REQUEST
                Return Resources.Message.EmailWeeklyOutstandingRequestSubject

            Case OutstandingListType.EXIT_CLEARANCE
                Return Resources.Message.EmailWeeklyOutstandingExitClearanceSubject

            Case OutstandingListType.REQUEST_TOPROVIDER
                Return Resources.Message.EmailWeeklyOutstandingRequestSubject

            Case Else
                Return String.Empty

        End Select
    End Function
    Public Function GetMessage() As String
        Select Case OutstandingListType
            Case OutstandingListType.REQUEST
                Return Resources.Message.EmailWeeklyOutstandingRequestMessage

            Case OutstandingListType.EXIT_CLEARANCE
                Return Resources.Message.EmailWeeklyOutstandingExitClearanceMessage

            Case OutstandingListType.REQUEST_TOPROVIDER
                Return Resources.Message.EmailWeeklyOutstandingRequestMessage

            Case Else
                Return String.Empty

        End Select
    End Function
    Public Function GetFileName() As String
        Select Case OutstandingListType
            Case OutstandingListType.REQUEST
                Return "OutstandingRequest_" + Date.Now.ToString("ddMMyyyy") & "_" & GeneralManager.GetEmailPrefix & ".xls"

            Case OutstandingListType.EXIT_CLEARANCE
                Return "OutstandingExitClearance_" + Date.Now.ToString("ddMMyyyy") & "_" & GeneralManager.GetEmailPrefix & ".xls"

            Case OutstandingListType.REQUEST_TOPROVIDER
                Return "OutstandingRequest_" + Date.Now.ToString("ddMMyyyy") & "_" & GeneralManager.GetEmailPrefix & ".xls"

            Case Else
                Return Date.Now.ToString("ddMMyyyy") & "_" & GeneralManager.GetEmailPrefix & ".xls"

        End Select
    End Function
    Public Function GetRecipients() As String
        Select Case OutstandingListType
            Case OutstandingListType.REQUEST
                Return GeneralManager.GetOutstandingReportRecipients

            Case OutstandingListType.EXIT_CLEARANCE
                Return GeneralManager.GetOutstandingExitClearanceReportRecipients

            Case OutstandingListType.REQUEST_TOPROVIDER
                Return GeneralManager.GetOutstandingToProviderReportRecipients

            Case Else
                Return String.Empty

        End Select
    End Function
    Public Function CreateWorkbook() As IWorkbook
        Dim wb As IWorkbook = Nothing
        Dim objMessage As MessageObject = New MessageObject
        Dim dsResult As DataSet = Nothing

        If OutstandingDays = 0 Then OutstandingDays = GeneralManager.SendReminderOutstandingDays

        Select Case OutstandingListType
            Case OutstandingListType.REQUEST 'per instance
                dsResult = ExportDataManager.GetOutstandingRequestReport(OutstandingDays, objMessage)
                If dsResult.Tables(1).Rows.Count > 0 Or dsResult.Tables(2).Rows.Count > 0 Then
                    wb = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
                    CreateSummarySheetFromDataTable(wb, "Summary", dsResult.Tables(0))
                    CreateWorkSheetFromDataTable(wb, "Approval", dsResult.Tables(1))
                    CreateWorkSheetFromDataTable(wb, "Handover", dsResult.Tables(2))
                End If

            Case OutstandingListType.REQUEST_TOPROVIDER 'per instance
                'dsResult = ExportDataManager.GetOutstandingRequestReport(OutstandingDays, objMessage)
                'If dsResult.Tables(1).Rows.Count > 0 Or dsResult.Tables(2).Rows.Count > 0 Then
                '  wb = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
                '  CreateSummarySheetFromDataTable(wb, "Summary", dsResult.Tables(0))
                '  CreateWorkSheetFromDataTable(wb, "Approval", dsResult.Tables(1))
                '  CreateWorkSheetFromDataTable(wb, "Handover", dsResult.Tables(2))
                'End If

                Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances '"USERACCESSMANAGEMENT2,USERACCESSMANAGEMENT"
                Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(",")
                If lstUAMWebServicesInstances.Count > 0 Then
                    Dim isheetSummary As ISheet = Nothing
                    Dim isheetApproval As ISheet = Nothing
                    Dim isheetHandover As ISheet = Nothing
                    Dim i As Integer = 0
                    Dim strConn As String = ""
                    wb = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
                    isheetSummary = AddEmptyWorksheet(wb, "Summary")
                    isheetApproval = AddEmptyWorksheet(wb, "Approval")
                    isheetHandover = AddEmptyWorksheet(wb, "Handover")

                    For Each strInstance In lstUAMWebServicesInstances

                        strConn = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstance), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstance), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstance), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstance)))
                        dsResult = ExportDataManager.GetOutstandingRequestReport(strConn, OutstandingDays, objMessage)
                        If strInstance = "UAM" Then
                            dsResult.Tables(0).TableName = "Summary_UAM_MMH"
                            dsResult.Tables(1).TableName = "Pending_Approval_UAM_MMH"
                            dsResult.Tables(2).TableName = "Handover_UAM_MMH"
                        Else
                            dsResult.Tables(0).TableName = "Summary_" & strInstance
                            dsResult.Tables(1).TableName = "Pending_Approval_" & strInstance
                            dsResult.Tables(2).TableName = "Handover_" & strInstance
                        End If
                        If dsResult.Tables(1).Rows.Count > 0 Or dsResult.Tables(2).Rows.Count > 0 Then
                            AppendSummaryTablesToWorksheet(isheetSummary, "Summary", dsResult.Tables(0), True)
                            If dsResult.Tables(1).Rows.Count > 0 Then AppendDataTablesToWorksheet(isheetApproval, "Approval", dsResult.Tables(1), True)
                            If dsResult.Tables(2).Rows.Count > 0 Then AppendDataTablesToWorksheet(isheetHandover, "Handover", dsResult.Tables(2), True)

                        End If
                    Next
                End If

            Case OutstandingListType.EXIT_CLEARANCE 'all instances
                Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances '"USERACCESSMANAGEMENT2,USERACCESSMANAGEMENT"
                Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(",")
                If lstUAMWebServicesInstances.Count > 0 Then
                    Dim isheet As ISheet = Nothing
                    Dim i As Integer = 0
                    Dim strConn As String = ""
                    For Each strInstance In lstUAMWebServicesInstances

                        strConn = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstance), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstance), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstance), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstance)))
                        dsResult = ExportDataManager.GetOutstandingExitClearanceReport(strConn, objMessage)
                        If strInstance = "UAM" Then
                            dsResult.Tables(0).TableName = "UAM_MMH"
                        Else dsResult.Tables(0).TableName = strInstance
                        End If
                        If dsResult.Tables(0).Rows.Count > 0 Then
                            If i = 0 Then
                                wb = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
                                isheet = CreateWorkSheetFromDataTable(wb, "Exit Clearance List", dsResult.Tables(0), True)
                                i = i + 1
                            Else
                                AppendDataTablesToWorksheet(isheet, "Exit Clearance List", dsResult.Tables(0), True)
                            End If
                        End If
                    Next
                End If
        End Select

        Return wb
    End Function

    Public Sub SendPendingRequestList()

        ' create workbook
        Dim wb As IWorkbook = CreateWorkbook()
        If wb Is Nothing Then Exit Sub 'not send if there is no outstanding 

        Dim strFileName As String = GetFileName()
        Dim strFilePath As String = Path.GetTempPath() & strFileName
        If File.Exists(strFilePath) Then File.Delete(strFilePath)

        Using objStream As FileStream = New FileStream(strFilePath, FileMode.CreateNew)
            wb.Write(objStream)
        End Using

        Dim strSubject As String = GetSubject()
        Dim strMessage As String = GetMessage()
        Dim strRecipients As String = GetRecipients()
        If strRecipients <> "" Then
            GeneralManager.SendEmailWithAttachment(GeneralManager.GetEmailAddress, strRecipients, "", "",
                                                 strSubject, strMessage, File.ReadAllBytes(strFilePath),
                                                 strFileName, "application/vnd.ms-excel", GeneralManager.GetTransTypeOutstandingList, "", "")

        End If
        Try
            If File.Exists(strFilePath) Then File.Delete(strFilePath)
        Catch ex As Exception
        End Try


    End Sub

#End Region

#Region "Private functions"

    Private Function AddEmptyWorksheet(ByVal rWb As IWorkbook, ByVal rWorksheetName As String) As ISheet
        Dim ws As ISheet = rWb.CreateSheet(rWorksheetName)
        Return ws
    End Function

    Private Function CreateSummarySheetFromDataTable(ByVal rWb As IWorkbook, ByVal rWorksheetName As String, ByVal rDt As DataTable, Optional ByVal blnTableCaption As Boolean = False) As ISheet
        Dim ws As ISheet = rWb.CreateSheet(rWorksheetName)
        'summary
        AppendSummaryTablesToWorksheet(ws, rWorksheetName, rDt, blnTableCaption, False)

        Return ws
    End Function

    Public Sub AppendSummaryTablesToWorksheet(ByVal rWS As ISheet, ByVal rWorksheetName As String, ByVal rDt As DataTable, Optional ByVal blnTableCaption As Boolean = False, Optional ByVal blnAppend As Boolean = True)

        Dim wsRow As IRow = Nothing

        'table caption
        Dim captionCellStyle As ICellStyle = ExcelOutputManager.CreateHeaderCellStyle(rWS.Workbook)

        If blnTableCaption Then
            wsRow = rWS.CreateRow(rWS.PhysicalNumberOfRows)
            ExcelOutputManager.CreateCell(wsRow, 0, captionCellStyle, TryCast(rDt.TableName, String))
            rWS.AddMergedRegion(New CellRangeAddress(rWS.PhysicalNumberOfRows - 1, rWS.PhysicalNumberOfRows - 1, 0, 2))
        End If

        Dim headerCellStyle As ICellStyle = ExcelOutputManager.CreateHeaderCellStyle(rWS.Workbook)
        Dim textCellStyle As ICellStyle = ExcelOutputManager.CreateTextCellStyle(rWS.Workbook)
        Dim numericCellStyle As ICellStyle = ExcelOutputManager.CreateNumericCellStyle(rWS.Workbook)
        Dim dateCellStyle As ICellStyle = ExcelOutputManager.CreateDateCellStyle(rWS.Workbook)
        Dim totalCellStyle As ICellStyle = ExcelOutputManager.CreateNumericCellStyle(rWS.Workbook)
        Dim totalCharArr(rDt.Columns.Count) As Integer

        Dim iFontHeader As IFont = rWS.Workbook.CreateFont()
        iFontHeader.Color = IndexedColors.Black.Index
        iFontHeader.Boldweight = FontBoldWeight.Bold
        iFontHeader.FontName = "Arial"
        iFontHeader.FontHeightInPoints = 10

        headerCellStyle.FillForegroundColor = IndexedColors.LightTurquoise.Index
        headerCellStyle.FillPattern = FillPattern.SolidForeground
        headerCellStyle.SetFont(iFontHeader)
        SetCellBorder(headerCellStyle)
        SetCellBorder(textCellStyle)
        SetCellBorder(numericCellStyle)
        SetCellBorder(dateCellStyle)
        SetCellBorder(totalCellStyle)

        totalCellStyle.FillForegroundColor = IndexedColors.LightTurquoise.Index
        totalCellStyle.FillPattern = FillPattern.SolidForeground
        SetCellBorder(totalCellStyle)

        Dim headerRow As IRow = rWS.CreateRow(rWS.PhysicalNumberOfRows)
        Dim colIndex As Integer = -1
        For Each dc As DataColumn In rDt.Columns
            If dc.ColumnName = "No" Then Continue For

            colIndex += 1
            ExcelOutputManager.CreateHeaderCell(headerRow, colIndex, headerCellStyle, dc)
            If AutoSizeColumn Then
                rWS.AutoSizeColumn(dc.Ordinal)
            Else
                If totalCharArr(colIndex) < dc.ColumnName.Length Then
                    totalCharArr(colIndex) = dc.ColumnName.Length
                End If
            End If
        Next

        Dim colNoValue As Integer = -1
        Dim startMergingRowNo As Integer = rWS.PhysicalNumberOfRows '1
        Dim requestCategory As String = ""
        ' data rows
        Dim groupTotal As Integer = 0
        wsRow = Nothing
        Dim mergedRC As CellRangeAddress = Nothing

        For Each dr As DataRow In rDt.Rows

            Dim isTotalRow As Boolean = False
            wsRow = rWS.CreateRow(rWS.PhysicalNumberOfRows)

            If colNoValue = -1 Then
                isTotalRow = False
            Else
                isTotalRow = colNoValue <> CInt(dr.Item("No"))
            End If
            If colNoValue <> CInt(dr.Item("No")) Then colNoValue = CInt(dr.Item("No"))

            If isTotalRow Then

                rWS.AddMergedRegion(New CellRangeAddress(startMergingRowNo, rWS.PhysicalNumberOfRows - 2, 0, 0))

                ExcelOutputManager.CreateCell(wsRow, 0, textCellStyle, requestCategory & " Total")
                ExcelOutputManager.CreateCell(wsRow, 1, textCellStyle, String.Empty)
                ExcelOutputManager.CreateCell(wsRow, 2, totalCellStyle, groupTotal)
                rWS.AddMergedRegion(New CellRangeAddress(rWS.PhysicalNumberOfRows - 1, rWS.PhysicalNumberOfRows - 1, 0, 1))

                startMergingRowNo = rWS.PhysicalNumberOfRows

                wsRow = rWS.CreateRow(rWS.PhysicalNumberOfRows)
                isTotalRow = False
                groupTotal = 0

            End If

            groupTotal = groupTotal + CInt(dr.Item("Total"))
            requestCategory = dr.Item("Request Category")

            colIndex = -1
            For Each dc As DataColumn In rDt.Columns
                If dc.ColumnName = "No" Then Continue For

                colIndex += 1
                'If dictExcludeColumnNames.ContainsKey(dc.ColumnName) Then
                '  Continue For
                'End If
                If Not AutoSizeColumn Then
                    If totalCharArr(colIndex) < dr(dc.ColumnName).ToString().Trim.Length Then
                        totalCharArr(colIndex) = dr(dc.ColumnName).ToString().Trim.Length
                    End If
                End If

                Dim cellValue As Object = dr(dc.ColumnName)
                Dim wsCell As ICell = Nothing
                If dc.DataType Is GetType(Date) Then
                    If cellValue Is System.DBNull.Value Then
                        wsCell = ExcelOutputManager.CreateCell(wsRow, colIndex, textCellStyle, TryCast(cellValue, String))
                    Else
                        wsCell = ExcelOutputManager.CreateCell(wsRow, colIndex, dateCellStyle, CType(cellValue, Date))
                    End If
                Else
                    If IsNumeric(cellValue) Then
                        wsCell = ExcelOutputManager.CreateCell(wsRow, colIndex, numericCellStyle, CType(cellValue, Double))
                    Else
                        wsCell = ExcelOutputManager.CreateCell(wsRow, colIndex, textCellStyle, TryCast(cellValue, String))
                    End If
                End If
            Next
        Next

        'total of last group
        If rWS.PhysicalNumberOfRows > 1 Then
            Try
                rWS.AddMergedRegion(New CellRangeAddress(startMergingRowNo, rWS.PhysicalNumberOfRows - 1, 0, 0))
            Catch ex As Exception
                Dim x = ""
            End Try


            wsRow = rWS.CreateRow(rWS.PhysicalNumberOfRows)
            ExcelOutputManager.CreateCell(wsRow, 0, textCellStyle, requestCategory & " Total")
            ExcelOutputManager.CreateCell(wsRow, 1, textCellStyle, String.Empty)
            ExcelOutputManager.CreateCell(wsRow, 2, totalCellStyle, groupTotal)
            rWS.AddMergedRegion(New CellRangeAddress(rWS.PhysicalNumberOfRows - 1, rWS.PhysicalNumberOfRows - 1, 0, 1))
        End If

        rWS.SetZoom(4, 5) '80%

        If AutoSizeColumn Then
            For Each dc As DataColumn In rDt.Columns
                rWS.AutoSizeColumn(dc.Ordinal)
            Next
        Else
            For Each dc As DataColumn In rDt.Columns
                Dim width As Integer
                width = (totalCharArr(dc.Ordinal) * MAXWIDTH) * 256
                width = IIf(width > 65535, 15000, width)

                Try
                    rWS.SetColumnWidth(dc.Ordinal, CInt(width))
                Catch ex As Exception

                End Try
            Next
        End If
    End Sub

    Private Function CreateWorkSheetFromDataTable(ByVal rWb As IWorkbook, ByVal rWorksheetName As String, ByVal rDt As DataTable, Optional ByVal blnTableCaption As Boolean = False) As ISheet
        Dim ws As ISheet = rWb.CreateSheet(rWorksheetName)
        AppendDataTablesToWorksheet(ws, rWorksheetName, rDt, blnTableCaption, False)
        Return ws
    End Function
    Public Sub AppendDataTablesToWorksheet(ByVal rWS As ISheet, ByVal rWorksheetName As String, ByVal rDt As DataTable, Optional ByVal blnTableCaption As Boolean = False, Optional ByVal blnAppend As Boolean = True)

        'summary
        Dim captionCellStyle As ICellStyle = ExcelOutputManager.CreateHeaderCellStyle(rWS.Workbook)
        Dim headerCellStyle As ICellStyle = ExcelOutputManager.CreateHeaderCellStyle(rWS.Workbook)
        Dim textCellStyleAlternate As ICellStyle = ExcelOutputManager.CreateTextCellStyle(rWS.Workbook)
        Dim numericCellStyleAlternate As ICellStyle = ExcelOutputManager.CreateNumericCellStyle(rWS.Workbook)
        Dim dateCellStyleAlternate As ICellStyle = ExcelOutputManager.CreateDateCellStyle(rWS.Workbook)
        Dim textCellStyle As ICellStyle = ExcelOutputManager.CreateTextCellStyle(rWS.Workbook)
        Dim numericCellStyle As ICellStyle = ExcelOutputManager.CreateNumericCellStyle(rWS.Workbook)
        Dim dateCellStyle As ICellStyle = ExcelOutputManager.CreateDateCellStyle(rWS.Workbook)

        If blnAppend Then
            If Not AutoSizeColumn And totalcharArr Is Nothing Then ReDim totalcharArr(rDt.Columns.Count)
        Else
            ReDim totalcharArr(rDt.Columns.Count)
        End If

        Dim iFontHeader As IFont = rWS.Workbook.CreateFont()
        iFontHeader.Color = IndexedColors.Black.Index
        iFontHeader.Boldweight = FontBoldWeight.Bold
        iFontHeader.FontName = "Arial"
        iFontHeader.FontHeightInPoints = 10

        Dim iFontRow As IFont = rWS.Workbook.CreateFont()
        iFontRow.Color = IndexedColors.Black.Index
        iFontRow.Boldweight = FontBoldWeight.Normal
        iFontRow.FontName = "Arial"
        iFontRow.FontHeightInPoints = 10

        captionCellStyle.FillForegroundColor = IndexedColors.White.Index
        captionCellStyle.FillPattern = FillPattern.SolidForeground

        headerCellStyle.FillForegroundColor = IndexedColors.LightTurquoise.Index
        headerCellStyle.FillPattern = FillPattern.SolidForeground
        headerCellStyle.SetFont(iFontHeader)
        SetCellBorder(headerCellStyle)

        textCellStyleAlternate.FillForegroundColor = IndexedColors.LightGreen.Index
        textCellStyleAlternate.FillPattern = FillPattern.SolidForeground
        textCellStyleAlternate.SetFont(iFontRow)
        SetCellBorder(textCellStyleAlternate)

        dateCellStyleAlternate.FillForegroundColor = IndexedColors.LightGreen.Index
        dateCellStyleAlternate.FillPattern = FillPattern.SolidForeground
        dateCellStyleAlternate.SetFont(iFontRow)
        SetCellBorder(dateCellStyleAlternate)

        numericCellStyleAlternate.FillForegroundColor = IndexedColors.LightGreen.Index
        numericCellStyleAlternate.FillPattern = FillPattern.SolidForeground
        numericCellStyleAlternate.SetFont(iFontRow)
        SetCellBorder(numericCellStyleAlternate)

        textCellStyle.FillForegroundColor = IndexedColors.White.Index
        textCellStyle.FillPattern = FillPattern.SolidForeground
        textCellStyle.SetFont(iFontRow)
        SetCellBorder(textCellStyle)

        dateCellStyle.FillForegroundColor = IndexedColors.White.Index
        dateCellStyle.FillPattern = FillPattern.SolidForeground
        dateCellStyle.SetFont(iFontRow)
        SetCellBorder(dateCellStyle)

        numericCellStyle.FillForegroundColor = IndexedColors.White.Index
        numericCellStyle.FillPattern = FillPattern.SolidForeground
        numericCellStyle.SetFont(iFontRow)
        SetCellBorder(numericCellStyle)

        Dim wsRow As IRow = Nothing

        'table caption
        If blnTableCaption Then
            wsRow = rWS.CreateRow(rWS.PhysicalNumberOfRows)
            ExcelOutputManager.CreateCell(wsRow, 0, captionCellStyle, TryCast(rDt.TableName, String))
            rWS.AddMergedRegion(New CellRangeAddress(rWS.PhysicalNumberOfRows - 1, rWS.PhysicalNumberOfRows - 1, 0, 2))
        End If

        Dim headerRow As IRow = rWS.CreateRow(rWS.PhysicalNumberOfRows)
        For Each dc As DataColumn In rDt.Columns
            ExcelOutputManager.CreateHeaderCell(headerRow, dc.Ordinal, headerCellStyle, dc)
            If Not AutoSizeColumn Then
                If totalcharArr(dc.Ordinal) < dc.ColumnName.Length Then
                    totalcharArr(dc.Ordinal) = dc.ColumnName.Length
                End If
            End If
        Next

        ' data rows
        'For Each dt As DataTable In rDt
        Dim isWhite As Boolean = True

        For Each dr As DataRow In rDt.Rows

            wsRow = rWS.CreateRow(rWS.PhysicalNumberOfRows)

            'check alternate row
            'If rDt.Rows.IndexOf(dr) > 0 And rDt.Rows.IndexOf(dr) Mod 2 = 1 Then
            '  isWhite = False
            'Else
            '  isWhite = True
            'End If

            For Each dc As DataColumn In rDt.Columns

                'If dictExcludeColumnNames.ContainsKey(dc.ColumnName) Then
                '  Continue For
                'End If
                If Not AutoSizeColumn Then
                    If totalcharArr(dc.Ordinal) < dr(dc.ColumnName).ToString().Trim.Length Then
                        totalcharArr(dc.Ordinal) = dr(dc.ColumnName).ToString().Trim.Length
                    End If
                End If

                Dim cellValue As Object = dr(dc.ColumnName)
                Dim wsCell As ICell = Nothing
                If dc.DataType Is GetType(Date) Then
                    If cellValue Is System.DBNull.Value Then
                        wsCell = ExcelOutputManager.CreateCell(wsRow, dc.Ordinal, IIf(isWhite, textCellStyle, textCellStyleAlternate), TryCast(cellValue, String))
                    Else
                        wsCell = ExcelOutputManager.CreateCell(wsRow, dc.Ordinal, IIf(isWhite, dateCellStyle, dateCellStyleAlternate), CType(cellValue, Date))
                    End If
                Else
                    If IsNumeric(cellValue) Then
                        wsCell = ExcelOutputManager.CreateCell(wsRow, dc.Ordinal, IIf(isWhite, numericCellStyle, numericCellStyleAlternate), CType(cellValue, Double))
                    Else
                        wsCell = ExcelOutputManager.CreateCell(wsRow, dc.Ordinal, IIf(isWhite, textCellStyle, textCellStyleAlternate), TryCast(cellValue, String))
                    End If
                End If
            Next
        Next
        'Next
        rWS.SetZoom(4, 5) '80%
        rWS.CreateRow(rWS.PhysicalNumberOfRows)

        If AutoSizeColumn Then
            For Each dc As DataColumn In rDt.Columns
                rWS.AutoSizeColumn(dc.Ordinal)
            Next
        Else

            For Each dc As DataColumn In rDt.Columns
                Dim width As Decimal = (totalcharArr(dc.Ordinal) * MAXWIDTH) * 256
                width = IIf(width > 65535, 15000, width)

                Try
                    rWS.SetColumnWidth(dc.Ordinal, CInt(width))
                Catch ex As Exception

                End Try

            Next



        End If

    End Sub



    Private Shared Sub SetCellBorder(ByRef rCellStyle As ICellStyle)
        ExcelOutputManager.SetupBorderedCellStyle(rCellStyle)
        rCellStyle.BottomBorderColor = IndexedColors.Black.Index
        rCellStyle.TopBorderColor = IndexedColors.Black.Index
        rCellStyle.LeftBorderColor = IndexedColors.Black.Index
        rCellStyle.RightBorderColor = IndexedColors.Black.Index
    End Sub
#End Region

End Class
