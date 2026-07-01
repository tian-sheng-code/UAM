<%@ Page Title="" Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeBehind="BankTokenDetailPopup.aspx.vb" Inherits="popup_pages_BankTokenDetailPopup" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server"> 
 
  <asp:HiddenField ID="txtItemSysNo"     runat="server"  /> 

  <asp:ObjectDataSource ID="dtsMaster" runat="server" 
    DataObjectTypeName="ItemBankToken" TypeName="ItemBankTokenManager"
       SelectMethod="GetItemBankToken">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrCode"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="InputOutput" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>     

  <%-- status --%>
  <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterListByParameter" TypeName="MasterManager">
    <SelectParameters>
      <asp:Parameter Name="rStrSourceTable" DefaultValue="SYSITEMBANKTOKENHEADSTATUS" Type="String" />
      <asp:Parameter Name="rStrParameterField" DefaultValue="AllowUpdate" Type="String" />
      <asp:Parameter Name="rStrParameterValue" DefaultValue="Y" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

    
  <%-- bank token group --%>
  <asp:ObjectDataSource ID="dtsGroup" runat="server" TypeName="MasterBankTokenEntityGroupManager" 
    DataObjectTypeName="MasterBankTokenEntityGroup" SelectMethod="GetMasterBankTokenEntityGroupList" >
    <SelectParameters>
      <asp:Parameter   DefaultValue =""            Name="rStrGroupCode"        Type="String" />
      <asp:Parameter   DefaultValue =""            Name="rStrGroupDescription" Type="String" />
      <asp:Parameter   DefaultValue =""            Name="rStrBankCode"         Type="String" />
      <asp:Parameter   DefaultValue =""            Name="rStrLocationCode"     Type="String" />
      <asp:Parameter   DefaultValue =""            Name="rStrOrgStructCode"    Type="String" />
      <asp:Parameter   DefaultValue ="A"           Name="rStrStatus"           Type="String"/>
      <asp:Parameter   DefaultValue =""            Name="rObjMessage"          Type="Object" Direction="ReturnValue" />
      <asp:Parameter   DefaultValue =""           Name="rStrSort"             Type="String"/>
    </SelectParameters>
  </asp:ObjectDataSource>


    

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSysNo" runat="server" Value='<%# Bind("BankToken_SysNo") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>'/>
      <asp:HiddenField ID="txtCode" runat="server" Value='<%# Bind("Item_Code")%>'/>
      <%-- buttons --%>
          <div runat="server" id="frmGridview" style="overflow:scroll;height:550px" >
 <asp:Label ID="lblPageTitle" runat="server" Text="Bank Token Detail" CssClass="cssScreenTitle"/><br/><br/>   
 
         <br />

     <table width="100%"  >
           
      <tr >
        <td class="cssLabel" align="left" ><asp:label ID="lblItem" runat="server" Text="Item"/></td>
        <td align="left">
          <asp:TextBox ID="txtItem" runat="server" Text='Bank Token' Width="200px" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
      </tr>
           
      <tr>
        <td class="cssLabel" align="left"><asp:label ID="lblEntityGroup" runat="server" Text="Company Group"/></td>
        <td align="left">

  
            <asp:TextBox ID="txtEntityGroupDisplay" runat="server" text=""  class="cssTextBoxReadOnly"  Width="400px"  /> 
            <asp:TextBox ID="txtEntityGroup" runat="server" text=""    style="display:none;"  /> 
            
        </td>
      </tr>             
      <tr>
        <td class="cssLabel" align="left"><asp:label ID="lblBankTokenRefNo" runat="server" Text="Serial No"/></td>
        <td align="left">
          <asp:TextBox ID="txtBankTokenRefNo" runat="server" Text='<%# Bind("BankToken_RefNo")%>' 
            Width="200px" MaxLength="30" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
          <asp:CheckBox ID="chkPassword" CausesValidation ="false"  runat="server" onclick="chkPassword_Click(this)" Text ="Password" />
        </td>
      </tr>
      <tr>
        <td class="cssLabel" align="left"><asp:label ID="lblStatus" runat="server" Text="Status"/></td>
        <td align="left">
          <asp:HiddenField runat="server" ID="txtlstStatus" Value='<%# Bind("Status") %>' />
          <asp:DropDownList ID="lstStatus" runat="server" DataSourceID="dtsItemStatus" 
            DataTextField="Description" DataValueField="Code" Width="200px" 
            class="cssDropdownMandatory" ondatabound="lst_DataBound" />
        </td>            
      </tr>
      <tr>
        <td class="cssLabel" align="left"><asp:label ID="lblIssuedTo" runat="server" Text="Issued To"/></td>
        <td align="left"> 
           <asp:TextBox ID="txtIssuedTo" runat="server" Text='<%# Eval("Emp_ID") & " - " & Eval("Emp_Name")%>' 
            Width="200px" MaxLength="30" class="cssTextBox" 
            CssClass="cssTextBoxMandatory" />
        </td>            
      </tr>
      </table>
