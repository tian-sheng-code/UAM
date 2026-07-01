<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ItemBankTokenBrowse.aspx.vb" Inherits="ItemBankTokenBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- grid --%>
  <asp:ObjectDataSource ID="dtsList" runat="server" TypeName="ItemBankTokenManager" DataObjectTypeName="ItemBankToken" SelectMethod="GetItemBankTokenList" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="lstBank"         Name  ="rStrBankCode"       Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstLocation"     Name  ="rStrLocationCode"   Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="lstOrgStruct"    Name  ="rStrOrgStructCode"  Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="txtEntityGroup"  Name="rStrEntityGroup"      Type="String" />
      <asp:ControlParameter ControlID="txtBankTokenRefNo"         Name="rStrBankTokenRefNo" Type="String" /> 
      <asp:Parameter                                    Name="rStrEmpID"    Type="String" DefaultValue=""/> 
      <asp:ControlParameter ControlID="lstStatus"     Name="rStrStatus"     Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                  Name="rObjMessage"    Type="Object" Direction="ReturnValue" /> 
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMBANKTOKENHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
    
<asp:ObjectDataSource ID="dtsBank" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERBANKTOKENBANK" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsLocation" runat="server" SelectMethod="GetMasterListActive" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERBANKTOKENLOCATION" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

 <asp:ObjectDataSource ID="dtsOrgStruct" runat="server" SelectMethod="GetOrgStructList" TypeName="OrgStructManager">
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
        <td style="width:100px"><asp:Label ID="lblBank" runat="server" Text="Bank"/></td>
        <td style="width:350px"><asp:DropDownList ID="lstBank" runat="server" DataSourceID="dtsBank" CssClass="cssDropdown" Width="304px" MaxLength="50" DataTextField="Description" DataValueField="Code" OnDataBound="lst_DataBound" /></td>
        <td style="width:15px"></td>
     
        <td style="width:200px">
          <asp:Label ID="lblEntityGroup" runat="server" Text="Company Group" />
        </td>
        <td style="width:350px">
          <asp:TextBox ID="txtEntityGroup" runat="server" class="cssTextBox" MaxLength="30" Width="300px" />
        </td>
        <td style="width:10px"></td>
        <td></td>
        <td style="width:15px">&nbsp;</td>
      </tr>
      <tr>
        <td style="width:100px"><asp:Label ID="lblLocation" runat="server" Text="Location"/></td>
        <td style="width:350px"><asp:DropDownList ID="lstLocation" runat="server" DataSourceID="dtsLocation" CssClass="cssDropdown" Width="304px" MaxLength="50" DataTextField="Description" DataValueField="Code" OnDataBound="lst_DataBound" /></td>
        <td style="width:15px"></td> 
        <td style="width:200px"> <asp:Label ID="lblCompany" runat="server" Text="Company" /> </td>
        <td style="width:350px"> <asp:DropDownList ID="lstOrgStruct" runat="server" DataSourceID="dtsOrgStruct" DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" Width="304px" class="cssDropdown" OnDataBound="lst_DataBound" />
        </td>
        <td style="width:10px"></td>
        <td></td>
        <td style="width:15px">&nbsp;</td>
      </tr>
       <tr>
        <td style="width:100px">
          <asp:Label ID="lblStatus" runat="server" Text="Status" />
         </td>
        <td style="width:350px">
          <asp:DropDownList ID="lstStatus" runat="server" class="cssDropdown" 
            DataSourceID="dtsStatus" DataTextField="Description" 
            DataValueField="Code" Width="304px" OnDataBound="lst_DataBound" />
         </td>
        <td style="width:15px"></td>
        <td style="width:200px"><asp:Label ID="lblBankTokenRefNo" runat="server" Text="Ref No"/></td>
        <td style="width:350px"><asp:TextBox ID="txtBankTokenRefNo" runat="server" class="cssTextBox"  Width="300px" /></td>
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,BankToken_SysNo" DataNavigateUrlFormatString="~/ItemBankTokenEntry.aspx?id={0}&sysno={1}" DataTextField="EntityGroup_Desc"  HeaderText="Group ID"      ControlStyle-Width="150px"  SortExpression="EntityGroup_Desc"    HeaderStyle-HorizontalAlign="Center"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,BankToken_SysNo" DataNavigateUrlFormatString="~/ItemBankTokenEntry.aspx?id={0}&sysno={1}" DataTextField="OrgStruct_Desc"    HeaderText="Company ▲"        SortExpression="OrgStruct_Desc"      HeaderStyle-HorizontalAlign="Center"/>  
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,BankToken_SysNo" DataNavigateUrlFormatString="~/ItemBankTokenEntry.aspx?id={0}&sysno={1}" DataTextField="Bank_Desc"         HeaderText="Bank ▲"        ControlStyle-Width="130px"  SortExpression="Bank_Desc"           HeaderStyle-HorizontalAlign="Center"/> 
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,BankToken_SysNo" DataNavigateUrlFormatString="~/ItemBankTokenEntry.aspx?id={0}&sysno={1}" DataTextField="Location_Desc"     HeaderText="Location ▲"    ControlStyle-Width="130px"  SortExpression="Location_Desc"       HeaderStyle-HorizontalAlign="Center"/>  
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,BankToken_SysNo" DataNavigateUrlFormatString="~/ItemBankTokenEntry.aspx?id={0}&sysno={1}" DataTextField="BankToken_RefNo"   HeaderText="Ref No"        ControlStyle-Width="130px"  SortExpression="BankToken_RefNo"     HeaderStyle-HorizontalAlign="Center"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Item_Code,BankToken_SysNo" DataNavigateUrlFormatString="~/ItemBankTokenEntry.aspx?id={0}&sysno={1}" DataTextField="Status_Desc"       HeaderText="Status"        ControlStyle-Width="120px"  SortExpression="Status_Desc"         HeaderStyle-HorizontalAlign="Center"/>        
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

