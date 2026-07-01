<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="MasterEmailNotification.aspx.vb" Inherits="MasterEmailNotification" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" Assembly="BL" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

<ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select, insert, delete, update OrgStruct --%>



       
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
       
    <%-- buttons --%>
     <div class="buttons">
         <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/> 
         <asp:Button ID="btnLockModeEmail" runat="server"                      Text="Edit Mode"  class="cssButton" CommandArgument="View" OnClick="btnLockModeEmail_Click" CausesValidation="false"/>
         <asp:Button ID="btnSaveEmail"     runat="server"  Text="Save"       class="cssButton" OnClick="btnSaveEmail_Click" />
         <asp:Button ID="btnCloseEmail"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseEmail_Click" Style="display: none" />   
     </div> 
<br /><br /> 
  <table><tr><td>
       <UserDefined:CustomGridview id="gvwEmailList" runat="server" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Email" 
                  AllowSorting="False"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="False"                                                                                 
                  CssClass="table table-bordered table-condensed table-hover" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                  Width="400px">            
          <Columns>
            <asp:TemplateField HeaderText="Email" SortExpression="Email" ItemStyle-Width ="340px">
              <ItemTemplate >
               <asp:TextBox ID="txtEmail"     runat="server"  Text='<%# Bind("Email") %>'  Width="300px" class="cssTextBoxMandatory" MaxLength ="50"  OnTextChanged="_Changed"   AutoPostBack="true"   />
              <%-- Conn Database Validation --%>
              <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter email" Display="None"  Enabled = "false" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail"  CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 
              <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail2" runat="Server" TargetControlID="revEmail" />
              
            </ItemTemplate>
            
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"> 
            <ItemTemplate >
                <asp:ImageButton ID = "btnDelete"   runat="server"  ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDelete_Click"  />
            </ItemTemplate>
          </asp:TemplateField> 
          </Columns>  
        </UserDefined:CustomGridview>

    </td>

 <td valign="top">
        <asp:Button ID="btnAddNewEmail" runat="server" Text="Add New" OnClick="btnAddNewEmail_Click" class="cssButton" Visible="false" CausesValidation="False" />        
         <asp:Label ID="lblEmailValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
      </td>
         </tr></table>

      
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
</asp:Content>


