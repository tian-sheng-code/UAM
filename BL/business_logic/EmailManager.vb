Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Net
Imports NPOI.SS.UserModel
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Net.Mail

Public Class EmailManager


#Region "Public Methods (Email History)"
    Public Shared Function GetEmailHistoryList(ByVal rStrTransType As String,
                               ByVal rStrTransNo As String, ByVal rStrEmailSubject As String,
                               ByVal rStrDateFrom As String, ByVal rStrDateTo As String,
                               ByVal rBlnUnsent As Boolean,
                               ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet
        Try

            rObjMessage = New MessageObject()
            Dim objDs As DataSet = EmailDB.GetEmailHistoryList(GeneralManager.GetCurrentCompanyCode(), rStrTransType,
                                   rStrTransNo, rStrEmailSubject,
                                   rStrDateFrom, rStrDateTo, rBlnUnsent,
                                   rObjMessage, rStrSort)
            Return objDs

        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Shared Function GetEmailHistory(ByVal rStrEmailLogSysNo As String, ByRef rObjMessage As MessageObject) As Email
        Try
            Dim objEmail As Email = New Email
            rObjMessage = New MessageObject()
            objEmail = EmailDB.GetEmailHistory(GeneralManager.GetCurrentCompanyCode(), rStrEmailLogSysNo, rObjMessage)
            Return objEmail

        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Shared Function ReSendEmailbySysNo(ByVal rStrEmailLogSysNo As String, ByVal getNewAttachment As Boolean, ByRef rObjMessage As MessageObject) As Boolean


        Dim objEmailHistory = EmailDB.GetEmailHistoryByEmailLogSysNo(rStrEmailLogSysNo, rObjMessage)


        If Not (objEmailHistory Is Nothing) Then
            rObjMessage = GeneralManager.ReSendEmailFromHistory(GeneralManager.GetEmailAddress, rStrEmailLogSysNo, objEmailHistory, getNewAttachment, "")
        End If

        Return True
    End Function

    Public Shared Function GetLastEmailHistory(ByVal rStrTransSysNo As String, ByVal lstRecipient As List(Of String), ByRef rObjMessage As MessageObject) As Email
        Try
            Dim objEmail As Email = Nothing
            rObjMessage = New MessageObject()
            objEmail = EmailDB.GetLastEmailHistory(GeneralManager.GetCurrentCompanyCode(), rStrTransSysNo, lstRecipient, rObjMessage)
            Return objEmail

        Catch ex As Exception
            Return Nothing
        End Try
    End Function

#End Region

End Class
