Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Web
Imports System.Threading

Public Class SysConfigurationDB

#Region "Public Function"

    Public Shared Function GetSysConfigurations(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As Dictionary(Of String, String)
        Dim lst As Dictionary(Of String, String) = New Dictionary(Of String, String)
        Dim sqlCmd As SqlCommand = New SqlCommand()
        Dim sqlReader As SqlDataReader
        Dim sqlConn As SqlConnection = New SqlConnection(GeneralManager.GetConnectionString)
        Try
            sqlConn.Open()
            sqlCmd.Connection = sqlConn
            sqlCmd.CommandText = "SELECT Code,Value from SYS_Configuration Where Company_Code = @company_code"
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlReader = sqlCmd.ExecuteReader()

            While sqlReader.Read()
                lst.Add(sqlReader.GetValue(0), sqlReader.GetValue(1))
            End While

        Catch ex As Exception
            If rObjMessage Is Nothing Then rObjMessage = New MessageObject()
            rObjMessage.MsgCode = "GetSysConfigurations"
            rObjMessage.MsgType = "E"
        Finally
            sqlConn.Close()
        End Try

        Return lst
    End Function




    Public Shared Function GetSysConfigurations(ByVal rStrConnString As String, ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As Dictionary(Of String, String)
    Dim lst As Dictionary(Of String, String) = New Dictionary(Of String, String)
    Dim sqlCmd As SqlCommand = New SqlCommand()
    Dim sqlReader As SqlDataReader
    Dim sqlConn As SqlConnection = New SqlConnection(rStrConnString)
    Try
      sqlConn.Open()
      sqlCmd.Connection = sqlConn
      sqlCmd.CommandText = "SELECT Code,Value from SYS_Configuration Where Company_Code = @company_code"
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlReader = sqlCmd.ExecuteReader()

      While sqlReader.Read()
        lst.Add(sqlReader.GetValue(0), sqlReader.GetValue(1))
      End While

    Catch ex As Exception
      If rObjMessage Is Nothing Then rObjMessage = New MessageObject()
      rObjMessage.MsgCode = "GetSysConfigurations"
      rObjMessage.MsgType = "E"
    Finally
      sqlConn.Close()
    End Try

    Return lst
  End Function

  Public Shared Sub SetSysConfigurations(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByVal rStrValue As String, ByRef rObjMessage As MessageObject)
    Dim sqlCmd As SqlCommand = New SqlCommand()
    Dim sqlConn As SqlConnection = New SqlConnection(GeneralManager.GetConnectionString)
    Try
      sqlConn.Open()
      sqlCmd.Connection = sqlConn
      sqlCmd.CommandText = "UPDATE SYS_Configuration SET Value = @Value Where Company_Code = @company_code AND Code = @Code"
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@Code", rStrCode)
      sqlCmd.Parameters.AddWithValue("@Value", rStrValue)
      sqlCmd.ExecuteNonQuery()

    Catch ex As Exception
      If rObjMessage Is Nothing Then rObjMessage = New MessageObject()
      rObjMessage.MsgCode = "SetSysConfigurations"
      rObjMessage.MsgType = "E"
    Finally
      sqlConn.Close()
    End Try

  End Sub

    Public Shared Function GetWebServiceClient(ByRef rObjMessage As MessageObject) As List(Of String)
        Dim lst As List(Of String) = New List(Of String)
        Dim sqlCmd As SqlCommand = New SqlCommand()
        Dim sqlReader As SqlDataReader
        Dim sqlConn As SqlConnection = New SqlConnection(GeneralManager.GetConnectionString)
        Try
            sqlConn.Open()
            sqlCmd.Connection = sqlConn
            sqlCmd.CommandText = "SELECT distinct HostName from WebServiceClient "

            sqlReader = sqlCmd.ExecuteReader()

            While sqlReader.Read()
                lst.Add(sqlReader.GetValue(0))
            End While

        Catch ex As Exception
            If rObjMessage Is Nothing Then rObjMessage = New MessageObject()
            rObjMessage.MsgCode = "GetWebServiceClient"
            rObjMessage.MsgType = "E"
        Finally
            sqlConn.Close()
        End Try

        Return lst
    End Function

    Public Shared Sub ServerConn_RetryAttempt(ByVal attempt As Integer)

        Dim maxAttempt As Integer = 2
        For i As Integer = maxAttempt To 0 Step -1

            Try
                Using sqlConn As SqlConnection = New SqlConnection(GeneralManager.GetConnectionString)
                    sqlConn.Open()
                End Using

            Catch ex As Exception
                Thread.Sleep(300000)
            End Try


        Next


    End Sub

#End Region
End Class

