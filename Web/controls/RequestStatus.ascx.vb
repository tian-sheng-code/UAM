Imports System.Collections.Generic

Partial Class controls_RequestStatus
  Inherits System.Web.UI.UserControl

#Region "Control Parameters"

  Dim _request_sysno As String = ""
  Dim _request_category As String = ""
  Dim _is_pop_up As Boolean = True

  Public Property Request_SysNo() As String
    Get
      Return _request_sysno
    End Get
    Set(ByVal value As String)
      _request_sysno = value
      txtRequestSysNo.Value = Request_SysNo
    End Set
  End Property

  Public Property Request_Category() As String
    Get
      Return _request_category
    End Get
    Set(ByVal value As String)
      _request_category = value
      txtRequestCategory.Value = Request_Category
    End Set
  End Property
   

  Public Property IsPopUp() As Boolean
    Get
      Return _is_pop_up
    End Get
    Set(ByVal value As Boolean)
      _is_pop_up = value
    End Set
  End Property

  Public ReadOnly Property cssbox() As String
    Get
      Return "color:black;text-align:center;padding:5px;width:110px;height:140px;border: 1px solid #f4b86a;border-bottom-left-radius: 4px; border-top-right-radius: 4px; border-top-left-radius: 4px;  border-bottom-right-radius: 4px;"
    End Get
  End Property

#End Region



