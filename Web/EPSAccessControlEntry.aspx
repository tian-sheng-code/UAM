<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="EPSAccessControlEntry.aspx.vb" Inherits="EPSAccessControlEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/UserListBrowse.ascx"        TagName="UserListBrowse"        TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update Access Control --%>
  <asp:ObjectDataSource ID="dtsAccessControl" runat="server" TypeName="EPSManager"
       SelectMethod="GetUserAccess">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"    QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrUserGroupType"  QueryStringField="pv1"    Type="String" />
      <asp:QueryStringParameter Name="rStrUserGroupID"    QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"        Direction="InputOutput" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- master status --%>
  <asp:ObjectDataSource ID="dtsAccessControlUserGroupType" runat="server" SelectMethod="GetSYSCodeList" TypeName="EPSManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"  QueryStringField="t"   Type="String" />
      <asp:Parameter            Name="rStrSourceTable" DefaultValue="AccessControlUserGroupType" Type="String" />
    </SelectParameters>
  </asp:ObjectDataSource>
    
  <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br />
  <asp:Label ID="lblSystemCompanyName" runat="server" Text="Text" /><br /><br />
  
  <UserDefined:CustomFormView ID="frmAccessControl" runat="server" DataSourceID="dtsAccessControl" EnableModelValidation="True" RequiresDataBinding="False">

    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       
      <table>
      <tr>
        <td class="cssLabel"  style="width:250px"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
        <td>
          <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("UserGroup_Type") %>' Width="100px" MaxLength="0" class="cssTextBoxMandatory" />
          <asp:DropDownList ID="lstUserGroupType" runat="server" DataSourceID="dtsAccessControlUserGroupType" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("UserGroup_Type") %>'/>
          <%-- Code Validation --%>
          <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
          <asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtCode" ErrorMessage="Please enter the following valid range of characters: a to z, A to Z, 0 to 9, -, _" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
        <td>
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("UserGroup_ID") %>' Width="450px" MaxLength="0" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>
      </table>      
     
      <div style="text-align:right;">
        <table width="100%">
          <tr></tr>
          <tr>
            <td>
              <asp:Button ID="btnSaveAccessControl"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
              <asp:Button ID="btnSaveNewAccessControl" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
              <asp:Button ID="btnCloseAccessControl"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseAccessControl_Click" />
            </td>
          </tr>
          <tr></tr>
        </table>
      </div>
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <asp:HiddenField ID="txtUserGroupType"   runat="server" Value='<%# Bind("UserGroup_Type") %>'/>
      
      <table>
      <tr>
        <td class="cssLabel"  style="width:250px"><asp:label ID="lblType" runat="server" Text="Type"/></td>
        <td>
          <asp:DropDownList ID="lstUserGroupType" runat="server" DataSourceID="dtsAccessControlUserGroupType" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" style="display:none"/>
         <asp:TextBox ID="txtUserGroupTypeDesc" runat="server" Text='<%# Bind("UserGroup_Type_Desc") %>' Width="100px" ReadOnly="true"  class="cssTextBoxReadOnly" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"  style="width:250px"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
        <td>
         <asp:TextBox ID="txtUserGroupID" runat="server" Text='<%# Bind("UserGroup_ID") %>' Width="100px" ReadOnly="true"  class="cssTextBoxReadOnly" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
        <td>
         <asp:TextBox ID="txtUserGroupName" runat="server" Text='<%# Bind("UserGroup_Name") %>' Width="450px" ReadOnly="true"  class="cssTextBoxReadOnly" />
       </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblActiveFrom" runat="server" Text="Active From"/></td>
        <td valign="top">
          <asp:UpdatePanel ID="udpActiveDate" runat="server" UpdateMode="Conditional">
          <ContentTemplate>
          <asp:TextBox ID="txtActiveFrom" runat="server" Width="90px" MaxLength="11"  class="cssTextBox datetimepicker" ontextchanged="txtActiveFrom_TextChanged" AutoPostBack="true" EnableViewState="false"/>
          <%-- Active From Validation --%>          
          <%--<ajaxToolkit:MaskedEditExtender ID="meeActiveFrom" runat="server" TargetControlID="txtActiveFrom" Mask="99/99/9999" MessageValidatorTip="true" MaskType="Date" DisplayMoney="Left" AcceptNegative="Left" />          --%>
          <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal" Format="dd-MMM-yyyy" />
          <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
          <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage="Invalid Date" Display="None" ControlToValidate="txtActiveFrom" onservervalidate="cvDate_ServerValidate" ></asp:CustomValidator>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFromFormat" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
          &nbsp;&nbsp;
          <asp:label ID="lblActiveUntil" runat="server" Text="Active Until"/>
          &nbsp;&nbsp;
          <asp:TextBox ID="txtActiveUntil" runat="server" Width="90px" MaxLength="11" class="cssTextBox datetimepicker" ontextchanged="txtActiveUntil_TextChanged" AutoPostBack="true" EnableViewState="false"/>             
          <%-- Active Until Validation --%>
          <%--<ajaxToolkit:MaskedEditExtender ID="meeActiveUntil" runat="server" TargetControlID="txtActiveUntil" Mask="99/99/9999" MessageValidatorTip="true" MaskType="Date" DisplayMoney="Left" AcceptNegative="Left" />--%>
          <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtActiveUntil" CssClass="cssCal" Format="dd-MMM-yyyy" />
          <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>
          <asp:CustomValidator ID="cvActiveUntil" runat="server" ErrorMessage="Invalid Date" Display="None" ControlToValidate="txtActiveUntil" onservervalidate="cvDate_ServerValidate" ></asp:CustomValidator>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveUntil" runat="Server" TargetControlID="cvActiveUntil" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
          <asp:CustomValidator ID="cvDateSequence" runat="server" ErrorMessage="Invalid Date Sequence" Display="None" ControlToValidate="txtActiveUntil" onservervalidate="cvDateSequence_ServerValidate" ></asp:CustomValidator>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDateSequence" runat="Server" TargetControlID="cvDateSequence" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
         </ContentTemplate>
            </asp:UpdatePanel>
        </td>
      </tr>    
      </table>
      
     <%-- <div id="Container" onclick="postBackByObject();">--%>
        <asp:UpdatePanel ID="udpTree" runat="server" UpdateMode="Conditional">
          <ContentTemplate>

            <table>
            <tr>
            <td>
              <asp:TreeView ID="treMenu" 
                NodeIndent="80"
                OnLoad="treMenu_OnLoad"
                OnTreeNodePopulate="treMenu_OnTreeNodePopulate"  
                OnTreeNodeCheckChanged="treMenu_OnTreeNodeCheckChanged"
                OnUnload="treMenu_OnUnload"
                OnTreeNodeExpanded="treMenu_OnTreeNodeExpanded"
                OnTreeNodeCollapsed="treMenu_OnTreeNodeCollapsed"
                EnableViewState="true"
                NodeWrap="true"
                runat="server">                
                <LevelStyles>
                  <asp:TreeNodeStyle Font-Names="Arial" Font-Bold="True" Font-Size="9pt" ImageUrl="" ChildNodesPadding="10" Width="200px"/>
                  <asp:TreeNodeStyle Font-Names="Arial" Font-Size="8pt" ForeColor="Black" HorizontalPadding="3" ChildNodesPadding="10" ImageUrl=""/>
                  <asp:TreeNodeStyle Font-Names="Arial" Font-Size="8pt" ForeColor="Black" HorizontalPadding="3" ChildNodesPadding="10" ImageUrl=""/>
                  <asp:TreeNodeStyle Font-Names="Arial" Font-Size="8pt" ForeColor="Black" HorizontalPadding="3" ChildNodesPadding="10" ImageUrl="" Width="500px" NodeSpacing="3" />
                </LevelStyles>
               
              </asp:TreeView>
            </td>
            </tr>
            </table>
          </ContentTemplate>
           <Triggers>
              <asp:AsyncPostBackTrigger ControlID="btnCheck" EventName="click" />
           </Triggers>
        </asp:UpdatePanel>
        <asp:button ID="btnCheck"  runat="server" CausesValidation="false" style="display: none" />
     <%-- </div> --%> 
 
      <div style="text-align:right;">
        <table width="100%">
          <tr></tr>
          <tr>
            <td>
       
              <asp:Button ID="btnLockModeAccessControl" runat="server" style="display:none"                     Text="Edit Mode"  class="cssButton"     CommandArgument="View" OnClick="btnLockModeAccessControl_Click"/>
               <asp:Button ID="btnAuditAccessControl"    runat="server" style="display:none" Text="Audit"      class="cssButton"                        OnClick="btnAuditAccessControl_Click"/>
               <asp:Button ID="btnSaveAccessControl"     runat="server"                      Text="Save"       class="cssButton" OnClick="btnSaveAccessControl_Click"/>
              <asp:Button ID="btnSaveNewAccessControl"  runat="server" style="display:none" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
              <asp:Button ID="btnDeleteAccessControl"   runat="server" style="display:none" CommandName="Delete" Text="Delete"     class="cssButton"/>      
              <asp:Button ID="btnAddNewAccessControl"   runat="server" style="display:none"                     Text="Add New"    class="cssButton"       OnClick="btnAddNewAccessControl_Click" />
              <asp:Button ID="btnPrintAccessControl" runat="server"  style="display:none"                    Text="Print"             OnClick="btnPrintAccessControl_Click" class="cssButton"/>
              <asp:Button ID="btnCloseAccessControl" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseAccessControl_Click" class="cssButton" />
         
            </td>
          </tr>
        </table>
              
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteAccessControl" DisplayModalPopupID="mpeDeleteAccessControl"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteAccessControl"  runat="server" TargetControlID="btnDeleteAccessControl" PopupControlID="pnlDeleteAccessControl" OkControlID="btnDeleteAccessControlOK" CancelControlID="btnDeleteAccessControlCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDeleteAccessControl" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteAccessControlIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteAccessControlTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteAccessControlConfirmation" Text="Do you want to delete this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteAccessControlOK"     runat="server" Text="Delete" class="cssButton" />
              <asp:Button ID="btnDeleteAccessControlCancel" runat="server" Text="Cancel" class="cssButton" />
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



