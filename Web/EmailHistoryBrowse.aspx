<%@ Page Title="" Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="EmailHistoryBrowse.aspx.vb" Inherits="EmailHistoryBrowse" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

    <%-- select History --%>


    <asp:ObjectDataSource ID="dtsHistorys" runat="server" TypeName="EmailManager" SelectMethod="GetEmailHistoryList" SortParameterName="rStrSort">
        <SelectParameters>
            <asp:ControlParameter ControlID="lstSearchTransType" Name="rStrTransType" Type="String" PropertyName="Text" />
            <asp:ControlParameter ControlID="txtSearchTransSysNo" Name="rStrTransNo" Type="String" />
            <asp:ControlParameter ControlID="txtSearchEmailSubject" Name="rStrEmailSubject" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDateFrom" Name="rStrDateFrom" Type="String" />
            <asp:ControlParameter ControlID="txtSearchDateTo" Name="rStrDateTo" Type="String" />
            <asp:Parameter Name="rBlnUnsent" Type="Boolean" DefaultValue="False" />
            <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <asp:ObjectDataSource ID="dtsTransTypeList" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
        <SelectParameters>
            <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSTRANSTYPE" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Detail" />
        </div>
    </div>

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
                        <div class="col-sm-6 col-lg-3 cssLabel">
                            <asp:Label ID="lblSearchTransType" runat="server" Text="Transaction Type" />

                            <asp:DropDownList ID="lstSearchTransType" runat="server" class="cssDropdown" DataSourceID="dtsTransTypeList" DataValueField="Code" DataTextField="Description" OnDataBound="lstSearchTransType_DataBound"  style="width:100%;">
                            </asp:DropDownList>

                        </div>
                        <div class="col-sm-6 col-lg-3 cssLabel">
                            <asp:Label ID="lblSearchTransSysNo" runat="server" Text="Ref No" />
                            <asp:TextBox ID="txtSearchTransSysNo" CssClass="cssTextBox" runat="server" MaxLength="60"  style="width:100%;"/>
                        </div>
                        <div class="col-sm-6 col-lg-3 cssLabel">
                            <asp:Label ID="lblSearchEmailSubject" runat="server" Text="Email Subject" />
                            <asp:TextBox ID="txtSearchEmailSubject" CssClass="cssTextBox" runat="server" MaxLength="60"  style="width:100%;"/>


                        </div>
                        <div class="col-sm-6 col-lg-3 cssLabel">
                            <div class="row">
                                <div class="col-sm-6 col-12">
                                    <asp:Label ID="lblSearchDateFrom" runat="server" Text="Date From" />
                                    <asp:TextBox ID="txtSearchDateFrom" runat="server" class="form-control input datetimepicker" MaxLength="11" autocomplete="off" />
                                    <ajaxToolkit:CalendarExtender ID="cexSearchDateFrom" runat="server" PopupButtonID="imgCalendarImageFrom"
                                        TargetControlID="txtSearchDateFrom" CssClass="cssCal" />
                                    <asp:Image ID="imgCalendarImageFrom" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                    <asp:CustomValidator ID="cvSearchDateFrom" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateFrom_OnServerValidate" Display="None" ControlToValidate="txtSearchDateFrom" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateFrom" runat="Server" TargetControlID="cvSearchDateFrom" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
                         
                                </div>
                                <div class="col-sm-6 col-12">
                                               <asp:Label ID="lblSearchDateTo" runat="server" Text="to" />
                                    <asp:TextBox ID="txtSearchDateTo" runat="server" class="form-control input datetimepicker" MaxLength="11" autocomplete="off" />
                                    <ajaxToolkit:CalendarExtender ID="cexSearchDateTo" runat="server" PopupButtonID="imgCalendarImageTo"
                                        TargetControlID="txtSearchDateTo" CssClass="cssCal" />
                                    <asp:Image ID="imgCalendarImageTo" ImageUrl="~/images/calendar/calendar.jpg" Style="display: none;" runat="server" />
                                    <asp:CustomValidator ID="cvSearchDateTo" runat="server" ErrorMessage="Invalid Date" OnServerValidate="cvSearchDateTo_OnServerValidate" Display="None" ControlToValidate="txtSearchDateTo" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceSearchDateTo" runat="Server" TargetControlID="cvSearchDateTo" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />

                                </div>
                            </div>

                        </div>

                    </div>


                </div>
            </div>
        </div>
    </div>


    
    
    <asp:Panel ID="pnlSearch" runat="server" CssClass="cssSearchPanel" BorderWidth="1" Style="display: none;">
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
            <asp:BoundField DataField="Email_LogSysNo" HeaderText="Email Log Sys No" SortExpression="" HeaderStyle-HorizontalAlign="Left" ItemStyle-Wrap="false" />
            <asp:BoundField DataField="Email_Subject" HeaderText="Email Subject" SortExpression="Email_Subject" HeaderStyle-HorizontalAlign="Left" />
            <asp:BoundField DataField="Trans_Type" HeaderText="Trans Type" SortExpression="Trans_Type" HeaderStyle-HorizontalAlign="Left" ItemStyle-Wrap="false" />
            <asp:BoundField DataField="Trans_SysNo" HeaderText="Ref No" SortExpression="Trans_SysNo" HeaderStyle-HorizontalAlign="Left" />
            <asp:BoundField DataField="Email_Created" HeaderText="Email Created" SortExpression="Email_Created" HeaderStyle-HorizontalAlign="Left" DataFormatString="{0:dd-MMM-yyyy}" ItemStyle-Wrap="false" />
            <asp:BoundField DataField="Email_Sent" HeaderText="Email Sent" SortExpression="" HeaderStyle-HorizontalAlign="Left" DataFormatString="{0:dd-MMM-yyyy}" ItemStyle-Wrap="false" />

            <asp:TemplateField ItemStyle-Wrap="false">
                <ItemTemplate>
                    <%--<asp:HiddenField runat="server" ID="txtEmailContent" Value='<%# Bind("Email_Content")%>' />--%>
                    <asp:Button CausesValidation="false" runat="server" CssClass="cssButton" ID="btnView" CommandArgument='<%# Bind("Email_LogSysNo") %>' Text="Form" OnClick="btnView_Click"></asp:Button>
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

      <script type="text/javascript">

          $(window).bind('beforeunload', function () {
              setTimeout(() => {
                  overlay("hide");
              }, 1000);
          });
</script>

</asp:Content>

