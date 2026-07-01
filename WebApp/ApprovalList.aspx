<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ApprovalList.aspx.vb" Inherits="ApprovalList" ValidateRequest="false"  %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select Server --%>
  <asp:ObjectDataSource ID="dtsApprovals" runat="server" TypeName="ApprovalManager" DataObjectTypeName="Approval" SelectMethod="GetOutstandingRequests" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrRequestStatusType" QueryStringField="StatusType" Type="String" />
      <asp:ControlParameter ControlID="lstSearchRequestCategory"   Name="rStrRequestCategory"         Type="String" PropertyName="SelectedValue"/>
      <asp:ControlParameter ControlID="txtSearchRequestRefNo"  Name="rStrRequestRefNo"  Type="String" />
      <asp:QueryStringParameter Name="rStrItemProvider" DefaultValue="" Type="String" />
      <asp:ControlParameter ControlID="lstSearchRequestType"        Name="rStrRequestType"           Type="String" PropertyName="SelectedValue"/>
      <asp:ControlParameter ControlID="lstSearchRequestStatus"        Name="rStrRequestStatus"           Type="String" PropertyName="SelectedValue"/>
      <asp:ControlParameter ControlID="txtEmployeeName"             Name="rStrEmployeeName"         Type="String" />
      <asp:ControlParameter ControlID="txtEmployeeID"               Name="rStrEmployeeID"         Type="String" />
       <asp:ControlParameter ControlID="txtSearchDateFrom"     Name="rStrFromDate"       Type="String" />
      <asp:ControlParameter ControlID="txtSearchDateTo"       Name="rStrToDate"         Type="String" />
      <asp:Parameter                                                Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsListType" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTTYPE" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsListRequestStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsRequestClassification" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTCLASSIFICATION" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtrSystemDesc" runat="server" SelectMethod="GetItemProviderApplicationList" TypeName="ApprovalManager">
    <SelectParameters>

    </SelectParameters>    
  </asp:ObjectDataSource>


   <%-- buttons --%>
 <div class="buttons">
  
     <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/> 
    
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
        <td style="width:150px"><asp:Label ID="lblSearchRequestCategory" runat="server" Text="Request Category" /></td>
        <td style="width:350px">
          <asp:DropDownList ID="lstSearchRequestCategory" runat="server" Width="304px" class="cssDropdown" DataSourceID="dtsRequestClassification" DataValueField="Code" DataTextField="Description" OnDataBound="lstSearchRequestCategory_DataBound">
          </asp:DropDownList>
        </td>
        <td style="width:30px"></td>
        <td style="width:150px">
 
          <asp:Label ID="lblSearchRequestRefNo" runat="server" Text="Request Ref No"/>
        </td>
        <td style="width:350px">
          <asp:TextBox ID="txtSearchRequestRefNo" runat="server" class="cssTextBox" Width="300px" MaxLength="80" />
        </td>
        <td style="width:30px"></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblSearchSystemDescription" runat="server" Text="Item Provider / Application Name" /></td>
        <td><asp:DropDownList ID="lstSearchSystemDescription" runat="server" DataSourceID="dtrSystemDesc" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" OnDataBound="lstSearchSystemDescription_DataBound"/></td>
        <td></td>
        <td><asp:Label ID="lblSearchRequestType" runat="server" Text="Request Type" /></td>
        <td><asp:DropDownList ID="lstSearchRequestType" runat="server" DataSourceID="dtsListType" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" OnDataBound="lblSearchRequestType_DataBound" /></td>
        <td></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" /></td>
        <td><asp:TextBox ID="txtEmployeeName" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td></td>
        <td><asp:Label ID="lblEmployeeID" runat="server" Text="Employee ID" /></td>
        <td><asp:TextBox ID="txtEmployeeID" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblRequestDate" runat="server" Text="Request Date" /></td>
        <td>
           <asp:TextBox ID="txtSearchDateFrom" runat="server" class="cssTextBox" Width="100px" MaxLength="80" />
          <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
            TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
          <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
          <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchDateFrom_OnServerValidate" Display= "None" ControlToValidate="txtSearchDateFrom"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
          <asp:Label ID="lblSearchDateTo" runat="server" Text="to"/>
           <asp:TextBox ID="txtSearchDateTo" runat="server" class="cssTextBox" Width="100px" MaxLength="80" />
          <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
            TargetControlID="txtSearchDateTo" CssClass="cssCal" />
          <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" runat="server" />
          <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchDateTo_OnServerValidate" Display= "None" ControlToValidate="txtSearchDateTo"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" HighlightCssClass="cssTextBoxError" Width="200px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif"  />
        

        </td>
        <td></td>
        <td><asp:Label ID="lblSearchRequestStatus" runat="server" Text="Request Status" /></td>
        <td><asp:DropDownList ID="lstSearchRequestStatus" runat="server" DataSourceID="dtsListRequestStatus" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" OnDataBound="lblSearchRequestStatus_DataBound" /></td>
        <td></td>
        <td><asp:Button ID="btnSearch" runat="server" Text="Search"  OnClick="btnSearch_Click" class="cssButton" CausesValidation="false" /></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
        
      </table>    
    </div>
  </asp:Panel>  
    <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlSearch"
    CollapsedSize="40"
    ExpandedSize="200"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblSearchPanel"
    CollapseControlID="lblSearchPanel"
    TextLabelID="lblSearchPanel"
    CollapsedText="Search Panel [+]"
    ExpandedText="Search Panel [-]" 
    ExpandDirection="Vertical" /> 
  <br />
    <asp:UpdatePanel ID="udpServerButton" runat="server">
  <ContentTemplate> 
 
 <asp:Label ID="lblWarning" runat="server" Text="" CssClass="cssLabelError"/>

    </ContentTemplate>
    </asp:UpdatePanel>
  <%-- grid --%>
  <asp:UpdatePanel ID="udpApproval" runat="server" UpdateMode="Conditional" >
    <ContentTemplate> 
      <UserDefined:CustomGridview id="gvwApproval" runat="server" 
                    DataSourceID="dtsApprovals" 
                    CellPadding="4"  
                    PagerSettings-Position="Top"                   
                    GridLines="Both" 
                    AllowPaging="True" 
                    PageSize="10"
                    DataKeyNames="Request_Sys_No" 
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
          <asp:TemplateField HeaderText="Request Category" SortExpression="Request_Category" ItemStyle-Width ="80px" >
            <ItemTemplate >
                <asp:Label       ID="lblRequestCategory"  runat="server" Text='<%# Eval("Request_Category") %>'   Width="80px"  />
                <asp:HiddenField ID="hdnRequestCategory"  runat="server" Value='<%# Eval("Request_Category")%>'/>
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Request Ref No" SortExpression="Request_Ref_No" ItemStyle-Width ="120px">
            <ItemTemplate >
                <asp:Label       ID="lblRequestRefNo"     runat="server"  Text='<%# Eval("Request_ID")%>'      Width="120px"  ToolTip="" />
                <asp:HiddenField ID="txtRequestSysNo"     runat="server"  Value='<%# Eval("Request_Sys_No")%>'/>
                <asp:HiddenField ID="txtNavigateURL"     runat="server"  Value='<%# Eval("Navigate_URL")%>'/>
                <asp:HiddenField ID="txtUserID"     runat="server"  Value='<%# Eval("User_ID")%>'/>
                <asp:HiddenField ID="txtRequestStatus"     runat="server"  Value='<%# Eval("Status")%>'/>
               <asp:HiddenField ID="txtSystemCode"     runat="server"  Value='<%# Eval("System_Code")%>'/>
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Request Date" SortExpression="Request_Date" ItemStyle-Width ="80px" >
            <ItemTemplate >
                <asp:Label       ID="lblRequestDate"  runat="server" Text='<%# Eval("Creation_Date") %>'   Width="80px"   />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Employee ID" SortExpression="Emp_ID" ItemStyle-Width ="80px">
            <ItemTemplate >
                <asp:Label       ID="lblEmpID"     runat="server" Text='<%# Eval("Emp_ID")  %>'      Width="80px"   />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Employee Name" SortExpression="Emp_Name" ItemStyle-Width ="200px">
            <ItemTemplate >
                <asp:Label       ID="lblEmpName"     runat="server" Text='<%# Eval("Emp_Name")%>'      Width="200px"   />
            </ItemTemplate>
          </asp:TemplateField> 
           
          <asp:TemplateField HeaderText="Request Type"  SortExpression="Request_Type" ItemStyle-Width ="100px">
            <ItemTemplate >
                <asp:Label       ID="lblRequestType"     runat="server" Text='<%# Eval("Request_Type_Desc")%>'      Width="100px"   />
              
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Item Provider / Application Name"  SortExpression="System_Description" ItemStyle-Width ="150px">
            <ItemTemplate >
                <asp:Label       ID="lblSystemDesc"     runat="server" Text='<%# Eval("System_Description")%>'      Width="150px"   />
              
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Status"  SortExpression="Status" ItemStyle-Width ="180px">
            <ItemTemplate >
                <asp:Label       ID="lblStatus"     runat="server" Text='<%# Eval("Status_Desc") %>'      Width="180px"   />
              
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="View" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center" >
            <ItemTemplate >
              <asp:LinkButton ID="btnView" Text="View" runat="server" CausesValidation="false" Font-Underline="true" />
              <asp:LinkButton ID="btnModify" Text="Modify" runat="server" CausesValidation="false" Font-Underline="true" />
              <asp:Button CausesValidation="false" runat="server" CssClass="cssButton" ID="btnRequestForm" CommandArgument='<%# Bind("Request_Sys_No") %>' Text="Form" ></asp:Button>
            </ItemTemplate>
          </asp:TemplateField> 
          
        </Columns>  
      </UserDefined:CustomGridview>
    </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>        
  
       

  <%-- animation --%>
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpApproval">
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



