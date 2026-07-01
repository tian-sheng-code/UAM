<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="HDPRoleEntry.aspx.vb" Inherits="HDPRoleEntry" ValidateRequest="false" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update user --%>
  <asp:ObjectDataSource ID="dtsUserRole" runat="server" DataObjectTypeName="HDP" TypeName="HDPManager"
       SelectMethod="GetRole"
       InsertMethod="InsertUpdateRole" 
       UpdateMethod="InsertUpdateRole" 
       DeleteMethod="DeleteRole">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rIntRoleID"  QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage" Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <UserDefined:CustomFormView ID="frmUserRole" runat="server" DataSourceID="dtsUserRole">

    <%-- insert item template --%>
    <InsertItemTemplate>
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br />
        <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" /><br /><br />
      <table>
     
        <tr>
          <td  width="180px" class="cssLabel" ><asp:label  width="180px" ID="lblRoleName" runat="server" Text="Role Name"/></td>
          <td width="450px">
           <asp:HiddenField ID="txtRoleID" runat="server" Value='<%# Bind("Role_ID") %>' />
           <asp:TextBox ID="txtRoleName" runat="server" Text='<%# Bind("Role_Name") %>' Width="100px" MaxLength="50" class="cssTextBoxMandatory"  />
     
            <%-- Role Name Validation --%>
            <asp:RequiredFieldValidator ID="rfvRoleName" runat="server" ControlToValidate="txtRoleName" ErrorMessage="Please enter Role Name information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRoleName" runat="Server" TargetControlID="rfvRoleName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
            <asp:RegularExpressionValidator runat="server" ID="revRoleName" ControlToValidate="txtRoleName" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRoleName2" runat="Server" TargetControlID="revRoleName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
        
        <asp:Panel ID="pnlAccessPermission" runat="server" >
          <tr>
            <td class="cssLabel"><asp:label ID="lblAccessPermission" runat="server" Text="Access Permission"/></td>
            <td colspan="3">
              <table width="100%" cellspacing="0" CellPadding="4">
                  <tr bgcolor="#f4d028" class=".cssGridViewHeader" style="height:40px">
                      <td style="width: 200px;border-style:solid; border-width:thin; ">
                          <asp:Label ID="lblAccessLevel" runat="server" Font-Bold="true" 
                              Text="Access levels >>"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-left-style:none;">
                          <asp:Label ID="lblFullControl" runat="server" Font-Bold="true" 
                              Text="Full Control"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-left-style:none;">
                          <asp:Label ID="lblView" runat="server" Font-Bold="true"  Text="View"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-left-style:none;">
                          <asp:Label ID="lblAdd" runat="server" Font-Bold="true"  Text="Add"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-left-style:none;">
                          <asp:Label ID="lblEdit" runat="server" Font-Bold="true"  Text="Edit"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-left-style:none;">
                          <asp:Label ID="lblDelete" runat="server" Font-Bold="true"  Text="Delete"></asp:Label></td>
                  </tr>
                  <tr  bgcolor="#f4e49a">
                      <td style="width: 200px;border-style:solid; border-width:thin;border-top-style:none;">
                          <asp:Label ID="lblRequest" runat="server" Font-Bold="false" Text="Requests"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbRequestFull" runat="server" AutoPostBack="True" OnCheckedChanged="cbRequestFull_CheckedChanged" /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbRequestView" runat="server" Checked='<%# Bind("Role_Request_View") %>' /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbRequestAdd" runat="server" Checked='<%# Bind("Role_Request_Add") %>' /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbRequestEdit" runat="server" Checked='<%# Bind("Role_Request_Edit") %>' /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbRequestDelete" runat="server" Checked='<%# Bind("Role_Request_Delete") %>' /></td>
                  </tr>
                  <tr bgcolor="#f6edc3">
                      <td style="width: 200px;border-style:solid; border-width:thin;border-top-style:none;">
                          <asp:Label ID="lblReport" runat="server" Font-Bold="false" Text="Reports"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbReportFull" runat="server" AutoPostBack="True" OnCheckedChanged="cbReportFull_CheckedChanged" /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbReportView" runat="server" Checked='<%# Bind("Role_Report_View") %>' /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbReportAdd" runat="server" Checked='<%# Bind("Role_Report_Add") %>' /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbReportEdit" runat="server" Checked='<%# Bind("Role_Report_Edit") %>' /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbReportDelete" runat="server" Checked='<%# Bind("Role_Report_Delete") %>' /></td>
                  </tr>
              </table>
            </td>
          </tr> 
        </asp:Panel>     
        <asp:Panel ID="pnlTechnicianView" runat="server" >
          <tr>  
            <td class="cssLabel"><asp:label ID="lblTechnicianView" runat="server" Text="Handler is allowed to view"/></td>
            <td colspan="3">
              <asp:HiddenField ID="txtTechnicianView" runat="server" Value='<%# Eval("Role_Technician_View") %>' OnValueChanged="txtTechnicianView_ValueChanged" />
              <asp:RadioButtonList ID="rblTechnicianView" runat="server">
                <asp:ListItem Text="All" Value="All" Selected="True"></asp:ListItem>              
                <asp:ListItem Text="All in group & assigned to him/her" Value="All in group & assigned to him"></asp:ListItem>              
                <asp:ListItem Text="Assigned to him" Value="Assigned to him"></asp:ListItem>              
              </asp:RadioButtonList>
            </td>
          </tr>
        </asp:Panel> 
        <asp:Panel ID="pnlCoordinator" runat="server" >
          <tr>
            <td class="cssLabel"><asp:label ID="lblCoordinator" runat="server" Text="Admin HOD"/></td>
            <td>
              <asp:CheckBox ID="chkCoordinator" runat="server" Checked='<%# Bind("Role_Coordinator") %>' />
            </td>
            <td class="cssLabel"></td> 
            <td ></td> 
          </tr>
        </asp:Panel>
        <tr>
          <td class="cssLabel"><asp:label ID="lblRoleDesc" runat="server" Text="Description"/></td>
          <td>
            <asp:TextBox ID="txtDesc" runat="server" Text='<%# Bind("Role_Desc") %>' Width="400px" Height="50px" TextMode="MultiLine"  MaxLength="1000" class="cssTextBox" />
            <asp:RegularExpressionValidator ID="revRoleDescLength" ControlToValidate="txtDesc" ErrorMessage="Role Description can't exceed 4000 characters" ValidationExpression="^[\s\S]{0,4000}$" runat="server" Display="None"  SetFocusOnError="true" /> 
             <ajaxToolkit:ValidatorCalloutExtender ID="vceRoleDescLength" runat="Server" TargetControlID="revRoleDescLength" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          </td>
            
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
    
        
             
      </table>      

      <div style="text-align:right;" >
        <br>
        <asp:Button ID="btnSaveUserRole"        runat="server"                        CommandName="Insert"  Text="Save"       class="cssButton" />
        <asp:Button ID="btnSaveNewUserRole"     runat="server" Style="display: none"  CommandName="Insert"  Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
        <asp:Button ID="btnCloseUserRole"       runat="server"                        CommandName="Cancel"  Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseUserRole_Click" />
      </div>
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>
      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server"  />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br />
        <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" /><br /><br />

           <table>
     
        <tr>
          <td  width="180px" class="cssLabel" ><asp:label  width="180px" ID="lblRoleName" runat="server" Text="Role Name"/></td>
          <td width="450px">
           <asp:HiddenField ID="txtRoleID" runat="server" Value='<%# Bind("Role_ID") %>' />
           <asp:TextBox ID="txtRoleName" runat="server" Text='<%# Bind("Role_Name") %>' Width="100px" MaxLength="50" class="cssTextBoxMandatory"  />
     
            <%-- Role Name Validation --%>
            <asp:RequiredFieldValidator ID="rfvRoleName" runat="server" ControlToValidate="txtRoleName" ErrorMessage="Please enter Role Name information" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRoleName" runat="Server" TargetControlID="rfvRoleName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
            <asp:RegularExpressionValidator runat="server" ID="revRoleName" ControlToValidate="txtRoleName" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None" Enabled="false"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRoleName2" runat="Server" TargetControlID="revRoleName" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
          </td>
          <td class="cssLabel"></td> 
          <td ></td> 
        </tr>
        
            
        <asp:Panel ID="pnlAccessPermission" runat="server" >
          <tr>
            <td class="cssLabel"><asp:label ID="lblAccessPermission" runat="server" Text="Access Permission"/></td>
            <td colspan="3">
              <table width="100%" cellspacing="0" CellPadding="4">
                  <tr bgcolor="#f4d028" class=".cssGridViewHeader" style="height:40px">
                      <td style="width: 200px;border-style:solid; border-width:thin; ">
                          <asp:Label ID="lblAccessLevel" runat="server" Font-Bold="true" 
                              Text="Access levels >>"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-left-style:none;">
                          <asp:Label ID="lblFullControl" runat="server" Font-Bold="true" 
                              Text="Full Control"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-left-style:none;">
                          <asp:Label ID="lblView" runat="server" Font-Bold="true"  Text="View"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-left-style:none;">
                          <asp:Label ID="lblAdd" runat="server" Font-Bold="true"  Text="Add"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-left-style:none;">
                          <asp:Label ID="lblEdit" runat="server" Font-Bold="true"  Text="Edit"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-left-style:none;">
                          <asp:Label ID="lblDelete" runat="server" Font-Bold="true"  Text="Delete"></asp:Label></td>
                  </tr>
                  <tr  bgcolor="#f4e49a">
                      <td style="width: 200px;border-style:solid; border-width:thin;border-top-style:none;">
                          <asp:Label ID="lblRequest" runat="server" Font-Bold="false" Text="Requests"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbRequestFull" runat="server" AutoPostBack="True" OnCheckedChanged="cbRequestFull_CheckedChanged" /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbRequestView" runat="server" Checked='<%# Bind("Role_Request_View") %>' /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbRequestAdd" runat="server" Checked='<%# Bind("Role_Request_Add") %>' /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbRequestEdit" runat="server" Checked='<%# Bind("Role_Request_Edit") %>' /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbRequestDelete" runat="server" Checked='<%# Bind("Role_Request_Delete") %>' /></td>
                  </tr>
                  <tr bgcolor="#f6edc3">
                      <td style="width: 200px;border-style:solid; border-width:thin;border-top-style:none;">
                          <asp:Label ID="lblReport" runat="server" Font-Bold="false" Text="Reports"></asp:Label></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbReportFull" runat="server" AutoPostBack="True" OnCheckedChanged="cbReportFull_CheckedChanged" /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbReportView" runat="server" Checked='<%# Bind("Role_Report_View") %>' /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbReportAdd" runat="server" Checked='<%# Bind("Role_Report_Add") %>' /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbReportEdit" runat="server" Checked='<%# Bind("Role_Report_Edit") %>' /></td>
                      <td align="center" style="width: 75px;border-style:solid; border-width:thin;border-top-style:none;border-left-style:none;">
                          <asp:CheckBox ID="cbReportDelete" runat="server" Checked='<%# Bind("Role_Report_Delete") %>' /></td>
                  </tr>
              </table>
            </td>
          </tr> 
        </asp:Panel>
        <asp:Panel ID="pnlTechnicianView" runat="server" >
          <tr>  
            <td class="cssLabel"><asp:label ID="lblTechnicianView" runat="server" Text="Handler is allowed to view"/></td>
            <td colspan="3">
              <asp:HiddenField ID="txtTechnicianView" runat="server" Value='<%# Bind("Role_Technician_View") %>' OnValueChanged="txtTechnicianView_ValueChanged"  />
              <asp:RadioButtonList ID="rblTechnicianView" runat="server">
                <asp:ListItem Text="All" Value="All"></asp:ListItem>              
                <asp:ListItem Text="All in group & assigned to him/her" Value="All in group & assigned to him"></asp:ListItem>              
                <asp:ListItem Text="Assigned to him" Value="Assigned to him"></asp:ListItem>              
              </asp:RadioButtonList>
            </td>
          </tr>    
        </asp:Panel>
        <asp:Panel ID="pnlCoordinator" runat="server" >
          <tr>
            <td class="cssLabel"><asp:label ID="lblCoordinator" runat="server" Text="Admin HOD"/></td>
            <td>
              <asp:CheckBox ID="chkCoordinator" runat="server" Checked='<%# Bind("Role_Coordinator") %>' />
            </td>
            <td class="cssLabel"></td> 
            <td ></td> 
          </tr>
        </asp:Panel>          
        <tr>
          <td class="cssLabel"><asp:label ID="lblDesc" runat="server" Text="Description"/></td>
          <td colspan="3">
            <asp:TextBox ID="txtDesc" runat="server" Text='<%# Bind("Role_Desc") %>' Width="615px" Height="50px" TextMode="MultiLine"  MaxLength="10" class="cssTextBox" />
            <asp:RegularExpressionValidator ID="revRoleDescLength"  ControlToValidate="txtDesc" ErrorMessage="Role Description can't exceed 4000 characters"   ValidationExpression="^[\s\S]{0,4000}$" runat="server" Display="None"  SetFocusOnError="true" /> 
            <ajaxToolkit:ValidatorCalloutExtender ID="vceRoleDescLength" runat="Server" TargetControlID="revRoleDescLength" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          </td>
           
        </tr>
    
      </table>      
                
                   
      <div style="text-align:right;" >
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpUserRole" runat="server">
        <ContentTemplate> 
        --%>

          <asp:Button ID="btnLockModeUserRole"  runat="server"                        Text="Edit Mode"      class="cssButton"     CommandArgument="View"    OnClick="btnLockModeUserRole_Click" CausesValidation="false"/>
          <asp:Button ID="btnSaveUserRole"      runat="server" CommandName="Update" Text="Save"            class="cssButton"     />
          <asp:Button ID="btnSaveNewUserRole"   runat="server" CommandName="Update" Text="Save & New"     class="cssButtonMid"  CommandArgument="SaveNew" Style="display: none"  />
          <asp:Button ID="btnDeleteUserRole"    runat="server" CommandName="Delete" Text="Delete"         class="cssButton" />      
          <asp:Button ID="btnAddNewUserRole"    runat="server"                        Text="Add New"        class="cssButton"                               OnClick="btnAddNewUserRole_Click" />
          <asp:Button ID="btnAuditUserRole"     runat="server" Style="display: none"  Text="Audit"          class="cssButton"                               OnClick="btnAuditUserRole_Click"/>
          <asp:Button ID="btnPrintUserRole"     runat="server"  Style="display: none" Text="Print"          class="cssButton"                               OnClick="btnPrintUserRole_Click"/>
          <asp:Button ID="btnCloseUserRole"     runat="server" CommandName="Cancel"   Text="Close"          class="cssButton"     CausesValidation="False"  OnClick="btnCloseUserRole_Click"  />
   
          <!-- Delete user popup confirmation -->    
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteUserRole" DisplayModalPopupID="mpeDeleteUserRole"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteUserRole"  runat="server" TargetControlID="btnDeleteUserRole" PopupControlID="pnlDeleteUserRole" OkControlID="btnDeleteUserRoleOK" CancelControlID="btnDeleteUserRoleCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDeleteUserRole" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteUserIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteUserRoleTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteUserRoleConfirmation" Text="Do you want to deactivate this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteUserRoleOK"     runat="server" Text="OK" class="cssButtonMid" />
              <asp:Button ID="btnDeleteUserRoleCancel" runat="server" Text="Cancel" class="cssButtonMid" />
            </div>
          </asp:Panel>  
          
  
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
            
    </EditItemTemplate>
  
  </UserDefined:CustomFormView>

</asp:Content>






