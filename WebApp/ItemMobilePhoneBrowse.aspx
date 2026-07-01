<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ItemMobilePhoneBrowse.aspx.vb" Inherits="ItemMobilePhoneBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">
 
  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- grid --%>
  <asp:ObjectDataSource ID="dtsList" runat="server" TypeName="ItemMobilePhoneManager" DataObjectTypeName="ItemMobilePhone" SelectMethod="GetItemMobilePhoneList" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:Parameter Name="rStrItemCode" Type="String" DefaultValue="" />
      <asp:ControlParameter ControlID="txtModel"    Name="rStrModel"        Type="String" />
      <asp:ControlParameter ControlID="txtIMEINo"   Name="rStrIMEINo"       Type="String" />
      <asp:QueryStringParameter                     Name="rStrBrandCode"    Type="String" DefaultValue=""/>
      <asp:QueryStringParameter                     Name="rStrProviderCode" Type="String" DefaultValue=""/>
      <asp:ControlParameter ControlID="lstCompany"  Name="rStrCompany"      Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstStatus"   Name="rStrStatus"       Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                Name="rObjMessage"      Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMMOBILEPHONEHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
    
     <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructListWithFilter" TypeName="OrgStructManager">
          <SelectParameters>
        <asp:QueryStringParameter Name="IsEmployeeCompany" DefaultValue="true" Type="Boolean" />
        <asp:QueryStringParameter Name="IsBankTokenCompany" DefaultValue="false" Type="Boolean" />
        <asp:QueryStringParameter Name="rStrBankCode" DefaultValue=""  Type="String" />
       </SelectParameters>
  </asp:ObjectDataSource>
    
      <%-- buttons --%>
     <div class="buttons">
 
          <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/> 
          <asp:Button ID="btnAddNew" runat="server" Text="Add New" OnClick="btnAddNew_Click" class="cssButton" /> 
     </div>      
          
         <br /><br />


  <%-- search --%>
  <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
    <div class="cssSearchPanelDiv">
      <table class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td style="width:150px"><asp:Label ID="lblModel" runat="server" Text="Phone Model"/></td>
        <td style="width:350px"><asp:TextBox ID="txtModel" runat="server" CssClass="cssTextBox" Width="300px" MaxLength="30" /></td>
        <td style="width:30px"></td>
     
        <td style="width:150px">
          <asp:Label ID="lblIMEINo" runat="server" Text="IMEI#" />
        </td>
        <td style="width:350px">
          <asp:TextBox ID="txtIMEINo" runat="server" class="cssTextBox" Width="300px" MaxLength="50" />
        </td>
        <td style="width:10px"></td>
        <td></td>
        <td style="width:30px">&nbsp;</td>
      </tr>
       <tr>
        <td style="width:150px">
          <asp:Label ID="lblStatus" runat="server" Text="Status" />
         </td>
        <td style="width:350px">
          <asp:DropDownList ID="lstStatus" runat="server" class="cssDropdown" 
            DataSourceID="dtsItemStatus" DataTextField="Description" 
            DataValueField="Code" Width="304px" OnDataBound="lst_DataBound" />
         </td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblCompany" runat="server" Text="Company"/></td>
        <td style="width:350px"><asp:DropDownList ID="lstCompany" runat="server" 
            class="cssDropDown" DataSourceID="dtsOrgStruct" DataTextField="Short_Name" 
            DataValueField="OrgStruct_Code" Width="304px" OnDataBound="lst_DataBound" /></td>
        <td></td>
        <td>
          <asp:Button ID="btnSearch" runat="server" class="cssButton" 
            OnClick="btnSearch_Click" Text="Search" />
         </td>
        <td></td>
      </tr>
      </table>    
    </div>
  </asp:Panel>
  <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="150"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" />
  <br />
 
    
  <%-- grid --%>
  <asp:UpdatePanel ID="udpList" runat="server" >
  <ContentTemplate> 
     
    <UserDefined:CustomGridview id="gvwList" runat="server" 
                  DataSourceID="dtsList" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="Item_Code" 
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="Item_Code"                HeaderText="Code ▲"     ControlStyle-Width="100px"  SortExpression="Item_Code"                HeaderStyle-HorizontalAlign="Left"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="Brand_Desc"               HeaderText="Brand"      ControlStyle-Width="80px"  SortExpression="Brand_Desc"               HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="Model"                    HeaderText="Model"      ControlStyle-Width="80px"  SortExpression="Model"                    HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="OwnedCompany_Desc"        HeaderText="Company"    ControlStyle-Width="100px"  SortExpression="OwnedCompany_Desc"        HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="ItemMobileProvider_Desc"  HeaderText="Provider"   ControlStyle-Width="80px"  SortExpression="ItemMobileProvider_Desc"  HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="IMEI_Number"              HeaderText="IMEI#"      ControlStyle-Width="100px"  SortExpression="IMEI_Number"              HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="Serial_Number"            HeaderText="Serial No"  ControlStyle-Width="100px"  SortExpression="Serial_Number"            HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="PIN_Number"               HeaderText="PIN#"       ControlStyle-Width="80px"  SortExpression="PIN_Number"               HeaderStyle-HorizontalAlign="Left"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,MobilePhone_SysNo" DataNavigateUrlFormatString="~/ItemMobilePhoneEntry.aspx?id={0}&sysno={1}" DataTextField="Status_Desc"              HeaderText="Status"     ControlStyle-Width="80px"  SortExpression="Status_Desc"              HeaderStyle-HorizontalAlign="Left"/>
        
      </Columns>  
    </UserDefined:CustomGridview>
 
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpList">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>
  
</asp:Content>

