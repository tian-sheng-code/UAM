
<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="E1DelegationBrowse.aspx.vb" Inherits=".E1DelegationBrowse" ValidateRequest="false" %>

<asp:Content ContentPlaceHolderID="cphBody" runat="Server">

        <style>
        td a, td a:link, td a:visited, td a:active {
            text-decoration: underline !important;
        }
    </style>


  <ajaxToolkit:ToolkitScriptManager runat="server" />
  <%-- select master --%>
  <asp:ObjectDataSource ID="dtsSystem" runat="server" TypeName="EMSManager" DataObjectTypeName="SystemAccess" SelectMethod="GetE1DelegateEligibleProjects"> 
    <SelectParameters>
        <asp:Parameter Name="User_ID" DefaultValue="" Type="String" />
		<asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>

        <%-- Module Title --%>
    <div class="col-12" style="margin-bottom: 25px;">
        <div class="title2">
            <asp:Label ID="lblPageTitle" runat="server" Text="Other System Delegation List" />
        </div>
    </div>


    <div style="max-width:500px;">
        <UserDefined:CustomGridview ID="gvwE1Sys" runat="server"
                            CellPadding="4"
                            PagerSettings-Position="Top"
                            GridLines="Both"
                            AllowPaging="False"
                            DataSourceID="dtsSystem"
                            PageSize="10"
                            DataKeyNames="System_Code"
                            AllowSorting="false"
                            EmptyDataText=""
                            AutoGenerateColumns="false"
                            CssClass="table table-bordered table-condensed table-hover"
                            HeaderStyle-CssClass="cssGridViewHeader"
                            RowStyle-CssClass="cssGridViewRow"
                            AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                            PagerStyle-CssClass="cssGridPager"
                            EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">
                            <Columns>

                                <asp:TemplateField HeaderText="System">
                                    <ItemTemplate>

                                        <asp:label ID="lblDescription_gvwE1Sys" Width="350px" runat="server"  Text='<%# Bind("System_Description") %>' />

                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:HyperLinkField Target="_self" DataNavigateUrlFields="System_Code" DataNavigateUrlFormatString="~/E1DelegationDetail.aspx?id={0}" Text="Set Delegation" HeaderText="" ControlStyle-Width="100px"  HeaderStyle-HorizontalAlign="Center"/>
                   

                            </Columns>
                        </UserDefined:CustomGridview>
    </div>
    





</asp:Content>
