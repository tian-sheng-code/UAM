<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="EmployeeEmailBrowse.ascx.vb" Inherits="EmployeeEmailBrowse" %>
<%-- select security user and group --%>
<asp:ObjectDataSource ID="dtsEmployeeEmailBrowse" runat="server" TypeName="EmployeeManager" DataObjectTypeName="Employee" SelectMethod="GetEmployeeEmails" SortParameterName="rStrSort">
    <SelectParameters>
        <asp:ControlParameter Name="rStrEmployeeID" ControlID="txtEmployeeID" DefaultValue="____________________" />
        <asp:Parameter Name="rObjMessage" Type="Object" Direction="ReturnValue" />
    </SelectParameters>
</asp:ObjectDataSource>



<asp:HiddenField runat="server" ID="txtEmployeeID" />

<%-- grid --%>
<asp:UpdatePanel ID="udpEmployeeEmailBrowse" runat="server">
    <contenttemplate> 

    <div class="row">

          <div class="col-sm-12">
                   <asp:label ID="lblEmail" runat="server" Text="Email" Width="150px" class="form-label"/>

              <UserDefined:CustomGridview id="gvwEmployeeEmailBrowse" runat="server" style="margin-bottom:0;"
                  
                  CellPadding="4"  
                  PagerSettings-Position="Top"                   
                  GridLines="Both" 
                  AllowPaging="False" 
                  PageSize="10"
                  DataKeyNames="Email" 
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
         <asp:TemplateField HeaderText="Primary" SortExpression="" ItemStyle-Width ="60px" ItemStyle-HorizontalAlign="Center">
           
          <ItemTemplate >
              <asp:HiddenField    ID="lblPrimary"     runat="server"  Value= '<%# Eval("Primary") %>'    />
              <asp:CheckBox ID="chkPrimary" runat="server"  Enabled='<%# Lock_Mode %>' OnCheckedChanged="_Changed" AutoPostBack="true" />
          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Email" SortExpression=""> 
          <ItemTemplate >  
               <asp:TextBox ID="txtEmail"     runat="server"  Text='<%# Bind("Email") %>'   class="form-control input cssTextBoxMandatory" MaxLength ="50"  OnTextChanged="_Changed" style="width:100%;"  AutoPostBack="true" ReadOnly="<%# IsReadOnly %>"  />
              <%-- Conn Database Validation --%>
              <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter email" Display="None"  Enabled = "false" />
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail" runat="Server" TargetControlID="rfvEmail"  CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png" />
              <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email" Display="None"/>
              <ajaxToolkit:ValidatorCalloutExtender ID="vceEmail2" runat="Server" TargetControlID="revEmail" CssClass="custom-cssTextBoxError" HighlightCssClass="cssTextBoxError" WarningIconImageUrl="~/images/icons/png-orange-error-warning-icon.png" CloseImageUrl="~/images/icons/red-x-icon.png"/>

          </ItemTemplate>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"> 
          <ItemTemplate >
              <asp:ImageButton ID = "btnDelete"   runat="server"  ImageUrl="~/images/gridview/delete.png" CommandName="Delete" OnClick="btnDelete_Click" Visible='<%# Lock_Mode%>' />
          </ItemTemplate>
        </asp:TemplateField> 
 
        </Columns>  
        
      </UserDefined:CustomGridview>
           </div>

    </div>
        <div class="row">
              <div class="col-sm-12" style="padding-bottom: 5px;">
                      <asp:Button ID="btnAddNewEmail" runat="server" Text="New Email" OnClick="btnAddNewEmail_Click" class="cssButton" Visible="false" CausesValidation="false" />      
            </div>

        </div>
  
  
        
</contenttemplate>
</asp:UpdatePanel>