#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()
    Call SetAuthorization()
    Call ExecutePageLoad()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblRemarks.Text = Resources.Caption.Remarks


    End If

  End Sub

  Private Sub SetBrowserCompatibility()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all objects are properly set nicely on browsers.          ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.CheckBrowser(Request.Browser) = "IE") Then
      '--- Put special treatment for IE here
    Else
      '--- Put special treatment for Non-IE here
    End If

  End Sub

  Private Sub SetAuthorization()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures enablement of objects are set properly.                   ---
    '-----------------------------------------------------------------------------------------

    'Call CheckRestriction_BrowseMode_Screen()


  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If IsFirstLoad() Then


      Dim strID As String = txtRequestSysNo.Value
      Dim objMessage As MessageObject = New MessageObject()

      Dim lst As List(Of Approval) = ApprovalManager.GetRequestActions(strID, objMessage, "")

      Dim s As StringBuilder = New StringBuilder()
      's.Append(vbTab & Utils.GetCaption("New") & vbTab & vbTab)
      For Each itm As Approval In lst
        Dim strUser As String = itm.Action_ByName
        'If Not String.IsNullOrEmpty(itm.Actual_User_Name) Then
        '  strUser &= " on behalf of " & itm.Actual_User_Name
        'End If
        s.Append(vbTab & itm.Status_Desc & vbTab & strUser & vbTab & itm.Action_Date)
      Next
      'Status
      'Action By Name
      'Action By Date

      ViewState("data") = s.ToString().Replace("""", "\""")
    End If

  End Sub

#End Region

#Region "Sub / Function"
  Protected Function IsFirstLoad() As Boolean
    Return Not IsPostBack And String.IsNullOrEmpty(Request.Params("__EVENTTARGET"))
  End Function


  Public Function GetResultStatus() As String
    Dim objMessage As MessageObject = New MessageObject
    Dim strResult As String = ""
    Dim strTitle As String = ""
    Dim objItemProvider As RequestItem = New RequestItem

    If txtRequestCategory.Value.ToUpper = "ITEM" Then
      Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)
      If objRequestItem.Request_Category = GeneralManager.GetRequestBankToken Then
        txtRequestCategory.Value = "ITEM_" & GeneralManager.GetRequestBankToken
      End If
    End If
    Dim lstFlow As List(Of Approval) = ApprovalManager.GetRequestStatusFlowWithDetails(txtRequestCategory.Value, txtRequestSysNo.Value, GeneralManager.GetUserCulture)

    Dim lstItemProvider As List(Of RequestItem) = New List(Of RequestItem)


    Dim strCurrentStatus As String = ""
    If txtRequestCategory.Value.ToUpper.StartsWith("ITEM") = True Then
      Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)
      strCurrentStatus = objRequestItem.Request_Status
      lstItemProvider = ItemProviderReviewManager.GetItemProviderList(txtRequestSysNo.Value, GeneralManager.GetUserCulture, objMessage)

    Else
      Dim objRequestSystem As SystemAccess = SystemAccessManager.GetRequest(txtRequestSysNo.Value, objMessage)
      If objRequestSystem IsNot Nothing Then strCurrentStatus = objRequestSystem.Request_Status
      If strCurrentStatus = "" Then lstFlow = New List(Of Approval)
    End If

    If strCurrentStatus = GeneralManager.GetRequestStatusRejected Then
      pnlRemarks.Visible = True
      'If rStrRequestCategory.ToUpper = "ITEM" Then
      '  txtRemarks.Width = "1100"
      'Else
      '  txtRemarks.Width = "675"
      'End If

      For i = 0 To lstFlow.Count - 1
        If lstFlow(i).Next_Status = Resources.Caption.Rejected Then
          txtRemarks.Text = lstFlow(i).Action_Remarks
        End If
      Next
    Else
      pnlRemarks.Visible = False
    End If

    Dim strReview As String = GeneralManager.GetGlobalResourceObject("Caption", "Review", GeneralManager.GetUserCulture)
    Dim strBy As String = GeneralManager.GetGlobalResourceObject("Caption", "By", GeneralManager.GetUserCulture) & ": "
    Dim strDate As String = "" ' GeneralManager.GetGlobalResourceObject("Caption", "_Date", GeneralManager.GetUserCulture) & ": "

    If lstFlow.Count > 0 Then strTitle += "<h1>" + GeneralManager.GetGlobalResourceObject("Caption", "FlowStatus", GeneralManager.GetUserCulture) + "</h1><br/>"


        For Each objFlow In lstFlow

            If (strCurrentStatus = GeneralManager.GetRequestStatusNew) And objFlow.Status <> GeneralManager.GetRequestNew Then
                Exit For
            ElseIf objFlow.Status = GeneralManager.GetRequestStatusPendingItemProviderReview And objFlow.Next_Status <> Resources.Caption.Cancelled Then
                If lstItemProvider.Count = 1 Then

                    objItemProvider = lstItemProvider(0)
                    If strResult <> "" Then
                        strResult += "<table cellpadding='0' cellspacing='0' border='0' class='box_request_direction'>"
                        strResult += "<tr>"
                        strResult += "<td><div style='text-align:center;padding:5px;height:140px;vertical-align:middle;'>"
                        strResult += "<table><tr><td style='height:140px;font-size:25px;';vertical-align:middle;>&#8594;</font></td></tr></table>"
                        strResult += "</div></td>"
                        strResult += "</tr></table>"
                    End If
                    strResult += "<table cellpadding='0' cellspacing='0' border='0' class='box_request_wrap'>"
                    strResult += "<tr>"
                    'If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Or objItemProvider.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReject Then
                    If objItemProvider.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReject Then
                        strResult += "<td><div class='box_request_status statusreject'>"
                    ElseIf objItemProvider.Provider_Review_By <> "" Then
                        strResult += "<td><div class='box_request_status'>"
                    ElseIf objFlow.Action = "CURRENT" Then
                        strResult += "<td><div class='box_request_status statuscurrent'>"
                    Else
                        strResult += "<td><div class='box_request_status'>"
                    End If
                    strResult += "<table>"
                    strResult += "<tr><td style='font-weight: bold;height:40px;width:120px'>" + objItemProvider.ItemProvider_Desc + " " + strReview + "</td></tr>"
                    If objItemProvider.Provider_Review_By <> "" Then
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objItemProvider.Provider_Review_Status_Desc + "</br>" + strBy + objItemProvider.Provider_Review_By_Name + "</br>" + strDate + objItemProvider.Provider_Review_Date + "</td></tr>"
                    Else
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objFlow.Previous_Status + "<br/></td></tr>"
                    End If
                    strResult += "</table>"
                    strResult += "</div></td>"
                    strResult += "</tr></table>"
                ElseIf lstItemProvider.Count = 2 Then

                    objItemProvider = lstItemProvider(0)
                    If strResult <> "" Then
                        strResult += "<table cellpadding='0' cellspacing='0' border='0' class='box_request_direction'>"
                        strResult += "<tr>"
                        strResult += "<td><div style='text-align:center;padding:5px;height:240px;vertical-align:middle;'>"
                        strResult += "<table><tr><td style='height:140px;font-size:25px;';vertical-align:middle;>&#8599;</font></td></tr>"
                        strResult += "<tr><td style='height:140px;font-size:25px;';vertical-align:middle;>&#8600;</font></td></tr></table>"
                        strResult += "</div></td>"
                        strResult += "</tr></table>"
                    End If
                    strResult += "<table cellpadding='0' cellspacing='0' border='0' class='box_request_wrap'>"
                    strResult += "<tr>"
                    'If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Or objItemProvider.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReject Then
                    If objItemProvider.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReject Then
                        strResult += "<td><div class='box_request_status statusreject'>"
                    ElseIf objItemProvider.Provider_Review_By <> "" Then
                        strResult += "<td><div class='box_request_status'>"
                    ElseIf objFlow.Action = "CURRENT" Then
                        strResult += "<td><div class='box_request_status statuscurrent'>"
                    Else
                        strResult += "<td><div class='box_request_status'>"
                    End If
                    strResult += "<table>"
                    strResult += "<tr><td style='font-weight: bold;height:40px;width:120px'>" + objItemProvider.ItemProvider_Desc + " " + strReview + "</td></tr>"
                    If objItemProvider.Provider_Review_By <> "" Then
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objItemProvider.Provider_Review_Status_Desc + "</br>" + strBy + objItemProvider.Provider_Review_By_Name + "</br>" + strDate + objItemProvider.Provider_Review_Date + "</td></tr>"
                    Else
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objFlow.Previous_Status + "</td></tr>"
                    End If


                    strResult += "</table>"
                    strResult += "</div></td>"
                    strResult += "</tr>"
                    objItemProvider = lstItemProvider(1)
                    strResult += "<tr>"
                    'If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Or objItemProvider.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReject Then
                    If objItemProvider.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReject Then
                        strResult += "<td><div class='box_request_status statusreject'>"
                    ElseIf objItemProvider.Provider_Review_By <> "" Then
                        strResult += "<td><div class='box_request_status'>"
                    ElseIf objFlow.Action = "CURRENT" Then
                        strResult += "<td><div class='box_request_status statuscurrent'>"
                    Else
                        strResult += "<td><div class='box_request_status'>"
                    End If
                    strResult += "<table>"
                    strResult += "<tr><td style='font-weight: bold;height:40px;width:120px'>" + objItemProvider.ItemProvider_Desc + " " + strReview + "</td></tr>"
                    If objItemProvider.Provider_Review_By <> "" Then
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objItemProvider.Provider_Review_Status_Desc + "</br>" + strBy + objItemProvider.Provider_Review_By_Name + "</br>" + strDate + objItemProvider.Provider_Review_Date + "</td></tr>"
                    Else
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objFlow.Previous_Status + "</td></tr>"
                    End If


                    strResult += "</table>"
                    strResult += "</div></td>"
                    strResult += "</tr>"
                    strResult += "</table>"

                ElseIf lstItemProvider.Count = 3 Then
                    objItemProvider = lstItemProvider(0)
                    If strResult <> "" Then
                        strResult += "<table cellpadding='0' cellspacing='0' border='0' class='box_request_direction'>"
                        strResult += "<tr>"
                        strResult += "<td><div style='text-align:center;padding:5px;height:240px;vertical-align:middle;'>"
                        strResult += "<table><tr><td style='height:140px;font-size:25px;';vertical-align:middle;>&#8599;</font></td></tr>"
                        strResult += "<tr><td style='height:140px;font-size:25px;';vertical-align:middle;>&#8594; </font></td></tr>"
                        strResult += "<tr><td style='height:140px;font-size:25px;';vertical-align:middle;>&#8600;</font></td></tr></table>"
                        strResult += "</div></td>"
                        strResult += "</tr></table>"
                    End If
                    strResult += "<table cellpadding='0' cellspacing='0' border='0' class='box_request_wrap'>"
                    strResult += "<tr>"
                    If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Or objItemProvider.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReject Then
                        strResult += "<td><div class='box_request_status statusreject'>"
                    ElseIf objFlow.Action_By <> "" Then
                        strResult += "<td><div class='box_request_status'>"
                    ElseIf objFlow.Action = "CURRENT" Then
                        strResult += "<td><div class='box_request_status statuscurrent'>"
                    Else
                        strResult += "<td><div class='box_request_status'>"
                    End If
                    strResult += "<table>"
                    strResult += "<tr><td style='font-weight: bold;height:40px;width:120px'>" + objItemProvider.ItemProvider_Desc + " " + strReview + "</td></tr>"
                    If objItemProvider.Provider_Review_By <> "" Then
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objItemProvider.Provider_Review_Status_Desc + "</br>" + strBy + objItemProvider.Provider_Review_By_Name + "</br>" + strDate + objItemProvider.Provider_Review_Date + "</td></tr>"
                    Else
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objFlow.Previous_Status + "</td></tr>"
                    End If


                    strResult += "</table>"
                    strResult += "</div></td>"
                    strResult += "</tr>"
                    objItemProvider = lstItemProvider(1)
                    strResult += "<tr>"
                    If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Or objItemProvider.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReject Then
                        strResult += "<td><div class='box_request_status statusreject'>"
                    ElseIf objItemProvider.Provider_Review_By <> "" Then
                        strResult += "<td><div class='box_request_status'>"
                    ElseIf objFlow.Action = "CURRENT" Then
                        strResult += "<td><div class='box_request_status statuscurrent'>"
                    Else
                        strResult += "<td><div class='box_request_status'>"
                    End If
                    strResult += "<table>"
                    strResult += "<tr><td style='font-weight: bold;height:40px;width:120px'>" + objItemProvider.ItemProvider_Desc + " " + strReview + "</td></tr>"
                    If objItemProvider.Provider_Review_By <> "" Then
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objItemProvider.Provider_Review_Status_Desc + "</br>" + strBy + objItemProvider.Provider_Review_By_Name + "</br>" + strDate + objItemProvider.Provider_Review_Date + "</td></tr>"
                    Else
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objFlow.Previous_Status + "</td></tr>"
                    End If


                    strResult += "</table>"
                    strResult += "</div></td>"
                    strResult += "</tr>"

                    objItemProvider = lstItemProvider(2)
                    strResult += "<tr>"
                    If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Or objItemProvider.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReject Then
                        strResult += "<td><div class='box_request_status statusreject'>"
                    ElseIf objItemProvider.Provider_Review_By <> "" Then
                        strResult += "<td><div class='box_request_status'>"
                    ElseIf objFlow.Action = "CURRENT" Then
                        strResult += "<td><div class='box_request_status statuscurrent'>"
                    Else
                        strResult += "<td><div class='box_request_status'>"
                    End If
                    strResult += "<table>"
                    strResult += "<tr><td style='font-weight: bold;height:40px;width:120px'>" + objItemProvider.ItemProvider_Desc + " " + strReview + "</td></tr>"
                    If objItemProvider.Provider_Review_By <> "" Then
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objItemProvider.Provider_Review_Status_Desc + "</br>" + strBy + objItemProvider.Provider_Review_By_Name + "</br>" + strDate + objItemProvider.Provider_Review_Date + "</td></tr>"
                    Else
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objFlow.Previous_Status + "</td></tr>"
                    End If


                    strResult += "</table>"
                    strResult += "</div></td>"
                    strResult += "</tr>"
                    strResult += "</table>"
                End If
            Else

                Dim height As Integer = 120
                If lstItemProvider.Count > 0 Then
                    height = height * lstItemProvider.Count
                End If
                'FOR OTHER STATUS THAN PENDING ITEM REVIEW
                If strResult <> "" Then
                    strResult += "<table cellpadding='0' cellspacing='0' border='0' class='box_request_direction'>"
                    strResult += "<tr>"
                    strResult += "<td><div style='text-align:center;padding:5px;height:" & height & "px;vertical-align:middle;'>"
                    strResult += "<table><tr>"
                    If objFlow.Status = GeneralManager.GetRequestStatusPendingHODApproval And txtRequestCategory.Value.ToUpper = "ITEM" Then
                        If lstItemProvider.Count = 1 Then
                            strResult += "<tr><td style='height:140px;font-size:25px;';vertical-align:middle;>&#8594;</font></td></tr>"
                        ElseIf lstItemProvider.Count = 2 Then
                            strResult += "<td style='height:140px;font-size:25px;';vertical-align:middle;>&#8600;</font></td></tr>"
                            strResult += "<tr><td style='height:140px;font-size:25px;';vertical-align:middle;>&#8599;</font></td></tr>"
                        ElseIf lstItemProvider.Count = 3 Then
                            strResult += "<td style='height:140px;font-size:25px;';vertical-align:middle;>&#8600;</font></td></tr>"
                            strResult += "<tr><td style='height:140px;font-size:25px;';vertical-align:middle;>&#8594;</font></td></tr>"
                            strResult += "<tr><td style='height:140px;font-size:25px;';vertical-align:middle;>&#8599;</font></td></tr>"
                        Else
                            strResult += "<tr><td style='height:140px;font-size:25px;';vertical-align:middle;>&#8594;</font></td></tr>"
                        End If

                    Else
                        strResult += "<tr><td style='height:" & height & "px;font-size:25px;';vertical-align:middle;>&#8594;</font></td></tr>"
                    End If
                    strResult += "</tr></table>"
                    strResult += "</div></td>"
                    strResult += "</tr></table>"
                End If
                strResult += "<table cellpadding='0' cellspacing='0' border='0' class='box_request_wrap' style='height:" & height & "px';vertical-aligh:middle;>"
                strResult += "<tr>"
                If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Then
                    strResult += "<td><div class='box_request_status statusreject'>"
                ElseIf objFlow.Action_By <> "" Then
                    strResult += "<td><div class='box_request_status'>"
                ElseIf objFlow.Action = "CURRENT" Then
                    strResult += "<td><div class='box_request_status statuscurrent'>"
                Else
                    strResult += "<td><div class='box_request_status'>"
                End If
                strResult += "<table>"
                If objFlow.Action_By <> "" Then
                    If objFlow.Action_By = "DONE" Then
                        strResult += "<tr><td style='font-weight: bold;height:140px;width:120px'>" + objFlow.Status_Desc '+ "</td></tr>"
                        'strResult += "<tr><td ></td></tr>"

                    ElseIf objFlow.Action_ByName = "" And objFlow.Action_Date <> "" Then
                        strResult += "<tr><td style='font-weight: bold;height:40px;width:120px'>" + objFlow.Status_Desc + "</td></tr>"
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objFlow.Next_Status + "</br>" + strDate + objFlow.Action_Date '+ "</td></tr>"
                    ElseIf objFlow.Action_Date = "" Then
                        strResult += "<tr><td style='font-weight: bold;height:40px;width:120px'>" + objFlow.Status_Desc + "</td></tr>"
                        strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objFlow.Next_Status '+ "</td></tr>"
                    Else
                        strResult += "<tr><td style='font-weight: bold;height:40px;width:120px'>" + objFlow.Status_Desc + "</td></tr>"
                        strResult += "<tr><td style='font-weight: normal;'>" + objFlow.Next_Status + "</br>" + strBy + objFlow.Action_ByName + "</br>" + strDate + objFlow.Action_Date '+ "</td></tr>"
                    End If
                Else
                    strResult += "<tr><td style='font-weight: bold;height:40px;width:120px'>" + objFlow.Status_Desc + "</td></tr>"
                    strResult += "<tr><td style='font-weight: normal;height:50px;'>" + objFlow.Previous_Status + "</br>"
                End If

                If objFlow.Status = GeneralManager.GetRequestStatusPendingHandover And txtRequestCategory.Value.ToUpper().StartsWith("ITEM") Then
                    'Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)
                    ' If objFlow.Action = "CURRENT" Then
                    strResult = strResult & "</br><a href=""#"" onclick="""
                    strResult = strResult & "window.open("
                    If Not IsPopUp() Then
                        strResult = strResult & "'popup_pages/HandoverItemList.aspx?"
                    Else
                        strResult = strResult & "'HandoverItemList.aspx?"
                    End If

                    strResult = strResult & "rs=" & txtRequestSysNo.Value & "',"
                    strResult = strResult & "'_blank',"
                    strResult = strResult & "'width=900px,"
                    strResult = strResult & "height=500px,"
                    strResult = strResult & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes, location=no,"
                    strResult = strResult & "left=100px,"
                    strResult = strResult & "top=100px');"""
                    strResult = strResult & ">[view]</a>"

                End If
                strResult += "</td></tr>"
                strResult += "</table>"
                strResult += "</div></td>"
                strResult += "</tr></table>"
                If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Then Exit For
            End If

        Next


        'If lstFlow.Count > 0 Then

        '    strResult += "<div Class='steps'><div Class='steps-body'>"

        '    For Each objFlow In lstFlow

        '        If (strCurrentStatus = GeneralManager.GetRequestStatusNew) And objFlow.Status <> GeneralManager.GetRequestNew Then
        '            Exit For
        '        End If

        '        strResult += "<div Class='step class-step-css-replace'><div Class='steps-header'><div Class='progress'><div Class='progress-bar progress-bar-replace'></div></div></div>"
        '        strResult += "<div class='step-content'>"
        '        strResult += "<h5>" + objFlow.Status_Desc + "</h5>"

        '        If (objFlow.Status = GeneralManager.GetRequestStatusPendingItemProviderReview And objFlow.Next_Status <> Resources.Caption.Cancelled And lstItemProvider.Count > 0) Then
        '            objItemProvider = lstItemProvider.OrderByDescending(Function(a) a.Provider_Review_Date).FirstOrDefault()

        '            objFlow.Action_ByName = objItemProvider.Provider_Review_By_Name
        '            objFlow.Action_Date = objItemProvider.Provider_Review_Date

        '            If objItemProvider.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReject Then
        '                objFlow.Next_Status = Resources.Caption.Rejected
        '            ElseIf objItemProvider.Provider_Review_Status = GeneralManager.GetItemProviderReviewDone Or objItemProvider.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed Then
        '                objFlow.Next_Status = Resources.Caption.Approved
        '            End If

        '        End If


        '        If objFlow.Action_By <> "" Then
        '            If objFlow.Action_By = "DONE" Then

        '            ElseIf objFlow.Action_ByName = "" And objFlow.Action_Date <> "" Then
        '                strResult += "<div>" + objFlow.Next_Status + "</div>"
        '            ElseIf objFlow.Action_Date = "" Then
        '                strResult += "<div>" + objFlow.Next_Status + "</div>"
        '            Else
        '                strResult += "<div>" + objFlow.Next_Status + "</div>"
        '            End If
        '        Else
        '            strResult += "<div>" + objFlow.Previous_Status + "</div>"
        '        End If



        '        If Not (String.IsNullOrEmpty(objFlow.Action_ByName)) Then
        '            strResult += "<div>" + strBy + objFlow.Action_ByName + "</div>"
        '        End If
        '        If Not (String.IsNullOrEmpty(objFlow.Action_Date)) Then
        '            strResult += "<div>" + strDate + objFlow.Action_Date + "</div>"
        '        End If


        '        If objFlow.Status = GeneralManager.GetRequestStatusPendingHandover And txtRequestCategory.Value.ToUpper().StartsWith("ITEM") Then
        '            strResult = strResult & "<div><a href=""#"" onclick="""
        '            strResult = strResult & "window.open("
        '            If Not IsPopUp() Then
        '                strResult = strResult & "'popup_pages/HandoverItemList.aspx?"
        '            Else
        '                strResult = strResult & "'HandoverItemList.aspx?"
        '            End If

        '            strResult = strResult & "rs=" & txtRequestSysNo.Value & "',"
        '            strResult = strResult & "'_blank',"
        '            strResult = strResult & "'width=900px,"
        '            strResult = strResult & "height=500px,"
        '            strResult = strResult & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes, location=no,"
        '            strResult = strResult & "left=100px,"
        '            strResult = strResult & "top=100px');"""
        '            strResult = strResult & ">[view]</a></div>"

        '        End If

        '        strResult += "</div></div>"

        '        If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Then
        '            strResult = Replace(strResult, "class-step-css-replace", "step-terminated")
        '            strResult = Replace(strResult, "progress-bar-replace", "")
        '        ElseIf objFlow.Action_By <> "" Then
        '            strResult = Replace(strResult, "class-step-css-replace", "step-completed")
        '            strResult = Replace(strResult, "progress-bar-replace", "fullbar")
        '        ElseIf objFlow.Action = "CURRENT" Then
        '            strResult = Replace(strResult, "class-step-css-replace", "step-current")
        '            strResult = Replace(strResult, "progress-bar-replace", "")
        '        Else
        '            strResult = Replace(strResult, "class-step-css-replace", "")
        '            strResult = Replace(strResult, "progress-bar-replace", "")
        '        End If



        '        If objFlow.Next_Status = Resources.Caption.Rejected Or objFlow.Next_Status = Resources.Caption.Cancelled Then Exit For

        '    Next

        '    strResult += " </div></div>"
        'End If


        Return strTitle & strResult
    End Function
#End Region


End Class
