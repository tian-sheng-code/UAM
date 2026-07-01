<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="MasterBankTokenDeptBrowse.aspx.vb" Inherits="MasterBankTokenDeptBrowse" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

<ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select, insert, delete, update OrgStruct --%>


  <%-- OrgStruct status --%>
  <asp:ObjectDataSource ID="dtsDeptList" runat="server" SelectMethod="GetDeptList" TypeName="OrgStructManager">
        <SelectParameters>
      <asp:QueryStringParameter Name="rStrOrgStruct_Code" DefaultValue="" ConvertEmptyStringToNull="True" />
    </SelectParameters> 
  </asp:ObjectDataSource>

       
      <asp:HiddenField ID="txtSaveNew"     runat="server" />

            <div class="col-12" style="margin-bottom: 25px;">
            <div class="title2">
                <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
            </div>
        </div>
       
    <%-- buttons --%>

           <div class="buttons" style="margin-bottom: 7px;">

            <div class="btn-group-customize btn-group">

         <asp:Button ID="btnLockModeBankTokenDept" runat="server"                      Text="Edit Mode"  class="cssButton" CommandArgument="View" OnClick="btnLockModeBankTokenDept_Click" CausesValidation="false"/>
         <asp:Button ID="btnSaveBankTokenDept"     runat="server"  Text="Save"       class="cssButton" OnClick="btnSaveBankTokenDept_Click" />
         <asp:Button ID="btnCloseBankTokenDept"   runat="server" CommandName="Cancel" Text="Close"      class="cssButton" CausesValidation="False" OnClick="btnCloseBankTokenDept_Click" Style="display: none" />   
            </div>

        </div>
   
<br /><br /> 
  <table><tr><td>
       <UserDefined:CustomGridview id="gvwBankTokenDeptBrowse" runat="server" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Dept_Code" 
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
            <asp:TemplateField HeaderText="Code" SortExpression="Dept_Code" ItemStyle-Width ="100px" Visible="false" >
              <ItemTemplate >
                <asp:Label ID="lblBankTokenDeptCode" runat="server" Text='<%# Bind("Dept_Code")%>' />
              
              </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Description" SortExpression="Dept_Desc" ItemStyle-Width ="300px">
              <ItemTemplate >
                <asp:Label  ID="lblBankTokenDeptDesc" runat="server" Text='<%# Eval("Dept_Desc") + " (" + Eval("OrgStruct_Desc") + ")" %>'/>
                <asp:DropDownList ID="lstBankTokenDept" runat="server" DataSourceID="dtsDeptList" DataTextField="FullDesc" DataValueField="Code" Width="350px" class="cssDropdownMandatory" OnDataBound="lstBankTokenDept_DataBound"   OnSelectedIndexChanged="lstBankTokenDept_SelectedIndexChanged" AutoPostBack ="true"  />
                <asp:RequiredFieldValidator ID="rfvBankTokenDept" runat="server" ControlToValidate="lstBankTokenDept" ErrorMessage='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Message.DepartmentRequired ,"Please enter Department") %>' Display="None"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceBankTokenDept" runat="Server" TargetControlID="rfvBankTokenDept" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
               
            </ItemTemplate>
            
            </asp:TemplateField> 
            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
              <ItemTemplate >
                <asp:ImageButton ID="btnDeleteBankTokenDept" runat="server" ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDeleteBankTokenDept_Click" CausesValidation="false"  />
              </ItemTemplate>
            </asp:TemplateField> 
          </Columns>  
        </UserDefined:CustomGridview>

    </td>

 <td valign="top">
        <asp:Button ID="btnAddNewBankTokenDept" runat="server" Text="Add New" OnClick="btnAddNewBankTokenDept_Click" class="cssButton" Visible="false" CausesValidation="False" />        
         <asp:Label ID="lblBankTokenDeptValueChanged" runat="server" Text="*" CssClass="cssLabelError" Visible="False" />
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


