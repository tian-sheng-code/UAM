<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="OrgStructEntry.aspx.vb" Inherits="OrgStructEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/OrgStructDeptBrowse.ascx"        TagName="OrgStructDeptBrowse"        TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/OrgStructDefaultSysBrowse.ascx"        TagName="OrgStructDefaultSysBrowse"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update OrgStruct --%>
  <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" DataObjectTypeName="OrgStruct" TypeName="OrgStructManager"
       SelectMethod="GetOrgStruct"
       InsertMethod="InsertUpdateOrgStruct" 
       UpdateMethod="InsertUpdateOrgStruct" 
       DeleteMethod="DeleteOrgStruct">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- OrgStruct status --%>
  <asp:ObjectDataSource ID="dtsOrgStructListStatus" runat="server" SelectMethod="GetSYS_OrgStructHeadStatusList" TypeName="OrgStructManager">
  
  </asp:ObjectDataSource>

  <UserDefined:CustomFormView ID="frmOrgStruct" runat="server" DataSourceID="dtsOrgStruct">

    <%-- insert item template --%>
    <InsertItemTemplate>
    
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       
    <%-- buttons --%>
     <div class="buttons">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/> 
            <asp:Button ID="btnSaveOrgStruct"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
            <asp:Button ID="btnSaveNewOrgStruct" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
            <asp:Button ID="btnCloseOrgStruct"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseOrgStruct_Click" />   
     </div> 
