<%@ Control Language="VB" AutoEventWireup="false" CodeBehind="RequestStatus.ascx.vb" Inherits="controls_RequestStatus" %>


<div class="row">
    <div class="col-12" style="padding: 10px 30px;">
         <%= GetResultStatus()%>
            <asp:HiddenField runat="server" ID="txtRequestSysNo" />
            <asp:HiddenField runat="server" ID="txtRequestCategory" />
    </div>
</div>
<div class="row">
    <div class="col-12" style="padding-bottom: 5px;">
        <asp:Panel ID="pnlRemarks" runat="server" Visible="false">
            <asp:Label ID="lblRemarks" runat="server" Text="Remarks" class="form-label" />
            <asp:TextBox ID="txtRemarks" runat="server" MaxLength="2000" ReadOnly="true" class="form-control input cssTextBoxReadOnly" TextMode="MultiLine" Height="50px" />
        </asp:Panel>
    </div>
</div>



