<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Theatre.aspx.cs" Inherits="cinemas_Kumari.Theatre" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

<div class="container mt-4">
    <h2 class="text-center mb-4">🏢 Theatre List</h2>

    <asp:GridView ID="GridView1" runat="server" CssClass="table table-dark table-striped text-center"
        AutoGenerateColumns="true">
    </asp:GridView>
</div>

</asp:Content>