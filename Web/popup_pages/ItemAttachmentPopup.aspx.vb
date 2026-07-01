
Public Class ItemAttachmentPopupPage
  Inherits BasePage

  Dim strMethod As String = ""  
  Dim strItemCode As String = "" 
  Dim strViewMode As String = "" 
 

  Public Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    strMethod = Request.Params("method") 
    strItemCode = Request.Params("cd")  

    If strMethod = "download" Then
      DownloadFile()
    ElseIf strMethod = "delete" Then
      DeleteFile()
    End If

    btnSave.Attributes.Add("onClick", "this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnSave, Nothing) + "; document.getElementById('" & btnSave.ClientID & "').disabled = true; document.getElementById('" & btnSave.ClientID & "').className='cssButtonDisabled';")
  End Sub

  Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim obj As Item = New Item 
    obj.File_Content = fileUpload.FileBytes()
    obj.File_Name = fileUpload.FileName
    obj.Content_Type = "application/unknown"
    obj.Code = strItemCode
    Dim objMessage As MessageObject = ItemManager.InsertUpdateItemAttachment(obj, GeneralManager.GetConnectionString)
    If objMessage.MsgCode = "" Then
      Dim strClose As String = CloseWindowAndRefreshParent() & vbCrLf
      ClientScript.RegisterStartupScript(Me.GetType, "", strClose)
    End If
  End Sub

  Public Shared Function CloseWindowAndRefreshParent() As String
    Dim strBuffer As StringBuilder = New StringBuilder()
    strBuffer.Append(" <script language='javascript'> ")
    strBuffer.Append("  window.onunload = refreshParent;")
    strBuffer.Append("  function refreshParent() {var loc = window.opener.location;window.opener.location = loc;}")
    strBuffer.Append("  window.close();</script>")

    Return strBuffer.ToString()
  End Function


  Public Shared Function GenerateFileAttachmentUrl(ByVal Obj As Item) As String
    If Obj Is Nothing Then Return ""
    If Obj.File_Name = "" Then Return ""
    Dim strBuffer As StringBuilder = New StringBuilder()
    strBuffer.Append("<img src='images/icons/iconAttach.png' title='" & Obj.File_Name.Replace("'", "`") & "'  border=0 align=top>&nbsp;")
    strBuffer.Append("<a href='#' title='" & Obj.File_Name.Replace("'", "`") & "' class='link' onclick=""return window.open('popup_pages/ItemAttachmentPopup.aspx?")
    strBuffer.Append("cd=" & Obj.Code & "&method=download','Item Attachment','350,250,scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no,left=100px,top=100px');"">")
    strBuffer.Append(Obj.File_Name.Replace("'", "`") & "</a>&nbsp; ")

    Return strBuffer.ToString()
  End Function

  Public Sub DownloadFile()
    Dim obj As Item = Nothing
    Dim objMessage As MessageObject = New MessageObject
    If strItemCode <> "" Then
      obj = ItemManager.GetItemAttachment(strItemCode, objMessage)
      If obj Is Nothing Then Exit Sub
      If obj.File_Content Is Nothing Then
        Dim objAtt As Item = ItemManager.GetItemAttachment(obj.Code, Nothing)
        obj.File_Content = objAtt.File_Content
      End If
      Response.Clear()
      Response.ContentType = "application/unknown"
      Response.Headers.Add("content-disposition", "attachment;filename=""" & obj.File_Name & """")
      Response.BinaryWrite(obj.File_Content)
      Response.End()
    End If
  End Sub


  Public Sub DeleteFile()
    Dim objMessage As MessageObject = ItemManager.DeleteItemAttachment(strItemCode, GeneralManager.GetConnectionString)
    If objMessage.MsgCode = "" Then
      Dim strClose As String = CloseWindowAndRefreshParent() & vbCrLf
      ClientScript.RegisterStartupScript(Me.GetType, "", strClose)
    End If
  End Sub


End Class