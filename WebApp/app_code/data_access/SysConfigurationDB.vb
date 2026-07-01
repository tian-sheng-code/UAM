Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Web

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

#End Region
End Class

