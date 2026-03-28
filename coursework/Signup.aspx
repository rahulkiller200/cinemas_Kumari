<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Signup.aspx.cs" Inherits="cinemas_Kumari.Signup" MasterPageFile="~/Site.Master" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

<h2>Signup</h2>

<asp:TextBox ID="txtUserId" runat="server" placeholder="User ID" CssClass="form-control"></asp:TextBox><br />
<asp:TextBox ID="txtUsername" runat="server" placeholder="Username" CssClass="form-control"></asp:TextBox><br />
<asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox><br />

<asp:Button ID="btnSignup" runat="server" Text="Signup" OnClick="btnSignup_Click" CssClass="btn btn-success"/>

<asp:Label ID="lblMsg" runat="server"></asp:Label>

</asp:Content>