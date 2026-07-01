<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="StandardUserGroupAccessControlEntry.aspx.vb" Inherits="StandardUserGroupAccessControlEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/StandardUserListBrowse.ascx"        TagName="StandardUserListBrowse"        TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update master --%>
  <asp:ObjectDataSource ID="dtsMaster" runat="server" DataObjectTypeName="StandardUser" TypeName="StandardUserManager"
       SelectMethod="GetMasterUserGroup"
       InsertMethod="InsertUpdateMasterUserGroup" 
       UpdateMethod="InsertUpdateMasterUserGroup" 
       >
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"       QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERUSERGROUP" Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- master status --%>
  <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="StandardUserManager">
    <SelectParameters>
    <asp:QueryStringParameter Name="rStrSystemCode"       QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
  <asp:ObjectDataSource ID="dtsUserBrowse" runat="server" TypeName="StandardUserManager" DataObjectTypeName="StandardUser" SelectMethod="GetUsersByUserGroup" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSystemCode"       QueryStringField="t"   Type="String" />
      <asp:QueryStringParameter Name="rStrUserGroupID"  QueryStringField="id" Type="String" /> 
      <asp:Parameter        Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <%-- master common dropdown --%>
  <asp:Panel ID="pnlCommon_DropDownCodeDataSource" runat="server">
    <asp:ObjectDataSource ID="dtsMasterCommon_DropDownCodeList" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
      <SelectParameters>
        <asp:QueryStringParameter Name="rStrSourceTable" Type="String" />
        <asp:Parameter Name="rStrCultureCode" DefaultValue='<%= GeneralManager.GetUserCulture() %>' Type="String" />
      </SelectParameters>    
    </asp:ObjectDataSource>
  </asp:Panel>
  
  <UserDefined:CustomFormView ID="frmMaster" runat="server" DataSourceID="dtsMaster">

    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtSourceTable" runat="server"  />  
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br><br>
      
      <table>
      <tr>
        <td class="cssLabel"  style="width:200px"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
        <td>
          <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Group_Code") %>' Width="100px" MaxLength="12" class="cssTextBoxMandatory" />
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
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Group_Desc") %>' Width="450px" MaxLength="30" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDescriptionLocal" runat="server" Text="Description (Local)"/></td>
        <td>
          <asp:TextBox ID="txtDescriptionLocal" runat="server" Text='<%# Bind("Group_Description_Local") %>' Width="450px" MaxLength="30" class="cssTextBox" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Group_Status") %>'/>
        </td>            
      </tr>
      </table>      

     
      <div style="text-align:right;">
        <table width="100%">
          <tr></tr>
          <tr>
            <td>
              <asp:Button ID="btnSaveMaster"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
              <asp:Button ID="btnSaveNewMaster" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
              <asp:Button ID="btnCloseMaster"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseMaster_Click" />
            </td>
          </tr>
          <tr></tr>
        </table>
      </div>
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtSourceTable" runat="server" />
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br><br>

      <table>
      <tr>
        <td class="cssLabel"  style="width:200px"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
        <td><asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("Group_Code") %>' Width="100px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
        <td>
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Group_Desc") %>' Width="450px" MaxLength="30" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />            
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDescriptionLocal" runat="server" Text="Description (Local)"/></td>
        <td>
          <asp:TextBox ID="txtDescriptionLocal" runat="server" Text='<%# Bind("Group_Description_Local") %>' Width="450px" MaxLength="30" class="cssTextBox" />
        </td>
      </tr>
     
      <tr>
        <td class="cssLabel"><asp:label ID="lblSequence" runat="server" Text="Sequence"/></td>
        <td>
          <asp:TextBox ID="txtSequence" runat="server" Text='<%# Bind("Group_Sequence") %>' Width="100px" MaxLength="3" class="cssTextBoxMandatory" />
          <%-- Sequence Validation --%>
          <asp:RequiredFieldValidator ID="rfvSequence" runat="server" ControlToValidate="txtSequence" ErrorMessage="Please enter Sequence information" Display="none"/>
          <asp:RangeValidator ID="rvdSequence" runat="server" ControlToValidate="txtSequence" ErrorMessage="Please enter Sequence between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="1" Type="Integer" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSequence1" runat="Server" TargetControlID="rfvSequence" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSequence2" runat="Server" TargetControlID="rvdSequence" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Group_Status") %>'/>
        </td>            
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblActiveFrom" runat="server" Text="Active From"/></td>
        <td valign="top">
          <asp:UpdatePanel ID="udpActiveDate" runat="server" UpdateMode="Conditional">
          <ContentTemplate>
          <asp:TextBox ID="txtActiveFrom" runat="server" Width="90px" MaxLength="11"  class="cssTextBox" ontextchanged="txtActiveFrom_TextChanged" AutoPostBack="true" EnableViewState="false"/>
          <%-- Active From Validation --%>          
          <%--<ajaxToolkit:MaskedEditExtender ID="meeActiveFrom" runat="server" TargetControlID="txtActiveFrom" Mask="99/99/9999" MessageValidatorTip="true" MaskType="Date" DisplayMoney="Left" AcceptNegative="Left" />          --%>
          <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal" Format="dd-MMM-yyyy" />
          <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server"/>           
          <asp:CustomValidator ID="cvActiveFrom" runat="server" ErrorMessage="Invalid Date" Display="None" ControlToValidate="txtActiveFrom" onservervalidate="cvDate_ServerValidate" ></asp:CustomValidator>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceActiveFromFormat" runat="Server" TargetControlID="cvActiveFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
          &nbsp;&nbsp;
          <asp:label ID="lblActiveUntil" runat="server" Text="Active Until"/>
          &nbsp;&nbsp;
          <asp:TextBox ID="txtActiveUntil" runat="server" Width="90px" MaxLength="11" class="cssTextBox" ontextchanged="txtActiveUntil_TextChanged" AutoPostBack="true" EnableViewState="false"/>             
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
      
        <UserDefined:StandardUserListBrowse        id="ctrUserBrowse"        runat="server"/> 
     
      <br />
      <br />
     <%-- <div id="Container" onclick="postBackByObject();">--%>
        <%--<asp:UpdatePanel ID="udpTree" runat="server" UpdateMode="Conditional">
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
        <asp:button ID="btnCheck"  runat="server" CausesValidation="false" style="display: none" />--%>
     <%-- </div> --%> 
 
      <div style="text-align:right;">
        <table width="100%">
          <tr></tr>
          <tr>
            <td>
       
              <asp:Button ID="btnLockModeMaster" runat="server"                      Text="Edit Mode"  class="cssButton" CommandArgument="View" OnClick="btnLockModeMaster_Click"/>
              <asp:Button ID="btnAccessRight"     runat="server"                     Text="Access Rights"       class="cssButtonMid" OnClick="btnAccessRights_Click"/>
              <asp:Button ID="btnSaveMaster"     runat="server" CommandName="Update" Text="Save"       class="cssButton"/>
              <asp:Button ID="btnSaveNewMaster"  runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
              <asp:Button ID="btnDeleteMaster"   runat="server"                      Text="Delete"     class="cssButton" OnClick="btnDeleteMaster_Click"/>      
              <asp:Button ID="btnAddNewMaster"   runat="server"                      Text="Add New"    class="cssButton" OnClick="btnAddNewMaster_Click" />
              <asp:Button ID="btnAuditMaster"    runat="server" style="display:none"                     Text="Audit"      class="cssButton"                        OnClick="btnAuditMaster_Click"/>
              <asp:Button ID="btnPrintMaster" runat="server"  style="display:none"                    Text="Print"                          OnClick="btnPrintMaster_Click" class="cssButton"/>
              <asp:Button ID="btnCloseMaster" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseMaster_Click" class="cssButton" />
         
            </td>
          </tr>
        </table>
              
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteMaster" DisplayModalPopupID="mpeDeleteMaster"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteMaster"  runat="server" TargetControlID="btnDeleteMaster" PopupControlID="pnlDeleteMaster" OkControlID="btnDeleteMasterOK" CancelControlID="btnDeleteMasterCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDeleteMaster" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteMasterIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteMasterTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteMasterConfirmation" Text="Do you want to delete this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteMasterOK"     runat="server" Text="Delete" class="cssButton" />
              <asp:Button ID="btnDeleteMasterCancel" runat="server" Text="Cancel" class="cssButton" />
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

