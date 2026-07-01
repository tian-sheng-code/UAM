Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction


Public Class ItemProviderReviewManager

  Public Shared Function CheckReviewItemRequired(ByVal rStrItemProviderCode As String, ByVal rStrRequestSysNo As String) As Boolean

    Dim blnRequired As Boolean = False
    Dim strRequired As String = ""
    Dim ObjMessage As MessageObject

    Try

      ObjMessage = New MessageObject()
      strRequired = ItemProviderReviewDB.CheckReviewItemRequired(GeneralManager.GetCurrentCompanyCode, rStrItemProviderCode, rStrRequestSysNo, ObjMessage)

      If strRequired = GeneralManager.GetYesCode Then
        blnRequired = True
      End If

      Return blnRequired

    Catch ex As Exception
      Return blnRequired
      Throw
    End Try

  End Function

  Public Shared Function GetItemProviderReviewList(ByVal rStrEmployeeName As String, _
                                              ByVal rStrEmployeeID As String, _
                                              ByVal rStrReportingToName As String, _
                                              ByVal rStrRequestRefNo As String, _
                                              ByVal rStrItemProvider As String, _
                                              ByVal rStrReviewStatus As String, _
                                              ByVal rStrUserID As String, _
                                              ByVal rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RequestItem)


    Dim ObjRequestItem As RequestItem = New RequestItem
    Dim lstRequestItems As List(Of RequestItem) = Nothing
    Try
      ObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
      ObjRequestItem.Employee_Name = rStrEmployeeName
      ObjRequestItem.Employee_ID = rStrEmployeeID
      ObjRequestItem.ReportingTo_Name = rStrReportingToName
      ObjRequestItem.Request_RefNo = rStrRequestRefNo
      ObjRequestItem.Provider_Code = rStrItemProvider
      ObjRequestItem.Provider_Review_Status = rStrReviewStatus

      lstRequestItems = ItemProviderReviewDB.GetItemProviderReviewList(ObjRequestItem, rStrUserID, rStrSort, rObjMessage)

      Return lstRequestItems

    Catch ex As Exception
      Return lstRequestItems
      Throw
    End Try

  End Function

  Public Shared Function GetItemProviderList(ByVal rStrRequestSysNo As String, ByVal rStrCultureCode As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)


    Dim ObjRequestItem As RequestItem = New RequestItem
    Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
    Try


      lstRequestItems = ItemProviderReviewDB.GetItemProviderList(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrCultureCode, rObjMessage)

      Return lstRequestItems

    Catch ex As Exception
      Return lstRequestItems
      Throw
    End Try

  End Function

  Public Shared Function SendEmailItemReviewToItemProvider(ByVal rObjRequestItemRemark As RequestItem, ByVal rStrEmpID As String, ByVal rStrEmpName As String, Optional ByVal rStrEmailPrefix As String = "") As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs send item approval email to Item Provider                        ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim lstUser As List(Of User)
    Dim strEmailFrom As String
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailCC As String = ""
    Dim strApproverName As String = ""
    Dim strDomainURL As String = ""
    Dim strEmpID As String = ""
    Dim strRequestRefNo As String = ""
    Dim strItemProviderCode As String = ""
    Dim objRequestItem As RequestItem = New RequestItem
    Dim strUserGroupID As String = ""
    'Dim i As Integer
    Dim objMaster As Master = Nothing
    Dim strCreatedBy As String = ""
    Dim strSpvID As String = ""
    Dim strHODID As String = ""
    Dim objUser As User
    Try
      objMessage = New MessageObject()

      '--- Get the subject 
      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemReviewSubject")
      '--- Get the content of the Email template.
      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemReviewMessage")

      ' Dim objRequester As Employee = EmployeeManager.GetEmployee(RequestItemManager.GetRequestItem(rObjRequestItemRemark.Request_SysNo, objMessage).Created_By, objMessage)

      strEmailFrom = GeneralManager.GetEmailAddress

      objRequestItem = RequestItemManager.GetRequestItem(rObjRequestItemRemark.Request_SysNo, objMessage)
      Dim objUserRequest As User = UserManager.GetUser(objRequestItem.Created_By, objMessage)
      If objRequestItem IsNot Nothing Then
        strRequestRefNo = objRequestItem.Request_RefNo
        strCreatedBy = objRequestItem.Created_By
        Dim objEmpHODChecking As Employee = EmployeeManager.GetEmployee(objRequestItem.Employee_ID, objMessage)
        strHODID = objEmpHODChecking.HOD_ID
        strSpvID = objEmpHODChecking.ReportingTo_ID
      End If

      If rObjRequestItemRemark.Provider_Code = GeneralManager.GetItemProviderITCode Then
        strItemProviderCode = GeneralManager.GetItemProviderITCode
        strUserGroupID = GeneralManager.GetGroupItemReviewerIT
        objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderITCode, "SYSITEMPROVIDER", objMessage)
      ElseIf rObjRequestItemRemark.Provider_Code = GeneralManager.GetItemProviderHRCode Then
        strItemProviderCode = GeneralManager.GetItemProviderHRCode
        strUserGroupID = GeneralManager.GetGroupItemReviewerHR
        objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderHRCode, "SYSITEMPROVIDER", objMessage)
      ElseIf rObjRequestItemRemark.Provider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode Then
        strItemProviderCode = GeneralManager.GetItemProviderCorporateSecretaryCode
        strUserGroupID = GeneralManager.GetGroupItemReviewerCS
        objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderCorporateSecretaryCode, "SYSITEMPROVIDER", objMessage)
      End If

      '--- Get the recepient
      strEmailRecepient = ""

      'lstUser = UserManager.GetUsersByItemProvider(strItemProviderCode, objMessage, "", GeneralManager.GetStatusActive)
      'For i = 0 To lstUser.Count - 1
      '  If strEmailRecepient = "" Then
      '    strEmailRecepient = lstUser(i).Email
      '  Else
      '    strEmailRecepient = strEmailRecepient & ";" & lstUser(i).Email
      '  End If
      'Next

      lstUser = UserManager.GetUsersByUserGroup(strUserGroupID, objMessage, "", GeneralManager.GetStatusActive)
      strEmailRecepient = String.Join(";", (From obj In lstUser Select obj.Email.Trim).ToList())

      '--- Get CC
      strEmailCC = ""

      If strCreatedBy <> "" Then
        objUser = UserManager.GetUser(strCreatedBy, objMessage)
        If objUser IsNot Nothing Then strEmailCC = objUser.Email
        'If strCreatedBy = strHODID Then
        If strCreatedBy <> strSpvID Then
          objUser = UserManager.GetUser(strSpvID, objMessage)
          If objUser IsNot Nothing Then strEmailCC = strEmailCC & ";" & objUser.Email
        End If
      End If


      strDomainURL = GeneralManager.GetAbsoluteUrl("~/ReviewList.aspx")

      'Replace the following with actual values
      strEmailSubject = strEmailSubject.Replace("<UserID>", rStrEmpID)
      strEmailSubject = strEmailSubject.Replace("<UserName>", rStrEmpName)


      strEmailMessage = strEmailMessage.Replace("<Reviewer>", "Item Reviewer " & objMaster.Description)
      strEmailMessage = strEmailMessage.Replace("<UserID>", rStrEmpID)
      strEmailMessage = strEmailMessage.Replace("<UserName>", rStrEmpName)
      strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
      strEmailMessage = strEmailMessage.Replace("<RequesterName>", objUserRequest.User_Name)
      strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", objRequestItem.Request_Category, GeneralManager.GetENLanguage))
      strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", objRequestItem.Request_Category))
      strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

      'fransisca
      Dim objApproval As Approval = Nothing
      objApproval = ApprovalManager.GetRequestForm(rObjRequestItemRemark.Request_SysNo, objMessage)
      If objApproval IsNot Nothing Then
        objMessage = GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", _
                                                            strEmailCC, strEmailSubject, strEmailMessage, _
                                                            objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type, _
                                                            GeneralManager.GetTransTypeRequest, strRequestRefNo, rStrEmailPrefix)
      Else
        objMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", _
                                              strEmailCC, strEmailSubject, strEmailMessage, _
                                              GeneralManager.GetTransTypeRequest, strRequestRefNo, rStrEmailPrefix)
      End If

      Return objMessage
    Catch ex As Exception
      objMessage.MsgCode = "SendingEmail"
      objMessage.MsgType = "E"
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SendEmailItemReviewRejectedToRequester(ByVal rStrRequestSysNo As String, ByVal rStrEmpID As String, ByVal rStrEmpName As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs send item approval email to Item Provider                        ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim objUser As User
    Dim strEmailFrom As String
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailCC As String = ""
    Dim strApproverName As String = ""
    Dim strDomainURL As String = ""
    Dim strEmpID As String = ""
    Dim strSpvID As String = ""
    Dim strRequestRefNo As String = ""
    Dim strItemProviderCode As String = ""
    Dim objRequestItem As RequestItem = New RequestItem

    Dim lstReviewResultReviewed As List(Of RequestItem) = New List(Of RequestItem)
    Try
      objMessage = New MessageObject()

      '--- Get the subject 
      lstReviewResultReviewed = ItemProviderReviewManager.GetItemProviderList(rStrRequestSysNo, GeneralManager.GetCultureCode, objMessage)
      Dim strItemRequestType As String = ""
      Dim strReviewedList As String = ""
      Dim strReviewedList2 As String = ""
      Dim strRejectedList As String = ""
      Dim strRejectedList2 As String = ""
      For Each objReviewResultReviewed In lstReviewResultReviewed
        If strItemRequestType = "" Then
          strItemRequestType = objReviewResultReviewed.ItemProvider_Desc
        Else
          strItemRequestType = "/" & objReviewResultReviewed.ItemProvider_Desc
        End If

        If objReviewResultReviewed.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed Then
          strReviewedList = strReviewedList & GeneralManager.GetGlobalResourceObject("Message", "ItemProviderReviewedMessage", GeneralManager.GetENLanguage)
          strReviewedList = strReviewedList.Replace("<ItemProviderType>", objReviewResultReviewed.ItemProvider_Desc)
          strReviewedList = strReviewedList.Replace("<ActionBy>", objReviewResultReviewed.Provider_Review_By_Name)
          strReviewedList2 = strReviewedList2 & GeneralManager.GetGlobalResourceObject("Message", "ItemProviderReviewedMessage")
          strReviewedList2 = strReviewedList2.Replace("<ItemProviderType>", objReviewResultReviewed.ItemProvider_Desc)
          strReviewedList2 = strReviewedList2.Replace("<ActionBy>", objReviewResultReviewed.Provider_Review_By_Name)

        ElseIf objReviewResultReviewed.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReject Then
          strRejectedList = strRejectedList & GeneralManager.GetGlobalResourceObject("Message", "ItemProviderRejectedMessage", GeneralManager.GetENLanguage)
          strRejectedList = strRejectedList.Replace("<ItemProviderType>", objReviewResultReviewed.ItemProvider_Desc)
          strRejectedList = strRejectedList.Replace("<ActionBy>", objReviewResultReviewed.Provider_Review_By_Name)
          strRejectedList2 = strRejectedList2 & GeneralManager.GetGlobalResourceObject("Message", "ItemProviderRejectedMessage")
          strRejectedList2 = strRejectedList2.Replace("<ItemProviderType>", objReviewResultReviewed.ItemProvider_Desc)
          strRejectedList2 = strRejectedList2.Replace("<ActionBy>", objReviewResultReviewed.Provider_Review_By_Name)
        End If

      Next
      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemReviewRejectedSubject")
      '--- Get the content of the Email template.
      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemReviewRejectedMessage")

      Dim objRequester As Employee = EmployeeManager.GetEmployee(RequestItemManager.GetRequestItem(rStrRequestSysNo, objMessage).Created_By, objMessage)

      strEmailFrom = GeneralManager.GetEmailAddress

      objRequestItem = RequestItemManager.GetRequestItem(rStrRequestSysNo, objMessage)
      If objRequestItem IsNot Nothing Then
        strRequestRefNo = objRequestItem.Request_RefNo
        strSpvID = objRequestItem.Created_By
      End If


      '--- Get the recepient
      strEmailRecepient = ""

      objUser = UserManager.GetUser(strSpvID, objMessage)
      strEmailRecepient = objUser.Email



      strDomainURL = GeneralManager.GetAbsoluteUrl("~/RequestItemEntry.aspx") & "?id=" & rStrRequestSysNo & "&eid=" & rStrEmpID

      'Replace the following with actual values
      strEmailSubject = strEmailSubject.Replace("<UserID>", rStrEmpID)
      strEmailSubject = strEmailSubject.Replace("<UserName>", rStrEmpName)


      strEmailMessage = strEmailMessage.Replace("<Creator>", objUser.User_Name)
      strEmailMessage = strEmailMessage.Replace("<Approver>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "ItemProvider", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "ItemProvider", GeneralManager.GetCultureCode)))
      strEmailMessage = strEmailMessage.Replace("<UserID>", rStrEmpID)
      strEmailMessage = strEmailMessage.Replace("<UserName>", rStrEmpName)
      strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
      strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", objRequestItem.Request_Category, GeneralManager.GetENLanguage))
      strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", objRequestItem.Request_Category))
      strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequester.Employee_Name)
      If lstReviewResultReviewed.Count > 1 Then
        strEmailMessage = strEmailMessage.Replace("<WholeRejectedMessage>", GeneralManager.GetGlobalResourceObject("Message", "WholeRejectedMessage", GeneralManager.GetENLanguage))
        strEmailMessage = strEmailMessage.Replace("<WholeRejectedMessage2>", GeneralManager.GetGlobalResourceObject("Message", "WholeRejectedMessage"))
      Else
        strEmailMessage = strEmailMessage.Replace("<WholeRejectedMessage>", "")
        strEmailMessage = strEmailMessage.Replace("<WholeRejectedMessage2>", "")
      End If
      strEmailMessage = strEmailMessage.Replace("<ReviewedList>", strReviewedList)
      strEmailMessage = strEmailMessage.Replace("<ReviewedList2>", strReviewedList2)
      strEmailMessage = strEmailMessage.Replace("<RejectedList>", strRejectedList)
      strEmailMessage = strEmailMessage.Replace("<RejectedList2>", strRejectedList2)
      strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

      'fransisca
      Dim objApproval As Approval = Nothing
      objApproval = ApprovalManager.GetRequestForm(rStrRequestSysNo, objMessage)
      If objApproval IsNot Nothing Then
        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type, GeneralManager.GetTransTypeRequest, strRequestRefNo)
      Else
        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, strRequestRefNo)
      End If

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetItemReviewer(ByVal rStrItemProviderCode As String, ByVal rStrRequestSysNo As String) As User

    Dim objReviewer As User = Nothing
    Dim strRequired As String = ""
    Dim ObjMessage As MessageObject

    Try

      ObjMessage = New MessageObject()
      objReviewer = ItemProviderReviewDB.GetItemReviewer(GeneralManager.GetCurrentCompanyCode, rStrItemProviderCode, rStrRequestSysNo, ObjMessage)

      Return objReviewer

    Catch ex As Exception
      Return objReviewer
      Throw
    End Try

  End Function

End Class
