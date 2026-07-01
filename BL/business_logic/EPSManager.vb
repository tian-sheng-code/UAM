Imports Microsoft.VisualBasic
Imports EPSService
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class EPSManager
    Inherits BaseUserManager

#Region "Private functions"

    Private Shared Function GetEmailSubject(ByVal rObjUAMRequest As UAMRequestParameter) As String
        Dim strSubject As String = ""
        '---subject
        Select Case rObjUAMRequest.RequestType
            Case EPSRequestType.ITEM_REQUEST
                strSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalSubject")
            Case EPSRequestType.SYSTEM_REQUEST
                strSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalSubject")
            Case EPSRequestType.PURCHASE_REQUEST
                strSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailPRApprovalSubject")
            Case EPSRequestType.BANKACCOUNT_CONFIRMATION
                strSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailBankAccountConfirmationSubject")
        End Select
        strSubject = strSubject.Replace("<UserID>", rObjUAMRequest.EmpID)
        strSubject = strSubject.Replace("<UserName>", rObjUAMRequest.EmpName)
        strSubject = strSubject.Replace("<App>", rObjUAMRequest.SystemDescription)

        Return strSubject
    End Function

    Private Shared Function GetRequestInfo(ByVal rObjUAMRequest As UAMRequestParameter, ByVal rStrNewLine As String) As String
        Return GetRequestInfo(rObjUAMRequest, rStrNewLine, GeneralManager.GetCultureCode)
    End Function

    Private Shared Function GetRequestInfo(ByVal rObjUAMRequest As UAMRequestParameter, ByVal rStrNewLine As String, ByVal rStrCultureCode As String) As String
        Dim strInfo As String = ""
        '---info
        Select Case rObjUAMRequest.RequestType
            Case EPSRequestType.ITEM_REQUEST
                strInfo = GeneralManager.GetGlobalResourceObject("Message", "RequestInfo", rStrCultureCode)
            Case EPSRequestType.SYSTEM_REQUEST
                strInfo = GeneralManager.GetGlobalResourceObject("Message", "LoginInfo", rStrCultureCode)
            Case EPSRequestType.PURCHASE_REQUEST
                strInfo = GeneralManager.GetGlobalResourceObject("Message", "HandoverInfo", rStrCultureCode)
        End Select

        If rObjUAMRequest.RequestType = EPSRequestType.PURCHASE_REQUEST Then
            If rObjUAMRequest.HandoverItem IsNot Nothing Then
                strInfo = strInfo.Replace("<HandoverRefNo>", rObjUAMRequest.HandoverItem.Handover_RefNo)
                strInfo = strInfo.Replace("<ItemProvider_desc>", rObjUAMRequest.HandoverItem.ItemProvider_Desc)
            End If
            strInfo = strInfo.Replace("<RequestRefNo>", rObjUAMRequest.RequestForm)
        Else
            strInfo = strInfo.Replace("<RequestRefNo>", rObjUAMRequest.RequestForm)
            strInfo = strInfo.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjUAMRequest.RequestCategory, GeneralManager.GetENLanguage))
            strInfo = strInfo.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjUAMRequest.RequestCategory))
            strInfo = strInfo.Replace("<RequesterName>", rObjUAMRequest.RequesterName)
        End If
        strInfo = strInfo.Replace("<br>", rStrNewLine)
        strInfo = strInfo.Replace("<UserID>", rObjUAMRequest.EmpID)
        strInfo = strInfo.Replace("<UserName>", rObjUAMRequest.EmpName)
        Return strInfo
    End Function


    Private Shared Function CacheSettingMaster(ByVal rStrSection As String, ByVal rStrSystemCode As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section set Master Cache Setting.                                         ---
        '-----------------------------------------------------------------------------------------
        Dim objMessage As MessageObject = New MessageObject
        Return StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, objMessage) + " " + rStrSection + " " + rStrSystemCode.ToString

    End Function

#End Region

