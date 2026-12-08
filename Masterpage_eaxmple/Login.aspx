<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Masterpage_eaxmple.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h3>Student Login</h3>


Username:
<asp:TextBox ID="txtUsername" runat="server"></asp:TextBox><br />
Password: 
<asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox><br />

<asp:CheckBox ID="CheckBox1" runat="server" Text="Remember Me" />

<asp:Button ID="Button1" runat="server" Text="Login" OnClick="Button1_Click" />

<asp:Label ID="msg" runat="server" Text="" ForeColor="Red"></asp:Label>
</asp:Content>
