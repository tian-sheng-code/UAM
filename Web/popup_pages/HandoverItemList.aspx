<%@ Page Language="VB" MasterPageFile="~/PopupMasterPage.master" AutoEventWireup="false" CodeBehind="HandoverItemList.aspx.vb" Inherits="HandoverItemList" %> 
<%@ Register Src="~/controls/HandoverItemGridview.ascx"        TagName="HandoverItemGridview"        TagPrefix="UserDefined" %>
  
<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

 <asp:ObjectDataSource ID="dtsHandoverItemDetails" runat="server" SelectMethod="GetHandoverItemDetails" TypeName="HandoverItemManager" SortParameterName="rStrSort">
    <SelectParameters> 
        <asp:Parameter                                      Name="rStrHandoverSysNo" Type="String" DefaultValue=""/>
        <asp:ControlParameter ControlID="txtRequestSysNo"   Name="rStrRequestSysNo"  Type="String" DefaultValue="@"/>
      <asp:Parameter            Name="rObjMessage"        Direction="ReturnValue" Type="Object" />
    </SelectParameters>    
  </asp:ObjectDataSource>

      <asp:HiddenField ID="txtRequestSysNo" runat="server" />

      <UserDefined:CustomGridview id="gvwHandoverItemDetails" runat="server" 
                        DataSourceID="dtsHandoverItemDetails"
                        CellPadding="4"  
                        PagerSettings-Position="Top"                   
                        GridLines="Both" 
                        AllowPaging="True" 
                        PageSize="20"
                        DataKeyNames="Sequence" 
                        AllowSorting="True"
                        EmptyDataText="There is no item"                                           
                        AutoGenerateColumns="false"                                                                                 
                        CssClass="table table-bordered table-condensed table-hover" 
                        HeaderStyle-CssClass="cssGridViewHeader" 
                        RowStyle-CssClass="cssGridViewRow"
                        AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                        PagerStyle-CssClass="cssGridPager"
                        EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow"
                        OnRowDataBound="gvwHandoverItemDetails_RowDataBound"
                        width="100%">            
            <Columns>
              <asp:TemplateField HeaderText="No." SortExpression="Sequence" ItemStyle-Width ="10px" visible="false" >
                <ItemTemplate >
                  <asp:Label ID="lblSequence" runat="server" Text='<%# Bind("Sequence") %>'/>
                </ItemTemplate>
              </asp:TemplateField> 
              <asp:TemplateField HeaderText="Item" SortExpression="Item_Description"    ItemStyle-Width ="150px" >
                <ItemTemplate > 
                  <asp:Label ID="lblItemDescription" runat="server" Text='<%# Bind("Item_Description")%>' />
                </ItemTemplate>
              </asp:TemplateField> 

              <asp:TemplateField HeaderText="ItemRemarks" SortExpression="ItemRemark" ItemStyle-Width ="200px" >
                <ItemTemplate >  
                    <asp:Label   ID="lblItemRemarks"  runat="server" Text='<%# Bind("Item_remark")%>' /> 
                </ItemTemplate>
              </asp:TemplateField> 

              <asp:TemplateField HeaderText="Item Info"   Visible="true"  ItemStyle-Width ="180px" >
                <ItemTemplate > 
                  <asp:Label ID="lblItemInfo" runat="server" Text ='<%# Bind("Item_Info") %>'     /> 
                </ItemTemplate>
              </asp:TemplateField>

              <asp:TemplateField HeaderText="Status" SortExpression="ItemDetail_Status_Desc"  ItemStyle-Width ="130px"  >
                <ItemTemplate >
                  <asp:Label ID="lblItemDetailStatus" runat="server" Text='<%# Bind("ItemDetail_Status_Desc")%>' /> 
                </ItemTemplate>
              </asp:TemplateField> 

              <asp:TemplateField HeaderText="Date" SortExpression="Status_Date"   ItemStyle-Width ="110px" >
                <ItemTemplate >
                  <asp:Label ID="lblStatusDate" runat="server" Text='<%# Bind("Status_Date", "{0:dd-MMM-yyyy}") %>' />  
                </ItemTemplate>
              </asp:TemplateField>

              <asp:TemplateField HeaderText="StatusRemarks" SortExpression="StatusRemark"  ItemStyle-Width ="200px" >
                <ItemTemplate >
                  <asp:Label   ID="lblStatusRemarks"  runat="server" Text='<%# Bind("Status_Remark") %>' /> 
                </ItemTemplate>
              </asp:TemplateField>
      
            </Columns>  
          </UserDefined:CustomGridview>
          
     

</asp:Content>
