<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Profileview.aspx.cs" Inherits="StoredProcedure.Profileview" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Name<br />
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            <br />
            Age<br />
            <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
            <br />
            Address<br />
            <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
            <br />
            Username<br />
            <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
            <br />
            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" />
            <br />
            <br />
            <br />
            <asp:GridView ID="GridView1" runat="server">
            </asp:GridView>
            <br />
        </div>
    </form>
</body>
</html>
