Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Net

Public Class EmailManager


#Region "Public Methods (Email History)"
  Public Shared Function GetEmailHistoryList(ByVal rStrTransType As String, _
                             ByVal rStrTransNo As String, ByVal rStrEmailSubject As String, _
                             ByVal rStrDateFrom As String, ByVal rStrDateTo As String, _
                             ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet
    Try

      rObjMessage = New MessageObject()
      Dim objDs As DataSet = EmailDB.GetEmailHistoryList(GeneralManager.GetCurrentCompanyCode(), rStrTransType, _
                             rStrTransNo, rStrEmailSubject, _
                             rStrDateFrom, rStrDateTo, _
                             rObjMessage, rStrSort)
      Return objDs

    Catch ex As Exception
      Return Nothing
    End Try
  End Function

  Public Shared Function GetEmailHistory(ByVal rStrEmailLogSysNo As String, _
                             ByRef rObjMessage As MessageObject) As Email
    Try
      Dim objEmail As Email = New Email
      rObjMessage = New MessageObject()
      objEmail = EmailDB.GetEmailHistory(GeneralManager.GetCurrentCompanyCode(), rStrEmailLogSysNo, _
                             rObjMessage)
      Return objEmail

    Catch ex As Exception
      Return Nothing
    End Try
  End Function
#End Region
End Class
