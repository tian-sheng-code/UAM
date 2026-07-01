Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class TelephoneNumberManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods"

  Private Shared Function CacheSettingTelephoneNumber(ByVal rStrSection As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set OrgStruct Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------

    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

  End Function

  Public Shared Function GetTelephoneNumberObjectProperty() As TelephoneNumber

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Employee property.               ---
    '-----------------------------------------------------------------------------------------

    Dim obj As TelephoneNumber = New TelephoneNumber()
    obj.Section_ID = "TELEPHONENUMBERHEAD"

    Return obj

  End Function

  Public Shared Function GetTelephoneNumber(ByVal rStrCode As String, _
                                            ByRef rObjMessage As MessageObject) As TelephoneNumber

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item                                                       ---
    '-----------------------------------------------------------------------------------------

    Dim objTelephoneNumber As TelephoneNumber = Nothing

    Try

      rObjMessage = New MessageObject()
      objTelephoneNumber = TelephoneNumberDB.GetTelephoneNumber(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)

      If objTelephoneNumber Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If

      Return objTelephoneNumber

    Catch ex As Exception
      Return objTelephoneNumber
      Throw
    End Try

  End Function

  Public Shared Function GetTelephoneNumbers(ByVal rStrExtNo As String, ByVal rStrDIDNo As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of TelephoneNumber)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstTelephoneNumber As List(Of TelephoneNumber) = New List(Of TelephoneNumber)

    Try

      rObjMessage = New MessageObject()
      lstTelephoneNumber = TelephoneNumberDB.GetTelephoneNumbers(GeneralManager.GetCurrentCompanyCode, rStrExtNo, rStrDIDNo, rStrStatus, rObjMessage, rStrSort)
      Return lstTelephoneNumber

    Catch ex As Exception
      Return lstTelephoneNumber
      Throw
    End Try

  End Function

  Public Shared Function GetTelephoneNumberList(ByVal rStrExtNo As String, ByVal rStrDIDNo As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet


    Dim dtsThis As DataSet = Nothing

    rObjMessage = New MessageObject()
    Try
      dtsThis = TelephoneNumberDB.GetTelephoneNumberList(GeneralManager.GetCurrentCompanyCode, rStrExtNo, rStrDIDNo, rStrStatus, rObjMessage, rStrSort)
      Return dtsThis
    Catch ex As SqlException
      Return dtsThis
      Throw
    End Try
  End Function


  Public Shared Function InsertUpdateTelephoneNumber(ByVal rObjTelephoneNumber As TelephoneNumber) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjTelephoneNumber.Created_By = GeneralManager.GetCurrentUserID
      rObjTelephoneNumber.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call TelephoneNumberDB.InsertUpdateTelephoneNumber(rObjTelephoneNumber, objMessage)

      CacheManager.RemoveCache(TelephoneNumberManager.CacheSettingTelephoneNumber(TelephoneNumberManager.GetTelephoneNumberObjectProperty().Section_ID))
      '--- release lock
      If (rObjTelephoneNumber.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjTelephoneNumber.Company_Code
        objLocking.Section_ID = rObjTelephoneNumber.Section_ID
        objLocking.Record_ID = rObjTelephoneNumber.Ext_No
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateTelephoneNumberStatus(ByVal rObjTelephoneNumber As TelephoneNumber, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjTelephoneNumber.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjTelephoneNumber.Created_By = GeneralManager.GetCurrentUserID
      rObjTelephoneNumber.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call TelephoneNumberDB.UpdateTelephoneNumberStatus(rObjTelephoneNumber, rStrConnString, objMessage)

      CacheManager.RemoveCache(TelephoneNumberManager.CacheSettingTelephoneNumber(TelephoneNumberManager.GetTelephoneNumberObjectProperty().Section_ID))
      '--- release lock
      If (rObjTelephoneNumber.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjTelephoneNumber.Company_Code
        objLocking.Section_ID = rObjTelephoneNumber.Section_ID
        objLocking.Record_ID = rObjTelephoneNumber.Ext_No
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, rStrConnString, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function UpdateTelephoneNumberStatus(ByVal rObjTelephoneNumber As TelephoneNumber) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------
     
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject() 
      objMessage = UpdateTelephoneNumberStatus(rObjTelephoneNumber, GeneralManager.GetConnectionString)
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteTelephoneNumber(ByVal rObjTelephoneNumber As TelephoneNumber) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call TelephoneNumberDB.DeleteTelephoneNumber(rObjTelephoneNumber, objMessage)
      CacheManager.RemoveCache(TelephoneNumberManager.CacheSettingTelephoneNumber(TelephoneNumberManager.GetTelephoneNumberObjectProperty().Section_ID))

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjTelephoneNumber.Company_Code
      objLocking.Section_ID = rObjTelephoneNumber.Section_ID
      objLocking.Record_ID = rObjTelephoneNumber.Ext_No
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetExtNoList(ByVal rStrCode As String, ByVal rStrStatusCode As String) As DataSet

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing
    Dim strStatus As String

    objMessage = New MessageObject()

    If rStrStatusCode = "" Then
      strStatus = "" 'GeneralManager.GetStatusActive

    Else
      strStatus = rStrStatusCode
    End If


    dtsThis = TelephoneNumberDB.GetExtNoList(GeneralManager.GetCurrentCompanyCode _
                                             , rStrCode _
                                             , strStatus _
                                             , objMessage)

    Return dtsThis

  End Function

#End Region
End Class
