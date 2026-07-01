<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ExitClearanceEntry.aspx.vb" Inherits="ExitClearanceEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<script runat="server">

</script>


<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update Employee --%>
  <asp:ObjectDataSource ID="dtsExitClearance" runat="server" DataObjectTypeName="ExitClearance" TypeName="ExitClearanceManager"
       SelectMethod="GetExitClearance">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrExitClearanceSysNo" QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsExitClearanceRemarks" runat="server" SelectMethod="GetExitClearanceRemarks" DataObjectTypeName="ExitClearanceRemark" TypeName="ExitClearanceRemarkManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrExitClearanceSysNo" QueryStringField="id"     Type="String" />
      <asp:Parameter            Name="rObjMessage"            Direction="ReturnValue"   Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsExitClearanceDetail" runat="server" SelectMethod="GetExitClearanceDetails" DataObjectTypeName="ExitClearanceDetail" TypeName="ExitClearanceDetailManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrExitClearanceSysNo"       QueryStringField="id"   Type="String" />
      <asp:QueryStringParameter Name="rStrExitClearancehandlercode" DefaultValue="IMMSUP"   Type="String" />
      <asp:Parameter            Name="rObjMessage"                  Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsCustomDropDownListCompany" runat="server" SelectMethod="GetItemValueDropDownList" DataObjectTypeName="Item" TypeName="ItemManager" >
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrItemCode"     DefaultValue="CSBNKTOK"  Type="String" />
      <asp:QueryStringParameter Name="rStrCustomCode"   DefaultValue="COMPANY"  Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <UserDefined:CustomFormView ID="frmExitClearance" runat="server" DataSourceID="dtsExitClearance">

  <%-- edit item template --%>
  <EditItemTemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>' />
      <asp:HiddenField ID="txtExitClearanceSysNo"   runat="server" Value='<%# Bind("ExitClearance_SysNo") %>' />
      <asp:HiddenField ID="txtExitClearanceStatus"  runat="server" Value='<%# Bind("Status") %>' />
 <%-- buttons --%>
 <div class="buttons">
    <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/> 
    <asp:Button   ID="btnLockMode"    runat="server"  Text="Edit Mode"      class="cssButtonMid"     CommandArgument="View"    OnClick="btnLockMode_Click"/>
    <asp:Button   ID="btnPrint"   runat="server" Text="Print Preview"  OnClick="btnPrint_Click"  class="cssButtonMid"  />
    <asp:Button   ID="btnClose"   runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnClose_Click" class="cssButton" /> 
     
   </div>
 <br /><br /> 
      <table>
      <tr>
        <td style="width:150px"><asp:label ID="lblEmployeeName" runat="server" Text="Employee Name" Width="180px"/></td>
        <td valign="top" style="width:400px" >
          <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="60px" MaxLength="12" class="cssTextBoxReadOnly"  ReadOnly="true"/>
          <asp:TextBox ID="txtEmployeeName" runat="server" Text='<%# Bind("Employee_Name") %>' Width="183px" MaxLength="100" class="cssTextBoxReadOnly" ReadOnly="true" />          
        </td>
        <td style="width:150px"><asp:label ID="lblLastDayofService" runat="server" Text="Last Day of Service" Width="180px"/></td>
        <td valign="top" style="width:400px">
            <asp:TextBox ID="txtLastDayofService" runat="server" Text='<%# Bind("LastPhysicalDay_Date") %>' Width="250px" MaxLength="100" class="cssTextBoxReadOnly" ReadOnly="true" />                    
        </td>        
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDepartment" runat="server" Text="Department"/></td>
        <td valign="top" >
          <asp:TextBox ID="txtDepartmentName" runat="server" Text='<%# Bind("Department") %>' Width="250px" MaxLength="50" class="cssTextBoxReadOnly" ReadOnly="true"/>
        </td>  
        <td class="cssLabel"><asp:label ID="lblCompany" runat="server" Text="Company"/></td>
        <td valign="top" >
          <asp:TextBox ID="txtCompanyName" runat="server" Text='<%# Bind("Company_Name") %>' Width="250px" MaxLength="100" class="cssTextBoxReadOnly" ReadOnly="true"/>
        </td>      
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblReportingTo" runat="server" Text="Reporting To"/></td>
        <td valign="top" >
          <asp:TextBox ID="txtReportingToName" runat="server" Text='<%# Bind("ReportingTo_Name") %>' Width="250px" MaxLength="100" class="cssTextBoxReadOnly" ReadOnly="true"/>
          <asp:HiddenField ID="txtReportingToID"  runat="server" Value='<%# Bind("ReportingTo_ID") %>' />
        </td>
        <td class="cssLabel"><asp:label ID="lblHOD" runat="server" Text="HOD"/></td>
        <td valign="top" >
          <asp:TextBox ID="txtHODName" runat="server" Text='<%# Bind("HOD_Name") %>' Width="250px" MaxLength="100" class="cssTextBoxReadOnly" ReadOnly="true"/>
          <asp:HiddenField ID="txtHODID"  runat="server" Value='<%# Bind("HOD_ID") %>' />
        </td>        
      </tr>
      </table>   
      <br />
      <br />
      
      <UserDefined:CustomGridview id="gvwExitClearanceRemark" runat="server" 
            DataSourceID="dtsExitClearanceRemarks" 
            CellPadding="4"  
            PagerSettings-Position="Top"                   
            GridLines="Both" 
            AllowPaging="True" 
            PageSize="10"
            DataKeyNames="ExitClearance_SysNo, ExitClearanceHandler_Code" 
            AllowSorting="true"
            EmptyDataText="There is no record found"                                           
            AutoGenerateColumns="false"                                                                                 
            CssClass="cssGridView" 
            HeaderStyle-CssClass="cssGridViewHeader" 
            RowStyle-CssClass="cssGridViewRow"
            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
            PagerStyle-CssClass="cssGridPager"
            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
            OnDataBound="gvwExitClearanceRemark_RowDataBound" OnRowDataBound="gvwExitClearanceRemark_RowDataBound1">            
      <Columns>
        <asp:TemplateField HeaderText="Department" SortExpression="" >
          <ItemTemplate >
              <asp:Label    ID="lblDepartment"  Text='<%# Eval("ExitClearanceHandler_Desc") %>' runat="server" Width="130px"/>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Status" SortExpression=""  ControlStyle-Width="60px" >
          <ItemTemplate >
              <asp:Label    ID="lblStatus"  Text='<%# Eval("Status_Desc") %>' runat="server" Width="60px"/> <br />
              <asp:HyperLink ID="hlkPendingItem"  runat="server" Font-Underline="true"  ForeColor="Blue"  /> <br />
              <asp:HyperLink ID="hlkMassUserAccess"  runat="server" Font-Underline="true"  ForeColor="Blue" Visible="false" Target="_blank"/>
              <asp:HiddenField ID="txtTotalPendingItems"  Value='<%# Eval("TotalPendingItems") %>' runat="server" />
              <asp:HiddenField ID="txtHandOverSysNo"  Value='<%# Eval("HandOver_SysNo") %>' runat="server" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Check List" SortExpression="" ItemStyle-VerticalAlign="Top"  >
          <ItemTemplate>
              <UserDefined:CustomGridview id="gvwExitClearanceDetail" runat="server" 
                  BorderStyle="None"
                  CellPadding="0"  
                  PagerSettings-Position="Top"                   
                  GridLines="None"  
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="ExitClearance_SysNo, ExitClearanceChecklist_Code, ExitClearanceHandler_Code" 
                  AllowSorting="true"
                  EmptyDataText=""  
                  ShowHeader="false"                                         
                  AutoGenerateColumns="false"                                                                                 
                   
                  OnDataBound="gvwExitClearanceDetail_RowDataBound">           
                  <Columns>
                    <asp:TemplateField  >
                      <ItemTemplate >
                        <asp:CheckBox ID="chkRequest" runat="server"  />
                        <asp:Label    ID="lblexitclearancechecklistesc"  runat="server" Text='<%# Bind("ExitClearanceChecklist_Desc") %>' />
                        <asp:Label    ID="lblMandatory"  runat="server" Text=' *' ForeColor="Red" Visible="false" />
                        <asp:HiddenField ID="txtExitClearanceChecklistValue"  runat="server" Value='<%# Bind("ExitClearanceChecklist_Value") %>' />
                        <asp:HiddenField ID="txtExitClearanceChecklistCode"  runat="server" Value='<%# Bind("ExitClearanceChecklist_Code") %>' />
                        <asp:HiddenField ID="txtExitClearanceMandatory" runat="server" Value='<%# Bind("Mandatory") %>' />
                      </ItemTemplate>                        
                    </asp:TemplateField>                                
                  </Columns>  
              </UserDefined:CustomGridview>
              <asp:Label    ID="lblRemark"  runat="server" Text="Remark" Width="50px" />
              <asp:TextBox  ID="txtRemark"  runat="server" Text='<%# Bind("Remark") %>'  Width="300px" Height="50px" TextMode="MultiLine"/>
              <asp:Button   ID="btnSetClear"    runat="server" Text="SET AS CLEAR" CssClass="cssButton" Width="100px"  CommandArgument='<%# Bind("ExitClearanceHandler_Code")%>' OnCommand="btnSetClear_Command"/>
         </ItemTemplate>
         </asp:TemplateField>               
      </Columns>  
      </UserDefined:CustomGridview>
      <br />
      <asp:Label runat="server" ID="LblLegend" Text="*" ForeColor="Red" visible="false" /><asp:Label runat="server" ID="LblLegend1" Text=" Mandatory" visible="false" />
                             
      <div style="text-align:right; " >
     
      
      
      <%-- Session Expiration: Timer Start --%>
      <asp:UpdatePanel runat="server" id="udpTimerSessionExpiration" UpdateMode="Conditional">
      <ContentTemplate>
        <asp:Timer runat="server" id="tmrSessionExpiration" OnTick="tmrSessionExpiration_onTick" Enabled="false"/>
        <UserDefined:ShowPopup ID="popShowSessionExpirationPopup" runat="server"/>
        <asp:HiddenField runat="server" ID="txtStartSessionExpiration" />
      </ContentTemplate>
      </asp:UpdatePanel>        
      <%-- Session Expiration: Timer End --%>        
                
      <%-- Session Extension: Timer Start --%>
      <asp:UpdatePanel runat="server" id="udpTimerSessionExtension" UpdateMode="Conditional">
      <ContentTemplate>
        <asp:Timer runat="server" id="tmrSessionExtension" OnTick="tmrSessionExtension_onTick" Enabled="false"/>
        <UserDefined:ShowPopup ID="popShowSessionExtensionPopup" runat="server"/>
      </ContentTemplate>
      </asp:UpdatePanel>        
      <%-- Session Extension: Timer End --%>        
      </div>
      
      <asp:HiddenField ID="txtSaveExitClearanceHandlerCode"   runat="server"  />
      <asp:Button runat="server" ID="btnPopupSaveExitClearance" style="display: none" />
      <ajaxtoolkit:ModalPopupExtender    ID="mpeSaveExitClearance"  runat="server" TargetControlID="btnPopupSaveExitClearance" PopupControlID="pnlSaveExitClearance" CancelControlID="btnSaveExitClearanceCancel" BackgroundCssClass="cssPopupModalBackground" />
      
      <asp:Panel ID="pnlSaveExitClearance" runat="server" CssClass="cssModalPopup" Style="display: none" ScrollBars="Auto">
        <table style="width:100%; text-align:left">
        <tr>
          <td style="width:50px"><asp:Image runat="server" ID="imgSaveExitClearanceIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
          <td><asp:Label runat="server" ID="lblSaveExitClearanceTitle" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.Confirmation, "Confirmation")%>'/></td>
        </tr>
        </table>
        .............................................................................................................................
        <br /><br />
        <center><asp:Literal runat="server" ID="litExitClearance" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.ExitClearanceConfirmation, "Do you want to set as CLEAR ?")%>'/></center>
        <br /><br />
        <div style="text-align: center;">
          <asp:Button ID="btnSaveExitClearanceOK"     runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ButtonOK,"OK") %>' class="cssButtonMid" OnClick="btnSaveExitClearanceOK_Click" />
          <asp:Button ID="btnSaveExitClearanceCancel" runat="server" Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.ButtonCancel, "Cancel")%>' class="cssButtonMid" />
        </div>
        <br />
      </asp:Panel>       
             
    </EditItemTemplate>

  </UserDefined:CustomFormView>

</asp:Content>



