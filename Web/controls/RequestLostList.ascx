<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="RequestLostList.ascx.vb" Inherits="RequestLostList" %>

<%-- Detail --%>
  <asp:ObjectDataSource ID="dtsItemDetail" runat="server" DataObjectTypeName="HandoverItem" TypeName="HandoverItemManager"
       SelectMethod="GetHandoverItemDetailsByEmployeeID" >
    <SelectParameters>
      <asp:ControlParameter     Name="rStrEmployeeID"   ControlID="txtEmployeeID"       Type="String" /> 
      <asp:Parameter            Name="rObjMessage"      Direction="ReturnValue"         Type="Object" /> 
      <asp:Parameter            Name="rStrSort"         DefaultValue=""                 Type="String" />
    </SelectParameters>  
  </asp:ObjectDataSource>
 

  <%-- RequestLostHead ItemStatus --%>
  <asp:ObjectDataSource ID="dtsItemStatus" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSREQUESTLOSTHEADITEMSTATUS" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource> 


  <asp:ObjectDataSource ID="dtsYesNo" runat="server" SelectMethod="GetMasterList" TypeName="MasterManager">
    <SelectParameters>
      <asp:QueryStringParameter Name="rStrSourceTable" DefaultValue="SYSYESNO" Type="String" />
    </SelectParameters>    
  </asp:ObjectDataSource> 

<asp:HiddenField runat="server" ID="txtEmployeeID" value =""/> 



<%-- grid --%>
<asp:UpdatePanel ID="udpRequest" runat="server">
<ContentTemplate>


  <table>
    <tr>
     
      <td>
        <UserDefined:CustomGridview id="gvwData" runat="server" DataSourceID ="dtsItemDetail"
                  CellPadding="4"  width="100%"
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Item_code" 
                  AllowSorting="False"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="False"                                                                                 
                  CssClass="table table-bordered table-condensed table-hover" 
                  HeaderStyle-CssClass="cssGridViewHeader" 
                  RowStyle-CssClass="cssGridViewRow"
                  AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                  PagerStyle-CssClass="cssGridPager"
                  EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                  >            
          <Columns>

            <asp:TemplateField HeaderText="Item" SortExpression="Item_code" ItemStyle-Width ="250px"  >
              <ItemTemplate >
                  <asp:HiddenField runat="server" ID="txtRequest_SysNo" value ='<%# Bind("Request_SysNo")%>'/> 
                  <asp:HiddenField runat="server" ID="txtHandover_SysNo" value ='<%# Bind("Handover_SysNo") %>'/> 
                  <asp:HiddenField runat="server" ID="txtSequence" value ='<%# Bind("Sequence") %>'/> 
                  <asp:HiddenField ID="txtItemCode" runat="server" value='<%# Bind("Item_code") %>' />
                  <asp:HiddenField ID="txtItemSysNo" runat="server" value='<%# Bind("Item_SysNo")%>' />

                  <asp:Label ID="lblItemDesc" runat="server" Text='<%# Bind("Item_Description") %>' Width ="100%"/>
              </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Details" SortExpression="Details" ItemStyle-Width ="250px"  >
              <ItemTemplate >
                <asp:Label ID="lblDetails" runat="server" Text='<%# Bind("Item_Info")%>' Width ="100%"/>
                <asp:HiddenField ID="hdnDetails" runat="server" value='<%# Bind("Item_Info")%>' />
              </ItemTemplate>
            </asp:TemplateField>  
            <asp:TemplateField HeaderText="Item Status" SortExpression="Status" ItemStyle-Width ="150px"  >
              <ItemTemplate > 
                <asp:DropDownList ID="lstItemStatus" runat="server" DataSourceID="dtsItemStatus" DataTextField="Description" DataValueField="Code" Width="150px" class="cssDropdownMandatory" OnDataBound="lst_DataBound"  />
              </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Replacement Required" SortExpression="Replacement_Required" ItemStyle-Width ="150px"  >
              <ItemTemplate > 
                <asp:DropDownList ID="lstRepalcementRequired" runat="server" DataSourceID="dtsYesNo" DataTextField="Description" DataValueField="Code" Width="150px" class="cssDropdownMandatory" OnDataBound="lst_DataBound"  />
              </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Lost\Damage Date" SortExpression="Status_Date" ItemStyle-Width ="150px"   >
              <ItemTemplate > 
                <asp:TextBox ID="txtStatusDate" runat="server" Width="100px" CssClass="cssTextBoxMandatory input datetimepicker" autocomplete="off" Text=''/>
                <ajaxToolkit:CalendarExtender ID="cexStatusDate" runat="server" PopupButtonID="imgStatusDate"
                  TargetControlID="txtStatusDate" CssClass="cssCal" Format='<%# GeneralManager.GetDateTimeEntryFormatConfig %>' />
                <asp:Image ID="imgStatusDate" ImageUrl="~/images/calendar/calendar.jpg" style="display:none;" runat="server" />
                <asp:CustomValidator ID="cfvStatusDate" runat="server" ErrorMessage="Invalid date" 
                  Display= "None" ControlToValidate="txtStatusDate" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceStatusDate" 
                  runat="Server" TargetControlID="cfvStatusDate" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" /> 

                   </ItemTemplate>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Remarks" SortExpression="remarks" ItemStyle-Width ="210px" >
              <ItemTemplate >
                <asp:TextBox ID="txtRemarks" runat="server" Text='' Width ="200px" TextMode ="MultiLine" Height ="80px" MaxLength="300" CssClass="cssTextBoxMandatory"/>
                <asp:RequiredFieldValidator ID="rfvRemarks" runat="server" ControlToValidate="txtRemarks" ErrorMessage="Please input remarks" Display="None" Enabled ="false"/>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceRemarks" runat="Server" TargetControlID="rfvRemarks" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />          
              </ItemTemplate>
            </asp:TemplateField>  
                
          </Columns>  
        </UserDefined:CustomGridview> 
      </td>
      
    </tr>
  </table>

    
</ContentTemplate>
</asp:UpdatePanel> 


