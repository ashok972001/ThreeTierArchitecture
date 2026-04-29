<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="ThreeTierArchitecture.login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
             <tr>
     <td><asp:Label ID="lblusername" runat="server" Text="Username:"></asp:Label></td>
     <td><asp:TextBox ID="txtUsername" runat="server"></asp:TextBox></td>
 </tr>
 <br />
 <tr>
     <td><asp:Label ID="lblPassword" runat="server" Text="Password:"></asp:Label></td>
     <td><asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox></td>
 </tr>
 <br />
 <tr>
     <td colspan="2">
           <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
     </td>
 </tr>
        </div>
    </form>
</body>
</html>
