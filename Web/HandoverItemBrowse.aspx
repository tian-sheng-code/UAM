<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="HandoverItemBrowse.aspx.vb" Inherits="HandoverItemBrowse" ValidateRequest="false" %>

<%@ Register Src="~/controls/HandoverItemGridview.ascx" TagName="HandoverItemGridview" TagPrefix="UserDefined" %>


<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />



    <asp:ObjectDataSource ID="dtsStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSHANDOVERITEMHEADSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <asp:ObjectDataSource ID="dtsItemStatusList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSHANDOVERITEMDETAILSTATUS" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="dtsUserItemProviderList" runat="server" SelectMethod="GetUserItemProviderList" TypeName="UserManager">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtUserID" Name="rStrUserID" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

    <%-- buttons --%>

    <div class="buttons" style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">
            <asp:Button ID="btnAddNewHandover" runat="server" Text="Add New" OnClick="btnAddNewHandover_Click" class="cssButton" Style="display: none" />

        </div>

    </div>


    <asp:HiddenField ID="txtUserID" runat="server" />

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
                    <asp:Button ID="btnSearchHandoverItem" runat="server" Style="display: inline-block;" Text="Search" class="btn btn-accordion" OnClick="btnSearchHandoverItem_Click" CausesValidation="false" />
                    <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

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
                            <asp:Label ID="lblSearchReportingToName" runat="server" Text="Reporting To" />
                            <asp:TextBox ID="txtSearchReportingToName" runat="server" class="cssTextBox form-control input" MaxLength="100" />
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchHODName" runat="server" Text="HOD" />
                            <asp:TextBox ID="txtSearchHODName" runat="server" class="cssTextBox form-control input" MaxLength="50" />
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchRequestRefNo" runat="server" Text="Request Form No" />
                            <asp:TextBox ID="txtSearchRequestRefNo" runat="server" class="cssTextBox form-control input" MaxLength="20" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchItemProvider" runat="server" Text="Item Provider" />
                            <asp:DropDownList ID="lstSearchItemProvider" runat="server" DataSourceID="dtsUserItemProviderList" DataTextField="ItemProvider_Desc" DataValueField="ItemProvider_Code" class="cssDropdown form-control input" OnDataBound="lstSearchItemProvider_DataBound" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <div class="row">
                                <div class="col-6">
                                    <asp:Label ID="lblSearchDate" runat="server" Text="Date From" />
                                    <asp:TextBox ID="txtSearchDateFrom" runat="server" class="cssTextBox form-control input datetimepicker" autocomplete="off" MaxLength="80" />
                                    <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
                                        TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
                                    <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                    <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateFrom_OnServerValidate" Display="None" ControlToValidate="txtSearchDateFrom" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                                </div>
                                <div class="col-6">
                                    <asp:Label ID="lblSearchDateTo" runat="server" Text="Date To" />

                                    <asp:TextBox ID="txtSearchDateTo" runat="server" class="cssTextBox form-control input datetimepicker" autocomplete="off" MaxLength="80" />
                                    <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
                                        TargetControlID="txtSearchDateTo" CssClass="cssCal" />
                                    <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                    <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateTo_OnServerValidate" Display="None" ControlToValidate="txtSearchDateTo" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                                </div>
                            </div>

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchHandoverRefNo" runat="server" Text="Handover Form" />

                            <asp:TextBox ID="txtSearchHandoverRefNo" runat="server" class="cssTextBox form-control input" MaxLength="20" />
                        </div>
                    </div>

                    <div class="row">

                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblSearchStatus" runat="server" Text="Status" />

                            <asp:DropDownList ID="lstSearchStatus" runat="server" DataSourceID="dtsStatusList" DataTextField="Description" DataValueField="Code" class="cssDropdown form-control input" OnDataBound="lstSearchStatus_DataBound" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblItemStatus" runat="server" Text="Item Status" />
                            <asp:DropDownList ID="lstItemStatus" runat="server" DataSourceID="dtsItemStatusList" DataTextField="Description" DataValueField="Code" class="cssDropdown form-control input" OnDataBound="lstSearchStatus_DataBound" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>



    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" Style="display: none;" BorderWidth="1">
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

    <UserDefined:HandoverItemGridview ID="ctrHandoverItem" runat="server" />
    <%-- <asp:UpdatePanel ID="udpHandoverItem" runat="server">
  <ContentTemplate>   

  <UserDefined:HandoverItemGridview       id="ctrHandoverItem"        runat="server"/>  

  </ContentTemplate>
   <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearchHandoverItem" EventName="Click" />
  </Triggers>
  </asp:UpdatePanel>     --%>

    <%--  animation 
  <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="udpHandoverItem">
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

