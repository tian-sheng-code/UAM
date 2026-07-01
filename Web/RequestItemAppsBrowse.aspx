<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeBehind="RequestItemAppsBrowse.aspx.vb" Inherits="RequestItemAppsBrowse" ValidateRequest="false" %>
<%@ Register Src="~/controls/ShowPopup.ascx" TagName="ShowPopup"        TagPrefix="UserDefined" %>
<%@ Register Namespace="CustomControl" TagPrefix="UserDefined" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />

  <%-- select, insert, delete, update Employee --%>
  <asp:ObjectDataSource ID="dtsRequestItem" runat="server" DataObjectTypeName="RequestItem" TypeName="RequestItemManager"
       SelectMethod="GetRequestItem"
       InsertMethod="InsertUpdateRequestItem" 
       UpdateMethod="InsertUpdateRequestItem" 
       DeleteMethod="DeleteRequestItem">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrRequestSysNo"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"     Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

  <%-- select Server --%>
  <asp:ObjectDataSource ID="dtsApps" runat="server" TypeName="SystemAccessManager" DataObjectTypeName="SystemAccess" SelectMethod="GetRequestItemApps" >
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrRequestSysNo"        QueryStringField="id"   Type="String" />
      <asp:Parameter            Name="rObjMessage"            Type="Object" Direction="ReturnValue" />
    </SelectParameters>
  </asp:ObjectDataSource>


  <UserDefined:CustomFormView ID="frmRequestItem" runat="server" DataSourceID="dtsRequestItem">

 
    <%-- edit item template --%>
    <EditItemTemplate>

      <asp:HiddenField ID="txtCompanyCode" runat="server" Value='<%# Bind("Company_Code") %>' />
      <asp:HiddenField ID="txtSaveNew"     runat="server" />
      <asp:HiddenField ID="txtSectionID"   runat="server" Value='<%# Bind("Section_ID") %>' />
      <asp:HiddenField ID="txtRequestSysNo"   runat="server" Value='<%# Bind("Request_SysNo") %>' />
      <asp:HiddenField ID="txtItemProvider"   runat="server" Value="ALL" />
      <asp:Label ID="lblPageTitle" runat="server" Text="Detail" CssClass="cssScreenTitle"/><br><br>
  
      <table>
      
      <tr>
        <td style="width:150px"><asp:label ID="lblRequestRefNo" runat="server" Text="Request Ref. No" Width="180px"/></td>
        <td valign="top" style="width:400px" >
        <asp:textbox ID="txtRequestRefNo"   runat="server" Text='<%# Bind("Request_RefNo") %>' Width="350px" MaxLength="20" class="cssTextBoxReadOnly"  ReadOnly="true" />
        </td>
        <td style="width:150px"></td>
        <td valign="top" style="width:400px">
        </td>        
      </tr>
      <tr>
        <td style="width:150px"><asp:label ID="lblEmployeeName" runat="server" Text="Employee Name" Width="180px"/></td>
        <td valign="top" style="width:400px" >
          <asp:TextBox ID="txtEmployeeName" runat="server" Text="" Width="350px" MaxLength="100" class="cssTextBoxReadOnly" ReadOnly="true" />
        </td>
        <td style="width:150px"><asp:label ID="lblEmployeeID" runat="server" Text="Employee ID" Width="180px"/></td>
        <td valign="top" style="width:400px">
          <asp:TextBox ID="txtEmployeeID" runat="server" Text='<%# Bind("Employee_ID") %>' Width="350px" MaxLength="12" class="cssTextBoxReadOnly"  ReadOnly="true"/>
        </td>        
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblCompany" runat="server" Text="Company"/></td>
        <td valign="top" >
          <asp:TextBox ID="txtCompanyName" runat="server" Text="" Width="350px" MaxLength="100" class="cssTextBoxReadOnly" ReadOnly="true"/>
        </td>
        <td class="cssLabel"><asp:label ID="lblDepartment" runat="server" Text="Department"/></td>
        <td valign="top" >
          <asp:TextBox ID="txtDepartmentName" runat="server" Text="" Width="350px" MaxLength="50" class="cssTextBoxReadOnly" ReadOnly="true"/>
        </td>        
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblReportingTo" runat="server" Text="Reporting To"/></td>
        <td valign="top" >
          <asp:TextBox ID="txtReportingToName" runat="server" Text="" Width="350px" MaxLength="100" class="cssTextBoxReadOnly" ReadOnly="true"/>
        </td>
        <td class="cssLabel"><asp:label ID="lblHOD" runat="server" Text="HOD"/></td>
        <td valign="top" >
          <asp:TextBox ID="txtHODName" runat="server" Text="" Width="350px" MaxLength="100" class="cssTextBoxReadOnly" ReadOnly="true"/>
        </td>        
      </tr>
      <tr>
        <td class="cssLabel"><asp:label ID="lblEmailAccount" runat="server" Text="Email Account"/></td>
        <td valign="top" >
          <asp:TextBox ID="txtEmailAccount" runat="server" Text="" Width="350px" MaxLength="50" class="cssTextBoxReadOnly" ReadOnly="true"/>
        </td>
        <td class="cssLabel"></td>
        <td valign="top" >
          
        </td>        
      </tr>      
       
      </table>   
      <br />
      <br />
      
      <table width="100%">
      <tr>
        <td width="100%" ><asp:label ID="lblApply" runat="server" Text="You have chosen the following Business Apploication(s) to be installed. Please apply for access-control for each application."/></td>
      </tr>
      <tr>
        <td class="cssScreenTitle"><asp:label ID="lblBusinessApplications" runat="server" Text="Business Application(s)"/></td>
      </tr>
      </table>
  
       <%-- grid --%>
      <asp:UpdatePanel ID="udpRequestItem" runat="server">
      <ContentTemplate> 
          
        <UserDefined:CustomGridview id="gvwRequestItem" runat="server" 
                      DataSourceID="dtsApps" 
                      CellPadding="4"  
                      PagerSettings-Position="Top"                   
                      GridLines="Both" 
                      AllowPaging="True" 
                      PageSize="10"
                      DataKeyNames="System_Code" 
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
            <asp:TemplateField HeaderText="Application" ItemStyle-HorizontalAlign="Center"  ItemStyle-Width ="150px" HeaderStyle-HorizontalAlign="Center">
              <ItemTemplate >
                  <asp:Label        ID="lblSystemDesc"     runat="server" Text='<%# Bind("System_Description") %>' />
                  <asp:HiddenField  ID="txtSystemCode"    runat="server"  Value='<%# Bind("System_Code") %>'/>
                  <asp:HiddenField  ID="txtNavigateUrl"   runat="server"  Value='<%# Bind("Navigate_Url") %>'/>
              </ItemTemplate>
            </asp:TemplateField> 
            
            <asp:TemplateField HeaderText="Add New" ItemStyle-HorizontalAlign="Center" ItemStyle-Width ="200px" HeaderStyle-HorizontalAlign="Center">
              <ItemTemplate >
                  <asp:HyperLink    ID="lnkAddNew"            Target="_blank"  runat="server" navigateurl="" Text="Add New" Font-Underline="true" />
                  <asp:HyperLink    ID="lnkAddNewTechnician"  Target="_blank"  runat="server" navigateurl="" Text="Add Handler" Font-Underline="true" visible="false" />
              </ItemTemplate>
            </asp:TemplateField>  
            
            <asp:TemplateField HeaderText="Status" ItemStyle-HorizontalAlign="Center"  ItemStyle-Width ="150px" HeaderStyle-HorizontalAlign="Center" Visible="false">
              <ItemTemplate >
                  <asp:Label       ID="lblConnStatus"     runat="server"  />
              </ItemTemplate>
            </asp:TemplateField>                
          </Columns>  
        </UserDefined:CustomGridview>
        
      </ContentTemplate>
   
      </asp:UpdatePanel> 
     
                      
      <div style="text-align:right;">
        <br>
          <asp:Button ID="btnPrintRequestItem"   runat="server"  Text="Print"          class="cssButton"     OnClick="btnPrintOnBoardingForm_Click" style="display:none"/>
          <asp:Button ID="btnCloseRequestItem" runat="server" CommandName="Cancel" Text="Close" CausesValidation="False" OnClick="btnCloseRequestItem_Click" class="cssButton" />
        
        
        <%-- Session Expiration: Timer Start --%>
        <asp:UpdatePanel runat="server" id="udpTimerSessionExpiration" UpdateMode="Conditional">
        <ContentTemplate>
          <asp:Timer runat="server" id="tmrSessionExpiration" OnTick="tmrSessionExpiration_onTick" Enabled="false"/>
          <UserDefined:ShowPopup ID="popShowSessionExpirationPopup" runat="server"/>
          <asp:HiddenField runat="server" ID="txtStartSessionExpiration" />
        </ContentTemplate>
        </asp:UpdatePanel>        
        <%-- Session Expiration: Timer End --%>        
                
        <%-- Session Extension: Timer Start --%>
        <asp:UpdatePanel runat="server" id="udpTimerSessionExtension" UpdateMode="Conditional">
        <ContentTemplate>
          <asp:Timer runat="server" id="tmrSessionExtension" OnTick="tmrSessionExtension_onTick" Enabled="false"/>
          <UserDefined:ShowPopup ID="popShowSessionExtensionPopup" runat="server"/>
        </ContentTemplate>
        </asp:UpdatePanel>        
        <%-- Session Extension: Timer End --%>        

      </div>
      
      
            
    </EditItemTemplate>

  </UserDefined:CustomFormView>

</asp:Content>

