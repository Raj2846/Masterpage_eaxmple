<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Studentaspx.aspx.cs" Inherits="Masterpage_eaxmple.Studentaspx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
        <h2>Student Search</h2>
    Department:
    <asp:DropDownList ID="ddlDept" runat="server">
        <asp:ListItem Value="">All</asp:ListItem>
        <asp:ListItem>CE</asp:ListItem>
        <asp:ListItem>IT</asp:ListItem>
        <asp:ListItem>ME</asp:ListItem>
    </asp:DropDownList>
    Semester:
    <asp:DropDownList ID="ddlSem" runat="server">
        <asp:ListItem Value="">All</asp:ListItem>
        <asp:ListItem>1</asp:ListItem><asp:ListItem>3</asp:ListItem>
        <asp:ListItem>5</asp:ListItem><asp:ListItem>7</asp:ListItem>
    </asp:DropDownList>
    City: <asp:TextBox ID="txtCity" runat="server" Width="100" />
    Min Marks: <asp:TextBox ID="txtMarks" runat="server" Width="60" />
    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
    <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />
    <br /><br />
    <asp:Label ID="lblMsg" runat="server" ForeColor="Red" />
    <asp:GridView ID="gvStudents" runat="server" CellPadding="6" />
</asp:Content>
