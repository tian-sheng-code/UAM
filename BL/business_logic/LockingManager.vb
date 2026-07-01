Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports AjaxControlToolkit
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web

Public Class LockingManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Private Methods"

  Private Shared Sub InsertUpdateLocking(ByVal rObjLocking As Locking, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Standard Insert / Update Locking.                       ---
    '-----------------------------------------------------------------------------------------

    Try
      rObjLocking.User_ID = GeneralManager.GetCurrentUserID
      LockingDB.InsertUpdateLocking(rObjLocking, rObjMessage)
    Catch ex As SqlException
      Throw
    End Try

  End Sub

  Private Shared Sub DeleteLockingSpecificUser(ByVal rObjLocking As Locking, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Deletion of Locking by Specific User.                   ---
    '-----------------------------------------------------------------------------------------

    Try
      rObjMessage = New MessageObject()
      rObjLocking.User_ID = GeneralManager.GetCurrentUserID
      Call LockingDB.DeleteLockingSpecificUser(rObjLocking, rObjMessage)
    Catch ex As Exception
      Throw
    End Try

  End Sub

  Private Shared Sub StartTimerSessionExpiration(ByRef rTmrSessionExpiration As Timer, ByRef rTxtStartSessionExpiration As HiddenField)

    '-----------------------------------------------------------------------------------------
    '---  1. This section starts client's browser expiration timer.                         ---
    '---  2. Deals with client's browser timers, not with Database.                        ---
    '-----------------------------------------------------------------------------------------

    rTmrSessionExpiration.Interval = GeneralManager.GetLockPeriodSecondConfig * 1000
    rTxtStartSessionExpiration.Value = Format(Now, GeneralManager.GetDateTimeFullFormatConfig)
    rTmrSessionExpiration.Enabled = True

  End Sub

  Private Shared Sub StopTimerSessionExpiration(ByRef rTmrSessionExpiration As Timer)

    '-----------------------------------------------------------------------------------------
    '---  1. This section stops client's browser expiration timer.                          ---
    '---  2. Deals with client's browser timers, not with Database.                        ---
    '-----------------------------------------------------------------------------------------

    rTmrSessionExpiration.Enabled = False

  End Sub

  Private Shared Sub StartTimerSessionExtension(ByRef rTmrSessionExtension As Timer)

    '-----------------------------------------------------------------------------------------
    '---  1. This section starts client's browser extension timer.                          ---
    '---  2. Deals with client's browser timers, not with Database.                        ---
    '-----------------------------------------------------------------------------------------

    rTmrSessionExtension.Interval = GeneralManager.GetLockWarningSecondConfig * 1000
    rTmrSessionExtension.Enabled = True

  End Sub

  Private Shared Sub StopTimerSessionExtension(ByRef rTmrSessionExtension As Timer)

    '-----------------------------------------------------------------------------------------
    '---  1. This section stops client's browser extension timer.                           ---
    '---  2. Deals with client's browser timers, not with Database.                        ---
    '-----------------------------------------------------------------------------------------

    rTmrSessionExtension.Enabled = False

  End Sub

  Private Shared Sub ExtendTimerSessionExpiration(ByRef rTmrSessionExpiration As Timer, ByRef rTxtStartSessionExpiration As HiddenField)

    '-----------------------------------------------------------------------------------------
    '---  1. This section extends client's browser timer.                                   ---
    '---  2. Deals with client's browser timers, not with Database.                        ---
    '-----------------------------------------------------------------------------------------

    Dim lngExtensionSecond As Long

    lngExtensionSecond = (GeneralManager.GetLockPeriodSecondConfig - DateDiff(DateInterval.Second, Convert.ToDateTime(rTxtStartSessionExpiration.Value), Now)) + GeneralManager.GetLockExtensionPeriodSecondConfig
    rTmrSessionExpiration.Interval = lngExtensionSecond * 1000
    rTxtStartSessionExpiration.Value = Format(Now, GeneralManager.GetDateTimeFullFormatConfig)
    rTmrSessionExpiration.Enabled = True

  End Sub

#End Region

#Region "Public Methods"

  Public Shared Function GetLockings(ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Locking)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds locking browse.                                                ---
    '-----------------------------------------------------------------------------------------

    Dim lstLocking As List(Of Locking) = New List(Of Locking)

    Try
      rObjMessage = New MessageObject()
      lstLocking = LockingDB.GetLockings(GeneralManager.GetCurrentCompanyCode, rStrSectionID, rStrRecordID, rStrUserID, rStrUserName, rObjMessage, rStrSort)
      Return lstLocking
    Catch ex As Exception
      Return lstLocking
      Throw
    End Try

  End Function

  Public Shared Function GetLocking(ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByRef rObjMessage As MessageObject) As Locking

    '-----------------------------------------------------------------------------------------
    '---  1. This section checks whether or not a record is being locked.                   ---
    '---  2. Grace Period is to ensure for full release before other user can edit.        ---
    '---  3. When lock is already expired, then delete the lock.                           ---
    '---  4. When user has abnormal exit, then user can edit and relock the record again   ---
    '---     as long as his/her session is still within allowable period. When this        ---
    '---     happens, the user will get full session period (reset from the beginning).    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim lngLockPeriodInSecond As Long = 0
    Dim lngLockGraceInSecond As Long = 0
    Dim dteProjectedLock As DateTime

    Try

      rObjMessage = New MessageObject()
      objLocking = LockingDB.GetLocking(GeneralManager.GetCurrentCompanyCode, rStrSectionID, rStrRecordID, rObjMessage)

      If (objLocking IsNot Nothing) Then

        lngLockPeriodInSecond = GeneralManager.GetLockPeriodSecondConfig
        lngLockGraceInSecond = GeneralManager.GetLockGraceSecondConfig
        dteProjectedLock = DateAdd(DateInterval.Second, lngLockPeriodInSecond + lngLockGraceInSecond, Convert.ToDateTime(objLocking.Locked_Date))

        '--- check expiry date
        If (dteProjectedLock < Now) Then '--- if already expired, then delete record
          Call LockingManager.DeleteLockingRegardlessUser(objLocking, rObjMessage)
          objLocking = Nothing
        End If
        '--- end of checking expiry date

        '--- check previous user
        If (objLocking IsNot Nothing) Then
          If (objLocking.User_ID = GeneralManager.GetCurrentUserID) Then '--- still can continue previous session as long as exists
            objLocking.Using_Previous_Session = "Y"
          End If
        End If
        '--- end of checking previous user

      End If

      Return objLocking
    Catch ex As Exception
      Return objLocking
      Throw
    End Try

  End Function

  Public Shared Sub DeleteLockingRegardlessUser(ByVal rObjLocking As Locking, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Deletion of Locking Regardless User.                    ---
    '---  2. It is Public Shared because it is called when user tries to delete a record.  ---
    '-----------------------------------------------------------------------------------------

    Try
      rObjMessage = New MessageObject()
      rObjLocking.User_ID = GeneralManager.GetCurrentUserID
      Call LockingDB.DeleteLockingRegardlessUser(rObjLocking, rStrConnString, rObjMessage)
      Call LockingManager.AssignSessionLock("", "", "")
    Catch ex As Exception
      Throw
    End Try

  End Sub


  Public Shared Sub DeleteLockingRegardlessUser(ByVal rObjLocking As Locking, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Deletion of Locking Regardless User.                    ---
    '---  2. It is Public Shared because it is called when user tries to delete a record.  ---
    '-----------------------------------------------------------------------------------------

    Try
      rObjMessage = New MessageObject()
      Call DeleteLockingRegardlessUser(rObjLocking, GeneralManager.GetConnectionString, rObjMessage)
    Catch ex As Exception
      Throw
    End Try

  End Sub


  Public Shared Sub DeleteExpiredLockings(ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Deletion of all locks that are expired                  ---
    '-----------------------------------------------------------------------------------------

    Try
      rObjMessage = New MessageObject()
      Call LockingDB.DeleteExpiredLockings(rObjMessage)
    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub DeleteLocking(ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes locking based on Section_Id, Record_ID and User_ID       ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As New Locking

    Try
      rObjMessage = New MessageObject()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rStrSectionID
      objLocking.Record_ID = rStrRecordID
      objLocking.User_ID = rStrUserID
      Call LockingDB.DeleteLockingSpecificUser(objLocking, rObjMessage)
    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub UnlockRecord(ByVal rStrCompanyCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByRef rTmrSessionExpiration As Timer, ByRef rTmrSessionExtension As Timer, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs record unlocking.                                        ---
    '---  2. Called when a user needs to unlock a record                                   ---
    '---  3. Deals with Database, not with client's browser timers.                        ---
    '---  4. This section will deactivate client's browser timers.                          ---
    '-----------------------------------------------------------------------------------------

    Try

      Dim objLocking As Locking = Nothing
      rObjMessage = New MessageObject()

      objLocking = New Locking
      objLocking.Company_Code = rStrCompanyCode
      objLocking.Section_ID = rStrSectionID
      objLocking.Record_ID = rStrRecordID
      objLocking.Action = "DELETE"
      Call LockingManager.DeleteLockingSpecificUser(objLocking, rObjMessage)
      Call LockingManager.StopTimerSessionExpiration(rTmrSessionExpiration)
      Call LockingManager.StopTimerSessionExtension(rTmrSessionExtension)
      Call LockingManager.AssignSessionLock("", "", "")
    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub LockRecord(ByVal rStrCompanyCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByRef rTmrSessionExpiration As Timer, ByRef rTmrSessionExtension As Timer, ByRef rTxtStartSessionExpiration As HiddenField, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs record locking.                                          ---
    '---  2. Called when a user needs to lock a record                                     ---
    '---  3. Deals with Database, not with client's browser timers.                        ---
    '---  4. This section will activate client's browser timers.                            ---
    '-----------------------------------------------------------------------------------------

    Try

      Dim strReturn As String = ""
      Dim objLocking As Locking = Nothing

      rObjMessage = New MessageObject()
      objLocking = New Locking
      objLocking.Company_Code = rStrCompanyCode
      objLocking.Section_ID = rStrSectionID
      objLocking.Record_ID = rStrRecordID
      objLocking.Action = "INSERT"
      Call LockingManager.InsertUpdateLocking(objLocking, rObjMessage)

      Call LockingManager.StartTimerSessionExpiration(rTmrSessionExpiration, rTxtStartSessionExpiration)
      Call LockingManager.StartTimerSessionExtension(rTmrSessionExtension)
      Call LockingManager.AssignSessionLock(rStrSectionID, rStrRecordID, rTxtStartSessionExpiration.Value)

    Catch ex As Exception
      Throw
    End Try

  End Sub

  Private Shared Sub ContinueTimerSessionExtension(ByRef rTmrSessionExtension As Timer, ByRef rTxtStartSessionExpiration As HiddenField)

    '-----------------------------------------------------------------------------------------
    '---  1. This section start client's browser timer based on previous time calculation  ---
    '---  2. Deals with client's browser timers, not with Database.                        ---
    '-----------------------------------------------------------------------------------------

    Dim lngExtensionSecond As Long

    lngExtensionSecond = (GeneralManager.GetLockWarningSecondConfig - DateDiff(DateInterval.Second, Convert.ToDateTime(rTxtStartSessionExpiration.Value), Now))
    If lngExtensionSecond <= 0 Then
      rTmrSessionExtension.Enabled = False
    Else
      rTmrSessionExtension.Interval = lngExtensionSecond * 1000
      rTmrSessionExtension.Enabled = True
    End If

  End Sub

  Private Shared Sub ContinueTimerSessionExpiration(ByRef rTmrSessionExpiration As Timer, ByRef rTxtStartSessionExpiration As HiddenField)

    '-----------------------------------------------------------------------------------------
    '---  1. This section start client's browser timer based on previous time calculation  ---
    '---  2. Deals with client's browser timers, not with Database.                        ---
    '-----------------------------------------------------------------------------------------

    Dim lngExtensionSecond As Long

    lngExtensionSecond = (GeneralManager.GetLockPeriodSecondConfig - DateDiff(DateInterval.Second, Convert.ToDateTime(rTxtStartSessionExpiration.Value), Now))
    If lngExtensionSecond <= 0 Then
      lngExtensionSecond = 1
    End If
    rTmrSessionExpiration.Interval = lngExtensionSecond * 1000
    rTmrSessionExpiration.Enabled = True

  End Sub

  Public Shared Sub ContinueLockRecord(ByVal rStrCompanyCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByRef rTmrSessionExpiration As Timer, ByRef rTmrSessionExtension As Timer, ByRef rTxtStartSessionExpiration As HiddenField, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs record locking reactivation from previous screen.       ---
    '---  2. Called when a user accesses a record previously locked by the same user       ---
    '---     on parent/child form                                                          ---
    '---  3. This section will activate client's browser timer                             ---
    '---     (Continue the timer from the previous screen                                  ---
    '-----------------------------------------------------------------------------------------

    Try
      rTxtStartSessionExpiration.Value = HttpContext.Current.Session("gSessionLogin").LockedStarting_Time
      rObjMessage = New MessageObject()

      If HttpContext.Current Is Nothing Then Exit Sub
      Call LockingManager.ContinueTimerSessionExpiration(rTmrSessionExpiration, rTxtStartSessionExpiration)
      Call LockingManager.ContinueTimerSessionExtension(rTmrSessionExtension, rTxtStartSessionExpiration)

    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub ExtendLockRecord(ByVal rStrCompanyCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByRef rTmrSessionExpiration As Timer, ByRef rTxtStartSessionExpiration As HiddenField, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs record locking (extension).                              ---
    '---  2. Called when a user extends a locked record within the allowable time period.  ---
    '---  3. Deals with Database, not with client's browser timers.                        ---
    '---  4. This section will reset client's browser expiration timer.                     ---
    '-----------------------------------------------------------------------------------------

    Try

      Dim objLocking As Locking = Nothing

      rObjMessage = New MessageObject()
      objLocking = New Locking
      objLocking.Company_Code = rStrCompanyCode
      objLocking.Section_ID = rStrSectionID
      objLocking.Record_ID = rStrRecordID
      objLocking.Extension_Second = GeneralManager.GetLockExtensionPeriodSecondConfig
      objLocking.Action = "UPDATE"
      Call LockingManager.InsertUpdateLocking(objLocking, rObjMessage)
      Call LockingManager.ExtendTimerSessionExpiration(rTmrSessionExpiration, rTxtStartSessionExpiration)
      Call LockingManager.AssignSessionLock(rStrSectionID, rStrRecordID, rTxtStartSessionExpiration.Value)

    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub ReactivatePreviousLockRecord(ByVal rStrCompanyCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByRef rTmrSessionExpiration As Timer, ByRef rTmrSessionExtension As Timer, ByRef rTxtStartSessionExpiration As HiddenField, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs record locking reactivation.                             ---
    '---  2. Called when a user accesses a record previously locked by the same user       ---
    '---     within the allowable time period.                                             ---
    '---  3. Deals with Database, not with client's browser timers.                        ---
    '---  4. This section will activate client's browser timers.                            ---
    '-----------------------------------------------------------------------------------------

    Try

      Dim objLocking As Locking = Nothing
      rObjMessage = New MessageObject()

      objLocking = New Locking
      objLocking.Company_Code = rStrCompanyCode
      objLocking.Section_ID = rStrSectionID
      objLocking.Record_ID = rStrRecordID
      objLocking.Action = "REACTIVATE"
      Call LockingManager.InsertUpdateLocking(objLocking, rObjMessage)

      Call LockingManager.StartTimerSessionExpiration(rTmrSessionExpiration, rTxtStartSessionExpiration)
      Call LockingManager.StartTimerSessionExtension(rTmrSessionExtension)
      Call LockingManager.AssignSessionLock(rStrSectionID, rStrRecordID, rTxtStartSessionExpiration.Value)

    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Function GetLockingObjectProperty() As Locking

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of locking property.               ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing

    objLocking = New Locking
    objLocking.Section_ID = "LOCKING"

    Return objLocking

  End Function

  Public Shared Sub AssignSessionLock(ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByVal rStrLockedTime As String)
    If HttpContext.Current Is Nothing Then Exit Sub
        Try
            HttpContext.Current.Session("gSessionLogin").LockedSection_ID = rStrSectionID
            HttpContext.Current.Session("gSessionLogin").LockedSection_Key = rStrRecordID
            HttpContext.Current.Session("gSessionLogin").LockedStarting_Time = rStrLockedTime
        Catch ex As Exception

        End Try


    End Sub

  Public Shared Sub SetShowHideMenu(ByRef rObjControls As MasterPage, ByVal rBlnEnabled As Boolean)
    Dim pnlTop As Panel = CType(rObjControls.FindControl("mnuMasterMenuTop").Controls(0), Panel)
    pnlTop.Visible = rBlnEnabled


    Dim pnlContent As Panel = CType(rObjControls.FindControl("pnlContent"), Panel)
    pnlContent.CssClass = "cssContentWithoutMenu"

    'Dim treMenu As TreeView = CType(rObjControls.FindControl("mnuMasterMenuLeft").FindControl("treMenu"), TreeView)
    'treMenu.Enabled = rBlnEnabled
  End Sub



  Public Shared Sub SetEnableDisableMenu(ByRef rObjControls As MasterPage, ByVal rBlnEnabled As Boolean)
    Dim pnlTop As Panel = CType(rObjControls.FindControl("mnuMasterMenuTop").Controls(0), Panel)
    pnlTop.Enabled = rBlnEnabled

    Dim mnu As System.Web.UI.WebControls.Menu = pnlTop.FindControl("pnl").FindControl("mnuMain")
    mnu.Enabled = rBlnEnabled

    'Dim treMenu As TreeView = CType(rObjControls.FindControl("mnuMasterMenuLeft").FindControl("treMenu"), TreeView)
    'treMenu.Enabled = rBlnEnabled
  End Sub

  Public Shared Sub SetEnableDisableObjectOnForm(ByRef rObjControls As Control, ByVal rBlnEnabled As Boolean)
    'For disable/enable the control depends on the mode
    For Each ctlObj As Control In rObjControls.Controls
      If TypeOf ctlObj Is ContentPlaceHolder Then
        Dim obj As ContentPlaceHolder = CType(ctlObj, ContentPlaceHolder)
      ElseIf TypeOf ctlObj Is TextBox Then
        'For textbox, capture the original color, or return original color
        Dim obj As TextBox = CType(ctlObj, TextBox)
        If rBlnEnabled = True Then
          If obj.HasAttributes() Then
            If obj.Attributes("BackupColor") IsNot Nothing Then
              obj.BackColor = System.Drawing.Color.FromName(obj.Attributes("BackupColor"))
            End If
            If obj.Attributes("BackupReadOnly") IsNot Nothing Then
              obj.ReadOnly = obj.Attributes("BackupReadOnly")
              obj.Attributes.Remove("BackupReadOnly")
            End If
          End If
        Else
          obj.Attributes.Add("BackupColor", obj.BackColor.Name)
          obj.BackColor = Drawing.Color.LightGray
          obj.Attributes.Add("BackupReadOnly", obj.ReadOnly)
          obj.ReadOnly = Not rBlnEnabled
        End If

      ElseIf TypeOf ctlObj Is RadioButton Then
        'For Radio Button
        Dim obj As RadioButton = CType(ctlObj, RadioButton)
        If obj.HasAttributes() Then
          If obj.Attributes("BackupReadOnly") IsNot Nothing Then
            obj.Enabled = obj.Attributes("BackupReadOnly")
            obj.Attributes.Remove("BackupReadOnly")
          End If
        Else
          obj.Attributes.Add("BackupReadOnly", obj.Enabled)
          obj.Enabled = rBlnEnabled
        End If
      ElseIf TypeOf ctlObj Is CheckBox Then
        'For Check Box
        Dim obj As CheckBox = CType(ctlObj, CheckBox)
        If obj.HasAttributes() Then
          If obj.Attributes("BackupReadOnly") IsNot Nothing Then
            obj.Enabled = obj.Attributes("BackupReadOnly")
            obj.Attributes.Remove("BackupReadOnly")
          Else
            obj.Attributes.Add("BackupReadOnly", obj.Enabled)
            obj.Enabled = rBlnEnabled
          End If
        Else
          obj.Attributes.Add("BackupReadOnly", obj.Enabled)
          obj.Enabled = rBlnEnabled
        End If
      ElseIf TypeOf ctlObj Is DropDownList Then
        'For DropDownList
        Dim obj As DropDownList = CType(ctlObj, DropDownList)

        If rBlnEnabled = True Then
          If obj.HasAttributes() Then
            If obj.Attributes("BackupColor") IsNot Nothing Then
              obj.BackColor = System.Drawing.Color.FromName(obj.Attributes("BackupColor"))
            End If
            If obj.Attributes("BackupReadOnly") IsNot Nothing Then
              obj.Enabled = obj.Attributes("BackupReadOnly")
              obj.Attributes.Remove("BackupReadOnly")
            End If
          End If
        Else
          obj.Attributes.Add("BackupColor", obj.BackColor.Name)
          obj.BackColor = Drawing.Color.LightGray
          obj.Attributes.Add("BackupReadOnly", obj.Enabled)
          obj.Enabled = rBlnEnabled
        End If
      ElseIf TypeOf ctlObj Is GridView Then
        'For Grid View
        Dim obj As GridView = CType(ctlObj, GridView)
        If obj.HasAttributes() Then
          If obj.Attributes("BackupReadOnly") IsNot Nothing Then
            obj.Enabled = obj.Attributes("BackupReadOnly")
            obj.Attributes.Remove("BackupReadOnly")
          End If
        Else
          obj.Attributes.Add("BackupReadOnly", obj.Enabled)
          obj.Enabled = rBlnEnabled
        End If
      ElseIf TypeOf ctlObj Is AjaxControlToolkit.CalendarExtender Then
        'For Calendar Extender (Ajax Toolkit)
        Dim obj As AjaxControlToolkit.CalendarExtender = CType(ctlObj, AjaxControlToolkit.CalendarExtender)
        obj.Enabled = rBlnEnabled
      ElseIf TypeOf ctlObj Is UserControl Then
        Dim obj As UserControl = CType(ctlObj, UserControl)
        If obj.TemplateControl.ToString().Contains("textboxpopup") Then
          obj.Visible = rBlnEnabled
        End If

      End If
      If ctlObj.Controls.Count > 0 Then
        'To repeat for all the control inside the current control
        SetEnableDisableObjectOnForm(ctlObj, rBlnEnabled)
      End If
    Next
  End Sub

  Public Shared Sub LockInput(ByRef rCtrl As Control)
    Dim lstCtrl As List(Of Control) = New List(Of Control)
    lstCtrl.Add(rCtrl)

    While lstCtrl.Count > 0
      Dim objCtrl As Control = lstCtrl(0)
      lstCtrl.RemoveAt(0)
      If TypeOf (objCtrl) Is TextBox Then
        Dim txt As TextBox = CType(objCtrl, TextBox)
        txt.ReadOnly = True
        txt.CssClass = "cssTextBoxReadOnly"
      ElseIf TypeOf (objCtrl) Is DropDownList Then
        Dim lst As DropDownList = CType(objCtrl, DropDownList)
        lst.Enabled = False
        lst.CssClass = "cssDropdownReadOnly"
      ElseIf TypeOf (objCtrl) Is CheckBox Then
        Dim chk As CheckBox = CType(objCtrl, CheckBox)
        chk.Enabled = False
        chk.CssClass = "cssCheckBoxReadOnly"
      ElseIf TypeOf (objCtrl) Is CalendarExtender Then
        Dim cal As CalendarExtender = CType(objCtrl, CalendarExtender)
        cal.Enabled = False
      End If

      For Each objChildCtrl As Control In objCtrl.Controls
        lstCtrl.Add(objChildCtrl)
      Next
    End While
  End Sub

#End Region

End Class
