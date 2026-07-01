<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="UserItemProvider.ascx.vb" Inherits="UserItemProvider" %>

<asp:ObjectDataSource ID="dtsMasterItemProvider" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSITEMPROVIDER" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource>
  
    <asp:ObjectDataSource ID="dtsUserItemProviderBrowse" 
        runat="server" 
        TypeName="UserManager"  
        SelectMethod="GetUserItemProviders" >

       
      <SelectParameters>
        <asp:QueryStringParameter Name="rStrUserID"  QueryStringField="id"   Type="String" />  
      </SelectParameters>
    </asp:ObjectDataSource>
  
<table cellpadding="0px" cellspacing="0px" style="margin-bottom:5px">
<tr style="height:30px">
  <td style="width:100%; vertical-align:bottom">
    <asp:Label ID="lblItemProviderTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/>
     <asp:HiddenField ID="txtUserID" runat="server" />
    
  </td>
  <td style="text-align:right">
    <asp:Button ID="btnAddNewUserItemProvider" runat="server" Text="Add New"  class="cssButtonDisabled" Enabled="false"  OnClick ="btnAddNewUserItemProvider_Click"/>        
  </td>
  <td style="width:100px; text-align:center">      
  </td>
</tr>
</table>

<asp:Panel ID="pnlAddNewUserItemProvider" runat="server" Visible = "false"  >
    <table>
      <tr>
        <td style="width: 83px">
        <asp:label ID="lblItemProvider" runat="server" Text="Item Provider" />
           
        </td>
        <td style="width: 303px"> 
          <asp:DropDownList ID="lstItemProvider" runat="server" DataSourceID="dtsMasterItemProvider" DataTextField="Description" DataValueField="Code" Width="300px" class="cssDropdown" OnDataBound="lstItemProvider_DataBound"/></td>
          
        </td>
        <td>
          <asp:ImageButton ID="btnAddNew" runat="server"    ImageUrl="~/images/gridview/add.png"    OnClick ="btnAddNew_Click"  ValidationGroup="AddNew"  />
      </td>
      <td>
          <asp:ImageButton ID="btnCancel" runat="server"    ImageUrl="~/images/gridview/cancel.png" OnClick ="btnCancel_Click" CausesValidation="false" />
        </td>
      </tr>
    </table>
  </asp:Panel>
  
  <asp:RequiredFieldValidator ID="rfvItemProvider" runat="server" ControlToValidate="lstItemProvider" ErrorMessage="Please enter Item Provider information" Display="None"  ValidationGroup="AddNew" />
  <ajaxToolkit:ValidatorCalloutExtender ID="vceItemProvider" runat="Server" TargetControlID="rfvItemProvider" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />                     

<%-- grid --%>
<asp:UpdatePanel ID="udpUserItemProviderBrowse" runat="server">
<ContentTemplate> 
      
  <UserDefined:CustomGridview id="gvwUserItemProviderBrowse" runat="server" 
                DataSourceID="dtsUserItemProviderBrowse" 
                CellPadding="4"  
                PagerSettings-Position="Top"                   
                GridLines="Both" 
                AllowPaging="True" 
                PageSize="10"
                DataKeyNames="ItemProvider_Code" 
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
        <asp:TemplateField HeaderText="Item Provider Code" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
           <ItemTemplate >
              <asp:Label       ID="lblItemProvider_Code"     runat="server" Text='<%# Bind("ItemProvider_Code") %>'    Width="330px"     />
          </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Item Provider Description" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
           <ItemTemplate >
              <asp:Label       ID="lblItemProvider_Desc"     runat="server" Text='<%# Bind("ItemProvider_Desc") %>'    Width="800px"    />
          </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
           <ItemTemplate >
              <asp:ImageButton ID = "btnDelete"   runat="server"  ImageUrl="~/images/gridview/cancels.png" OnClick ="btnDelete_Click"  Visible='true' validateRequest="false" />
          </ItemTemplate>
        </asp:TemplateField>  
    </Columns>  
  </UserDefined:CustomGridview>
  
  
  <!-- popup error messages -->    
      <asp:Button runat="server" ID="btnPopupHiddenForModalErrorMessage" style="display: none" />
      <ajaxtoolkit:ModalPopupExtender    ID="mpeErrorMessage"  runat="server" TargetControlID="btnPopupHiddenForModalErrorMessage" PopupControlID="pnlErrorMessage"  BackgroundCssClass="cssPopupModalBackground" />

      <asp:Panel ID="pnlErrorMessage" runat="server" CssClass="cssModalPopup" Style="display: none">
        <table style="width:100%; text-align:left">
        <tr>
          <td style="width:50px"><asp:Image runat="server" ID="Image1" ImageUrl="~/images/icons/iconConfirmation.gif" /></td>
          <td><asp:Label runat="server" ID="Label1" Text="Confirmation"/></td>
        </tr>
        </table>
        .............................................................................................................................
        <br /><br />
        <center><asp:Label runat="server" ID="lblPopupMessage" Text=""/></center>
        <div style="text-align: center;">
          <br><br>
          <asp:Button ID="btnOK"     runat="server" Text="OK" class="cssButton"  /> 
        </div>
      </asp:Panel>   
  </ContentTemplate> 
</asp:UpdatePanel>   