#Region "Public functions (Email Approval)"

    'Public Shared Function GetEPSEmailLink(ByVal rObjUAMRequest As UAMRequestParameter, ByRef rObjMessage As MessageObject) As String

    '  Dim strEmailLink As String = ""
    '  Dim parameters As New ArrayOfString
    '  Dim values As New ArrayOfString
    '  Dim strHeader As String = ""
    '  Dim strFooter As String = ""
    '  Dim strTransType As String = ""
    '  Dim strApproveLink As String = ""
    '  Dim strRejectLink As String = ""
    '  Dim strSubject As String = ""
    '  Dim strLabelPrefix As String = "'"
    '  Dim blnError As Boolean = False

    '  Dim strAppID As String = GeneralManager.GetEPSApplicationID
    '  Dim strCutOffDate As String = Now.Date.AddDays(GeneralManager.GetEPSCutOffDays).ToString(GeneralManager.GetDateTimeEntryFormatConfig)

    '  Dim objEPSReturnPara As New EPSReturnParameter

    '  Try

    '    Dim client As EPSService.EPSServiceSoapClient = New EPSService.EPSServiceSoapClient()

    '    '---subject
    '    strSubject = GetEmailSubject(rObjUAMRequest)

    '    '---header & footer
    '    strHeader = GeneralManager.GetGlobalResourceObject("Message", "EPSHeader")
    '    strHeader = strHeader.Replace("<br>", Environment.NewLine)
    '    strFooter = GetRequestInfo(rObjUAMRequest, Environment.NewLine)
    '    strFooter &= GeneralManager.GetGlobalResourceObject("Message", "EPSFooter")
    '    strFooter = strFooter.Replace("<br>", Environment.NewLine)

    '    '---transtype
    '    strTransType = rObjUAMRequest.RequestNo & "/" & rObjUAMRequest.RequestStatus & "/"
    '    strTransType &= EPSDB.GenerateTransNo(rObjMessage)

    '    '--- approve link
    '    parameters.Add(GeneralManager.GetGlobalResourceObject("Caption", "RequestID") & " " & rObjUAMRequest.RequestForm)
    '    parameters.Add(GeneralManager.GetGlobalResourceObject("Caption", "Remarks") & "(" & GeneralManager.GetGlobalResourceObject("Caption", "Optional") & ")")
    '    values.Add("Approved")
    '    values.Add("")
    '    strLabelPrefix = GeneralManager.GetGlobalResourceObject("Caption", "ClickApprove")
    '    strApproveLink = client.GetEmailLink(parameters, values, strAppID, strCutOffDate, strHeader, strFooter, strTransType, strSubject, strLabelPrefix)
    '    blnError = strApproveLink.ToLower().IndexOf("exception") > -1

    '    If Not blnError Then
    '      '--- reject link
    '      parameters.Clear()
    '      parameters.Add(GeneralManager.GetGlobalResourceObject("Caption", "RequestID") & rObjUAMRequest.RequestForm)
    '      parameters.Add(GeneralManager.GetGlobalResourceObject("Caption", "Remarks") & "(" & GeneralManager.GetGlobalResourceObject("Caption", "Mandatory") & ")")
    '      values.Clear()
    '      values.Add("Rejected")
    '      values.Add("")
    '      strLabelPrefix = GeneralManager.GetGlobalResourceObject("Caption", "ClickReject")
    '      strRejectLink = client.GetEmailLink(parameters, values, strAppID, strCutOffDate, strHeader, strFooter, strTransType, strSubject, strLabelPrefix)
    '      blnError = strRejectLink.ToLower().IndexOf("exception") > -1
    '    End If

    '    If blnError Then
    '      '--- reset transtype
    '      EPSDB.ResetTransNo(rObjMessage)
    '    Else
    '      strEmailLink = "<br/>" & strApproveLink & "<br/>" & strRejectLink & "<br/><br/>" & GeneralManager.GetGlobalResourceObject("Message", "EPSBody").Replace("<CutoffDate>", strCutOffDate)
    '    End If

    '  Catch ex As Exception
    '    rObjMessage.MsgBody = ex.Message
    '    rObjMessage.MsgType = "E"
    '  End Try

    '  Return strEmailLink

    'End Function

    Public Shared Sub SetEPSEmailLink(ByRef rStrEmailMessage As String, ByVal rStrEmailPrefix As String, ByVal strEmailSubject As String, ByVal rObjUAMRequest As UAMRequestParameter, ByRef rObjMessage As MessageObject)

        Dim strEmailLink As String = ""
        'Dim parameters As String()
        'Dim values As String()
        Dim strHeader As String = ""
        Dim strFooter As String = ""
        Dim strTransType As String = ""
        Dim strApproveLink As String = ""
        Dim strRejectLink As String = ""
        Dim strSubject As String = ""
        Dim strLabelPrefix As String = "'"
        Dim blnError As Boolean = False

        Dim strAppID As String = GeneralManager.GetEPSApplicationID
        Dim strCutOffDate As String = Now.Date.AddDays(GeneralManager.GetEPSCutOffDays).ToString(GeneralManager.GetDateTimeEntryFormatConfig)

        Dim objEPSReturnParam As New EPSReturnParameter
        Dim lstEPSReturnParam As New List(Of EPSReturnParameter)
        Try

            strEmailSubject = GeneralManager.GetEmailPrefix & rStrEmailPrefix & strEmailSubject
            '---transtype
            If rObjUAMRequest.HandoverItem IsNot Nothing Then
                strTransType = rObjUAMRequest.HandoverItem.Handover_SysNo & "/" & GeneralManager.GetHandoverItemDetailStatusPendingPRApproval & "/"
            Else
                strTransType = rObjUAMRequest.RequestNo & "/" & rObjUAMRequest.RequestStatus & "/"
            End If
            strTransType &= EPSDB.GenerateTransNo(rObjMessage)

            '---email link by culture code
            objEPSReturnParam = GenerateEPSEmailLink(strTransType, GeneralManager.GetENLanguage, rObjUAMRequest, strEmailSubject, rObjMessage)

            If objEPSReturnParam IsNot Nothing Then
                lstEPSReturnParam.Add(objEPSReturnParam)
                Dim objMessage As MessageObject = New MessageObject
                If rObjUAMRequest.HandoverItem IsNot Nothing Then
                    rObjUAMRequest.HandoverItem.Email_Key = objEPSReturnParam.EmailKey
                    HandoverItemManager.UpdateHandoverEmailKey(rObjUAMRequest.HandoverItem)

                ElseIf rObjUAMRequest.RequestNo.Contains("REQ") Then
                    Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(rObjUAMRequest.RequestNo, objMessage)
                    objRequestItem.Email_Key = objEPSReturnParam.EmailKey
                    RequestItemManager.UpdateRequestEmailKey(objRequestItem)
                Else
                    Dim objRequestSystem As SystemAccess = SystemAccessManager.GetRequest(rObjUAMRequest.RequestNo, objMessage)
                    objRequestSystem.Email_Key = objEPSReturnParam.EmailKey
                    SystemAccessManager.UpdateRequestEmailKey(objRequestSystem)
                End If
            End If

            If GeneralManager.GetCultureCode.ToLower() <> GeneralManager.GetENLanguage.ToLower() Then
                objEPSReturnParam = GenerateEPSEmailLink(strTransType, GeneralManager.GetCultureCode, rObjUAMRequest, strEmailSubject, rObjMessage)
                If objEPSReturnParam IsNot Nothing Then lstEPSReturnParam.Add(objEPSReturnParam)
            End If

            '---fill in mailmessage
            If lstEPSReturnParam.Count > 1 Then
                rStrEmailMessage = rStrEmailMessage.Replace("<EPS>", lstEPSReturnParam(0).ApproveLink & "<br>" & lstEPSReturnParam(0).RejectLink & "<br>")
                rStrEmailMessage = rStrEmailMessage.Replace("<CutoffDate>", lstEPSReturnParam(0).CutOffDate)
                rStrEmailMessage = rStrEmailMessage.Replace("<EPS2>", lstEPSReturnParam(1).ApproveLink & "<br>" & lstEPSReturnParam(1).RejectLink & "<br>")
            Else
                rStrEmailMessage = rStrEmailMessage.Replace("<EPS>", lstEPSReturnParam(0).ApproveLink & "<br>" & lstEPSReturnParam(0).RejectLink & "<br>")
                rStrEmailMessage = rStrEmailMessage.Replace("<CutoffDate>", lstEPSReturnParam(0).CutOffDate)
            End If

        Catch ex As Exception
            rObjMessage.MsgBody = ex.Message
            rObjMessage.MsgType = "E"
        End Try

    End Sub

    Public Shared Sub SetEPSEmailLink_BankAccountConfirmation(ByRef rStrEmailMessage As String, ByVal rStrEmailPrefix As String, ByVal strEmailSubject As String, ByVal intCutOffDate As Integer, ByRef rObjUAMRequest As UAMRequestParameter, ByRef strTransType As String, ByRef rObjMessage As MessageObject)

        Dim strEmailLink As String = ""
        'Dim parameters As String()
        'Dim values As String()
        Dim strHeader As String = ""
        Dim strFooter As String = ""
        Dim strApproveLink As String = ""
        Dim strRejectLink As String = ""
        Dim strSubject As String = ""
        Dim strLabelPrefix As String = "'"
        Dim blnError As Boolean = False

        Dim strAppID As String = GeneralManager.GetEPSApplicationID
        Dim strCutOffDate As String = Now.Date.AddDays(intCutOffDate).ToString(GeneralManager.GetDateTimeEntryFormatConfig)

        Dim objEPSReturnParam As New EPSReturnParameter
        Dim lstEPSReturnParam As New List(Of EPSReturnParameter)
        Try

            strEmailSubject = GeneralManager.GetEmailPrefix & rStrEmailPrefix & strEmailSubject

            '---transtype
            'If rObjUAMRequest.HandoverItem IsNot Nothing Then
            '    strTransType = rObjUAMRequest.HandoverItem.Handover_SysNo & "/" & GeneralManager.GetHandoverItemDetailStatusPendingPRApproval & "/"
            'Else
            '    strTransType = rObjUAMRequest.RequestNo & "/" & rObjUAMRequest.RequestStatus & "/"
            'End If
            strTransType = rObjUAMRequest.RequestNo & "/" & rObjUAMRequest.RequestStatus & "/" & EPSDB.GenerateTransNo(rObjMessage)
            rObjUAMRequest.RequestNo = strTransType
            '---email link by culture code

            objEPSReturnParam = GenerateEPSEmailLink(strTransType, GeneralManager.GetCultureCode, rObjUAMRequest, strEmailSubject, rObjMessage)
            If objEPSReturnParam IsNot Nothing Then lstEPSReturnParam.Add(objEPSReturnParam)

            '---fill in mailmessage
            If lstEPSReturnParam.Count > 1 Then
                rStrEmailMessage = rStrEmailMessage.Replace("<EPS>", lstEPSReturnParam(0).ApproveLink & "<br>" & lstEPSReturnParam(0).RejectLink & "<br>")
                rStrEmailMessage = rStrEmailMessage.Replace("<CutoffDate>", strCutOffDate)
                rStrEmailMessage = rStrEmailMessage.Replace("<EPS2>", lstEPSReturnParam(1).ApproveLink & "<br>" & lstEPSReturnParam(1).RejectLink & "<br>")
            Else
                lstEPSReturnParam(0).ApproveLink = lstEPSReturnParam(0).ApproveLink.Replace("Click here to Approve request", "Click here to send the CONFIRM email")
                lstEPSReturnParam(0).RejectLink = lstEPSReturnParam(0).RejectLink.Replace("Click here to Reject request", "Click here to send the REJECT email")

                rStrEmailMessage = rStrEmailMessage.Replace("<EPS>", lstEPSReturnParam(0).ApproveLink & "<br>" & lstEPSReturnParam(0).RejectLink & "<br>")
                rStrEmailMessage = rStrEmailMessage.Replace("<CutoffDate>", strCutOffDate)
            End If

        Catch ex As Exception
            rObjMessage.MsgBody = ex.Message
            rObjMessage.MsgType = "E"
        End Try

    End Sub

    Public Shared Function GenerateEPSEmailLink(ByVal rStrTransType As String, ByVal rStrCultureCode As String, ByVal rObjUAMRequest As UAMRequestParameter, ByVal strEmailSubject As String, ByRef rObjMessage As MessageObject) As EPSReturnParameter

        Dim strEmailLink As String = ""
        Dim parameters(1) As String ' for 2
        Dim values(1) As String
        Dim strHeader As String = ""
        Dim strApproveHeader As String = ""
        Dim strRejectHeader As String = ""
        Dim strFooter As String = ""
        Dim strTransType As String = ""
        Dim strApproveLink As String = ""
        Dim arrReturnApprove() As String
        Dim arrReturnReject() As String
        Dim strEmailKey As String = ""
        Dim strRejectLink As String = ""
        Dim strSubject As String = ""
        Dim strLabelPrefix As String = "'"
        Dim strID As String = ""
        Dim strIDValue As String = ""
        Dim blnError As Boolean = False

        Dim strAppID As String = GeneralManager.GetEPSApplicationID
        Dim strCutOffDate As String = Now.Date.AddDays(GeneralManager.GetEPSCutOffDays).ToString(GeneralManager.GetDateTimeEntryFormatConfig)

        Dim objEPSReturnParam As New EPSReturnParameter

        Try

            Dim client As EPSService.EPSService = New EPSService.EPSService()

            If (rStrTransType.Contains("BAC")) Then
                strID = "BankAcctInfo"
                strIDValue = rObjUAMRequest.EmpID
            Else
                If rObjUAMRequest.HandoverItem IsNot Nothing Then
                    strID = "HandoverID"
                    strIDValue = rObjUAMRequest.HandoverItem.Handover_RefNo
                Else
                    strID = "RequestID"
                    strIDValue = rObjUAMRequest.RequestForm
                End If
            End If


            '---subject
            'strSubject = GetEmailSubject(rObjUAMRequest)
            strSubject = strEmailSubject

            '---header & footer
            strHeader = GeneralManager.GetGlobalResourceObject("Message", "EPSHeader", rStrCultureCode)
            strHeader = strHeader.Replace("<br>", Environment.NewLine)

            strFooter = GetRequestInfo(rObjUAMRequest, Environment.NewLine, rStrCultureCode)
            strFooter &= GeneralManager.GetGlobalResourceObject("Message", "EPSFooter", rStrCultureCode)
            strFooter = strFooter.Replace("<br>", Environment.NewLine)
            If (rStrTransType.Contains("BAC")) Then
                strFooter = strFooter.Replace("information filled-in", "remarks comments")
            End If

            ''---transtype
            'strTransType = rObjUAMRequest.RequestNo & "/" & rObjUAMRequest.RequestStatus & "/"
            'strTransType &= EPSDB.GenerateTransNo(rObjMessage)

            '--- approve link
            parameters(0) = GeneralManager.GetGlobalResourceObject("Caption", strID, rStrCultureCode) & " " & strIDValue
            parameters(1) = GeneralManager.GetGlobalResourceObject("Caption", "Remarks", rStrCultureCode) & "(" & GeneralManager.GetGlobalResourceObject("Caption", "Optional", rStrCultureCode) & ")"
            If (rStrTransType.Contains("BAC")) Then
                values(0) = "Confirmed"
            Else
                values(0) = "Approved"
            End If

            values(1) = ""

            strLabelPrefix = GeneralManager.GetGlobalResourceObject("Caption", "ClickApprove", rStrCultureCode)

            Try

                If (rStrTransType.Contains("BAC")) Then
                    strApproveHeader = strHeader.Replace("Respond to UAM Request", "Please respond by sending this email out")
                    strApproveHeader = strApproveHeader.Replace("Please fill in the blanks between the brackets. ", "This is to confirm that my bank details are correct.")
                    arrReturnApprove = client.GetEmailLink(parameters, values, strAppID, strCutOffDate, strApproveHeader, strFooter, rStrTransType, strSubject, strLabelPrefix, strEmailKey)
                Else
                    arrReturnApprove = client.GetEmailLink(parameters, values, strAppID, strCutOffDate, strHeader, strFooter, rStrTransType, strSubject, strLabelPrefix, strEmailKey)
                End If
            Catch ex As Exception

                Dim strMsg As String = "client.GetEmailLink Error:" + "<BR>" + "URL: " + client.Url + "<BR>" + "Param: " + String.Join("||", parameters) + "<BR>" + "Value:" + String.Join("||", values) + "<BR><BR>Error Description:  <BR><BR>" + ex.ToString() + "<BR>&nbsp;"
                GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] UAM EPS Error - " + GeneralManager.GetEPSApplicationID + "-" + strIDValue + strMsg)
                Threading.Thread.Sleep(1000)
                're-try

                Try

                    If (rStrTransType.Contains("BAC")) Then
                        strApproveHeader = strHeader.Replace("Respond to UAM Request", "Please respond by sending this email out")
                        strApproveHeader = strApproveHeader.Replace("Please fill in the blanks between the brackets. ", "This is to confirm that my bank details are correct.")
                        arrReturnApprove = client.GetEmailLink(parameters, values, strAppID, strCutOffDate, strApproveHeader, strFooter, rStrTransType, strSubject, strLabelPrefix, strEmailKey)
                    Else
                        arrReturnApprove = client.GetEmailLink(parameters, values, strAppID, strCutOffDate, strHeader, strFooter, rStrTransType, strSubject, strLabelPrefix, strEmailKey)
                    End If

                Catch ex2 As Exception

                    Dim strMsg2 As String = "client.GetEmailLink 2nd re-try Error:" + "<BR>" + "URL: " + client.Url + "<BR>" + "Param: " + String.Join("||", parameters) + "<BR>" + "Value:" + String.Join("||", values) + "<BR><BR>Error Description:  <BR><BR>" + ex.ToString() + "<BR>&nbsp;"
                    GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] UAM EPS Error - " + GeneralManager.GetEPSApplicationID + "-" + strIDValue + strMsg2)

                    Return objEPSReturnParam

                End Try

            End Try


            If arrReturnApprove.Count > 0 Then strApproveLink = arrReturnApprove(0)
            If arrReturnApprove.Count > 1 Then strEmailKey = arrReturnApprove(1)
            blnError = strApproveLink.ToLower().IndexOf("exception") > -1

            If (blnError) Then

                Dim strMsg As String = "Approver Link Error:" + "URL: " + client.Url + "<BR>" + "<BR>" + "Param: " + String.Join("||", parameters) + "<BR>" + "Value:" + String.Join("||", values) + "<BR><BR>Error Description:  <BR><BR>" + strApproveLink + "<BR>&nbsp;"
                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary(), "[" + GeneralManager.GetUAMSiteName + "] UAM EPS Error - " + GeneralManager.GetEPSApplicationID + "-" + strIDValue, strMsg)

                Return objEPSReturnParam

            End If

            If Not blnError Then
                '--- reject link
                parameters(0) = GeneralManager.GetGlobalResourceObject("Caption", strID, rStrCultureCode) & " " & strIDValue
                parameters(1) = "Please provide reason for rejection in between the square bracket ONLY" & "(" & GeneralManager.GetGlobalResourceObject("Caption", "Mandatory", rStrCultureCode) & ")"

                values(0) = "Rejected"
                values(1) = ""

                If (rStrTransType.Contains("BAC")) Then
                    strFooter = strFooter.Replace("remarks comments", "reason for rejection")
                End If

                strLabelPrefix = GeneralManager.GetGlobalResourceObject("Caption", "ClickReject", rStrCultureCode)
                If (rStrTransType.Contains("BAC")) Then
                    strRejectHeader = strHeader.Replace("Respond to UAM Request", "Please respond by sending this email out")
                    strRejectHeader = strRejectHeader.Replace("Please fill in the blanks between the brackets. ", "This is to confirm that my bank details are incorrect. The reason for rejection as well as the correct information are shown below.")
                    arrReturnReject = client.GetEmailLink(parameters, values, strAppID, strCutOffDate, strRejectHeader, strFooter, rStrTransType, strSubject, strLabelPrefix, strEmailKey)
                Else
                    arrReturnReject = client.GetEmailLink(parameters, values, strAppID, strCutOffDate, strHeader, strFooter, rStrTransType, strSubject, strLabelPrefix, strEmailKey)
                End If

                strRejectLink = arrReturnReject(0)
                blnError = strRejectLink.ToLower().IndexOf("exception") > -1
            End If

            If Not blnError Then
                ''--- reset transtype
                'EPSDB.ResetTransNo(rObjMessage)
                'Else
                strEmailLink = "<br/>" & strApproveLink & "<br/>" & strRejectLink & "<br/><br/>" & GeneralManager.GetGlobalResourceObject("Message", "EPSBody", rStrCultureCode).Replace("<CutoffDate>", strCutOffDate)
                objEPSReturnParam.ApproveLink = strApproveLink
                objEPSReturnParam.RejectLink = strRejectLink
                objEPSReturnParam.CutOffDate = strCutOffDate
                objEPSReturnParam.EmailKey = strEmailKey
            End If

        Catch ex As Exception
            rObjMessage.MsgBody = ex.Message
            rObjMessage.MsgType = "E"

            Dim strMsg As String = "General Error:" + "<BR>" + "Param: " + String.Join("||", parameters) + "<BR>" + "Value:" + String.Join("||", values) + "<BR><BR>Error Description:  <BR><BR>" + ex.ToString() + "<BR>&nbsp;"
            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] UAM EPS Error - " + GeneralManager.GetEPSApplicationID + "-" + strIDValue + strMsg)

        End Try

        Return objEPSReturnParam

    End Function

    Public Shared Function CancelEPSEmailLink(ByVal rStrEmailKey As String, ByRef rObjMessage As MessageObject) As String
        Dim strResult As String = ""
        Dim strEmailLink As String = ""

        Dim strAppID As String = GeneralManager.GetEPSApplicationID

        Dim objEPSReturnParam As New EPSReturnParameter

        Try

            Dim client As EPSService.EPSService = New EPSService.EPSService()

            strResult = client.CancelEmailNotification(strAppID, rStrEmailKey)

        Catch ex As Exception
            rObjMessage.MsgBody = ex.Message
            rObjMessage.MsgType = "E"
        End Try

        Return strResult

    End Function


    Private Shared Function GetErrorDescription(ByVal rStrCultureCode As String, ByVal lstError As List(Of String)) As String
        Dim lstErrorDesc As New List(Of String)
        For Each err As String In lstError
            lstErrorDesc.Add("- " & GeneralManager.GetGlobalResourceObject("Message", err, rStrCultureCode))
        Next
        Return String.Join("<br>", lstErrorDesc.ToArray())
    End Function

    Public Shared Function SendGeneralErrorEmailToEPSUser(ByVal rStrEmailAddress As String, ByVal rObjUAMRequest As UAMRequestParameter, ByRef lstError As List(Of String), ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section send email about general error to EPS user.                      ---
        '-----------------------------------------------------------------------------------------
        Dim blnSendSuccess As Boolean = False
        Dim strEmailFrom As String
        Dim strEmailRecepient As String
        Dim strEmailSubject As String
        Dim strEmailMessage As String
        Dim strEmailCC As String = ""
        Try

            rObjMessage = New MessageObject()

            '--- Get the from
            strEmailFrom = GeneralManager.GetEmailAddress

            '--- Get the recepient
            strEmailRecepient = rStrEmailAddress

            '--- Get the subject
            strEmailSubject = GetEmailSubject(rObjUAMRequest)

            '--- intro
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EPSGeneralError")

            strEmailMessage = strEmailMessage.Replace("<Errors>", GetErrorDescription(GeneralManager.GetENLanguage, lstError))
            strEmailMessage = strEmailMessage.Replace("<Errors2>", GetErrorDescription(GeneralManager.GetCultureCode, lstError))

            Select Case rObjUAMRequest.RequestType
                Case EPSRequestType.ITEM_REQUEST
                    strEmailMessage = strEmailMessage.Replace("<RequestType>", "item request")
                Case EPSRequestType.SYSTEM_REQUEST
                    strEmailMessage = strEmailMessage.Replace("<RequestType>", rObjUAMRequest.SystemDescription & " system request")

                    strEmailMessage = strEmailMessage.Replace("<RequestInfo>", "")
                    strEmailMessage = strEmailMessage.Replace("<RequestInfo2>", "")

                Case EPSRequestType.PURCHASE_REQUEST
                    strEmailMessage = strEmailMessage.Replace("<RequestType>", "purchase request")
                Case EPSRequestType.BANKACCOUNT_CONFIRMATION
                    strEmailMessage = strEmailMessage.Replace("<RequestType>", "bank account confirmation")

                    strEmailMessage = strEmailMessage.Replace("<RequestInfo>", "")
                    strEmailMessage = strEmailMessage.Replace("<RequestInfo2>", "")
            End Select

            strEmailMessage = strEmailMessage.Replace("<RequestInfo>", GetRequestInfo(rObjUAMRequest, "<br>", GeneralManager.GetENLanguage))
            strEmailMessage = strEmailMessage.Replace("<RequestInfo2>", GetRequestInfo(rObjUAMRequest, "<br>", GeneralManager.GetCultureCode))

            '--- footer
            'strEmailMessage = strEmailMessage & Resources.Message.EmailFooterMessage

            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjUAMRequest.RequestNo)
            '--- end of Email 

            blnSendSuccess = True
            Return blnSendSuccess

        Catch ex As Exception
            rObjMessage.MsgCode = "SendingEmailFail"
            rObjMessage.MsgType = "E"
            Return blnSendSuccess
            Throw
        End Try

    End Function

    Public Shared Function SendACKEmailToEPSUser(ByVal rObjEPSParam As EPSInputParameter, ByVal rObjUAMRequest As UAMRequestParameter, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section send email about successful processing to EPS user.              ---
        '-----------------------------------------------------------------------------------------
        Dim blnSendSuccess As Boolean = False
        Dim strEmailFrom As String
        Dim strEmailRecipient As String
        Dim strEmailSubject As String
        Dim strEmailMessage As String = String.Empty
        Dim strEmailCC As String = ""
        Dim objUser As Employee = New Employee
        Try

            rObjMessage = New MessageObject()

            If rObjUAMRequest.RequestType = EPSRequestType.BANKACCOUNT_CONFIRMATION Then
                objUser = EmployeeManager.GetEmployee(rObjUAMRequest.EmpID, rObjMessage)
                rObjUAMRequest.EmpName = objUser.Employee_Name
            End If

            '--- Get the from
            strEmailFrom = GeneralManager.GetEmailAddress

            '--- Get the recepient
            strEmailRecipient = rObjEPSParam.ApproverEmail

            '--- Get the subject
            strEmailSubject = GetEmailSubject(rObjUAMRequest)



            '--- intro
            Select Case rObjUAMRequest.RequestType
                Case EPSRequestType.ITEM_REQUEST
                    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEPSACKForItemRequest")
                Case EPSRequestType.SYSTEM_REQUEST
                    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEPSACKForUserRequest")
                Case EPSRequestType.PURCHASE_REQUEST
                    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailEPSACKForPurchaseRequest")
                Case EPSRequestType.BANKACCOUNT_CONFIRMATION

                    If rObjEPSParam.ApprovalStatus.ToLower() = "reject" Or rObjEPSParam.ApprovalStatus.ToLower() = "rejected" Then
                        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailBankAccountRejectionACKMessage")
                        strEmailMessage = strEmailMessage.Replace("<Remarks>", rObjEPSParam.Remarks)
                    Else
                        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailBankAccountConfirmationACKMessage")
                    End If

                    Dim strBankAccountDetail = GeneralManager.GetGlobalResourceObject("Message", "EmailBankAccountDetailMessage")
                    strEmailMessage = strEmailMessage.Replace("<BankAccountDetail>", strBankAccountDetail)


            End Select

            strEmailMessage = strEmailMessage.Replace("<Approver>", rObjEPSParam.ApproverName)
            If rObjEPSParam.ApprovalStatus.ToLower() = "approve" Or rObjEPSParam.ApprovalStatus.ToLower() = "approved" Then
                strEmailMessage = strEmailMessage.Replace("<ApprovalStatus>", "approved")
                strEmailMessage = strEmailMessage.Replace("<ApprovalStatus2>", GeneralManager.GetGlobalResourceObject("Message", "Approved"))
            ElseIf rObjEPSParam.ApprovalStatus.ToLower() = "reject" Or rObjEPSParam.ApprovalStatus.ToLower() = "rejected" Then
                strEmailMessage = strEmailMessage.Replace("<ApprovalStatus>", "rejected")
                strEmailMessage = strEmailMessage.Replace("<ApprovalStatus2>", GeneralManager.GetGlobalResourceObject("Message", "Rejected"))
            End If


            If rObjUAMRequest.RequestType = EPSRequestType.PURCHASE_REQUEST Then
                Dim dtItemProvider As DataTable = MasterManager.GetMasterListActive("SYSITEMPROVIDER", String.Empty).Tables(0)
                Dim strItemProviderDescEN As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjUAMRequest.HandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetENLanguage Select row.Field(Of String)("Description")).SingleOrDefault()
                Dim strItemProviderDescOT As String = (From row In dtItemProvider.AsEnumerable() Where row.Field(Of String)("Code") = rObjUAMRequest.HandoverItem.ItemProvider_Code And row.Field(Of String)("Culture_Code") = GeneralManager.GetUserCulture Select row.Field(Of String)("Description")).SingleOrDefault()

                Dim strHandoverItemDetail As String = HandoverItemManager.GetItemTable(rObjUAMRequest.HandoverItem.HandoverItem_Detail, GeneralManager.GetENLanguage)
                Dim strHandoverItemDetailOT As String = HandoverItemManager.GetItemTable(rObjUAMRequest.HandoverItem.HandoverItem_Detail, GeneralManager.GetUserCulture)
                strEmailMessage = strEmailMessage.Replace("<Employee_ID>", rObjUAMRequest.EmpID)
                strEmailMessage = strEmailMessage.Replace("<Employee_Name>", rObjUAMRequest.EmpName)
                strEmailMessage = strEmailMessage.Replace("<ItemProvider_desc>", rObjUAMRequest.HandoverItem.ItemProvider_Desc)
                strEmailMessage = strEmailMessage.Replace("<Handover_RefNo>", rObjUAMRequest.HandoverItem.Handover_RefNo)
                strEmailMessage = strEmailMessage.Replace("<Request_RefNo>", rObjUAMRequest.HandoverItem.Request_RefNo)
                strEmailMessage = strEmailMessage.Replace("<ItemProvider_desc>", strItemProviderDescEN)
                strEmailMessage = strEmailMessage.Replace("<ItemProvider_desc2>", strItemProviderDescOT)
                strEmailMessage = strEmailMessage.Replace("<HandoverItem_Detail>", strHandoverItemDetail)
                strEmailMessage = strEmailMessage.Replace("<HandoverItem_Detail2>", strHandoverItemDetailOT)
            ElseIf rObjUAMRequest.RequestType = EPSRequestType.BANKACCOUNT_CONFIRMATION Then



                strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.Employee_ID)
                strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.Employee_Name)

                strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.Employee_ID)
                strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.Employee_Name)

                strEmailMessage = EmployeeManager.genEmailBankAccountDetailMessage_BankDetail(objUser, strEmailMessage, rObjMessage)

                'strEmailMessage = strEmailMessage.Replace("<Bank_Account_Name>", objUser.Bank_Account_Name)
                'strEmailMessage = strEmailMessage.Replace("<Bank_Name>", objUser.Bank_Account_BankName + " (" + objUser.Bank_Account_BankCode + ")")
                'strEmailMessage = strEmailMessage.Replace("<Branch_Name>", objUser.Bank_Account_BranchName + " (" + objUser.Bank_Account_BranchCode + ")")
                'strEmailMessage = strEmailMessage.Replace("<Bank_Account_No>", objUser.Bank_Account_No)

                SendACKEmailToEPSPersonInCharge(rObjEPSParam, rObjUAMRequest, objUser, rObjMessage)

            Else
                strEmailMessage = strEmailMessage.Replace("<App>", rObjUAMRequest.SystemDescription)
                strEmailMessage = strEmailMessage.Replace("<UserID>", rObjUAMRequest.EmpID)
                strEmailMessage = strEmailMessage.Replace("<UserName>", rObjUAMRequest.EmpName)
                strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", rObjUAMRequest.RequestForm)
                strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", rObjUAMRequest.RequestCategory, GeneralManager.GetENLanguage))
                strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", rObjUAMRequest.RequestCategory))
                strEmailMessage = strEmailMessage.Replace("<RequesterName>", rObjUAMRequest.RequesterName)

            End If

            Dim objApprovalForm As Approval = Nothing
            objApprovalForm = ApprovalManager.GetRequestForm(rObjUAMRequest.RequestNo, rObjMessage)
            If objApprovalForm IsNot Nothing Then
                GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, rObjUAMRequest.RequestNo)
            Else
                GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjUAMRequest.RequestNo)
            End If


            '--- end of Email 

            blnSendSuccess = True
            Return blnSendSuccess

        Catch ex As Exception
            rObjMessage.MsgCode = "SendingEmailFail"
            rObjMessage.MsgType = "E"
            Return blnSendSuccess
            Throw
        End Try

    End Function

    Public Shared Function SendACKEmailToEPSPersonInCharge(ByVal rObjEPSParam As EPSInputParameter, ByVal rObjUAMRequest As UAMRequestParameter, ByVal objEmployee As Employee, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section send email about successful processing to EPS user.              ---
        '-----------------------------------------------------------------------------------------
        Dim blnSendSuccess As Boolean = False
        Dim strEmailFrom As String
        Dim strEmailRecipient As String = ""
        Dim strEmailSubject As String
        Dim strEmailMessage As String = String.Empty
        Dim strEmailCC As String = ""
        Dim strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")

        Try

            rObjMessage = New MessageObject()


            '--- Get the from
            strEmailFrom = GeneralManager.GetEmailAddress

            '--- Get the recepient
            strEmailRecipient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHRManager, rObjMessage)
            strEmailRecipient = strEmailRecipient & ";" & EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupHR, rObjMessage)

            '--- Get the subject
            strEmailSubject = GetEmailSubject(rObjUAMRequest)

            '--- intro
            Select Case rObjUAMRequest.RequestType

                Case EPSRequestType.BANKACCOUNT_CONFIRMATION

                    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailBankAccountRejectionACKMessageHR")

                    strEmailSubject = strEmailSubject.Replace("<UserName>", objEmployee.Employee_Name)
                    strEmailSubject = strEmailSubject.Replace("<UserID>", objEmployee.Employee_ID)

                    strEmailMessage = strEmailMessage.Replace("<UserID>", objEmployee.Employee_Name + " (" + objEmployee.Employee_ID + ")")
                    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

                    If rObjEPSParam.ApprovalStatus.ToLower() = "reject" Or rObjEPSParam.ApprovalStatus.ToLower() = "rejected" Then
                        strEmailMessage = strEmailMessage.Replace("<Remarks>", rObjEPSParam.Remarks)
                        strEmailMessage = strEmailMessage.Replace("<Status>", "rejected")
                    Else
                        strEmailMessage = strEmailMessage.Replace("<Status>", "confirmed")
                        strEmailMessage = strEmailMessage.Replace("Remarks :", "")
                    End If


            End Select

            GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjUAMRequest.RequestNo)

            '--- end of Email 

            blnSendSuccess = True
            Return blnSendSuccess

        Catch ex As Exception
            rObjMessage.MsgCode = "SendingEmailFail"
            rObjMessage.MsgType = "E"
            Return blnSendSuccess
            Throw
        End Try

    End Function
