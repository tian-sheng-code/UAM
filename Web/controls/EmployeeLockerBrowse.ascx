<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="EmployeeLockerBrowse.ascx.vb" Inherits="EmployeeLockerBrowse" %>
<%-- select security user and group --%>
<asp:ObjectDataSource ID="dtsEmployeeLockerBrowse" runat="server" TypeName="LockerManager" DataObjectTypeName="Locker" SelectMethod="GetLockerListByEmployeeID" SortParameterName="rStrSort">
    <SelectParameters>
        <asp:ControlParameter Name="rStrEmpID" ControlID="txtEmployeeID" DefaultValue="____________________" />
        <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
</asp:ObjectDataSource>

<asp:HiddenField runat="server" ID="txtEmployeeID" />

<%-- grid --%>
<asp:UpdatePanel ID="udpEmployeeLockerBrowse" runat="server">
    <contenttemplate> 
    <div class="row">
          <div class="col-sm-12">
                  <asp:label ID="lblLocker" runat="server" Text="Locker" class="form-label"/>

              <UserDefined:CustomGridview id="gvwEmployeeLockerBrowse" runat="server" style="margin-bottom:0;"
                  
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Locker_SysNo" 
                  AllowSorting="False"
                  EmptyDataText="There is no record found"                                           
                  AutoGenerateColumns="false"                                                                                 
                    CssClass="table table-bordered table-condensed table-bordered-dark"
                    HeaderStyle-CssClass="cssGridViewHeader"
                    RowStyle-CssClass="cssGridViewRow"
                    AlternatingRowStyle-CssClass="cssGridViewAlternatingRow"
                    PagerStyle-CssClass="cssGridPager"
                    EmptyDataRowStyle-CssClass="cssGridViewEmptyDataRow">            
        <Columns>
        <asp:TemplateField HeaderText="Locker" SortExpression="" ItemStyle-Width ="280px" ItemStyle-HorizontalAlign="Left"> 
          <ItemTemplate >  
              <asp:HiddenField    ID="lblLockerSysNo"     runat="server"  Value= '<%# Eval("Locker_SysNo") %>'    />
              <asp:Label ID="lblLockerCode" runat ="server" Text='<%# Eval("Locker_Code") %>'  CssClass="cssLabel" ></asp:Label>
               
             </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Handover" SortExpression="" ItemStyle-Width ="120px" ItemStyle-HorizontalAlign="Left"> 
            <ItemTemplate > 
                <asp:Label ID="lblHandoverDate" runat ="server" Text='<%# Eval("LastUpdated_Date")%>' Width="90px" CssClass="cssLabel" ></asp:Label>
             </ItemTemplate>
        </asp:TemplateField>
 
 
        </Columns>  
        
      </UserDefined:CustomGridview>
              </div>
    </div>
      <div class="row">
                <div class="col-sm-12" style="padding-bottom: 5px;">
                       <div class="btn-group-customize btn-group">

                           <asp:Button ID="btnAssignLocker" runat="server" Text="Assign" OnClick="btnAssignLocker_Click" class="cssButton" Visible="true" CausesValidation="false" /> 

        <asp:Button ID="btnDelete" runat="server" Text="Unassign" OnClick="btnDelete_Click" class="cssButton" Visible="false" CausesValidation="false" />  
        

      </div>
                 </div>
       
          </div>
  
  
        
</contenttemplate>
</asp:UpdatePanel>
