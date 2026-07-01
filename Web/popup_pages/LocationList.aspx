<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeBehind="LocationList.aspx.vb" Inherits="LocationList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

    <%-- select master --%>
  <asp:ObjectDataSource ID="dtsMasterEmployeeLocation" runat="server" TypeName="EmployeeLocationManager" SelectMethod="GetLocationsByCountryGroup">
    <SelectParameters>
      <asp:ControlParameter ControlID="txtSearchDescription" Name="rStrDescription" Type="String" />
      <asp:ControlParameter ControlID="txtCountry" Name="rStrCountry" Type="String" />         
      <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
      
    
    </SelectParameters>
  </asp:ObjectDataSource>

    <div id="pnlContent" class="cssContent">

        <div class="col-12" style="margin-bottom: 25px; text-align: left;">
            <div class="title2">
                <asp:Label ID="lblPageTitle" runat="server" Text="Location Selection Browse" />
            </div>
        </div>

        <%-- search --%>

        <div style="text-align: left">

            <asp:Panel ID="Panel1" runat="server">


                <div class="accordion">
                    <div class="card">
                        <div class="card-header" id="headingOne">
                            <h5 class="mb-0">
                                <button class="btn btn-card-header" type="button" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                                    <asp:Label runat="server" ID="lblSearchPanel" Text="Search Panel" Font-Bold="true" />

                                </button>

                            </h5>
                            <div class="btn_search_panel_wrap">
                                <asp:Button ID="btnSearchMasterEmployeeLocation" runat="server" Style="display: inline-block;" Text="Search" OnClick="btnSearchMasterEmployeeLocation_Click" class="btn btn-accordion" CausesValidation="false" />
                                <asp:Image ID="imgSpinner" CssClass="img_Spinner" runat="server" ImageUrl="~/Images/spinner.gif" Style="display: none" />
                            </div>

                        </div>

                        <div id="collapseOne" class="collapse show" aria-labelledby="headingOne" data-parent="#accordionExample">
                            <div class="card-body">

                                <div class="row">
                                    <div class="col-sm-6 col-lg-4">
                                        <asp:Label ID="lblDescription" runat="server" Text="Description" />
                                        <asp:TextBox ID="txtSearchDescription" runat="server" class="form-control input" MaxLength="50" />
                                    </div>
                                     <div class="col-sm-6 col-lg-4">
                                        <asp:Label ID="lblCountry" runat="server" Text="Country" />
                                        <asp:TextBox ID="txtCountry" runat="server" class="form-control input" MaxLength="50" />
                                    </div>
                           
                                </div>

                        
                            </div>
                        </div>
                    </div>
                </div>

            </asp:Panel>

            <br />
            <UserDefined:CustomGridview ID="gvwMasterEmployeeLocation" runat="server"
                DataSourceID="dtsMasterEmployeeLocation"
                CellPadding="4"
                PagerSettings-Position="Top"
                GridLines="Both"
                AllowPaging="True"
                PageSize="5"
                DataKeyNames="Location_ID"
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
                    <asp:HyperLinkField Target="_self" DataTextField="Description" HeaderText="Description"  SortExpression="Description" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataTextField="Location_Type" HeaderText="Location Type" ControlStyle-Width="100px" SortExpression="Location_Type" HeaderStyle-HorizontalAlign="Left" />
                    <asp:HyperLinkField Target="_self" DataTextField="Parent_Description" HeaderText="Country" ControlStyle-Width="250px" SortExpression="Parent_Description" HeaderStyle-HorizontalAlign="Left" />

                    <asp:TemplateField ItemStyle-Width="100px">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtn_Select" href="javascript:void(0);" runat="server" Text="Select"  />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </UserDefined:CustomGridview>

        </div>
    </div>
</asp:Content>



