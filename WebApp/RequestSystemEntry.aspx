<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="RequestSystemEntry.aspx.vb" Inherits="RequestSystemEntry" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <asp:ObjectDataSource ID="dtsServers" runat="server" TypeName="SystemAccessManager" DataObjectTypeName="SystemAccess" SelectMethod="GetSystemUsers" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSearchType"         Type="String" DefaultValue="N" />
      <asp:ControlParameter     ControlID="txtSearchSystemDesc"           Name="rStrSystemDescription"  Type="String" />
      <asp:QueryStringParameter Name="rStrSystemCompanyName"  Type="String" />
      <asp:ControlParameter     ControlID="txtEmployeeID"           Name="rStrEmployeeID"  Type="String" />
     
      <asp:QueryStringParameter Name="rStrEmployeeName"       Type="String" />
      <asp:ControlParameter Name="rStrOrgStructDeptCode" ControlID="txtOrgStruct" Type="String" />
      <asp:QueryStringParameter Name="rStrSourceTable"        Type="String" />
      <asp:Parameter            Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

    
      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />   
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtRequestSysNo"   runat="server"  />
      <asp:HiddenField ID="txtItemProvider"   runat="server" Value="ALL" />
     
       <%-- buttons --%>
 <div class="buttons">
  
        <asp:Label ID="lblPageTitle" runat="server" Text="Request System" CssClass="cssScreenTitle"/>
        <asp:Button ID="btnSaveRequestSystem"   runat="server"  Text="Create Request"       class="cssButtonLong" OnClick="btnCreateRequestSystem_Click"  style="display:none"/>
        <asp:Button ID="btnCloseRequestSystem"  runat="server" CommandName="Cancel" Text="Cancel"      class="cssButton" CausesValidation="False" OnClick="btnCloseRequestItem_Click" />
       
   </div>
 <br /><br /> 
      <asp:UpdatePanel runat="server" ID="udpSelectInfo" UpdateMode="Conditional"> <ContentTemplate>
      <table width="100%">
      
        <tr>
          <td  style="width:100px"><asp:label ID="lblEmployeeName" runat="server" Text="Employee Name" /></td>
          <td valign="top" >

             <asp:HiddenField ID="txtSelectedUserID" runat="server" OnValueChanged="txtSelectedUserID_OnValueChanged" Value="XXX"/>
              <asp:HiddenField ID="txtOrgStruct" runat="server" Value="XXX" />
             <asp:DropDownList ID="lstEmployee" runat="server"  Width="275px" class="cssDropdownMandatory" OnTextChanged="lstEmployee_OnSelectedIndexChanged" AutoPostBack="true" OnDataBound="lstEmployee_DataBound" />
           
            <asp:TextBox ID="txtEmployeeName" runat="server" Text="" Width="275px" MaxLength="100" class="cssTextBoxReadOnly" ReadOnly="true" Visible="false" />
            <UserDefined:GridPopup ID ="gppUser"
            Popup_URL = "popup_pages/EmployeeList.aspx"
            Popup_WindowName = "UserWindow"
            Popup_Width = "790px"
            Popup_Height = "485px"
            Popup_Left = "100px"
            Popup_Top = "100px"
            Parameter_Value1 = "System"
            Button_CSS = "cssButtonPopUp"
            AutoPostBack = "True"    
            TargetControlID = "ctl00_cphBody_txtSelectedUserID"  
            runat = "server"              />
            <asp:RequiredFieldValidator  Enabled="true" ID="rfvUserID" runat="server" ControlToValidate="lstEmployee" ErrorMessage="Please select employee" Display="None"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceUserID1" runat="Server" TargetControlID="rfvUserID" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />                     

          </td>
          <td style="width:100px"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID"  /></td>
          <td valign="top" >
            <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="350px" MaxLength="12" class="cssTextBoxReadOnly"  ReadOnly="true" />
          </td>        
        </tr>

       <asp:Panel runat="server" ID="pnlApplication">
        <tr>
          <td class="cssLabel"><asp:label ID="lblApplication" runat="server" Text="Application" /></td>
          <td valign="top" >
            <asp:TextBox runat="server" ID="txtSearchSystemDesc" CssClass="cssTextBox"></asp:TextBox>
            <asp:Button runat="server" ID="btnSearch" Text="Search" OnClick="btnSearch_Click" CssClass="cssButton" />
            <asp:DropDownList ID="lstApplication" runat="server" DataSourceID="dtsServers" DataTextField="System_Description" DataValueField="System_Code" Width="275px" class="cssDropdownMandatory"  style="display:none"/>
            <asp:RequiredFieldValidator ID="rfvApplication" runat="server" ControlToValidate="lstApplication" ErrorMessage="Please select Application" Display="none"/>
            <ajaxToolkit:ValidatorCalloutExtender ID="vceApplication" runat="Server" TargetControlID="rfvApplication" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />          
          </td>
          <td class="cssLabel"></td>
          <td valign="top" >
           
          </td>        
        </tr>
         <tr>
           <td colspan="3">
              <UserDefined:CustomGridview id="gvwServer" runat="server" 
                  DataSourceID="dtsServers" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="false" 
                  PageSize="10"
                  DataKeyNames="System_Code" 
                  AllowSorting="true"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="false"                                                                                 
                  CssClass="cssGridView" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
                <Columns>
                  <asp:TemplateField HeaderText="Sys Desc" SortExpression="System_Description" ItemStyle-Width ="350px">
                    <ItemTemplate >
                       <asp:HyperLink    ID="lnkSystemDesc"    Target="_self"  runat ="server" NavigateURL="" text='<%# Bind("System_Description") %>' Width="350px"/> 
                     
                        <asp:HiddenField  ID="txtSystemCode"                        runat="server"  Value='<%# Bind("System_Code") %>'/>
                        <asp:HiddenField  ID="txtCompanyCode"                        runat="server"  Value='<%# Bind("Company_Code") %>'/>
                        <asp:HiddenField  ID="txtNavigateUrl"                   runat="server"  Value='<%# Bind("Navigate_Url") %>'/>
                        <asp:HiddenField  ID="txtUserIDValue"                   runat="server"  Value='<%# Bind("User_ID_Value") %>'/>
                        <asp:HiddenField  ID="txtUserType"                   runat="server"  Value='<%# Bind("User_Type")%>'/>
                        <asp:HiddenField  ID="txtApprover1By"                   runat="server"  Value='<%# Bind("Approver1_By") %>'/>
                        <asp:HiddenField  ID="txtApprover2By"                   runat="server"  Value='<%# Bind("Approver2_By") %>'/>
                      <asp:HiddenField  ID="txtAccessTableName"                        runat="server"  Value='<%# Bind("Access_TableName") %>'/>
                        
                    </ItemTemplate>
                  </asp:TemplateField> 

                  <asp:TemplateField HeaderText="Add New" ItemStyle-HorizontalAlign="Center" ItemStyle-Width ="200px" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate >
                        <asp:HyperLink    ID="lnkAddNew"            Target="_self"  runat="server" navigateurl="" Text="New Access" Font-Underline="true" visible="false" />
                        <asp:HyperLink    ID="lnkAddNewTechnician"  Target="_self"  runat="server" navigateurl="" Text="New Admin" Font-Underline="true" visible="false" />
                        <asp:HyperLink    ID="lnkModify"            Target="_self"  runat="server" navigateurl="" Text="Modify Access"  Font-Underline="true" visible="false" />
                        <asp:HyperLink    ID="lnkModifyTechnician"  Target="_self"  runat="server" navigateurl="" Text="Modify Admin"  Font-Underline="true" visible="false" />
                        <asp:LinkButton  ID="btnAddNew" runat="server" Text="New Access" PostBackUrl="" Font-Underline="true" />
                        <asp:LinkButton ID="btnAddNewTechnician" runat="server" Text="New Admin" Visible="false" PostBackUrl="" Font-Underline="true"/>
                        <asp:LinkButton ID="btnModify" runat="server" Text="Modify Access" PostBackUrl="" Font-Underline="true"/>
                        <asp:LinkButton ID="btnModifyTechnician" runat="server" Text="Modify Admin" Visible="false" PostBackUrl="" Font-Underline="true"/>
                    </ItemTemplate>
                  </asp:TemplateField>
     
                </Columns>  
              </UserDefined:CustomGridview>

           </td>

         </tr>
     </asp:Panel>
         
      </table>   
      <br />
      <br />
 
      

        <asp:Button runat="server" ID="btnPopupShowSystemRequest" style="display: none" />
      <ajaxtoolkit:ModalPopupExtender    ID="mpeShowSystemRequest"  runat="server" TargetControlID="btnPopupShowSystemRequest" PopupControlID="pnlShowSystemRequest" CancelControlID="btnShowSystemRequestNo"   BackgroundCssClass="cssPopupModalBackground" />
      
      <asp:Panel ID="pnlShowSystemRequest" runat="server" CssClass="cssModalPopup" Style="display: none" ScrollBars="Auto">
        <table style="width:100%; text-align:left">
        <tr>
          <td style="width:50px"><asp:Image runat="server" ID="imgShowSystemRequest" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
          <td><asp:Label runat="server" ID="lblShowSystemRequestTitle" Text="Confirmation"/></td>
        </tr>
        </table>
         .............................................................................................................................
        <br /><br />
        <center><asp:Literal runat="server" ID="litShowSystemRequest" Text="Do you want to continue to setup the access right?"/></center>
        <br />
        <asp:Literal runat="server" ID="litRoleConfirmation" Text="Please confirm the account type for the user: "/>
        <asp:DropDownList runat="server" ID="lstUserType" >
          <asp:ListItem Text="Requester" Value ="User" Selected="True" ></asp:ListItem>
          <asp:ListItem Text="Handler" Value ="Technician"></asp:ListItem>
        </asp:DropDownList>
            <div style="text-align: center;">
              <br><br>
              <asp:Button ID="btnShowSystemRequestOK" runat="server" Text="Yes" class="cssButton" OnClick="btnShowSystemRequestOK_Click" />
              <asp:Button ID="btnShowSystemRequestNo" runat="server" Text="No" class="cssButton"   />
            </div>
        
        <br />
      </asp:Panel> 
      
  </ContentTemplate></asp:UpdatePanel>

</asp:Content>

