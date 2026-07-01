<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="E1OnBehalfDetail.aspx.vb" Inherits=".E1OnBehalfDetail" ValidateRequest="false" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">
    <ajaxToolkit:ToolkitScriptManager runat="server" />

    <asp:ObjectDataSource ID="dtsReturnOnBehalfEligibleEmployee" runat="server" SelectMethod="ReturnOnBehalfEligibleEmployee" TypeName="EMSManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="id" Type="String" />
            <asp:Parameter Name="rObjMessage" Direction="InputOutput" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <%-- select master --%>
    <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Other System OnBehalf Detail" />
        </div>
    </div>

    <asp:Label runat="server" ID="lblSysDesc" Text="" Font-Bold="true" Style="font-size: 16px;" />

    <asp:Panel runat="server" ID="pnlButtons" class="buttons" Style="margin-bottom: 7px;">

        <div class="btn-group-customize btn-group">

            <asp:Button ID="btnClose" runat="server" Text="Back" class="cssButton" OnClick="btnClose_Click" />
        </div>
    </asp:Panel>




    <div class="accordion">
        <div class="card">
            <div class="card-header" id="headingOne">
                <h5 class="mb-0">
                    <button class="btn btn-card-header" type="button" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                        <asp:Label runat="server" ID="lblSearchPanel" Text="Add New Record" Font-Bold="true" />

                    </button>
                </h5>
                <div class="btn_search_panel_wrap">
                    <asp:Button ID="btnAddToOnBehalf" runat="server" Text="Add To On-Behalf" OnClick="btnAdd_Click" Style="display: inline-block;" class="btn btn-accordion" />

                </div>

            </div>

            <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                <div class="card-body">

                    <div class="row">
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblPIC" runat="server" Text="PIC (Person-In-Charge)" />
                            <asp:DropDownList ID="lstPIC" runat="server" DataSourceID="dtsReturnOnBehalfEligibleEmployee" DataTextField="FullName" DataValueField="StaffId" class="cssDropdown form-control input" AutoPostBack="True">
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblOnBehalfOf" runat="server" Text="On-Behalf Of" />
                            <asp:DropDownList ID="lstOnBehalfOf" runat="server" DataSourceID="dtsReturnOnBehalfEligibleEmployee" DataTextField="FullName" DataValueField="StaffId" class="cssDropdown form-control input" AutoPostBack="True">
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblEffectiveStartDate" runat="server" Text="Effective Start Date" />

                            <asp:TextBox ID="txtActiveFrom" runat="server" MaxLength="11" class="cssTextBox form-control input datetimepicker" autocomplete="off" />
                            <%-- Active From Validation --%>
                            <ajaxToolkit:CalendarExtender ID="cexActiveFrom" runat="server" PopupButtonID="imgCalendarImage1" TargetControlID="txtActiveFrom" CssClass="cssCal" />
                            <asp:Image ID="imgCalendarImage1" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display: none;" />

                        </div>
                        <div class="col-sm-6 col-lg-3">
                            <asp:Label ID="lblEffectiveEndDate" runat="server" Text="Effective End Date" />
                            <asp:TextBox ID="txtActiveUntil" runat="server" MaxLength="11" class="cssTextBox form-control input datetimepicker" autocomplete="off" />
                            <%-- Active Until Validation --%>
                            <ajaxToolkit:CalendarExtender ID="cexActiveUntil" runat="server" PopupButtonID="imgCalendarImage2" TargetControlID="txtActiveUntil" CssClass="cssCal" />
                            <asp:Image ID="imgCalendarImage2" ImageUrl="~/images/calendar/calendar.jpg" runat="server" Style="display: none;" />

                        </div>

                    </div>


                </div>
            </div>
        </div>
    </div>






    <div style="padding-top: 15px;">
    </div>




    <asp:Label runat="server" ID="Label1" Text="On-Behalf List" Font-Bold="true" />

    <UserDefined:CustomGridview ID="gv" runat="server"
        CellPadding="4"
        PagerSettings-Position="Top"
        GridLines="Both"
        AllowPaging="False"
        PageSize="10"
        AllowSorting="false"
        EmptyDataText="No Record(s) found"
        AutoGenerateColumns="false"
        CssClass="table table-bordered table-condensed table-hover"
        HeaderStyle-CssClass="cssGridViewHeader"
        OnRowDataBound="gv_RowDataBound"
        RowStyle-CssClass="cssGridViewRow"
        AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
        PagerStyle-CssClass="cssGridPager"
        EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
        <Columns>

            <asp:TemplateField HeaderText="PIC (Person-In-Charge)">
                <ItemTemplate>

                    <asp:Label ID="lbl_gvRepresentative_Name" runat="server" Text='<%#String.Concat(Eval("RepresentativeFullName"), " (", Eval("RepresentativeStaffId"), ")")%>' />
                    <asp:HiddenField ID="txt_gvRepresentative_EmpID" runat="server" Value='<%# Bind("RepresentativeStaffId") %>' />

                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="On-Behalf OF">
                <ItemTemplate>

                    <asp:Label ID="lbl_gvOriginal_Name" runat="server" Text='<%#String.Concat(Eval("OriginalFullName"), " (", Eval("OriginalStaffId"), ")")%>' />
                    <asp:HiddenField ID="txt_gvOriginal_EmpID" runat="server" Value='<%# Bind("OriginalStaffId") %>' />

                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Period From">
                <ItemTemplate>

                    <asp:Label ID="lbl_gvdtFrom" Width="100px" runat="server" Text='<%# Bind("StartDate") %>' />

                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Period To">
                <ItemTemplate>

                    <asp:Label ID="lbl_gvdtTo" Width="100px" runat="server" Text='<%# Bind("EndDate") %>' />

                </ItemTemplate>
            </asp:TemplateField>


            <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">

                <ItemTemplate>
                    <asp:Button runat="server" CssClass="cssButton" ID="btnDelete" Text="Remove" OnClick="btnDelete_Click" CausesValidation="false" />
                </ItemTemplate>
            </asp:TemplateField>

        </Columns>
    </UserDefined:CustomGridview>







</asp:Content>
