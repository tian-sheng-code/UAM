
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.HtmlControls

Public Class CustomGridPager
  Private Const DEFAULT_MAX_VISIBLE As Integer = 0
  Private Const DEFAULT_COUNTER_TEXT As String = "Page"
  Private Const DEFAULT_TOTAL_TEXT As String = "of"

  Protected m_maxVisiblePageNumbers As Integer
  Protected m_pageCounterText As String
  Protected m_pageCounterTotalText As String
  Protected m_theGrid As GridView

  Public Sub New(TheGrid As GridView)
    ' Default Constructor		
    m_maxVisiblePageNumbers = DEFAULT_MAX_VISIBLE
    m_pageCounterText = DEFAULT_COUNTER_TEXT
    m_pageCounterTotalText = DEFAULT_TOTAL_TEXT
    m_theGrid = TheGrid
  End Sub

  Public Sub New(ByVal TheGrid As GridView, MaxVisible As Integer, CounterText As String, TotalText As String)
    ' Parameterized constructor
    m_maxVisiblePageNumbers = MaxVisible
    m_pageCounterText = CounterText
    m_pageCounterTotalText = TotalText
    m_theGrid = TheGrid
  End Sub

  Public Property MaxVisiblePageNumbers() As Integer
    Get
      Return m_maxVisiblePageNumbers
    End Get
    Set(value As Integer)
      m_maxVisiblePageNumbers = value
    End Set
  End Property

  Public Property PageCounterText() As String
    Get
      Return m_pageCounterText
    End Get
    Set(value As String)
      m_pageCounterText = value
    End Set
  End Property

  Public Property PageCounterTotalText() As String
    Get
      Return m_pageCounterTotalText
    End Get
    Set(value As String)
      m_pageCounterTotalText = value
    End Set
  End Property

  Public ReadOnly Property TheGrid() As GridView
    Get
      Return m_theGrid
    End Get
  End Property

  Public Sub CreateCustomPager(ByVal objPagerRow As GridViewRow)
    If objPagerRow Is Nothing Then Exit Sub

    Dim pagerInnerTable As HtmlTable = objPagerRow.FindControl("pagerInnerTable")

    If pagerInnerTable Is Nothing Then Exit Sub

    Dim pageCount As Integer = TheGrid.PageCount
    Dim pageIndex As Integer = TheGrid.PageIndex
    Dim pageIndexGroup As Integer = Math.Floor(pageIndex / MaxVisiblePageNumbers)

    'calculate first and last visible page index
    Dim firstPageIndex As Integer = pageIndexGroup * MaxVisiblePageNumbers
    Dim lastPageIndex As Integer = Math.Min((firstPageIndex + MaxVisiblePageNumbers) - 1, pageCount - 1)

    If pageIndexGroup > 0 Then
      AddCell(pagerInnerTable, "<<", 0, False)
      AddCell(pagerInnerTable, "<", firstPageIndex - 1, False)
    End If

    For i = firstPageIndex To lastPageIndex
      AddCell(pagerInnerTable, (i + 1).ToString(), i, pageIndex = i)
    Next

    If lastPageIndex < pageCount - 1 Then
      AddCell(pagerInnerTable, ">", lastPageIndex + 1, False)
      AddCell(pagerInnerTable, ">>", pageCount - 1, False)
    End If

    'show counter
    Dim pageCounter As Label = pagerInnerTable.FindControl("lblPageCounter")
    pageCounter.Text = PageCounterText & "&nbsp;" & (m_theGrid.PageIndex + 1).ToString() & "&nbsp;" & PageCounterTotalText & "&nbsp;" & pageCount.ToString() & "&nbsp"

  End Sub

  Private Sub AddCell(ByVal rInnerTable As HtmlTable, ByVal rStrText As String, ByVal rIntPageIdx As Integer, ByVal rBlnCurrentPage As Boolean)
    Dim cell As HtmlTableCell = New HtmlTableCell()
    Dim lnk As LinkButton = New LinkButton()
    lnk.Text = rStrText
    lnk.CommandName = "Page"
    lnk.CommandArgument = (rIntPageIdx + 1).ToString()
    lnk.CssClass = "pagerLink" & IIf(rBlnCurrentPage, " currentPage", "")
    cell.Controls.Add(lnk)
    rInnerTable.Rows(0).Cells.Add(cell)
  End Sub

End Class
