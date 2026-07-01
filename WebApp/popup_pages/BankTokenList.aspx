<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeFile="BankTokenList.aspx.vb" Inherits="BankTokenList" %> 
 
<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

 
  <%-- grid --%>
  <asp:ObjectDataSource ID="dtsList" runat="server" TypeName="ItemBankTokenManager" DataObjectTypeName="ItemBankToken" SelectMethod="GetItemBankTokenList" SortParameterName="rStrSort">
    <SelectParameters> 
      <asp:Parameter DefaultValue=""    Name  ="rStrBankCode"  Type="String"   />
      <asp:Parameter DefaultValue=""    Name  ="rStrLocationCode"  Type="String"   />
      <asp:Parameter DefaultValue=""    Name  ="rStrOrgStructCode"  Type="String"   />  
      <asp:ControlParameter ControlID="txtEntityGroup"         Name="rStrEntityGroup" Type="String" />
      <asp:Parameter DefaultValue=""         Name="rStrBankTokenRefNo" Type="String"  />  
      <asp:ControlParameter ControlID="txtEmpID" DefaultValue="" Name="rStrEmpID" Type="String" />
      <asp:Parameter DefaultValue="A"    Name  ="rStrStatus"  Type="String"   />
      <asp:Parameter     Name="rObjMessage"    Type="Object" Direction="ReturnValue" /> 
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMBANKTOKENHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource> 
    <%-- search --%> 
<div class="cssSearchPanel" style ="border: solid 1px;"> 
      <table style="margin-top:10px">
      <tr>
        <td style="width:150px"><asp:Label ID="lblEntityGroup" runat="server" Text="Company Group" /></td>
        <td style="width:350px"><asp:TextBox ID="txtEntityGroup" runat="server" class="cssTextBox" MaxLength="30" ReadOnly="true" Width="350px" /></td>
         <td style="width:20px"> </td> 
        <td> </td>
      </tr> 
      <tr>
        <td style="width:150px"><asp:Label ID="lblBankTokenRefNo" runat="server" Text="Ref No"/> </td>
        <td style="width:350px">
            <asp:HiddenField ID="txtRequestSysNo" runat="server" />
            <asp:HiddenField ID="txtEmpID" runat="server" />
            <asp:HiddenField ID="txtBankTokenSysNo" runat="server" />
            <asp:DropDownList ID="lstBankToken" runat="server" DataSourceID="dtsList" DataTextField="BankToken_RefNo" DataValueField="BankToken_SysNo" 
                Width="350px" class="cssDropdown" OnDataBound="lst_DataBound" OnSelectedIndexChanged ="lstBankToken_OnSelectedIndexChanged" AutoPostBack ="true"/>
            <asp:RequiredFieldValidator ID="rfvBankToken" runat="server" 
            ControlToValidate="lstBankToken" Display="None" ValidationGroup="select"
            ErrorMessage="Please select Token No/ Bank Access Code" InitialValue="" />
          <ajaxToolkit:ValidatorCalloutExtender ID="rfvStatus_ValidatorCalloutExtender" runat="Server" 
            TargetControlID="rfvBankToken" HighlightCssClass="cssTextBoxError" Width="200px" 
            WarningIconImageUrl="~/images/icons/iconwarning.gif" 
            CloseImageUrl="~/images/icons/iconclose.gif" /> 
        </td> 
        <td ></td> 
        <td>
          <asp:Button ID="btnSelect" runat="server" Text="Select"    class="cssButton" ValidationGroup="select" />
          <asp:Button ID="btnHandover" runat="server" Text="Handover Item"    class="cssButtonSemiLong"  />   
         </td>
      </tr> 
      </table>  
   </div>  
  <br /> 
  <br /> 
    <asp:Label ID="lblExisting" runat="server" Text="Existing Bank Token"></asp:Label>
    <UserDefined:CustomGridview ID="gvwExisting" runat="server" CellPadding="4" PagerSettings-Position="Top"
            GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="true" EmptyDataText="There is no record found"
            AutoGenerateColumns="false" CssClass="cssGridView" HeaderStyle-CssClass="cssGridViewHeader"
            RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
            PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
            RowStyle-VerticalAlign="Top"   Width ="100%">
            <Columns>
              <asp:BoundField DataField="OrgStruct_Desc" SortExpression="OrgStruct_Desc" HeaderText="Company"  HeaderStyle-Width ="300px"/>  
              <asp:BoundField DataField="Bank_Desc" SortExpression="Bank_Desc" HeaderText="Bank" HeaderStyle-Width ="200px"/>
              <asp:BoundField DataField="Location_Desc" SortExpression="Location_Desc" HeaderText="Bank Location"  HeaderStyle-Width ="200px"/> 
              <asp:BoundField DataField="AccessRight_Desc" SortExpression="AccessRight_Desc" HeaderText="Access"  HeaderStyle-Width ="200px"/>
            </Columns>
          </UserDefined:CustomGridview>
    <br /> 
  <br />
        <asp:Label ID="lblNew" runat="server" Text="New Bank Token"></asp:Label>
        <UserDefined:CustomGridview ID="gvwNew" runat="server" CellPadding="4" PagerSettings-Position="Top"
            GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="true" EmptyDataText="There is no record found"
            AutoGenerateColumns="false" CssClass="cssGridView" HeaderStyle-CssClass="cssGridViewHeader"
            RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
            PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
            RowStyle-VerticalAlign="Top"   Width ="100%">
            <Columns> 
              <asp:BoundField DataField="BankToken_Company_Desc" SortExpression="" HeaderText="Company"  HeaderStyle-Width ="300px"/>  
              <asp:BoundField DataField="BankToken_Bank_Desc" SortExpression="" HeaderText="Bank" HeaderStyle-Width ="200px"/>
              <asp:BoundField DataField="BankToken_BankLocation_Desc" SortExpression="" HeaderText="Bank Location"  HeaderStyle-Width ="200px"/>
              <asp:BoundField DataField="BankToken_AccessRight_Desc" SortExpression="" HeaderText="Access"  HeaderStyle-Width ="200px"/>
              <asp:TemplateField HeaderText="Action"  SortExpression="" ItemStyle-Width ="300px">
                <ItemTemplate >
                    <asp:HiddenField ID="txtEntityGroupCode" runat="server"  value ='<%# Eval("BankToken_CompanyGroup_Code")%>' />
                    <asp:Label       ID="lblBankTokenAction"     runat="server" Text='<%# Eval("BankToken_Action_Desc") + " " + Eval("BankToken_AccessRight_Desc")%>'      Width="150px"   />
                </ItemTemplate>
                </asp:TemplateField>
            </Columns>
          </UserDefined:CustomGridview>



  <%-- Confirmation handover --%> 
  <ajaxtoolkit:ModalPopupExtender ID="mpeHandover"  runat="server" TargetControlID="btnHandover" PopupControlID="pnlHandover"  
      CancelControlID ="btnHandoverCancel" OkControlID="btnHandoverOK" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlHandover" runat="server" CssClass="cssModalPopup"  >
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image ID="Image2" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
      <td><asp:Label runat="server" ID="lblHandoverTitle" Text="Confirmation"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center>
      <asp:Literal runat="server" ID="litHandover" Text=""/> 
    </center>
    <div style="text-align: center;">
      <br><br>
      <asp:Button ID="btnHandoverOK" runat="server" Text="OK" class="cssButton"    /> 
      <asp:Button ID="btnHandoverCancel" runat="server" Text="Cancel" class="cssButton"   /> 
    </div>
  </asp:Panel>  
 
</asp:Content>

