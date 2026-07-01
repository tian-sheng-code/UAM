<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="GeneratePDF.aspx.vb" Inherits="GeneratePDF" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
      <asp:Label runat="server" ID ="lblRequestSysNo" Text="Request Sys No: "></asp:Label>
    <asp:TextBox runat="server" ID="txtRequestSysNo"></asp:TextBox>
      <br />
      <asp:Label runat="server" ID ="lblTokenSysNo" Text="Token Sys No: "></asp:Label>
    <asp:TextBox runat="server" ID="txtTokenSysNo"></asp:TextBox>
      <br />
    <asp:Button runat="server" ID="btnPrintFulfillment" Text="Print Fulfillment" OnClick="btnPrintFulfillment_Click" />

    </div>
    </form>
</body>
</html>
