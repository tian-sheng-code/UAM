Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Web
Imports System.Web.UI.WebControls
Imports System.Web.UI


Public Class StandardLockingManager
#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Private Methods"

  Private Shared Sub InsertUpdateLocking(ByVal rStrSystemCode As String, ByVal rObjLocking As Locking, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Standard Insert / Update Locking.                       ---
    '-----------------------------------------------------------------------------------------

    Try
      rObjLocking.User_ID = GeneralManager.GetCurrentUserID
      StandardLockingDB.InsertUpdateLocking(rStrSystemCode, rObjLocking, rObjMessage)
    Catch ex As SqlException
      Throw
    End Try

  End Sub

  Private Shared Sub DeleteLockingSpecificUser(ByVal rStrSystemCode As String, ByVal rObjLocking As Locking, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Deletion of Locking by Specific User.                   ---
    '-----------------------------------------------------------------------------------------

    Try
      rObjMessage = New MessageObject()
      rObjLocking.User_ID = GeneralManager.GetCurrentUserID
      Call StandardLockingDB.DeleteLockingSpecificUser(rStrSystemCode, rObjLocking, rObjMessage)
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
    rTxtStartSessionExpiration.Value = Now
    rTmrSessionExpiration.Enabled = True

  End Sub

#End Region

#Region "Public Methods"

  Public Shared Function GetLockings(ByVal rStrSystemCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Locking)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds locking browse.                                                ---
    '-----------------------------------------------------------------------------------------

    Dim lstLocking As List(Of Locking) = New List(Of Locking)

    Try
      rObjMessage = New MessageObject()
      lstLocking = StandardLockingDB.GetLockings(rStrSystemCode, GeneralManager.GetCurrentCompanyCode, rStrSectionID, rStrRecordID, rStrUserID, rStrUserName, rObjMessage, rStrSort)
      Return lstLocking
    Catch ex As Exception
      Return lstLocking
      Throw
    End Try

  End Function

  Public Shared Function GetLocking(ByVal rStrSystemCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByRef rObjMessage As MessageObject) As Locking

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
      objLocking = StandardLockingDB.GetLocking(rStrSystemCode, GeneralManager.GetCurrentCompanyCode, rStrSectionID, rStrRecordID, rObjMessage)

      If (objLocking IsNot Nothing) Then

        lngLockPeriodInSecond = GeneralManager.GetLockPeriodSecondConfig
        lngLockGraceInSecond = GeneralManager.GetLockGraceSecondConfig
        dteProjectedLock = DateAdd(DateInterval.Second, lngLockPeriodInSecond + lngLockGraceInSecond, Convert.ToDateTime(objLocking.Locked_Date))

        '--- check expiry date
        If (dteProjectedLock < Now) Then '--- if already expired, then delete record
          Call StandardLockingManager.DeleteLockingRegardlessUser(rStrSystemCode, objLocking, rObjMessage)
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

  Public Shared Sub DeleteLockingRegardlessUser(ByVal rStrSystemCode As String, ByVal rObjLocking As Locking, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Deletion of Locking Regardless User.                    ---
    '---  2. It is Public Shared because it is called when user tries to delete a record.  ---
    '-----------------------------------------------------------------------------------------

    Try
      rObjMessage = New MessageObject()
      rObjLocking.User_ID = GeneralManager.GetCurrentUserID
      Call StandardLockingDB.DeleteLockingRegardlessUser(rStrSystemCode, rObjLocking, rObjMessage)
      Call StandardLockingManager.AssignSessionLock("", "", "")
    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub DeleteExpiredLockings(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Deletion of all locks that are expired                  ---
    '-----------------------------------------------------------------------------------------

    Try
      rObjMessage = New MessageObject()
      Call StandardLockingDB.DeleteExpiredLockings(rStrSystemCode, rObjMessage)
    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub DeleteLocking(ByVal rStrSystemCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject)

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
      Call StandardLockingDB.DeleteLockingSpecificUser(rStrSystemCode, objLocking, rObjMessage)
    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub UnlockRecord(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByRef rTmrSessionExpiration As Timer, ByRef rTmrSessionExtension As Timer, ByRef rObjMessage As MessageObject)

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
      Call StandardLockingManager.DeleteLockingSpecificUser(rStrSystemCode, objLocking, rObjMessage)
      Call StandardLockingManager.StopTimerSessionExpiration(rTmrSessionExpiration)
      Call StandardLockingManager.StopTimerSessionExtension(rTmrSessionExtension)
      Call StandardLockingManager.AssignSessionLock("", "", "")
    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub LockRecord(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByRef rTmrSessionExpiration As Timer, ByRef rTmrSessionExtension As Timer, ByRef rTxtStartSessionExpiration As HiddenField, ByRef rObjMessage As MessageObject)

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
      Call StandardLockingManager.InsertUpdateLocking(rStrSystemCode, objLocking, rObjMessage)

      Call StandardLockingManager.StartTimerSessionExpiration(rTmrSessionExpiration, rTxtStartSessionExpiration)
      Call StandardLockingManager.StartTimerSessionExtension(rTmrSessionExtension)
      Call StandardLockingManager.AssignSessionLock(rStrSectionID, rStrRecordID, rTxtStartSessionExpiration.Value)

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

      Call StandardLockingManager.ContinueTimerSessionExpiration(rTmrSessionExpiration, rTxtStartSessionExpiration)
      Call StandardLockingManager.ContinueTimerSessionExtension(rTmrSessionExtension, rTxtStartSessionExpiration)

    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub ExtendLockRecord(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByRef rTmrSessionExpiration As Timer, ByRef rTxtStartSessionExpiration As HiddenField, ByRef rObjMessage As MessageObject)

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
      Call StandardLockingManager.InsertUpdateLocking(rStrSystemCode, objLocking, rObjMessage)
      Call StandardLockingManager.ExtendTimerSessionExpiration(rTmrSessionExpiration, rTxtStartSessionExpiration)
      Call StandardLockingManager.AssignSessionLock(rStrSectionID, rStrRecordID, rTxtStartSessionExpiration.Value)

    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Sub ReactivatePreviousLockRecord(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrSectionID As String, ByVal rStrRecordID As String, ByRef rTmrSessionExpiration As Timer, ByRef rTmrSessionExtension As Timer, ByRef rTxtStartSessionExpiration As HiddenField, ByRef rObjMessage As MessageObject)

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
      Call StandardLockingManager.InsertUpdateLocking(rStrSystemCode, objLocking, rObjMessage)

      Call StandardLockingManager.StartTimerSessionExpiration(rTmrSessionExpiration, rTxtStartSessionExpiration)
      Call StandardLockingManager.StartTimerSessionExtension(rTmrSessionExtension)
      Call StandardLockingManager.AssignSessionLock(rStrSectionID, rStrRecordID, rTxtStartSessionExpiration.Value)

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

    HttpContext.Current.Session("gSessionLogin").LockedSection_ID = rStrSectionID
    HttpContext.Current.Session("gSessionLogin").LockedSection_Key = rStrRecordID
    HttpContext.Current.Session("gSessionLogin").LockedStarting_Time = rStrLockedTime

  End Sub

  Public Shared Sub SetEnableDisableMenu(ByRef rObjControls As MasterPage, ByVal rBlnEnabled As Boolean)
    Dim pnlTop As Panel = CType(rObjControls.FindControl("mnuMasterMenuTop").Controls(0), Panel)
    pnlTop.Enabled = rBlnEnabled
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
            ElseIf TypeOf ctlObj Is CheckBoxList Then
                'For CheckboxList
                Dim obj As CheckBoxList = CType(ctlObj, CheckBoxList)
                If rBlnEnabled = True Then
                    obj.Enabled = rBlnEnabled
                    If obj.HasAttributes() Then
                        If obj.Attributes("BackupColor") IsNot Nothing Then
                            obj.BackColor = System.Drawing.Color.FromName(obj.Attributes("BackupColor"))
                        End If

                        If obj.Attributes("BackupReadOnly") IsNot Nothing Then
                            obj.Enabled = Boolean.Parse(obj.Attributes("BackupReadOnly"))  ' Convert string to boolean
                            obj.Attributes.Remove("BackupReadOnly")


                        End If

                    End If
                Else
                    'obj.Attributes.Add("BackupColor", obj.BackColor.Name)
                    'obj.BackColor = Drawing.Color.LightGray
                    'obj.Attributes.Add("BackupReadOnly", obj.Enabled)
                    obj.Enabled = rBlnEnabled
                End If

            ElseIf TypeOf ctlObj Is AjaxControlToolkit.CalendarExtender Then
                'For Calendar Extender (Ajax Toolkit)
                Dim obj As AjaxControlToolkit.CalendarExtender = CType(ctlObj, AjaxControlToolkit.CalendarExtender)
                obj.Enabled = rBlnEnabled
            End If
            If ctlObj.Controls.Count > 0 Then
                'To repeat for all the control inside the current control
                SetEnableDisableObjectOnForm(ctlObj, rBlnEnabled)
            End If
        Next
    End Sub

#End Region


End Class
