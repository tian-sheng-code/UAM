<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="HandoverItemGridview.ascx.vb" Inherits="HandoverItemGridview" %> 

 <%--   
  <asp:ObjectDataSource ID="dtsHandoverItems" runat="server" TypeName="HandoverItemManager" DataObjectTypeName="HandoverItem" SelectMethod="GetHandoverItems" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter     ControlID="txtSearchEmployeeName"         Name="rStrEmployeeName"       Type="String" />
      <asp:ControlParameter     ControlID="txtSearchEmployeeID"           Name="rStrEmployeeID"         Type="String" />
      <asp:ControlParameter     ControlID="txtSearchReportingToName"      Name="rStrReportingToName"    Type="String" />
      <asp:ControlParameter     ControlID="txtSearchHODName"              Name="rStrHODName"            Type="String" />
      <asp:ControlParameter     ControlID="txtSearchHandoverRefNo"        Name="rStrHandoverRefNo"      Type="String" />
      <asp:ControlParameter     ControlID="txtSearchRequestRefNo"         Name="rStrRequestRefNo"       Type="String" />
      <asp:ControlParameter     ControlID="lstSearchItemProvider"         Name="rStrItemProvider"       Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter     ControlID="txtSearchDateFrom"             Name="rStrDateFrom"           Type="String" />
      <asp:ControlParameter     ControlID="txtSearchDateTo"               Name="rStrDateTo"             Type="String" />
      <asp:ControlParameter     ControlID="lstSearchStatus"               Name="rStrStatus"             Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter     ControlID="lstItemStatus"               Name="rStrItemStatus"             Type="String" PropertyName="SelectedValue" />
      <asp:ControlParameter     ControlID="txtUserID"                     Name="rStrUserID"             Type="String" />
      <asp:Parameter                                                      Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>
--%>

 <%-- select Server --%>
  <asp:ObjectDataSource ID="dtsHandoverItems" runat="server" TypeName="HandoverItemManager" DataObjectTypeName="HandoverItem" SelectMethod="GetHandoverItems" SortParameterName="rStrSort">
    <SelectParameters>
      <asp:ControlParameter Name="rStrEmployeeName"     ControlID="txtEmployeeName"         Type="String" />
      <asp:ControlParameter Name="rStrEmployeeID"       ControlID="txtEmployeeID"           Type="String" />
      <asp:ControlParameter Name="rStrReportingToName"  ControlID="txtReportingToName"      Type="String" />
      <asp:ControlParameter Name="rStrHODName"          ControlID="txtHODName"              Type="String" />
      <asp:ControlParameter Name="rStrHandoverRefNo"    ControlID="txtHandoverRefNo"        Type="String" />
      <asp:ControlParameter Name="rStrRequestRefNo"     ControlID="txtRequestRefNo"         Type="String" />
      <asp:ControlParameter Name="rStrItemProvider"     ControlID="txtItemProvider"         Type="String" />
      <asp:ControlParameter Name="rStrDateFrom"         ControlID="txtDateFrom"             Type="String" />
      <asp:ControlParameter Name="rStrDateTo"           ControlID="txtDateTo"               Type="String" />
      <asp:ControlParameter Name="rStrStatus"           ControlID="txtStatus"               Type="String" />
      <asp:ControlParameter Name="rStrItemStatus"       ControlID="txtItemStatus"           Type="String" />
      <asp:ControlParameter Name="rStrUserID"           ControlID="txtUserID"               Type="String" />
      <asp:Parameter        Name="rObjMessage"                                              Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>


<asp:HiddenField runat="server" ID="txtEmployeeName" />
<asp:HiddenField runat="server" ID="txtEmployeeID" />
<asp:HiddenField runat="server" ID="txtReportingToName" />
<asp:HiddenField runat="server" ID="txtHODName" />
<asp:HiddenField runat="server" ID="txtHandoverRefNo" />
<asp:HiddenField runat="server" ID="txtRequestRefNo" />
<asp:HiddenField runat="server" ID="txtItemProvider" />
<asp:HiddenField runat="server" ID="txtDateFrom" />
<asp:HiddenField runat="server" ID="txtDateTo" />
<asp:HiddenField runat="server" ID="txtStatus" />
<asp:HiddenField runat="server" ID="txtItemStatus" />
<asp:HiddenField runat="server" ID="txtUserID" /> 


  <%-- grid --%>
 
      
    <UserDefined:CustomGridview id="gvwHandoverItem" runat="server" 
                  DataSourceID="dtsHandoverItems" 
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="True" 
                  PageSize="10"
                  DataKeyNames="Handover_SysNo" 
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
         <asp:TemplateField HeaderText="Handover Form No." SortExpression="Handover_RefNo" ItemStyle-Width ="150px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkHandoverRefNo"    Target="_self"  runat ="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo")) %>' text='<%# Bind("Handover_RefNo") %>' /> 
              <asp:HiddenField  ID="txtHandoverSysNo"                    runat="server"  Value='<%# Bind("Handover_SysNo") %>'/>
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Date" SortExpression="Creation_Date" ItemStyle-Width ="100px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkCreationDate" Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>' Text='<%# Bind("Creation_Date") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Request Form No." SortExpression="Request_RefNo" ItemStyle-Width ="120px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkRequestRefNo"    Target="_self"  runat ="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>' text='<%# Bind("Request_RefNo") %>' /> 
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Emp ID" SortExpression="Employee_ID" ItemStyle-Width ="100px" Visible="false">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkEmployeeID"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("Employee_ID") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Employee" SortExpression="Employee_Name" ItemStyle-Width ="150px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkEmployeeName"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("Employee_Name") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Supervisor" SortExpression="ReportingTo_Name" ItemStyle-Width ="150px" Visible="false">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkReportingTo"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("ReportingTo_Name") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="HOD" SortExpression="HOD_Name" ItemStyle-Width ="150px" Visible="false">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkHOD"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("HOD_Name") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Item Provider" SortExpression="ItemProvider_Desc" ItemStyle-Width ="110px" Visible="false">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkItemProvider"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("ItemProvider_Desc") %>' />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Form Status" SortExpression="Status_Desc" ItemStyle-Width ="100px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkFormStatus"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("Status_Desc") %>' />
          </ItemTemplate>
        </asp:TemplateField>      
        <asp:TemplateField HeaderText="Item" SortExpression="" ItemStyle-Width ="150px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkItemDesc"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("Item_Description") %>' />
          </ItemTemplate>
        </asp:TemplateField>   
        <asp:TemplateField HeaderText="Qty" SortExpression="" ItemStyle-Width ="100px" Visible="false">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkQty"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("Quantity") %>' />
          </ItemTemplate>
        </asp:TemplateField>      
        <asp:TemplateField HeaderText="Item Status" SortExpression="" ItemStyle-Width ="120px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkItemStatus"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'  Text='<%# Bind("ItemDetail_Status_Desc") %>' />
          </ItemTemplate>
        </asp:TemplateField>    
        <asp:TemplateField HeaderText="Status Date" SortExpression="" ItemStyle-Width ="100px">
          <ItemTemplate >
              <asp:HyperLink    ID="lnkStatusDate"        Target="_self"  runat="server" navigateurl='<%# String.Format("~/HandoverItemEntry.aspx?id={0}", Eval("Handover_SysNo_hidden")) %>'   Text='<%# Bind("Status_Date") %>' />
          </ItemTemplate>
        </asp:TemplateField>                     
      </Columns>  
    </UserDefined:CustomGridview>
    
  
  

