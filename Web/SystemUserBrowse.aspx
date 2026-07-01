<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="SystemUserBrowse.aspx.vb" Inherits="SystemUserBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

<ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select Server --%>
  <asp:ObjectDataSource ID="dtsServers" runat="server" TypeName="SystemAccessManager" DataObjectTypeName="SystemAccess" SelectMethod="GetSystemUsers" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSearchType"  QueryStringField="type"   Type="String" />
      <asp:ControlParameter     ControlID="txtSearchSystemDesc"           Name="rStrSystemDescription"  Type="String" />
      <asp:ControlParameter     ControlID="txtSearchSystemCompanyName"    Name="rStrSystemCompanyName"  Type="String" />
      <asp:ControlParameter     ControlID="txtSearchEmployeeID"           Name="rStrEmployeeID"         Type="String" />
      <asp:ControlParameter     ControlID="txtSearchEmployeeName"         Name="rStrEmployeeName"       Type="String" />
      <asp:ControlParameter     ControlID="lstSearchDepartment"           Name="rStrOrgStructDeptCode"  Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter     ControlID="lstSourceTableType"            Name="rStrSourceTable"        Type="String" PropertyName="SelectedValue" />
      <asp:Parameter                                                      Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSMASTERSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  <asp:ObjectDataSource ID="dtsListDepartment" runat="server" SelectMethod="GetOrgStructDeptList" TypeName="OrgStructManager">
    <SelectParameters>
       <asp:QueryStringParameter Name="rStrOrgStructCode"      Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

        <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
                 <asp:Button ID="btnUpdateConnStatus" runat="server" Text="Update Conn Status" OnClick="btnUpdateConnStatus_Click" class="cssButtonLong" CausesValidation="false" Style="display: none" />   
    
        </div>

    </div>

   <%-- buttons --%>

 <br /><br /> 

   <asp:Panel ID="panel1" runat="server">
   <table width="100%" cellpadding="0" cellspacing="0">
   <tr> 
      <td  style="width:160px"><asp:Label ID="lblViewUserList" runat="server" Text="View User List"/></td>
      <td >
        <asp:DropDownList ID="lstSourceTableType" runat="server" Height="18px" Width="304px" class="cssDropdown" OnSelectedIndexChanged="lstSourceTableType_SelectedIndexChanged" AutoPostBack="true" >
          <asp:ListItem Value="" Text="Live"></asp:ListItem>
          <asp:ListItem Value="_Temp" Text="Temporary"></asp:ListItem>
        </asp:DropDownList>
      </td>
     
    </tr>
   </table> 
  </asp:Panel>
 
  <%-- search --%>
  <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" style="display:none;" BorderWidth="1">
    <div class="cssSearchPanelDiv">
      <table  class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               
      <table style="margin-top:10px">
      <tr>
        <td style="width:150px"><asp:Label ID="lblSearchSystemDesc" runat="server" Text="System Desc" /></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchSystemDesc" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td style="width:30px"></td>
        <td style="width:150px"><asp:Label ID="lblSearchSystemCompanyName" runat="server" Text="CompanyName"/></td>
        <td style="width:350px"><asp:TextBox ID="txtSearchSystemCompanyName" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td style="width:30px"></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblSearchEmployeeID" runat="server" Text="Employee ID"/></td>
        <td><asp:TextBox ID="txtSearchEmployeeID" runat="server" class="cssTextBox" Width="300px" MaxLength="12" /></td>
        <td></td>
        <td><asp:Label ID="lblSearchEmployeeName" runat="server" Text="Name"/></td>
        <td><asp:TextBox ID="txtSearchEmployeeName" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td></td>
        <td></td>
        <td></td>
      </tr>    
      <tr>
        <td><asp:Label ID="lblSearchDepartment" runat="server" Text="Department"/></td>
        <td>
            <asp:DropDownList ID="lstSearchDepartment" runat="server" DataSourceID="dtsListDepartment" DataTextField="Combination_Description" DataValueField="Combination_Code" Width="304px" class="cssDropdown" OnDataBound="lstSearchDepartment_DataBound"/>
        </td>
        <td></td>
        <td></td>
        <td></td>
        <td></td>
        <td><asp:Button ID="btnSearchServer" runat="server" Text="Search"  OnClick="btnSearchServer_Click" class="cssButton" /></td>
        <td></td>
      </tr>      
      </table>    
    </div>
  </asp:Panel>
    <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="100"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" /> 
  <br />
 
    <asp:Label ID="lblWarning" runat="server" Text="" CssClass="cssLabelError"/>
  <%-- grid --%>
  <%--<asp:UpdatePanel ID="udpServer" runat="server">
  <ContentTemplate>--%> 
      
    <UserDefined:CustomGridview id="gvwServer" runat="server" 
                  DataSourceID="dtsServers" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="System_Code" 
                  AllowSorting="true"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="false"                                                                                 
                  CssClass="table table-bordered table-condensed table-hover" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
      <Columns>
        <asp:TemplateField HeaderText="Sys Desc" SortExpression="System_Description" ItemStyle-Width ="250px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkSystemDesc"    Target="_self"  runat ="server" navigateurl="" text='<%# Bind("System_Description") %>' Width="250px"/> 
              <asp:HiddenField  ID="txtSystemCode"                        runat="server"  Value='<%# Bind("System_Code") %>'/>
              <asp:HiddenField  ID="txtCompanyCode"                        runat="server"  Value='<%# Bind("Company_Code") %>'/>
              <asp:HiddenField  ID="txtNavigateUrl"                   runat="server"  Value='<%# Bind("Navigate_Url") %>'/>
              <asp:HiddenField  ID="txtUserIDValue"                   runat="server"  Value='<%# Bind("User_ID_Value") %>'/>
              <asp:HiddenField  ID="txtApprover1By"                   runat="server"  Value='<%# Bind("Approver1_By") %>'/>
              <asp:HiddenField  ID="txtApprover2By"                   runat="server"  Value='<%# Bind("Approver2_By") %>'/>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Company" SortExpression="System_Owner" ItemStyle-Width ="200px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkSystemCompany" Target="_self"  runat="server" navigateurl="" Text='<%# Bind("System_Owner") %>'  Width="200px" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Remark" >
          <ItemTemplate >
              <asp:HyperLink    ID="lnkRemark"        Target="_self"  runat="server" navigateurl="" Text='<%# Bind("Remark") %>' Width="400px"/>
          </ItemTemplate>
        </asp:TemplateField> 
         
        <asp:TemplateField HeaderText="Conn Status" ItemStyle-Width ="150px">
          <ItemTemplate >
              <asp:Label       ID="lblConnStatus"     runat="server" Text='<%# Bind("Conn_Status") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        
        <asp:TemplateField HeaderText="Add New" ItemStyle-HorizontalAlign="Center" ItemStyle-Width ="200px" HeaderStyle-HorizontalAlign="Center">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkAddNew"            Target="_self"  runat="server" navigateurl="" Text="Add New" Font-Underline="true" />
              <asp:HyperLink    ID="lnkAddNewTechnician"  Target="_self"  runat="server" navigateurl="" Text="Add Handler" Font-Underline="true" visible="false" />
              <asp:HyperLink    ID="lnkModify"            Target="_self"  runat="server" navigateurl="" Text="Modify"  Font-Underline="true" />
              <asp:HyperLink    ID="lnkModifyTechnician"  Target="_self"  runat="server" navigateurl="" Text="Modify"  Font-Underline="true" visible="false" />
          </ItemTemplate>
        </asp:TemplateField>
       
        <asp:TemplateField HeaderText="Template" ItemStyle-HorizontalAlign="Center" ItemStyle-Width ="60px" Visible="false">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkTemplate"      Target="_blank"  runat="server" navigateurl='<%# Bind("Template_URL") %>' Text="View" Font-Underline="true" />
          </ItemTemplate>
        </asp:TemplateField>
      </Columns>  
    </UserDefined:CustomGridview>
    
  <%-- </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchServer" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel> --%>             

  <%-- animation --%>
  <%--
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpServer">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>
  --%>
  
</asp:Content>


