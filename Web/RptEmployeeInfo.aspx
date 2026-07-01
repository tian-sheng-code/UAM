<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="RptEmployeeInfo.aspx.vb" Inherits="RptEmployeeInfo" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select Employee --%>
    <asp:ObjectDataSource ID="dtsEmployees" runat="server" TypeName="EmployeeManager" DataObjectTypeName="Employee" SelectMethod="GetEmployees" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtEmpID" Name="rStrEmployeeID" Type="String" />
            <asp:ControlParameter ControlID="txtEmpName" Name="rStrEmployeeName" Type="String" />
            <asp:ControlParameter ControlID="txtPseudoID" Name="rStrPseudoID" Type="String" />
            <asp:ControlParameter ControlID="lstSearchCompany" Name="rStrOrgStructCode" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="txtSearchJoinedDateFrom" Name="rStrJoinedDateFrom" Type="String" />
            <asp:ControlParameter ControlID="txtSearchJoinedDateTo" Name="rStrJoinedDateTo" Type="String" />
            <asp:ControlParameter ControlID="lstSearchStatus" Name="rStrStatus" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="lstReportingTo" Name="rStrReportingTo" Type="String" PropertyName="SelectedValue" />
            <asp:ControlParameter ControlID="lstHOD" Name="rStrHODID" Type="String" PropertyName="SelectedValue" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsEmployeeListStatus" runat="server" SelectMethod="GetSYS_EmployeeHeadStatusList" TypeName="EmployeeManager"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsRequesterList" runat="server" SelectMethod="GetActiveEmployeeList" TypeName="UserManager"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsHODList" runat="server" SelectMethod="GetHODList" TypeName="UserManager"></asp:ObjectDataSource>

    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">

            <asp:Button ID="btnGenerateEmpInfo" runat="server" Text="Generate Employee Info" OnClick="btnGenerateEmpInfo_Click" class="cssButtonLong" OnClientClick="javascript:LockUnlockScreen();" />
        </div>
    </div>



    <%-- select company --%>
    <asp:ObjectDataSource ID="dtsOrgStructList" runat="server" SelectMethod="GetOrgStructListWithFilter" TypeName="OrgStructManager">
        <SelectParameters>
            <asp:Parameter Name="IsEmployeeCompany" DefaultValue="true" Type="Boolean" />
            <asp:Parameter Name="IsBankTokenCompany" DefaultValue="false" Type="Boolean" />
            <asp:Parameter Name="IsLocalOperationCompany" DefaultValue="false" Type="Boolean" />
            <asp:Parameter Name="rStrBankCode" DefaultValue="" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:HiddenField ID="txtSourceTable" runat="server" />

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
                    <asp:Button ID="btnSearchEmployee" runat="server" Text="Search" OnClick="btnSearchEmployee_Click" Style="display: inline-block;" class="btn btn-accordion" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblEmpID" runat="server" Text="Employee ID" />
                            <asp:TextBox ID="txtEmpID" runat="server" class="cssTextBox form-control input" MaxLength="12" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblStatus" runat="server" Text="Status" />
                            <asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsEmployeeListStatus" DataTextField="Description" DataValueField="Code" class="cssDropdown form-control input" OnDataBound="Dropdown_DataBound" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblEmpName" runat="server" Text="Employee Name" />
                            <asp:TextBox ID="txtEmpName" runat="server" class="cssTextBox form-control input" MaxLength="100" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblOrgStructShortName" runat="server" Text="Organization Structure" />
                            <asp:DropDownList ID="lstSearchCompany" runat="server" DataSourceID="dtsOrgStructList" DataTextField="OrgStruct_Description" DataValueField="OrgStruct_Code" class="cssDropdown form-control input" OnDataBound="Dropdown_DataBound" />


                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblHOD" runat="server" Text="HOD" />

                            <asp:DropDownList ID="lstHOD" runat="server" DataSourceID="dtsHODList" DataTextField="User_Name" DataValueField="User_ID" class="cssDropdown form-control input" OnDataBound="lstHOD_DataBound" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblReportingTo" runat="server" Text="Reporting To" />

                            <asp:DropDownList ID="lstReportingTo" runat="server" DataSourceID="dtsRequesterList" DataTextField="User_Name" DataValueField="User_ID" class="cssDropdown form-control input" OnDataBound="lstReportingTo_DataBound" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <div class="row">
                                <div class="col-6">
                                    <asp:Label ID="lblJoinedDateFrom" runat="server" Text="Joined Date From" />

                                    <asp:TextBox ID="txtSearchJoinedDateFrom" runat="server" class="cssTextBox form-control input datetimepicker" autocomplete="off" MaxLength="11" />
                                    <ajaxToolkit:CalendarExtender ID="cexSearchJoinedDateFrom" runat="server" PopupButtonID="imgCalendarImage4" TargetControlID="txtSearchJoinedDateFrom" CssClass="cssCal" />
                                    <asp:Image ID="imgCalendarImage4" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                    <asp:CustomValidator ID="cvSearchJoinedDateFrom" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchJoinedDateFrom_OnServerValidate" Display="None" ControlToValidate="txtSearchJoinedDateFrom" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchJoinedDateFrom3" TargetControlID="cvSearchJoinedDateFrom" runat="Server" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblJoinedDateTo" runat="server" Text="Joined Date To" />

                                    <asp:TextBox ID="txtSearchJoinedDateTo" runat="server" class="cssTextBox form-control input datetimepicker" autocomplete="off" MaxLength="11" />
                                    <ajaxToolkit:CalendarExtender ID="cexSearchJoinedDateTo" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtSearchJoinedDateTo" CssClass="cssCal" />
                                    <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                    <asp:CustomValidator ID="cvSearchJoinedDateTo" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchJoinedDateTo_OnServerValidate" Display="None" ControlToValidate="txtSearchJoinedDateTo" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchJoinedDateTo3" runat="Server" TargetControlID="cvSearchJoinedDateTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                                </div>
                            </div>

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblPseudoID" runat="server" Text="Pseudo ID form-control input" Style="display: none" />
                            <asp:TextBox ID="txtPseudoID" runat="server" class="cssTextBox form-control input" MaxLength="12" Style="display: none" />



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

    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" ScrollBars="None" style="display:none;" >
        <div class="cssSearchPanelDiv">
            <table class="cssSearchPanelTitle">
             
            </table>

        </div>
    </asp:Panel>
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
    <%--<asp:UpdatePanel ID="udpEmployee" runat="server" >
  <ContentTemplate> --%>
    <div id="divMain">
        <UserDefined:CustomGridview ID="gvwEmployee" runat="server"
            CellPadding="4"
            PagerSettings-Position="Top"
            GridLines="Both"
            AllowPaging="True"
            PageSize="10"
            DataKeyNames="Employee_ID"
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
                <asp:TemplateField HeaderText="Select" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                    <HeaderTemplate>
                        <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelectAll_CheckedChanged" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelect" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelect_CheckedChanged" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Employee_ID" HeaderText="Employee ID" HeaderStyle-Width="150px" ItemStyle-Width="150px" ControlStyle-Width="150px" SortExpression="Employee_ID" HeaderStyle-HorizontalAlign="Left" />
                <asp:BoundField DataField="Employee_Name" HeaderText="Employee Name ▲" HeaderStyle-Width="350px" ItemStyle-Width="350px" ControlStyle-Width="350px" SortExpression="Employee_Name" HeaderStyle-HorizontalAlign="Left" />
                <asp:BoundField DataField="OrgStruct_Short_Name" HeaderText="Organization Structure" HeaderStyle-Width="250px" ItemStyle-Width="250px" ControlStyle-Width="250px" SortExpression="OrgStruct_Short_Name" HeaderStyle-HorizontalAlign="Left" />
                <asp:TemplateField HeaderText="Employee Info">
                    <ItemTemplate>
                        <asp:LinkButton runat="server" ID="btnViewPDF" OnClick="btnViewPDF_Click" OnClientClick="hideoverlay();" ForeColor="Blue" Font-Underline="true" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </UserDefined:CustomGridview>
    </div>
    <%--</ContentTemplate>
  <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchEmployee" EventName="Click" />
    <asp:PostBackTrigger  ControlID="btnGenerateEmpInfo" />
  </Triggers>
  </asp:UpdatePanel>    --%>

    <%-- animation --%>
    <%--<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpEmployee">
  <Animations>
    <OnUpdating>
      <Sequence><HideAction AnimationTarget="imgSpinner" visible="true" /><Parallel Duration="0.1"><FadeOut MinimumOpacity=".5" /></Parallel></Sequence>
    </OnUpdating>
    <OnUpdated>
      <Sequence><Parallel Duration="0.1"><FadeIn MinimumOpacity=".5" /></Parallel><HideAction AnimationTarget="imgSpinner" /></Sequence>
    </OnUpdated>
  </Animations>                
  </ajaxToolkit:UpdatePanelAnimationExtender>--%>


    <script type="text/javascript">

        function hideoverlay() {
            setTimeout(() => {
                overlay("hide");
            }, 2000);
        }

        function selectAll(objRef) {
            var GridView = objRef.parentNode.parentNode.parentNode;
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                    if (objRef.checked) {
                        //row.style.backgroundColor = "aqua";
                        inputList[i].checked = true;
                    }
                    else {
                        if (row.rowIndex % 2 == 0) {
                            //Alternating Row Color
                            //row.style.backgroundColor = "#C2D69B";
                        }
                        else {
                            //row.style.backgroundColor = "white";
                        }
                        inputList[i].checked = false;
                    }
                }
            }

        }
    </script>
</asp:Content>

