<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="HistoryBrowse.aspx.vb" Inherits="HistoryBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select History --%>
    <%--
  <asp:ObjectDataSource ID="dtsHistorys" runat="server" TypeName="SystemAccessManager" DataObjectTypeName="SystemAccess" SelectMethod="GetHistorys" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchUserID"  Name="rStrUserID"  Type="String" />
      <asp:ControlParameter ControlID="txtSearchSystemName"  Name="rStrSystemDesc"  Type="String" />
      <asp:ControlParameter ControlID="txtSearchCompanyName"  Name="rStrCompanyName"  Type="String" />
      <asp:ControlParameter ControlID="txtSearchDateFrom"  Name="rStrDateFrom"  Type="String" />
      <asp:ControlParameter ControlID="txtSearchDateTo"  Name="rStrDateTo"  Type="String" />
      <asp:Parameter                                     Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>
    --%>

    <asp:ObjectDataSource ID="dtsHistorys" runat="server" TypeName="ApprovalManager" SelectMethod="GetRequestHistoryList" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="lstSearchRequestCategory" Name="rStrRequestCategory" Type="String" PropertyName="SelectedValue" DefaultValue="ALL" />
            <asp:ControlParameter ControlID="lstSearchRequestType" Name="rStrRequestType" Type="String" PropertyName="Text" />
            <asp:QueryStringParameter Name="rStrRequestByName" Type="String" DefaultValue="" />
            <asp:ControlParameter ControlID="txtSearchRequestRefNo" Name="rStrRequestRefNo" Type="String" />
            <asp:ControlParameter ControlID="txtSearchEmployeeID" Name="rStrEmpID" Type="String" />
            <asp:ControlParameter ControlID="txtSearchEmployeeName" Name="rStrEmpName" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDateFrom" Name="rStrDateFrom" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDateTo" Name="rStrDateTo" Type="String" />
            <asp:ControlParameter ControlID="lstSearchSubCategory" Name="rStrDescription" Type="String" PropertyName="Text" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select Department --%>
    <asp:ObjectDataSource ID="dtsSubCategoryList" runat="server" SelectMethod="GetItemProviderApplicationNameList" TypeName="ApprovalManager">
        <SelectParameters>
            <asp:ControlParameter ControlID="lstSearchRequestCategory" Name="rStrRequestCategory" DefaultValue="" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <asp:ObjectDataSource ID="dtsRequestTypeList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTTYPE" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsRequestClassification" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTCLASSIFICATION" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <%-- buttons --%>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnPrint" runat="server" Text="Print" OnClick="btnPrint_Click" class="cssButton" Visible="false" />
        </div>

    </div>

    <%-- search --%>

    <div class="accordion">
        <div class="card">
            <div class="card-header" id="headingOne">
                <h5 class="mb-0">
                    <button class="btn btn-card-header" type="button" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                        <asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true" />

                    </button>

                </h5>
                <div class="btn_search_panel_wrap">
                    <asp:Button ID="btnSearchHistory" runat="server" Style="display: inline-block;" Text="Search" OnClick="btnSearchHistory_Click" class="btn btn-accordion" CausesValidation="false" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">

                            <asp:Label ID="lblSearchRequestCategory" runat="server" Text="Request Category" />

                            <asp:DropDownList ID="lstSearchRequestCategory" runat="server" class="cssDropdown form-control input" OnSelectedIndexChanged="lstSearchRequestCategory_SelectedIndexChanged" AutoPostBack="true" DataSourceID="dtsRequestClassification" DataValueField="Code" DataTextField="Description" OnDataBound="lstSearchRequestCategory_DataBound">
                            </asp:DropDownList>

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchRequestRefNo" runat="server" Text="Request Ref No" />
                            <asp:TextBox ID="txtSearchRequestRefNo" CssClass="cssTextBox form-control input" runat="server" MaxLength="60" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchSubCategory" runat="server" Text="Item Provider / Application Name" />
                            <asp:DropDownList ID="lstSearchSubCategory" runat="server" DataSourceID="dtsSubCategoryList" DataTextField="Description" DataValueField="Code" class="cssDropdown form-control input" OnDataBound="Dropdown_DataBound" AutoPostBack="true" /></td>
         
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchRequestType" runat="server" Text="Request Type" />
                            <asp:DropDownList ID="lstSearchRequestType" runat="server" DataSourceID="dtsRequestTypeList" DataTextField="Description" DataValueField="Description" class="cssDropdown form-control input" OnDataBound="lstSearchRequestType_DataBound" AutoPostBack="true" /></td>
     
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchEmployeeName" runat="server" Text="Employee Name" />
                            <asp:TextBox ID="txtSearchEmployeeName" runat="server" class="cssTextBox form-control input" MaxLength="80" />


                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchEmployeeID" runat="server" Text="Employee ID" />
                            <asp:TextBox ID="txtSearchEmployeeID" runat="server" class="cssTextBox form-control input" MaxLength="80" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchDateFrom" runat="server" Text="Date From" />

                            <asp:TextBox ID="txtSearchDateFrom" runat="server" class="cssTextBox form-control input datetimepicker" MaxLength="80" autocomplete="off" />
                            <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
                                TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
                            <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                            <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateFrom_OnServerValidate" Display="None" ControlToValidate="txtSearchDateFrom" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchDateTo" runat="server" Text="to" />
                            <asp:TextBox ID="txtSearchDateTo" runat="server" class="cssTextBox form-control input datetimepicker" MaxLength="80" autocomplete="off" />
                            <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
                                TargetControlID="txtSearchDateTo" CssClass="cssCal" />
                            <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                            <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateTo_OnServerValidate" Display="None" ControlToValidate="txtSearchDateTo" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                        </div>
                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                        </div>
                        <div class="col-sm-6 col-lg-3">
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" Style="display: none;">
        <div class="cssSearchPanelDiv" width="100%">
            <table class="cssSearchPanelTitle">
            </table>



        </div>
    </asp:Panel>

    <%-- <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" >
    <div class="cssSearchPanelDiv" width="100%">
      <table  class ="cssSearchPanelTitle">
      <tr>
        <td><asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true"/></td>
        <td></td>
        <td><asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
      </tr>
      </table>               

      <table style="margin-top:10px" width="100%">
        <tr>
          <td style="width:150px"><asp:Label ID="lblSearchRequestType" runat="server" Text="Request Type"/></td>
          <td style="width:300px"><asp:TextBox ID="txtSearchRequestType" CssClass="cssTextBox" runat="server" Width="300px" MaxLength="60" /></td>
          <td style="width:30px">&nbsp;</td>
          <td style="width:150px"><asp:Label ID="lblSearchEmpID" runat="server" Text="Employee ID"/></td>
          <td style="width:300px"><asp:TextBox ID="txtSearchEmpID" CssClass="cssTextBox" runat="server" Width="300px" MaxLength="60" /></td>
          <td style="width:30px">&nbsp;</td>
          <td></td>
          <td style="width:10px"> </td>
        </tr>
        <tr>
          <td style="width:150px"><asp:Label ID="lblSearchRequestByName" runat="server" Text="Requester Name"/></td>
          <td style="width:300px"><asp:TextBox ID="txtSearchRequestByName" CssClass="cssTextBox" runat="server" Width="300px" MaxLength="60" /></td>
          <td style="width:30px">&nbsp;</td>
          <td style="width:150px"><asp:Label ID="lblSearchEmpName" runat="server" Text="Employee Name"/></td>
          <td style="width:300px"><asp:TextBox ID="txtSearchEmpName" CssClass="cssTextBox" runat="server" Width="300px" MaxLength="60" /></td>
          <td style="width:30px">&nbsp;</td>
          <td></td>
          <td style="width:10px"> </td>
        </tr>
        <tr>
        <td><asp:Label ID="lblSearchRequestRefNo" runat="server" Text="Request Ref No"/></td>
        <td><asp:TextBox ID="txtSearchRequestRefNo" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td></td>
        <td><asp:Label ID="lblSearchDescription" runat="server" Text="System/Item Provider"/></td>
        <td><asp:TextBox ID="txtSearchDescription" runat="server" class="cssTextBox" Width="300px" MaxLength="80" /></td>
        <td></td>
        <td></td>
        <td></td>
        </tr>
        <tr>
        <td><asp:Label ID="lblSearchDateFrom" runat="server" Text="Date From"/></td>
        <td>
          <asp:TextBox ID="txtSearchDateFrom" runat="server" class="cssTextBox" Width="180px" MaxLength="80" />
          <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
            TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
          <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" style="display:none;" runat="server" />
          <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchDateFrom_OnServerValidate" Display= "None" ControlToValidate="txtSearchDateFrom"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>
        <td></td>
        <td><asp:Label ID="lblSearchDateTo" runat="server" Text="Date To"/></td>
        <td>
          <asp:TextBox ID="txtSearchDateTo" runat="server" class="cssTextBox" Width="180px" MaxLength="80" />
          <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
            TargetControlID="txtSearchDateTo" CssClass="cssCal" />
          <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" style="display:none;" runat="server" />
          <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date"  OnServerValidate="cvSearchDateTo_OnServerValidate" Display= "None" ControlToValidate="txtSearchDateTo"   />
          <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
        </td>
        <td></td>
        <td><asp:Button ID="btnSearchHistory" runat="server" Text="Search"  OnClick="btnSearchHistory_Click" class="cssButton" /></td>
        <td></td>
        </tr>
      </table>    

    </div>
  </asp:Panel>--%>
    <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
        TargetControlID="pnlSearch"
        CollapsedSize="0"
        ExpandedSize="0"
        Collapsed="false" ScrollContents="false"
        ExpandControlID="lblSearchPanel"
        CollapseControlID="lblSearchPanel"
        TextLabelID="lblSearchPanel"
        CollapsedText="Search Panel [+]"
        ExpandedText="Search Panel [-]"
        ExpandDirection="Vertical" />
    <br />

    <%-- grid --%>
    <%--<asp:UpdatePanel ID="udpHistory" runat="server"> 
  <ContentTemplate> 
    --%>
    <UserDefined:CustomGridview ID="gvwHistory" runat="server"
        DataSourceID="dtsHistorys"
        CellPadding="4"
        PagerSettings-Position="Top"
        GridLines="Both"
        AllowPaging="True"
        PageSize="10"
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
            <asp:BoundField DataField="Request_RefNo" HeaderText="Request Ref No" SortExpression="Request_RefNo" HeaderStyle-HorizontalAlign="Left" ItemStyle-Wrap="false" />
            <asp:BoundField DataField="Creation_Date" HeaderText="Request Date" SortExpression="Creation_Date" HeaderStyle-HorizontalAlign="Left" DataFormatString="{0:dd-MMM-yyyy}" ItemStyle-Wrap="false" />
            <asp:BoundField DataField="Request_By_Name" HeaderText="Request By" SortExpression="Request_By_Name" HeaderStyle-HorizontalAlign="Left" />
            <asp:BoundField DataField="Emp_ID" HeaderText="Employee ID" SortExpression="Emp_ID" HeaderStyle-HorizontalAlign="Left" ItemStyle-Wrap="false" />
            <asp:BoundField DataField="Emp_Name" HeaderText="Employee Name" SortExpression="Emp_Name" HeaderStyle-HorizontalAlign="Left" />
            <asp:BoundField DataField="Effective_Date" HeaderText="Effective Date" SortExpression="Effective_Date" HeaderStyle-HorizontalAlign="Left" DataFormatString="{0:dd-MMM-yyyy}" ItemStyle-Wrap="false" />
            <asp:BoundField DataField="Request_Type" HeaderText="Request Type" SortExpression="Request_Type" HeaderStyle-HorizontalAlign="Left" />
            <asp:BoundField DataField="Description" HeaderText="System/Item Provider" SortExpression="Description" HeaderStyle-HorizontalAlign="Left" />
            <asp:BoundField DataField="Last_Action" HeaderText="Last Action" SortExpression="Last_Action" HeaderStyle-HorizontalAlign="Left" />
            <asp:BoundField DataField="Last_Action_By" HeaderText="Last Action By" SortExpression="Last_Action_By" HeaderStyle-HorizontalAlign="Left" />
            <asp:BoundField DataField="Last_Action_Date" HeaderText="Last Action Date" SortExpression="Last_Action_Date" HeaderStyle-HorizontalAlign="Left" DataFormatString="{0:dd-MMM-yyyy HH:mm}" ItemStyle-Wrap="false" />

            <%-- 
        <asp:BoundField DataField="System_Description" HeaderText="Sys Desc" ItemStyle-Width="90px"  SortExpression="System_Description"      HeaderStyle-HorizontalAlign="Left"/> 
        <asp:BoundField DataField="System_CompanyName" HeaderText="Company" ItemStyle-Width="70px"  SortExpression="System_CompanyName"      HeaderStyle-HorizontalAlign="Left"/> 
        <asp:BoundField DataField="Request_Type_Desc" HeaderText="Request Type" ItemStyle-Width="100px"  SortExpression="Request_Type_Desc"      HeaderStyle-HorizontalAlign="Left"/> 
        <asp:BoundField DataField="Status_Value" HeaderText="Status" ItemStyle-Width="50px"  SortExpression="Status"      HeaderStyle-HorizontalAlign="Left" Visible="false"/> 
        <asp:BoundField DataField="Approver1_ByName" HeaderText="Approver 1" ItemStyle-Width="60px"  SortExpression="Approver1_ByName"      HeaderStyle-HorizontalAlign="Left"/> 
        <asp:BoundField DataField="Approver2_ByName" HeaderText="Approver 2" ItemStyle-Width="60px"  SortExpression="Approver2_ByName"      HeaderStyle-HorizontalAlign="Left" Visible="false" /> 
        <asp:TemplateField HeaderText="Remark" ItemStyle-Width ="100px">
          <ItemTemplate >
              <asp:Label       ID="lblRemark"     runat="server" Text=""  Width="100px"  />
              <asp:HiddenField ID="txtApprover1Remark"      runat="server"  Value='<%# Bind("Approver1_Remark") %>'/>
              <asp:HiddenField ID="txtApprover2Remark"      runat="server"  Value='<%# Bind("Approver2_Remark") %>'/>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:BoundField DataField="Request_ID" HeaderText="Request ID" ItemStyle-Width="60px"  SortExpression="Request_ID"      HeaderStyle-HorizontalAlign="Left"/>
        <asp:BoundField DataField="Requested_Effective_Date" HeaderText="Requested Effective Date" ItemStyle-Width="100px"  SortExpression="Requested_Effective_Date"      HeaderStyle-HorizontalAlign="Left"/> 
        <asp:BoundField DataField="Created_ByName" HeaderText="Created By" ItemStyle-Width="60px"  SortExpression="Created_ByName"      HeaderStyle-HorizontalAlign="Left"/> 
        <asp:BoundField DataField="Creation_Date" HeaderText="Creation Date" ItemStyle-Width="100px"  SortExpression="Creation_Date"      HeaderStyle-HorizontalAlign="Left"/> 
            --%>
            <asp:TemplateField ItemStyle-Wrap="false">
                <ItemTemplate>
                    <asp:Button CausesValidation="false" runat="server" CssClass="cssButton" ID="btnRequestForm" CommandArgument='<%# Bind("Request_ID") %>' Text="Form" OnClick="btnRequestForm_Click"></asp:Button>
                    <asp:Button CausesValidation="false" runat="server" CssClass="cssButton" ID="btnRequestHistory" Text="History"></asp:Button>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </UserDefined:CustomGridview>
    <%--
  </ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchHistory" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>              

  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpHistory">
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


