Option Strict On

Partial Class DownloadExcel
  Inherits BasePage

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
    Dim strFileName As String = HttpUtility.UrlEncode(Request.QueryString("f"))
    Dim strContentType As String = "application/vnd.ms-excel"
   
    Dim objContents As Byte() = TryCast(Session(Request.QueryString("sessionID")), Byte())

    'Response.Clear()

    'Response.ContentType = "application/vnd.ms-excel"

    'Response.AddHeader("Content-Disposition", "attachment;filename=""User_List_" & Format(Date.Now, "ddMMYYYY_HHmmss") & ".xls""")

    'Response.OutputStream.Write(objContents, 0, objContents.Length)

    'Response.Flush()

    'Response.End()





    Dim strPop As String = String.Format("window.location='handler/Handler.ashx?id={0}&filename={1}&contenttype={2}&binarywrite=1&enc=0'", _
    Request.QueryString("sessionID"), strFileName, strContentType) & ";"
    ClientScript.RegisterStartupScript(Me.GetType, "Save", strPop, True)
  End Sub
End Class
