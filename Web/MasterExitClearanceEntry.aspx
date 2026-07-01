<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="MasterExitClearanceEntry.aspx.vb" Inherits="MasterExitClearanceEntry" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>



  
<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update master --%>
  <asp:ObjectDataSource ID="dtsMasterExitClearance" runat="server" DataObjectTypeName="ExitClearanceDetail" TypeName="ExitClearanceDetailManager"
       SelectMethod="GetMasterExitClearance"
       InsertMethod="InsertUpdateMasterExitClearance" 
       UpdateMethod="InsertUpdateMasterExitClearance" 
       DeleteMethod="DeleteMasterExitClearance">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="InputOutput" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  

  <%-- select status --%>
  <asp:ObjectDataSource ID="dtsMasterListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- select Mandatory --%>
  <asp:ObjectDataSource ID="dtsMandatory" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSYESNO" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
 
    <%-- select handler --%> 
    <asp:ObjectDataSource ID="dtsExitClearanceHandler" runat="server" SelectMethod="GetUserHandlerList" TypeName="ExitClearanceDetailManager">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtUserID" Name="rStrUserID" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
    
    <asp:HiddenField ID="txtUserID" runat="server" />
    <UserDefined:CustomFormView ID="frmExitClearance" runat="server" DataSourceID="dtsMasterExitClearance">
        <%-- insert item template --%>
        <InsertItemTemplate>
        
          <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
          <asp:HiddenField ID="txtSaveNew"     runat="server" />
          
    <%-- buttons --%>
     <div class="buttons">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/> 
            <asp:Button ID="btnSaveMasterExitClearance"    runat="server" CommandName="Insert" Text="Save"       class="cssButton" />
            <asp:Button ID="btnSaveNewMasterExitClearance" runat="server" CommandName="Insert" Text="Save & New" class="cssButtonMid"    CommandArgument="SaveNew"/>
            <asp:Button ID="btnCloseMasterExitClearance"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton"       CausesValidation="False"    OnClick="btnCloseMasterExitClearance_Click" />
          
     </div>  <br /><br />          
          <table>
              <tr>
                <td class="cssLabel"><asp:label ID="lblCode" runat="server" Text="Code"/></td>
                <td>
                  <asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("ExitClearanceCheckList_Code") %>' Width="100px" MaxLength="6" class="cssTextBoxMandatory" />
                  <%-- Code Validation --%>
                  <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode" ErrorMessage="Please enter Code information" Display="None"/>
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceCode1" runat="Server" TargetControlID="rfvCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
                  <asp:RegularExpressionValidator runat="server" ID="revCode" ControlToValidate="txtCode" ErrorMessage="Please enter the following range of characters a-z, A-Z, 0-9 and spacing is not allowed" Display="None"/>
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceCode2" runat="Server" TargetControlID="revCode" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     
                </td>
              </tr>
              <tr>
                <td class="cssLabel"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
                <td>
                  <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("ExitClearanceCheckList_Desc") %>' Width="450px" MaxLength="250"  Height ="60px" TextMode ="MultiLine" class="cssTextBoxMandatory" />
                  <%-- Description Validation --%>
                  <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ErrorMessage="Please enter Description information" Display="None"/>
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceDescription" runat="Server" TargetControlID="rfvDescription" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                </td>
              </tr>
              <tr>
                <td class="cssLabel"><asp:label ID="lblDescriptionLocal" runat="server" Text="Description (Local)"/></td>
                <td>
                  <asp:TextBox ID="txtDescriptionLocal" runat="server" Text='<%# Bind("ExitClearanceCheckList_DescLocal") %>' Width="450px" MaxLength="250"  Height ="60px" TextMode ="MultiLine" class="cssTextBox" />
                </td>
              </tr> 
              <tr>
                <td class="cssLabel"><asp:label ID="lblExitClearanceHandler" runat="server" Text="Handler"/></td>
                <td>
                  <asp:DropDownList ID="lstExitClearanceHandler" runat="server" DataSourceID="dtsExitClearanceHandler" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstExitClearanceHandler_DataBound" />
                  <%-- Validation --%>
                  <asp:RequiredFieldValidator ID="rfvExitClearanceHandler" runat="server" ControlToValidate="lstExitClearanceHandler" ErrorMessage="Please select Handler" Display="None" InitialValue=""/>
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceExitClearanceHandler" runat="Server" TargetControlID="rfvExitClearanceHandler" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                </td>            
              </tr> 
              <tr>
                <td class="cssLabel"><asp:label ID="lblMandatory" runat="server" Text="Mandatory"/></td>
                <td>
                  <asp:DropDownList ID="lstMandatory" runat="server" DataSourceID="dtsMandatory" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstMandatory_DataBound" SelectedValue='<%# Bind("Mandatory") %>'/>
                  <%-- Validation --%>
                  <asp:RequiredFieldValidator ID="rfvMandatory" runat="server" ControlToValidate="lstMandatory" ErrorMessage="Please select Mandatory" Display="None" InitialValue=""/>
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceMandatory" runat="Server" TargetControlID="rfvMandatory" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                </td>            
              </tr> 
              
                     
              <tr>
                <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
                <td>
                  <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstStatusCode_DataBound" SelectedValue='<%# Bind("Status") %>'/>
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
              <asp:Button ID="btnLockModeMasterExitClearance" runat="server"                      Text="Edit Mode"  class="cssButton" CommandArgument="View" OnClick="btnLockModeMasterExitClearance_Click"/>
              <asp:Button ID="btnSaveMasterExitClearance"     runat="server" CommandName="Update" Text="Save"       class="cssButton"/>
              <asp:Button ID="btnSaveNewMasterExitClearance"  runat="server" CommandName="Update" Text="Save & New" class="cssButtonMid" CommandArgument="SaveNew"/>
              <asp:Button ID="btnDeleteMasterExitClearance"   runat="server" CommandName="Delete" Text="Delete"     class="cssButton"/>      
              <asp:Button ID="btnAddNewMasterExitClearance"   runat="server"                      Text="Add New"    class="cssButton" OnClick="btnAddNewMasterExitClearance_Click" />
              <asp:Button ID="btnPrintMasterExitClearance" runat="server" Style="display: none" Text="Print"                          OnClick="btnPrintMasterExitClearance_Click" class="cssButton"/>
              <asp:Button ID="btnAuditMasterExitClearance"    runat="server"   Style="display: none"                    Text="Audit"      class="cssButton"                        OnClick="btnAuditMasterExitClearance_Click"/>
              <asp:Button ID="btnCloseMasterExitClearance" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseMasterExitClearance_Click" class="cssButton" />
     </div> <br /><br />
          
          <table>
              <tr>
                <td class="cssLabel"><asp:label ID="lblCode" runat="server" Text="Code"/></td> 
                <td><asp:TextBox ID="txtCode" runat="server" Text='<%# Bind("ExitClearanceCheckList_Code") %>' Width="100px" ReadOnly="true" class="cssTextBoxReadOnly" /></td>
        
              </tr>
              <tr>
                <td class="cssLabel"><asp:label ID="lblDescription" runat="server" Text="Description"/></td>
                <td>
                  <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("ExitClearanceCheckList_Desc") %>' Width="450px" Height ="60px" TextMode ="MultiLine" MaxLength="250"  ReadOnly="true"  class="cssTextBoxReadOnly" />
                  <%-- Description Validation --%>
                   
                </td>
              </tr>
              <tr>
                <td class="cssLabel"><asp:label ID="lblDescriptionLocal" runat="server" Text="Description (Local)"/></td>
                <td>
                  <asp:TextBox ID="txtDescriptionLocal" runat="server" Text='<%# Bind("ExitClearanceCheckList_DescLocal") %>' Width="450px" Height ="60px"  TextMode ="MultiLine"  MaxLength="250" class="cssTextBox" />
                </td>
              </tr> 
              <tr>
                <td class="cssLabel"><asp:label ID="lblExitClearanceHandler" runat="server" Text="Handler"/></td>
                <td>
                  <asp:TextBox ID="TxtExitClearanceHandler" runat="server" Text='<%# Bind("ExitClearanceHandler_Code") %>' Width="200px"   ReadOnly="true"  class="cssTextBoxReadOnly" />
                  
                  
                </td>            
              </tr> 
              <tr>
                <td class="cssLabel"><asp:label ID="lblMandatory" runat="server" Text="Mandatory"/></td>
                <td>
                  <asp:DropDownList ID="lstMandatory" runat="server" DataSourceID="dtsMandatory" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstMandatory_DataBound" SelectedValue='<%# Bind("Mandatory") %>'/>
                  <%-- Validation --%>
                  <asp:RequiredFieldValidator ID="rfvMandatory" runat="server" ControlToValidate="lstMandatory" ErrorMessage="Please select Mandatory" Display="None" InitialValue=""/>
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceMandatory" runat="Server" TargetControlID="rfvMandatory" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                </td>            
              </tr> 
              <tr>
                <td class="cssLabel"><asp:label ID="lblSequence" runat="server" Text="Sequence"/></td>
                <td>
                  <asp:TextBox ID="txtSequence" runat="server" Text='<%# Bind("Sequence") %>' Width="450px" MaxLength="50" class="cssTextBox" />
                <%-- Sequence Validation  --%>   
                  <asp:RequiredFieldValidator ID="rfvSequence" runat="server" ControlToValidate="txtSequence" ErrorMessage="Please enter Sequence information" Display="none"/>
                  <asp:RangeValidator ID="rvdSequence" runat="server" ControlToValidate="txtSequence" ErrorMessage="Please enter Sequence between 1 and 999 and no decimal point is allowed" MaximumValue="999" MinimumValue="1" Type="Integer" Display="none"/>
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceSequence1" runat="Server" TargetControlID="rfvSequence" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
                  <ajaxToolkit:ValidatorCalloutExtender ID="vceSequence2" runat="Server" TargetControlID="rvdSequence" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
                </td>
              </tr> 
                     
              <tr>
                <td class="cssLabel"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
                <td>
                  <asp:DropDownList ID="lstStatusCode" runat="server" DataSourceID="dtsMasterListStatus" DataTextField="Description" DataValueField="Code" Width="200px" class="cssDropdownMandatory" ondatabound="lstStatusCode_DataBound" SelectedValue='<%# Bind("Status") %>'/>
                </td>            
              </tr>
            </table>               
          
                    
          <div style="text-align:right;">
            <br> 

              <ajaxToolkit:ConfirmButtonExtender ID="btnConfirmDelete" runat="server" TargetControlID="btnDeleteMasterExitClearance" DisplayModalPopupID="mpeDeleteMaster"/>                   
              <ajaxtoolkit:ModalPopupExtender    ID="mpeDeleteMaster"  runat="server" TargetControlID="btnDeleteMasterExitClearance" PopupControlID="pnlDeleteMaster" OkControlID="btnDeleteMasterOK" CancelControlID="btnDeleteMasterCancel" BackgroundCssClass="cssPopupModalBackground" />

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