#End Region

#Region "Public functions (User Head)"

    Public Shared Function GetCurrentCompanyCode(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds current user section.                                      ---
        '-----------------------------------------------------------------------------------------
        Dim strCurrentCompanyCode As String = ""
        Try

            rObjMessage = New MessageObject()
            strCurrentCompanyCode = EPSDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage)
            Return strCurrentCompanyCode

        Catch ex As Exception
            Return strCurrentCompanyCode
            Throw
        End Try

    End Function

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of EPS)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user browse.                                               ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of EPS) = New List(Of EPS)

        Try

            rObjMessage = New MessageObject()
            lstUser = EPSDB.GetUsers(rStrSystemCode, rStrSourceTableType, EPSDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rStrUserName, rStrStatus, rObjMessage, rStrSort)
            Return lstUser

        Catch ex As Exception
            Return lstUser
            Throw
        End Try

    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As EPS

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As EPS = Nothing

        Try
            rObjMessage = New MessageObject()
            objUser = EPSDB.GetUser(rStrSystemCode, rStrSourceTableType, EPSDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rObjMessage)
            Return objUser

        Catch ex As Exception
            Return objUser
            Throw
        End Try

    End Function

    Public Shared Function UpdateEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user deletion.                                          ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            EPSDB.UpdateEffectiveDate(rObjUser, rStrConnString, objMessage)

            Return objMessage
        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function GetUserID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrLoginUserID As String, ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim userID As String = ""

        Try
            rObjMessage = New MessageObject()
            userID = EPSDB.GetUserID(rStrSystemCode, rStrSourceTableType, EPSDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrLoginUserID, rObjMessage)
            Return userID

        Catch ex As Exception
            Return userID
            Throw
        End Try

    End Function

    Public Shared Function TransferUser(ByVal rObjUser As EPS) As MessageObject
        Dim objMessage As MessageObject = Nothing
        Dim objUser As EPS
        Try
            'Transfer EPSUser
            rObjUser.Action = "UPDATE"
            objUser = EPSManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
            If objUser Is Nothing Then
                rObjUser.Action = "INSERT"
            Else
                If objUser.User_ID = "" Then
                    rObjUser.Action = "INSERT"
                End If
            End If
            rObjUser.Source_Table_Type = ""
            EPSDB.InsertUpdateUser(rObjUser, objMessage)
            rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            EPSDB.DeleteUser(rObjUser, False, objMessage)
            objMessage = ApprovalManager.DeleteApproval(rObjUser.System_Code, rObjUser.Employee_ID)
            Return objMessage
        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function InsertUpdateUser(ByVal rObjUser As EPS) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user insertion/updating.                                ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim strPassword As String = ""
        Dim strDomainURL As String = ""
        Dim strEmailFrom As String = ""
        Dim strEmailRecepient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Dim objApproval As Approval = Nothing
        Dim objUserLive As EPS = Nothing
        Dim objUserTemp As EPS = Nothing

        Dim objUser As User = Nothing
        Dim strApprovalRequest As String = ""
        Dim blnReactivateUser As Boolean = False
        Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
        Dim objMessage As MessageObject = Nothing
        Dim blnCopyGroup As Boolean = False
        Try

            objMessage = New MessageObject()
            rObjUser.User_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjUser.User_ID), rObjUser.User_ID)
            rObjUser.Created_By = GeneralManager.GetCurrentUserID
            rObjUser.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
            rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, objMessage)

            If rObjUser.Action = "INSERT" Then
                '--- Hash generated random password
                rObjUser.Password = "e10adc3949ba59abbe56e057f20f883e" '123456
            ElseIf rObjUser.Action = GeneralManager.GetRequestReactivate Then
                blnReactivateUser = True
                rObjUser.Action = "UPDATE"
            End If
            'Insert/Update to Temp Table
            If rObjUser.Action = "INSERT" Then
                'INSERT
                strApprovalRequest = GeneralManager.GetRequestNew
                rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                objUserTemp = GetUser(rObjUser.System_Code, GeneralManager.GetTemporaryTable, rObjUser.User_ID, objMessage)
                objUserLive = GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
                If objUserLive IsNot Nothing Then
                    If objUserLive.User_ID <> "" Then
                        objMessage.MsgCode = "DuplicationRecordUser"
                        objMessage.MsgType = "W"
                        Return objMessage
                    End If
                End If
                If objUserTemp IsNot Nothing Then
                    If objUserTemp.User_ID <> "" Then
                        objMessage.MsgCode = "DuplicationRecordUser"
                        objMessage.MsgType = "W"
                        Return objMessage
                    End If
                End If
            Else
                strApprovalRequest = GeneralManager.GetRequestModify
                'UPDATE 
                If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    'UPDATE, from TEMP screen
                    rObjUser.Action = "UPDATE"
                    rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                Else
                    'UPDATE, from Actual screen
                    objUserTemp = GetUser(rObjUser.System_Code, GeneralManager.GetTemporaryTable, rObjUser.User_ID, objMessage)
                    If objUserTemp IsNot Nothing Then
                        'User is already on TEMP TABLE
                        rObjUser.Action = "UPDATE"
                        rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                        blnCopyGroup = True
                    Else
                        rObjUser.Action = "INSERT"
                        objUserLive = GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
                        If objUserLive IsNot Nothing Then
                            rObjUser.Password = objUserLive.Password
                            rObjUser.Created_By = objUserLive.Created_By
                            rObjUser.Creation_Date = objUserLive.Creation_Date
                        End If

                        rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                        blnCopyGroup = True
                    End If
                End If
            End If

            Call EPSDB.InsertUpdateUser(rObjUser, objMessage)
            If objMessage.MsgCode <> "" Then Return objMessage
            'If blnCopyGroup = True Then
            '  Dim lstGroup As List(Of ICTS) = New List(Of ICTS)
            '  Dim objGroup As ICTS = Nothing
            '  Dim objGroupInsert As ICTS = Nothing
            'End If
            'If objMessage.MsgCode <> "" Then Return objMessage

            Dim strEmpID As String
            Dim strUserID As String
            Dim strApprovalForm As String

            Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
            Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjUser.User_ID, objMessage)

            strEmpID = objSystemUser.Employee_ID
            strUserID = objSystemUser.User_ID
            strApprovalForm = objSystemUser.Approval_Form

            Dim objRequest As SystemAccess = Nothing
            'save approval form
            If strApprovalForm <> "" And rObjUser.Action <> "INSERT" Then
                objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
                If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
            End If

            '---insert/update system request
            Dim strRequestID As String = ""
            objSystemAccess.User_ID = rObjUser.User_ID
            If rObjUser.Action = "INSERT" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                objSystemAccess.Employee_ID = rObjUser.Employee_ID
                objSystemAccess.Request_Type = strApprovalRequest
                If blnReactivateUser = True Then
                    objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
                End If
                objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)
                objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
                objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
                objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
                strRequestID = objMessage.ReturnKey
            ElseIf rObjUser.Action = "UPDATE" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                If rObjUser.Request_ID = "" Then
                    Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
                    If objLastRequest IsNot Nothing Then rObjUser.Request_ID = objLastRequest.Request_ID
                End If
                objSystemAccess.Request_ID = rObjUser.Request_ID
                objSystemAccess.Requested_Effective_Date = rObjUser.Effective_Date & " " & rObjUser.Effective_Time
                objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
                SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
                objSystemAccess.Status = GeneralManager.GetStatusActive
                objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
                SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
            End If

            '---history
            If objMessage.MsgCode <> "" Then Return objMessage
            If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjUser.Action = "INSERT" Then
                Dim objHistory As SystemAccess = New SystemAccess
                objHistory.Company_Code = rObjUser.Company_Code
                objHistory.System_Code = rObjUser.System_Code
                objHistory.User_ID_Value = rObjUser.User_ID
                If strApprovalRequest = GeneralManager.GetRequestNew Then
                    objHistory.Request_Type = GeneralManager.GetRequestNew
                ElseIf blnReactivateUser = True Then
                    objHistory.Request_Type = GeneralManager.GetRequestReactivate
                Else
                    objHistory.Request_Type = GeneralManager.GetRequestModify
                End If
                objHistory.Request_ID = strRequestID
                objHistory.Status_Value = rObjUser.Status

                objMessage = SystemAccessManager.InsertHistory(objHistory, rObjUser.Effective_Date, rObjUser.Effective_Time)

            End If


            '--- release lock
            If (rObjUser.Action = "UPDATE") Then
                objLocking = New Locking()
                objLocking.Company_Code = rObjUser.Company_Code
                objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
                objLocking.Record_ID = rObjUser.User_ID
                Call StandardLockingManager.DeleteLockingRegardlessUser(objSystemAccess.System_Code, objLocking, objMessage)
            End If
            '--- end of releasing lock

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteUser(ByVal rObjUser As EPS, ByVal rMassDisabled As Boolean) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user deletion.                                          ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim objUserTemp As EPS = Nothing
        Dim objApproval As Approval = Nothing
        Dim objUser As User = Nothing

        Dim objSystemAccess As SystemAccess
        Dim strEmailFrom As String = ""
        Dim strEmailRecepient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Dim strEmailCC As String = ""
        Dim strDomainURL As String = ""
        Dim strApproverName As String = ""
        Try
            objMessage = New MessageObject()
            objUserTemp = GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
            objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, objMessage)
            rObjUser.Created_By = GeneralManager.GetCurrentUserID
            rObjUser.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
            rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
            If objUserTemp IsNot Nothing Then
                rObjUser.Password = objUserTemp.Password
                rObjUser.Created_By = objUserTemp.Created_By
                rObjUser.Creation_Date = objUserTemp.Creation_Date
            End If
            Call EPSDB.DeleteUser(rObjUser, rMassDisabled, objMessage)

            If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                'ApprovalManager.DeleteApproval(rObjUser.System_Code, rObjUser.User_ID)
                Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, "", "", objMessage)
                objLastRequest.Previous_Status = objLastRequest.Request_Status
                objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
                SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)
            Else
                If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then
                    Dim objHistory As SystemAccess = New SystemAccess
                    objHistory.Company_Code = rObjUser.Company_Code
                    objHistory.System_Code = rObjUser.System_Code
                    objHistory.User_ID_Value = rObjUser.User_ID
                    objHistory.Request_Type = GeneralManager.GetRequestDelete
                    objHistory.Status_Value = rObjUser.Status
                    objMessage = SystemAccessManager.InsertHistory(objHistory, rObjUser.Effective_Date, rObjUser.Effective_Time)
                End If
                objSystemAccess.User_ID = rObjUser.User_ID
                objSystemAccess.Employee_ID = rObjUser.Employee_ID
                If rMassDisabled = True Then
                    objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
                    objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
                Else
                    objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
                    objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
                End If
                objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)
                objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
                SystemAccessManager.InsertRequest(objSystemAccess)
            End If

            '--- release lock
            objLocking = New Locking()
            objLocking.Company_Code = rObjUser.Company_Code
            objLocking.Section_ID = rObjUser.Section_ID
            objLocking.Record_ID = rObjUser.User_ID
            Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
            '--- end of releasing lock

            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function UpdateUserStatus(ByVal rObjUser As EPS) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section update user status.                                                  ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As MessageObject

        objMessage = New MessageObject()
        Try
            '--- update status
            rObjUser.Company_Code = GeneralManager.GetCurrentCompanyCode
            rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
            Call EPSDB.UpdateUserStatus(rObjUser, objMessage)

            '--- history
            Dim objHistory As SystemAccess = New SystemAccess
            objHistory.Company_Code = rObjUser.Company_Code
            objHistory.System_Code = rObjUser.System_Code
            objHistory.User_ID_Value = rObjUser.User_ID
            objHistory.Request_Type = GeneralManager.GetRequestModify
            objHistory.Status_Value = rObjUser.Status
            objMessage = SystemAccessManager.InsertHistory(objHistory, rObjUser.Effective_Date, rObjUser.Effective_Time)

            Return objMessage
        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function SubmitUser(ByVal rObjUser As EPS) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Server insertion/updating.                             ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim objApproval As Approval = Nothing
        Dim objUserTemp As EPS = Nothing
        Dim objUserLive As EPS = Nothing
        Dim objUser As User = Nothing
        Dim strApprovalRequest As String = ""
        Dim strEmailFrom As String = ""
        Dim strEmailRecepient As String = ""
        Dim strEmailSubject As String = ""
        Dim strEmailMessage As String = ""
        Dim strEmailCC As String = ""
        Dim strPassword As String = ""
        Dim blnCopyGroup As Boolean = False
        Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
        Try

            objMessage = New MessageObject()

            rObjUser.Created_By = GeneralManager.GetCurrentUserID
            rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, objMessage)
            If rObjUser.Action = "INSERT" Then
                rObjUser.Password = "e10adc3949ba59abbe56e057f20f883e" '123456
            End If
            If rObjUser.Action = "UPDATE" Then
                strApprovalRequest = GeneralManager.GetRequestModify
            Else
                strApprovalRequest = GeneralManager.GetRequestNew
            End If

            'UPDATE
            If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                'UPDATE, from TEMP screen
                rObjUser.Action = "UPDATE"
                rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            Else
                'UPDATE, from Actual screen
                objUserTemp = GetUser(rObjUser.System_Code, GeneralManager.GetTemporaryTable, rObjUser.User_ID, objMessage)
                If objUserTemp IsNot Nothing Then
                    'User is already on TEMP TABLE
                    rObjUser.Action = "UPDATE"
                    rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                Else
                    rObjUser.Action = "INSERT"
                    objUserLive = GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
                    If objUserLive IsNot Nothing Then
                        rObjUser.Password = objUserLive.Password
                        rObjUser.Created_By = objUserLive.Created_By
                        rObjUser.Creation_Date = objUserLive.Creation_Date
                    End If
                    rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                    blnCopyGroup = True
                End If
            End If

            Call EPSDB.InsertUpdateUser(rObjUser, objMessage)

            '--- save approval form
            Dim strEmpID As String
            Dim strUserID As String
            Dim strApprovalForm As String

            Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
            Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjUser.User_ID, objMessage)

            strEmpID = objSystemUser.Employee_ID
            strUserID = objSystemUser.User_ID
            strApprovalForm = objSystemUser.Approval_Form

            Dim objRequest As SystemAccess = Nothing
            If strApprovalForm <> "" And rObjUser.Action <> "INSERT" Then
                objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
                If objRequest IsNot Nothing Then
                    objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
                    ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
                End If
            End If

            '--- insert/update system request
            Dim strRequestID As String = ""
            objSystemAccess.User_ID = rObjUser.User_ID
            objSystemAccess.Employee_ID = rObjUser.Employee_ID

            If objMessage.MsgCode = "" Then

                If objUserTemp IsNot Nothing Then
                    objSystemAccess.Previous_Status = objUserTemp.Approval_Status
                End If
                If rObjUser.Action = "INSERT" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    objSystemAccess.Request_Type = strApprovalRequest
                    objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)
                    objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
                    objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
                    SystemAccessManager.InsertRequest(objSystemAccess)
                    rObjUser.Request_ID = objSystemAccess.Request_ID
                ElseIf rObjUser.Action = "UPDATE" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    If rObjUser.Request_ID = "" Then
                        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
                        If objLastRequest IsNot Nothing Then
                            objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
                            rObjUser.Request_ID = objLastRequest.Request_ID
                        End If
                    End If
                    objSystemAccess.Request_ID = rObjUser.Request_ID
                    objSystemAccess.Request_By = objRequest.Request_By
                    objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
                    SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

                    objSystemAccess.Requested_Effective_Date = rObjUser.Effective_Date & " " & rObjUser.Effective_Time
                    objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
                    objSystemAccess.User_ID = rObjUser.User_ID
                    SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

                    objSystemAccess.Status = GeneralManager.GetStatusActive
                    objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
                    SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
                End If

                '--- Requester is both TopMgmt & AppOwner
                If objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
                    ApprovalManager.TransferEPSUsers(objSystemAccess, "", objMessage)
                End If

                BaseUserManager.InsertUpdateRequestUser(rObjUser)
            End If

            '--- release lock
            'If (rObjUser.Action = "UPDATE") Then
            objLocking = New Locking()
            objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
            objLocking.Section_ID = rObjUser.Section_ID
            objLocking.Record_ID = rObjUser.User_ID
            Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
            ' End If

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        Catch exMsg As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function GetUserObjectProperty() As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs configuration/setting of user property.                 ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing

        objUser = New User
        objUser.Section_ID = "USERHEAD"

        Return objUser

    End Function

    Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrSourceTable As String) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------
        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()
        dtsThis = EPSDB.GetMasterList(rStrSystemCode, EPSDB.GetCurrentCompanyCode(rStrSystemCode, objMessage), rStrSourceTable, objMessage)

        Return dtsThis

    End Function

    Public Shared Function GetSYSCodeList(ByVal rStrSystemCode As String, ByVal rStrSourceTable As String) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------
        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()
        dtsThis = EPSDB.GetSYSCodeList(rStrSystemCode, EPSDB.GetCurrentCompanyCode(rStrSystemCode, objMessage), rStrSourceTable, objMessage)

        Return dtsThis

    End Function

    Public Shared Function GetUsersByUserGroup(ByVal rStrSystemCode As String, ByVal rStrUserGroupID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds security user and group records.                           ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of User) = New List(Of User)

        Try

            rObjMessage = New MessageObject()
            lstUser = EPSDB.GetUsersByUserGroup(rStrSystemCode, GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rObjMessage, rStrSort)
            Return lstUser

        Catch ex As Exception
            Return lstUser
            Throw
        End Try

    End Function
