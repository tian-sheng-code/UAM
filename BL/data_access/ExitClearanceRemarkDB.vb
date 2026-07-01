Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class ExitClearanceRemarkDB

#Region "Private Functions"

#End Region

#Region "Public Functions (Exit Clearance Remark)"

    Public Shared Function GetExitClearanceRemarks(ByVal rStrCompanyCode As String, ByVal rStrExitClearanceSysNo As String, ByRef rObjMessage As MessageObject) As List(Of ExitClearanceRemark)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Exit Clearance Remarks 
        '-----------------------------------------------------------------------------------------

        Dim lstExitClearanceRemark As List(Of ExitClearanceRemark) = New List(Of ExitClearanceRemark)
        Dim objExitClearanceRemark As ExitClearanceRemark = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lsHandoverItem As List(Of HandoverItem) = Nothing
        Dim strSQL As String = ""


        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select c.Emp_ID, a.*, b.description as ExitClearanceHandler_Desc,b.ItemProvider_Code, AutoClearance, Sequence "
            'strSQL = strSQL & "       TotalPendingItem = (Select count(1) FROM Handover_Item_Detail dh "
            'strSQL = strSQL & "           Left Join Handover_Item_Head hh ON dh.company_code = hh.company_code and dh.Handover_SysNo = hh.Handover_SysNo  and hh.Status=@HandoverItemHead_Status "
            'strSQL = strSQL & "           Left Join Request_Item_Head rh ON hh.company_code = rh.company_code and hh.request_sysno = rh.request_sysno "
            'strSQL = strSQL & "           left join Request_Item_BankToken RIB on RIB.request_sysno  = rh.request_sysno  "
            'strSQL = strSQL & "           Where  "
            'strSQL = strSQL & "           a.ExitClearanceHandler_Code = case when isnull(RIB.type,'') = 'Payroll'    then 'CORSECP' when isnull(RIB.type,'') = 'Non-Payroll' then 'CORSEC' when isnull(RIB.type,'') = '' and (a.ExitClearanceHandler_Code = 'CORSECP') then '' else a.ExitClearanceHandler_Code end "
            'strSQL = strSQL & "           and hh.company_code = a.company_code and rh.Emp_id =c.Emp_id and HandoverItemDetail_Status IN (select code from SYS_HandoverItemDetailStatus where NextStatus <> '' and Code Not In ('',@StatusCancel)) and hh.ItemProvider_Code = b.ItemProvider_Code), "
            'strSQL = strSQL & "           ,Handover_SysNo = Isnull((Select top 1 dh.Handover_SysNo FROM Handover_Item_Detail dh "
            'strSQL = strSQL & "           Left Join Handover_Item_Head hh ON dh.company_code = hh.company_code and dh.Handover_SysNo = hh.Handover_SysNo   and hh.Status=@HandoverItemHead_Status "
            'strSQL = strSQL & "           Left Join Request_Item_Head rh ON hh.company_code = rh.company_code and hh.request_sysno = rh.request_sysno "
            'strSQL = strSQL & "           left join Request_Item_BankToken RIB on RIB.request_sysno  = rh.request_sysno  "
            'strSQL = strSQL & "           Where  "
            'strSQL = strSQL & "           a.ExitClearanceHandler_Code = case when isnull(RIB.type,'') = 'Payroll'    then 'CORSECP' when isnull(RIB.type,'') = 'Non-Payroll' then 'CORSEC' when isnull(RIB.type,'') = '' and (a.ExitClearanceHandler_Code = 'CORSECP') then '' else a.ExitClearanceHandler_Code end "
            'strSQL = strSQL & "           and hh.company_code = a.company_code and rh.Emp_id =c.Emp_id and HandoverItemDetail_Status  IN (select code from SYS_HandoverItemDetailStatus where NextStatus <> '' and Code Not In ('',@StatusCancel)) and hh.ItemProvider_Code = b.ItemProvider_Code),'') "
            strSQL = strSQL & "From   ExitClearance_Remark a "
            strSQL = strSQL & "Left Join SYS_ExitClearanceHandler b ON a.company_code = b.company_code and a.ExitClearanceHandler_Code = b.code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Left Join ExitClearance_Head c ON a.company_code = c.company_code and a.ExitClearance_SysNo = c.ExitClearance_SysNo "
            strSQL = strSQL & "Where  (a.Company_Code   = @company_code) and "
            strSQL = strSQL & "       (a.ExitClearance_SysNo  = @exitclearance_sysno) "
            strSQL = strSQL & "order by sequence "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = rStrExitClearanceSysNo
            sqlCmd.Parameters.Add("@StatusCancel", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemDetailStatusCancel
            sqlCmd.Parameters.Add("@HandoverItemHead_Status", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemStatusActive
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)


            While sqlReader.Read()

                objExitClearanceRemark = New ExitClearanceRemark

                objExitClearanceRemark.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objExitClearanceRemark.ExitClearance_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_SysNo"))
                objExitClearanceRemark.ExitClearanceHandler_Code = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceHandler_Code"))
                objExitClearanceRemark.ExitClearanceHandler_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceHandler_Desc"))
                objExitClearanceRemark.AutoClearance = sqlReader.GetString(sqlReader.GetOrdinal("AutoClearance"))
                objExitClearanceRemark.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If objExitClearanceRemark.Status = GeneralManager.GetYesCode Then
                    objExitClearanceRemark.Status_Desc = Resources.Caption.Clear.ToUpper()
                Else
                    objExitClearanceRemark.Status_Desc = Resources.Caption.Pending.ToUpper()
                End If
                objExitClearanceRemark.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                objExitClearanceRemark.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))

                'objExitClearanceRemark.HandOver_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Handover_SysNo"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Cleared_By")).Equals(DBNull.Value)) Then
                    objExitClearanceRemark.Cleared_By = sqlReader.GetString(sqlReader.GetOrdinal("Cleared_By"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Cleared_Date")).Equals(DBNull.Value)) Then
                    objExitClearanceRemark.Cleared_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Cleared_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                End If



                objExitClearanceRemark.TotalPendingItems = 0
                objExitClearanceRemark.HandOver_SysNo = ""

                If (lsHandoverItem Is Nothing) Then
                    lsHandoverItem = HandoverItemDB.GetHandoverItems(GeneralManager.GetCurrentCompanyCode, sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")), "", "", "", "", "", "", "", "", GeneralManager.GetHandoverItemStatusActive, "", "", "", rObjMessage)
                End If

                If (Not (lsHandoverItem Is Nothing)) And lsHandoverItem.Count > 0 Then
                    Dim lsfilter = {GeneralManager.GetHandoverItemDetailStatusCancel, GeneralManager.GetHandoverItemDetailStatusReturned, GeneralManager.GetHandoverItemDetailStatusLost, GeneralManager.GetHandoverItemDetailStatusDamaged}
                    lsHandoverItem = lsHandoverItem.Where(Function(x) x.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")) And Not lsfilter.Contains(x.ItemDetail_Status)).ToList()

                    Dim ls As New List(Of HandoverItem)

                    Dim ExitClearanceHandler_Code = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearanceHandler_Code"))
                    Dim ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))

                    If (ExitClearanceHandler_Code = GeneralManager.GetExitClearanceHandlerCORSEC) Then
                        ls = lsHandoverItem.Where(Function(x) x.ItemProvider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode And x.BankToken_Type = "Non-Payroll").ToList()

                    ElseIf (ExitClearanceHandler_Code = GeneralManager.GetExitClearanceHandlerCORSEC_Payroll) Then
                        ls = lsHandoverItem.Where(Function(x) x.ItemProvider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode And x.BankToken_Type = "Payroll").ToList()
                    Else
                        ls = lsHandoverItem.Where(Function(x) x.ItemProvider_Code = ItemProvider_Code).ToList()
                    End If

                    objExitClearanceRemark.TotalPendingItems = ls.Count

                    If (ls.Count > 0) Then
                        objExitClearanceRemark.HandOver_SysNo = ls.OrderByDescending(Function(x) x.Handover_SysNo).ToList()(0).Handover_SysNo
                        If (String.IsNullOrEmpty(objExitClearanceRemark.HandOver_SysNo)) Then
                            objExitClearanceRemark.HandOver_SysNo = ls.OrderByDescending(Function(x) x.Handover_SysNo_hidden).ToList()(0).Handover_SysNo_hidden
                        End If
                    End If

                End If

                lstExitClearanceRemark.Add(objExitClearanceRemark)

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetExitClearanceRemarks"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstExitClearanceRemark

    End Function

    Public Shared Sub UpdateExitClearanceRemark(ByVal rObjExitClearanceRemark As ExitClearanceRemark, ByVal rConSQL As SqlConnection, ByVal rTrnSQL As SqlTransaction, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section update                                   ---
        '-----------------------------------------------------------------------------------------

        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = rConSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = rTrnSQL

            strSQL = ""
            strSQL = strSQL & "Update ExitClearance_Remark  "
            strSQL = strSQL & "Set    Status                    = @status, "
            strSQL = strSQL & "       Remark                    = @remark, "
            strSQL = strSQL & "       Cleared_By                = @clearby, "
            strSQL = strSQL & "       Cleared_Date              = getdate() "
            strSQL = strSQL & "Where  Company_Code              = @company_code and "
            strSQL = strSQL & "       ExitClearance_SysNo       = @exitclearance_sysno and "
            strSQL = strSQL & "       ExitClearanceHandler_Code = @exitclearancehandler_code "

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjExitClearanceRemark.Company_Code
            sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = rObjExitClearanceRemark.ExitClearance_SysNo
            sqlCmd.Parameters.Add("@exitclearancehandler_code", SqlDbType.VarChar).Value = rObjExitClearanceRemark.ExitClearanceHandler_Code
            sqlCmd.Parameters.AddWithValue("@status", rObjExitClearanceRemark.Status)
            sqlCmd.Parameters.AddWithValue("@remark", rObjExitClearanceRemark.Remark)
            sqlCmd.Parameters.AddWithValue("@clearby", GeneralManager.GetCurrentUserID)
            sqlCmd.ExecuteNonQuery()

        Catch ex As SqlException
            rObjMessage.MsgCode = "UpdatingExitClearanceRemark"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
        End Try
        rObjMessage.ReturnKey = rObjExitClearanceRemark.ExitClearanceHandler_Code
    End Sub
#End Region


End Class
