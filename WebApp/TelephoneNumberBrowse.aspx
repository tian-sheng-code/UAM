<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="TelephoneNumberBrowse.aspx.vb" Inherits="TelephoneNumberBrowse"  ValidateRequest="false"%>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" /> 


  <%-- grid --%>
  <asp:ObjectDataSource ID="dtsList" runat="server" TypeName="TelephoneNumberManager" DataObjectTypeName="TelephoneNumber" SelectMethod="GetTelephoneNumberList" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtExtNo"     Name="rStrExtNo"        Type="String" />
      <asp:ControlParameter ControlID="txtDIDNo"    Name="rStrDIDNo"        Type="String" />
      <asp:ControlParameter ControlID="lstStatus"   Name="rStrStatus"       Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                Name="rObjMessage"      Type="Object" Direction="ReturnValue" />
      <asp:Parameter                                Name="rStrSort"         Type="String" DefaultValue="" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="MASTERTELPNOHEADSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

    
 <%-- buttons --%>
     <div class="buttons">

        <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/>
        <asp:Button ID="btnPrint" runat="server" Text="Print" OnClick="btnPrint_Click" class="cssButtonMid" />     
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
        <td style="width:150px"><asp:Label ID="lblExtNo" runat="server" Text="Ext No"/></td>
        <td style="width:350px"><asp:TextBox ID="txtExtNo" runat="server" CssClass="cssTextBox" Width="300px" MaxLength="10" /></td>
        <td style="width:30px"></td>
     
     
           <td style="width:150px">
          <asp:Label ID="lblStatus" runat="server" Text="Status" />
         </td>
        <td style="width:350px">
          <asp:DropDownList ID="lstStatus" runat="server" class="cssDropdown" 
            DataSourceID="dtsStatus" DataTextField="Description" 
            DataValueField="Code" Width="304px" OnDataBound="lst_DataBound" />
         </td>
        <td style="width:10px"></td>
        <td></td>
        <td style="width:30px">&nbsp;</td>
      </tr>
       <tr>
           <td style="width:150px">
          <asp:Label ID="lblDIDNo" runat="server" Text="DID No" />
        </td>
        <td style="width:350px">
          <asp:TextBox ID="txtDIDNo" runat="server" class="cssTextBox" Width="300px" MaxLength="15" />
        </td>
        <td style="width:30px"></td>
        <td style="width:150px"> </td>
        <td style="width:350px" </td>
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
                  DataKeyNames="Ext_No" 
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
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}"      DataTextField="Ext_No"          HeaderText="Ext No ▲"         SortExpression="Ext_No"           HeaderStyle-HorizontalAlign="Center"      ItemStyle-HorizontalAlign ="Center"/>               
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}"      DataTextField="DID_No"          HeaderText="DID"              SortExpression="DID_No"           HeaderStyle-HorizontalAlign="Center"      ItemStyle-HorizontalAlign ="Center"/> 
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}"      DataTextField="Status_Desc"     HeaderText="Status"           SortExpression="Status_Desc"      HeaderStyle-HorizontalAlign="Center"      ItemStyle-HorizontalAlign ="Center"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}"      DataTextField="Emp_ID"          HeaderText="Employee ID"      SortExpression="Emp_ID"           HeaderStyle-HorizontalAlign="Center"      ItemStyle-HorizontalAlign ="Center"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}"      DataTextField="Emp_Name"        HeaderText="Employee Name"    SortExpression="Emp_Name"         HeaderStyle-HorizontalAlign="Center"      ItemStyle-HorizontalAlign ="Center"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}"      DataTextField="Floor"           HeaderText="Floor"            SortExpression="Floor"            HeaderStyle-HorizontalAlign="Center"      ItemStyle-HorizontalAlign ="Center"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}"      DataTextField="OrgStruct_Desc"  HeaderText="Company"          SortExpression="OrgStruct_Desc"   HeaderStyle-HorizontalAlign="Center"      ItemStyle-HorizontalAlign ="Center"/>
        <asp:HyperLinkField Target="_self" DataNavigateUrlFields="Ext_No" DataNavigateUrlFormatString="~/TelephoneNumberEntry.aspx?id={0}"      DataTextField="Dept_Desc"       HeaderText="Department"       SortExpression="Dept_Desc"        HeaderStyle-HorizontalAlign="Center"      ItemStyle-HorizontalAlign ="Center"/>
        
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