<br />
      <%-- Company Detail --%>
      <table width="100%" style="align-content:flex-start">
      <tr>
        <td>
          <asp:Label runat="server" ID="lblDetail" style="font-weight:bold" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.Details,"Details") %>' />
        </td>
      </tr>
      <tr>
        <td>
            
          <UserDefined:CustomGridview ID="gvwDetail" runat="server" CellPadding="4" PagerSettings-Position="Top"
            GridLines="Both" AllowPaging="false" PageSize="10" AllowSorting="true" EmptyDataText="There is no record found"
            AutoGenerateColumns="false" CssClass="table table-bordered table-condensed table-hover" HeaderStyle-CssClass="cssGridViewHeader"
            RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
            PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
            RowStyle-VerticalAlign="Top"    Width ="100%" OnRowDataBound="gvwDetail_RowDataBound">
            <Columns>
              <asp:BoundField DataField="OrgStruct_Desc" SortExpression="OrgStruct_Desc" HeaderText="Company"  HeaderStyle-Width ="300px"/>
              <asp:BoundField DataField="Bank_Desc" SortExpression="Bank_Desc" HeaderText="Bank" HeaderStyle-Width ="200px"/>
              <asp:BoundField DataField="Location_Desc" SortExpression="Location_Desc" HeaderText="Bank Location"  HeaderStyle-Width ="200px"/>
              <asp:BoundField DataField="AccessRight_Desc" SortExpression="AccessRight_Desc" HeaderText="Access"  HeaderStyle-Width ="200px"/>
              <asp:BoundField DataField="BankToken_Type" SortExpression="BankToken_Type" HeaderText="BankToken Type"  HeaderStyle-Width ="80px"/>
            </Columns>
          </UserDefined:CustomGridview>
            
        </td>        
      </tr>  
      <tr>
        <td>
          <asp:Label runat="server" ID="lblRequestHistory" style="font-weight:bold" 
            Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.ItemRequestForm,"Item Request Form") %>' />
        </td>
      </tr>
      <tr>
        <td>
            
          <UserDefined:CustomGridview ID="gvwRequestHistory" runat="server" CellPadding="4" PagerSettings-Position="Top"
            GridLines="Both" AllowPaging="false" PageSize="10" AllowSorting="true" EmptyDataText="There is no record found"
            AutoGenerateColumns="false" CssClass="table table-bordered table-condensed table-hover" ShowHeader="false" HeaderStyle-CssClass="cssGridViewHeader"
            RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
            PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
            RowStyle-VerticalAlign="Top"    Width ="100%" OnRowDataBound="gvwRequest_RowDataBound">
            <Columns>
              <asp:BoundField DataField="Request_RefNo" SortExpression="Request_SysNo" HeaderText="Request No" visible="false" HeaderStyle-Width ="300px"/>
                <asp:TemplateField HeaderText="View" ItemStyle-Width ="200px" ItemStyle-HorizontalAlign="Center" >
            <ItemTemplate >
              <asp:LinkButton ID="btnView" Text="View" runat="server" CausesValidation="false" Font-Underline="true" style="cursor:pointer; text-decoration:underline;" />
           
            </ItemTemplate>
          </asp:TemplateField> 
             </Columns>
          </UserDefined:CustomGridview>
            
        </td>        
      </tr> 
      </table>
               </div>          
        

 
<script type="text/javascript">

    function chkPassword_Click(chk) { 
        if (chk.checked) {
            document.getElementById('cphBody_frmMaster_lblBankTokenRefNo').innerHTML  = '<%=IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.BankAccessCode, "Bank Access Code")%>';
        }
        else {
            document.getElementById('cphBody_frmMaster_lblBankTokenRefNo').innerHTML = '<%=IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Caption.TokenNumber, "Token Number")%>';
        }
    }
</script>
          
</asp:Content>


