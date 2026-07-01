<%@ Page Language="VB" MasterPageFile="~/CommonMasterPage.master" AutoEventWireup="false" CodeFile="HelpBrowse.aspx.vb" Inherits="HelpBrowse" ValidateRequest="false" %>

<script runat="server">

</script>


<asp:Content ID="Content1" ContentPlaceHolderID="cphBody" runat="Server">

  <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server" />
      <%-- buttons --%>
     <div class="buttons">
     
            <asp:Label ID="lblPageTitle" runat="server" Text="Browse" CssClass="cssScreenTitle"/> 
      
           </div>
         <br /><br />
     
  <%-- search --%>

      
        <asp:Panel ID="pnlApprover" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
            <table class="cssSearchPanelDiv">
          <tr  class="cssSearchPanelDiv">
            <td><asp:Label runat="server" ID="lblApprover" Text="Approver" Font-Bold="true"/>
                <asp:Image ID="imgSpinner" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" />
            </td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnApprover" Text="How to Approve / Reject" runat="server" CausesValidation="false" Font-Underline="true" OnClick="btnApprover_Click" /></td>
          </tr>
         <tr>
            <td><asp:LinkButton ID="btnApproverHistory" Text="How to View Approved / Rejected List" runat="server" CausesValidation="false" Font-Underline="true" OnClick="btnApproverHistory_Click" /></td>
          </tr>
        </table>
        </asp:Panel> 
    <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server"
    TargetControlID="pnlApprover"
    CollapsedSize="40"
    ExpandedSize="80"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblApprover"
    CollapseControlID="lblApprover"
    TextLabelID="lblApprover"
    CollapsedText="Approver [+]"
    ExpandedText="Approver [-]" 
    ExpandDirection="Vertical" />
 

        <asp:Panel ID="pnlHR" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
            <table class="cssSearchPanelDiv">
          <tr>
            <td style="height: 20px"><asp:Label runat="server" ID="lblHR" Text="HR" Font-Bold="true"/>
                <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnHR" Text="Employee Module" runat="server" CausesValidation="false" Font-Underline="true" OnClick="btnHR_Click" /></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnHRTransferDept" Text="Transfer Department" runat="server" CausesValidation="false" Font-Underline="true" OnClick="btnHRTransferDept_Click" /></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnHRExitClearance" Text="Exit Clearance" runat="server" CausesValidation="false" Font-Underline="true" OnClick="btnHRExitClearance_Click" /></td>
          </tr>
           </table> 
        </asp:Panel> 
    <ajaxToolkit:CollapsiblePanelExtender ID="cpeHR" runat="Server"
    TargetControlID="pnlHR"
    CollapsedSize="40"
    ExpandedSize="110"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblHR"
    CollapseControlID="lblHR"
    TextLabelID="lblHR"
    CollapsedText="HR [+]"
    ExpandedText="HR [-]" 
    ExpandDirection="Vertical" />
  
           
        <asp:Panel ID="pnlIT" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
            <table class="cssSearchPanelDiv">
          <tr>
            <td><asp:Label runat="server" ID="lblIT" Text="IT" Font-Bold="true"/>
                <asp:Image ID="Image2" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnITEmployee" Text="How to update Email and AD Account" runat="server" CausesValidation="false" Font-Underline="true" OnClick="btnITEmployee_Click" /></td>
          </tr>
           </table> 
        </asp:Panel> 
    <ajaxToolkit:CollapsiblePanelExtender ID="CollapsiblePanelExtender2" runat="Server"
    TargetControlID="pnlIT"
    CollapsedSize="40"
    ExpandedSize="70"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblIT"
    CollapseControlID="lblIT"
    TextLabelID="lblIT"
    CollapsedText="IT [+]"
    ExpandedText="IT [-]" 
    ExpandDirection="Vertical" />
 
        
        <asp:Panel ID="pnlAdmin" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
            <table class="cssSearchPanelDiv">
          <tr>
            <td><asp:Label runat="server" ID="lblAdmin" Text="Admin" Font-Bold="true"/></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnAdminEmployee" Text="How to update Extension Number" runat="server" CausesValidation="false" Font-Underline="true" OnClick="btnAdminEmployee_Click" /></td>
          </tr>
           </table> 
        </asp:Panel> 
    <ajaxToolkit:CollapsiblePanelExtender ID="CollapsiblePanelExtender3" runat="Server"
    TargetControlID="pnlAdmin"
    CollapsedSize="40"
    ExpandedSize="70"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblAdmin"
    CollapseControlID="lblAdmin"
    TextLabelID="lblAdmin"
    CollapsedText="Admin [+]"
    ExpandedText="Admin [-]" 
    ExpandDirection="Vertical" />
 
       
        <asp:Panel ID="pnlRequester" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
            <table class="cssSearchPanelDiv">
          <tr>
            <td><asp:Label runat="server" ID="lblRequester" Text="Requester" Font-Bold="true"/>
                <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnRequesterEmployee" Text="Employee Module" runat="server" CausesValidation="false" Font-Underline="true" onClick="btnRequesterEmployee_Click"/></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnRequesterCreateItem" Text="How to Create Item Request" runat="server" CausesValidation="false" Font-Underline="true" onClick="btnRequesterCreateItem_Click"/></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnRequesterCreateBankToken" Text="How to Create Bank Token Request" runat="server" CausesValidation="false" Font-Underline="true" onClick="btnRequesterCreateBankToken_Click"/></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnRequesterCreateSystem" Text="How to Create System Request" runat="server" CausesValidation="false" Font-Underline="true" onClick="btnRequesterSystem_Click"/></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnRequesterPending" Text="How to View Pending Request" runat="server" CausesValidation="false" Font-Underline="true" onClick="btnRequesterPending_Click"/></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnRequesterRejected" Text="How to Follow up Rejected Request" runat="server" CausesValidation="false" Font-Underline="true" onClick="btnRequesterRejected_Click"/></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnRequesterCompleted" Text="How to View Completed/Cancelled Request" runat="server" CausesValidation="false" Font-Underline="true" onClick="btnRequesterCompleted_Click"/></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnRequesterPrint" Text="How to Print Approval Form" runat="server" CausesValidation="false" Font-Underline="true" onClick="btnRequesterPrint_Click"/></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnRequesterDelegation" Text="How to Create Delegation" runat="server" CausesValidation="false" Font-Underline="true" onClick="btnRequesterDelegation_Click"/></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnRequesterExitClearance" Text="How to do Exit Clearance" runat="server" CausesValidation="false" Font-Underline="true" onClick="btnRequesterExitClearance_Click"/></td>
            
          </tr>
           </table> 
        </asp:Panel> 
    <ajaxToolkit:CollapsiblePanelExtender ID="cpeRequester" runat="Server"
    TargetControlID="pnlRequester"
    CollapsedSize="40"
    ExpandedSize="250"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblRequester"
    CollapseControlID="lblRequester"
    TextLabelID="lblRequester"
    CollapsedText="Requester [+]"
    ExpandedText="Requester [-]" 
    ExpandDirection="Vertical" />
 
     
        <asp:Panel ID="pnlItemProvider" runat="server" CssClass="cssSearchPanel" BorderWidth="1">
            <table class="cssSearchPanelDiv">
 
          <tr>
            <td><asp:Label runat="server" ID="lblItemProvider" Text="Item Provider" Font-Bold="true"/>
                <asp:Image ID="Image4" runat="server" ImageUrl="~/Images/spinner.gif" style="display:none" /></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnProviderReview" Text="How to do Item Review" runat="server" CausesValidation="false" Font-Underline="true" OnClick="btnProviderReview_Click" /></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnProviderHandoverItem" Text="How to do Process Request " runat="server" CausesValidation="false" Font-Underline="true" OnClick="btnProviderProcessRequest_Click" /></td>
          </tr>
        
          <tr>
            <td><asp:LinkButton ID="btnProviderModifyHandoverItem" Text="How to do Modify Handover Item" runat="server" CausesValidation="false" Font-Underline="true" OnClick="btnProviderModifyHandoverItem_Click" /></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnProviderMobileRecontract" Text="How to issue Recontract Mobile Phone " runat="server" CausesValidation="false" Font-Underline="true" OnClick="btnProviderMobileRecontract_Click" /></td>
          </tr>
          <tr>
            <td><asp:LinkButton ID="btnProviderExitClearance" Text="How to do Exit Clearance" runat="server" CausesValidation="false" Font-Underline="true" OnClick="btnProviderExitClearance_Click" /></td>
          </tr>
           </table> 
        </asp:Panel> 
    <ajaxToolkit:CollapsiblePanelExtender ID="cpeItemProvider" runat="Server"
    TargetControlID="pnlItemProvider"
    CollapsedSize="40"
    ExpandedSize="180"
    Collapsed="false" ScrollContents="false" 
    ExpandControlID="lblItemProvider"
    CollapseControlID="lblItemProvider"
    TextLabelID="lblItemProvider"
    CollapsedText="Item Provider [+]"
    ExpandedText="Item Provider [-]" 
    ExpandDirection="Vertical" /> 
</asp:Content>