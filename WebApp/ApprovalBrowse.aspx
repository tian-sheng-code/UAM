<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="ApprovalBrowse.aspx.vb" Inherits="ApprovalBrowse" ValidateRequest="false"  %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>
<%@ Register Src="~/controls/ShowPopup.ascx"              TagName="ShowPopup"              TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" Runat="Server">

 <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select Server --%>
  <asp:ObjectDataSource ID="dtsApprovals" runat="server" TypeName="ApprovalManager" DataObjectTypeName="Approval" SelectMethod="GetApprovals" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="lstSearchRequestCategory"   Name="rStrRequestCategory"  Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="txtSearchDescription"   Name="rStrSystemDesc"  Type="String" />
      <asp:ControlParameter ControlID="lstSearchSystemDescription"  Name="rStrAppOwner"  Type="String" PropertyName="Text" />
      <asp:ControlParameter ControlID="lstSearchRequestType"  Name="rStrRequestType"        Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter ControlID="txtSearchEmployeeID"     Name="rStrEmployeeID"           Type="String" />
      <asp:ControlParameter ControlID="txtSearchEmployeeName"   Name="rStrEmployeeName"  Type="String" />
      <asp:ControlParameter ControlID="txtSearchDateFrom"   Name="rStrFromDate"  Type="String" />
      <asp:ControlParameter ControlID="txtSearchDateTo"   Name="rStrToDate"  Type="String" />
      <asp:ControlParameter ControlID="lstSearchStatus"   Name="rStrRequestStatus"  Type="String"  PropertyName="SelectedValue"/>
      <asp:Parameter                                          Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsListStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTTYPE" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsSearchStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSSEARCHAPPROVALSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsRequestClassification" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTCLASSIFICATION" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <asp:ObjectDataSource ID="dtsAppOwner" runat="server" SelectMethod="GetApplicationOwnerList" TypeName="ApprovalManager">
    <SelectParameters>

    </SelectParameters>    
  </asp:ObjectDataSource>

   <%-- buttons --%>
 <div class="buttons">
 
     <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/> 
    <asp:Button ID="btnRejectAll" runat="server" Text="Reject All" OnClick="btnRejectAll_Click" class="cssButtonMid" CausesValidation="true" style="display:none"/>        
      <asp:Button ID="btnApproveAll" runat="server" Text="Approve All" OnClick="btnApproveAll_Click" class="cssButtonMid" CausesValidation="false" style="display:none" />        
     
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
 
          <asp:Label ID="lblSearchDesc" runat="server" Text="Description"/>
        </td>
        <td style="width:350px">
          <asp:TextBox ID="txtSearchDescription" runat="server" class="cssTextBox" Width="300px" MaxLength="80" />
        </td>
        <td style="width:30px"></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblSearchAppOwner" runat="server" Text="Application Owner" /></td>
        <td><asp:DropDownList ID="lstSearchSystemDescription" runat="server" DataSourceID="dtsAppOwner" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" OnDataBound="lstSearchSystemDescription_DataBound"/></td>
        <td></td>
        <td><asp:Label ID="lblSearchRequestType" runat="server" Text="Request Type" /></td>
        <td><asp:DropDownList ID="lstSearchRequestType" runat="server" DataSourceID="dtsListStatus" DataTextField="Description" DataValueField="Code" Width="304px" class="cssDropdown" OnDataBound="lstSearchRequestType_DataBound" /></td>
        <td></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblEmployeeID" runat="server" Text="Employee ID" /></td>
        <td><asp:TextBox ID="txtSearchEmployeeID" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td></td>
        <td><asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" /></td>
        <td><asp:TextBox ID="txtSearchEmployeeName" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td></td>
        <td></td>
        <td style="width:10px"> &nbsp;</td>
      </tr>
      <tr>
        <td><asp:Label ID="lblSearchStatus" runat="server" Text="Status" /></td>
        <td>
           <asp:DropDownList ID="lstSearchStatus" runat="server" Width="304px" class="cssDropdown" DataSourceID="dtsSearchStatus" DataTextField="Description" DataValueField="Code" OnDataBound="lstSearchStatus_DataBound"  >            
          </asp:DropDownList>
        </td>
        <td></td>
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
    <asp:UpdatePanel ID="udpServerButton" runat="server" >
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
                    DataKeyNames="Request_ID" 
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
                <asp:Label       ID="lblRequestCategory"  runat="server" Text='<%# Eval("Request_Category") %>'   Width="80px"   />
            </ItemTemplate>
          </asp:TemplateField>
          <asp:TemplateField HeaderText="Description" SortExpression="System_Description" ItemStyle-Width ="180px">
            <ItemTemplate >
                <asp:Label       ID="lblDesc"     runat="server"  Text='<%# Eval("Request_ID") %>'      Width="180px"  ToolTip="" />
                <asp:HiddenField ID="txtSystemCode"     runat="server"  Value='<%# Eval("System_Code") %>'/>
                <asp:HiddenField ID="txtCompanyCode"    runat="server"  Value='<%# Eval("Company_Code") %>'/>
                <asp:HiddenField ID="txtNavigateUrl"         runat="server"  Value='<%# Eval("Navigate_Url") %>'/>
               <asp:HiddenField ID="txtUserID"         runat="server"  Value='<%# Eval("Emp_ID") %>'/>
                <asp:HiddenField ID="txtRequestSysNo"         runat="server"  Value='<%# Eval("Request_Sys_No") %>'/>
              <asp:HiddenField ID="txtUserType"         runat="server"  Value='<%# Eval("User_Type") %>'/>
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Request Date" SortExpression="Request_Date" ItemStyle-Width ="100px">
            <ItemTemplate >
                <asp:Label       ID="lblRequestDate"  runat="server" Text='<%# Eval("Creation_Date") %>'   Width="100px"   />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Application Owner" SortExpression="System_Owner" ItemStyle-Width ="180px">
            <ItemTemplate >
                <asp:Label       ID="lblSystemOwner"  runat="server" Text='<%# Eval("System_Owner")%>'   Width="180px"   />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Employee ID" SortExpression="Employee_ID" ItemStyle-Width ="100px">
            <ItemTemplate >
                <asp:Label       ID="lblEmployeeID"     runat="server" Text='<%# Eval("Emp_ID")%>'      Width="100px"   />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Employee Name" SortExpression="Employee_Name" ItemStyle-Width ="180px">
            <ItemTemplate >
                <asp:Label       ID="lblEmployeeName"     runat="server" Text='<%# Eval("Emp_Name") %>'      Width="180px"   />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Request Type" SortExpression="Request_Type_Desc" ItemStyle-Width ="80px">
            <ItemTemplate >
                <asp:Label       ID="lblRequestType"     runat="server" Text='<%# Eval("Request_Type_Desc") %>'      Width="80px"   />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Action" SortExpression="" ItemStyle-Width ="80px">
            <ItemTemplate >
              <asp:HiddenField ID="txtRequestStatus"         runat="server"  Value='<%# Eval("Status") %>'/>
                <asp:Label       ID="lblRequestStatus"     runat="server" Text='<%# Eval("Status_Desc") %>'      Width="80px"   />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Remark"  ItemStyle-Width ="200px" Visible="false">
            <ItemTemplate >
                <asp:TextBox ID="txtRemark"         runat="server"  Width="200px"    class="cssTextBox" MaxLength ="500" />
                <asp:CustomValidator ID="cvRemark"  runat="server" ErrorMessage="Please enter remark. Remark is mandatory on Rejection."  OnServerValidate="cvRemark_OnServerValidate" Display="None" ControlToValidate="txtRemark" ValidateEmptyText="true" Enabled="false"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceRemark" runat="Server" TargetControlID="cvRemark" HighlightCssClass="cssTextBoxError" Width="220px" WarningIconImageUrl="~/images/icons/iconwarning.gif" CloseImageUrl="~/images/icons/iconclose.gif" />
              
            </ItemTemplate>
          </asp:TemplateField> 
         <asp:TemplateField HeaderText="View" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
            <ItemTemplate >
              <asp:Button ID="btnView" Text="Approve/Reject" runat="server" CausesValidation="false" Font-Underline="false" CssClass="cssButtonMid" />  

            </ItemTemplate>
          </asp:TemplateField> 
          
         <asp:TemplateField HeaderText="Commented By Reviewer" ItemStyle-Width ="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
            <ItemTemplate >
               
                <asp:Image ID="imgExclamation" runat="server" ImageUrl="~/images/gridview/exclamation.png" ToolTip ="This request has comment(s)" Visible ="false" />
               
              <asp:HiddenField ID="txtReviewCommentCount" runat="server" Value ='<%# Eval("Provider_Comment_Count") %>' /> 
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Approval" ItemStyle-Width ="60px" Visible="false">
            <ItemTemplate >
              <asp:ImageButton ID = "btnApprove" runat="server"  ImageUrl="~/images/gridview/ok.png" CommandName="Update" OnClick ="btnApprove_Click"  CausesValidation="false" />
              <asp:ImageButton ID = "btnReject" runat="server"  ImageUrl="~/images/gridview/cancel.png" CommandName="Update" OnClick ="btnReject_Click" CausesValidation="true"  />
              <asp:Label ID="lblConnStatus" runat="server" Text="" CssClass="cssLabelError"/>
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="" ItemStyle-Width="20px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" Visible ="false" >
            <HeaderTemplate>
              <asp:Checkbox ID="chkSelectAll" runat="server"  Width="20px" OnCheckedChanged="chkSelectAll_CheckedChanged" AutoPostBack="true" />
            </HeaderTemplate>
            <ItemTemplate >
              <asp:Checkbox ID="chkDefaultValue" runat="server"  Width="20px" OnCheckedChanged="chkDefaultValue_CheckedChanged" AutoPostBack="true" />
            </ItemTemplate>
          </asp:TemplateField >
        </Columns>  
      </UserDefined:CustomGridview>
    </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>        

  <!-- success aproval -->
  <asp:Button runat="server" ID="btnPopupForApproval" style="display: none" />
  <ajaxtoolkit:ModalPopupExtender ID="mpeApproveDone"  runat="server" TargetControlID="btnPopupForApproval" PopupControlID="pnlApproveDone" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlApproveDone" runat="server" CssClass="cssModalPopup" Style="display: none">
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image ID="imgApproveDone" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
      <td><asp:Label runat="server" ID="lblApproveDoneTitle" Text="Information"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center>
      <asp:Literal runat="server" ID="litApproveDone" Text="Request(s) has been successfully approved."/>
    </center>
    <div style="text-align: center;">
      <br><br>
      <asp:Button ID="btnApproveDoneOK" runat="server" Text="OK" class="cssButton" />
    </div>
  </asp:Panel> 
    
  <!-- reject aproval -->
  <asp:Button runat="server" ID="btnPopupForReject" style="display: none" />
  <ajaxtoolkit:ModalPopupExtender ID="mpeRejectDone"  runat="server" TargetControlID="btnPopupForReject" PopupControlID="pnlRejectDone" BackgroundCssClass="cssPopupModalBackground" />

  <asp:Panel ID="pnlRejectDone" runat="server" CssClass="cssModalPopup" Style="display: none">
    <table style="width:100%; text-align:left">
    <tr>
      <td style="width:50px"><asp:Image ID="imgRejectDone" runat="server" ImageUrl="~/images/icons/iconInformation.gif" /></td>
      <td><asp:Label runat="server" ID="lblRejectDoneTitle" Text="Information"/></td>
    </tr>
    </table>
    .............................................................................................................................
    <br /><br />
    <center>
      <asp:Literal runat="server" ID="litRejectDone" Text="Request(s) has been successfully rejected."/>
    </center>
    <div style="text-align: center;">
      <br><br>
      <asp:Button ID="btnRejectDoneOK" runat="server" Text="OK" class="cssButton" />
    </div>
  </asp:Panel>          
       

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

