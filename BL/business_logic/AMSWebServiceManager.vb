Imports AMSWebService
Public Class AMSWebServiceManager

#Region "Public Methods (AMS Web Services)"
  Public Shared Function GetAssetList(ByVal rStrSearch As String, ByVal rStrCategoryCode As String, ByRef rObjMessage As MessageObject) As DataTable

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Asset list.                                                ---
    '-----------------------------------------------------------------------------------------
    Dim dt As New DataTable
    Try

      rObjMessage = New MessageObject()

      Dim client As New AMSWebService.AMSWebService
      dt = client.GetAssetList(rStrSearch, rStrCategoryCode)

      Return dt

    Catch ex As Exception
      rObjMessage.MsgCode = "GetAssetList"
      rObjMessage.MsgType = "E"
      Return dt
    End Try

  End Function
  Public Shared Function DeployAsset(ByVal rStrCardType As String, ByVal rObjEmp As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section update location and employee info when the asset is handover.    ---
    '-----------------------------------------------------------------------------------------
    Dim objMessage As New MessageObject

    Try

      Dim client As New AMSWebService.AMSWebService
            Dim ds As DataSet = Nothing

            If rStrCardType = GeneralManager.GetBuildingAccessCardCode Then
        ds = client.DeployAsset(rObjEmp.BuildingCard_AssetID, GeneralManager.GetAMSApplicationCode, rObjEmp.Location_Code, rObjEmp.Employee_ID, rObjEmp.Employee_Name)
      ElseIf rStrCardType = GeneralManager.GetEmployeeCardCode Then
        ds = client.DeployAsset(rObjEmp.EmployeeCard_AssetID, GeneralManager.GetAMSApplicationCode, rObjEmp.Location_Code, rObjEmp.Employee_ID, rObjEmp.Employee_Name)
      End If

      If ds.Tables.Contains("Result") Then
        objMessage = RetrieveResult(ds.Tables(0))
      End If

      'insert history
      If objMessage.MsgCode = "" Then
        ItemAssignmentHistoryManager.InsertUpdateHistory(rObjEmp, rStrCardType, GeneralManager.GetHandoverItemDetailStatusIssued)
      End If

      Return objMessage

    Catch ex As Exception
      objMessage.MsgCode = "UpdatingDeployAsset"
      objMessage.MsgType = "E"
      Return objMessage
    End Try

  End Function
    Public Shared Function ReturnAsset(ByVal rStrCardType As String, ByVal rObjEmp As Employee) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section update the asset when return.                                   ---
        '-----------------------------------------------------------------------------------------
        Dim objMessage As New MessageObject

        Try

            Dim client As New AMSWebService.AMSWebService
            Dim ds As DataSet = Nothing
            If rStrCardType = GeneralManager.GetBuildingAccessCardCode Then
                ds = client.ReturnAsset(rObjEmp.BuildingCard_AssetID, GeneralManager.GetAMSApplicationCode)
            ElseIf rStrCardType = GeneralManager.GetEmployeeCardCode Then
                ds = client.ReturnAsset(rObjEmp.EmployeeCard_AssetID, GeneralManager.GetAMSApplicationCode)
            End If

            If ds.Tables.Contains("Result") Then
                objMessage = RetrieveResult(ds.Tables(0))
            End If

            'insert history
            If objMessage.MsgCode = "" Then
                ItemAssignmentHistoryManager.InsertUpdateHistory(rObjEmp, rStrCardType, GeneralManager.GetHandoverItemDetailStatusReturned)
            End If

            Return objMessage

        Catch ex As Exception
            objMessage.MsgCode = "UpdatingReturnAsset"
            objMessage.MsgType = "E"
            Return objMessage
        End Try

    End Function

    Public Shared Function GetCompanyList(ByRef rObjMessage As MessageObject) As DataTable

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Asset list.                                                ---
        '-----------------------------------------------------------------------------------------
        Dim dt As New DataTable
        Try

            rObjMessage = New MessageObject()

            Dim client As New AMSWebService.AMSWebService
            dt = client.GetCompanyList()

            Return dt

        Catch ex As Exception
            rObjMessage.MsgCode = "GetCompanyList"
            rObjMessage.MsgType = "E"
            Return dt
        End Try

    End Function

#End Region

#Region "Private Methods"
    Private Shared Function RetrieveResult(ByVal dtResult As DataTable) As MessageObject
    Dim objMessage As New MessageObject
    If dtResult.Rows.Count > 0 Then
      If dtResult.Rows(0)("Error_Code") IsNot DBNull.Value Then
        If dtResult.Rows(0)("Error_Code") <> "NONE" Then
          objMessage.MsgCode = dtResult.Rows(0)("Error_Code")
        End If
      End If
      If dtResult.Rows(0)("Error_Message") IsNot DBNull.Value Then
        objMessage.MsgType = dtResult.Rows(0)("Error_Message")
      End If
    End If
    Return objMessage

  End Function
#End Region
End Class