<br /><br /> 


      <table>
      <tr>
        <td class="cssLabel"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
        <td>
          <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("OrgStruct_Code") %>' Width="100px" MaxLength="6" class="cssTextBoxMandatory" />
          <%-- Code Validation --%>
          <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
          <asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtCode" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     
        </td>
      </tr>
  
      <tr>
        <td class="cssLabel"><asp:label ID="lblShortName" runat="server" Text="Short Name"/></td>
        <td>
          <asp:TextBox ID="txtShortName" runat="server" Text='<%# Bind("Short_Name") %>' Width="450px" MaxLength="12" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvShortName" runat="server" ControlToValidate="txtShortName" ErrorMessage="Please enter Short Name information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceShortName" runat="Server" TargetControlID="rfvShortName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
        <td>
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("OrgStruct_Desc") %>' Width="450px" MaxLength="100" class="cssTextBoxMandatory" />
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsOrgStructListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'/>
        </td>            
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblParentOrgStruct" runat="server" Text="Parent Structure" style="display:none"/></td>
        <td>
          <asp:TextBox ID="txtParentOrgStruct" runat="server" Text='<%# Bind("Parent_OrgStruct_Code") %>' Width="450px" MaxLength="0" class="cssTextBox" style="display:none"/>
        </td>
      </tr>   
          <tr>
        <td class="cssLabel"><asp:label ID="lblLevelCode" runat="server" Text="Level" style="display:none"/></td>
        <td>
          <asp:TextBox ID="txtLevelCode" runat="server" Text='<%# Bind("OrgStruct_Level_Code") %>' Width="450px" MaxLength="3" class="cssTextBoxMandatory"  style="display:none"/>
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvLevelCode" runat="server" ControlToValidate="txtLevelCode" ErrorMessage="Please enter Level information" Display="none"/>
          <asp:RangeValidator ID="rvdLevelCode" runat="server" ControlToValidate="txtLevelCode" ErrorMessage="Please enter Level between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="1" Type="Integer" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLevelCode1" runat="Server" TargetControlID="rfvLevelCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLevelCode2" runat="Server" TargetControlID="rvdLevelCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmailNotification" runat="server" Text="Email Notification" /></td>
        <td>
          <asp:HiddenField ID="txtEmailNotification" runat="server" Value='<%# Bind("Email_Notification") %>' />   
          <asp:CheckBox ID="chkEmailNotification" runat="server" Text="" Checked="true"/>
        </td>
      </tr> 
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmployeeCompany" runat="server" Text="Employee Company List" /></td>
        <td>
          <asp:HiddenField ID="txtEmployeeCompany" runat="server" Value='<%# Bind("Employee_Company")%>' />   
          <asp:CheckBox ID="chkEmployeeCompany" runat="server" Text="" Checked="true"/>
        </td>
      </tr> 
      <tr>
        <td class="cssLabel"><asp:label ID="lblBankTokenCompany" runat="server" Text="Bank Token Company List" /></td>
        <td>
          <asp:HiddenField ID="txtBankTokenCompany" runat="server" Value='<%# Bind("BankToken_Company")%>' />   
          <asp:CheckBox ID="chkBankTokenCompany" runat="server" Text="" Checked="true"/>
        </td>
      </tr>                  
      </table>   
      

   
      
    </InsertItemTemplate>
    
    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      
           
    <%-- buttons --%>
     <div class="buttons">
          <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/> 
          <asp:Button ID="btnLockModeOrgStruct" runat="server"                      Text="Edit Mode"  class="cssButton" CommandArgument="View" OnClick="btnLockModeOrgStruct_Click" CausesValidation="false"/>
          <asp:Button ID="btnSaveOrgStruct"     runat="server" CommandName="Update" Text="Save"       class="cssButton"/>
          <asp:Button ID="btnSaveNewOrgStruct"  runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
          <asp:Button ID="btnDeleteOrgStruct"   runat="server" CommandName="Delete" Text="Delete"     class="cssButton" style="display:none"/>      
          <asp:Button ID="btnAddNewOrgStruct"   runat="server"                      Text="Add New"    class="cssButton" OnClick="btnAddNewOrgStruct_Click" />
          <asp:Button ID="btnAuditOrgStruct"    runat="server"                      Text="Audit"      class="cssButton"   Style="display: none"   OnClick="btnAuditOrgStruct_Click"/>
          <asp:Button ID="btnPrintOrgStruct" runat="server" Style="display: none" Text="Print"                          OnClick="btnPrintOrgStruct_Click" class="cssButton"/>
          <asp:Button ID="btnCloseOrgStruct" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseOrgStruct_Click" class="cssButton" />
     </div> <br><br>

      <table>
      <tr>
        <td class="cssLabel"><asp:label ID="lblCode" runat="server" Text="Code" Width="250px"/></td>
        <td><asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("OrgStruct_Code") %>' Width="100px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
      </tr>
     
      <tr>
        <td class="cssLabel"><asp:label ID="lblShortName" runat="server" Text="Short Name"/></td>
        <td>
          <asp:TextBox ID="txtShortName" runat="server" Text='<%# Bind("Short_Name") %>' Width="450px" MaxLength="12" class="cssTextBoxMandatory" />
          <%-- Description Validation --%>
         <asp:RequiredFieldValidator ID="rfvShortName" runat="server" ControlToValidate="txtShortName" ErrorMessage="Please enter Short Name information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceShortName" runat="Server" TargetControlID="rfvShortName" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          

           </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
        <td>
          <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("OrgStruct_Desc") %>' Width="450px" MaxLength="100" class="cssTextBox" />
          <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
       
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td>
          <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsOrgStructListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" SelectedValue='<%# Bind("Status") %>'/>
        </td>            
      </tr>
       <tr>
        <td class="cssLabel"><asp:label ID="lblParentOrgStruct" runat="server" Text="Parent Structure" style="display:none"/></td>
        <td>
          <asp:TextBox ID="txtParentOrgStruct" runat="server" Text='<%# Bind("Parent_OrgStruct_Code") %>' Width="450px" MaxLength="0" class="cssTextBox" style="display:none"/>
        </td>
      </tr> 
       <tr>
        <td class="cssLabel"><asp:label ID="lblLevelCode" runat="server" Text="Level" style="display:none"/></td>
        <td>
          <asp:TextBox ID="txtLevelCode" runat="server" Text='<%# Bind("OrgStruct_Level_Code") %>' Width="450px" MaxLength="0" class="cssTextBoxMandatory" style="display:none"/>
          <%-- Description Validation --%>
          <asp:RequiredFieldValidator ID="rfvLevelCode" runat="server" ControlToValidate="txtLevelCode" ErrorMessage="Please enter LevelCode information" Display="none"/>
          <asp:RangeValidator ID="rvdLevelCode" runat="server" ControlToValidate="txtLevelCode" ErrorMessage="Please enter LevelCode between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="1" Type="Integer" Display="none"/>
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLevelCode1" runat="Server" TargetControlID="rfvLevelCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          <ajaxToolkit:ValidatorCalloutExtender ID="vceLevelCode2" runat="Server" TargetControlID="rvdLevelCode" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
        </td>
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmailNotification" runat="server" Text="Email Notification" /></td>
        <td>
          <asp:HiddenField ID="txtEmailNotification" runat="server" Value='<%# Bind("Email_Notification") %>' />   
          <asp:CheckBox ID="chkEmailNotification" runat="server" Text="" />
        </td>
      </tr> 
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmployeeCompany" runat="server" Text="Employee Company List" /></td>
        <td>
          <asp:HiddenField ID="txtEmployeeCompany" runat="server" Value='<%# Bind("Employee_Company")%>' />   
          <asp:CheckBox ID="chkEmployeeCompany" runat="server" Text="" Checked="true"/>
        </td>
      </tr> 
      <tr>
        <td class="cssLabel"><asp:label ID="lblBankTokenCompany" runat="server" Text="Bank Token Company List" /></td>
        <td>
          <asp:HiddenField ID="txtBankTokenCompany" runat="server" Value='<%# Bind("BankToken_Company")%>' />   
          <asp:CheckBox ID="chkBankTokenCompany" runat="server" Text="" Checked="true"/>
        </td>
      </tr>                 
      </table>   
      
      <UserDefined:OrgStructDefaultSysBrowse        id="ctrOrgStructDefaultSysBrowse"        runat="server"/>  
      
         <UserDefined:OrgStructDeptBrowse        id="ctrOrgStructDeptBrowse"        runat="server"/>  
       
     
      <div style="text-align:right;">
        <br>
        <%-- 
        <asp:UpdatePanel ID="udpOrgStruct" runat="server">
        <ContentTemplate> 
        --%>
          
          <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteOrgStruct" DisplayModalPopupID="mpeDeleteOrgStruct"/>                   
          <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteOrgStruct"  runat="server" TargetControlID="btnDeleteOrgStruct" PopupControlID="pnlDeleteOrgStruct" OkControlID="btnDeleteOrgStructOK" CancelControlID="btnDeleteOrgStructCancel" BackgroundCssClass="cssPopupModalBackground" />

          <asp:Panel ID="pnlDeleteOrgStruct" runat="server" CssClass="cssModalPopup" Style="display: none">
            <table style="width:100%; text-align:left">
            <tr>
              <td style="width:50px"><asp:Image runat="server" ID="imgDeleteOrgStructIcon" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
              <td><asp:Label runat="server" ID="lblDeleteOrgStructTitle" Text="Confirmation"/></td>
            </tr>
            </table>
            .............................................................................................................................
            <br /><br />
            <center><asp:Literal runat="server" ID="litDeleteOrgStructConfirmation" Text="Do you want to delete this record?"/></center>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnDeleteOrgStructOK"     runat="server" Text="Delete" class="cssButton" />
              <asp:Button ID="btnDeleteOrgStructCancel" runat="server" Text="Cancel" class="cssButton" />
            </div>
          </asp:Panel>                  
          
         
          
        <%--
        </ContentTemplate>
        </asp:UpdatePanel>
        --%>
        
        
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