#End Region

#Region "User Group"

    Public Shared Function GetMasterUserGroups(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of EPS.UserGroup)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master browse.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim lstUserGroup As List(Of EPS.UserGroup) = New List(Of EPS.UserGroup)

        Try

            rObjMessage = New MessageObject()
            lstUserGroup = EPSDB.GetMasterUserGroups(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
            Return lstUserGroup

        Catch ex As Exception
            Return lstUserGroup
            Throw
        End Try

    End Function

    Public Shared Function GetMasterUserGroup(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As EPS.UserGroup

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objUserGroup As EPS.UserGroup = Nothing

        Try

            rObjMessage = New MessageObject()
            objUserGroup = EPSDB.GetMasterUserGroup(rStrSystemCode, EPSDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrCode, rObjMessage)
            Return objUserGroup

        Catch ex As Exception
            Return objUserGroup
            Throw
        End Try

    End Function

    Public Shared Function InsertUpdateMasterUserGroup(ByVal rObjUserGroup As EPS.UserGroup) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs master insertion/updating.                              ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjUserGroup.Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjUserGroup.Code), rObjUserGroup.Code)
            rObjUserGroup.Created_By = GeneralManager.GetCurrentUserID
            rObjUserGroup.LastUpdated_By = GeneralManager.GetCurrentUserID

            If rObjUserGroup.Action = "INSERT" Then
                rObjUserGroup.Company_Code = GetCurrentCompanyCode(rObjUserGroup.System_Code, objMessage)
            End If

            Call EPSDB.InsertUpdateMasterUserGroup(rObjUserGroup, objMessage)

            '--- release lock
            If (rObjUserGroup.Action = "UPDATE") Then
                objLocking = New Locking()
                objLocking.Company_Code = rObjUserGroup.Company_Code
                objLocking.Section_ID = rObjUserGroup.Section_ID
                objLocking.Record_ID = rObjUserGroup.Code
                Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
            End If
            '--- end of releasing lock
            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteMasterUserGroup(ByVal objUserGroup As EPS.UserGroup) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs master deletion.                                        ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            Call EPSDB.DeleteMasterUserGroup(objUserGroup, objMessage)
            '--- release lock
            objLocking = New Locking()
            objLocking.Company_Code = objUserGroup.Company_Code
            objLocking.Section_ID = objUserGroup.Section_ID
            objLocking.Record_ID = objUserGroup.Code
            Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
            '--- end of releasing lock

            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteUserAccessControl(ByVal rObjUserGroup As EPS.UserGroup) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs access control deletion.                                ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            Call EPSDB.DeleteUserAccessControl(rObjUserGroup, objMessage)
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function
#End Region

