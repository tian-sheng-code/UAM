<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="HandoverList.ascx.vb" Inherits="controls_HandoverList" %>
<asp:ObjectDataSource ID="dtsHandover" runat="server" TypeName="HandoverItemManager" SelectMethod="GetHandoverList" SortParameterName="rStrSort">
  <SelectParameters>
    <asp:QueryStringParameter Name="rStrItemSysNo" QueryStringField="sysno" DefaultValue="-" />
    <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
  </SelectParameters>
</asp:ObjectDataSource>

<table style="width:100%;margin-top:20px;">
  <tr>
    <td>
      <asp:Label runat="server" ID="lblHandover" Style="font-weight: bold"
        Text='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig,Resources.Caption.HandoverInformation,"Handover Information") %>' />
    </td>
  </tr>
  <tr>
    <td>
      <UserDefined:CustomGridview ID="gvwHandover" runat="server" CellPadding="4" PagerSettings-Position="Top"
        GridLines="Both" AllowPaging="False" PageSize="10" AllowSorting="false" EmptyDataText='<%#IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Message.GridNoRecord, "There is no record found")%>'
        AutoGenerateColumns="false" CssClass="table table-bordered table-condensed table-hover" HeaderStyle-CssClass="cssGridViewHeader"
        RowStyle-CssClass="cssGridViewRow" AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
        PagerStyle-CssClass="cssGridPager" EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
        RowStyle-VerticalAlign="Top" DataSourceID="dtsHandover" OnRowDataBound="gvwHandover_RowDataBound">
        <Columns>
          <asp:BoundField DataField="Status_Date" SortExpression="Status_Date" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}"  />
          <asp:BoundField DataField="Description" SortExpression="Description" HeaderText="Status" />
          <asp:BoundField DataField="Emp_ID" SortExpression="Emp_ID" HeaderText="Employee ID" />
          <asp:BoundField DataField="Emp_Name" SortExpression="Emp_Name" HeaderText="Employee" />
        </Columns>
      </UserDefined:CustomGridview>
    </td>
  </tr>
</table>
