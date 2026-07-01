<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="SystemDeptBrowse.ascx.vb" Inherits="SystemDeptBrowse" %>
<%@ Register Src="~/controls/TextboxPopup.ascx" TagName="GridPopup" TagPrefix="UserDefined" %>

<%-- select Department --%>
<asp:ObjectDataSource ID="dtsSystemDepts" runat="server" TypeName="SystemAccessManager" DataObjectTypeName="SystemAccess" SelectMethod="GetSystemDepts" SortParameterName="rStrSort">
    <SelectParameters>
        <asp:QueryStringParameter Name="rStrSystemCode" QueryStringField="id" Type="String" />
        <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
</asp:ObjectDataSource>


<asp:HiddenField runat="server" ID="txtSystemCode" />

<%-- grid --%>
<asp:UpdatePanel ID="udpSystemDeptBrowse" runat="server">
    <contenttemplate> 
        
    <table>
      <tr>
        <td  class="cssLabel">
          <asp:label ID="lblDepartment" runat="server" Text="Department" />
            <asp:HiddenField runat="server" ID="txtDeptDeleted" />
        </td>
            </tr>
            <tr>
        <td>
       
        <UserDefined:CustomGridview id="gvwSystemDeptBrowse" runat="server" 
                    DataSourceID="dtsSystemDepts"
                    CellPadding="4"  
                    PagerSettings-Position="Top"                   
                    GridLines="Both" 
                    AllowPaging="False" 
                    PageSize="10"
                    DataKeyNames="Department_Code" 
                    AllowSorting="False"
                    EmptyDataText="There is no record found"                                           
                    AutoGenerateColumns="false"                                                                                 
                    CssClass="table table-bordered table-condensed table-hover" 
                    HeaderStyle-CssClass="cssGridViewHeader" 
                    RowStyle-CssClass="cssGridViewRow"
                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager"
                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow" width="550px">            
          <Columns>
           <asp:TemplateField HeaderText="Company" SortExpression="" ItemStyle-Width="350px">
            <EditItemTemplate >
                <asp:label ID="lblOrgStructCode" runat="server" Text='<%# Eval("OrgStruct_Desc") %>' />
                <asp:HiddenField ID="txtOrgStructCode" runat="server" Value='<%# Eval("OrgStruct_Code") %>' />
            </EditItemTemplate>
            <ItemTemplate >
                 <asp:label ID="lblOrgStructCode" runat="server" Text='<%# Eval("OrgStruct_Desc") %>' />
                 <asp:HiddenField ID="txtOrgStructCode" runat="server" Value='<%# Eval("OrgStruct_Code") %>' />
            </ItemTemplate>
          </asp:TemplateField> 
          <asp:TemplateField HeaderText="Department" SortExpression="" >
            <EditItemTemplate >
              <asp:HiddenField ID="txtDepartmentCode" runat="server" Value='<%# Eval("Department_Code") %>' />
              <asp:label ID="lblDepartmentCode" runat="server" Text='<%# Eval("Department_Desc") %>'/>
            </EditItemTemplate>
            <ItemTemplate >
              <asp:HiddenField ID="txtDepartmentCode" runat="server" Value='<%# Eval("Department_Code") %>' />
              <asp:label ID="lblDepartmentCode" runat="server" Text='<%# Eval("Department_Desc") %>'/>
            </ItemTemplate>
          </asp:TemplateField> 
       
          <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
            <HeaderTemplate >
            
            </HeaderTemplate>
            
            <ItemTemplate >
                <asp:ImageButton ID = "btnDelete"   runat="server"  ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDelete_Click" Visible='<%# IsInEditMode %>' />
            </ItemTemplate>
          </asp:TemplateField> 
   
          </Columns>  
          
        </UserDefined:CustomGridview>
        
        </td>
                    </tr>
            <tr>
        <td valign="top">
          <UserDefined:GridPopup ID ="gppDepartment"
            Popup_URL = "popup_pages/OrgStructDeptMultipleEntry.aspx"
            Popup_WindowName = "DeptWindow"
            Popup_Width = "800px"
            Popup_Height = "600px"
            Popup_Left = "100px"
            Popup_Top = "100px"
            Button_CSS = "cssButton"
            Button_Text = "Add Department"
            AutoPostBack = "True"      
            TargetControlID='<%# Bind("System_Code") %>' 
            runat = "server" /> 
        </td>
      </tr>
    </table>
    
          
  </contenttemplate>
</asp:UpdatePanel>