#Region "Access Control"

    Public Shared Function GetUserAccess(ByVal rStrSystemCode As String,
                                         ByVal rStrUserGroupType As String,
                                         ByVal rStrUserGroupID As String,
                                         ByRef rObjMessage As MessageObject) As EPS.UserAccessControl

        Dim objUserAccessControl As EPS.UserAccessControl = Nothing

        Try
            rObjMessage = New MessageObject
            objUserAccessControl = EPSDB.GetUserAccess(rStrSystemCode, GeneralManager.GetCurrentCompanyCode, rStrUserGroupType, rStrUserGroupID, rObjMessage)
        Catch ex As Exception
            Throw
        End Try

        Return objUserAccessControl

    End Function

    Public Shared Function InsertUpdateAccessControl(ByVal rObjAccess As EPS.UserAccessControl) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs access control insertion/updating.                      ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjAccess.Created_By = GeneralManager.GetCurrentUserID
            rObjAccess.LastUpdated_By = GeneralManager.GetCurrentUserID
            Call EPSDB.InsertUpdateAccessControl(rObjAccess, objMessage)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteAccessControl(ByVal rObjAccess As EPS.UserAccessControl) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs access control deletion.                                ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            Call EPSDB.DeleteAccessControl(rObjAccess, objMessage)

            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteUserAccessControl(ByVal rObjAccess As EPS.UserAccessControl) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs access control deletion.                                ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            Call EPSDB.DeleteUserAccessControl(rObjAccess, objMessage)

            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Sub GetPopulateParentControlObjects(ByVal rStrSystemCode As String, ByRef rTreMenu As TreeView, ByVal rStrUserGroupID As String, ByVal rStrUserGroupType As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds menu.                                                      ---
        '---  2. Please note that cache is being used (not yet programmed).                    ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User
        Dim lstUser As List(Of User) = New List(Of User)


        Try

            rObjMessage = New MessageObject()
            lstUser = EPSDB.GetParentControlObjectList(rStrSystemCode, GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rStrUserGroupType, rObjMessage)

            For Each objUser In lstUser

                Dim treNode As TreeNode = New TreeNode(objUser.Object_Desc, objUser.Object_ID)
                treNode.SelectAction = TreeNodeSelectAction.Expand
                treNode.PopulateOnDemand = True
                treNode.ShowCheckBox = True
                If objUser.Access_Value = GeneralManager.GetYesCode Then
                    treNode.Checked = True
                End If
                rTreMenu.Nodes.Add(treNode)

            Next

        Catch ex As Exception
            Throw
        End Try

    End Sub


#End Region
End Class
