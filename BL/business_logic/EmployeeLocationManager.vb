Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class EmployeeLocationManager

#Region "Constructors"

    Private Sub New()
    End Sub

#End Region

#Region "Public Methods (EmployeeLocation)"

    Private Shared Function CacheSettingEmployeeLocation(ByVal rStrSection As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section set OrgStruct Cache Setting.                                         ---
        '-----------------------------------------------------------------------------------------

        Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

    End Function

    Public Shared Function GetEmployeeLocation(ByVal rStrLocationID As String,
                                            ByRef rObjMessage As MessageObject) As EmployeeLocation

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Item                                                       ---
        '-----------------------------------------------------------------------------------------

        Dim objEmployeeLocation As EmployeeLocation = Nothing

        Try

            rObjMessage = New MessageObject()
            objEmployeeLocation = EmployeeLocationDB.GetEmployeeLocation(GeneralManager.GetCurrentCompanyCode, rStrLocationID, rObjMessage)

            If objEmployeeLocation Is Nothing Then
                rObjMessage.MsgCode = "NoDataIsRetrieved"
            End If

            Return objEmployeeLocation

        Catch ex As Exception
            Return objEmployeeLocation
            Throw
        End Try

    End Function

    Public Shared Function GetLocationsByCountryGroup(ByVal rStrDescription As String, ByVal rStrCountry As String, ByRef rObjMessage As MessageObject) As List(Of EmployeeLocation)
        Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)

        Try

            rObjMessage = New MessageObject()
            lstItem = EmployeeLocationDB.GetLocationsByCountryGroup(rStrDescription, rStrCountry, rObjMessage)
            Return lstItem

        Catch ex As Exception
            Return lstItem
            Throw
        End Try

    End Function


    Public Shared Function GetEmployeeLocations(ByVal rStrLocationID As String, ByVal rStrDescription As String,
                                                ByVal rStrShortDescription As String, ByVal rStrLocationType As String,
                                                ByVal rStrParentLocation_Description As String, ByVal rStrIsActive As String,
                                                ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of EmployeeLocation)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)

    Try

      rObjMessage = New MessageObject()
      lstItem = EmployeeLocationDB.GetEmployeeLocations(GeneralManager.GetCurrentCompanyCode, rStrLocationID, rStrDescription, rStrShortDescription, rStrLocationType, rStrParentLocation_Description, rStrIsActive, rObjMessage, rStrSort)
      Return lstItem

    Catch ex As Exception
      Return lstItem
      Throw
    End Try

  End Function


    Public Shared Function GetEmployeeLocationList() As List(Of EmployeeLocation)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Item browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
        Dim objMessage As MessageObject
        Try

            objMessage = New MessageObject()
            lstItem = EmployeeLocationDB.GetEmployeeLocationList(GeneralManager.GetCurrentCompanyCode, objMessage)
            Return lstItem

        Catch ex As Exception
            Return lstItem
            Throw
        End Try

    End Function

    Public Shared Function GetEmployeeLocationList_byType(ByVal rStrType As String) As List(Of EmployeeLocation)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Item browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
        Dim objMessage As MessageObject
        Try

            objMessage = New MessageObject()
            lstItem = EmployeeLocationDB.GetEmployeeLocationList_byType(rStrType, objMessage)
            Return lstItem

        Catch ex As Exception
            Return lstItem
            Throw
        End Try

    End Function

    Public Shared Function GetEmployeeLocationList_ByEmpID(ByVal rStrEmployeeID As String, ByVal rStrSiteID As String) As List(Of EmployeeLocation)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Item browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
        Dim objOrgStruct As OrgStruct = Nothing
        Dim objMessage As MessageObject
        Try

            objMessage = New MessageObject()

            If (String.IsNullOrEmpty(rStrSiteID)) Then
                objOrgStruct = OrgStructDB.GetOrgStructByEmpID(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, GeneralManager.GetConnectionString, objMessage)

                If objOrgStruct IsNot Nothing Then
                    rStrSiteID = objOrgStruct.Parent_OrgStruct_Code
                End If
            End If


            lstItem = EmployeeLocationDB.GetEmployeeLocationList_BySiteID(rStrSiteID, rStrEmployeeID, objMessage)

            lstItem.RemoveAll(Function(lc) lc.Location_Type = "COUNTRY")

            Return lstItem

        Catch ex As Exception
            Return lstItem
            Throw
        End Try

    End Function

    Public Shared Function GetLocationTypeList() As List(Of EmployeeLocation)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
    Dim objMessage As MessageObject
    Try

      objMessage = New MessageObject()
      lstItem = EmployeeLocationDB.GetLocationTypeList(GeneralManager.GetCurrentCompanyCode, objMessage)
      Return lstItem

    Catch ex As Exception
      Return lstItem
      Throw
    End Try

  End Function


  Public Shared Function GetParentLocationList() As List(Of EmployeeLocation)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstItem As List(Of EmployeeLocation) = New List(Of EmployeeLocation)
    Dim objMessage As MessageObject
    Try

      objMessage = New MessageObject()
      lstItem = EmployeeLocationDB.GetParentLocationList(GeneralManager.GetCurrentCompanyCode, objMessage)
      Return lstItem

    Catch ex As Exception
      Return lstItem
      Throw
    End Try

  End Function


  Public Shared Function GetEmployeeLocationObjectProperty() As EmployeeLocation

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Employee property.               ---
    '-----------------------------------------------------------------------------------------

    Dim obj As EmployeeLocation = New EmployeeLocation()
    obj.Section_ID = "EMPLOYEELOCATION"

    Return obj

  End Function

#End Region


End Class
